using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using Mono.Cecil;
using Mono.Cecil.Cil;

// Preserve the original scanner writes and add the optional QR diagnostics hooks.
internal static partial class PatchScannerField28
{
    private const string ValidatorName = "IsValidField28Text";
#if KEEP_TIME
    private const string ValidationMessage = "Field 28 Keep Time requires a non-negative number, e.g. 10.00.";
#else
    private const string ValidationMessage = "Field 28 must contain at most 21 printable ASCII characters.";
#endif
    private static readonly string[] HandlerNames = {
        "Form1_KeyPress", "Form1_KeyPressPortableCore", "Form1_KeyPressBundleCore"
    };
    private static readonly string[] KnownBuilds = {
        "338E9CEF2C02725D18D1E044524FF0F108005C822A8FE84D4C577E95C659CAA5",
        "2B4BA024AB9C7CC58F90A615891C806BF0CC5E368CBB2FF0D8AA105562C8BE76",
        "E858164E747EF09F4C0657081442E52975FA76691082DCBBAA54911A35EC8055"
    };

    private static int Main(string[] args)
    {
        try
        {
            Require(args.Length == 2 || args.Length == 3, "Usage: PatchScannerField28 input.exe output.exe [OfflineStartup.dll]");
            string helper = args.Length == 3 ? args[2] : null;
            Require(!File.Exists(args[1]), "Output exists; refusing to overwrite it.");
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(args[0]))
                Require(KnownBuilds.Contains(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "")),
                    "Unknown application build; refusing to patch.");
            using (var app = ModuleDefinition.ReadModule(args[0]))
            using (var source = ModuleDefinition.ReadModule(typeof(PatchScannerField28).Assembly.Location))
            {
                Apply(app, source, helper);
                app.Write(args[1]);
            }
            Verify(args[0], args[1], helper);
#if KEEP_TIME
            Console.WriteLine("PASS: field 28 writes a Float to E230-E231. Keep Time validated before the handshake.");
#else
            Console.WriteLine("PASS: field 28 writes text to E230; 42/43 fields accepted; invalid text causes no writes.");
#endif
            Console.WriteLine("PASS: original field writes, unrelated methods, resources and assembly references preserved.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static MethodDefinition GetHandler(ModuleDefinition app)
    {
        return app.GetType("WindowsApp1.Form2").Methods.Single(method => HandlerNames.Contains(method.Name) &&
            method.HasBody && method.Body.Instructions.Any(item => item.OpCode == OpCodes.Ldlen));
    }

    private static void Apply(ModuleDefinition app, ModuleDefinition source, string helper)
    {
        var handler = GetHandler(app);
        Require(handler.Body.Variables.Count > 1 && handler.Body.Variables[1].VariableType.FullName == "System.String[]",
            "Unexpected barcode array local.");
        var gate = handler.Body.Instructions.Single(item => item.OpCode == OpCodes.Ldc_I4_S &&
            Convert.ToInt32(item.Operand) == 42 && item.Previous.OpCode == OpCodes.Conv_I4 &&
            item.Previous.Previous.OpCode == OpCodes.Ldlen && item.Next.OpCode == OpCodes.Bne_Un);
        var branch = gate.Next;
        var validStart = branch.Next;
        Require(IsHandshakeStart(validStart, 1), "Unexpected start of accepted scan writes.");
        var il = handler.Body.GetILProcessor();
        il.InsertBefore(branch, Instruction.Create(OpCodes.Sub));
        il.InsertBefore(branch, Instruction.Create(OpCodes.Ldc_I4_1));
        branch.OpCode = OpCodes.Bgt_Un; // Unsigned(count - 42) > 1 rejects all other counts.
#if KEEP_TIME
        Require(!String.IsNullOrEmpty(helper), "Keep Time requires the matching scanner helper.");
        using (var support = ModuleDefinition.ReadModule(helper))
        {
            InsertValidation(handler, Hook(app, support, "ValidateKeepTime"), validStart);
            InsertKeepTime(handler, Hook(app, support, "WriteKeepTime"));
            AttachDiagnostics(handler, support);
        }
#else
        InsertValidation(handler, EmbedValidator(app, handler.DeclaringType, source), validStart);
        InsertWrite(handler);
        if (helper != null)
        {
            using (var support = ModuleDefinition.ReadModule(helper)) AttachDiagnostics(handler, support);
        }
#endif
        ExpandShortBranches(handler);
        handler.Body.MaxStackSize = Math.Max(handler.Body.MaxStackSize, 6);
    }

    private static bool IsHandshakeStart(Instruction first, int value)
    {
        return first.OpCode == OpCodes.Ldarg_0 && Calls(first.Next, "get_AxDBCommManager1") &&
            first.Next.Next.OpCode == OpCodes.Ldc_I4_S && Convert.ToInt32(first.Next.Next.Operand) == 12 &&
            first.Next.Next.Next.OpCode == OpCodes.Ldstr && (string)first.Next.Next.Next.Operand == "9003" &&
            first.Next.Next.Next.Next.OpCode == (value == 0 ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1) &&
            Calls(first.Next.Next.Next.Next.Next, "WriteDevice");
    }

    private static bool Calls(Instruction item, string name)
    {
        var method = item.Operand as MethodReference;
        return method != null && method.Name == name && (item.OpCode == OpCodes.Call || item.OpCode == OpCodes.Callvirt);
    }

    private static void InsertValidation(MethodDefinition method, MethodReference validator, Instruction validStart)
    {
        var app = method.Module;
        var form = method.DeclaringType;
        var getLabel = form.Methods.Single(item => item.Name == "get_LabelForm2Ms");
        var getTimer = form.Methods.Single(item => item.Name == "get_Timer1");
        var buffer = form.Fields.Single(item => item.Name == "burcode_readerbuff");
        var textSetter = app.ImportReference(typeof(Control).GetProperty("Text").GetSetMethod());
        var timerSetter = app.ImportReference(typeof(Timer).GetProperty("Enabled").GetSetMethod());
        var code = new[] {
            Instruction.Create(OpCodes.Ldloc_1), Instruction.Create(OpCodes.Ldc_I4_S, (sbyte)27),
            Instruction.Create(OpCodes.Ldelem_Ref), Instruction.Create(OpCodes.Call, validator),
            Instruction.Create(OpCodes.Brtrue, validStart),
            Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Callvirt, getLabel),
            Instruction.Create(OpCodes.Ldstr, ValidationMessage), Instruction.Create(OpCodes.Callvirt, textSetter),
            Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldstr, ""), Instruction.Create(OpCodes.Stfld, buffer),
            Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Callvirt, getTimer),
            Instruction.Create(OpCodes.Ldc_I4_1), Instruction.Create(OpCodes.Callvirt, timerSetter), Instruction.Create(OpCodes.Ret)
        };
        foreach (var item in code) method.Body.GetILProcessor().InsertBefore(validStart, item);
    }

#if KEEP_TIME
    private static void InsertKeepTime(MethodDefinition method, MethodReference writer)
    {
        var target = method.Body.Instructions.Single(item => IsHandshakeStartSafe(item, 0));
        var getter = method.DeclaringType.Methods.Single(item => item.Name == "get_AxDBCommManager1");
        var code = new[] {
            Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Callvirt, getter),
            Instruction.Create(OpCodes.Ldloc_1), Instruction.Create(OpCodes.Ldc_I4_S, (sbyte)27),
            Instruction.Create(OpCodes.Ldelem_Ref), Instruction.Create(OpCodes.Ldarg_0),
            Instruction.Create(OpCodes.Call, writer)
        };
        foreach (var item in code) method.Body.GetILProcessor().InsertBefore(target, item);
    }
#else
    private static void InsertWrite(MethodDefinition method)
    {
        var target = method.Body.Instructions.Single(item => IsHandshakeStartSafe(item, 0));
        var getter = method.DeclaringType.Methods.Single(item => item.Name == "get_AxDBCommManager1");
        var write = (MethodReference)method.Body.Instructions.First(item => Calls(item, "WriteText")).Operand;
        Require(write.Parameters.Count == 4 && write.Parameters[3].ParameterType.FullName == "System.String",
            "Unexpected WriteText contract.");
        var code = new[] {
            Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Callvirt, getter),
            Instruction.Create(OpCodes.Ldc_I4_S, (sbyte)31), Instruction.Create(OpCodes.Ldstr, "230"),
            Instruction.Create(OpCodes.Ldc_I4_S, (sbyte)11), Instruction.Create(OpCodes.Ldloc_1),
            Instruction.Create(OpCodes.Ldc_I4_S, (sbyte)27), Instruction.Create(OpCodes.Ldelem_Ref),
            Instruction.Create(OpCodes.Callvirt, write)
        };
        foreach (var item in code) method.Body.GetILProcessor().InsertBefore(target, item);
    }
#endif

    private static bool IsHandshakeStartSafe(Instruction item, int value)
    {
        var last = item;
        for (int index = 0; index < 5 && last != null; index++) last = last.Next;
        return last != null && IsHandshakeStart(item, value);
    }

    private static MethodDefinition EmbedValidator(ModuleDefinition app, TypeDefinition form, ModuleDefinition support)
    {
        Require(!form.Methods.Any(item => item.Name == ValidatorName), "Field 28 validation already present.");
        var source = support.GetType("ScannerField28Text").Methods.Single(item => item.Name == "IsValid");
        Require(source.Body.ExceptionHandlers.Count == 0, "Unexpected validation exception region.");
        var target = new MethodDefinition(ValidatorName,
            MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, app.TypeSystem.Boolean);
        target.Parameters.Add(new ParameterDefinition("value", ParameterAttributes.None, app.TypeSystem.String));
        target.Body = new MethodBody(target) { InitLocals = source.Body.InitLocals, MaxStackSize = source.Body.MaxStackSize };
        foreach (var local in source.Body.Variables)
            target.Body.Variables.Add(new VariableDefinition(app.ImportReference(local.VariableType)));
        foreach (var item in source.Body.Instructions)
        {
            var copy = Instruction.Create(OpCodes.Nop);
            copy.OpCode = item.OpCode;
            copy.Operand = item.Operand;
            target.Body.Instructions.Add(copy);
        }
        for (int index = 0; index < source.Body.Instructions.Count; index++)
            target.Body.Instructions[index].Operand = CopyOperand(app, source, target, source.Body.Instructions[index].Operand);
        form.Methods.Add(target);
        return target;
    }

    private static object CopyOperand(ModuleDefinition app, MethodDefinition source, MethodDefinition target, object operand)
    {
        var branch = operand as Instruction;
        if (branch != null) return target.Body.Instructions[source.Body.Instructions.IndexOf(branch)];
        var branches = operand as Instruction[];
        if (branches != null) return branches.Select(item => target.Body.Instructions[source.Body.Instructions.IndexOf(item)]).ToArray();
        var local = operand as VariableDefinition;
        if (local != null) return target.Body.Variables[local.Index];
        var parameter = operand as ParameterDefinition;
        if (parameter != null) return target.Parameters[parameter.Index];
        if (operand is MethodReference) return app.ImportReference((MethodReference)operand);
        if (operand is FieldReference) return app.ImportReference((FieldReference)operand);
        if (operand is TypeReference) return app.ImportReference((TypeReference)operand);
        return operand;
    }

    private static void ExpandShortBranches(MethodDefinition method)
    {
        // Long branches avoid displacement overflow after inserting the new write.
        var longCodes = typeof(OpCodes).GetFields().Where(field => field.FieldType == typeof(OpCode))
            .Select(field => (OpCode)field.GetValue(null)).Where(code => code.OperandType == OperandType.InlineBrTarget)
            .ToDictionary(code => code.Name, StringComparer.Ordinal);
        foreach (var item in method.Body.Instructions.Where(item => item.OpCode.OperandType == OperandType.ShortInlineBrTarget))
            item.OpCode = longCodes[item.OpCode.Name.Substring(0, item.OpCode.Name.Length - 2)];
    }

    private static void Verify(string input, string output, string helper)
    {
        using (var expected = ModuleDefinition.ReadModule(input))
        using (var actual = ModuleDefinition.ReadModule(output))
        using (var source = ModuleDefinition.ReadModule(typeof(PatchScannerField28).Assembly.Location))
        {
            Apply(expected, source, helper);
            Require(expected.GetTypes().Select(item => item.FullName).SequenceEqual(actual.GetTypes().Select(item => item.FullName)),
                "Unexpected type changes.");
            Require(expected.AssemblyReferences.Select(item => item.FullName).SequenceEqual(actual.AssemblyReferences.Select(item => item.FullName)),
                "Unexpected assembly references.");
            foreach (var type in expected.GetTypes())
            {
                var same = actual.GetTypes().Single(item => item.FullName == type.FullName);
                Require(type.Methods.Select(item => item.FullName).SequenceEqual(same.Methods.Select(item => item.FullName)),
                    "Unexpected method additions or removals: " + type.FullName);
                foreach (var method in type.Methods.Where(item => item.HasBody))
                    Require(Body(method) == Body(same.Methods.Single(item => item.FullName == method.FullName)),
                        "Unexpected method body: " + method.FullName);
            }
            Require(expected.Resources.Count == actual.Resources.Count, "Resource count changed.");
            foreach (var resource in expected.Resources.OfType<EmbeddedResource>())
                Require(resource.GetResourceData().SequenceEqual(actual.Resources.OfType<EmbeddedResource>()
                    .Single(item => item.Name == resource.Name).GetResourceData()), "Embedded resource changed: " + resource.Name);
            Require(!actual.AssemblyReferences.Any(item => item.Name == typeof(PatchScannerField28).Assembly.GetName().Name),
                "Patch builder became a runtime dependency.");
        }
    }

    private static string Body(MethodDefinition method)
    {
        return method.Body.InitLocals + "|" + string.Join(";", method.Body.Variables.Select(item => item.VariableType.FullName)) + "|" +
            string.Join(";", method.Body.Instructions.Select(item => item.OpCode.Name + ":" + Operand(method, item.Operand))) + "|" +
            string.Join(";", method.Body.ExceptionHandlers.Select(item => item.HandlerType + ":" + item.CatchType + ":" +
                Index(method, item.TryStart) + ":" + Index(method, item.TryEnd) + ":" + Index(method, item.HandlerStart) + ":" +
                Index(method, item.HandlerEnd) + ":" + Index(method, item.FilterStart)));
    }

    private static string Operand(MethodDefinition method, object operand)
    {
        var branch = operand as Instruction;
        if (branch != null) return "@" + Index(method, branch);
        var branches = operand as Instruction[];
        if (branches != null) return string.Join(",", branches.Select(item => Index(method, item).ToString()));
        return Convert.ToString(operand, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static int Index(MethodDefinition method, Instruction instruction)
    {
        return instruction == null ? -1 : method.Body.Instructions.IndexOf(instruction);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

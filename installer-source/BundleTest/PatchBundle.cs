using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class PatchBundle
{
    private const string ExpectedHash = "A048499C20CB0F308BA161798A759345E5F131EBEE8276186ACB9C84DBCC1E8A";
    private const string SupportName = "Anodize.Startup.OfflineStartup";
    private const string VendorConnect = "System.Void AxDATABUILDERAXLibLB.AxDBCommManager::Connect()";
    private const string OriginalLogRoot = @"C:\A-AnoSysData\";

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3) throw new ArgumentException("Usage: PatchBundle input.exe output.exe OfflineStartup.dll");
            if (File.Exists(args[1])) throw new IOException("Output exists; refusing to overwrite it.");
            using (SHA256 hash = SHA256.Create())
            using (FileStream stream = File.OpenRead(args[0]))
                Require(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "") == ExpectedHash,
                    "Unrecognized application build.");
            using (ModuleDefinition app = ModuleDefinition.ReadModule(args[0]))
            using (ModuleDefinition helper = ModuleDefinition.ReadModule(args[2]))
            {
                TypeDefinition support = helper.Types.Single(type => type.FullName == SupportName);
                MethodReference connect = FindHelper(app, support, "Connect", "System.Void",
                    "AxDATABUILDERAXLibLB.AxDBCommManager", "System.Windows.Forms.Form");
                MethodReference offline = FindHelper(app, support, "IsOffline", "System.Boolean", "System.Windows.Forms.Form");
                MethodReference fail = FindHelper(app, support, "Fail", "System.Void", "System.Windows.Forms.Form", "System.Exception");
                MethodReference logRoot = FindHelper(app, support, "GetLogRoot", "System.String");
                PatchLogRoot(app, logRoot);
                TypeDefinition form1 = app.Types.Single(type => type.FullName == "WindowsApp1.Form1");
                TypeDefinition form2 = app.Types.Single(type => type.FullName == "WindowsApp1.Form2");
                MethodDefinition form2Load = form2.Methods.Single(method => method.Name == "Form2_Load");
                PatchConnect(form2Load, connect, offline);
                Wrap(form1.Methods.Single(method => method.Name == "AxDBDeviceManager1_AfterRead"), fail, offline);
                Wrap(form2Load, fail, offline);
                Wrap(form2.Methods.Single(method => method.Name == "Form1_KeyPress"), fail, offline);
                app.Write(args[1]);
            }
            Verify(args[0], args[1]);
            Console.WriteLine("PASS: QR connection routed through shared helper with immediate offline return.");
            Console.WriteLine("PASS: three communication failure boundaries; unrelated methods and all resources preserved.");
            Console.WriteLine("PASS: sole hardcoded log root replaced with the executable-relative helper.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static MethodReference FindHelper(ModuleDefinition app, TypeDefinition support,
        string name, string result, params string[] parameters)
    {
        return app.ImportReference(support.Methods.Single(method => method.Name == name && method.IsPublic &&
            method.IsStatic && method.ReturnType.FullName == result &&
            method.Parameters.Select(parameter => parameter.ParameterType.FullName).SequenceEqual(parameters)));
    }

    private static void PatchConnect(MethodDefinition method, MethodReference connect, MethodReference offline)
    {
        Instruction call = method.Body.Instructions.Single(item => Calls(item, VendorConnect));
        Require(method.Body.Instructions.IndexOf(call) == 2 &&
            method.Body.Instructions[0].OpCode == OpCodes.Ldarg_0 &&
            Calls(method.Body.Instructions[1], "AxDATABUILDERAXLibLB.AxDBCommManager WindowsApp1.Form2::get_AxDBCommManager1()"),
            "Unexpected QR startup sequence: Connect must precede all reads and writes.");
        ILProcessor il = method.Body.GetILProcessor();
        Instruction next = call.Next;
        il.InsertBefore(call, Instruction.Create(OpCodes.Ldarg_0));
        call.OpCode = OpCodes.Call;
        call.Operand = connect;
        // Connect also prepares the peer endpoint. A failed connection must skip all following PLC calls.
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(next, Instruction.Create(OpCodes.Call, offline));
        il.InsertBefore(next, Instruction.Create(OpCodes.Brfalse, next));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ret));
    }

    private static void PatchLogRoot(ModuleDefinition app, MethodReference logRoot)
    {
        MethodDefinition constructor = app.Types.Single(type => type.FullName == "WindowsApp1.SettingClass")
            .Methods.Single(method => method.IsConstructor && !method.IsStatic && method.Parameters.Count == 0);
        Instruction literal = app.GetTypes().SelectMany(type => type.Methods).Where(method => method.HasBody)
            .SelectMany(method => method.Body.Instructions).Single(item =>
                item.OpCode == OpCodes.Ldstr && (string)item.Operand == OriginalLogRoot);
        Require(constructor.Body.Instructions.Contains(literal), "Log root is not in the expected constructor.");
        literal.OpCode = OpCodes.Call;
        literal.Operand = logRoot;
    }

    private static void Wrap(MethodDefinition method, MethodReference fail, MethodReference offline)
    {
        Require(!method.IsStatic && !method.HasGenericParameters && method.ReturnType.MetadataType == MetadataType.Void,
            "Unsupported event handler shape.");
        MethodDefinition core = new MethodDefinition(method.Name + "BundleCore",
            MethodAttributes.Private | MethodAttributes.HideBySig, method.ReturnType);
        foreach (ParameterDefinition parameter in method.Parameters)
            core.Parameters.Add(new ParameterDefinition(parameter.Name, parameter.Attributes, parameter.ParameterType));
        core.Body = new MethodBody(core) { InitLocals = method.Body.InitLocals, MaxStackSize = method.Body.MaxStackSize };
        foreach (VariableDefinition variable in method.Body.Variables) core.Body.Variables.Add(variable);
        foreach (Instruction instruction in method.Body.Instructions)
        {
            ParameterDefinition parameter = instruction.Operand as ParameterDefinition;
            if (parameter != null) instruction.Operand = core.Parameters[parameter.Index];
            core.Body.Instructions.Add(instruction);
        }
        foreach (ExceptionHandler handler in method.Body.ExceptionHandlers) core.Body.ExceptionHandlers.Add(handler);
        method.DeclaringType.Methods.Add(core);
        method.Body = new MethodBody(method) { InitLocals = true, MaxStackSize = Math.Max(2, method.Parameters.Count + 1) };
        TypeReference comException = method.Module.ImportReference(typeof(System.Runtime.InteropServices.COMException));
        VariableDefinition error = new VariableDefinition(comException);
        method.Body.Variables.Add(error);
        ILProcessor il = method.Body.GetILProcessor();
        Instruction start = Instruction.Create(OpCodes.Ldarg_0);
        Instruction caught = Instruction.Create(OpCodes.Stloc, error);
        Instruction end = Instruction.Create(OpCodes.Ret);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, offline);
        il.Emit(OpCodes.Brfalse, start);
        il.Emit(OpCodes.Ret);
        il.Append(start);
        foreach (ParameterDefinition parameter in method.Parameters) il.Emit(OpCodes.Ldarg, parameter);
        il.Emit(OpCodes.Call, core);
        il.Emit(OpCodes.Leave, end);
        il.Append(caught);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldloc, error);
        il.Emit(OpCodes.Call, fail);
        il.Emit(OpCodes.Leave, end);
        il.Append(end);
        method.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
        {
            CatchType = comException, TryStart = start, TryEnd = caught,
            HandlerStart = caught, HandlerEnd = end
        });
        Console.WriteLine("Communication boundary: " + method.FullName);
    }

    private static void Verify(string originalPath, string outputPath)
    {
        using (ModuleDefinition original = ModuleDefinition.ReadModule(originalPath))
        using (ModuleDefinition output = ModuleDefinition.ReadModule(outputPath))
        {
            int wrappers = 0, logRoots = 0;
            foreach (TypeDefinition originalType in original.GetTypes())
            {
                TypeDefinition patchedType = output.GetType(originalType.FullName);
                Require(patchedType != null, "Type missing: " + originalType.FullName);
                foreach (MethodDefinition method in originalType.Methods.Where(item => item.HasBody))
                {
                    MethodDefinition patched = patchedType.Methods.Single(item => item.FullName == method.FullName);
                    MethodDefinition core = patchedType.Methods.SingleOrDefault(item => item.Name == method.Name + "BundleCore");
                    if (core == null)
                    {
                        if (originalType.FullName == "WindowsApp1.SettingClass" && method.IsConstructor &&
                            !method.IsStatic && method.Parameters.Count == 0)
                        {
                            VerifyLogRoot(method, patched);
                            logRoots++;
                        }
                        else Require(BodySignature(method) == BodySignature(patched), "Unrelated method changed: " + method.FullName);
                        continue;
                    }
                    VerifyBoundary(patched);
                    if (originalType.FullName == "WindowsApp1.Form2" && method.Name == "Form2_Load")
                        VerifyLoadCore(method, core);
                    else Require(BodySignature(method) == BodySignature(core), "Original handler changed: " + method.FullName);
                    wrappers++;
                }
            }
            Require(wrappers == 3, "Unexpected number of communication boundaries.");
            Require(logRoots == 1, "Unexpected number of log root patches.");
            Require(original.Resources.Count == output.Resources.Count, "Resource count changed.");
            foreach (EmbeddedResource resource in original.Resources.OfType<EmbeddedResource>())
            {
                EmbeddedResource preserved = output.Resources.OfType<EmbeddedResource>().Single(item => item.Name == resource.Name);
                Require(resource.GetResourceData().SequenceEqual(preserved.GetResourceData()), "Resource changed: " + resource.Name);
            }
        }
    }

    private static void VerifyLogRoot(MethodDefinition original, MethodDefinition patched)
    {
        Instruction[] expected = original.Body.Instructions.ToArray();
        Instruction[] actual = patched.Body.Instructions.ToArray();
        Require(expected.Length == actual.Length, "Settings constructor instruction count changed.");
        int replacements = 0;
        for (int index = 0; index < expected.Length; index++)
        {
            if (expected[index].OpCode == OpCodes.Ldstr && (string)expected[index].Operand == OriginalLogRoot)
            {
                Require(Calls(actual[index], "System.String " + SupportName + "::GetLogRoot()"), "Log root helper missing.");
                replacements++;
            }
            else Require(expected[index].ToString() == actual[index].ToString(), "Unrelated settings constructor instruction changed.");
        }
        Require(replacements == 1, "Unexpected number of log root replacements.");
    }

    private static void VerifyBoundary(MethodDefinition method)
    {
        Require(method.Body.ExceptionHandlers.Count == 1 &&
            method.Body.ExceptionHandlers[0].CatchType.FullName == "System.Runtime.InteropServices.COMException" &&
            method.Body.Instructions.Count(item => CallsName(item, SupportName, "Fail")) == 1 &&
            method.Body.Instructions.Count(item => CallsName(item, SupportName, "IsOffline")) == 1,
            "Communication boundary malformed: " + method.FullName);
    }

    private static void VerifyLoadCore(MethodDefinition original, MethodDefinition core)
    {
        Instruction[] instructions = core.Body.Instructions.ToArray();
        Require(instructions.Length == original.Body.Instructions.Count + 5 &&
            instructions[2].OpCode == OpCodes.Ldarg_0 && CallsName(instructions[3], SupportName, "Connect") &&
            instructions[4].OpCode == OpCodes.Ldarg_0 && CallsName(instructions[5], SupportName, "IsOffline") &&
            instructions[6].OpCode == OpCodes.Brfalse && instructions[6].Operand == instructions[8] &&
            instructions[7].OpCode == OpCodes.Ret && !instructions.Any(item => Calls(item, VendorConnect)),
            "QR startup connection guard malformed.");
        // Normalize branch operands by their position in the preserved suffix rather than byte offsets.
        Require(InstructionSignature(original.Body.Instructions.Skip(3).ToArray()) ==
            InstructionSignature(instructions.Skip(8).ToArray()), "QR startup PLC behavior changed.");
    }

    private static string InstructionSignature(Instruction[] instructions)
    {
        return string.Join(";", instructions.Select(item => item.OpCode.Name + ":" +
            (item.Operand is Instruction ? "branch:" + Array.IndexOf(instructions, (Instruction)item.Operand) : Convert.ToString(item.Operand))));
    }

    private static string BodySignature(MethodDefinition method)
    {
        return method.Body.InitLocals + "|" + string.Join(";", method.Body.Variables.Select(item => item.VariableType.FullName)) + "|" +
            string.Join(";", method.Body.Instructions.Select(item => item.ToString())) + "|" +
            string.Join(";", method.Body.ExceptionHandlers.Select(item => item.HandlerType + ":" + item.CatchType + ":" +
                item.TryStart + ":" + item.TryEnd + ":" + item.HandlerStart + ":" + item.HandlerEnd + ":" + item.FilterStart));
    }

    private static bool Calls(Instruction item, string signature)
    {
        MethodReference method = item.Operand as MethodReference;
        return (item.OpCode == OpCodes.Callvirt || item.OpCode == OpCodes.Call) && method != null && method.FullName == signature;
    }

    private static bool CallsName(Instruction item, string type, string name)
    {
        MethodReference method = item.Operand as MethodReference;
        return (item.OpCode == OpCodes.Callvirt || item.OpCode == OpCodes.Call) && method != null && method.DeclaringType.FullName == type && method.Name == name;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

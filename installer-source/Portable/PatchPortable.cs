using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

// Changes only designer activation and communication exception boundaries in the known build.
internal static class PatchPortable
{
    private const string ExpectedHash = "A048499C20CB0F308BA161798A759345E5F131EBEE8276186ACB9C84DBCC1E8A";
    private const string OcxSetter = "System.Void System.Windows.Forms.AxHost::set_OcxState(System.Windows.Forms.AxHost/State)";
    private const string EnabledSetter = "System.Void System.Windows.Forms.AxHost::set_Enabled(System.Boolean)";
    private const string OriginalLogRoot = @"C:\A-AnoSysData\";

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3)
                throw new ArgumentException("Usage: PatchPortable input.exe output.exe OfflineStartup.dll");
            if (File.Exists(args[1])) throw new IOException("Output exists; refusing to overwrite it.");
            using (SHA256 hash = SHA256.Create())
            using (FileStream stream = File.OpenRead(args[0]))
                Require(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "") == ExpectedHash,
                    "Unrecognized application build.");
            using (ModuleDefinition app = ModuleDefinition.ReadModule(args[0]))
            using (ModuleDefinition helper = ModuleDefinition.ReadModule(args[2]))
            {
                TypeDefinition support = helper.Types.Single(type => type.FullName == "Anodize.Startup.OfflineStartup");
                MethodDefinition failDefinition = support.Methods.Single(method => method.Name == "Fail" &&
                    method.IsPublic && method.IsStatic && method.ReturnType.FullName == "System.Void" &&
                    method.Parameters.Count == 2 && method.Parameters[0].ParameterType.FullName == "System.Windows.Forms.Form" &&
                    method.Parameters[1].ParameterType.FullName == "System.Exception");
                MethodReference fail = app.ImportReference(failDefinition);
                MethodReference offline = app.ImportReference(support.Methods.Single(method => method.Name == "IsOffline"));
                MethodReference logRoot = app.ImportReference(support.Methods.Single(method => method.Name == "GetLogRoot" &&
                    method.IsPublic && method.IsStatic && method.ReturnType.FullName == "System.String" && method.Parameters.Count == 0));
                PatchLogRoot(app, logRoot);
                TypeDefinition form1 = app.Types.Single(type => type.FullName == "WindowsApp1.Form1");
                TypeDefinition form2 = app.Types.Single(type => type.FullName == "WindowsApp1.Form2");
                PatchDesigner(form1.Methods.Single(method => method.Name == "InitializeComponent"));
                PatchDesigner(form2.Methods.Single(method => method.Name == "InitializeComponent"));
                Wrap(form1.Methods.Single(method => method.Name == "AxDBDeviceManager1_AfterRead"), fail, offline);
                Wrap(form2.Methods.Single(method => method.Name == "Form2_Load"), fail, offline);
                Wrap(form2.Methods.Single(method => method.Name == "Form1_KeyPress"), fail, offline);
                app.Write(args[1]);
            }
            Verify(args[0], args[1]);
            Console.WriteLine("PASS: six OcxState blocks removed, six Enabled calls retargeted, three COM boundaries added.");
            Console.WriteLine("PASS: action log root uses LocalAppData; all other method bodies and embedded resources preserved.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void PatchDesigner(MethodDefinition method)
    {
        Instruction[] setters = method.Body.Instructions.Where(item => Calls(item, OcxSetter)).ToArray();
        Instruction[] enabled = method.Body.Instructions.Where(item => Calls(item, EnabledSetter)).ToArray();
        Require(setters.Length == 3 && enabled.Length == 3, "Unexpected designer control count.");
        foreach (Instruction setter in setters)
        {
            int index = method.Body.Instructions.IndexOf(setter);
            Require(index >= 6, "Truncated OcxState expression.");
            Instruction[] block = method.Body.Instructions.Skip(index - 6).Take(7).ToArray();
            MethodReference getter = block[1].Operand as MethodReference;
            Require(block[0].OpCode == OpCodes.Ldarg_0 && block[1].OpCode == OpCodes.Callvirt &&
                getter != null && getter.Name.StartsWith("get_AxDB", StringComparison.Ordinal) &&
                block[2].OpCode == OpCodes.Ldloc_0 && block[3].OpCode == OpCodes.Ldstr &&
                (string)block[3].Operand == getter.Name.Substring(4) + ".OcxState" &&
                Calls(block[4], "System.Object System.Resources.ResourceManager::GetObject(System.String)") &&
                block[5].OpCode == OpCodes.Castclass &&
                ((TypeReference)block[5].Operand).FullName == "System.Windows.Forms.AxHost/State",
                "Unexpected OcxState expression shape.");
            Console.WriteLine(method.DeclaringType.Name + " designer: NOP IL_" + block[0].Offset.ToString("X4") +
                " through IL_" + setter.Offset.ToString("X4"));
            foreach (Instruction instruction in block)
            {
                instruction.OpCode = OpCodes.Nop;
                instruction.Operand = null;
            }
        }
        foreach (Instruction instruction in enabled)
        {
            MethodReference old = (MethodReference)instruction.Operand;
            TypeReference control = new TypeReference("System.Windows.Forms", "Control", method.Module, old.DeclaringType.Scope);
            MethodReference replacement = new MethodReference("set_Enabled", method.Module.TypeSystem.Void, control) { HasThis = true };
            replacement.Parameters.Add(new ParameterDefinition(method.Module.TypeSystem.Boolean));
            Console.WriteLine(method.DeclaringType.Name + " designer: Control.Enabled at IL_" + instruction.Offset.ToString("X4"));
            instruction.Operand = replacement;
        }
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
        MethodDefinition core = new MethodDefinition(method.Name + "PortableCore",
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
        Console.WriteLine("COM failure boundary: " + method.FullName);
    }

    private static void Verify(string originalPath, string outputPath)
    {
        using (ModuleDefinition original = ModuleDefinition.ReadModule(originalPath))
        using (ModuleDefinition output = ModuleDefinition.ReadModule(outputPath))
        {
            int designers = 0, wrappers = 0, logRoots = 0;
            foreach (TypeDefinition originalType in original.Types) VerifyType(originalType, output, ref designers, ref wrappers, ref logRoots);
            Require(designers == 2 && wrappers == 3 && logRoots == 1, "Unexpected number of patched methods.");
            Require(original.Resources.Count == output.Resources.Count, "Resource count changed.");
            foreach (EmbeddedResource resource in original.Resources.OfType<EmbeddedResource>())
            {
                EmbeddedResource preserved = output.Resources.OfType<EmbeddedResource>().Single(item => item.Name == resource.Name);
                Require(resource.GetResourceData().SequenceEqual(preserved.GetResourceData()), "Embedded resource changed: " + resource.Name);
            }
        }
    }

    private static void VerifyType(TypeDefinition originalType, ModuleDefinition output, ref int designers, ref int wrappers, ref int logRoots)
    {
        TypeDefinition patchedType = output.GetType(originalType.FullName);
        Require(patchedType != null, "Type missing: " + originalType.FullName);
        foreach (MethodDefinition originalMethod in originalType.Methods.Where(method => method.HasBody))
        {
            MethodDefinition patched = patchedType.Methods.Single(method => method.FullName == originalMethod.FullName);
            MethodDefinition core = patchedType.Methods.SingleOrDefault(method => method.Name == originalMethod.Name + "PortableCore");
            if (core != null)
            {
                Require(BodySignature(originalMethod) == BodySignature(core), "Original core body changed: " + originalMethod.FullName);
                Require(patched.Body.ExceptionHandlers.Count == 1 &&
                    patched.Body.ExceptionHandlers[0].CatchType.FullName == "System.Runtime.InteropServices.COMException" &&
                    patched.Body.Instructions.Count(item => CallsName(item, "Anodize.Startup.OfflineStartup", "Fail")) == 1 &&
                    patched.Body.Instructions.Count(item => CallsName(item, "Anodize.Startup.OfflineStartup", "IsOffline")) == 1,
                    "Communication boundary malformed.");
                wrappers++;
            }
            else if (originalMethod.Name == "InitializeComponent" &&
                (originalType.FullName == "WindowsApp1.Form1" || originalType.FullName == "WindowsApp1.Form2"))
            {
                Require(!patched.Body.Instructions.Any(item => item.Operand != null &&
                    item.Operand.ToString().Contains("System.Windows.Forms.AxHost")), "ActiveX activation remains.");
                Require(patched.Body.Instructions.Count(item => Calls(item,
                    "System.Void System.Windows.Forms.Control::set_Enabled(System.Boolean)")) == 3, "Enabled call count differs.");
                designers++;
            }
            else if (originalType.FullName == "WindowsApp1.SettingClass" && originalMethod.IsConstructor &&
                !originalMethod.IsStatic && originalMethod.Parameters.Count == 0)
            {
                VerifyLogRoot(originalMethod, patched);
                logRoots++;
            }
            else Require(BodySignature(originalMethod) == BodySignature(patched), "Unrelated method changed: " + originalMethod.FullName);
        }
        foreach (TypeDefinition nested in originalType.NestedTypes) VerifyType(nested, output, ref designers, ref wrappers, ref logRoots);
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
                Require(CallsName(actual[index], "Anodize.Startup.OfflineStartup", "GetLogRoot"), "Log root helper missing.");
                replacements++;
            }
            else Require(expected[index].ToString() == actual[index].ToString(), "Unrelated settings constructor instruction changed.");
        }
        Require(replacements == 1, "Unexpected number of log root replacements.");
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

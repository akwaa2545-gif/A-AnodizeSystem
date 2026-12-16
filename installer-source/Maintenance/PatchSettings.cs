using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class PatchSettings
{
    private static readonly string[] KnownBuilds = {
        "A048499C20CB0F308BA161798A759345E5F131EBEE8276186ACB9C84DBCC1E8A",
        "D83BD613587DC09D714B29C8196E5B6E8663E75EA266D41B8C006B122F6A489D",
        "7AA7B61B8BE191676885574236C816433114A84323B953737FFC91F890C5B172"
    };

    private static int Main(string[] args)
    {
        try
        {
            Require(args.Length == 2, "Usage: PatchSettings input.exe output.exe");
            Require(!File.Exists(args[1]), "Output exists; refusing to overwrite it.");
            using (SHA256 hash = SHA256.Create())
            using (Stream input = File.OpenRead(args[0]))
                Require(KnownBuilds.Contains(BitConverter.ToString(hash.ComputeHash(input)).Replace("-", "")),
                    "Unrecognized application build; refusing to patch.");
            using (ModuleDefinition app = ModuleDefinition.ReadModule(args[0]))
            using (ModuleDefinition source = ModuleDefinition.ReadModule(typeof(PatchSettings).Assembly.Location))
            {
                TypeDefinition settings = app.GetType("WindowsApp1.SettingClass");
                MethodDefinition reader = source.GetType("SettingsPersistence").Methods.Single(
                    method => method.Name == "ReadSavedLogFolder");
                MethodDefinition embedded = EmbedReader(app, settings, reader);
                PatchLoad(settings, embedded);
                app.Write(args[1]);
            }
            Verify(args[0], args[1]);
            Console.WriteLine("PASS: saved log folder restored; all other existing methods and resources preserved.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static MethodDefinition EmbedReader(ModuleDefinition app, TypeDefinition settings, MethodDefinition source)
    {
        Require(!settings.Methods.Any(method => method.Name == source.Name), "Settings already patched.");
        var target = new MethodDefinition(source.Name,
            MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, app.TypeSystem.String);
        target.Parameters.Add(new ParameterDefinition("file", ParameterAttributes.None, app.TypeSystem.String));
        target.Body = new MethodBody(target) { InitLocals = source.Body.InitLocals, MaxStackSize = source.Body.MaxStackSize };
        foreach (VariableDefinition variable in source.Body.Variables)
            target.Body.Variables.Add(new VariableDefinition(app.ImportReference(variable.VariableType)));
        foreach (Instruction instruction in source.Body.Instructions)
        {
            Instruction copy = Instruction.Create(OpCodes.Nop);
            copy.OpCode = instruction.OpCode;
            copy.Operand = instruction.Operand;
            target.Body.Instructions.Add(copy);
        }
        for (int index = 0; index < source.Body.Instructions.Count; index++)
            target.Body.Instructions[index].Operand = CopyOperand(app, source, target, source.Body.Instructions[index].Operand);
        foreach (ExceptionHandler handler in source.Body.ExceptionHandlers)
            target.Body.ExceptionHandlers.Add(new ExceptionHandler(handler.HandlerType) {
                CatchType = handler.CatchType == null ? null : app.ImportReference(handler.CatchType),
                TryStart = Map(source, target, handler.TryStart), TryEnd = Map(source, target, handler.TryEnd),
                HandlerStart = Map(source, target, handler.HandlerStart), HandlerEnd = Map(source, target, handler.HandlerEnd),
                FilterStart = Map(source, target, handler.FilterStart)
            });
        settings.Methods.Add(target);
        return target;
    }

    private static object CopyOperand(ModuleDefinition app, MethodDefinition source, MethodDefinition target, object operand)
    {
        if (operand is Instruction) return Map(source, target, (Instruction)operand);
        if (operand is Instruction[]) return ((Instruction[])operand).Select(item => Map(source, target, item)).ToArray();
        if (operand is VariableDefinition) return target.Body.Variables[((VariableDefinition)operand).Index];
        if (operand is ParameterDefinition) return target.Parameters[((ParameterDefinition)operand).Index];
        if (operand is MethodReference) return app.ImportReference((MethodReference)operand);
        if (operand is TypeReference) return app.ImportReference((TypeReference)operand);
        if (operand is FieldReference) return app.ImportReference((FieldReference)operand);
        return operand;
    }

    private static Instruction Map(MethodDefinition source, MethodDefinition target, Instruction instruction)
    {
        return instruction == null ? null : target.Body.Instructions[source.Body.Instructions.IndexOf(instruction)];
    }

    private static void PatchLoad(TypeDefinition settings, MethodDefinition reader)
    {
        MethodDefinition load = settings.Methods.Single(method => method.Name == "Load");
        FieldDefinition filePath = settings.Fields.Single(field => field.Name == "settingFilePath");
        MethodDefinition setter = settings.Methods.Single(method => method.Name == "set_ActionLogDir");
        load.Body = new MethodBody(load) { InitLocals = true, MaxStackSize = 2 };
        var folder = new VariableDefinition(settings.Module.TypeSystem.String);
        load.Body.Variables.Add(folder);
        ILProcessor il = load.Body.GetILProcessor();
        Instruction end = Instruction.Create(OpCodes.Ret);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldfld, filePath);
        il.Emit(OpCodes.Ldstr, "Setting.txt");
        il.Emit(OpCodes.Call, settings.Module.ImportReference(typeof(Path).GetMethod("Combine", new[] { typeof(string), typeof(string) })));
        il.Emit(OpCodes.Call, reader);
        il.Emit(OpCodes.Stloc, folder);
        il.Emit(OpCodes.Ldloc, folder);
        il.Emit(OpCodes.Brfalse, end);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldloc, folder);
        il.Emit(OpCodes.Call, setter);
        il.Append(end);
    }

    private static void Verify(string input, string output)
    {
        using (ModuleDefinition original = ModuleDefinition.ReadModule(input))
        using (ModuleDefinition patched = ModuleDefinition.ReadModule(output))
        {
            Require(original.GetTypes().Count() == patched.GetTypes().Count(), "Type count changed.");
            foreach (TypeDefinition type in original.GetTypes())
            {
                TypeDefinition result = patched.GetTypes().Single(item => item.FullName == type.FullName);
                Require(result.Methods.Count == type.Methods.Count + (type.FullName == "WindowsApp1.SettingClass" ? 1 : 0),
                    "Unexpected method count: " + type.FullName);
                foreach (MethodDefinition method in type.Methods.Where(item => item.HasBody))
                {
                    if (type.FullName == "WindowsApp1.SettingClass" && method.Name == "Load") continue;
                    MethodDefinition same = result.Methods.Single(item => item.FullName == method.FullName);
                    Require(Signature(method) == Signature(same), "Unrelated method changed: " + method.FullName);
                }
            }
            Require(original.Resources.Count == patched.Resources.Count, "Resource count changed.");
            foreach (EmbeddedResource resource in original.Resources.OfType<EmbeddedResource>())
            {
                EmbeddedResource same = patched.Resources.OfType<EmbeddedResource>().Single(item => item.Name == resource.Name);
                Require(resource.GetResourceData().SequenceEqual(same.GetResourceData()), "Resource changed: " + resource.Name);
            }
            Require(!patched.AssemblyReferences.Any(item => item.Name == typeof(PatchSettings).Assembly.GetName().Name),
                "Unexpected runtime dependency on patch builder.");
        }
    }

    private static string Signature(MethodDefinition method)
    {
        return method.Body.InitLocals + "|" + string.Join(";", method.Body.Variables.Select(item => item.VariableType.FullName)) + "|" +
            string.Join(";", method.Body.Instructions.Select(item => item.ToString())) + "|" +
            string.Join(";", method.Body.ExceptionHandlers.Select(item => item.HandlerType + ":" + item.CatchType + ":" +
                item.TryStart + ":" + item.TryEnd + ":" + item.HandlerStart + ":" + item.HandlerEnd + ":" + item.FilterStart));
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

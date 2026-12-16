using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

// Add window icons to the existing builds without changing machine or settings logic.
internal static class PatchAppLogo
{
    private const string IconResource = "Anodize.AppIcon.ico";
    private static readonly string[] Forms = { "WindowsApp1.Form1", "WindowsApp1.Form2", "WindowsApp1.SystemSetDialog" };
    private static readonly string[] KnownBuilds = {
        "338E9CEF2C02725D18D1E044524FF0F108005C822A8FE84D4C577E95C659CAA5",
        "2B4BA024AB9C7CC58F90A615891C806BF0CC5E368CBB2FF0D8AA105562C8BE76",
        "E858164E747EF09F4C0657081442E52975FA76691082DCBBAA54911A35EC8055"
    };

    private static int Main(string[] args)
    {
        try
        {
            Require(args.Length == 3, "Usage: PatchAppLogo input.exe output.exe app.ico");
            Require(!File.Exists(args[1]), "Output exists; refusing to overwrite it.");
            using (SHA256 hash = SHA256.Create())
            using (Stream input = File.OpenRead(args[0]))
                Require(KnownBuilds.Contains(BitConverter.ToString(hash.ComputeHash(input)).Replace("-", "")),
                    "Unrecognized application build; refusing to patch.");
            byte[] icon = File.ReadAllBytes(args[2]);
            using (var stream = new MemoryStream(icon))
            using (var validation = new System.Drawing.Icon(stream))
                Require(validation.Width > 0, "Invalid app icon.");
            using (ModuleDefinition app = ModuleDefinition.ReadModule(args[0]))
            using (ModuleDefinition support = ModuleDefinition.ReadModule(typeof(PatchAppLogo).Assembly.Location))
            {
                Require(!app.Resources.Any(resource => resource.Name == IconResource), "Logo already embedded.");
                app.Resources.Add(new EmbeddedResource(IconResource, ManifestResourceAttributes.Private, icon));
                TypeDefinition helper = EmbedHelper(app, support.GetType("Anodize.Branding.AppLogo"));
                MethodDefinition apply = helper.Methods.Single(method => method.Name == "Apply");
                foreach (string name in Forms) PatchConstructor(app.GetType(name), apply);
                app.Write(args[1]);
            }
            Verify(args[0], args[1], icon);
            Console.WriteLine("PASS: three form icons added; all other logic and original resources preserved.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static void PatchConstructor(TypeDefinition form, MethodDefinition apply)
    {
        Require(form != null, "Expected form is missing.");
        MethodDefinition constructor = form.Methods.Single(method => method.IsConstructor && !method.IsStatic);
        Instruction initializer = constructor.Body.Instructions.Single(item => item.OpCode == OpCodes.Call &&
            item.Operand is MethodReference && ((MethodReference)item.Operand).DeclaringType.FullName == form.FullName &&
            ((MethodReference)item.Operand).Name == "InitializeComponent");
        Instruction next = initializer.Next;
        Require(next != null && constructor.Body.ExceptionHandlers.Count == 0, "Unexpected constructor shape.");
        var instructions = new[] {
            Instruction.Create(OpCodes.Ldarg_0),
            Instruction.Create(OpCodes.Call, apply)
        };
        foreach (Instruction instruction in instructions) constructor.Body.GetILProcessor().InsertBefore(next, instruction);
        constructor.Body.MaxStackSize = Math.Max(3, constructor.Body.MaxStackSize);
    }

    private static void Verify(string input, string output, byte[] icon)
    {
        using (ModuleDefinition original = ModuleDefinition.ReadModule(input))
        using (ModuleDefinition patched = ModuleDefinition.ReadModule(output))
        using (ModuleDefinition support = ModuleDefinition.ReadModule(typeof(PatchAppLogo).Assembly.Location))
        {
            Require(original.GetTypes().Count() + 1 == patched.GetTypes().Count(), "Type count changed.");
            int changes = 0;
            foreach (TypeDefinition type in original.GetTypes())
            {
                TypeDefinition result = patched.GetTypes().Single(item => item.FullName == type.FullName);
                Require(type.Methods.Count == result.Methods.Count, "Method count changed.");
                foreach (MethodDefinition method in type.Methods.Where(item => item.HasBody))
                {
                    MethodDefinition same = result.Methods.Single(item => item.FullName == method.FullName);
                    if (Forms.Contains(type.FullName) && method.IsConstructor && !method.IsStatic)
                    { VerifyConstructor(method, same); changes++; }
                    else Require(Body(method) == Body(same), "Unrelated method changed: " + method.FullName);
                }
            }
            Require(changes == 3 && patched.Resources.Count == original.Resources.Count + 1, "Unexpected patch scope.");
            foreach (EmbeddedResource resource in original.Resources.OfType<EmbeddedResource>())
            {
                EmbeddedResource same = patched.Resources.OfType<EmbeddedResource>().Single(item => item.Name == resource.Name);
                Require(resource.GetResourceData().SequenceEqual(same.GetResourceData()), "Original resource changed: " + resource.Name);
            }
            Require(((EmbeddedResource)patched.Resources.Single(item => item.Name == IconResource)).GetResourceData().SequenceEqual(icon),
                "Embedded icon differs from supplied asset.");
            Require(!patched.AssemblyReferences.Any(reference => reference.Name == typeof(PatchAppLogo).Assembly.GetName().Name),
                "Unexpected dependency on patch builder.");
            TypeDefinition expectedHelper = support.GetType("Anodize.Branding.AppLogo");
            TypeDefinition actualHelper = patched.GetType(expectedHelper.FullName);
            Require(actualHelper.Fields.Select(field => field.FullName + field.Attributes).SequenceEqual(
                expectedHelper.Fields.Select(field => field.FullName + field.Attributes)), "Logo helper fields changed.");
            Require(actualHelper.Methods.Count == expectedHelper.Methods.Count, "Logo helper method count changed.");
            foreach (MethodDefinition method in expectedHelper.Methods)
                Require(Body(method) == Body(actualHelper.Methods.Single(item => item.FullName == method.FullName)),
                    "Logo helper implementation changed: " + method.FullName);
        }
    }

    private static void VerifyConstructor(MethodDefinition original, MethodDefinition patched)
    {
        Instruction[] before = original.Body.Instructions.ToArray();
        Instruction[] after = patched.Body.Instructions.ToArray();
        int insertion = Array.FindIndex(before, item => item.Operand is MethodReference &&
            ((MethodReference)item.Operand).Name == "InitializeComponent") + 1;
        Require(insertion > 0 && after.Length == before.Length + 2, "Unexpected constructor instructions.");
        Require(after[insertion].OpCode == OpCodes.Ldarg_0 &&
            after[insertion + 1].OpCode == OpCodes.Call &&
            ((MethodReference)after[insertion + 1].Operand).FullName == "System.Void Anodize.Branding.AppLogo::Apply(System.Windows.Forms.Form)",
            "Unexpected icon-loading sequence.");
        Instruction[] unchanged = after.Take(insertion).Concat(after.Skip(insertion + 2)).ToArray();
        Require(before.Select(Text).SequenceEqual(unchanged.Select(Text)), "Other constructor logic changed.");
    }

    private static string Text(Instruction instruction)
    {
        return instruction.OpCode.Name + " " + instruction.Operand;
    }

    private static TypeDefinition EmbedHelper(ModuleDefinition app, TypeDefinition source)
    {
        Require(app.GetType(source.FullName) == null, "Logo helper already present.");
        var target = new TypeDefinition(source.Namespace, source.Name, source.Attributes, app.ImportReference(source.BaseType));
        foreach (FieldDefinition field in source.Fields)
            target.Fields.Add(new FieldDefinition(field.Name, field.Attributes, app.ImportReference(field.FieldType)));
        foreach (MethodDefinition method in source.Methods)
        {
            var copy = new MethodDefinition(method.Name, method.Attributes, app.ImportReference(method.ReturnType));
            foreach (ParameterDefinition parameter in method.Parameters)
                copy.Parameters.Add(new ParameterDefinition(parameter.Name, parameter.Attributes, app.ImportReference(parameter.ParameterType)));
            target.Methods.Add(copy);
        }
        app.Types.Add(target);
        foreach (MethodDefinition method in source.Methods)
            CopyBody(app, source, target, method, target.Methods.Single(item => item.FullName == method.FullName));
        return target;
    }

    private static void CopyBody(ModuleDefinition app, TypeDefinition sourceType, TypeDefinition targetType,
        MethodDefinition source, MethodDefinition target)
    {
        target.Body = new MethodBody(target) { InitLocals = source.Body.InitLocals, MaxStackSize = source.Body.MaxStackSize };
        foreach (VariableDefinition variable in source.Body.Variables)
            target.Body.Variables.Add(new VariableDefinition(app.ImportReference(variable.VariableType)));
        foreach (Instruction item in source.Body.Instructions)
        {
            Instruction copy = Instruction.Create(OpCodes.Nop);
            copy.OpCode = item.OpCode; copy.Operand = item.Operand;
            target.Body.Instructions.Add(copy);
        }
        for (int index = 0; index < source.Body.Instructions.Count; index++)
            target.Body.Instructions[index].Operand = CopyOperand(app, sourceType, targetType, source, target,
                source.Body.Instructions[index].Operand);
        foreach (ExceptionHandler handler in source.Body.ExceptionHandlers)
            target.Body.ExceptionHandlers.Add(new ExceptionHandler(handler.HandlerType) {
                CatchType = handler.CatchType == null ? null : app.ImportReference(handler.CatchType),
                TryStart = Map(source, target, handler.TryStart), TryEnd = Map(source, target, handler.TryEnd),
                HandlerStart = Map(source, target, handler.HandlerStart), HandlerEnd = Map(source, target, handler.HandlerEnd),
                FilterStart = Map(source, target, handler.FilterStart)
            });
    }

    private static object CopyOperand(ModuleDefinition app, TypeDefinition sourceType, TypeDefinition targetType,
        MethodDefinition source, MethodDefinition target, object operand)
    {
        if (operand is Instruction) return Map(source, target, (Instruction)operand);
        if (operand is Instruction[]) return ((Instruction[])operand).Select(item => Map(source, target, item)).ToArray();
        if (operand is VariableDefinition) return target.Body.Variables[((VariableDefinition)operand).Index];
        if (operand is ParameterDefinition) return target.Parameters[((ParameterDefinition)operand).Index];
        var method = operand as MethodReference;
        if (method != null) return method.DeclaringType.FullName == sourceType.FullName
            ? targetType.Methods.Single(item => item.FullName == method.FullName) : app.ImportReference(method);
        var field = operand as FieldReference;
        if (field != null) return field.DeclaringType.FullName == sourceType.FullName
            ? targetType.Fields.Single(item => item.Name == field.Name) : app.ImportReference(field);
        if (operand is TypeReference) return app.ImportReference((TypeReference)operand);
        return operand;
    }

    private static Instruction Map(MethodDefinition source, MethodDefinition target, Instruction instruction)
    {
        return instruction == null ? null : target.Body.Instructions[source.Body.Instructions.IndexOf(instruction)];
    }

    private static string Body(MethodDefinition method)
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

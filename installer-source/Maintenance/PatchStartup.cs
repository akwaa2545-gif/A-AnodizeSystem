using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class PatchStartup
{
    private const string ExpectedHash = "F7B7C4515201A4F398D2E806B06C548532192A9CA1E0F0CD96E881C75CD82AD0";

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3) throw new ArgumentException("Usage: PatchStartup original.exe patched.exe OfflineStartup.dll");
            if (File.Exists(args[1])) throw new IOException("Output already exists; refusing to overwrite it.");
            using (SHA256 hash = SHA256.Create())
            using (FileStream input = File.OpenRead(args[0]))
            {
                string actual = BitConverter.ToString(hash.ComputeHash(input)).Replace("-", "");
                if (actual != ExpectedHash) throw new InvalidOperationException("Unrecognized app build; refusing to patch.");
            }
            using (ModuleDefinition app = ModuleDefinition.ReadModule(args[0]))
            using (ModuleDefinition helper = ModuleDefinition.ReadModule(args[2]))
            {
                TypeDefinition form = app.Types.Single(type => type.FullName == "WindowsApp1.Form1");
                TypeDefinition support = helper.Types.Single(type => type.FullName == "Anodize.Startup.OfflineStartup");
                MethodReference connect = app.ImportReference(support.Methods.Single(method => method.Name == "Connect"));
                MethodReference isOffline = app.ImportReference(support.Methods.Single(method => method.Name == "IsOffline"));
                PatchConnect(form.Methods.Single(method => method.Name == "Form1_Load"), connect);
                Guard(form.Methods.Single(method => method.Name == "AxDBDeviceManager1_AfterRead"), isOffline);
                Guard(form.Methods.Single(method => method.Name == "Button2_Click"), isOffline);
                app.Write(args[1]);
            }
            Console.WriteLine("Patched startup and added offline polling / QR guards.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void PatchConnect(MethodDefinition load, MethodReference replacement)
    {
        Instruction call = load.Body.Instructions.Single(instruction =>
            instruction.OpCode == OpCodes.Callvirt && instruction.Operand is MethodReference &&
            ((MethodReference)instruction.Operand).FullName ==
                "System.Void AxDATABUILDERAXLibLB.AxDBCommManager::Connect()");
        load.Body.GetILProcessor().InsertBefore(call, Instruction.Create(OpCodes.Ldarg_0));
        call.OpCode = OpCodes.Call;
        call.Operand = replacement;
    }

    private static void Guard(MethodDefinition method, MethodReference isOffline)
    {
        if (method.ReturnType.MetadataType != MetadataType.Void || method.IsStatic)
            throw new InvalidOperationException("Guard requires an instance void method.");
        ILProcessor il = method.Body.GetILProcessor();
        Instruction first = method.Body.Instructions[0];
        il.InsertBefore(first, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(first, Instruction.Create(OpCodes.Call, isOffline));
        il.InsertBefore(first, Instruction.Create(OpCodes.Brfalse, first));
        il.InsertBefore(first, Instruction.Create(OpCodes.Ret));
    }
}

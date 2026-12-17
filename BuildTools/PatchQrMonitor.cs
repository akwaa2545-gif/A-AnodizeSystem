using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static partial class PatchScannerField28
{
    private static MethodReference Hook(ModuleDefinition app, ModuleDefinition support, string name)
    {
        string type = name == "AttachMain" || name == "AttachScanner" || name == "Preview" ? "QrMonitor" : "QrScanner";
        return app.ImportReference(support.GetType("Anodize.Startup." + type).Methods.Single(
            method => method.Name == name && method.IsStatic && method.IsPublic));
    }

    private static void AttachDiagnostics(MethodDefinition handler, ModuleDefinition support)
    {
        var app = handler.Module;
        var form = handler.DeclaringType;
        Require(app.AssemblyReferences.Any(a => a.Name == "OfflineStartup" && a.FullName == support.Assembly.FullName),
            "QR tracing requires the matching startup assembly.");
        bool managed = handler.Name == "Form1_KeyPressPortableCore";
        Require(handler.Name == "Form1_KeyPressBundleCore" || managed, "QR tracing requires a wrapped scanner.");
        Require(support.GetType("Anodize.Startup.QrScanner").Methods.Any(m => m.Name == "CheckReadback") == managed,
            "Wrong QR helper edition for this application.");
        var buffer = form.Fields.Single(f => f.Name == "burcode_readerbuff");
        var getter = form.Methods.Single(m => m.Name == "get_AxDBCommManager1");
        var main = app.GetType("WindowsApp1.Form1").Methods.Single(m => m.Name == "Form1_Load");
        var load = form.Methods.Single(m => m.Name == "Form2_Load");
        var timer = form.Methods.Single(m => m.Name == "Timer1_Tick");
        AddFormHook(main, main.Body.Instructions.First(), Hook(app, support, "AttachMain"), null);
        AddFormHook(load, load.Body.Instructions.First(), Hook(app, support, "AttachScanner"), null);
        AddFormHook(timer, timer.Body.Instructions.First(), Hook(app, support, "Timeout"), buffer);
        var append = handler.Body.Instructions.Single(i => i.OpCode == OpCodes.Stind_Ref);
        AddFormHook(handler, append.Next, Hook(app, support, "Preview"), buffer);
        var invalid = handler.Body.Instructions.Single(i => i.OpCode == OpCodes.Ldstr && (string)i.Operand == ValidationMessage);
        var il = handler.Body.GetILProcessor();
        var reject = invalid.Next.Next;
        il.InsertBefore(reject, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(reject, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(reject, Instruction.Create(OpCodes.Callvirt, getter));
        il.InsertBefore(reject, Instruction.Create(OpCodes.Call, Hook(app, support, "RejectText")));
        // A modal dialog may remain alive after Close. Do not time out the completed scan.
        var close = handler.Body.Instructions.Single(i => Calls(i, "Close"));
        Require(close.Next.OpCode == OpCodes.Br || close.Next.OpCode == OpCodes.Br_S, "Unexpected QR close path.");
        il.InsertBefore(close, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(close, Instruction.Create(OpCodes.Ldstr, ""));
        il.InsertBefore(close, Instruction.Create(OpCodes.Stfld, buffer));
        close.Next.OpCode = OpCodes.Ret;
        close.Next.Operand = null;
        TraceCalls(handler, support, buffer);
        TraceFailure(form.Methods.Single(m => m.Name == "Form1_KeyPress"), support, getter, buffer);
    }

    private static void AddFormHook(MethodDefinition method, Instruction before, MethodReference hook, FieldDefinition buffer)
    {
        var il = method.Body.GetILProcessor();
        il.InsertBefore(before, Instruction.Create(OpCodes.Ldarg_0));
        if (buffer != null)
        {
            il.InsertBefore(before, Instruction.Create(OpCodes.Ldarg_0));
            il.InsertBefore(before, Instruction.Create(OpCodes.Ldfld, buffer));
        }
        il.InsertBefore(before, Instruction.Create(OpCodes.Call, hook));
    }

    private static void TraceCalls(MethodDefinition handler, ModuleDefinition support, FieldDefinition buffer)
    {
        var app = handler.Module;
        var il = handler.Body.GetILProcessor();
        var instructions = handler.Body.Instructions.ToArray();
        Require(instructions.Count(i => Calls(i, "ReadDevice")) == 1 &&
#if KEEP_TIME
            instructions.Count(i => Calls(i, "WriteText")) == 6 &&
            instructions.Count(i => Calls(i, "WriteKeepTime")) == 1 &&
#else
            instructions.Count(i => Calls(i, "WriteText")) == 7 &&
#endif
            instructions.Count(i => Calls(i, "WriteDevice")) == 13, "Unexpected QR call sites.");
        foreach (var call in instructions.Where(i => Calls(i, "ReadDevice") || Calls(i, "WriteDevice") || Calls(i, "WriteText")))
        {
            string name = ((MethodReference)call.Operand).Name;
            il.InsertBefore(call, Instruction.Create(OpCodes.Ldarg_0));
            if (name == "ReadDevice")
            {
                il.InsertBefore(call, Instruction.Create(OpCodes.Ldarg_2));
                il.InsertBefore(call, Instruction.Create(OpCodes.Ldarg_0));
#if KEEP_TIME
                il.InsertBefore(call, Instruction.Create(OpCodes.Ldflda, buffer));
#else
                il.InsertBefore(call, Instruction.Create(OpCodes.Ldfld, buffer));
#endif
            }
            call.OpCode = OpCodes.Call;
            call.Operand = Hook(app, support, name == "ReadDevice" ? "Gate" : name);
        }
        // Preserve the original action log in the app, keep simulator data in its own folder.
        foreach (var call in instructions.Where(i => Calls(i, "ActionLogSave")))
        {
            il.InsertBefore(call, Instruction.Create(OpCodes.Dup));
            il.InsertBefore(call, Instruction.Create(OpCodes.Ldarg_0));
            il.InsertBefore(call, Instruction.Create(OpCodes.Call, Hook(app, support, "NumericWarning")));
            il.InsertBefore(call, Instruction.Create(OpCodes.Brtrue, call));
            il.InsertBefore(call, Instruction.Create(OpCodes.Pop));
            il.InsertBefore(call, Instruction.Create(OpCodes.Br, call.Next));
        }
    }

    private static void TraceFailure(MethodDefinition wrapper, ModuleDefinition support,
        MethodDefinition getter, FieldDefinition buffer)
    {
        var il = wrapper.Body.GetILProcessor();
        var region = wrapper.Body.ExceptionHandlers.Single();
        var error = wrapper.Body.Variables.Single();
        var next = region.HandlerStart.Next;
        Require(region.HandlerStart.OpCode == OpCodes.Stloc && region.HandlerStart.Operand == error &&
            region.CatchType.FullName == "System.Runtime.InteropServices.COMException", "Unexpected QR failure boundary.");
        // Log non-COM failures too, then rethrow. Only COM failures enter the existing offline path.
        var com = region.CatchType;
        error.VariableType = region.CatchType = wrapper.Module.ImportReference(typeof(Exception));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(next, Instruction.Create(OpCodes.Callvirt, getter));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldfld, buffer));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldloc, error));
        il.InsertBefore(next, Instruction.Create(OpCodes.Call, Hook(wrapper.Module, support, "Failed")));
        il.InsertBefore(next, Instruction.Create(OpCodes.Ldloc, error));
        il.InsertBefore(next, Instruction.Create(OpCodes.Isinst, com));
        il.InsertBefore(next, Instruction.Create(OpCodes.Brtrue, next));
        il.InsertBefore(next, Instruction.Create(OpCodes.Rethrow));
    }
}

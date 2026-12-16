using System;
using System.Reflection;

internal static class BundleLauncherTests
{
    private sealed class CurrentContract
    {
        public const string BundleModeContract = "ANODIZE_PLC_MODE_V1";
    }

    private sealed class WrongContract
    {
        public const string BundleModeContract = "old";
    }

    private sealed class FakeDevices
    {
        public event EventHandler AfterRead;
        public void Raise() { if (AfterRead != null) AfterRead(this, EventArgs.Empty); }
    }

    private sealed class FakeForm
    {
        public int Calls;
        public void Callback(object sender, EventArgs args) { Calls++; }
    }

    public static int Main()
    {
        try
        {
            Equal("Offline", BundleLauncher.ParseMode(new string[0]));
            Equal("Offline", BundleLauncher.ParseMode(new[] { "--offline" }));
            Equal("Online", BundleLauncher.ParseMode(new[] { "--online" }));
            Equal("SelfTestOffline", BundleLauncher.ParseMode(new[] { "--self-test-offline" }));
            Equal("SelfTestLoopback", BundleLauncher.ParseMode(new[] { "--self-test-loopback" }));
            Equal("SelfTestOnlineConnect", BundleLauncher.ParseMode(new[] { "--self-test-online-connect" }));
            Throws(delegate { BundleLauncher.ParseMode(new[] { "--other" }); });
            Throws(delegate { BundleLauncher.ParseMode(new[] { "--online", "--offline" }); });
            Throws(delegate { BundleLauncher.ParseMode(null); });
            BundleLauncher.ValidateContract(typeof(CurrentContract));
            Throws(delegate { BundleLauncher.ValidateContract(typeof(WrongContract)); });
            Throws(delegate { BundleLauncher.ValidateContract(typeof(string)); });
            TestDiagnosticModes();
            TestCallbackRemoval();
            Console.WriteLine("PASS: launcher modes, contract validation and fail-closed diagnostic callback removal");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void TestDiagnosticModes()
    {
        string mode, peer;
        BundleLauncher.SelectEnvironment("Online", out mode, out peer);
        Equal("Online", mode);
        Equal(null, peer);
        BundleLauncher.SelectEnvironment("SelfTestOnlineConnect", out mode, out peer);
        Equal("Online", mode);
        Equal("10.249.166.12:8500", peer);
        BundleLauncher.SelectEnvironment("SelfTestLoopback", out mode, out peer);
        Equal("Online", mode);
        Equal("127.0.0.1:0", peer);
        BundleLauncher.SelectEnvironment("SelfTestOffline", out mode, out peer);
        Equal("Offline", mode);
        Equal(null, peer);
        Throws(delegate { BundleLauncher.SelectEnvironment("Unknown", out mode, out peer); });
    }

    private static void TestCallbackRemoval()
    {
        var devices = new FakeDevices();
        var form = new FakeForm();
        MethodInfo callback = typeof(FakeForm).GetMethod("Callback");
        devices.AfterRead += form.Callback;
        BundleLauncher.DetachAfterRead(devices, form, callback);
        devices.Raise();
        if (form.Calls != 0) throw new Exception("Detached callback was invoked");
        BundleLauncher.VerifyAfterReadDetached(devices);
        Throws(delegate { BundleLauncher.DetachAfterRead(devices, form, callback); });
        devices.AfterRead += form.Callback;
        devices.AfterRead += delegate { };
        Throws(delegate { BundleLauncher.DetachAfterRead(devices, form, callback); });
        Throws(delegate { BundleLauncher.VerifyAfterReadDetached(devices); });
    }

    private static void Equal(string expected, string actual)
    {
        if (expected != actual) throw new Exception("Expected " + expected + ", actual " + actual);
    }

    private static void Throws(Action action)
    {
        try { action(); }
        catch (ArgumentException) { return; }
        catch (InvalidOperationException) { return; }
        throw new Exception("Expected validation failure");
    }
}

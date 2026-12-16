using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal static class BundleLauncher
{
    private const string Peer = "10.249.166.12:8500";

    [STAThread]
    public static int Main(string[] args)
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        bool selfTest = args != null && args.Length == 1 &&
            (args[0] == "--self-test-offline" || args[0] == "--self-test-loopback" ||
             args[0] == "--self-test-online-connect");
        try
        {
            string mode = ParseMode(args);
            if (IntPtr.Size != 4) throw new InvalidOperationException("This launcher must run as a 32-bit process.");
            return Run(root, mode);
        }
        catch (Exception error)
        {
            while (error is TargetInvocationException && error.InnerException != null)
                error = error.InnerException;
            string log = Path.Combine(root, "BundleLaunch-error.txt");
            string detail = "The application could not start.\r\n" + error.Message;
            try
            {
                File.WriteAllText(log, DateTime.UtcNow.ToString("o") + Environment.NewLine + error, Encoding.UTF8);
                detail += "\r\n\r\nDetails: " + log;
            }
            catch (Exception logError)
            {
                detail += "\r\n\r\nThe error report could not be written: " + logError.Message;
            }
            if (selfTest) Console.Error.WriteLine(detail);
            else MessageBox.Show(detail, "A-Anodize startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    internal static string ParseMode(string[] args)
    {
        if (args == null) throw new ArgumentNullException("args");
        if (args.Length == 0) return "Offline";
        if (args.Length == 1 && args[0] == "--offline") return "Offline";
        if (args.Length == 1 && args[0] == "--online") return "Online";
        if (args.Length == 1 && args[0] == "--self-test-offline") return "SelfTestOffline";
        if (args.Length == 1 && args[0] == "--self-test-loopback") return "SelfTestLoopback";
        if (args.Length == 1 && args[0] == "--self-test-online-connect") return "SelfTestOnlineConnect";
        throw new ArgumentException("Usage: BundleLauncher.exe [--offline | --online | --self-test-offline | --self-test-loopback | --self-test-online-connect]. The default is offline.");
    }

    internal static void SelectEnvironment(string mode, out string selectedMode, out string selectedPeer)
    {
        selectedPeer = null;
        if (mode == "Offline" || mode == "SelfTestOffline") selectedMode = "Offline";
        else if (mode == "Online")
        {
            selectedMode = "Online";
        }
        else if (mode == "SelfTestOnlineConnect")
        {
            selectedMode = "Online";
            selectedPeer = Peer;
        }
        else if (mode == "SelfTestLoopback")
        {
            selectedMode = "Online";
            selectedPeer = "127.0.0.1:0";
        }
        else throw new ArgumentException("Unrecognized launch mode.", "mode");
    }

    internal static void ValidateContract(Type helper)
    {
        FieldInfo marker = helper == null ? null : helper.GetField("BundleModeContract", BindingFlags.Public | BindingFlags.Static);
        if (marker == null || !marker.IsLiteral || marker.FieldType != typeof(string) ||
            !String.Equals(marker.GetRawConstantValue() as string, "ANODIZE_PLC_MODE_V1", StringComparison.Ordinal))
            throw new InvalidOperationException("OfflineStartup.dll does not support safe bundle mode selection. Use the complete matching bundle.");
    }

    private static int Run(string root, string mode)
    {
        string previousMode = Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE");
        string previousPeer = Environment.GetEnvironmentVariable("ANODIZE_PLC_PEER");
        string previousDirectory = Environment.CurrentDirectory;
        try
        {
            string selectedMode, selectedPeer;
            SelectEnvironment(mode, out selectedMode, out selectedPeer);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", selectedMode);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_PEER", selectedPeer);
            Environment.CurrentDirectory = root;
            using (var activation = new ActivationScope(root))
            {
                Assembly helper = Assembly.LoadFrom(Path.Combine(root, "OfflineStartup.dll"));
                ValidateContract(helper.GetType("Anodize.Startup.OfflineStartup", false));
                Assembly app = Assembly.LoadFrom(Path.Combine(root, "WindowsApp1.exe"));
                if (mode == "SelfTestOffline") return TestOfflineLoad(app, root);
                if (mode == "SelfTestLoopback") return TestLoopbackLoad(app, helper, root);
                if (mode == "SelfTestOnlineConnect") return TestOnlineConnect(app, root);
                MethodInfo main = app.EntryPoint;
                if (main == null || !main.IsStatic || main.GetParameters().Length != 1 ||
                    main.GetParameters()[0].ParameterType != typeof(string[]))
                    throw new InvalidOperationException("Unrecognized application entry point.");
                // Execute the existing application on this STA thread, under this activation context.
                object result = main.Invoke(null, new object[] { new string[0] });
                return result is int ? (int)result : 0;
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", previousMode);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_PEER", previousPeer);
            Environment.CurrentDirectory = previousDirectory;
        }
    }

    private static int TestOfflineLoad(Assembly app, string root)
    {
        string reportPath = Path.Combine(root, "BundleOfflineTest-report.txt");
        using (var report = new StreamWriter(reportPath, false))
        {
            report.AutoFlush = true;
            report.WriteLine("Offline bundle startup self-test. No Show, message pump, or online mode.");
            if (Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE") != "Offline")
                throw new InvalidOperationException("Offline test mode was not established.");
            using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
            {
                report.WriteLine("Form1 constructed; invoking Form1_Load.");
                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                MethodInfo load = form.GetType().GetMethod("Form1_Load", flags);
                if (load == null) throw new InvalidOperationException("The expected Form1_Load handler is missing.");
                load.Invoke(form, new object[] { form, EventArgs.Empty });
                report.WriteLine("Form1_Load returned; checking state.");
                object communication = form.GetType().GetProperty("AxDBCommManager1", flags).GetValue(form, null);
                bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
                Control[] qr = form.Controls.Find("Button2", true);
                if (form.Visible || connected || form.Text.IndexOf("OFFLINE", StringComparison.OrdinalIgnoreCase) < 0 ||
                    qr.Length != 1 || qr[0].Enabled)
                    throw new InvalidOperationException("Offline startup did not leave an invisible, disconnected form with OFFLINE title and disabled QR button.");
                report.WriteLine("Title=" + form.Text);
                report.WriteLine("Visible=" + form.Visible + "; PLC Active=" + connected + "; QR Enabled=" + qr[0].Enabled);
                report.WriteLine("PASS: actual Form1_Load completed in explicit offline mode.");
            }
        }
        return 0;
    }

    private static int TestLoopbackLoad(Assembly app, Assembly helper, string root)
    {
        using (var report = new StreamWriter(Path.Combine(root, "BundleLoopbackTest-report.txt"), false))
        {
            report.AutoFlush = true;
            report.WriteLine("Loopback-only failure-path test: 127.0.0.1:0. No machine endpoint, Show or message pump.");
            if (Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE") != "Online" ||
                Environment.GetEnvironmentVariable("ANODIZE_PLC_PEER") != "127.0.0.1:0")
                throw new InvalidOperationException("Loopback test environment was not established.");
            MethodInfo isOffline = helper.GetType("Anodize.Startup.OfflineStartup", true).GetMethod("IsOffline");
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (string name in new[] { "Form1", "Form2" })
            {
                using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1." + name, true)))
                {
                    report.WriteLine(name + " constructed; invoking Load against loopback only.");
                    form.GetType().GetMethod(name + "_Load", flags).Invoke(form, new object[] { form, EventArgs.Empty });
                    object communication = form.GetType().GetProperty("AxDBCommManager1", flags).GetValue(form, null);
                    string actualPeer = (string)communication.GetType().GetProperty("Peer").GetValue(communication, null);
                    bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
                    bool offline = (bool)isOffline.Invoke(null, new object[] { form });
                    report.WriteLine(name + " peer=" + actualPeer + "; Active=" + connected + "; Offline=" + offline);
                    if (form.Visible || actualPeer != "127.0.0.1:0" || connected || !offline)
                        throw new InvalidOperationException("Loopback failure did not leave " + name + " safely offline.");
                    if (name == "Form1")
                        form.GetType().GetMethod("AxDBDeviceManager1_AfterRead", flags).Invoke(form, new object[] { form, EventArgs.Empty });
                    else
                        form.GetType().GetMethod("Form1_KeyPress", flags).Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                    report.WriteLine(name + " guarded callback returned without exception.");
                }
            }
            report.WriteLine("PASS: both forms use loopback override and safely guard callbacks after connection failure.");
        }
        return 0;
    }

    internal static void DetachAfterRead(object devices, object receiver, MethodInfo callback)
    {
        if (devices == null || receiver == null || callback == null)
            throw new ArgumentException("The expected device manager and callback are required.");
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        EventInfo eventInfo = devices.GetType().GetEvent("AfterRead", flags);
        FieldInfo backing = devices.GetType().GetField("AfterRead", flags);
        if (eventInfo == null || eventInfo.EventHandlerType != typeof(EventHandler) ||
            backing == null || backing.FieldType != typeof(EventHandler))
            throw new InvalidOperationException("Cannot verify the AfterRead event implementation; refusing live test.");
        var expected = (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), receiver, callback);
        var existing = (EventHandler)backing.GetValue(devices);
        if (existing == null || existing.GetInvocationList().Length != 1 || !existing.Equals(expected))
            throw new InvalidOperationException("Unexpected AfterRead subscribers; refusing live test.");
        eventInfo.RemoveEventHandler(devices, expected);
        VerifyAfterReadDetached(devices);
    }

    internal static void VerifyAfterReadDetached(object devices)
    {
        FieldInfo backing = devices.GetType().GetField("AfterRead", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (backing == null || backing.FieldType != typeof(EventHandler) || backing.GetValue(devices) != null)
            throw new InvalidOperationException("AfterRead callback isolation could not be verified; refusing live test.");
    }

    // The caller must enforce a process timeout around this no-message-pump diagnostic.
    private static int TestOnlineConnect(Assembly app, string root)
    {
        using (var report = new StreamWriter(Path.Combine(root, "BundleOnlineConnectTest-report.txt"), false))
        {
            report.AutoFlush = true;
            report.WriteLine("Read-only online connection diagnostic. No Show, message pump or business callbacks.");
            if (Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE") != "Online" ||
                Environment.GetEnvironmentVariable("ANODIZE_PLC_PEER") != Peer)
                throw new InvalidOperationException("Online diagnostic environment was not established.");
            try
            {
                using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
                {
                    var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                    object devices = form.GetType().GetProperty("AxDBDeviceManager1", flags).GetValue(form, null);
                    object communication = form.GetType().GetProperty("AxDBCommManager1", flags).GetValue(form, null);
                    DetachAfterRead(devices, form, form.GetType().GetMethod("AxDBDeviceManager1_AfterRead", flags));
                    report.WriteLine("Expected AfterRead handler removed and empty subscriber field verified before Load.");
                    if (form.Visible || (bool)communication.GetType().GetProperty("Active").GetValue(communication, null))
                        throw new InvalidOperationException("Unexpected visible form or pre-existing connection.");
                    MethodInfo disconnect = communication.GetType().GetMethod("Disconnect", Type.EmptyTypes);
                    MethodInfo read = communication.GetType().GetMethod("ReadDevice");
                    MethodInfo load = form.GetType().GetMethod("Form1_Load", flags);
                    if (disconnect == null || read == null || load == null)
                        throw new InvalidOperationException("Required diagnostic methods were not found.");
                    try
                    {
                        report.WriteLine("Invoking actual Form1_Load for " + Peer + ".");
                        load.Invoke(form, new object[] { form, EventArgs.Empty });
                        VerifyAfterReadDetached(devices);
                        bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
                        string actualPeer = (string)communication.GetType().GetProperty("Peer").GetValue(communication, null);
                        report.WriteLine("Active=" + connected + "; Peer=" + actualPeer);
                        if (form.Visible || !connected || actualPeer != Peer)
                            throw new InvalidOperationException("The intended online connection was not established.");
                        object deviceKind = Enum.Parse(read.GetParameters()[0].ParameterType, "DKV7KXYM_D");
                        object value = read.Invoke(communication, new object[] { deviceKind, "00091" });
                        report.WriteLine("Single explicit ReadDevice(DKV7KXYM_D, 00091) = " + value);
                    }
                    finally
                    {
                        disconnect.Invoke(communication, null);
                        bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
                        report.WriteLine("Disconnect completed; Active=" + connected);
                        if (connected) throw new InvalidOperationException("The diagnostic connection remained active after Disconnect.");
                    }
                }
                report.WriteLine("PASS: connected, read one status register and disconnected without application write callbacks.");
            }
            catch (Exception error)
            {
                report.WriteLine("FAIL: " + error);
                throw;
            }
        }
        return 0;
    }

    private sealed class ActivationScope : IDisposable
    {
        private IntPtr context = new IntPtr(-1);
        private UIntPtr cookie;
        private bool active;
        private bool disposed;
        private readonly string previousDllDirectory;

        public ActivationScope(string root)
        {
            var previous = new StringBuilder(32768);
            uint length = GetDllDirectory((uint)previous.Capacity, previous);
            if (length >= previous.Capacity) throw new InvalidOperationException("The existing DLL search path is too long.");
            previousDllDirectory = previous.Length == 0 ? null : previous.ToString();
            try
            {
                if (!SetDllDirectory(Path.Combine(root, "KeyenceRuntime")))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "Cannot select the bundled runtime directory.");
                var configuration = new ACTCTX();
                configuration.cbSize = Marshal.SizeOf(typeof(ACTCTX));
                configuration.lpSource = Path.Combine(root, "KeyenceRuntime.manifest");
                context = CreateActCtx(ref configuration);
                if (context == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error(), "Cannot load the bundled COM manifest.");
                if (!ActivateActCtx(context, out cookie)) throw new Win32Exception(Marshal.GetLastWin32Error(), "Cannot activate the bundled COM manifest.");
                active = true;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            int error = 0;
            if (active && !DeactivateActCtx(0, cookie)) error = Marshal.GetLastWin32Error();
            if (context != new IntPtr(-1)) ReleaseActCtx(context);
            if (!SetDllDirectory(previousDllDirectory) && error == 0) error = Marshal.GetLastWin32Error();
            if (error != 0) throw new Win32Exception(error, "Could not restore the process activation context or DLL search path.");
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ACTCTX
    {
        public int cbSize;
        public uint dwFlags;
        public string lpSource;
        public ushort wProcessorArchitecture;
        public ushort wLangId;
        public string lpAssemblyDirectory;
        public IntPtr lpResourceName;
        public string lpApplicationName;
        public IntPtr hModule;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateActCtx(ref ACTCTX context);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ActivateActCtx(IntPtr context, out UIntPtr cookie);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeactivateActCtx(uint flags, UIntPtr cookie);
    [DllImport("kernel32.dll")]
    private static extern void ReleaseActCtx(IntPtr context);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SetDllDirectory(string path);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetDllDirectory(uint length, StringBuilder path);
}

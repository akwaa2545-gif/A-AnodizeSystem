using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class PortableLauncher
{
    [STAThread]
    private static int Main(string[] args)
    {
#if ONLINE
        const string mode = "Online";
#else
        const string mode = "Offline";
#endif
        try
        {
            if (args.Length > 1 || (args.Length == 1 && args[0] != "--check" &&
                args[0] != "--check-silent" && args[0] != "--check-offline"))
                throw new ArgumentException("Supported options: --check, --check-silent, --check-offline");
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            string application = Path.Combine(directory, "WindowsApp1.exe");
            string controls = Path.Combine(directory, "AxInterop.DATABUILDERAXLibLB.dll");
            RequireFile(application);
            RequireFile(Path.Combine(directory, "Interop.DATABUILDERAXLibLB.dll"));
            RequireFile(Path.Combine(directory, "OfflineStartup.dll"));
            RequireFile(controls);
            Type manager = Assembly.LoadFrom(controls).GetType("AxDATABUILDERAXLibLB.AxDBCommManager", true);
            FieldInfo contract = manager.GetField("LibraryFreeContract", BindingFlags.Public | BindingFlags.Static);
            if (contract == null || (string)contract.GetRawConstantValue() != "ANODIZE_HOSTLINK_V1")
                throw new InvalidDataException("The managed host-link driver is missing. This package is incomplete.");
            string message = "PASS: " + mode + " managed host-link files are present.";
            if (args.Length == 1 && args[0] == "--check-offline")
            {
                CheckOfflineStartup(application);
                TryRecord("PASS: original app opened in Offline mode with managed controls.");
                return 0;
            }
            if (args.Length == 1)
            {
                TryRecord(message);
                if (args[0] == "--check")
                    MessageBox.Show(message, "A-Anodize " + mode, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }
            var launch = new ProcessStartInfo(application) {
                WorkingDirectory = directory,
                UseShellExecute = false
            };
            launch.EnvironmentVariables["ANODIZE_PLC_MODE"] = mode;
            using (Process child = Process.Start(launch))
            {
                if (child == null) throw new InvalidOperationException("Windows did not start the application.");
                TryRecord("Started " + mode + " process " + child.Id + "; PLC connection is not yet verified.");
            }
            return 0;
        }
        catch (Exception error)
        {
            string detail = "FAIL: " + mode + " launcher: " + error;
            TryRecord(detail);
            if (args.Length != 1 || (args[0] != "--check-silent" && args[0] != "--check-offline"))
                MessageBox.Show(detail, "A-Anodize " + mode, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    private static void RequireFile(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Required program file is missing.", path);
    }

    private static void CheckOfflineStartup(string application)
    {
        string previous = Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE");
        try
        {
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Offline");
            Assembly app = Assembly.LoadFrom(application);
            using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
            {
                MethodInfo load = form.GetType().GetMethod("Form1_Load",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (load == null) throw new MissingMethodException("The original Form1_Load handler is missing.");
                try { load.Invoke(form, new object[] { form, EventArgs.Empty }); }
                catch (TargetInvocationException error) { throw error.InnerException ?? error; }
                if (form.Controls.Find("OfflineStatus", true).Length != 1)
                    throw new InvalidOperationException("The original app did not enter Offline mode.");
                object communication = form.GetType().GetProperty("AxDBCommManager1",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(form, null);
                if ((bool)communication.GetType().GetProperty("Active").GetValue(communication, null))
                    throw new InvalidOperationException("The Offline app unexpectedly connected to a PLC.");
                Control[] qr = form.Controls.Find("Button2", true);
                if (qr.Length != 1 || qr[0].Enabled)
                    throw new InvalidOperationException("The Offline app left QR controls enabled.");
            }
        }
        finally { Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", previous); }
    }

    private static void Record(string message)
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "A-AnodizeSystem", "Diagnostics");
        Directory.CreateDirectory(folder);
        File.AppendAllText(Path.Combine(folder, "LibraryFreeLauncher.log"),
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
    }

    private static void TryRecord(string message)
    {
        try { Record(message); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

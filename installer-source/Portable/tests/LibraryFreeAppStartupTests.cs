using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class LibraryFreeAppStartupTests
{
    [STAThread]
    private static int Main()
    {
        Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Offline");
        string root = AppDomain.CurrentDomain.BaseDirectory;
        Assembly app = Assembly.LoadFrom(Path.Combine(root, "WindowsApp1.exe"));
        object settings = Activator.CreateInstance(app.GetType("WindowsApp1.SettingClass", true));
        string logFolder = (string)settings.GetType().GetProperty("ActionLogDir").GetValue(settings, null);
        if (logFolder != Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "A-AnodizeSystem", "Data") + Path.DirectorySeparatorChar)
            throw new Exception("Action log folder is not portable: " + logFolder);
        using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
        {
            object communication = form.GetType().GetProperty("AxDBCommManager1",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(form, null);
            if (communication is AxHost) throw new Exception("Vendor ActiveX control is still used.");
            try
            {
                form.GetType().GetMethod("Form1_Load", BindingFlags.Instance |
                    BindingFlags.Public | BindingFlags.NonPublic).Invoke(form, new object[] { form, EventArgs.Empty });
            }
            catch (TargetInvocationException error)
            {
                throw new Exception("Offline app startup failed", error.InnerException);
            }
            bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
            Control[] qr = form.Controls.Find("Button2", true);
            if (form.Visible || connected || qr.Length != 1 || qr[0].Enabled ||
                form.Controls.Find("OfflineStatus", true).Length != 1)
                throw new Exception("The original UI did not safely enter library-free Offline mode.");
            Console.WriteLine("PASS: original app loaded with managed controls, no KV COM+, and safe Offline state.");
        }
        return 0;
    }
}

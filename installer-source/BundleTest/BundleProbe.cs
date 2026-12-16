using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using DATABUILDERAXLibLB;

internal static class BundleProbe
{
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

    [STAThread]
    public static int Main()
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        IntPtr context = new IntPtr(-1);
        UIntPtr cookie = UIntPtr.Zero;
        bool active = false;
        int result = 1;
        var previousDirectory = new StringBuilder(32768);
        GetDllDirectory((uint)previousDirectory.Capacity, previousDirectory);
        using (var report = new StreamWriter(Path.Combine(root, "BundleProbe-report.txt"), false))
        {
            try
            {
                report.AutoFlush = true;
                report.WriteLine("Registration-free COM feasibility proof on licensed installed PC only.");
                report.WriteLine("Process bits: " + (IntPtr.Size * 8));
                if (IntPtr.Size != 4) throw new InvalidOperationException("The proof must run as x86.");
                if (!SetDllDirectory(Path.Combine(root, "KeyenceRuntime")))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                var config = new ACTCTX();
                config.cbSize = Marshal.SizeOf(typeof(ACTCTX));
                config.lpSource = Path.Combine(root, "KeyenceRuntime.manifest");
                context = CreateActCtx(ref config);
                if (context == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error(), "CreateActCtx failed");
                if (!ActivateActCtx(context, out cookie)) throw new Win32Exception(Marshal.GetLastWin32Error(), "ActivateActCtx failed");
                active = true;
                report.WriteLine("Activation context active.");
                InspectForms(root, report);
                ConvertFloat(report);
                result = ReportModules(root, report) ? 0 : 2;
                report.WriteLine(result == 0 ? "PASS: tested activation uses bundled KEYENCE modules." : "FAIL: installed KEYENCE native module was loaded.");
            }
            catch (Exception error)
            {
                report.WriteLine("FAIL: " + error);
                ReportModules(root, report);
            }
            finally
            {
                if (active && !DeactivateActCtx(0, cookie)) report.WriteLine("DeactivateActCtx failed: " + Marshal.GetLastWin32Error());
                if (context != new IntPtr(-1)) ReleaseActCtx(context);
                SetDllDirectory(previousDirectory.Length == 0 ? null : previousDirectory.ToString());
            }
        }
        Console.WriteLine(File.ReadAllText(Path.Combine(root, "BundleProbe-report.txt")));
        return result;
    }

    private static void InspectForms(string root, TextWriter report)
    {
        Assembly app = Assembly.LoadFrom(Path.Combine(root, "WindowsApp1.exe"));
        foreach (string name in new[] { "WindowsApp1.Form1", "WindowsApp1.Form2" })
        {
            using (var form = (Form)Activator.CreateInstance(app.GetType(name, true)))
            {
                PropertyInfo property = form.GetType().GetProperty("AxDBCommManager1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                object communication = property.GetValue(form, null);
                bool connected = (bool)communication.GetType().GetProperty("Active").GetValue(communication, null);
                report.WriteLine(name + " constructed. Visible=" + form.Visible + "; PLC Active=" + connected);
                if (connected || form.Visible) throw new InvalidOperationException("Unexpected active connection or visible form.");
                // Form.Load, Show, Connect and the WinForms message pump are deliberately never invoked.
                if (!ReportModules(root, report))
                    throw new InvalidOperationException("Live form loaded a nonlocal KEYENCE module or did not activate local DataBuilderAx.ocx.");
            }
        }
    }

    private static void ConvertFloat(TextWriter report)
    {
        var converter = new DBValueConverterExClass();
        try
        {
            int low, high;
            converter.FloatToWValue(-1f, out low, out high);
            float actual;
            converter.WValueToFloat(low, high, out actual);
            report.WriteLine("Converter: -1 -> " + low + ", " + high + " -> " + actual);
            if (low != 0 || high != 49024 || actual != -1f) throw new InvalidOperationException("Conversion mismatch.");
        }
        finally { Marshal.FinalReleaseComObject(converter); }
    }

    private static bool ReportModules(string root, TextWriter report)
    {
        bool valid = true;
        bool localActiveX = false;
        var vendorNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string file in Directory.GetFiles(Path.Combine(root, "KeyenceRuntime")))
            if (Path.GetExtension(file).Equals(".dll", StringComparison.OrdinalIgnoreCase) ||
                Path.GetExtension(file).Equals(".ocx", StringComparison.OrdinalIgnoreCase))
                vendorNames.Add(Path.GetFileName(file));
        using (Process process = Process.GetCurrentProcess())
        {
            foreach (ProcessModule module in process.Modules)
            {
                string path = module.FileName;
                string company = module.FileVersionInfo.CompanyName ?? "";
                bool bundled = path.StartsWith(root, StringComparison.OrdinalIgnoreCase);
                bool keyence = vendorNames.Contains(module.ModuleName) || path.IndexOf("KEYENCE", StringComparison.OrdinalIgnoreCase) >= 0 || company.IndexOf("KEYENCE", StringComparison.OrdinalIgnoreCase) >= 0;
                string name = module.ModuleName.ToLowerInvariant();
                bool cpp = name.StartsWith("msvcr") || name.StartsWith("msvcp") || name.StartsWith("vcruntime") || name.StartsWith("mfc") || name.StartsWith("atl") || name.StartsWith("ucrt");
                if (bundled || keyence || cpp) report.WriteLine((cpp ? "C++ RUNTIME " : "MODULE ") + path + " | " + company);
                if (keyence && !bundled) valid = false;
                if (bundled && name == "databuilderax.ocx") localActiveX = true;
            }
        }
        if (!localActiveX) report.WriteLine("FAIL: bundled DataBuilderAx.ocx is not loaded.");
        return valid && localActiveX;
    }
}

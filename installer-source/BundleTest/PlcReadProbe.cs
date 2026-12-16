using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using DATABUILDERAXLibLB;

// A single read through the bundled KEYENCE library. No app forms, triggers,
// device managers, or application callbacks are created.
internal static class PlcReadProbe
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ActCtx
    {
        public int Size;
        public uint Flags;
        public string Source;
        public ushort ProcessorArchitecture;
        public ushort Language;
        public string AssemblyDirectory;
        public IntPtr ResourceName;
        public string ApplicationName;
        public IntPtr Module;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateActCtx(ref ActCtx context);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ActivateActCtx(IntPtr context, out UIntPtr cookie);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeactivateActCtx(uint flags, UIntPtr cookie);
    [DllImport("kernel32.dll")]
    private static extern void ReleaseActCtx(IntPtr context);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SetDllDirectory(string path);

    [STAThread]
    private static int Main()
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        string reportPath = Path.Combine(root, "PlcReadProbe-report.txt");
        IntPtr context = new IntPtr(-1);
        UIntPtr cookie = UIntPtr.Zero;
        bool active = false;
        DBCommManagerClass communication = null;
        bool connected = false;
        int result = 1;
        using (var report = new StreamWriter(reportPath, false))
        {
            report.AutoFlush = true;
            report.WriteLine("Read-only bundled KEYENCE probe. No app forms or write calls.");
            try
            {
                if (IntPtr.Size != 4) throw new InvalidOperationException("x86 is required.");
                if (!SetDllDirectory(Path.Combine(root, "KeyenceRuntime")))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                var settings = new ActCtx();
                settings.Size = Marshal.SizeOf(typeof(ActCtx));
                settings.Source = Path.Combine(root, "KeyenceRuntime.manifest");
                context = CreateActCtx(ref settings);
                if (context == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error(), "Manifest load failed.");
                if (!ActivateActCtx(context, out cookie)) throw new Win32Exception(Marshal.GetLastWin32Error(), "Manifest activation failed.");
                active = true;
                communication = new DBCommManagerClass();
                communication.PLC = DBPlcId.DBPLC_DKV7K_XYM;
                communication.Peer = "10.249.166.12:8500";
                report.WriteLine("Connecting to " + communication.Peer);
                communication.Connect();
                connected = true;
                report.WriteLine("Connected; Active=" + communication.Active);
                if (!communication.Active) throw new IOException("The library did not report an active connection.");
                int value = communication.ReadDevice(DBPlcDevice.DKV7KXYM_D, "00091");
                report.WriteLine("Read-only D91=" + value);
                report.WriteLine("PASS: bundled KEYENCE library connected and read D91.");
                result = 0;
            }
            catch (Exception error)
            {
                report.WriteLine("FAIL: " + error);
            }
            finally
            {
                if (communication != null)
                {
                    if (connected)
                    {
                        try { communication.Disconnect(); }
                        catch (Exception error) { report.WriteLine("Disconnect error: " + error.Message); result = 1; }
                    }
                    Marshal.FinalReleaseComObject(communication);
                }
                if (active && !DeactivateActCtx(0, cookie))
                {
                    report.WriteLine("Activation cleanup failed: " + Marshal.GetLastWin32Error());
                    result = 1;
                }
                if (context != new IntPtr(-1)) ReleaseActCtx(context);
                SetDllDirectory(null);
            }
        }
        return result;
    }
}

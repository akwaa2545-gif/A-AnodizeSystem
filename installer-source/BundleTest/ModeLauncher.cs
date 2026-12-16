using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

#if ONLINE && OFFLINE
#error Select exactly one launcher mode.
#endif
#if !ONLINE && !OFFLINE
#error Select exactly one launcher mode.
#endif

internal static class ModeLauncher
{
#if ONLINE
    private const string Mode = "--online";
#else
    private const string Mode = "--offline";
#endif

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 0) throw new ArgumentException("This launcher does not take arguments.");
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string core = Path.Combine(folder, "BundleLauncher.exe");
            if (!File.Exists(core)) throw new FileNotFoundException("BundleLauncher.exe is missing from this folder.", core);
            var start = new ProcessStartInfo(core, Mode);
            start.WorkingDirectory = folder;
            start.UseShellExecute = false;
            using (Process launched = Process.Start(start))
                if (launched == null) throw new IOException("The application could not be started.");
            return 0;
        }
        catch (Exception error)
        {
            string name = Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetExecutingAssembly().Location);
            MessageBox.Show(error.Message, name + " launch error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}

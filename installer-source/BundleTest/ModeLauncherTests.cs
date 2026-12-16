using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

internal static class ModeLauncherTests
{
    private static int Main(string[] args)
    {
        if (args.Length == 1 && (args[0] == "--offline" || args[0] == "--online"))
        {
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ModeCapture.txt"),
                args[0] + Environment.NewLine + Environment.CurrentDirectory);
            return 0;
        }

        string root = Path.Combine(Path.GetTempPath(), "AnodizeModeTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.Copy(System.Reflection.Assembly.GetExecutingAssembly().Location,
                Path.Combine(root, "BundleLauncher.exe"));
            Check(root, "A-Anodize-Offline.exe", "--offline");
            Check(root, "A-Anodize-Online.exe", "--online");
            Console.WriteLine("PASS: separate EXEs select their named mode and use their own folder");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL: " + error);
            return 1;
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    private static void Check(string root, string name, string expectedMode)
    {
        File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name), Path.Combine(root, name));
        string capture = Path.Combine(root, "ModeCapture.txt");
        if (File.Exists(capture)) File.Delete(capture);
        var start = new ProcessStartInfo(Path.Combine(root, name));
        start.WorkingDirectory = Path.GetTempPath();
        start.UseShellExecute = false;
        using (Process launcher = Process.Start(start))
        {
            if (launcher == null || !launcher.WaitForExit(10000) || launcher.ExitCode != 0)
                throw new Exception(name + " did not start its core launcher.");
        }
        for (int attempt = 0; attempt < 200 && !File.Exists(capture); attempt++) Thread.Sleep(50);
        if (!File.Exists(capture)) throw new Exception(name + " did not reach the core launcher.");
        string[] lines = File.ReadAllLines(capture);
        if (lines.Length != 2 || lines[0] != expectedMode ||
            !String.Equals(Path.GetFullPath(lines[1]), Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase))
            throw new Exception(name + " selected the wrong mode or working folder.");
    }
}

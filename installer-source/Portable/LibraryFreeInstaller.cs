using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

internal static class LibraryFreeInstaller
{
    private static readonly string[] Files = {
        "WindowsApp1.exe", "WindowsApp1.exe.config",
        "Interop.DATABUILDERAXLibLB.dll", "AxInterop.DATABUILDERAXLibLB.dll",
        "OfflineStartup.dll", "A-Anodize-Offline.exe", "A-Anodize-Online.exe",
        "HostLinkReadProbe.exe", "README.txt"
    };

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--test-install")
        {
            try { Install(args[1], Console.WriteLine); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL: " + error); return 1; }
        }
        if (args.Length != 0) return 2;
        Application.EnableVisualStyles();
        Application.Run(new InstallerForm());
        return 0;
    }

    internal static string DefaultTarget
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
#if KEEP_TIME
            "A-AnodizeSystem-LibraryFree-KeepTime"); }
#else
            "A-AnodizeSystem-LibraryFree-QR-View2"); }
#endif
    }

    internal static void Install(string destination, Action<string> output)
    {
        if (String.IsNullOrWhiteSpace(destination) || !Path.IsPathRooted(destination))
            throw new ArgumentException("Choose a full destination path.", "destination");
        string target = Path.GetFullPath(destination);
        if (Path.GetPathRoot(target).TrimEnd(Path.DirectorySeparatorChar).Equals(
            target.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a folder, not a drive root.", "destination");
        if (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
            throw new IOException("Destination is not empty. Choose a new folder so existing files stay untouched.");
        var report = new StringBuilder();
        Action<string> log = delegate(string line) { report.AppendLine(line); if (output != null) output(line); };
        log("A-Anodize library-free setup - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        log("Destination: " + target);
        try
        {
            using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
            {
                if (payload == null) throw new InvalidDataException("Installer payload is missing.");
                using (var archive = new ZipArchive(payload, ZipArchiveMode.Read))
                {
                    Dictionary<string, ZipArchiveEntry> entries = Preflight(archive);
                    Directory.CreateDirectory(target);
                    foreach (string name in Files)
                    {
                        string path = Path.Combine(target, name);
                        using (Stream source = entries[name].Open())
                        using (var destinationFile = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                            source.CopyTo(destinationFile);
                        if (new FileInfo(path).Length != entries[name].Length)
                            throw new InvalidDataException("Incomplete extraction: " + name);
                        log("Installed " + name);
                    }
                }
            }
            CheckLauncher(Path.Combine(target, "A-Anodize-Offline.exe"));
            CheckLauncher(Path.Combine(target, "A-Anodize-Online.exe"));
            CheckOfflineStartup(Path.Combine(target, "A-Anodize-Offline.exe"));
            log("PASS: managed driver files, launchers and original Offline startup checked.");
            log("The original PLC needs host-link access at 192.168.251.1:8501 for Online mode.");
            log("Run HostLinkReadProbe.exe on the real PC before using Online mode.");
        }
        catch (Exception error)
        {
            log("FAIL: " + error.Message);
            throw;
        }
        finally
        {
            string logPath = Directory.Exists(target) ? Path.Combine(target, "Install-log.txt") :
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "A-Anodize-LibraryFree-Installer-last.log");
            try { File.WriteAllText(logPath, report.ToString()); }
            catch (Exception error) { if (output != null) output("Could not save installation log: " + error.Message); }
        }
    }

    private static Dictionary<string, ZipArchiveEntry> Preflight(ZipArchive archive)
    {
        const string prefix = "LibraryFreeCandidate/";
        var expected = new HashSet<string>(Files, StringComparer.OrdinalIgnoreCase);
        var result = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
        long total = 0;
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string path = entry.FullName.Replace('\\', '/');
            if (!path.StartsWith(prefix, StringComparison.Ordinal) || path.EndsWith("/", StringComparison.Ordinal))
                throw new InvalidDataException("Unexpected payload entry: " + path);
            string name = path.Substring(prefix.Length);
            if (name.IndexOf('/') >= 0 || !expected.Contains(name) || result.ContainsKey(name) ||
                entry.Length < 1 || entry.Length > 10000000)
                throw new InvalidDataException("Unexpected payload file: " + path);
            total += entry.Length;
            if (total > 30000000) throw new InvalidDataException("Payload is too large.");
            result.Add(name, entry);
        }
        if (result.Count != Files.Length || expected.Any(name => !result.ContainsKey(name)))
            throw new InvalidDataException("Installer payload is incomplete.");
        return result;
    }

    private static void CheckLauncher(string file)
    {
        RunCheck(file, "--check-silent", "Launcher file check failed", 10000);
    }

    private static void CheckOfflineStartup(string file)
    {
        RunCheck(file, "--check-offline", "Installed application Offline startup check failed", 20000);
    }

    private static void RunCheck(string file, string option, string failure, int timeoutMs)
    {
        using (var process = Process.Start(new ProcessStartInfo(file, option) {
            WorkingDirectory = Path.GetDirectoryName(file), UseShellExecute = false,
            CreateNoWindow = true
        }))
        {
            if (process == null) throw new InvalidOperationException(failure + ": no process was created.");
            if (!process.WaitForExit(timeoutMs))
            {
                try { process.Kill(); }
                catch (InvalidOperationException) { }
                throw new TimeoutException(failure + ": timed out.");
            }
            if (process.ExitCode != 0)
                throw new InvalidOperationException(failure + ": " + Path.GetFileName(file));
        }
    }

    private sealed class InstallerForm : Form
    {
        private readonly TextBox destination;
        private readonly TextBox log;
        private readonly Button install;

        internal InstallerForm()
        {
            var logoIcon = System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            Icon = logoIcon;
            Disposed += delegate { if (logoIcon != null) logoIcon.Dispose(); };
#if KEEP_TIME
            Text = "A-Anodize Library-free | Keep Time (Float)";
#else
            Text = "A-Anodize Library-free | View QR - All addresses";
#endif
            ClientSize = new Size(760, 470);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(610, 380);
            var label = new Label { Text = "Install folder (local PC)", Left = 16, Top = 14, Width = 300 };
            destination = new TextBox { Left = 16, Top = 38, Width = 565, Text = DefaultTarget, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            install = new Button { Left = 595, Top = 36, Width = 145, Height = 28, Text = "Install", Anchor = AnchorStyles.Top | AnchorStyles.Right };
            log = new TextBox { Left = 16, Top = 80, Width = 724, Height = 372,
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(label); Controls.Add(destination); Controls.Add(install); Controls.Add(log);
            install.Click += delegate
            {
                install.Enabled = false;
                try
                {
                    Install(destination.Text, delegate(string line) {
                        log.AppendText(line + Environment.NewLine);
                        log.SelectionStart = log.TextLength;
                        log.ScrollToCaret();
                    });
                    MessageBox.Show("Installation complete. Run HostLinkReadProbe.exe on the real PC before Online mode.",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception error)
                {
                    log.AppendText("Installation failed: " + error.Message + Environment.NewLine);
                    MessageBox.Show(error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { install.Enabled = true; }
            };
        }
    }
}

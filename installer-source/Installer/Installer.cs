using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal static class InstallerProgram
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--test-install")
        {
            if (!Path.IsPathRooted(args[1]))
            {
                Console.Error.WriteLine("A full destination path is required.");
                return 2;
            }
            try
            {
                InstallResult result = PayloadInstaller.Install(args[1], Console.WriteLine);
                return result.ProbePassed ? 0 : 1;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("FAIL: " + error);
                return 1;
            }
        }
        if (args.Length == 2 && args[0] == "--test-add-modes")
        {
            try
            {
                PayloadInstaller.AddModeLaunchers(args[1], Console.WriteLine);
                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("FAIL: " + error);
                return 1;
            }
        }
        if (args.Length != 0)
        {
            Console.Error.WriteLine("Usage: Installer.exe [--test-install <absolute empty destination> | --test-add-modes <absolute existing destination>]");
            return 2;
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new InstallerForm());
        return 0;
    }
}

internal sealed class InstallResult
{
    internal string Destination;
    internal bool ProbePassed;
    internal string ProbeReport;
}

internal static class PayloadInstaller
{
    private sealed class Entry
    {
        internal ZipArchiveEntry ArchiveEntry;
        internal string RelativePath;
        internal bool IsDirectory;
    }

    internal static string DefaultDestination
    {
#if KEEP_TIME
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "A-AnodizeSystem-Portable-KeepTime"); }
#else
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "A-AnodizeSystem-Portable-QR-View2"); }
#endif
    }

    internal static InstallResult Install(string destination, Action<string> log)
    {
        if (log == null) log = delegate { };
        var fullLog = new StringBuilder();
        Action<string> record = delegate(string line) { fullLog.AppendLine(line); log(line); };
        string fullDestination = Path.GetFullPath(destination);
        record("Installer started: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        record("Destination: " + fullDestination);
        record("Use only on a licensed PC.");
        InstallResult result = new InstallResult { Destination = fullDestination };
        bool installed = false;
        try
        {
            using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
            {
                if (payload == null) throw new InvalidOperationException("Embedded payload.zip is missing from this installer.");
                ExtractToNewTarget(payload, fullDestination, record);
                installed = true;
            }
            try { Probe(result, record); }
            catch (Exception error)
            {
                result.ProbePassed = false;
                result.ProbeReport = "FAIL: Offline library check could not complete: " + error;
                record(result.ProbeReport);
            }
        }
        catch (Exception error)
        {
            record("FAIL: Installation could not complete: " + error);
            throw;
        }
        finally
        {
            string logPath = installed
                ? Path.Combine(fullDestination, "Install-log.txt")
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "A-Anodize-Installer-last.log");
            try { File.WriteAllText(logPath, fullLog.ToString()); }
            catch (Exception error) { record("Could not save installer log: " + error.Message); }
        }
        return result;
    }

    internal static InstallResult RetryCheck(string destination, Action<string> log)
    {
        if (log == null) log = delegate { };
        string fullDestination = Path.GetFullPath(destination);
        if (!Directory.Exists(fullDestination) || !File.Exists(Path.Combine(fullDestination, "BundleProbe.exe")))
            throw new IOException("Existing installation has no BundleProbe.exe: " + fullDestination);
        var result = new InstallResult { Destination = fullDestination };
        var retryLog = new StringBuilder();
        Action<string> record = delegate(string line) { retryLog.AppendLine(line); log(line); };
        record("Retrying offline library check at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        try { Probe(result, record); }
        catch (Exception error)
        {
            result.ProbePassed = false;
            result.ProbeReport = "FAIL: Offline library check could not complete: " + error;
            record(result.ProbeReport);
        }
        finally
        {
            try
            {
                File.AppendAllText(Path.Combine(fullDestination, "Install-log.txt"), Environment.NewLine + retryLog.ToString());
            }
            catch (Exception error) { record("Could not append Install-log.txt: " + error.Message); }
        }
        return result;
    }

    internal static void AddModeLaunchers(string destination, Action<string> log)
    {
        using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
        {
            if (payload == null) throw new InvalidOperationException("Embedded payload.zip is missing from this installer.");
            AddModeLaunchers(payload, destination, log);
        }
    }

    internal static void AddModeLaunchers(Stream payload, string destination, Action<string> log)
    {
        if (payload == null) throw new ArgumentNullException("payload");
        if (String.IsNullOrWhiteSpace(destination) || !Path.IsPathRooted(destination))
            throw new ArgumentException("The destination must be an absolute path.", "destination");
        if (log == null) log = delegate { };
        string target = Path.GetFullPath(destination);
        if (!Directory.Exists(target) || !File.Exists(Path.Combine(target, "BundleLauncher.exe")))
            throw new IOException("No existing A-Anodize installation was found at " + target);

        var updateLog = new StringBuilder();
        Action<string> record = delegate(string line) { updateLog.AppendLine(line); log(line); };
        record("Adding separate Offline and Online launchers at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        try
        {
            string[] names = {
                "A-Anodize-Offline.exe", "A-Anodize-Offline.exe.config",
                "A-Anodize-Online.exe", "A-Anodize-Online.exe.config"
            };
            byte[][] contents = new byte[names.Length][];
            using (var archive = new ZipArchive(payload, ZipArchiveMode.Read, true))
            {
                List<Entry> entries = Preflight(archive);
                for (int i = 0; i < names.Length; i++) contents[i] = ReadModeFile(entries, names[i]);
            }
            // All conflicts are checked before writing any launcher or config file.
            for (int i = 0; i < names.Length; i++) CheckModeFileConflict(Path.Combine(target, names[i]), contents[i]);
            for (int i = 0; i < names.Length; i++) CopyModeFileIfMissing(Path.Combine(target, names[i]), contents[i], record);
            record("PASS: Separate Offline and Online launchers and configs are ready. Existing settings, data and reports were preserved.");
        }
        catch (Exception error)
        {
            record("FAIL: Could not add separate launchers. " + error.Message);
            throw;
        }
        finally
        {
            try { File.AppendAllText(Path.Combine(target, "Install-log.txt"), Environment.NewLine + updateLog.ToString()); }
            catch (Exception error) { record("Could not append Install-log.txt: " + error.Message); }
        }
    }

    private static byte[] ReadModeFile(List<Entry> entries, string fileName)
    {
        Entry found = entries.Find(delegate(Entry entry) { return String.Equals(entry.RelativePath, fileName, StringComparison.Ordinal); });
        if (found == null || found.IsDirectory) throw new InvalidDataException("The installer payload is missing " + fileName);
        const long maxLauncherSize = 16777216L;
        if (found.ArchiveEntry.Length <= 0 || found.ArchiveEntry.Length > maxLauncherSize)
            throw new InvalidDataException("Unexpected size for " + fileName);
        using (Stream source = found.ArchiveEntry.Open())
        using (var contents = new MemoryStream())
        {
            byte[] buffer = new byte[16384];
            int count;
            while ((count = source.Read(buffer, 0, buffer.Length)) != 0)
            {
                if (contents.Length + count > maxLauncherSize) throw new InvalidDataException("Payload file exceeds size limit: " + fileName);
                contents.Write(buffer, 0, count);
            }
            if (contents.Length != found.ArchiveEntry.Length) throw new InvalidDataException("Incomplete payload file: " + fileName);
            return contents.ToArray();
        }
    }

    private static void CheckModeFileConflict(string path, byte[] expected)
    {
        if (Directory.Exists(path)) throw new IOException("A directory blocks mode file: " + path);
        if (!File.Exists(path)) return;
        if (new FileInfo(path).Length != expected.Length)
            throw new IOException("An existing mode file has different content and was preserved: " + path);
        byte[] actual = File.ReadAllBytes(path);
        if (actual.Length != expected.Length) throw new IOException("An existing mode file has different content and was preserved: " + path);
        for (int i = 0; i < actual.Length; i++)
            if (actual[i] != expected[i]) throw new IOException("An existing mode file has different content and was preserved: " + path);
    }

    private static void CopyModeFileIfMissing(string path, byte[] contents, Action<string> log)
    {
        if (File.Exists(path))
        {
            CheckModeFileConflict(path, contents);
            log("Already current; skipped " + Path.GetFileName(path));
            return;
        }
        string temporary = Path.Combine(Path.GetDirectoryName(path), ".A-Anodize-mode-" + Guid.NewGuid().ToString("N"));
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                output.Write(contents, 0, contents.Length);
            File.Move(temporary, path);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
        log("Added " + Path.GetFileName(path));
    }

    internal static string ValidateEntryPath(string entryName)
    {
        if (String.IsNullOrEmpty(entryName)) throw new InvalidDataException("Empty archive path.");
        string normalized = entryName.Replace('\\', '/');
        const string prefix = "PortableCandidate/";
        if (!normalized.StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidDataException("Archive entry is outside PortableCandidate: " + entryName);
        string relative = normalized.Substring(prefix.Length);
        if (relative.Length == 0) return "";
        if (relative.EndsWith("/", StringComparison.Ordinal)) relative = relative.Substring(0, relative.Length - 1);
        string[] parts = relative.Split('/');
        foreach (string part in parts)
        {
            if (part.Length == 0 || part == "." || part == ".." ||
                part.EndsWith(".", StringComparison.Ordinal) || part.EndsWith(" ", StringComparison.Ordinal))
                throw new InvalidDataException("Unsafe archive path: " + entryName);
            foreach (char c in part)
                if (c < 32 || c == ':' || c == '<' || c == '>' || c == '"' || c == '|' || c == '?' || c == '*')
                    throw new InvalidDataException("Unsafe archive path: " + entryName);
            string stem = part.Split('.')[0].ToUpperInvariant();
            if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" ||
                (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && stem[3] >= '1' && stem[3] <= '9'))
                throw new InvalidDataException("Reserved Windows filename: " + entryName);
        }
        return String.Join("\\", parts);
    }

    internal static void ExtractToNewTarget(Stream payload, string destination, Action<string> log)
    {
        if (payload == null) throw new ArgumentNullException("payload");
        if (String.IsNullOrWhiteSpace(destination) || !Path.IsPathRooted(destination))
            throw new ArgumentException("The destination must be an absolute path.", "destination");
        if (log == null) log = delegate { };
        string absolute = Path.GetFullPath(destination);
        if (String.Equals(absolute.TrimEnd(Path.DirectorySeparatorChar), Path.GetPathRoot(absolute).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Destination cannot be a drive root.", "destination");
        string target = absolute.TrimEnd(Path.DirectorySeparatorChar);
        if (Directory.Exists(target) || File.Exists(target))
            throw new IOException("The destination already exists. Existing files were left unchanged: " + target);
        string parent = Path.GetDirectoryName(target);
        if (String.IsNullOrEmpty(parent)) throw new ArgumentException("Destination cannot be a drive root.", "destination");
        Directory.CreateDirectory(parent);
        string stage = Path.Combine(parent, ".A-AnodizeSystem-stage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        bool moved = false;
        try
        {
            using (var archive = new ZipArchive(payload, ZipArchiveMode.Read, true))
            {
                List<Entry> entries = Preflight(archive);
                log("Archive checked: " + entries.Count + " entries.");
                int extracted = 0;
                foreach (Entry entry in entries)
                {
                    if (entry.RelativePath.Length == 0) continue;
                    string path = Path.GetFullPath(Path.Combine(stage, entry.RelativePath));
                    if (!path.StartsWith(stage + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Archive path escaped the staging folder.");
                    if (entry.IsDirectory)
                    {
                        Directory.CreateDirectory(path);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    using (Stream source = entry.ArchiveEntry.Open())
                    using (Stream output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        source.CopyTo(output);
                    extracted++;
                    log("Installed files: " + extracted + " - " + entry.RelativePath);
                }
                string probe = Path.Combine(stage, "BundleProbe.exe");
                if (!File.Exists(probe)) throw new InvalidDataException("BundleProbe.exe is missing from the payload.");
                Directory.CreateDirectory(Path.Combine(stage, "Data"));
                File.WriteAllText(Path.Combine(stage, "Setting.txt"), "Action log folder;" + Path.Combine(target, "Data") + Path.DirectorySeparatorChar + Environment.NewLine);
            }
            if (Directory.Exists(target) || File.Exists(target)) throw new IOException("Destination appeared during installation; existing files were left unchanged.");
            Directory.Move(stage, target);
            moved = true;
            log("Installed files in " + target);
        }
        finally
        {
            if (!moved && Directory.Exists(stage) &&
                String.Equals(Path.GetDirectoryName(Path.GetFullPath(stage)), Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
                Directory.Delete(stage, true);
        }
    }

    private static List<Entry> Preflight(ZipArchive archive)
    {
        var entries = new List<Entry>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long totalLength = 0;
        foreach (ZipArchiveEntry raw in archive.Entries)
        {
            if (entries.Count >= 10000) throw new InvalidDataException("Archive has too many entries.");
            bool directory = raw.FullName.EndsWith("/", StringComparison.Ordinal) || raw.FullName.EndsWith("\\", StringComparison.Ordinal);
            string relative = ValidateEntryPath(raw.FullName);
            if (relative.Length == 0 && !directory) throw new InvalidDataException("Root must be a directory.");
            if (relative.Length != 0 && !seen.Add(relative)) throw new InvalidDataException("Duplicate archive path: " + raw.FullName);
            if (!directory)
            {
                files.Add(relative);
                const long limit = 2147483648L;
                if (raw.Length < 0 || raw.Length > limit - totalLength)
                    throw new InvalidDataException("Archive exceeds size limit.");
                totalLength += raw.Length;
            }
            int unixMode = (raw.ExternalAttributes >> 16) & 0xF000;
            if (unixMode == 0xA000) throw new InvalidDataException("Symbolic links are not allowed: " + raw.FullName);
            entries.Add(new Entry { ArchiveEntry = raw, RelativePath = relative, IsDirectory = directory });
        }
        foreach (Entry entry in entries)
        {
            string parent = Path.GetDirectoryName(entry.RelativePath);
            while (!String.IsNullOrEmpty(parent))
            {
                if (files.Contains(parent)) throw new InvalidDataException("A file blocks an archive directory: " + parent);
                parent = Path.GetDirectoryName(parent);
            }
        }
        return entries;
    }

    private static void Probe(InstallResult result, Action<string> log)
    {
        log("Checking bundled KEYENCE library (offline; no PLC connection)...");
        string reportPath = Path.Combine(result.Destination, "BundleProbe-report.txt");
        var start = new ProcessStartInfo(Path.Combine(result.Destination, "BundleProbe.exe"));
        start.WorkingDirectory = result.Destination;
        start.UseShellExecute = false;
        start.CreateNoWindow = true;
        int exitCode;
        using (Process process = Process.Start(start))
        {
            if (process == null) throw new IOException("Could not start BundleProbe.exe.");
            if (!process.WaitForExit(30000))
            {
                process.Kill();
                process.WaitForExit();
                result.ProbeReport = "FAIL: BundleProbe timed out after 30 seconds.";
                log(result.ProbeReport);
                return;
            }
            exitCode = process.ExitCode;
        }
        result.ProbeReport = File.Exists(reportPath) ? File.ReadAllText(reportPath) : "FAIL: BundleProbe did not create a report.";
        foreach (string line in result.ProbeReport.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)) log(line);
        result.ProbePassed = exitCode == 0 && result.ProbeReport.Contains("PASS: tested activation uses bundled KEYENCE modules.");
        log(result.ProbePassed ? "PASS: Offline library check completed." : "FAIL: Offline library check failed; the app was not launched.");
    }
}

internal sealed class InstallerForm : Form
{
    private readonly RichTextBox logBox = new RichTextBox();
    private readonly ProgressBar progress = new ProgressBar();
    private readonly Button install = new Button();
    private readonly Button retry = new Button();
    private readonly Button addModes = new Button();
    private readonly Button openFolder = new Button();
    private readonly Button launch = new Button();
    private readonly Button save = new Button();
    private string destination;

    internal InstallerForm()
    {
        var logoIcon = System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        Icon = logoIcon;
        Disposed += delegate { if (logoIcon != null) logoIcon.Dispose(); };
#if KEEP_TIME
        Text = "A-Anodize System Installer | Keep Time (Float)";
#else
        Text = "A-Anodize System Installer | View QR - All addresses";
#endif
        Width = 780;
        Height = 570;
        MinimumSize = new Size(640, 450);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var title = new Label { Text = "Install A-Anodize System", Dock = DockStyle.Top, Height = 48, Font = new Font("Segoe UI", 17, FontStyle.Bold), Padding = new Padding(12, 8, 0, 0) };
        var description = new Label { Text = "Installs for this Windows user. Use only on a licensed PC. The check below does not connect to the PLC.", Dock = DockStyle.Top, Height = 54, Padding = new Padding(12, 0, 12, 0) };
        var target = new Label { Text = "Destination: " + PayloadInstaller.DefaultDestination, Dock = DockStyle.Top, Height = 46, Padding = new Padding(12, 0, 12, 0), AutoEllipsis = true };
        logBox.Dock = DockStyle.Fill;
        logBox.Font = new Font("Consolas", 9);
        logBox.ReadOnly = true;
        logBox.WordWrap = false;
        logBox.BackColor = Color.White;
        progress.Dock = DockStyle.Bottom;
        progress.Height = 18;
        progress.Style = ProgressBarStyle.Blocks;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(8) };
        install.Text = "Install";
        install.Width = 100;
        retry.Text = "Retry Check";
        retry.Width = 110;
        retry.Enabled = false;
        addModes.Text = "Add Offline/Online";
        addModes.Width = 150;
        addModes.Enabled = false;
        openFolder.Text = "Open Folder";
        openFolder.Width = 110;
        openFolder.Enabled = false;
        launch.Text = "Launch Offline";
        launch.Width = 125;
        launch.Enabled = false;
        save.Text = "Save Log...";
        save.Width = 100;
        buttons.Controls.AddRange(new Control[] { install, addModes, retry, openFolder, launch, save });
        Controls.Add(logBox);
        Controls.Add(progress);
        Controls.Add(buttons);
        Controls.Add(target);
        Controls.Add(description);
        Controls.Add(title);
        AcceptButton = install;
        Append("Ready to install. Existing installations are preserved.");
        if (Directory.Exists(PayloadInstaller.DefaultDestination))
        {
            destination = PayloadInstaller.DefaultDestination;
            install.Enabled = false;
            addModes.Enabled = true;
            openFolder.Enabled = true;
            retry.Enabled = File.Exists(Path.Combine(destination, "BundleProbe.exe"));
            Append(retry.Enabled
                ? "An installation already exists. Add Offline/Online copies only the two launchers; Retry Check verifies the library."
                : "An installation already exists but has no BundleProbe.exe. Existing files were left unchanged.");
        }
        install.Click += delegate { BeginOperation(false); };
        retry.Click += delegate { BeginOperation(true); };
        addModes.Click += delegate { BeginAddModes(); };
        openFolder.Click += delegate { if (destination != null) Process.Start("explorer.exe", destination); };
        launch.Click += delegate
        {
            if (destination != null)
            {
                string offline = Path.Combine(destination, "A-Anodize-Offline.exe");
                string launcher = File.Exists(offline) ? offline : Path.Combine(destination, "BundleLauncher.exe");
                Process.Start(new ProcessStartInfo(launcher) { WorkingDirectory = destination });
            }
        };
        save.Click += delegate
        {
            using (var dialog = new SaveFileDialog { Filter = "Text log (*.txt)|*.txt", FileName = "A-Anodize-Install-log.txt" })
                if (dialog.ShowDialog(this) == DialogResult.OK) File.WriteAllText(dialog.FileName, logBox.Text);
        };
    }

    private void BeginOperation(bool retryOnly)
    {
        install.Enabled = false;
        retry.Enabled = false;
        addModes.Enabled = false;
        launch.Enabled = false;
        progress.Style = ProgressBarStyle.Marquee;
        ThreadPool.QueueUserWorkItem(delegate
        {
            InstallResult result = null;
            Exception failure = null;
            try
            {
                result = retryOnly
                    ? PayloadInstaller.RetryCheck(destination, AppendFromWorker)
                    : PayloadInstaller.Install(PayloadInstaller.DefaultDestination, AppendFromWorker);
            }
            catch (Exception error) { failure = error; AppendFromWorker("FAIL: " + error); }
            PostToUi(delegate
            {
                progress.Style = ProgressBarStyle.Blocks;
                if (result != null)
                {
                    destination = result.Destination;
                    openFolder.Enabled = true;
                    launch.Enabled = result.ProbePassed;
                    retry.Enabled = !result.ProbePassed;
                    addModes.Enabled = true;
                }
                else if (failure != null && Directory.Exists(PayloadInstaller.DefaultDestination))
                {
                    destination = PayloadInstaller.DefaultDestination;
                    openFolder.Enabled = true;
                    retry.Enabled = File.Exists(Path.Combine(destination, "BundleProbe.exe"));
                    addModes.Enabled = true;
                }
                else install.Enabled = true;
                if (failure != null) Append("Operation stopped. Save the log for troubleshooting.");
                else if (result != null && result.ProbePassed) Append("Offline library check passed. Launch Offline is ready.");
                else Append("Offline library check failed. Review the log, then use Retry Check.");
            });
        });
    }

    private void BeginAddModes()
    {
        addModes.Enabled = false;
        retry.Enabled = false;
        launch.Enabled = false;
        progress.Style = ProgressBarStyle.Marquee;
        ThreadPool.QueueUserWorkItem(delegate
        {
            Exception failure = null;
            try { PayloadInstaller.AddModeLaunchers(destination, AppendFromWorker); }
            catch (Exception error) { failure = error; AppendFromWorker("FAIL: " + error); }
            PostToUi(delegate
            {
                progress.Style = ProgressBarStyle.Blocks;
                addModes.Enabled = true;
                retry.Enabled = File.Exists(Path.Combine(destination, "BundleProbe.exe"));
                Append(failure == null
                    ? "Mode launchers are ready. Use Retry Check to enable Launch Offline."
                    : "Launcher update stopped. Existing files were preserved; review the log.");
            });
        });
    }

    private void AppendFromWorker(string line)
    {
        PostToUi(delegate { Append(line); });
    }

    private void PostToUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        try
        {
            BeginInvoke((Action)delegate
            {
                if (!IsDisposed && !Disposing && IsHandleCreated) action();
            });
        }
        catch (ObjectDisposedException) { /* The window closed between the handle check and BeginInvoke. */ }
        catch (InvalidOperationException) { /* The window closed between the handle check and BeginInvoke. */ }
    }

    private void Append(string line)
    {
        logBox.AppendText(line + Environment.NewLine);
        logBox.SelectionStart = logBox.TextLength;
        logBox.ScrollToCaret();
    }
}

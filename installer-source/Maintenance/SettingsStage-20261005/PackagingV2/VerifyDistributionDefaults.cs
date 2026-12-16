using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;

// Settings-only verification: no application forms, message loop or PLC objects.
internal static class VerifyDistributionDefaults
{
    private static int Main(string[] args)
    {
        if (args.Length != 3 && !(args.Length == 2 && args[0] == "--raw")) return 2;
        try
        {
            if (args.Length == 2)
            {
                VerifyFolder(Path.GetFullPath(args[1]), false);
                return 0;
            }
            VerifyEmptySettings(args[0]);
            VerifyEmptySettings(args[1]);
            string rawDirectory = Path.Combine(Path.GetTempPath(),
                "AnodizeRawSettings-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(rawDirectory);
            using (var archive = ZipFile.OpenRead(args[0]))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string name = entry.FullName.Replace('\\', '/');
                    const string prefix = "PortableCandidate/";
                    if (!name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                    string file = name.Substring(prefix.Length);
                    if (file == "WindowsApp1.exe" || file == "Setting.txt" ||
                        file == "OfflineStartup.dll" || file == "Interop.DATABUILDERAXLibLB.dll" ||
                        file == "AxInterop.DATABUILDERAXLibLB.dll")
                        entry.ExtractToFile(Path.Combine(rawDirectory, file), false);
                }
            }
            VerifyRawDefault(rawDirectory);
            VerifyFolder(Path.GetFullPath(args[2]), true);
            Console.WriteLine("PASS: distribution folder defaults verified without application startup.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL: " + error);
            return 1;
        }
    }

    private static void VerifyRawDefault(string directory)
    {
        string executable = Path.Combine(directory, "VerifyDistributionDefaults.exe");
        File.Copy(Assembly.GetExecutingAssembly().Location, executable, false);
        var start = new ProcessStartInfo(executable, "--raw \"" + directory + "\"") {
            WorkingDirectory = directory, UseShellExecute = false, CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden, RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using (Process child = Process.Start(start))
        {
            if (child == null) throw new InvalidOperationException("Raw verifier process could not start.");
            if (!child.WaitForExit(15000))
            {
                child.Kill();
                throw new TimeoutException("Raw verifier exceeded 15 seconds.");
            }
            string output = child.StandardOutput.ReadToEnd() + child.StandardError.ReadToEnd();
            if (child.ExitCode != 0) throw new InvalidDataException(output);
            Console.Write(output);
        }
    }

    private static void VerifyEmptySettings(string archivePath)
    {
        using (var archive = ZipFile.OpenRead(archivePath))
        {
            int found = 0;
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.FullName.Replace('\\', '/') != "PortableCandidate/Setting.txt") continue;
                found++;
                if (entry.Length != 0) throw new InvalidDataException("Packaged Setting.txt must be empty: " + archivePath);
            }
            if (found != 1) throw new InvalidDataException("Expected exactly one Setting.txt: " + archivePath);
        }
        Console.WriteLine("PASS: empty packaged Setting.txt: " + archivePath);
    }

    private static void VerifyFolder(string directory, bool installed)
    {
        ResolveEventHandler resolve = delegate(object sender, ResolveEventArgs args)
        {
            string dependency = Path.Combine(directory, new AssemblyName(args.Name).Name + ".dll");
            return File.Exists(dependency) ? Assembly.LoadFrom(dependency) : null;
        };
        AppDomain.CurrentDomain.AssemblyResolve += resolve;
        try
        {
            Type settingsType = Assembly.LoadFrom(Path.Combine(directory, "WindowsApp1.exe"))
                .GetType("WindowsApp1.SettingClass", true);
            object settings = Activator.CreateInstance(settingsType);
            PropertyInfo folder = settingsType.GetProperty("ActionLogDir");
            string constructorDefault = (string)folder.GetValue(settings, null);
            settingsType.GetField("settingFilePath", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(settings, directory + Path.DirectorySeparatorChar);
            settingsType.GetMethod("Load").Invoke(settings, null);
            string expected = installed ? Path.Combine(directory, "Data") + Path.DirectorySeparatorChar : constructorDefault;
            if (!installed && constructorDefault != Path.Combine(directory, "Data") + Path.DirectorySeparatorChar)
                throw new InvalidDataException("Raw constructor default does not follow its application directory.");
            string actual = (string)folder.GetValue(settings, null);
            if (!String.Equals(expected, actual, StringComparison.Ordinal))
                throw new InvalidDataException("Expected [" + expected + "]; actual [" + actual + "].");
            Console.WriteLine("PASS: " + (installed ? "fresh vendor install uses its Data folder: " :
                "raw portable archive preserves constructor default: ") + actual);
        }
        finally { AppDomain.CurrentDomain.AssemblyResolve -= resolve; }
    }
}

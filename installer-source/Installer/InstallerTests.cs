using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

internal static class InstallerTests
{
    private static int assertions;

    public static int Main()
    {
        TestPathValidation();
        TestExtractionAndEvents();
        TestExistingDestination();
        TestAddModeLaunchersPreservesExistingFiles();
        TestAddModeLaunchersRejectsConflictBeforeCopying();
        Console.WriteLine("PASS: " + assertions + " installer assertions");
        return 0;
    }

    private static void TestPathValidation()
    {
        Equal("BundleProbe.exe", PayloadInstaller.ValidateEntryPath("PortableCandidate/BundleProbe.exe"));
        Equal("KeyenceRuntime\\KVComm.dll", PayloadInstaller.ValidateEntryPath("PortableCandidate\\KeyenceRuntime/KVComm.dll"));
        Reject("../escape.txt");
        Reject("PortableCandidate/../escape.txt");
        Reject("PortableCandidate/C:/escape.txt");
        Reject("PortableCandidate//escape.txt");
        Reject("PortableCandidate/CON.txt");
        Reject("PortableCandidate/file. ");
        Reject("PortableCandidate/\\server/share");
        Reject("PortableCandidate/sub/..\\escape.txt");
        Reject("OtherRoot/file.txt");
    }

    private static void TestExtractionAndEvents()
    {
        string root = Path.Combine(Path.GetTempPath(), "AnoInstallerTest-" + Guid.NewGuid().ToString("N"));
        string target = Path.Combine(root, "installed");
        Directory.CreateDirectory(root);
        try
        {
            var messages = new List<string>();
            using (MemoryStream archive = MakeArchive(
                "PortableCandidate/BundleProbe.exe", "probe",
                "PortableCandidate/sub/data.txt", "data",
                "PortableCandidate/A-Anodize-Offline.exe", "offline",
                "PortableCandidate/A-Anodize-Offline.exe.config", "offline config",
                "PortableCandidate/A-Anodize-Online.exe", "online",
                "PortableCandidate/A-Anodize-Online.exe.config", "online config"))
            {
                PayloadInstaller.ExtractToNewTarget(archive, target, delegate(string line) { messages.Add(line); });
            }
            Equal("probe", File.ReadAllText(Path.Combine(target, "BundleProbe.exe")));
            Equal("data", File.ReadAllText(Path.Combine(target, "sub", "data.txt")));
            Equal("offline", File.ReadAllText(Path.Combine(target, "A-Anodize-Offline.exe")));
            Equal("online config", File.ReadAllText(Path.Combine(target, "A-Anodize-Online.exe.config")));
            True(messages.Exists(delegate(string line) { return line.Contains("BundleProbe.exe"); }));
            True(messages.Exists(delegate(string line) { return line.Contains("Installed files"); }));

            string bad = Path.Combine(root, "bad");
            using (MemoryStream archive = MakeArchive("PortableCandidate/BundleProbe.exe", "probe", "PortableCandidate/../escape.txt", "bad"))
            {
                Throws<InvalidDataException>(delegate { PayloadInstaller.ExtractToNewTarget(archive, bad, null); });
            }
            True(!Directory.Exists(bad));
            True(!File.Exists(Path.Combine(root, "escape.txt")));
        }
        finally { Directory.Delete(root, true); }
    }

    private static void TestExistingDestination()
    {
        string root = Path.Combine(Path.GetTempPath(), "AnoInstallerTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string target = Path.Combine(root, "installed");
        Directory.CreateDirectory(target);
        string sentinel = Path.Combine(target, "keep.txt");
        File.WriteAllText(sentinel, "keep");
        try
        {
            using (MemoryStream archive = MakeArchive("PortableCandidate/BundleProbe.exe", "probe"))
                Throws<IOException>(delegate { PayloadInstaller.ExtractToNewTarget(archive, target, null); });
            Equal("keep", File.ReadAllText(sentinel));
        }
        finally { Directory.Delete(root, true); }
    }

    private static void TestAddModeLaunchersPreservesExistingFiles()
    {
        string root = Path.Combine(Path.GetTempPath(), "AnoInstallerTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "BundleLauncher.exe"), "existing app");
            File.WriteAllText(Path.Combine(root, "Setting.txt"), "custom settings");
            File.WriteAllText(Path.Combine(root, "BundleProbe-report.txt"), "old report");
            Directory.CreateDirectory(Path.Combine(root, "Data"));
            File.WriteAllText(Path.Combine(root, "Data", "saved.txt"), "saved data");
            Directory.CreateDirectory(Path.Combine(root, "LOG"));
            File.WriteAllText(Path.Combine(root, "LOG", "saved.txt"), "saved log");
            File.WriteAllText(Path.Combine(root, "Install-log.txt"), "old installer log\r\n");
            var messages = new List<string>();
            using (MemoryStream archive = MakeArchive(
                "PortableCandidate/A-Anodize-Offline.exe", "offline",
                "PortableCandidate/A-Anodize-Offline.exe.config", "offline config",
                "PortableCandidate/A-Anodize-Online.exe", "online",
                "PortableCandidate/A-Anodize-Online.exe.config", "online config"))
                PayloadInstaller.AddModeLaunchers(archive, root, delegate(string line) { messages.Add(line); });
            Equal("offline", File.ReadAllText(Path.Combine(root, "A-Anodize-Offline.exe")));
            Equal("online", File.ReadAllText(Path.Combine(root, "A-Anodize-Online.exe")));
            Equal("offline config", File.ReadAllText(Path.Combine(root, "A-Anodize-Offline.exe.config")));
            Equal("online config", File.ReadAllText(Path.Combine(root, "A-Anodize-Online.exe.config")));
            Equal("custom settings", File.ReadAllText(Path.Combine(root, "Setting.txt")));
            Equal("saved data", File.ReadAllText(Path.Combine(root, "Data", "saved.txt")));
            Equal("saved log", File.ReadAllText(Path.Combine(root, "LOG", "saved.txt")));
            Equal("old report", File.ReadAllText(Path.Combine(root, "BundleProbe-report.txt")));
            Equal("existing app", File.ReadAllText(Path.Combine(root, "BundleLauncher.exe")));
            True(File.ReadAllText(Path.Combine(root, "Install-log.txt")).StartsWith("old installer log"));
            True(File.ReadAllText(Path.Combine(root, "Install-log.txt")).Contains("A-Anodize-Online.exe"));
            True(messages.Exists(delegate(string line) { return line.Contains("A-Anodize-Offline.exe"); }));

            using (MemoryStream archive = MakeArchive(
                "PortableCandidate/A-Anodize-Offline.exe", "offline",
                "PortableCandidate/A-Anodize-Offline.exe.config", "offline config",
                "PortableCandidate/A-Anodize-Online.exe", "online",
                "PortableCandidate/A-Anodize-Online.exe.config", "online config"))
                PayloadInstaller.AddModeLaunchers(archive, root, null);
            Equal("offline", File.ReadAllText(Path.Combine(root, "A-Anodize-Offline.exe")));
        }
        finally { Directory.Delete(root, true); }
    }

    private static void TestAddModeLaunchersRejectsConflictBeforeCopying()
    {
        string root = Path.Combine(Path.GetTempPath(), "AnoInstallerTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "BundleLauncher.exe"), "existing app");
            File.WriteAllText(Path.Combine(root, "A-Anodize-Online.exe.config"), "user config");
            File.WriteAllText(Path.Combine(root, "Setting.txt"), "custom settings");
            using (MemoryStream archive = MakeArchive(
                "PortableCandidate/A-Anodize-Offline.exe", "offline",
                "PortableCandidate/A-Anodize-Offline.exe.config", "offline config",
                "PortableCandidate/A-Anodize-Online.exe", "online",
                "PortableCandidate/A-Anodize-Online.exe.config", "online config"))
                Throws<IOException>(delegate { PayloadInstaller.AddModeLaunchers(archive, root, null); });
            True(!File.Exists(Path.Combine(root, "A-Anodize-Offline.exe")));
            True(!File.Exists(Path.Combine(root, "A-Anodize-Offline.exe.config")));
            True(!File.Exists(Path.Combine(root, "A-Anodize-Online.exe")));
            Equal("user config", File.ReadAllText(Path.Combine(root, "A-Anodize-Online.exe.config")));
            Equal("custom settings", File.ReadAllText(Path.Combine(root, "Setting.txt")));
        }
        finally { Directory.Delete(root, true); }
    }

    private static MemoryStream MakeArchive(params string[] namesAndContents)
    {
        var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
            for (int i = 0; i < namesAndContents.Length; i += 2)
                using (var writer = new StreamWriter(zip.CreateEntry(namesAndContents[i]).Open()))
                    writer.Write(namesAndContents[i + 1]);
        stream.Position = 0;
        return stream;
    }

    private static void Reject(string path)
    {
        Throws<InvalidDataException>(delegate { PayloadInstaller.ValidateEntryPath(path); });
    }

    private static void Equal(string expected, string actual)
    {
        assertions++;
        if (expected != actual) throw new Exception("Expected '" + expected + "', got '" + actual + "'.");
    }

    private static void True(bool actual)
    {
        assertions++;
        if (!actual) throw new Exception("Assertion failed.");
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        assertions++;
        try { action(); }
        catch (T) { return; }
        throw new Exception("Expected " + typeof(T).Name);
    }
}

using System;
using System.Diagnostics;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

// Exercise the shipped settings class and dialog. No main application form or PLC is created.
internal static class SettingsPersistenceTests
{
    private static readonly Encoding SettingsEncoding = Encoding.GetEncoding("shift_jis");
    private static Type settingsType;
    private static string applicationDirectory;

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 4 && args[0] == "--reload")
            return ReloadInChild(args);
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: SettingsPersistenceTests.exe <application-directory>");
            return 2;
        }
        Initialize(args[0]);
        int failed = 0;
        Run("saved custom folder survives new settings instance", SaveAndReload, ref failed);
        Run("saved folder survives fresh process", FreshProcessReload, ref failed);
        Run("missing settings file preserves constructor default", MissingFile, ref failed);
        Run("empty settings file preserves constructor default", EmptyFile, ref failed);
        Run("missing folder key preserves constructor default", MissingKey, ref failed);
        Run("Japanese folder and spaces survive Shift-JIS save", JapaneseFolder, ref failed);
        Run("semicolon inside folder survives save", SemicolonFolder, ref failed);
        Run("existing trailing separator is preserved", TrailingSeparator, ref failed);
        Run("unknown settings lines are ignored", UnknownLines, ref failed);
        Run("reload restores saved value after unsaved edit", DiscardUnsavedEdit, ref failed);
        Run("settings panel SAVE survives reopening", SettingsPanelSave, ref failed);
        Run("settings panel closing discards unsaved edit", SettingsPanelDiscard, ref failed);
        Run("blank folder is rejected", delegate { InvalidFolder(""); }, ref failed);
        Run("whitespace-only folder is rejected", delegate { InvalidFolder("   "); }, ref failed);
        Run("relative folder is rejected", delegate { InvalidFolder("logs"); }, ref failed);
        Run("drive-relative folder is rejected", delegate { InvalidFolder("C:logs"); }, ref failed);
        Run("root-relative folder is rejected", delegate { InvalidFolder("\\logs"); }, ref failed);
        Run("malformed folder is rejected", delegate { InvalidFolder("C:\\bad|folder"); }, ref failed);
        Console.WriteLine("RESULT: {0} passed, {1} failed", 18 - failed, failed);
        return failed == 0 ? 0 : 1;
    }

    private static void Initialize(string directory)
    {
        applicationDirectory = Path.GetFullPath(directory);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs args)
        {
            string dependency = Path.Combine(applicationDirectory, new AssemblyName(args.Name).Name + ".dll");
            return File.Exists(dependency) ? Assembly.LoadFrom(dependency) : null;
        };
        Assembly app = Assembly.LoadFrom(Path.Combine(applicationDirectory, "WindowsApp1.exe"));
        settingsType = app.GetType("WindowsApp1.SettingClass", true);
    }

    private static object NewSettings(string settingsFile)
    {
        object settings = Activator.CreateInstance(settingsType);
        FieldInfo pathField = settingsType.GetField("settingFilePath",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (pathField == null) throw new Exception("Settings file field is unavailable.");
        // The application stores the containing directory and appends Setting.txt itself.
        pathField.SetValue(settings, Path.GetDirectoryName(settingsFile) + Path.DirectorySeparatorChar);
        return settings;
    }

    private static string Folder(object settings)
    {
        return (string)settingsType.GetProperty("ActionLogDir").GetValue(settings, null);
    }

    private static void SetFolder(object settings, string folder)
    {
        settingsType.GetProperty("ActionLogDir").SetValue(settings, folder, null);
    }

    private static void Invoke(object settings, string method)
    {
        try { settingsType.GetMethod(method).Invoke(settings, null); }
        catch (TargetInvocationException error)
        {
            if (error.InnerException != null) throw error.InnerException;
            throw;
        }
    }

    private static void Equal(string expected, string actual)
    {
        if (!String.Equals(expected, actual, StringComparison.Ordinal))
            throw new Exception("Expected [" + expected + "], got [" + actual + "].");
    }

    private static void Run(string name, Action test, ref int failed)
    {
        try { test(); Console.WriteLine("PASS: " + name); }
        catch (Exception error)
        {
            failed++;
            Console.WriteLine("FAIL: " + name + ": " + error.GetType().Name + ": " + error.Message);
        }
    }

    private static void SaveAndReload()
    {
        RoundTrip("custom logs", false);
    }

    private static void JapaneseFolder()
    {
        RoundTrip("\u5de5\u5834 \u8a18\u9332", false);
    }

    private static void SemicolonFolder()
    {
        RoundTrip("line;one;logs", false);
    }

    private static void TrailingSeparator()
    {
        RoundTrip("with separator", true);
    }

    private static void RoundTrip(string folderName, bool trailingSeparator)
    {
        using (var fixture = new Fixture())
        {
            string requested = Path.Combine(fixture.Root, folderName);
            if (trailingSeparator) requested += Path.DirectorySeparatorChar;
            object first = NewSettings(fixture.SettingsFile);
            SetFolder(first, requested);
            string expected = requested + (trailingSeparator ? "" : Path.DirectorySeparatorChar.ToString());
            Equal(expected, Folder(first));
            Invoke(first, "Save");
            string saved = File.ReadAllText(fixture.SettingsFile, SettingsEncoding);
            if (!saved.Contains("Action log folder;" + expected))
                throw new Exception("Save did not persist the requested folder in Shift-JIS settings.");
            object restarted = NewSettings(fixture.SettingsFile);
            Invoke(restarted, "Load");
            Equal(expected, Folder(restarted));
        }
    }

    private static void MissingFile()
    {
        using (var fixture = new Fixture())
        {
            object settings = NewSettings(fixture.SettingsFile);
            string expected = Folder(settings);
            Invoke(settings, "Load");
            Equal(expected, Folder(settings));
            if (File.Exists(fixture.SettingsFile)) throw new Exception("Load created a settings file.");
        }
    }

    private static void EmptyFile()
    {
        DefaultFromContent("");
    }

    private static void MissingKey()
    {
        DefaultFromContent("Other setting;value\r\n");
    }

    private static void DefaultFromContent(string content)
    {
        using (var fixture = new Fixture())
        {
            File.WriteAllText(fixture.SettingsFile, content, SettingsEncoding);
            object settings = NewSettings(fixture.SettingsFile);
            string expected = Folder(settings);
            Invoke(settings, "Load");
            Equal(expected, Folder(settings));
        }
    }

    private static void UnknownLines()
    {
        using (var fixture = new Fixture())
        {
            string expected = Path.Combine(fixture.Root, "known logs") + Path.DirectorySeparatorChar;
            File.WriteAllText(fixture.SettingsFile,
                "Unknown;ignored\r\nwithout delimiter\r\n\r\nAction log folder;" + expected +
                "\r\nAnother key;unused\r\n", SettingsEncoding);
            object settings = NewSettings(fixture.SettingsFile);
            Invoke(settings, "Load");
            Equal(expected, Folder(settings));
        }
    }

    private static void DiscardUnsavedEdit()
    {
        using (var fixture = new Fixture())
        {
            object settings = NewSettings(fixture.SettingsFile);
            SetFolder(settings, Path.Combine(fixture.Root, "saved"));
            string expected = Folder(settings);
            Invoke(settings, "Save");
            SetFolder(settings, Path.Combine(fixture.Root, "unsaved"));
            Invoke(settings, "Load");
            Equal(expected, Folder(settings));
        }
    }

    private static void InvalidFolder(string value)
    {
        using (var fixture = new Fixture())
        {
            File.WriteAllText(fixture.SettingsFile, "Action log folder;" + value + "\r\n", SettingsEncoding);
            object settings = NewSettings(fixture.SettingsFile);
            string original = Folder(settings);
            try { Invoke(settings, "Load"); }
            catch (InvalidDataException error)
            {
                if (error.Message.IndexOf("Action log folder", StringComparison.OrdinalIgnoreCase) < 0)
                    throw new Exception("Invalid folder error does not identify the setting.");
                Equal(original, Folder(settings));
                return;
            }
            throw new Exception("Invalid folder was accepted without InvalidDataException.");
        }
    }

    private static Form NewPanel(object settings)
    {
        Type panelType = settingsType.Assembly.GetType("WindowsApp1.SystemSetDialog", true);
        return (Form)Activator.CreateInstance(panelType, new object[] { settings });
    }

    private static PropertyGrid PanelGrid(Form panel)
    {
        return (PropertyGrid)panel.GetType().GetProperty("PropertyGrid1",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(panel, null);
    }

    private static void PanelEvent(Form panel, string handler, EventArgs args)
    {
        try
        {
            panel.GetType().GetMethod(handler,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(panel, new object[] { panel, args });
        }
        catch (TargetInvocationException error)
        {
            if (error.InnerException != null) throw error.InnerException;
            throw;
        }
    }

    private static void EditPanel(Form panel, string folder)
    {
        object selected = PanelGrid(panel).SelectedObject;
        PropertyDescriptor descriptor = TypeDescriptor.GetProperties(selected)["ActionLogDir"];
        if (descriptor == null) throw new Exception("Settings panel does not expose the log folder.");
        descriptor.SetValue(selected, folder);
    }

    private static void SettingsPanelSave()
    {
        using (var fixture = new Fixture())
        {
            string requested = Path.Combine(fixture.Root, "panel saved");
            using (Form panel = NewPanel(NewSettings(fixture.SettingsFile)))
            {
                PanelEvent(panel, "Dialog1_Load", EventArgs.Empty);
                EditPanel(panel, requested);
                PanelEvent(panel, "OK_Button_Click", EventArgs.Empty);
            }
            object restarted = NewSettings(fixture.SettingsFile);
            Invoke(restarted, "Load");
            using (Form reopened = NewPanel(restarted))
            {
                PanelEvent(reopened, "Dialog1_Load", EventArgs.Empty);
                Equal(requested + Path.DirectorySeparatorChar, Folder(PanelGrid(reopened).SelectedObject));
            }
        }
    }

    private static void SettingsPanelDiscard()
    {
        using (var fixture = new Fixture())
        {
            object settings = NewSettings(fixture.SettingsFile);
            SetFolder(settings, Path.Combine(fixture.Root, "panel original"));
            string expected = Folder(settings);
            Invoke(settings, "Save");
            using (Form panel = NewPanel(settings))
            {
                PanelEvent(panel, "Dialog1_Load", EventArgs.Empty);
                EditPanel(panel, Path.Combine(fixture.Root, "panel unsaved"));
                PanelEvent(panel, "SystemSetDialog_FormClosing",
                    new FormClosingEventArgs(CloseReason.UserClosing, false));
                Equal(expected, Folder(settings));
            }
        }
    }

    private static void FreshProcessReload()
    {
        using (var fixture = new Fixture())
        {
            object settings = NewSettings(fixture.SettingsFile);
            SetFolder(settings, Path.Combine(fixture.Root, "fresh process"));
            Invoke(settings, "Save");
            string executable = Assembly.GetExecutingAssembly().Location;
            var startInfo = new ProcessStartInfo(executable, "--reload " +
                Encode(applicationDirectory) + " " + Encode(fixture.SettingsFile) + " " + Encode(Folder(settings)));
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            using (Process child = Process.Start(startInfo))
            {
                if (!child.WaitForExit(15000))
                {
                    child.Kill();
                    throw new Exception("Fresh process did not finish within 15 seconds.");
                }
                string output = child.StandardOutput.ReadToEnd() + child.StandardError.ReadToEnd();
                if (child.ExitCode != 0) throw new Exception("Fresh process reload failed: " + output.Trim());
            }
        }
    }

    private static int ReloadInChild(string[] args)
    {
        try
        {
            Initialize(Decode(args[1]));
            object settings = NewSettings(Decode(args[2]));
            Invoke(settings, "Load");
            Equal(Decode(args[3]), Folder(settings));
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.Message); return 1; }
    }

    private static string Encode(string value)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
    }

    private static string Decode(string value)
    {
        return Encoding.UTF8.GetString(Convert.FromBase64String(value));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly string tempParent = Path.GetFullPath(Path.GetTempPath());
        public readonly string Root;
        public readonly string SettingsFile;

        public Fixture()
        {
            Root = Path.Combine(tempParent, "AnodizeSettingsTests-" + Guid.NewGuid().ToString("N"));
            SettingsFile = Path.Combine(Root, "Setting.txt");
            Directory.CreateDirectory(Root);
        }

        public void Dispose()
        {
            string resolved = Path.GetFullPath(Root);
            string expectedPrefix = tempParent.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!resolved.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase) ||
                !Path.GetFileName(resolved).StartsWith("AnodizeSettingsTests-", StringComparison.Ordinal))
                throw new InvalidOperationException("Refusing cleanup outside the isolated test directory.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, true);
        }
    }
}

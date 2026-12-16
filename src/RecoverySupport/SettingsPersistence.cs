using System;
using System.IO;
using System.Text;

// Embedded into SettingClass by PatchSettings; no additional runtime DLL is needed.
internal static class SettingsPersistence
{
    internal static string ReadSavedLogFolder(string file)
    {
        if (!File.Exists(file)) return null;
        const string key = "Action log folder;";
        foreach (string entry in File.ReadAllLines(file, Encoding.GetEncoding("SHIFT-JIS")))
        {
            string line = entry.Trim();
            if (!line.StartsWith(key, StringComparison.OrdinalIgnoreCase)) continue;
            string folder = line.Substring(key.Length).Trim();
            bool drivePath = folder.Length >= 3 && Char.IsLetter(folder[0]) &&
                folder[1] == ':' && (folder[2] == '\\' || folder[2] == '/');
            bool networkPath = folder.StartsWith(@"\\", StringComparison.Ordinal);
            if ((!drivePath && !networkPath) || folder.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                throw new InvalidDataException("Action log folder must be a valid full folder path in " + file);
            try { return Path.GetFullPath(folder); }
            catch (ArgumentException error)
            { throw new InvalidDataException("Action log folder is invalid in " + file, error); }
            catch (NotSupportedException error)
            { throw new InvalidDataException("Action log folder is invalid in " + file, error); }
            catch (PathTooLongException error)
            { throw new InvalidDataException("Action log folder is too long in " + file, error); }
        }
        return null;
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

// Changes only native icon resources in a new copy; never loads executable code.
internal static class ApplyExecutableIcon
{
    private const int IconType = 3;
    private const int GroupType = 14;
    private sealed class Resource
    {
        internal readonly int? Id;
        internal readonly string Name;
        internal readonly ushort Language;
        internal Resource(IntPtr name, ushort language)
        {
            long value = name.ToInt64();
            Id = (value >= 0 && value <= ushort.MaxValue) ? (int?)value : null;
            Name = Id.HasValue ? null : Marshal.PtrToStringUni(name);
            Language = language;
        }
    }
    private sealed class IconFile
    {
        internal readonly byte[][] Frames;
        internal readonly byte[] Group;
        internal IconFile(byte[][] frames, byte[] group) { Frames = frames; Group = group; }
    }
    private delegate bool NameCallback(IntPtr module, IntPtr type, IntPtr name, IntPtr context);
    private delegate bool LanguageCallback(IntPtr module, IntPtr type, IntPtr name, ushort language, IntPtr context);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool FreeLibrary(IntPtr module);
    [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool EnumResourceNames(IntPtr module, IntPtr type, NameCallback callback, IntPtr context);
    [DllImport("kernel32.dll", EntryPoint = "EnumResourceLanguagesW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool EnumResourceLanguages(IntPtr module, IntPtr type, IntPtr name, LanguageCallback callback, IntPtr context);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr BeginUpdateResource(string path, [MarshalAs(UnmanagedType.Bool)] bool deleteExisting);
    [DllImport("kernel32.dll", EntryPoint = "UpdateResourceW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool UpdateResource(IntPtr update, IntPtr type, IntPtr name, ushort language, byte[] data, uint size);
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool EndUpdateResource(IntPtr update, [MarshalAs(UnmanagedType.Bool)] bool discard);

    private static int Main(string[] args)
    {
        if (args.Length != 3) { Console.Error.WriteLine("Usage: ApplyExecutableIcon.exe input.exe output.exe app.ico"); return 2; }
        string output = null;
        bool copied = false;
        IntPtr update = IntPtr.Zero;
        try
        {
            string input = Path.GetFullPath(args[0]);
            output = Path.GetFullPath(args[1]);
            if (String.Equals(input, output, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Input and output must be different files.");
            IconFile icon = ReadIcon(Path.GetFullPath(args[2]));
            List<Resource> groups = ReadResources(input, GroupType);
            List<Resource> oldIcons = ReadResources(input, IconType);
            File.Copy(input, output, false);
            copied = true;
            update = BeginUpdateResource(output, false);
            if (update == IntPtr.Zero) throw NativeError("BeginUpdateResource");
            foreach (Resource resource in oldIcons) Write(update, IconType, resource, null);
            HashSet<ushort> languages = new HashSet<ushort>();
            if (groups.Count == 0) groups.Add(new Resource(new IntPtr(1), 0));
            foreach (Resource group in groups)
            {
                Write(update, GroupType, group, icon.Group);
                languages.Add(group.Language);
            }
            foreach (ushort language in languages)
                for (int i = 0; i < icon.Frames.Length; i++)
                    Write(update, IconType, new Resource(new IntPtr(i + 1), language), icon.Frames[i]);
            bool committed = EndUpdateResource(update, false);
            update = IntPtr.Zero;
            if (!committed) throw NativeError("EndUpdateResource");
            Console.WriteLine("Updated " + groups.Count + " icon group(s), " + icon.Frames.Length + " frame(s): " + output);
            return 0;
        }
        catch (Exception error)
        {
            if (update != IntPtr.Zero && !EndUpdateResource(update, true))
                Console.Error.WriteLine("Could not discard resource update: " + Marshal.GetLastWin32Error());
            Console.Error.WriteLine(error.Message);
            if (copied)
                try { File.Delete(output); }
                catch (Exception cleanup) { Console.Error.WriteLine("Could not remove failed output: " + cleanup.Message); }
            return 1;
        }
    }

    private static IconFile ReadIcon(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        using (BinaryReader reader = new BinaryReader(new MemoryStream(bytes, false)))
        using (MemoryStream groupStream = new MemoryStream())
        using (BinaryWriter group = new BinaryWriter(groupStream))
        {
            if (bytes.Length < 6 || reader.ReadUInt16() != 0 || reader.ReadUInt16() != 1)
                throw new InvalidDataException("Expected a Windows ICO file.");
            ushort count = reader.ReadUInt16();
            if (count == 0 || bytes.Length < 6L + 16L * count)
                throw new InvalidDataException("Invalid ICO directory.");
            byte[][] frames = new byte[count][];
            group.Write((ushort)0); group.Write((ushort)1); group.Write(count);
            for (int i = 0; i < count; i++)
            {
                byte[] dimensions = reader.ReadBytes(4);
                ushort planes = reader.ReadUInt16();
                ushort bits = reader.ReadUInt16();
                uint size = reader.ReadUInt32();
                uint offset = reader.ReadUInt32();
                if (dimensions[3] != 0 || size == 0 || size > Int32.MaxValue || offset < 6L + 16L * count || (long)offset + size > bytes.Length)
                    throw new InvalidDataException("Invalid ICO image offset or size.");
                frames[i] = new byte[(int)size];
                Buffer.BlockCopy(bytes, (int)offset, frames[i], 0, (int)size);
                group.Write(dimensions); group.Write(planes); group.Write(bits); group.Write(size); group.Write((ushort)(i + 1));
            }
            return new IconFile(frames, groupStream.ToArray());
        }
    }

    private static List<Resource> ReadResources(string path, int type)
    {
        IntPtr module = LoadLibraryEx(path, IntPtr.Zero, 0x00000002 | 0x00000020);
        if (module == IntPtr.Zero) throw NativeError("LoadLibraryEx");
        try
        {
            List<Resource> resources = new List<Resource>();
            int languageError = 0;
            NameCallback names = delegate(IntPtr handle, IntPtr resourceType, IntPtr name, IntPtr context)
            {
                LanguageCallback languages = delegate(IntPtr ignoredModule, IntPtr ignoredType, IntPtr resourceName, ushort language, IntPtr ignoredContext)
                { resources.Add(new Resource(resourceName, language)); return true; };
                if (EnumResourceLanguages(handle, resourceType, name, languages, IntPtr.Zero)) return true;
                languageError = Marshal.GetLastWin32Error();
                return false;
            };
            bool success = EnumResourceNames(module, new IntPtr(type), names, IntPtr.Zero);
            int nameError = Marshal.GetLastWin32Error();
            if (languageError != 0) throw new Win32Exception(languageError, "EnumResourceLanguages failed.");
            if (!success && nameError != 1813 && nameError != 1812)
                throw new Win32Exception(nameError, "EnumResourceNames failed.");
            return resources;
        }
        finally { FreeLibrary(module); }
    }

    private static void Write(IntPtr update, int type, Resource resource, byte[] data)
    {
        IntPtr name = resource.Id.HasValue ? new IntPtr(resource.Id.Value) : Marshal.StringToHGlobalUni(resource.Name);
        try
        {
            if (!UpdateResource(update, new IntPtr(type), name, resource.Language, data, data == null ? 0 : (uint)data.Length))
                throw NativeError("UpdateResource");
        }
        finally { if (!resource.Id.HasValue) Marshal.FreeHGlobal(name); }
    }

    private static Win32Exception NativeError(string operation)
    { return new Win32Exception(Marshal.GetLastWin32Error(), operation + " failed."); }
}

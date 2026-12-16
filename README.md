# A-AnodizeSystem: original baseline

The `original-code-version` branch preserves the original application behavior
before the later scanner changes. The complete original VB project was lost with
the external drive. `src/` contains C# recovered by decompiling the preserved
original executable; it is not the original handwritten VB source.

## Version represented here

- Original executable SHA-256:
  `F7B7C4515201A4F398D2E806B06C548532192A9CA1E0F0CD96E881C75CD82AD0`.
- Barcode input requires exactly **42 fields / 41 commas**, followed by Enter/CR.
- Field 28 is unused. There is **no E230 text mapping** in this baseline.
- The later 43-field allowance, offline-startup fix and saved-folder persistence
  fix have not been applied to the application in `src/`.
- All 11 recovered C# files remain unchanged from the original decompilation.
  Project configuration uses the original four raw embedded resources to make
  the recovered source buildable with a current .NET SDK.

`BASELINE-PROVENANCE.json` records source/resource hashes and recovery details.

## Build

Use Windows, a current .NET SDK supporting C# 12, and .NET Framework 4.6.1
reference assemblies. Obtain these two interop assemblies from your existing
application installation and place them in `lib/`:

- `AxInterop.DATABUILDERAXLibLB.dll`
- `Interop.DATABUILDERAXLibLB.dll`

Then run:

```powershell
dotnet build .\src\WindowsApp1.csproj
```

Alternatively, point the project at the installed assemblies:

```powershell
dotnet build .\src\WindowsApp1.csproj -p:KeyenceInteropDirectory="C:\Path\To\InstalledApp"
```

The output is `src/bin/Debug/net461/WindowsApp1.exe`, targeting x86. The original
KEYENCE COM runtime is required to run the original application. Building does
not start the application or connect to a PLC.

## Other recovered material

- `reference-vb/Form2.vb`: scanner reference code recovered from a different VB
  build, with line endings normalized and its logic unchanged. It is provided
  for reference and is not compiled by the C# project.
- `installer-source/`: recovered standard, library-free and bundled installer
  support code, maintenance tools and tests from before our scanner changes.
  These are historical support tools; their patches are not applied to `src/`.
  Packaging scripts require their original payloads, vendor runtime, pinned
  Mono.Cecil dependency and build inputs. See the directory README.

Generated executables, third-party DLLs, installer payloads, saved settings,
production logs and local session history are not included.

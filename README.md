# A-AnodizeSystem: field 28 text at E230

The `field28-e230` branch contains the latest scanner source and both rebuilt
installers. The original baseline remains on `original-code-version`.

## Download an installer

- [Standard installer](installers/A-Anodize-Setup.exe): original KEYENCE
  communication at `192.168.251.1:8500`.
- [Library-free installer](installers/A-Anodize-LibraryFree-Setup.exe): managed
  Host Link driver at `192.168.251.1:8501`.

For the original machine setup, use Standard. Library-free requires the PLC's
Host Link service on port 8501. Checksums are in `installers/SHA256SUMS.txt`.

## Scanner change

- Field **28**, array index **27**, writes text starting at **E230**.
- The text buffer uses **11 words, E230-E240**, supporting up to **21 printable
  ASCII characters** plus a terminating NUL byte.
- Empty field 28 clears the buffer. Invalid text is reported before any barcode
  PLC writes; input is reset so the operator can rescan.
- Exactly **42 or 43 fields** are accepted, followed by Enter/CR while M9006 is 1.
  The optional field 43 is ignored. Earlier field mappings are unchanged.

## Source and build

`src/` is a buildable C# reconstruction of the preserved application with the
scanner, offline-startup and settings fixes. The complete original VB project
was lost. `reference-vb/Form2.vb` is an updated reference from a different VB
build and is not compiled by this project.

Build the C# project on Windows using a current .NET SDK and the original
application's two KEYENCE interop assemblies:

```powershell
dotnet build .\src\WindowsApp1.csproj -p:KeyenceInteropDirectory="C:\Path\To\StandardInstallation"
```

Alternatively, place the two interop DLLs in `lib/`. The project targets
.NET Framework 4.6.1 and x86; KEYENCE runtime software is needed to run this
original-driver C# reconstruction.

The shipped installers use targeted binary patches on the preserved original
executable, not the recompiled C# reconstruction. Their current patch and
validation source is under `BuildTools/` and `Tests/`. Supply the preserved
original executable as a private build input; it is not included in Git.

To rebuild both installers, provide the original interop assemblies and an
installed or previously extracted KEYENCE runtime. Choose an unused stage name:

```powershell
.\Build-Field28Installer.ps1 -StageName Field28Rebuild-20261216 `
  -OriginalExecutable "C:\Path\To\OriginalBackup\WindowsApp1.exe" `
  -OriginalInteropDirectory "C:\Path\To\StandardInstallation" `
  -VendorRuntimeDirectory "C:\Program Files (x86)\KEYENCE\KVComPlusLB\bin"
```

This requires the .NET Framework C# compiler. The script downloads Mono.Cecil
0.11.6 into the ignored `.cache/` folder if needed and verifies its package and
DLL hashes. It preserves the original executable hash guards and refuses to
overwrite an existing stage. Outputs are in the new stage's `Installers/`
directory. Generated outputs, the original backup executable and vendor DLLs
are not added to Git.

`installer-source/` contains the recovered installer, driver and maintenance
support code. Earlier scripts there retain historical workspace paths; use the
root build script for this version. The lost blue A artwork was unavailable,
so these installers retain the older original icon.

## Verification

Both installers passed fresh-directory installation checks and 18 settings tests
each. The managed scanner passed loopback-PLC tests for text packing, empty
clearing, length/character rejection before writes, retry, retained mappings,
field counts, M9006 and timeout behavior. The standard edition passed its
offline bundled-COM checks. No real PLC or production machine cycle was tested.

See `docs/field28-validation.json`, `FEATURE-PROVENANCE.json` and the scanner
test source. `docs/original-baseline-provenance.json` records the unchanged
historical baseline; its source hashes refer to `original-code-version`.

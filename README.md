# A-AnodizeSystem Keep Time and QR monitor

The field 28 build includes a live QR preview, last-scan viewer, daily diagnostic
log and standalone simulator. The original baseline remains on `original-code-version`.

## Keep Time for the HMI with a Float at E230

For Host Link on port 8501, use the [Keep Time Library-free installer](installers/KeepTime/A-Anodize-KeepTime-LibraryFree-Setup.exe).
The [Keep Time packages](installers/KeepTime/) support the two-word numerical
display at E230. The default text packages below write eleven words through
E240 and are incompatible with this HMI mapping.

The Keep Time edition expects a non-negative number in field 28 and sends its
Float value directly. Both `10` and `10.00` produce low word 0 at E230 and high
word 16672 at E231. It leaves E232–E240 untouched. The Library-free driver
reads back E230–E231 once after M9003 returns to 0. Standard reports driver
results only. Select **View QR** and **E230-E231** to inspect the transfer.
The standard field counts, wrong-count clear and first 27 mappings are unchanged.

For 42 or 43 fields, the Keep Time build rejects an empty time, text such as
`xx`, negative values and numbers outside the Float range before recipe writes.
Use a decimal point for fractions. An explicit zero is accepted. If M9006
interrupts input the scan is discarded and the operator can rescan.

Add `-KeepTime` to the installer build below with an unused stage name.
The equivalent compiler option for the C# reconstruction is
`-p:DefineConstants=KEEP_TIME`. Use `/define:KEEP_TIME` for the scanner and
viewer tests. Without these options the build and tests use the text edition.
The build script uses the same filenames in each stage. Published Keep Time
copies include `KeepTime` in their filenames to distinguish them.

## Test the text scanner without a PLC

Run [A-Anodize-QR-Simulator.exe](installers/A-Anodize-QR-Simulator.exe) on its own,
away from installed application files. It runs the embedded Library-free scanner
against a temporary loopback server on 127.0.0.1. No PLC configuration is loaded.
Use **Run scan** for the editable sample or **Open scanner** for keyboard input.
The sample has 42 fields and field 28 is `xx`. Select **Return zeros after write**
to reproduce an acknowledged write followed by an empty readback. **View QR**
shows the complete input and lets you inspect each PLC address and reply.

The other scenarios are a matching readback, a rejected write, a blocked scan
and a rejected readback. Run with `--self-test` for the automated checks.

## Download a text installer

- [Standard installer](installers/A-Anodize-Setup.exe): original KEYENCE
  communication at `192.168.251.1:8500`.
- [Library-free installer](installers/A-Anodize-LibraryFree-Setup.exe): managed
  Host Link driver at `192.168.251.1:8501`.

Use Library-free on an existing Host Link installation. Use Standard on a KEYENCE
driver installation. Both install side by side with the previous version. Use the
launcher in the new folder. An old shortcut still starts the old application.
The new defaults are `%LOCALAPPDATA%\A-AnodizeSystem-LibraryFree-QR-View2` and
`%LOCALAPPDATA%\A-AnodizeSystem-Portable-QR-View2`. Review any custom settings before
using the new copy. Checksums are in `installers/SHA256SUMS.txt`.

## Diagnose a scan

The dashboard previews only the last QR text. Open **View QR** for the full
scan, field count, overall result, **Copy QR** and **Open logs**. The table begins
at the first field with **All addresses** selected. Click a field or choose
a **PLC address** for its individual result. The transfer panel lists that scan's operations,
including both writes for numeric fields. **All addresses** shows the recorded
sequence, including the M9006 gate at Enter and both M9003 writes when completed.
Opening or changing the selection makes no PLC requests.

In Library-free, **TX** shows the command sent and **RX** shows the response.
**No readback** means the stored value was not checked. **No transfer** means
no operation was recorded for the selected address. Standard shows driver calls
and results without a Host Link transcript. The daily UTF-8 file is
`%LOCALAPPDATA%\A-AnodizeSystem\QR-Logs\QR-yyyy-MM-dd.log`.
Simulated scans go to the sibling `QR-Simulation` folder. Logs contain complete
plain-text scans and process data. Keep them private and remove old logs according
to your site's retention policy. Files are appended after a scan, error, or timeout.
If the file cannot be saved, the UI displays **LOG FAILED**.

After the final M9003 release, Library-free reads back the stored words once.
Keep Time uses `RDS EM230.U 2` and Text uses `RDS EM230.U 11`. No retries are added.
An `OK` confirms the Host Link command. For `xx`, EM230 should contain 30840
and the following ten words should be zero. **MATCH** confirms the snapshot only.
**MISMATCH** means at least one word differed. Check the logged TX, RX and
first differing address. Readback can fail after writes have already completed.
A communication failure uses the existing offline handling. Standard records
driver calls, returns and errors without requesting a readback.

An empty Enter is ignored without writing. For a nonempty incorrect field count,
the existing application clears E1 through E200. A completed modal scan now
clears the scanner buffer and stops its timeout. Blocked keys appear separately
in the log (up to 4096 keys per diagnostic preview). Numeric parsing warnings
are recorded alongside the writes and the header reports the count of skipped
numeric fields. The viewer lists every scanned field, including unmapped fields.
Only the scanner's configured field counts and PLC mappings are accepted.

## Text scanner mapping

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
.\Build-Field28Installer.ps1 -StageName Field28Rebuild-20261217 `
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
each. The managed scanner passed loopback-PLC tests for readback, error handling,
log failures, keyboard input, text packing, empty
clearing, length/character rejection before writes, retry, retained mappings,
field counts, M9006 and timeout behavior. The standard edition passed its
offline bundled-COM checks. No real PLC or production machine cycle was tested.

See `docs/field28-validation.json`, `FEATURE-PROVENANCE.json` and the scanner
test source. `docs/original-baseline-provenance.json` records the unchanged
historical baseline; its source hashes refer to `original-code-version`.

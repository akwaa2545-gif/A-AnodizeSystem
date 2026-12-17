[CmdletBinding()]
param(
    [ValidatePattern('^Field28[A-Za-z0-9-]+$')]
    [string] $StageName = 'Field28Release-20261216',
    [switch] $BaselineOnly,
    [switch] $KeepTime,
    [string] $OriginalExecutable = (Join-Path $PSScriptRoot 'build-inputs\original\WindowsApp1.exe'),
    [string] $OriginalInteropDirectory = (Join-Path $PSScriptRoot 'lib'),
    [string] $VendorRuntimeDirectory = (Join-Path ${env:ProgramFiles(x86)} 'KEYENCE\KVComPlusLB\bin')
)

$ErrorActionPreference = 'Stop'
if ($BaselineOnly -and $KeepTime) { throw 'KeepTime requires the field 28 scanner.' }
$root = $PSScriptRoot
$source = Join-Path $root 'installer-source'
$original = [IO.Path]::GetFullPath($OriginalInteropDirectory)
$originalExecutable = [IO.Path]::GetFullPath($OriginalExecutable)
$originalConfig = Join-Path $root 'src\app.config'
$stage = Join-Path $root $StageName
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$dependencyRoot = Join-Path $root '.cache\mono.cecil.0.11.6'
$cecil = Join-Path $dependencyRoot 'lib\net40\Mono.Cecil.dll'
$vendorRuntime = [IO.Path]::GetFullPath($VendorRuntimeDirectory)
if (Test-Path -LiteralPath $stage) { throw 'Stage already exists. Choose an unused StageName.' }
if ((Get-FileHash -LiteralPath $originalExecutable).Hash -ne 'F7B7C4515201A4F398D2E806B06C548532192A9CA1E0F0CD96E881C75CD82AD0') {
    throw 'The original executable does not match the verified baseline.'
}
if (-not (Test-Path -LiteralPath $vendorRuntime -PathType Container)) { throw 'The installed KEYENCE runtime is missing.' }
foreach ($name in @('AxInterop.DATABUILDERAXLibLB.dll','Interop.DATABUILDERAXLibLB.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $original $name) -PathType Leaf)) { throw "Missing original interop assembly: $name" }
}
if (-not (Test-Path -LiteralPath $cecil -PathType Leaf)) {
    $archive = Join-Path $root '.cache\mono.cecil.0.11.6.nupkg'
    [void][IO.Directory]::CreateDirectory((Split-Path -Parent $archive))
    if (-not (Test-Path -LiteralPath $archive)) {
        Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/mono.cecil/0.11.6/mono.cecil.0.11.6.nupkg' -OutFile $archive -UseBasicParsing -TimeoutSec 60
    }
    if ((Get-FileHash -LiteralPath $archive).Hash -ne 'D2A23832AAA948BA9A01ACC42B5726E34C5F995958F1B30D45C0E7C70B3A72D5') { throw 'Mono.Cecil package verification failed.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($archive, $dependencyRoot)
}
if ((Get-FileHash -LiteralPath $cecil).Hash -ne 'C41BDB9FFD3C5F6E17D2382C1012D73703E035E3F1100245FDD4E08C8DC6EB5B') { throw 'Mono.Cecil dependency verification failed.' }
[void][IO.Directory]::CreateDirectory($stage)
$tools = Join-Path $stage 'Tools'
[void][IO.Directory]::CreateDirectory($tools)
Copy-Item -LiteralPath $cecil -Destination (Join-Path $tools 'Mono.Cecil.dll')

function Compile([string] $Output, [string[]] $Sources, [string[]] $References, [string[]] $Options) {
    if (Test-Path -LiteralPath $Output) { throw "Compiler output exists: $Output" }
    $compilerArgs = @('/nologo', '/platform:x86', '/optimize+', "/out:$Output") + $Options
    if ($KeepTime) { $compilerArgs += '/define:KEEP_TIME' }
    $compilerArgs += @($References | ForEach-Object { '/reference:' + $_ })
    $compilerArgs += $Sources
    & $compiler @compilerArgs
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $Output" }
}
function Run-Patch([string] $Name, [string[]] $Arguments) {
    & (Join-Path $tools ($Name + '.exe')) @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Patch failed: $Name" }
}
function Require-Hash([string] $Path, [string] $Expected) {
    if ((Get-FileHash -LiteralPath $Path).Hash -ne $Expected) { throw "Unexpected baseline hash: $Path" }
}
function Make-Archive([string] $Directory, [string] $Destination) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::Open($Destination, [IO.Compression.ZipArchiveMode]::Create)
    try {
        $parent = Split-Path -Parent $Directory
        foreach ($file in Get-ChildItem -LiteralPath $Directory -File -Recurse) {
            $name = $file.FullName.Substring($parent.Length + 1).Replace('\', '/')
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file.FullName, $name, [IO.Compression.CompressionLevel]::Optimal)
        }
    } finally { $archive.Dispose() }
}

$forms = @('System.Windows.Forms.dll', 'System.Drawing.dll', 'System.Core.dll')
$originalInterop = @((Join-Path $original 'AxInterop.DATABUILDERAXLibLB.dll'), (Join-Path $original 'Interop.DATABUILDERAXLibLB.dll'))
$startupHelper = Join-Path $tools 'OfflineStartup.dll'
Compile $startupHelper @((Join-Path $source 'Maintenance\OfflineStartup.cs')) ($forms + $originalInterop) @('/target:library')
foreach ($name in @('PatchStartup', 'PatchSettings')) {
    $files = @((Join-Path $source ('Maintenance\' + $name + '.cs')))
    if ($name -eq 'PatchSettings') { $files += Join-Path $source 'Maintenance\SettingsPersistence.cs' }
    Compile (Join-Path $tools ($name + '.exe')) $files @($cecil, 'System.Core.dll') @('/target:exe')
}
Compile (Join-Path $tools 'PatchPortable.exe') @((Join-Path $source 'Portable\PatchPortable.cs')) @($cecil, 'System.Core.dll') @('/target:exe')
Compile (Join-Path $tools 'PatchBundle.exe') @((Join-Path $source 'BundleTest\PatchBundle.cs')) @($cecil, 'System.Core.dll') @('/target:exe')
if (-not $BaselineOnly) {
    Compile (Join-Path $tools 'PatchScannerField28.exe') @((Join-Path $root 'BuildTools\PatchScannerField28.cs'), (Join-Path $root 'BuildTools\ScannerField28Text.cs'), (Join-Path $root 'BuildTools\PatchQrMonitor.cs')) ($forms + @($cecil)) @('/target:exe')
}
$startup = Join-Path $stage 'StartupPatched.exe'
Run-Patch 'PatchStartup' @($originalExecutable, $startup, $startupHelper)
Require-Hash $startup 'A048499C20CB0F308BA161798A759345E5F131EBEE8276186ACB9C84DBCC1E8A'

$library = Join-Path $stage 'LibraryFreeCandidate'
$portable = Join-Path $stage 'PortableCandidate'
[void][IO.Directory]::CreateDirectory($library)
[void][IO.Directory]::CreateDirectory($portable)
Compile (Join-Path $library 'Interop.DATABUILDERAXLibLB.dll') @((Join-Path $source 'Portable\ManagedInterop.cs')) @() @('/target:library')
$driverSources = @('ManagedControls.cs','NativeTransport.cs','NativePlcClient.cs','PortableConfiguration.cs') | ForEach-Object { Join-Path $source ('Portable\' + $_) }
Compile (Join-Path $library 'AxInterop.DATABUILDERAXLibLB.dll') $driverSources ($forms + @((Join-Path $library 'Interop.DATABUILDERAXLibLB.dll'))) @('/target:library', ('/resource:' + (Join-Path $source 'Portable\device-map.csv') + ',device-map.csv'))
$qrSources = @()
if (-not $BaselineOnly) {
    $qrSources = @('QrScanLog.cs','QrScanner.cs','QrMonitor.cs','QrTransferView.cs') | ForEach-Object { Join-Path $root ('src\RecoverySupport\' + $_) }
}
Compile (Join-Path $library 'OfflineStartup.dll') (@((Join-Path $source 'Portable\OfflineStartup.cs')) + $qrSources) ($forms + @((Join-Path $library 'Interop.DATABUILDERAXLibLB.dll'), (Join-Path $library 'AxInterop.DATABUILDERAXLibLB.dll'))) @('/target:library','/define:LIBRARY_FREE')
foreach ($file in $originalInterop) { Copy-Item -LiteralPath $file -Destination $portable }
Compile (Join-Path $portable 'OfflineStartup.dll') (@((Join-Path $source 'BundleTest\BundleOfflineStartup.cs')) + $qrSources) ($forms + $originalInterop) @('/target:library')

$binaryRecords = @()
foreach ($variant in @('LibraryFreeCandidate', 'PortableCandidate')) {
    $directory = Join-Path $stage $variant
    $branch = Join-Path $stage ($variant + '-branch.exe')
    $settings = Join-Path $stage ($variant + '-settings.exe')
    $patchName = if ($variant -eq 'LibraryFreeCandidate') { 'PatchPortable' } else { 'PatchBundle' }
    Run-Patch $patchName @($startup, $branch, (Join-Path $directory 'OfflineStartup.dll'))
    Run-Patch 'PatchSettings' @($branch, $settings)
    if ($BaselineOnly) { Copy-Item -LiteralPath $settings -Destination (Join-Path $directory 'WindowsApp1.exe') }
    else { Run-Patch 'PatchScannerField28' @($settings, (Join-Path $directory 'WindowsApp1.exe'), (Join-Path $directory 'OfflineStartup.dll')) }
    Copy-Item -LiteralPath $originalConfig -Destination (Join-Path $directory 'WindowsApp1.exe.config')
    $binaryRecords += [pscustomobject]@{ Variant=$variant; SettingsInputHash=(Get-FileHash -LiteralPath $settings).Hash; OutputSha256=(Get-FileHash -LiteralPath (Join-Path $directory 'WindowsApp1.exe')).Hash }
}
$binaryRecords | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $stage 'binary-manifest.json') -Encoding UTF8
if ($BaselineOnly) { Write-Output ('Baseline binaries ready: ' + $stage); return }

# Reuse the older application's icon because the supplied blue A asset was lost.
Add-Type -AssemblyName System.Drawing
$icon = [Drawing.Icon]::ExtractAssociatedIcon($originalExecutable)
$iconFile = Join-Path $stage 'OriginalApplication.ico'
$iconStream = [IO.File]::Create($iconFile)
try { $icon.Save($iconStream) } finally { $iconStream.Dispose(); $icon.Dispose() }
$iconOption = '/win32icon:' + $iconFile
foreach ($mode in @('Offline', 'Online')) {
    $definitions = if ($mode -eq 'Online') { @('/define:ONLINE') } else { @() }
    Compile (Join-Path $library ('A-Anodize-' + $mode + '.exe')) @((Join-Path $source 'Portable\PortableLauncher.cs')) $forms (@('/target:winexe', $iconOption) + $definitions)
    $definition = if ($mode -eq 'Online') { '/define:ONLINE' } else { '/define:OFFLINE' }
    $name = 'A-Anodize-' + $mode + '.exe'
    Compile (Join-Path $portable $name) @((Join-Path $source 'BundleTest\ModeLauncher.cs')) $forms @('/target:winexe', $iconOption, $definition)
    Copy-Item -LiteralPath $originalConfig -Destination (Join-Path $portable ($name + '.config'))
}
Compile (Join-Path $library 'HostLinkReadProbe.exe') @((Join-Path $source 'Portable\HostLinkReadProbe.cs')) @('System.Core.dll') @('/target:exe')
Compile (Join-Path $portable 'BundleLauncher.exe') @((Join-Path $source 'BundleTest\BundleLauncher.cs')) $forms @('/target:winexe', $iconOption)
Compile (Join-Path $portable 'BundleProbe.exe') @((Join-Path $source 'BundleTest\BundleProbe.cs')) ($forms + $originalInterop) @('/target:exe')
Copy-Item -LiteralPath (Join-Path $source 'BundleTest\BundleLauncher.exe.config') -Destination $portable
Copy-Item -LiteralPath (Join-Path $source 'BundleTest\KeyenceRuntime.manifest') -Destination $portable
Copy-Item -LiteralPath $vendorRuntime -Destination (Join-Path $portable 'KeyenceRuntime') -Recurse
[IO.File]::WriteAllText((Join-Path $portable 'Setting.txt'), '')
$qrRange = 'EM230-EM240'
$fieldNotes = @'
Field 28 (zero-based index 27) writes text to E230 using 11 words (E230-E240).
Maximum 21 printable ASCII characters. Empty clears the text buffer.
Invalid field-28 text is reported before any barcode PLC writes. Rescan after correcting it.
'@
if ($KeepTime) {
    $qrRange = 'EM230-EM231'
    $fieldNotes = @'
Keep Time edition for a 2-word Float at E230-E231. Field 28 (index 27) must be numeric.
Use a decimal point, for example 10.00. The value is sent without unit conversion.
Blank, negative and invalid times stop the scan before recipe writes. Explicit zero is valid.
If M9006 blocks a key during input, rescan the entire barcode when ready.
Only use this edition with the matching PLC and HMI mapping. Never use the text edition for this mapping.
'@
}
$notes = @"
A-Anodize QR monitor - All addresses (2026-12-17)
The dashboard shows only the scanned QR. View QR opens the full scan and log.
The header shows the field count and overall scan result. No field is preselected.
Select a field or PLC address to inspect this scan. TX is sent, RX is received.
OK acknowledges the command. Only a separate read can verify stored words.
Selecting an address never contacts the PLC.
QR logs contain the full scan and PLC operations. Keep production files private.
Location: %LOCALAPPDATA%\A-AnodizeSystem\QR-Logs
Library-free reads $qrRange once after M9003 returns to 0. No writes are repeated.
MATCH verifies the words at the time of the read, not acceptance by PLC logic.
The Standard driver reports call results only, without a readback.
For simulation use the standalone QR simulator. Its logs are kept separately.
Barcode fields: accept exactly 42 or 43 comma-separated fields, followed by Enter/CR.
$fieldNotes
All earlier barcode field mappings remain unchanged. Optional field 43 is ignored.
Original PLC IP remains 192.168.251.1. Standard port 8500; library-free host-link port 8501.
Start the Offline launcher for disconnected use. Online requires the matching PLC protocol.
Built from the preserved original executable and recovered patches. Older icon retained.
"@
[IO.File]::WriteAllText((Join-Path $library 'README.txt'), $notes)
[IO.File]::WriteAllText((Join-Path $portable 'README.txt'), $notes)
$packaging = Join-Path $stage 'Installers'
[void][IO.Directory]::CreateDirectory($packaging)
Make-Archive $library (Join-Path $packaging 'LibraryFreePayload.zip')
Make-Archive $portable (Join-Path $packaging 'payload.zip')
$installerRefs = $forms + @('System.IO.Compression.dll','System.IO.Compression.FileSystem.dll')
Compile (Join-Path $packaging 'A-Anodize-LibraryFree-Setup.exe') @((Join-Path $source 'Portable\LibraryFreeInstaller.cs')) $installerRefs @('/target:winexe', $iconOption, ('/resource:' + (Join-Path $packaging 'LibraryFreePayload.zip') + ',payload.zip'))
Compile (Join-Path $packaging 'A-Anodize-Setup.exe') @((Join-Path $source 'Installer\Installer.cs')) $installerRefs @('/target:winexe', $iconOption, ('/resource:' + (Join-Path $packaging 'payload.zip') + ',payload.zip'))
$embedded = @('WindowsApp1.exe','Interop.DATABUILDERAXLibLB.dll','AxInterop.DATABUILDERAXLibLB.dll','OfflineStartup.dll') |
    ForEach-Object { '/resource:' + (Join-Path $library $_) + ',' + $_ }
Compile (Join-Path $packaging 'A-Anodize-QR-Simulator.exe') @((Join-Path $root 'Tests\QrSimulator.cs')) $forms (@('/target:winexe', $iconOption) + $embedded)
$packageRecords = Get-ChildItem -LiteralPath $packaging -File | ForEach-Object { [pscustomobject]@{ Path=$_.FullName; Sha256=(Get-FileHash -LiteralPath $_.FullName).Hash; Bytes=$_.Length } }
$packageRecords | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $stage 'package-manifest.json') -Encoding UTF8
Write-Output ('Rebuilt field-28 installers: ' + $packaging)

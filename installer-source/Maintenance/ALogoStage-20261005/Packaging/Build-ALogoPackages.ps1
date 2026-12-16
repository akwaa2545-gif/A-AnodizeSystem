[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$stageRoot = Split-Path -Parent $PSScriptRoot
$appRoot = Split-Path -Parent (Split-Path -Parent $stageRoot)
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) { throw 'The .NET Framework x86 compiler is missing.' }

function Get-StreamHash([System.IO.Stream] $Stream) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($sha.ComputeHash($Stream)).Replace('-', '') }
    finally { $sha.Dispose() }
}

function Get-ArchiveManifest([string] $Path) {
    $archive = [System.IO.Compression.ZipFile]::OpenRead($Path)
    try {
        foreach ($entry in $archive.Entries) {
            $stream = $entry.Open()
            try {
                [pscustomobject]@{
                    Name = $entry.FullName
                    Length = $entry.Length
                    Sha256 = Get-StreamHash $stream
                    LastWriteTime = $entry.LastWriteTime.ToString('o')
                    ExternalAttributes = $entry.ExternalAttributes
                }
            } finally { $stream.Dispose() }
        }
    } finally { $archive.Dispose() }
}

function Build-Archive([string] $Original, [string] $Destination, [hashtable] $Replacements) {
    if (Test-Path -LiteralPath $Destination) { throw "Output already exists: $Destination" }
    $before = @(Get-ArchiveManifest $Original)
    if (@($before.Name | Select-Object -Unique).Count -ne $before.Count) { throw "Duplicate ZIP entry in $Original" }
    if ([System.IO.Path]::GetFileName($Original) -ne 'LibraryFreePayload.zip') {
        $settings = @($before | Where-Object Name -CEQ 'PortableCandidate\Setting.txt')
        if ($settings.Count -ne 1 -or $settings[0].Length -ne 0) { throw "Expected empty distribution settings in $Original" }
    }
    foreach ($name in $Replacements.Keys) {
        if (@($before | Where-Object Name -CEQ $name).Count -ne 1) { throw "Expected one entry: $name" }
        if (!(Test-Path -LiteralPath $Replacements[$name] -PathType Leaf)) { throw "Missing replacement: $($Replacements[$name])" }
    }
    Copy-Item -LiteralPath $Original -Destination $Destination
    $archive = [System.IO.Compression.ZipFile]::Open($Destination, [System.IO.Compression.ZipArchiveMode]::Update)
    try {
        foreach ($name in $Replacements.Keys) {
            $old = $archive.GetEntry($name)
            $timestamp = $old.LastWriteTime
            $attributes = $old.ExternalAttributes
            $old.Delete()
            $entry = $archive.CreateEntry($name, [System.IO.Compression.CompressionLevel]::Optimal)
            $entry.LastWriteTime = $timestamp
            $entry.ExternalAttributes = $attributes
            $source = [System.IO.File]::OpenRead($Replacements[$name])
            $target = $entry.Open()
            try { $source.CopyTo($target) }
            finally { $target.Dispose(); $source.Dispose() }
        }
    } finally { $archive.Dispose() }
    $after = @(Get-ArchiveManifest $Destination)
    if ($before.Count -ne $after.Count) { throw "Entry count changed in $Destination" }
    foreach ($prior in $before) {
        $current = @($after | Where-Object Name -CEQ $prior.Name)
        if ($current.Count -ne 1) { throw "Missing or duplicate entry: $($prior.Name)" }
        $expectedHash = if ($Replacements.ContainsKey($prior.Name)) {
            (Get-FileHash -LiteralPath $Replacements[$prior.Name] -Algorithm SHA256).Hash
        } else { $prior.Sha256 }
        if ($current[0].Sha256 -ne $expectedHash -or
            $current[0].LastWriteTime -ne $prior.LastWriteTime -or
            $current[0].ExternalAttributes -ne $prior.ExternalAttributes) {
            throw "Archive verification failed: $($prior.Name)"
        }
    }
    [pscustomobject]@{
        Source = $Original
        Output = $Destination
        Entries = $after.Count
        ReplacedEntries = @($Replacements.Keys | Sort-Object)
        SourceSha256 = (Get-FileHash -LiteralPath $Original -Algorithm SHA256).Hash
        OutputSha256 = (Get-FileHash -LiteralPath $Destination -Algorithm SHA256).Hash
    }
}

function Build-Installer([string] $Source, [string] $Payload, [string] $Destination) {
    if (Test-Path -LiteralPath $Destination) { throw "Output already exists: $Destination" }
    $arguments = @('/nologo', '/target:winexe', '/platform:x86', "/out:$Destination",
        "/win32icon:$(Join-Path $stageRoot 'Branding\app.ico')",
        "/resource:$Payload,payload.zip", '/reference:System.Windows.Forms.dll',
        '/reference:System.Drawing.dll', '/reference:System.Core.dll',
        '/reference:System.IO.Compression.dll', '/reference:System.IO.Compression.FileSystem.dll', $Source)
    & $compiler @arguments
    if ($LASTEXITCODE -ne 0) { throw "Installer compilation failed: $Source" }
    [pscustomobject]@{
        Source = $Source
        SourceSha256 = (Get-FileHash -LiteralPath $Source -Algorithm SHA256).Hash
        Output = $Destination
        OutputSha256 = (Get-FileHash -LiteralPath $Destination -Algorithm SHA256).Hash
        Compiler = $compiler
        Arguments = $arguments
    }
}

$libraryExe = Join-Path $stageRoot 'LibraryFreeCandidate\WindowsApp1.exe'
$portableExe = Join-Path $stageRoot 'PortableCandidate\WindowsApp1.exe'
$libraryPayload = Join-Path $PSScriptRoot 'LibraryFreePayload.zip'
$portableArchive = Join-Path $PSScriptRoot 'PortableCandidate.zip'
$vendorPayload = Join-Path $PSScriptRoot 'payload.zip'
$artifacts = @(
    Build-Archive (Join-Path $appRoot 'Portable\LibraryFreePayload.zip') $libraryPayload @{
        'LibraryFreeCandidate/WindowsApp1.exe' = $libraryExe
        'LibraryFreeCandidate/A-Anodize-Offline.exe' = (Join-Path $stageRoot 'LibraryFreeCandidate\A-Anodize-Offline.exe')
        'LibraryFreeCandidate/A-Anodize-Online.exe' = (Join-Path $stageRoot 'LibraryFreeCandidate\A-Anodize-Online.exe')
    }
    Build-Archive (Join-Path $appRoot 'PortableCandidate.zip') $portableArchive @{
        'PortableCandidate\WindowsApp1.exe' = $portableExe
        'PortableCandidate\A-Anodize-Offline.exe' = (Join-Path $stageRoot 'PortableCandidate\A-Anodize-Offline.exe')
        'PortableCandidate\A-Anodize-Online.exe' = (Join-Path $stageRoot 'PortableCandidate\A-Anodize-Online.exe')
        'PortableCandidate\BundleLauncher.exe' = (Join-Path $stageRoot 'PortableCandidate\BundleLauncher.exe')
    }
    Build-Archive (Join-Path $appRoot 'Installer\payload.zip') $vendorPayload @{
        'PortableCandidate\WindowsApp1.exe' = $portableExe
        'PortableCandidate\A-Anodize-Offline.exe' = (Join-Path $stageRoot 'PortableCandidate\A-Anodize-Offline.exe')
        'PortableCandidate\A-Anodize-Online.exe' = (Join-Path $stageRoot 'PortableCandidate\A-Anodize-Online.exe')
        'PortableCandidate\BundleLauncher.exe' = (Join-Path $stageRoot 'PortableCandidate\BundleLauncher.exe')
    }
    Build-Installer (Join-Path $appRoot 'Portable\LibraryFreeInstaller.cs') $libraryPayload (Join-Path $PSScriptRoot 'A-Anodize-LibraryFree-Setup.exe')
    Build-Installer (Join-Path $appRoot 'Installer\Installer.cs') $vendorPayload (Join-Path $PSScriptRoot 'A-Anodize-Setup.exe')
)
$artifacts | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'build-manifest.json') -Encoding UTF8
$artifacts | Select-Object Output, OutputSha256 | Format-List

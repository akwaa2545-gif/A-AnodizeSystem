[CmdletBinding()]
param(
    [ValidateSet('All', 'LibraryFree', 'Portable')]
    [string] $Package = 'All',
    [ValidatePattern('^[A-Za-z0-9-]*$')]
    [string] $RunLabel = '',
    [string] $TestRoot = [System.IO.Path]::GetTempPath(),
    [ValidateRange(45, 300)]
    [int] $TimeoutSeconds = 180
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$stageRoot = Split-Path -Parent $PSScriptRoot
$appRoot = Split-Path -Parent (Split-Path -Parent $stageRoot)
if (![System.IO.Path]::IsPathRooted($TestRoot)) { throw 'TestRoot must be an absolute path.' }
$testParent = [System.IO.Path]::GetFullPath($TestRoot)
$harness = Join-Path $appRoot 'Maintenance\tests\SettingsPersistenceTests.exe'
if (!(Test-Path -LiteralPath $harness -PathType Leaf)) { throw 'Build SettingsPersistenceTests.exe before package verification.' }

function Invoke-BoundedCheck([string] $Executable, [string] $Arguments, [string] $WorkingDirectory, [string] $LogName) {
    $start = New-Object System.Diagnostics.ProcessStartInfo
    $start.FileName = $Executable
    $start.Arguments = $Arguments
    $start.WorkingDirectory = $WorkingDirectory
    $start.UseShellExecute = $false
    $start.CreateNoWindow = $true
    $start.WindowStyle = [System.Diagnostics.ProcessWindowStyle]::Hidden
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    $process = [System.Diagnostics.Process]::Start($start)
    if ($null -eq $process) { throw "Process could not start: $Executable" }
    try {
        $outputTask = $process.StandardOutput.ReadToEndAsync()
        $errorTask = $process.StandardError.ReadToEndAsync()
        $elapsed = [System.Diagnostics.Stopwatch]::StartNew()
        while (!$process.WaitForExit(1000) -and $elapsed.Elapsed.TotalSeconds -lt $TimeoutSeconds) { }
        $timedOut = !$process.HasExited
        if ($timedOut) {
            $process.Kill()
            [void]$process.WaitForExit(5000)
        }
        $output = $outputTask.GetAwaiter().GetResult() + $errorTask.GetAwaiter().GetResult()
        if ($timedOut) { $output += "`r`nTIMEOUT after $TimeoutSeconds seconds." }
        $output | Set-Content -LiteralPath (Join-Path $PSScriptRoot $LogName) -Encoding UTF8
        if ($timedOut) { throw "Check exceeded $TimeoutSeconds seconds: $Executable; see $LogName" }
        if ($process.ExitCode -ne 0) { throw "Check failed with exit $($process.ExitCode): $Executable; see $LogName" }
        [pscustomobject]@{ Executable = $Executable; Arguments = $Arguments; ExitCode = $process.ExitCode; Log = $LogName }
    } finally { $process.Dispose() }
}

$results = @()
foreach ($packageSpec in @(
    [pscustomobject]@{ Name = 'LibraryFree'; Installer = 'A-Anodize-LibraryFree-Setup.exe'; Candidate = 'LibraryFreeCandidate' }
    [pscustomobject]@{ Name = 'Portable'; Installer = 'A-Anodize-Setup.exe'; Candidate = 'PortableCandidate' }
)) {
    if ($Package -ne 'All' -and $Package -ne $packageSpec.Name) { continue }
    $suffix = if ($RunLabel) { '-' + $RunLabel } else { '' }
    $destination = Join-Path $testParent ('TestInstall-' + $packageSpec.Name + $suffix)
    if (Test-Path -LiteralPath $destination) { throw "Test destination already exists: $destination" }
    $installerPath = Join-Path $PSScriptRoot $packageSpec.Installer
    $nativeIcon = [System.Drawing.Icon]::ExtractAssociatedIcon($installerPath)
    if ($null -eq $nativeIcon -or $nativeIcon.Width -lt 1) { throw "Native installer icon is missing: $installerPath" }
    try {
        $iconStream = [System.IO.File]::Create((Join-Path $PSScriptRoot ($packageSpec.Name + $suffix + '-native.ico')))
        try { $nativeIcon.Save($iconStream) } finally { $iconStream.Dispose() }
        $preview = $nativeIcon.ToBitmap()
        try { $preview.Save((Join-Path $PSScriptRoot ($packageSpec.Name + $suffix + '-native.png'))) }
        finally { $preview.Dispose() }
    } finally { $nativeIcon.Dispose() }
    $results += Invoke-BoundedCheck (Join-Path $PSScriptRoot $packageSpec.Installer) ('--test-install "' + $destination + '"') $PSScriptRoot ($packageSpec.Name + $suffix + '-installer.log')
    $executables = @('WindowsApp1.exe', 'A-Anodize-Offline.exe', 'A-Anodize-Online.exe')
    if ($packageSpec.Name -eq 'Portable') { $executables += 'BundleLauncher.exe' }
    foreach ($name in $executables) {
        $installedHash = (Get-FileHash -LiteralPath (Join-Path $destination $name) -Algorithm SHA256).Hash
        $expectedHash = (Get-FileHash -LiteralPath (Join-Path $stageRoot ($packageSpec.Candidate + '\' + $name)) -Algorithm SHA256).Hash
        if ($installedHash -ne $expectedHash) { throw "Installer executable hash mismatch: $($packageSpec.Name)\$name" }
    }
    $results += Invoke-BoundedCheck $harness ('"' + $destination + '"') $PSScriptRoot ($packageSpec.Name + $suffix + '-settings.log')
}
$manifestName = 'test-manifest' + $(if ($RunLabel) { '-' + $RunLabel } else { '' }) + '.json'
$results | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $PSScriptRoot $manifestName) -Encoding UTF8
$results | Format-List

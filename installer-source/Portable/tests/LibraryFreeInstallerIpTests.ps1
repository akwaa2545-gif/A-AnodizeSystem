$ErrorActionPreference = 'Stop'

$installer = Join-Path $PSScriptRoot '..\A-Anodize-LibraryFree-Setup.exe'
$testRoot = Join-Path ([IO.Path]::GetTempPath()) ('A-Anodize-Installer-IP-' + [Guid]::NewGuid().ToString('N'))
$expectedRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
$testRoot = [IO.Path]::GetFullPath($testRoot)
if (-not $testRoot.StartsWith($expectedRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Test folder must stay under the temporary directory.'
}

try {
    $custom = Join-Path $testRoot 'custom'
    $process = Start-Process -FilePath $installer -ArgumentList @('--test-install', ('"' + $custom + '"'), '10.249.166.12') -Wait -PassThru
    if ($process.ExitCode -ne 0) { throw "Custom-IP installation failed: $($process.ExitCode)" }
    $config = Join-Path $custom 'plc.config'
    if (-not (Test-Path -LiteralPath $config)) { throw 'Installer did not create plc.config.' }
    [xml]$document = Get-Content -LiteralPath $config -Raw
    if ($document.plc.host -cne '10.249.166.12' -or $document.plc.port -ne '8501') {
        throw 'Installer saved the wrong PLC endpoint.'
    }
    $invalid = Join-Path $testRoot 'invalid'
    $process = Start-Process -FilePath $installer -ArgumentList @('--test-install', ('"' + $invalid + '"'), '10.249.166.12 ' ) -Wait -PassThru
    if ($process.ExitCode -eq 0 -or (Test-Path -LiteralPath $invalid)) {
        throw 'Installer accepted a PLC IP with trailing whitespace.'
    }
    Write-Output 'PASS: custom PLC IP is saved; malformed IP is rejected before installation.'
}
finally {
    if (Test-Path -LiteralPath $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force }
}

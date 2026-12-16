$ErrorActionPreference = 'Stop'
$appRoot = Split-Path -Parent $PSScriptRoot
$stage = Join-Path $PSScriptRoot 'ALogoStage-20261005'
$backup = Join-Path $appRoot 'Backups\ALogo-20261005'
if (Test-Path -LiteralPath $backup) { throw 'Backup already exists; deployment is not repeatable.' }
$prior = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'LogoStage-20261005\deployment-manifest.json') -Raw | ConvertFrom-Json
$binaries = Get-Content -LiteralPath (Join-Path $stage 'binary-manifest.json') -Raw | ConvertFrom-Json
$packages = Get-Content -LiteralPath (Join-Path $stage 'Packaging\build-manifest.json') -Raw | ConvertFrom-Json
if ($binaries.Count -ne 8 -or $packages.Count -ne 5) { throw 'Unexpected staged artifact count.' }
$records = New-Object 'System.Collections.Generic.List[object]'
function Add-Replacement([string] $Destination, [string] $Source, [string] $ExpectedOld, [string] $ExpectedNew, [string] $BackupRelative) {
    $records.Add([pscustomobject]@{ Path = $Destination; Source = $Source; OldHash = $ExpectedOld; Hash = $ExpectedNew; BackupPath = (Join-Path $backup $BackupRelative) })
}
foreach ($entry in $prior) {
    $relative = $entry.Path.Substring($appRoot.Length + 1)
    $sourceRelative = $relative
    if ($relative.StartsWith('BundleTest\')) { $sourceRelative = $relative.Replace('BundleTest\', 'PortableCandidate\') }
    if ($relative.StartsWith('Installer\PayloadStage\PortableCandidate\')) { $sourceRelative = $relative.Substring('Installer\PayloadStage\'.Length) }
    $source = Join-Path $stage $sourceRelative
    $staged = @($binaries | Where-Object Path -EQ $source)
    if ($staged.Count -eq 0) {
        $source = Join-Path $stage ('Packaging\' + [System.IO.Path]::GetFileName($relative))
        $staged = @($packages | Where-Object Output -EQ $source)
        if ($staged.Count -ne 1) { throw "Missing staged package: $relative" }
        $newHash = $staged[0].OutputSha256
    } elseif ($staged.Count -eq 1) { $newHash = $staged[0].Hash }
    else { throw "Duplicate stage entry: $relative" }
    Add-Replacement $entry.Path $source $entry.Hash $newHash $relative
}
$installed = Join-Path $env:LOCALAPPDATA 'A-AnodizeSystem-LibraryFree'
if (Test-Path -LiteralPath $installed -PathType Container) {
    foreach ($name in @('WindowsApp1.exe', 'A-Anodize-Offline.exe', 'A-Anodize-Online.exe')) {
        $original = Join-Path $appRoot ('LibraryFreeCandidate\' + $name)
        $old = @($prior | Where-Object Path -EQ $original)
        $source = Join-Path $stage ('LibraryFreeCandidate\' + $name)
        $new = @($binaries | Where-Object Path -EQ $source)
        if ($old.Count -ne 1 -or $new.Count -ne 1) { throw 'Installed app mapping is incomplete.' }
        Add-Replacement (Join-Path $installed $name) $source $old[0].Hash $new[0].Hash ('InstalledLibraryFree\' + $name)
    }
}
foreach ($asset in @('alogo.png', 'logo.png', 'app.ico', 'icon-preview.png')) {
    $destination = Join-Path $appRoot ('Branding\' + $asset)
    $source = Join-Path $stage ('Branding\' + $(if ($asset -eq 'logo.png') { 'alogo.png' } else { $asset }))
    $oldHash = if (Test-Path -LiteralPath $destination -PathType Leaf) { (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash } else { $null }
    Add-Replacement $destination $source $oldHash (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash ('Branding\' + $asset)
}
$rootLogo = Join-Path (Split-Path -Parent $appRoot) 'alogo.png'
if ((Get-FileHash -LiteralPath $rootLogo).Hash -ne (Get-FileHash -LiteralPath (Join-Path $stage 'Branding\alogo.png')).Hash) { throw 'Source logo changed after staging.' }
$running = @(Get-Process -ErrorAction Stop | Where-Object { $_.Path -and $records.Path -contains $_.Path })
if ($running.Count -gt 0) { throw 'Close the application and launchers before deploying.' }
foreach ($entry in $records) {
    if ((Get-FileHash -LiteralPath $entry.Source -Algorithm SHA256).Hash -ne $entry.Hash) { throw "Staged artifact changed: $($entry.Source)" }
    if ($entry.OldHash) {
        if ((Get-FileHash -LiteralPath $entry.Path -Algorithm SHA256).Hash -ne $entry.OldHash) { throw "Destination changed: $($entry.Path)" }
    } elseif (Test-Path -LiteralPath $entry.Path) { throw "New asset destination already exists: $($entry.Path)" }
    foreach ($suffix in @('.alogo-new', '.alogo-rollback.bak')) {
        if (Test-Path -LiteralPath ($entry.Path + $suffix)) { throw "Deployment temporary path exists: $($entry.Path + $suffix)" }
    }
}
$settings = New-Object 'System.Collections.Generic.List[object]'
foreach ($directory in @('Release', 'LibraryFreeCandidate', 'PortableCandidate', 'BundleTest', 'Installer\PayloadStage\PortableCandidate')) {
    $path = Join-Path $appRoot ($directory + '\Setting.txt')
    $hash = if (Test-Path -LiteralPath $path) { (Get-FileHash -LiteralPath $path).Hash } else { $null }
    $settings.Add([pscustomobject]@{ Path = $path; Hash = $hash; BackupPath = (Join-Path $backup ($directory + '\Setting.txt')) })
}
if (Test-Path -LiteralPath $installed -PathType Container) {
    $path = Join-Path $installed 'Setting.txt'
    $hash = if (Test-Path -LiteralPath $path) { (Get-FileHash -LiteralPath $path).Hash } else { $null }
    $settings.Add([pscustomobject]@{ Path = $path; Hash = $hash; BackupPath = (Join-Path $backup 'InstalledLibraryFree\Setting.txt') })
}
foreach ($entry in @($records.ToArray()) + @($settings.ToArray())) {
    $oldHash = if ($entry.PSObject.Properties.Name -contains 'OldHash') { $entry.OldHash } else { $entry.Hash }
    if ($oldHash) {
        [void][System.IO.Directory]::CreateDirectory((Split-Path -Parent $entry.BackupPath))
        [System.IO.File]::Copy($entry.Path, $entry.BackupPath, $false)
        if ((Get-FileHash -LiteralPath $entry.BackupPath).Hash -ne $oldHash) { throw "Backup verification failed: $($entry.Path)" }
    }
}
ConvertTo-Json -InputObject $records.ToArray() -Depth 3 | Set-Content -LiteralPath (Join-Path $backup 'deployment-plan.json') -Encoding UTF8
$committed = New-Object 'System.Collections.Generic.List[object]'
try {
    foreach ($entry in $records) {
        if ($entry.OldHash -and (Get-FileHash -LiteralPath $entry.Path).Hash -ne $entry.OldHash) { throw "Destination changed before replacement: $($entry.Path)" }
        $temporary = $entry.Path + '.alogo-new'
        [System.IO.File]::Copy($entry.Source, $temporary, $false)
        if ($entry.OldHash) { [System.IO.File]::Replace($temporary, $entry.Path, ($entry.Path + '.alogo-rollback.bak')) }
        else { [System.IO.File]::Move($temporary, $entry.Path) }
        $committed.Add($entry)
        if ((Get-FileHash -LiteralPath $entry.Path).Hash -ne $entry.Hash) { throw "Deployed hash mismatch: $($entry.Path)" }
    }
    foreach ($entry in $settings) {
        $hash = if (Test-Path -LiteralPath $entry.Path) { (Get-FileHash -LiteralPath $entry.Path).Hash } else { $null }
        if ($hash -ne $entry.Hash) { throw "Settings changed during deployment: $($entry.Path)" }
    }
} catch {
    $deploymentError = $_
    $recoveryErrors = New-Object 'System.Collections.Generic.List[string]'
    for ($index = $committed.Count - 1; $index -ge 0; $index--) {
        $entry = $committed[$index]
        try {
            if ($entry.OldHash) { [System.IO.File]::Copy($entry.BackupPath, $entry.Path, $true) }
            else { Remove-Item -LiteralPath $entry.Path }
        } catch { $recoveryErrors.Add($entry.Path + ': ' + $_.Exception.Message) }
    }
    if ($recoveryErrors.Count -gt 0) {
        throw ('Deployment failed: ' + $deploymentError.Exception.Message + '. Restore remaining files from ' + $backup + '. Recovery errors: ' + ($recoveryErrors -join '; '))
    }
    throw $deploymentError
}
foreach ($entry in $records) {
    if (Test-Path -LiteralPath ($entry.Path + '.alogo-rollback.bak')) { Remove-Item -LiteralPath ($entry.Path + '.alogo-rollback.bak') }
}
ConvertTo-Json -InputObject $records.ToArray() -Depth 3 | Set-Content -LiteralPath (Join-Path $stage 'deployment-manifest.json') -Encoding UTF8
ConvertTo-Json -InputObject $settings.ToArray() -Depth 3 | Set-Content -LiteralPath (Join-Path $stage 'settings-preservation.json') -Encoding UTF8
Write-Output ('Deployed ' + $records.Count + ' artifacts; settings unchanged. Backup: ' + $backup)

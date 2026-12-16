$ErrorActionPreference = 'Stop'
$appRoot = Split-Path -Parent $PSScriptRoot
$workspace = Split-Path -Parent $appRoot
$stageRoot = Join-Path $PSScriptRoot 'ALogoStage-20261005'
$assets = Join-Path $stageRoot 'Branding'
if (Test-Path -LiteralPath (Join-Path $assets 'app.ico')) { throw 'Logo stage already built.' }
[void][System.IO.Directory]::CreateDirectory($assets)
Copy-Item -LiteralPath (Join-Path $workspace 'alogo.png') -Destination (Join-Path $assets 'alogo.png')
& (Join-Path $appRoot 'Branding\ConvertLogo.exe') (Join-Path $assets 'alogo.png') $assets
if ($LASTEXITCODE -ne 0) { throw 'Logo conversion failed.' }
$icon = Join-Path $assets 'app.ico'
$records = New-Object 'System.Collections.Generic.List[object]'
foreach ($variant in @('Release', 'LibraryFreeCandidate', 'PortableCandidate')) {
    $sourceDir = Join-Path $appRoot $variant
    $outputDir = Join-Path $stageRoot $variant
    $managedDir = Join-Path $stageRoot ('ManagedInputs\' + $variant)
    [void][System.IO.Directory]::CreateDirectory($outputDir)
    [void][System.IO.Directory]::CreateDirectory($managedDir)
    Get-ChildItem -LiteralPath $sourceDir -File | Where-Object { $_.Extension -ne '.exe' } | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $outputDir
    }
    $baseline = Join-Path $appRoot ('Backups\AppLogo-20261005\' + $variant + '\WindowsApp1.exe')
    $managed = Join-Path $managedDir 'WindowsApp1.exe'
    & (Join-Path $PSScriptRoot 'tools\PatchAppLogo.exe') $baseline $managed $icon
    if ($LASTEXITCODE -ne 0) { throw "Managed icon patch failed: $variant" }
    $names = @('WindowsApp1.exe')
    if ($variant -ne 'Release') { $names += @('A-Anodize-Offline.exe', 'A-Anodize-Online.exe') }
    if ($variant -eq 'PortableCandidate') { $names += 'BundleLauncher.exe' }
    foreach ($name in $names) {
        $file = Get-Item -LiteralPath (Join-Path $sourceDir $name)
        $inputExe = if ($file.Name -eq 'WindowsApp1.exe') { $managed } else { $file.FullName }
        $outputExe = Join-Path $outputDir $file.Name
        & (Join-Path $appRoot 'Branding\ApplyExecutableIcon.exe') $inputExe $outputExe $icon
        if ($LASTEXITCODE -ne 0) { throw "Native icon patch failed: $outputExe" }
        & (Join-Path $appRoot 'Branding\Verification\CheckIconResources.exe') --compare $inputExe $outputExe
        if ($LASTEXITCODE -ne 0) { throw "Resource preservation failed: $outputExe" }
        $records.Add([pscustomobject]@{ Path = $outputExe; Hash = (Get-FileHash -LiteralPath $outputExe -Algorithm SHA256).Hash })
    }
}
ConvertTo-Json -InputObject $records.ToArray() -Depth 3 | Set-Content -LiteralPath (Join-Path $stageRoot 'binary-manifest.json') -Encoding UTF8
Write-Output ('Staged ' + $records.Count + ' executables with alogo.png.')

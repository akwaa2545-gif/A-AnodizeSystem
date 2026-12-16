param([Parameter(Mandatory=$true)][string]$AppDirectory)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
if ([IntPtr]::Size -ne 4) { throw 'Run this test with 32-bit PowerShell -STA.' }
$directory = (Resolve-Path -LiteralPath $AppDirectory).Path
[void][Reflection.Assembly]::LoadFrom((Join-Path $directory 'Interop.DATABUILDERAXLibLB.dll'))
[void][Reflection.Assembly]::LoadFrom((Join-Path $directory 'AxInterop.DATABUILDERAXLibLB.dll'))
$assembly = [Reflection.Assembly]::LoadFrom((Join-Path $directory 'WindowsApp1.exe'))
$form = $null
try {
    $form = [Activator]::CreateInstance($assembly.GetType('WindowsApp1.Form1'))
    $flags = [Reflection.BindingFlags]'Instance,Public,NonPublic'
    $comm = $form.GetType().GetProperty('AxDBCommManager1', $flags).GetValue($form, $null)
    # Port zero cannot be a remote PLC endpoint. Never contact machine hardware in this test.
    $comm.Peer = '127.0.0.1:0'
    $form.GetType().GetMethod('Form1_Load', $flags).Invoke($form, @($form, [EventArgs]::Empty))
    if ($form.Text -notmatch 'OFFLINE') { throw 'Missing offline window title.' }
    $qr = $form.Controls.Find('Button2', $true)
    if ($qr.Count -ne 1 -or $qr[0].Enabled) { throw 'QR must be disabled offline.' }
    $settings = $form.Controls.Find('Button1', $true)
    if ($settings.Count -ne 1 -or -not $settings[0].Enabled) { throw 'Settings must remain available.' }
    $banner = $form.Controls.Find('OfflineStatus', $true)[0]
    if ($banner.Bounds.IntersectsWith($settings[0].Bounds) -or $banner.Bounds.IntersectsWith($qr[0].Bounds)) {
        throw 'Offline banner obscures the settings or QR button.'
    }
    foreach ($index in 1..6) {
        $status = $form.Controls.Find(('TextBoxStatus' + $index), $true)
        if ($status.Count -ne 1 -or $status[0].Text -ne 'OFFLINE') { throw "Tank $index status must be OFFLINE." }
    }
    # These guards must return before reading/writing PLC data or opening a second form.
    $form.GetType().GetMethod('AxDBDeviceManager1_AfterRead', $flags).Invoke($form, @($form, [EventArgs]::Empty))
    $form.GetType().GetMethod('Button2_Click', $flags).Invoke($form, @($form, [EventArgs]::Empty))
    if ($comm.Active) { throw 'PLC connection must remain inactive.' }
    Write-Output 'PASS: real app offline startup, six statuses, settings, QR guard and polling guard.'
} catch {
    $failure = $_.Exception
    while ($failure.InnerException) { $failure = $failure.InnerException }
    Write-Output ('FAIL: 0x' + $failure.HResult.ToString('X8') + ' ' + $failure.Message)
    exit 1
} finally {
    if ($null -ne $form) { $form.Dispose() }
}

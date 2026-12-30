param(
    [string]$SignSubject = 'Vampix Project',
    [switch]$SkipSign
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $root

$exe = Join-Path $root 'dist\vampix.exe'
if (-not (Test-Path $exe)) {
    throw "dist\vampix.exe not found. Run .tools\build-vampix-windows.ps1 first."
}

$signtool = $null
$signCert = $null
if (-not $SkipSign) {
    $signCert = Get-ChildItem 'Cert:\CurrentUser\My' -CodeSigningCert -ErrorAction SilentlyContinue |
        Where-Object { $_.Subject -like "*CN=$SignSubject*" } |
        Sort-Object NotAfter -Descending |
        Select-Object -First 1
    if ($signCert) {
        $signtool = Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin' -Filter 'signtool.exe' -Recurse -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -like '*\x64\signtool.exe' } |
            Sort-Object FullName -Descending |
            Select-Object -First 1 -ExpandProperty FullName
    }
}

function Invoke-SignExe {
    param([string]$TargetPath)
    if (-not $signtool -or -not $signCert) { return }
    $thumb = $signCert.Thumbprint
    Write-Host "Signing $TargetPath with $($signCert.Subject) ($thumb)..."
    & $signtool sign /fd SHA256 /sha1 $thumb /tr http://timestamp.digicert.com /td SHA256 $TargetPath
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Timestamp server unreachable; signing without RFC 3161 timestamp..."
        & $signtool sign /fd SHA256 /sha1 $thumb $TargetPath
        if ($LASTEXITCODE -ne 0) { throw "signtool failed for $TargetPath (exit $LASTEXITCODE)" }
    }
}

# 1. Sign dist\vampix.exe BEFORE embedding it into the installer payload
Invoke-SignExe $exe

$stage = Join-Path $root 'dist\win-payload-stage'
$payloadZip = Join-Path $root 'dist\payload.zip'
$outSetup = Join-Path $root 'dist\Vampix-Setup-0.4.1-x64.exe'

if (Test-Path $stage) { Remove-Item -Recurse -Force $stage }
if (Test-Path $payloadZip) { Remove-Item -Force $payloadZip }

New-Item -ItemType Directory -Force -Path (Join-Path $stage 'assets') | Out-Null
Copy-Item -Force $exe (Join-Path $stage 'vampix.exe')
Copy-Item -Force (Join-Path $root 'assets\vampix-logo.png') (Join-Path $stage 'assets\vampix-logo.png')
Copy-Item -Force (Join-Path $root 'assets\vampix-logo-blue.png') (Join-Path $stage 'assets\vampix-logo-blue.png')
Copy-Item -Force (Join-Path $root 'assets\vampix.ico') (Join-Path $stage 'assets\vampix.ico')
Copy-Item -Force (Join-Path $root 'LICENSE') (Join-Path $stage 'LICENSE')

Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $payloadZip, [System.IO.Compression.CompressionLevel]::Optimal, $false)

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found at $csc" }

& $csc /nologo /optimize+ /target:winexe /platform:x64 `
    "/win32icon:$root\assets\vampix.ico" `
    "/win32manifest:$root\installer\windows\VampixSetup.manifest" `
    "/out:$outSetup" `
    "/resource:$payloadZip,payload.zip" `
    "/resource:$root\installer\windows\mascot.jpg,mascot.jpg" `
    "/resource:$root\assets\vampix-logo.png,vampix-logo.png" `
    /r:System.Windows.Forms.dll `
    /r:System.Drawing.dll `
    /r:System.IO.Compression.dll `
    /r:System.IO.Compression.FileSystem.dll `
    /r:Microsoft.CSharp.dll `
    "$root\installer\windows\VampixSetup.cs"

if ($LASTEXITCODE -ne 0) { throw "csc.exe failed with exit code $LASTEXITCODE" }

Remove-Item -Recurse -Force $stage
Remove-Item -Force $payloadZip

# 2. Sign the final setup executable itself
Invoke-SignExe $outSetup

if ($signtool -and $signCert) {
    Write-Host "Verifying signature..."
    & $signtool verify /pa $outSetup
} else {
    Write-Host "Note: No code-signing cert matching 'CN=$SignSubject' found in Cert:\CurrentUser\My; built unsigned."
}

$info = Get-Item $outSetup
Write-Host "Built Windows installer: $($info.FullName) ($([Math]::Round($info.Length / 1MB, 2)) MB)"

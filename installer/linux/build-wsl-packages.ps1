$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$wslRoot = '/mnt/' + $root.Substring(0, 1).ToLower() + $root.Substring(2).Replace('\', '/')

# Ensure Unix LF line endings on Linux packaging scripts
foreach ($f in @('build-linux-packages.sh', 'vampix.spec', 'vampix.desktop', 'vampix.xml')) {
    $p = Join-Path $PSScriptRoot $f
    if (Test-Path $p) {
        $txt = [System.IO.File]::ReadAllText($p).Replace("`r`n", "`n")
        [System.IO.File]::WriteAllText($p, $txt, (New-Object System.Text.UTF8Encoding($false)))
    }
}

Write-Host "=== Building Linux binary (with wgpu-native v29) + Debian .deb via WSL (Debian) ==="
wsl -d Debian -- bash -lc "cd '$wslRoot' && chmod +x installer/linux/build-linux-packages.sh && FORCE_REBUILD=1 ./installer/linux/build-linux-packages.sh deb"
if ($LASTEXITCODE -ne 0) {
    Write-Warning "Debian .deb build returned exit code $LASTEXITCODE."
}

Write-Host "`n=== Packaging Fedora 44 .rpm via WSL (FedoraLinux-44) ==="
wsl -d FedoraLinux-44 -- bash -lc "cd '$wslRoot' && ./installer/linux/build-linux-packages.sh rpm"
if ($LASTEXITCODE -ne 0) {
    Write-Warning "Fedora 44 RPM build returned exit code $LASTEXITCODE (if rpmbuild is missing: wsl -d FedoraLinux-44 -- sudo dnf install -y rpm-build)."
}

Write-Host "`n=== Generated Installers in dist/ ==="
Get-ChildItem -Path (Join-Path $root 'dist\*') -Include '*.exe','*.deb','*.rpm' -File | Select-Object Name, @{N='SizeMB';E={[Math]::Round($_.Length/1MB,2)}}

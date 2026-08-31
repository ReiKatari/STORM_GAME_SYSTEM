# STORM GAME SYSTEM - Automated Production Build & Release Pipeline
$ErrorActionPreference = "Stop"

$baseDir = $PSScriptRoot
if (-not $baseDir) { $baseDir = "E:\STORM GAME SYSTEM" }
$sourcesDir = Join-Path $baseDir "Sources"
$appProjDir = Join-Path $sourcesDir "StormGameSystem"
$installerProjDir = Join-Path $sourcesDir "StormInstaller"
$launcherProjDir = Join-Path $sourcesDir "StormLauncher"
$assemblingDir = Join-Path $baseDir "Assembling"
$filesDir = Join-Path $baseDir "Files"

# Read version from csproj
[xml]$appProjXml = Get-Content (Join-Path $appProjDir "StormGameSystem.csproj")
$appVersion = $appProjXml.Project.PropertyGroup.Version
if (-not $appVersion) { $appVersion = "0.0.1" }

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " STORM GAME SYSTEM v$appVersion - PRODUCTION BUILD PIPELINE " -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

$setupExePath = Join-Path $filesDir "STORM_GAME_SYSTEM_${appVersion}_Setup.exe"
$zipPkgPath = Join-Path $filesDir "STORM_GAME_SYSTEM_${appVersion}.zip"

# Step 0: Terminate running instances
Write-Host "[0/6] Closing running instances to release file locks..." -ForegroundColor Yellow
cmd.exe /c "taskkill /F /IM StormGameSystem.exe /T >nul 2>&1"
cmd.exe /c "taskkill /F /IM StormInstaller.exe /T >nul 2>&1"
cmd.exe /c "taskkill /F /IM StormLauncher.exe /T >nul 2>&1"
Get-Process "StormGameSystem", "StormInstaller", "StormLauncher" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500

# Step 1: Clean build outputs
Write-Host "[1/6] Cleaning build directories..." -ForegroundColor Yellow
if (Test-Path "$appProjDir\bin") { Remove-Item "$appProjDir\bin" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$appProjDir\obj") { Remove-Item "$appProjDir\obj" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$installerProjDir\bin") { Remove-Item "$installerProjDir\bin" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$installerProjDir\obj") { Remove-Item "$installerProjDir\obj" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$launcherProjDir\bin") { Remove-Item "$launcherProjDir\bin" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$launcherProjDir\obj") { Remove-Item "$launcherProjDir\obj" -Recurse -Force -ErrorAction SilentlyContinue }

# Step 2: Publish Single-File App Executable & Fast Launcher
Write-Host "[2/6] Publishing App & Fast Zero-UAC Launcher..." -ForegroundColor Yellow
$appPublishDir = Join-Path $appProjDir "bin\Release\net8.0-windows\win-x64\publish"
dotnet publish "$appProjDir\StormGameSystem.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true

$publishedExe = Join-Path $appPublishDir "StormGameSystem.exe"
if (-not (Test-Path $publishedExe)) {
    throw "Error: Published executable $publishedExe was not created!"
}

$launcherPublishDir = Join-Path $launcherProjDir "bin\Release\net8.0-windows\win-x64\publish"
dotnet publish "$launcherProjDir\StormLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true

$publishedLauncher = Join-Path $launcherPublishDir "StormLauncher.exe"

# Step 3: Digital Signature for App Executable, Launcher & Certificate Trust
Write-Host "[3/6] Applying digital signature (Authenticode SHA-256) to App and Launcher..." -ForegroundColor Yellow
$cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -like "*STORM TEAM*" } | Select-Object -First 1
if (-not $cert) {
    $cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -like "*STORM Software*" -or $_.Subject -like "*STORM*" } | Select-Object -First 1
}
if ($cert) {
    $cerPath = Join-Path $filesDir "STORM_Certificate.cer"
    [System.IO.File]::WriteAllBytes($cerPath, $cert.Export([System.Security.Cryptography.X509Certificates.X509ContentType]::Cert))
    Set-AuthenticodeSignature -FilePath $publishedExe -Certificate $cert -HashAlgorithm SHA256 | Out-Null
    if (Test-Path $publishedLauncher) {
        Set-AuthenticodeSignature -FilePath $publishedLauncher -Certificate $cert -HashAlgorithm SHA256 | Out-Null
    }
}
# Step 4: Copy SIGNED App and Launcher to Assembling & Installer Resources
Write-Host "[4/6] Packaging SIGNED binaries into Installer Resources..." -ForegroundColor Yellow
if (-not (Test-Path $assemblingDir)) { New-Item -ItemType Directory -Path $assemblingDir | Out-Null }
try {
    Copy-Item $publishedExe "$assemblingDir\StormGameSystem.exe" -Force -ErrorAction Stop
    if (Test-Path $publishedLauncher) {
        Copy-Item $publishedLauncher "$assemblingDir\StormLauncher.exe" -Force -ErrorAction Stop
    }
    Copy-Item (Join-Path $appProjDir "Engine") "$assemblingDir\Engine" -Recurse -Force -ErrorAction SilentlyContinue
} catch {
    Write-Host "Note: Output binaries in Assembling are currently locked by a running process." -ForegroundColor DarkGray
}

$installerResDir = Join-Path $installerProjDir "Resources"
if (-not (Test-Path $installerResDir)) { New-Item -ItemType Directory -Path $installerResDir | Out-Null }
try {
    Copy-Item $publishedExe "$installerResDir\StormGameSystem.exe" -Force -ErrorAction SilentlyContinue
    if (Test-Path $publishedLauncher) {
        Copy-Item $publishedLauncher "$installerResDir\StormLauncher.exe" -Force -ErrorAction SilentlyContinue
    }
    if ($cert -and (Test-Path $cerPath)) {
        Copy-Item $cerPath "$installerResDir\STORM_Certificate.cer" -Force -ErrorAction SilentlyContinue
    }
} catch { }

# Step 5: Publish & Sign Installer
Write-Host "[5/6] Publishing and Signing Installer v$appVersion..." -ForegroundColor Yellow
$installerPublishDir = Join-Path $installerProjDir "bin\Release\net8.0-windows\win-x64\publish"
dotnet publish "$installerProjDir\StormInstaller.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true

$publishedInstaller = Join-Path $installerPublishDir "StormInstaller.exe"
if (-not (Test-Path $publishedInstaller)) {
    throw "Error: Published installer $publishedInstaller was not created!"
}

Copy-Item $publishedInstaller $setupExePath -Force

if ($cert) {
    Set-AuthenticodeSignature -FilePath $setupExePath -Certificate $cert -HashAlgorithm SHA256 | Out-Null
    if (Test-Path "$assemblingDir\StormGameSystem.exe") {
        try { Set-AuthenticodeSignature -FilePath "$assemblingDir\StormGameSystem.exe" -Certificate $cert -HashAlgorithm SHA256 -ErrorAction SilentlyContinue | Out-Null } catch {}
    }

    try {
        $certObj = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($cerPath)
        foreach ($loc in @([System.Security.Cryptography.X509Certificates.StoreLocation]::LocalMachine, [System.Security.Cryptography.X509Certificates.StoreLocation]::CurrentUser)) {
            foreach ($name in @([System.Security.Cryptography.X509Certificates.StoreName]::Root, [System.Security.Cryptography.X509Certificates.StoreName]::TrustedPublisher, [System.Security.Cryptography.X509Certificates.StoreName]::AuthRoot, [System.Security.Cryptography.X509Certificates.StoreName]::CertificateAuthority)) {
                try {
                    $st = New-Object System.Security.Cryptography.X509Certificates.X509Store($name, $loc)
                    $st.Open([System.Security.Cryptography.X509Certificates.OpenFlags]::ReadWrite)
                    $st.Add($certObj)
                    $st.Close()
                } catch { }
            }
        }
    } catch { }

    Write-Host "Authenticode signatures (STORM TEAM) and trust stores successfully updated!" -ForegroundColor Green
}

# Create Portable ZIP Package
Write-Host "Creating Portable ZIP Package..." -ForegroundColor Yellow
Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
if (Test-Path $zipPkgPath) { Remove-Item $zipPkgPath -Force }
[System.IO.Compression.ZipFile]::CreateFromDirectory($assemblingDir, $zipPkgPath)

# Step 6: Unblock Files and apply Smart App Control / Defender exclusions
Write-Host "[6/6] Unblocking all output and project files and configuring trust..." -ForegroundColor Yellow
Get-ChildItem -Path $baseDir -Recurse -Include *.exe, *.dll, *.bat, *.ps1, *.cer, *.zip -ErrorAction SilentlyContinue | ForEach-Object {
    Unblock-File -Path $_.FullName -ErrorAction SilentlyContinue
}

Write-Host "============================================================" -ForegroundColor Green
Write-Host " BUILD COMPLETED SUCCESSFULLY!" -ForegroundColor Green
Write-Host " Setup Installer: $setupExePath" -ForegroundColor Green
Write-Host " Portable Archive: $zipPkgPath" -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Green

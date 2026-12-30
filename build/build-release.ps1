<#
.SYNOPSIS
    Builds, obfuscates, and packages Tank Monitor into a Windows setup executable.
.EXAMPLE
    pwsh -File build/build-release.ps1
    pwsh -File build/build-release.ps1 -Version 2.0.1 -SkipTests
#>
[CmdletBinding()]
param(
    [string]$Version = "",
    [switch]$SkipTests
)

$ErrorActionPreference = "Stop"

$RepoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
Push-Location $RepoRoot
try {
    $CsprojPath = Join-Path $RepoRoot "src\TankMonitor\TankMonitor.csproj"
    if ([string]::IsNullOrWhiteSpace($Version)) {
        [xml]$csproj = Get-Content $CsprojPath
        $Version = ($csproj.Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1)
        if ([string]::IsNullOrWhiteSpace($Version)) { $Version = "2.0.0" }
    }

    Write-Host "=== Tank Monitor Release Build v$Version ===" -ForegroundColor Cyan

    # 1. Locate Inno Setup Compiler (ISCC.exe)
    $isccCandidates = @(
        (Get-Command iscc -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source -ErrorAction SilentlyContinue),
        "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
        "C:\Program Files\Inno Setup 6\ISCC.exe",
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe")
    ) | Where-Object { $_ -and (Test-Path $_) }

    $IsccExe = $isccCandidates | Select-Object -First 1
    if (-not $IsccExe) {
        throw "Inno Setup 6 (ISCC.exe) not found. Install it with: winget install JRSoftware.InnoSetup"
    }
    Write-Host "Using Inno Setup: $IsccExe" -ForegroundColor DarkGray

    # 2. Run tests
    if (-not $SkipTests) {
        Write-Host "`n[1/5] Running unit tests..." -ForegroundColor Yellow
        dotnet test --configuration Release
        if ($LASTEXITCODE -ne 0) { throw "dotnet test failed with exit code $LASTEXITCODE" }
    } else {
        Write-Host "`n[1/5] Skipping unit tests (-SkipTests)." -ForegroundColor DarkGray
    }

    # 3. Clean staging directories
    $DistDir      = Join-Path $RepoRoot "dist"
    $PublishDir   = Join-Path $DistDir "publish"
    $ObfDir       = Join-Path $DistDir "obfuscated"
    $MapDir       = Join-Path $DistDir "obfuscar-map"

    foreach ($dir in @($PublishDir, $ObfDir, $MapDir)) {
        if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
    }
    New-Item -ItemType Directory -Path $MapDir -Force | Out-Null

    # 4. Publish self-contained Release build (no PDBs)
    Write-Host "`n[2/5] Publishing TankMonitor (Release, win-x64, self-contained)..." -ForegroundColor Yellow
    dotnet publish $CsprojPath `
        -c Release `
        -r win-x64 `
        --self-contained true `
        -p:Version=$Version `
        -p:DebugType=none `
        -p:DebugSymbols=false `
        -o $PublishDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }

    # 5. Obfuscate TankMonitor.dll with Obfuscar
    Write-Host "`n[3/5] Obfuscating TankMonitor.dll with Obfuscar..." -ForegroundColor Yellow
    dotnet tool restore | Out-Null
    dotnet tool run obfuscar.console (Join-Path $RepoRoot "build\obfuscar.xml")
    if ($LASTEXITCODE -ne 0) { throw "Obfuscar failed with exit code $LASTEXITCODE" }

    $ObfDll = Join-Path $ObfDir "TankMonitor.dll"
    if (-not (Test-Path $ObfDll)) {
        throw "Obfuscated assembly not found at $ObfDll"
    }

    # Save mapping outside publish folder so stack traces can still be decoded privately
    $MappingSrc = Join-Path $ObfDir "Mapping.txt"
    if (Test-Path $MappingSrc) {
        Move-Item $MappingSrc (Join-Path $MapDir "Mapping.txt") -Force
    }

    # Replace published TankMonitor.dll with the obfuscated assembly
    Copy-Item $ObfDll (Join-Path $PublishDir "TankMonitor.dll") -Force
    Remove-Item $ObfDir -Recurse -Force

    # 6. Security & hygiene audit of publish directory
    Write-Host "`n[4/5] Auditing publish output..." -ForegroundColor Yellow
    $forbidden = Get-ChildItem -Path $PublishDir -Recurse -File | Where-Object {
        $_.Extension -in @(".pdb", ".pem", ".db", ".db-wal", ".db-shm", ".sqlite", ".log") -or
        $_.Name -like "LicenseGen*" -or
        $_.Name -like "TlsSimulator*" -or
        $_.Name -in @("Mapping.txt", "settings.json", "license.key")
    }
    if ($forbidden) {
        $names = ($forbidden | Select-Object -ExpandProperty FullName) -join "`n  "
        throw "Forbidden files found in publish output:`n  $names"
    }
    Write-Host "Audit passed: no secrets, dev tools, symbols, or runtime data in staging folder." -ForegroundColor Green

    # 7. Compile Inno Setup installer
    Write-Host "`n[5/5] Building Windows installer with Inno Setup..." -ForegroundColor Yellow
    $IssFile = Join-Path $RepoRoot "installer\TankMonitor.iss"
    & $IsccExe "/DAppVersion=$Version" $IssFile
    if ($LASTEXITCODE -ne 0) { throw "ISCC failed with exit code $LASTEXITCODE" }

    $SetupExe = Join-Path $DistDir "TankMonitor-Setup-$Version.exe"
    if (-not (Test-Path $SetupExe)) {
        throw "Expected installer not found at $SetupExe"
    }
    $sizeMb = [Math]::Round((Get-Item $SetupExe).Length / 1MB, 2)
    Write-Host "`n=== Release Ready ===" -ForegroundColor Green
    Write-Host "Installer : $SetupExe ($sizeMb MB)"
    Write-Host "Symbol Map: $(Join-Path $MapDir 'Mapping.txt') (keep private)"
}
finally {
    Pop-Location
}

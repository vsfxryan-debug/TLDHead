#Requires -Version 5.1
<#
.SYNOPSIS
    Installs TLDHead into The Long Drive.

.DESCRIPTION
    1. Locates the game directory (Steam auto-detect or manual prompt).
    2. Installs BepInEx 5.x if not already present.
    3. Copies TLDHead.dll into BepInEx/plugins/TLDHead/.

.NOTES
    Run via install.bat — no manual setup required.
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# ── Config ─────────────────────────────────────────────────────────────────────
$BepInExVersion   = "5.4.21"
$BepInExZipName   = "BepInEx_win_x64_$BepInExVersion.zip"
$BepInExUrl       = "https://github.com/BepInEx/BepInEx/releases/download/v$BepInExVersion/$BepInExZipName"
$ModDllName       = "TLDHead.dll"
$ModPluginFolder  = "TLDHead"
$SteamLibraryHint = "steamapps\common\The Long Drive"

# ── Helpers ────────────────────────────────────────────────────────────────────
function Write-Step([string]$msg) { Write-Host "  >> $msg" -ForegroundColor Cyan }
function Write-Ok([string]$msg)   { Write-Host "  [OK] $msg" -ForegroundColor Green }
function Write-Warn([string]$msg) { Write-Host "  [!] $msg"  -ForegroundColor Yellow }
function Fail([string]$msg)       { Write-Host "`n[FAIL] $msg`n" -ForegroundColor Red; exit 1 }

# ── Locate game directory ──────────────────────────────────────────────────────
function Find-GameDir {
    # Check common Steam library paths
    $steamRoots = @(
        "C:\Program Files (x86)\Steam",
        "C:\Program Files\Steam",
        "D:\Steam",
        "E:\Steam"
    )
    foreach ($root in $steamRoots) {
        $candidate = Join-Path $root $SteamLibraryHint
        if (Test-Path (Join-Path $candidate "TheLongDrive.exe")) {
            return $candidate
        }
    }
    # Try Steam libraryfolders.vdf if available
    $vdf = "C:\Program Files (x86)\Steam\steamapps\libraryfolders.vdf"
    if (Test-Path $vdf) {
        $content = Get-Content $vdf -Raw
        $paths = [regex]::Matches($content, '"path"\s+"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }
        foreach ($p in $paths) {
            $candidate = Join-Path $p $SteamLibraryHint
            if (Test-Path (Join-Path $candidate "TheLongDrive.exe")) {
                return $candidate
            }
        }
    }
    return $null
}

Write-Host "`nTLDHead Installer`n" -ForegroundColor White

$gameDir = Find-GameDir
if (-not $gameDir) {
    Write-Warn "Could not auto-detect The Long Drive installation."
    $gameDir = Read-Host "  Enter the full path to your game folder"
    $gameDir = $gameDir.Trim('"')
}
if (-not (Test-Path (Join-Path $gameDir "TheLongDrive.exe"))) {
    Fail "TheLongDrive.exe not found in '$gameDir'. Please verify the path."
}
Write-Ok "Game directory: $gameDir"

# ── Install BepInEx ────────────────────────────────────────────────────────────
$bepinexCore = Join-Path $gameDir "BepInEx\core\BepInEx.dll"
if (Test-Path $bepinexCore) {
    Write-Ok "BepInEx already installed — skipping."
} else {
    Write-Step "Downloading BepInEx $BepInExVersion..."
    $zip = Join-Path $env:TEMP $BepInExZipName
    try {
        Invoke-WebRequest -Uri $BepInExUrl -OutFile $zip -UseBasicParsing
    } catch {
        Fail "Download failed: $_`n  Download manually from:`n  $BepInExUrl`n  Then extract into: $gameDir"
    }
    Write-Step "Extracting BepInEx..."
    Expand-Archive -Path $zip -DestinationPath $gameDir -Force
    Remove-Item $zip
    Write-Ok "BepInEx installed."
}

# ── Copy mod DLL ───────────────────────────────────────────────────────────────
$scriptDir  = $PSScriptRoot
$modDll     = Join-Path $scriptDir "..\build\$ModDllName"
if (-not (Test-Path $modDll)) {
    $modDll = Join-Path $scriptDir $ModDllName   # also check alongside install.ps1
}
if (-not (Test-Path $modDll)) {
    Fail "Cannot find $ModDllName.`n  Build the project first: dotnet build -c Release"
}

$pluginsDir = Join-Path $gameDir "BepInEx\plugins\$ModPluginFolder"
New-Item -ItemType Directory -Force -Path $pluginsDir | Out-Null
Copy-Item -Path $modDll -Destination (Join-Path $pluginsDir $ModDllName) -Force
Write-Ok "TLDHead.dll installed to BepInEx/plugins/$ModPluginFolder/"

# ── Done ───────────────────────────────────────────────────────────────────────
Write-Host "`n  Done! Launch The Long Drive and start AITrack.`n" -ForegroundColor Green
Write-Host "  Hotkeys (edit BepInEx/config/TLDHead.cfg to change):"
Write-Host "    F9  - Toggle head tracking on/off"
Write-Host "    F10 - Recenter neutral pose"
Write-Host ""

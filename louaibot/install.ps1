# Installs HeyClicky next to (not over) the original HeyClicky install.
#
# - Runtime files (WinUI, WebView2, Codex runtime, assets...) come from the installed
#   HeyClicky app, then the first-party DLLs are replaced by the ones built from this repo.
# - sq.version is left out so Velopack never treats HeyClicky as an updatable install.
# - Data lives in %USERPROFILE%\.heyclicky (see AppPaths), binaries in %LOCALAPPDATA%\Programs\HeyClicky.
# - The app starts the local server itself (heyclicky-server.txt says where it is).
#
# Usage: powershell -ExecutionPolicy Bypass -File heyclicky\install.ps1 [-Configuration Release] [-RefreshRuntime]

param(
    [string]$Configuration = "Release",
    [switch]$RefreshRuntime
)

$ErrorActionPreference = "Stop"

$repo = Split-Path -Parent $PSScriptRoot
$source = Join-Path $env:LOCALAPPDATA "HeyClickyApp\current"
$target = Join-Path $env:LOCALAPPDATA "Programs\HeyClicky"
$build = Join-Path $repo "HeyClicky\bin\$Configuration\net9.0-windows10.0.22621.0"

if (-not (Test-Path (Join-Path $build "HeyClicky.dll"))) {
    throw "No build found at $build. Run: dotnet build HeyClicky\HeyClicky.csproj -c $Configuration"
}

if (Get-Process -Name HeyClicky, HeyClicky -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$target*" }) {
    throw "HeyClicky is running. Quit it first."
}

# HeyClicky updates itself, so its folder is a moving target: copying it again can silently pair
# this build with files from another version (1.1.4 dropped CodexRuntime, for one). The runtime is
# therefore copied once and frozen; replacing it takes an explicit -RefreshRuntime.
$launcher = Join-Path $target "HeyClicky.exe"
if ($RefreshRuntime -or -not (Test-Path $launcher)) {
    if (-not (Test-Path (Join-Path $source "HeyClicky.exe"))) {
        throw "HeyClicky is not installed at $source (its runtime files are needed)."
    }
    $version = (Get-Item (Join-Path $source "HeyClicky.dll")).VersionInfo.FileVersion
    Write-Host "Copying runtime files (HeyClicky $version) to $target ..."
    robocopy $source $target /MIR /XF sq.version /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE)" }
    # The launcher only points at HeyClicky.dll, so renaming it keeps the app working and makes
    # HeyClicky recognisable in Task Manager (and separate from the original in firewall/hook rules).
    Move-Item (Join-Path $target "HeyClicky.exe") $launcher -Force
    Set-Content -Path (Join-Path $target "runtime-version.txt") -Value $version -Encoding ascii
} else {
    Write-Host "Keeping the existing runtime (HeyClicky $(Get-Content (Join-Path $target 'runtime-version.txt') -ErrorAction SilentlyContinue))."
}

Write-Host "Replacing first-party assemblies with the repo build ..."
$assemblies = "HeyClicky", "HeyClicky.Contracts", "HeyClicky.Core", "HeyClicky.Platform",
              "HeyClicky.Agents", "HeyClicky.Drawing", "HeyClicky.Drawing3D"
foreach ($name in $assemblies) {
    Copy-Item (Join-Path $build "$name.dll") $target -Force
    $pdb = Join-Path $build "$name.pdb"
    if (Test-Path $pdb) { Copy-Item $pdb $target -Force }
}

# HeyClicky's own drawing pieces, loaded after the runtime's by NativeEngine.
Copy-Item (Join-Path $PSScriptRoot "engine\clicky-draw-heyclicky.js") (Join-Path $target "Assets\Engine") -Force

Set-Content -Path (Join-Path $target "heyclicky-server.txt") -Value (Join-Path $PSScriptRoot "server\server.mjs") -Encoding utf8

# Data moved out of AppData once: bring it along (nothing is deleted from the old place).
$data = Join-Path $env:USERPROFILE ".heyclicky"
$oldData = Join-Path $env:LOCALAPPDATA "HeyClicky"
if ((Test-Path $oldData) -and -not (Test-Path (Join-Path $data "settings.json"))) {
    Write-Host "Copying data from $oldData to $data ..."
    robocopy $oldData $data /E /XD logs cache shadercache codex-home /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE)" }
}

$desktop = [Environment]::GetFolderPath("Desktop")
$shortcutPath = Join-Path $desktop "HeyClicky.lnk"
$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $launcher
$shortcut.WorkingDirectory = $target
$shortcut.IconLocation = (Join-Path $target "Assets\AppIcon.ico") + ",0"
$shortcut.Description = "HeyClicky (build local de HeyClicky-OpenSource)"
$shortcut.Save()

Write-Host "HeyClicky installed in $target"
Write-Host "Desktop shortcut: $shortcutPath"

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$src = Join-Path $root "src"
$dist = Join-Path $root "dist"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (!(Test-Path $csc)) {
    throw "csc.exe not found at $csc. Run this script on Windows with .NET Framework 4.x."
}

New-Item -ItemType Directory -Force -Path $dist | Out-Null

# Remove old builds and leave only the freshly compiled application.
Get-ChildItem -Path $dist -Filter *.exe -File -ErrorAction SilentlyContinue | Remove-Item -Force
Get-ChildItem -Path $dist -File -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -ne "README.txt" } |
    Remove-Item -Force

$sources = Get-ChildItem -Path $src -Filter *.cs | Select-Object -ExpandProperty FullName
$out = Join-Path $dist "UmiWifiPanel.exe"
$appIcon = Join-Path $root "assets\umi-wifi.ico"
$fontRegular = Join-Path $root "assets\Rubik-Regular.ttf"
$fontBold = Join-Path $root "assets\Rubik-Bold.ttf"

foreach ($required in @($appIcon, $fontRegular, $fontBold)) {
    if (!(Test-Path $required)) { throw "Required asset not found: $required" }
}

$args = @(
    "/nologo",
    "/target:winexe",
    "/optimize+",
    "/platform:anycpu",
    "/out:$out",
    "/win32icon:$appIcon",
    "/resource:$fontRegular,UmiWifiPanel.Rubik-Regular.ttf",
    "/resource:$fontBold,UmiWifiPanel.Rubik-Bold.ttf",
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Runtime.Serialization.dll"
) + $sources

& $csc @args
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

Write-Host "Built: $out"

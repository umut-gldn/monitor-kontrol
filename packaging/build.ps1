# Makes the package for the Microsoft Store from the built app. It isn't signed: the Store does that.
param(
    [Parameter(Mandatory)] [string] $App,
    [Parameter(Mandatory)] [string] $Output
)
$ErrorActionPreference = "Stop"

$version = (Get-Item $App).VersionInfo.ProductVersion
$layout = Join-Path $Output "layout"
New-Item $layout -ItemType Directory -Force | Out-Null
Copy-Item $App $layout
Copy-Item "$PSScriptRoot/Assets" $layout -Recurse -Force
(Get-Content "$PSScriptRoot/AppxManifest.xml" -Raw -Encoding utf8).Replace('Version="0.0.0.0"', "Version=`"$version.0`"") |
    Set-Content "$layout/AppxManifest.xml" -Encoding utf8

$tools = Get-ChildItem "${env:ProgramFiles(x86)}/Windows Kits/10/bin/10.*/x64/makeappx.exe" | Sort-Object FullName | Select-Object -Last 1 -ExpandProperty DirectoryName

# Lets Windows find the icon in the right size.
& "$tools/makepri.exe" createconfig /cf "$Output/priconfig.xml" /dq en-US /pv 10.0.0 /o
if ($LASTEXITCODE) { throw "makepri createconfig failed." }
& "$tools/makepri.exe" new /pr $layout /cf "$Output/priconfig.xml" /mn "$layout/AppxManifest.xml" /of "$layout/resources.pri" /o
if ($LASTEXITCODE) { throw "makepri new failed." }

& "$tools/makeappx.exe" pack /d $layout /p "$Output/MonitorControlLite-$version.msix" /o
if ($LASTEXITCODE) { throw "makeappx failed." }

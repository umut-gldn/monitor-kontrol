# Installs the package's files on this computer, starts the app and tries "Start with Windows" for real.
param([Parameter(Mandatory)] [string] $Layout)
$ErrorActionPreference = "Stop"

$unlock = "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock"
New-Item $unlock -Force | Out-Null
Set-ItemProperty $unlock AllowDevelopmentWithoutDevLicense 1 -Type DWord
Add-AppxPackage -Register (Resolve-Path "$Layout/AppxManifest.xml")
$package = Get-AppxPackage UmutGlden.MonitorControlLite
"Installed $($package.PackageFullName)"

$result = Join-Path $env:TEMP "store-test.txt"
Remove-Item $result -ErrorAction Ignore
$script = Join-Path $env:TEMP "store-test.ps1"
@"
try {
    `$app = [Reflection.Assembly]::LoadFrom('$($package.InstallLocation)\MonitorKontrol.exe')
    `$start = [Activator]::CreateInstance(`$app.GetType('MonitorKontrol.Services.StoreAutoStart'), `$true)
    `$lines = @('package=' + `$app.GetType('MonitorKontrol.Services.StorePackage').GetProperty('IsCurrent').GetValue(`$null))
    `$lines += 'before=' + `$start.IsEnabled
    `$start.IsEnabled = `$true
    `$lines += 'on=' + `$start.IsEnabled
    `$start.IsEnabled = `$false
    `$lines += 'off=' + `$start.IsEnabled
} catch { `$lines += 'error=' + `$_.Exception.ToString() }
`$lines -join ' ' | Set-Content '$result'
"@ | Set-Content $script
Invoke-CommandInDesktopPackage -PackageFamilyName $package.PackageFamilyName -AppId App -Command "$env:windir\System32\WindowsPowerShell\v1.0\powershell.exe" -Args "-NoProfile -ExecutionPolicy Bypass -File `"$script`""
for ($i = 0; $i -lt 60 -and -not (Test-Path $result); $i++) { Start-Sleep 1 }
Start-Sleep 1
$found = Get-Content $result -Raw
$found
if ($found.Trim() -ne "package=True before=False on=True off=False") { throw "Start with Windows doesn't work in the package." }

# Windows keeps the files of a packaged app in its own place, or in the usual one if the folder is there already.
Remove-Item "$env:LOCALAPPDATA/MonitorKontrol" -Recurse -ErrorAction Ignore
Start-Process "shell:AppsFolder\$($package.PackageFamilyName)!App"
Start-Sleep 10
if (-not (Get-Process MonitorKontrol -ErrorAction Ignore)) { throw "The packaged app isn't running." }
$log = Get-ChildItem "$env:LOCALAPPDATA/Packages/$($package.PackageFamilyName)", "$env:LOCALAPPDATA/MonitorKontrol" -Recurse -Filter log.txt -ErrorAction Ignore |
    ForEach-Object { $_.FullName; Get-Content $_.FullName }
$log
if (-not ($log -match "Store")) { throw "The app doesn't know it comes from the Store." }
if ($log -match "Stopped by an error|Window error|Could not read monitors|Background job failed") { throw "The log has errors." }
Stop-Process -Name MonitorKontrol
Remove-AppxPackage $package.PackageFullName

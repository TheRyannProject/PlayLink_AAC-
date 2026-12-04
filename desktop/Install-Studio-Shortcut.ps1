param([string]$ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio/PlayLink.Studio.exe")
$ErrorActionPreference = 'Stop'
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-update/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-update/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-400/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-400/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-vision/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-vision/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-simple/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-simple/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-device-screen/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-device-screen/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-Portable/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-Portable/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-Clean/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-Clean/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-FourViews/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-FourViews/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-Layouts/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-Layouts/PlayLink.Studio.exe" }
if (-not $PSBoundParameters.ContainsKey('ApplicationPath') -and (Test-Path -LiteralPath "$PSScriptRoot/../dist/PlayLink-Studio-Personalize/PlayLink.Studio.exe")) { $ApplicationPath = "$PSScriptRoot/../dist/PlayLink-Studio-Personalize/PlayLink.Studio.exe" }
$application = [IO.Path]::GetFullPath($ApplicationPath)
if (-not (Test-Path -LiteralPath $application -PathType Leaf)) { throw 'Build/publish Studio before installing its shortcut.' }
$desktopPath = [Environment]::GetFolderPath('Desktop')
if (-not $desktopPath) { throw 'Windows Desktop folder was not found.' }
$shell = New-Object -ComObject WScript.Shell
$path = Join-Path $desktopPath 'PlayLink Studio.lnk'
$link = $shell.CreateShortcut($path)
$link.TargetPath = $application
$link.WorkingDirectory = [IO.Path]::GetDirectoryName($application)
$link.Description = 'PlayLink Studio — local profiles, communication pictures and watch previews'
$icon = Join-Path ([IO.Path]::GetDirectoryName($application)) 'Assets/Brand/PlayLink-screen.ico'
$link.IconLocation = if (Test-Path -LiteralPath $icon) { $icon + ',0' } else { $application + ',0' }
$link.Save()
$saved = $shell.CreateShortcut($path)
if ($saved.TargetPath -ne $application -or -not (Test-Path -LiteralPath $saved.TargetPath)) { throw 'Shortcut verification failed.' }
Write-Output ('Created and verified: ' + $path)

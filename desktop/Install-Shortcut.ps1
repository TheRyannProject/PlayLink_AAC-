$ErrorActionPreference = 'Stop'
$desktopPath = [Environment]::GetFolderPath('Desktop')
if (-not $desktopPath) { throw 'Windows Desktop folder was not found.' }
$shell = New-Object -ComObject WScript.Shell
$shortcutPath = Join-Path $desktopPath 'PlayLink Demo.lnk'
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
$shortcut.Arguments = '-NoProfile -STA -WindowStyle Hidden -ExecutionPolicy Bypass -File "' + (Join-Path $PSScriptRoot 'PlayLink.ps1') + '"'
$shortcut.WorkingDirectory = $PSScriptRoot
$shortcut.Description = 'PlayLink picture watch demo - click pictures to speak'
$shortcut.WindowStyle = 7
$shortcut.Save()
$saved = $shell.CreateShortcut($shortcutPath)
if ($saved.Arguments -ne $shortcut.Arguments -or -not (Test-Path -LiteralPath $saved.TargetPath)) { throw 'Shortcut verification failed.' }
Write-Output ('Created and verified: ' + $shortcutPath)

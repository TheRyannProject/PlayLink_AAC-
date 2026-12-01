$ErrorActionPreference = 'Stop'
& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "$PSScriptRoot/../desktop/PlayLink.ps1" -Check
if ($LASTEXITCODE -ne 0) { throw 'Desktop checks failed.' }

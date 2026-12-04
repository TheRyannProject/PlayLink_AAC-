"""Run using the same Python environment that bundled the flasher."""
from pathlib import Path
import importlib.metadata as metadata
import json
import os
import shutil
import sys
import zipfile

repo=Path(__file__).resolve().parents[1]
out=Path(sys.argv[1]).resolve()
notices=out/'Licenses';notices.mkdir(parents=True,exist_ok=True)
shutil.copy2(repo/'LICENSE',notices/'PlayLink-GPL-3.0.txt')
shutil.copy2(repo/'THIRD_PARTY_NOTICES.md',out/'THIRD_PARTY_NOTICES.md')
inventory=[]
for name in ['esptool','pyserial','intelhex','pyinstaller','bitstring','bitarray','cryptography','cffi','pycparser','ecdsa','six','reedsolo','PyYAML']:
    dist=metadata.distribution(name)
    inventory.append(dict(name=name,version=dist.version))
    for entry in dist.files or []:
        if any(word in str(entry).lower() for word in ['license','copying','notice']) and dist.locate_file(entry).is_file():
            destination=notices/name/str(entry).replace('..','parent')
            destination.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(dist.locate_file(entry),destination)
python_license=Path(sys.base_prefix)/'LICENSE.txt'
if python_license.exists():shutil.copy2(python_license,notices/'Python-LICENSE.txt')
nuget=Path(os.environ.get('NUGET_PACKAGES',str(Path.home()/'.nuget/packages')))
for name in ['system.speech','microsoft.netcore.app.runtime.win-x64','microsoft.windowsdesktop.app.runtime.win-x64']:
    package=nuget/name
    if package.exists():
        for path in package.rglob('*'):
            if path.is_file() and any(word in path.name.lower() for word in ['license','notice']):
                target=notices/name/path.relative_to(package);target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(path,target)
shutil.copytree(repo/'licenses/third-party',notices/'Firmware-dependencies',dirs_exist_ok=True)
(notices/'flasher-versions.json').write_text(json.dumps(inventory,indent=2),encoding='utf-8')
# Include the project's editable source, build scripts, tests, and pinned firmware sources.
excluded={'.git','.local','dist','build','bin','obj','managed_components','__pycache__','TestResults','.venv'}
with zipfile.ZipFile(out/'PlayLink-Source.zip','w',zipfile.ZIP_DEFLATED) as archive:
    for path in repo.rglob('*'):
        if not path.is_file() or any(part in excluded for part in path.relative_to(repo).parts):continue
        if path.suffix.lower() in {'.bin','.elf','.wav','.log','.bak','.map'}:continue
        archive.write(path,path.relative_to(repo).as_posix())
    # esptool is GPL-2.0-or-later; carry the exact bundled Python sources and notices.
    dist=metadata.distribution('esptool')
    for entry in dist.files or []:
        path=dist.locate_file(entry)
        if path.is_file() and (str(entry).startswith('esptool/') or 'license' in str(entry).lower()) and path.suffix!='.pyc':
            archive.write(path,'third-party/esptool/'+str(entry))
(out/'Install-Desktop-Shortcut.ps1').write_text('''$ErrorActionPreference='Stop'
$exe=Join-Path $PSScriptRoot 'PlayLink.Studio.exe'
if(-not (Test-Path -LiteralPath $exe)){throw 'Extract the complete app folder first.'}
$shell=New-Object -ComObject WScript.Shell
$link=$shell.CreateShortcut((Join-Path ([Environment]::GetFolderPath('Desktop')) 'PlayLink Studio.lnk'))
$link.TargetPath=$exe
$link.WorkingDirectory=$PSScriptRoot
$link.IconLocation=(Join-Path $PSScriptRoot 'Assets/Brand/PlayLink-screen.ico')+',0'
$link.Save()
Write-Output 'PlayLink Studio desktop shortcut created.'
''',encoding='utf-8')
(out/'Create Desktop Shortcut.cmd').write_text('@echo off\npowershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-Desktop-Shortcut.ps1"\npause\n',encoding='utf-8')
(out/'START-HERE.txt').write_text('''PLAYLINK STUDIO - WINDOWS x64 PORTABLE

1. Extract the entire ZIP to a folder on your computer.
2. Open PlayLink.Studio.exe. Python, .NET and ESP-IDF installation are not needed.
3. Optional: double-click Create Desktop Shortcut.cmd.
4. From Home choose Set up or update PlayLink.
5. Connect a Waveshare ESP32-S3-Touch-LCD-1.83 with a USB data cable.
6. Check device, confirm the exact board model, and choose Update or Set up.
7. Keep it connected until the app finishes. Full backup may take 5-8 minutes.

Update preserves settings and speech. Set up replaces firmware/settings and
installs starter choices and speech after backing up the complete device.
Other ESP32 boards and the 2.06-inch AMOLED are not supported by this package.
USB chip detection cannot identify the screen/wiring: verify the printed model.
Full transfer of edited Studio profiles is not implemented yet.

Keep every file in this folder together. Use the PDF guide from Home.
Backups and logs: Local AppData / The Ryann Project / PlayLink Studio / DeviceBackups.
If interrupted, reconnect, check the device again and retry. Preserve the backup.
This is an unsigned local prototype build, not a signed public installer.
''',encoding='utf-8')
print('Packaged notices, source snapshot, portable launch instructions and shortcut helper.')

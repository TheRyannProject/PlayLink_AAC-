"""Create an explicitly audio-free firmware release from a completed build."""
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import zipfile

root = Path(__file__).resolve().parents[1]
build = root/'firmware/build'
idf = Path(os.environ.get('IDF_PATH',''))
generator = idf/'components/spiffs/spiffsgen.py'
if not generator.is_file():
    raise SystemExit('Activate ESP-IDF 5.5.5 before packaging.')
if list((root/'firmware/assets/demo_audio').glob('*.wav')):
    raise SystemExit('Public packaging refuses local voice recordings. Use an audio-free checkout.')
required = {'playlink.bin': build/'playlink.bin', 'bootloader.bin': build/'bootloader/bootloader.bin',
            'partition-table.bin': build/'partition_table/partition-table.bin'}
if not all(p.is_file() for p in required.values()):
    raise SystemExit('Build firmware first.')
version = (build/'playlink.bin').read_bytes()[48:80].split(bytes([0]),1)[0].decode('ascii')
dest = root/'dist'
dest.mkdir(exist_ok=True)
with tempfile.TemporaryDirectory() as temporary:
    stage = Path(temporary)/f'PlayLink-{version}-no-audio'
    stage.mkdir()
    for name, src in required.items():
        shutil.copy2(src,stage/name)
    empty = Path(temporary)/'empty-audio'; empty.mkdir()
    # Always regenerate from a genuinely empty directory; never package an old voice image.
    subprocess.run([sys.executable,str(generator),'0x400000',str(empty),str(stage/'speech.bin'),
        '--page-size=256','--obj-name-len=32','--meta-len=4','--use-magic','--use-magic-len'],check=True)
    shutil.copytree(root/'licenses',stage/'licenses')
    for name in ('LICENSE','THIRD_PARTY_NOTICES.md'):
        shutil.copy2(root/name,stage/name)
    shutil.copy2(root/'firmware/dependencies.lock',stage/'dependencies.lock')
    shutil.copy2(root/'firmware/sdkconfig.defaults',stage/'sdkconfig.defaults')
    shutil.copy2(root/'docs/BUILD_AND_FLASH.md',stage/'BUILD_AND_FLASH.md')
    shutil.copy2(root/'docs/AUDIO_AND_PERSONALIZATION.md',stage/'AUDIO_AND_PERSONALIZATION.md')
    commit = subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()
    (stage/'RELEASE.txt').write_text(
        f'PlayLink {version} - ESP32-S3-Touch-LCD-1.83 only\nSource commit: {commit}\n'
        'NO SPEECH RECORDINGS INCLUDED. Supply your own WAVs on microSD.\n'
        'Full flash replaces the speech partition with an empty image.\n'
        'For an existing compatible PlayLink installation, app-only flashing preserves its voice.\n'
        'Read the repository docs for recordings, backup, setup and validation status.\n'
        'See firmware/docs/TESTING.md in source.zip for the physical validation record.\n',encoding='utf-8')
    subprocess.run(['git','archive','--format=zip','--output',str(stage/'source.zip'),'HEAD'],cwd=root,check=True)
    (stage/'SHA256SUMS.txt').write_text(''.join(
        f'{hashlib.sha256(p.read_bytes()).hexdigest()}  {p.relative_to(stage).as_posix()}\n'
        for p in sorted(stage.rglob('*')) if p.is_file()),encoding='ascii')
    out = dest/f'PlayLink-{version}-no-audio.zip'
    with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED) as z:
        for p in stage.rglob('*'):
            if p.is_file(): z.write(p,p.relative_to(stage))
    print(f'Created {out.name} ({out.stat().st_size} bytes); no audio, source and notices included.')

"""Build a pinned Studio bundle from a completed AMOLED firmware build."""
import hashlib,json,shutil,sys
from pathlib import Path
build=Path(sys.argv[1]).resolve()
out=Path(sys.argv[2]).resolve();out.mkdir(parents=True,exist_ok=True)
assets=Path(__file__).resolve().parents[1]/'desktop/PlayLink.Studio/Assets/Firmware-Amoled'
assets.mkdir(parents=True,exist_ok=True)
app=(build/'playlink.bin').read_bytes()
boot=(build/'bootloader/bootloader.bin').read_bytes()
if b'waveshare-esp32-s3-touch-amoled-2.06' not in app or boot[3]>>4 != 5:
    raise SystemExit('Expected an AMOLED build with 32 MB flash, not the LCD image.')
files=[]
for kind,offset,name,source in [('bootloader',0,'bootloader.bin','bootloader/bootloader.bin'),('partitions',0x8000,'partition-table.bin','partition_table/partition-table.bin'),('application',0x10000,'playlink.bin','playlink.bin'),('speech',0x410000,'speech.bin','speech.bin'),('new-settings',0x9000,'new-settings.bin',None)]:
    data=(build/source).read_bytes() if source else bytes([255])*0x7000
    (out/name).write_bytes(data);(assets/name).write_bytes(data)
    files.append(dict(file=name,offset=offset,kind=kind,size=len(data),sha256=hashlib.sha256(data).hexdigest(),md5=hashlib.md5(data).hexdigest()))
app=(build/'playlink.bin').read_bytes()
version=app[48:80].split(bytes([0]),1)[0].decode()
manifest=dict(schemaVersion=1,version=version,boardId='waveshare-esp32-s3-touch-amoled-2.06',boardName='Waveshare ESP32-S3-Touch-AMOLED-2.06',chip='ESP32-S3',flashBytes=32*1024*1024,files=files)
raw=(json.dumps(manifest,indent=2)+'\n').encode()
(out/'manifest.json').write_bytes(raw);(assets/'manifest.json').write_bytes(raw)
p=assets.parents[2]/'PlayLink.Flasher/release_identity.py'
import re
p.write_text(re.sub(r'AMOLED_MANIFEST_SHA256 = "[^"]+"','AMOLED_MANIFEST_SHA256 = "'+hashlib.sha256(raw).hexdigest()+'"',p.read_text()))
print('Pinned AMOLED '+version+' bundle: '+str(out))

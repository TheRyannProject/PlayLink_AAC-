"""Refresh the checked-in offline firmware pins after rebuilding a listed board."""
import hashlib
import json
from pathlib import Path
import re
import sys

root=Path(__file__).resolve().parents[1]
assets=root/'desktop/PlayLink.Studio/Assets'
catalog_path=assets/'firmware-catalog.json'
board_id=sys.argv[1]
catalog=json.loads(catalog_path.read_text(encoding='utf-8'))
entry=next((item for item in catalog['devices'] if item['boardId']==board_id),None)
if entry is None:
    raise SystemExit(f'{board_id} is not listed in firmware-catalog.json. Add the device entry before bundling it.')
manifest_path=assets/entry['directory']/'manifest.json'
manifest=manifest_path.read_bytes()
parsed=json.loads(manifest)
if parsed.get('boardId')!=board_id:
    raise SystemExit('The generated firmware manifest does not match the catalog board ID.')
entry['manifestSha256']=hashlib.sha256(manifest).hexdigest()
catalog_bytes=(json.dumps(catalog,indent=2)+'\n').encode()
catalog_path.write_bytes(catalog_bytes)
catalog_sha=hashlib.sha256(catalog_bytes).hexdigest()
identity=root/'desktop/PlayLink.Flasher/release_identity.py'
source=identity.read_text(encoding='utf-8')
identity.write_text(re.sub(r'^CATALOG_SHA256\s*=.*$',f'CATALOG_SHA256 = "{catalog_sha}"',source,flags=re.M),encoding='utf-8')
app_catalog=root/'desktop/PlayLink.Studio/FirmwareCatalog.cs'
source=app_catalog.read_text(encoding='utf-8')
app_catalog.write_text(re.sub(r'CatalogSha256="[0-9a-f]{64}"',f'CatalogSha256="{catalog_sha}"',source),encoding='utf-8')
print(f'Updated pinned firmware catalog ({board_id}): {catalog_sha}')

"""Check publication inputs, catalog, local documentation links and excluded data."""
import json
import hashlib
from pathlib import Path
import re
import subprocess
import sys

root = Path(__file__).resolve().parents[1]
excluded = {'.git','build','managed_components','.local','dist','__pycache__','.venv','bin','obj','TestResults','amoled-project'}
files = [p for p in root.rglob('*') if p.is_file() and not any(x in excluded for x in p.relative_to(root).parts)]
errors = []
firmware_root = root/'desktop/PlayLink.Studio/Assets/Firmware'
firmware_manifest = json.loads((firmware_root/'manifest.json').read_text())
generated_firmware = {f"desktop/PlayLink.Studio/Assets/Firmware/{item['file']}": item for item in firmware_manifest['files']}
amoled_root = root/'desktop/PlayLink.Studio/Assets/Firmware-Amoled'
if (amoled_root/'manifest.json').exists():
    amoled_manifest=json.loads((amoled_root/'manifest.json').read_text())
    generated_firmware.update({f"desktop/PlayLink.Studio/Assets/Firmware-Amoled/{item['file']}": item for item in amoled_manifest['files']})
for p in files:
    rel = p.relative_to(root).as_posix()
    if p.stat().st_size >= 95*1024*1024:
        errors.append(f'File too large for ordinary Git: {rel}')
    if p.suffix.lower() in {'.bin','.wav','.elf','.log','.bak'}:
        item = generated_firmware.get(rel)
        if not item or p.stat().st_size != item['size'] or hashlib.sha256(p.read_bytes()).hexdigest().lower() != item['sha256'].lower():
            errors.append(f'Private/unverified generated file in publication tree: {rel}')
    if p.suffix.lower() in {'.md','.json','.ps1','.py','.c','.h','.yml','.txt'}:
        text = p.read_text(encoding='utf-8-sig')
        if re.search(r'[A-Z]:[\\/]Users[\\/]|chatgpt\.com/c/|BEGIN (?:RSA |OPENSSH )?PRIVATE KEY|gh[pousr]_[A-Za-z0-9]{30,}', text):
            errors.append(f'Private path/history/secret marker: {rel}')
        if p.suffix == '.md':
            for target in re.findall(r'\]\(([^)]+)\)', text):
                if target.startswith(('http:', 'https:', '#', 'mailto:')):
                    continue
                target = target.split('#')[0]
                if target and not (p.parent/target).exists():
                    errors.append(f'Broken local link in {rel}: {target}')
catalog = json.loads((root/'firmware/assets/sample_config/phrases.json').read_text(encoding='utf-8-sig'))
items = catalog['phrases']
assert catalog['version'] == 2 and len(items) == 93
assert len({p['id'] for p in items}) == len(items)
assert all(0 <= p['position'] < 4 for p in items)
manifest = json.loads((root/'firmware/assets/demo-speech-manifest.json').read_text(encoding='utf-8-sig'))
assert len(manifest['files']) == 44
assert {p['file'] for p in items if p['file']} == set(manifest['files'])
for p in items:
    if not (root/'firmware/assets/desktop-pictures'/f"{p['icon']}.png").is_file():
        errors.append(f"Missing icon: {p['icon']}")
tracked = subprocess.run(['git','ls-files'],cwd=root,text=True,capture_output=True,check=True).stdout.splitlines()
for name in tracked:
    if any(x in excluded- {'.git'} for x in Path(name).parts) or name.endswith(('.wav','.bin','.log','.elf')):
        errors.append(f'Generated/private file tracked by Git: {name}')
if errors:
    print('\n'.join(errors)); sys.exit(1)
print(f'PASS: {len(files)} publication files, local links, 93 catalog items, 44 speech mappings and Git exclusions.')

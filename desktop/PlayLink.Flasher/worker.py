"""Offline, pinned PlayLink installer. stdout is JSON Lines, never a shell command."""
import argparse
import contextlib
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import struct
import sys
import threading
import time
import uuid
from release_identity import CATALOG_SHA256

BOARD = 'waveshare-esp32-s3-touch-lcd-1.83'
FLASH_BYTES = 16 * 1024 * 1024
LAYOUT = {'bootloader': (0, 'bootloader.bin'), 'partitions': (0x8000, 'partition-table.bin'),
          'application': (0x10000, 'playlink.bin'), 'speech': (0x410000, 'speech.bin'),
          'new-settings': (0x9000, 'new-settings.bin')}
CANCEL = threading.Event()
PROTOCOL = sys.stdout
LOG = None
WRITE_STARTED = False

class Cancelled(Exception):
    pass

def emit(kind, **data):
    line = json.dumps(dict(type=kind, **data), ensure_ascii=True)
    PROTOCOL.write(line + '\n'); PROTOCOL.flush()
    if LOG:
        LOG.write(line + '\n'); LOG.flush()

def cancel_check():
    if CANCEL.is_set() and not WRITE_STARTED:
        raise Cancelled('Cancelled before any firmware write. The device firmware is unchanged.')

def status(message, percent=None, cancellable=True):
    emit('status', message=message, percent=percent, cancellable=cancellable)

class ToolOutput:
    def __init__(self): self.pending = ''; self.last_percent = -1
    def write(self, value):
        self.pending += value.replace('\r', '\n').replace('\b', '')
        while '\n' in self.pending:
            line, self.pending = self.pending.split('\n', 1)
            if not line.strip(): continue
            emit('log', message=line.strip())
            match = re.search(r'Writing at .*\((\d+) %\)', line)
            if match and WRITE_STARTED:
                status('Installing firmware. Keep PlayLink connected.', int(match[1]), False)
        return len(value)
    def flush(self): pass
    def isatty(self): return False

def load_bundle(folder):
    global BOARD, FLASH_BYTES
    folder = Path(folder).resolve()
    raw = (folder / 'manifest.json').read_bytes()
    manifest = json.loads(raw)
    selected = manifest.get('boardId')
    catalog_raw = (folder.parent / 'firmware-catalog.json').read_bytes()
    if hashlib.sha256(catalog_raw).hexdigest() != CATALOG_SHA256:
        raise ValueError('The firmware catalog is damaged or is not the bundled release. Re-extract the complete app download.')
    catalog = json.loads(catalog_raw)
    if catalog.get('schemaVersion') != 1:
        raise ValueError('Unsupported firmware catalog version.')
    entries = {item['boardId']: item for item in catalog.get('devices', [])}
    entry = entries.get(selected)
    if (entry is None or folder.name != entry.get('directory') or
            hashlib.sha256(raw).hexdigest() != entry.get('manifestSha256')):
        raise ValueError('The firmware manifest is damaged or is not the bundled release. Re-extract the complete app download.')
    BOARD, FLASH_BYTES = selected, entry['flashBytes']
    if (manifest['boardId'] != BOARD or manifest['chip'] != entry['chip'] or
            manifest['flashBytes'] != FLASH_BYTES):
        raise ValueError('Unsupported firmware bundle.')
    if len(manifest['files']) != len(LAYOUT): raise ValueError('Incomplete firmware bundle.')
    seen = set()
    for item in manifest['files']:
        kind = item['kind']
        if kind in seen or LAYOUT.get(kind) != (item['offset'], item['file']): raise ValueError('Invalid firmware layout.')
        seen.add(kind)
        data = (folder / item['file']).read_bytes()
        if len(data) != item['size'] or hashlib.sha256(data).hexdigest() != item['sha256'] or hashlib.md5(data).hexdigest() != item['md5']:
            raise ValueError('Firmware file failed its integrity check: ' + item['file'])
        if item['offset'] + len(data) > FLASH_BYTES: raise ValueError('Firmware exceeds device storage.')
    return manifest

def safe_port(value):
    if not re.fullmatch(r'COM[1-9][0-9]{0,3}', value, re.I): raise ValueError('Select a local Windows COM port.')
    return value.upper()

def check_identity(esp):
    if esp.CHIP_NAME != 'ESP32-S3': raise ValueError('This firmware supports ESP32-S3 only. No firmware was written.')
    if esp.secure_download_mode: raise ValueError('Secure-download devices are not supported. No firmware was written.')
    info = esp.get_security_info()
    if info['parsed_flags']['SECURE_BOOT_EN'] or info['parsed_flags']['SECURE_DOWNLOAD_ENABLE'] or esp.get_flash_encryption_enabled():
        raise ValueError('Secure boot or flash encryption is enabled. This installer will not change this device.')
    features = esp.get_chip_features()
    if not any('PSRAM 8MB' in feature for feature in features):
        raise ValueError('This package requires the supported board with 8 MB embedded PSRAM. Check the board model.')
    return ':'.join(f'{part:02x}' for part in esp.read_mac())

def connect(port, baud=460800):
    import esptool
    cancel_check(); status('Connecting to PlayLink…')
    esp = esptool.detect_chip(safe_port(port), baud=115200, connect_attempts=3)
    try:
        mac = check_identity(esp)
        esp = esp.run_stub()
        esp.change_baud(baud)
        size_code = (esp.flash_id() >> 16) & 255
        if (1 << size_code) != FLASH_BYTES: raise ValueError(f'This device has {(1 << size_code)//(1024*1024)} MB flash, but the selected model requires {FLASH_BYTES//(1024*1024)} MB. Select the correct watch model. No firmware was written.')
        esp.flash_set_parameters(FLASH_BYTES)
        return esp, mac
    except Exception:
        with contextlib.suppress(Exception): esp.hard_reset()
        esp._port.close()
        raise

def app_identity(data):
    # ESP-IDF app descriptor starts after image header + first segment header.
    if len(data) < 112 or data[0] != 0xe9 or struct.unpack_from('<I', data, 32)[0] != 0xabcd5432:
        return '', ''
    def field(start): return data[start:start+32].split(b'\0', 1)[0].decode('ascii', errors='replace')
    return field(80), field(48)

def inspect_device(esp, manifest, mac):
    cancel_check(); status('Checking the installed firmware and layout…')
    project, version = app_identity(esp.read_flash(0x10000, 256))
    matched = project == 'playlink'
    for item in manifest['files']:
        if item['kind'] in ('bootloader', 'partitions', 'speech'):
            cancel_check()
            matched = (esp.flash_md5sum(item['offset'], item['size']).lower() == item['md5']) and matched
    return dict(mac=mac, chip='ESP32-S3', flashBytes=FLASH_BYTES, installedVersion=version if project == 'playlink' else '',
                project=project, updateCompatible=matched, boardName=manifest['boardName'], boardId=BOARD, releaseVersion=manifest['version'])

def install_plan(manifest, device, mode):
    if mode not in ('update', 'setup'): raise ValueError('Choose update or new device setup.')
    if mode == 'update' and not device['updateCompatible']:
        raise ValueError('The installed layout is not a compatible PlayLink release. Choose Set up a device to replace it after a backup.')
    return [x for x in manifest['files'] if mode == 'setup' or x['kind'] == 'application']

def write_record(folder, record):
    temp = folder / 'record.tmp'
    with temp.open('w', encoding='utf-8') as f:
        json.dump(record, f, indent=2); f.flush(); os.fsync(f.fileno())
    os.replace(temp, folder / 'record.json')

def backup(esp, folder, record, reconnect=None):
    if shutil.disk_usage(folder).free < FLASH_BYTES + 64 * 1024 * 1024:
        raise OSError('Not enough free space for the device backup. Free at least 80 MB and try again.')
    status(f'Backing up all {FLASH_BYTES//(1024*1024)} MB. Keep the device connected.', 0)
    partial = folder / 'device-backup.partial'
    sha, md5 = hashlib.sha256(), hashlib.md5()
    with partial.open('xb') as f:
        for offset in range(0, FLASH_BYTES, 256 * 1024):
            cancel_check()
            for attempt in range(3):
                try:
                    data = esp.read_flash(offset, 256 * 1024)
                    break
                except Exception as exc:
                    emit('log',message=f'Backup read at 0x{offset:06x} failed: {type(exc).__name__}: {exc}')
                    cancel_check()
                    if reconnect is None or attempt == 2: raise
                    status('USB backup read interrupted. Reconnecting to the same device…')
                    esp = reconnect()
            if len(data) != 256 * 1024: raise OSError('Incomplete device backup. No firmware was written.')
            f.write(data); sha.update(data); md5.update(data)
            status('Backing up your device. Keep it connected.', round((offset + len(data)) * 100 / FLASH_BYTES))
        f.flush(); os.fsync(f.fileno())
    cancel_check(); status('Verifying the complete device backup…')
    if esp.flash_md5sum(0, FLASH_BYTES).lower() != md5.hexdigest():
        raise OSError('Device backup verification failed. No firmware was written.')
    final = folder / 'device-backup.bin'; partial.rename(final)
    record.update(backup=str(final), backupSha256=sha.hexdigest(), backupVerified=True, status='backup verified')
    write_record(folder, record)
    emit('backup', path=str(final), sha256=sha.hexdigest())
    return esp

def boot_check(esp, folder, version):
    # Keep the serial handle open during reset to capture early startup text.
    status('Firmware verified. Restarting and checking PlayLink…', None, False)
    esp._port.baudrate=115200; esp._port.timeout=.2
    esp._port.reset_input_buffer(); esp.hard_reset()
    raw = bytearray(); end = time.monotonic() + 28
    while time.monotonic() < end:
        raw.extend(esp._port.read(max(1, esp._port.in_waiting)))
    text = raw.decode('utf-8', errors='replace')
    (folder / 'startup.txt').write_text(text, encoding='utf-8')
    return startup_ok(text, version)

def startup_ok(text, version):
    errors = any(marker in text for marker in ('Guru Meditation', 'panic_abort', 'Display bring-up failed', 'Audio initialization failed'))
    descriptor = re.search(r'app_init: Project name:\s+playlink(?:\s|$)',text) and re.search(r'app_init: App version:\s+'+re.escape(version)+r'(?:\s|$)',text)
    version_ok = bool(descriptor) or f'PlayLink {version},' in text
    return version_ok and 'display/touch initialized' in text and 'Bundled demo speech: ESP_OK' in text and not errors

def install(esp, manifest, bundle, device, mode, folder):
    import esptool
    global WRITE_STARTED
    plan = install_plan(manifest, device, mode)
    record = dict(device=device, mode=mode, releaseVersion=manifest['version'], status='preparing', backupVerified=False)
    write_record(folder, record)
    reconnect_count=0
    def reconnect():
        nonlocal esp,reconnect_count
        if reconnect_count>=2: raise OSError('The USB connection is unstable. Try another data cable or USB port. No firmware was written.')
        port=esp.serial_port
        with contextlib.suppress(Exception): esp.hard_reset()
        esp._port.close();time.sleep(1);cancel_check();reconnect_count+=1
        esp,mac=connect(port,460800 if reconnect_count==1 else 230400)
        if mac!=device['mac']:
            raise ValueError('A different device appeared during backup. No firmware was written.')
        return esp
    try:
        esp=backup(esp, folder, record,reconnect=reconnect)
        cancel_check()
        # Recheck the packaged bytes after the long backup; never flash a changed file.
        load_bundle(bundle)
        WRITE_STARTED = True
        status('Installing firmware. Do not unplug or close the app.', 0, False)
        record['status']='writing'; write_record(folder, record)
        # connect() already started the stub. main() otherwise uploads it again
        # over its own live memory. Keep that stub and explicitly retain compression.
        argv=['--chip','esp32s3','--baud','460800','--before','no_reset','--after','no_reset_stub','--no-stub','write_flash','--compress',
              '--flash_mode','keep','--flash_freq','keep','--flash_size','keep']
        for item in sorted(plan, key=lambda x:x['offset']): argv.extend([hex(item['offset']), str(Path(bundle)/item['file'])])
        esptool.main(argv, esp=esp)
        status('Verifying installed firmware…', None, False)
        for item in plan:
            if esp.flash_md5sum(item['offset'], item['size']).lower() != item['md5']:
                raise OSError('Written firmware verification failed. Keep the backup and retry the installation.')
        record['status']='written and verified'; write_record(folder, record)
        booted=boot_check(esp, folder, manifest['version'])
        record['status']='ready' if booted else 'written; startup needs checking'
        record['bootVerified']=booted; write_record(folder,record)
        emit('result', ok=True, bootVerified=booted, version=manifest['version'], backup=record['backup'], logFolder=str(folder),
             message='PlayLink is ready. Tap the screen if it is asleep.' if booted else 'Firmware was installed and verified, but startup could not be confirmed. Check the screen and reopen Device setup if needed.')
    except Exception as exc:
        record.update(status='interrupted' if WRITE_STARTED else 'stopped before writing', error=str(exc)); write_record(folder, record)
        raise
    finally:
        with contextlib.suppress(Exception):
            if not WRITE_STARTED: esp.hard_reset()
            esp._port.close()

def cancellation_reader():
    for line in sys.stdin:
        if line.strip()=='cancel': CANCEL.set()

def run():
    global LOG
    parser=argparse.ArgumentParser()
    parser.add_argument('action',choices=['ports','inspect','install','check-bundle','configure-layout','send-board','read-board'])
    parser.add_argument('--package')
    parser.add_argument('--tiles',type=int,choices=[1,4,6])
    parser.add_argument('--port'); parser.add_argument('--bundle'); parser.add_argument('--mode',choices=['update','setup'])
    parser.add_argument('--expected-mac'); parser.add_argument('--confirmed-board'); parser.add_argument('--storage')
    args=parser.parse_args()
    threading.Thread(target=cancellation_reader,daemon=True).start()
    esp=None; folder=None
    try:
        if args.action=='ports':
            from serial.tools.list_ports import comports
            emit('ports',items=[dict(port=p.device,label=f'{p.device} — {p.description}') for p in comports() if re.fullmatch(r'COM[1-9][0-9]{0,3}',p.device,re.I)])
            return 0
        if args.action=='read-board':
            from board_download import download
            emit('result',**download(args.port,args.package,status,cancel_check))
            return 0
        if args.action=='send-board':
            from board_transfer import send
            result=send(args.port,args.package,status,cancel_check)
            emit('result',**result)
            return 0
        if args.action=='configure-layout':
            from layout_config import configure
            reply=configure(args.port,args.tiles)
            emit('result',ok=True,tileCount=reply['tileCount'],message=f"{reply['tileCount']} tile layout saved on PlayLink.")
            return 0
        manifest=load_bundle(args.bundle)
        if args.action=='check-bundle': emit('result',ok=True,version=manifest['version']); return 0
        if args.action=='install':
            if args.confirmed_board!=BOARD or not args.expected_mac or not args.storage or not args.mode:
                raise ValueError('Check the device and confirm the exact board before installing firmware.')
            folder=Path(args.storage).resolve()/(time.strftime('%Y%m%d-%H%M%S')+'-'+uuid.uuid4().hex[:8]); folder.mkdir(parents=True,exist_ok=False)
            LOG=(folder/'installer.jsonl').open('x',encoding='utf-8'); emit('session',path=str(folder))
        with contextlib.redirect_stdout(ToolOutput()), contextlib.redirect_stderr(ToolOutput()):
            esp,mac=connect(args.port)
            if args.action=='install' and mac.lower()!=args.expected_mac.lower():
                raise ValueError('A different device is connected. Check it again before installing. No firmware was written.')
            device=inspect_device(esp,manifest,mac)
            if args.action=='inspect': emit('device',**device)
            else: install(esp,manifest,args.bundle,device,args.mode,folder)
        return 0
    except Cancelled as exc:
        emit('cancelled',message=str(exc)); return 2
    except Exception as exc:
        emit('error',message=str(exc),writeStarted=WRITE_STARTED,logFolder=str(folder) if folder else '')
        return 1
    finally:
        if esp:
            with contextlib.redirect_stdout(ToolOutput()),contextlib.suppress(Exception):
                if not WRITE_STARTED: esp.hard_reset()
                esp._port.close()
        if LOG: LOG.close()

if __name__=='__main__': sys.exit(run())

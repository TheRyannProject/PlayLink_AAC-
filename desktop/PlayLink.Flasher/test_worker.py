import hashlib
import contextlib
import io
import json
from pathlib import Path
import shutil
import tempfile
import types
import unittest
from unittest.mock import patch
import worker as w

BUNDLE=Path(__file__).resolve().parent.parent/'PlayLink.Studio/Assets/Firmware'

class FakeFlash:
    def __init__(self): self.memory=bytearray(b'\xff'*w.FLASH_BYTES);self.reads=0;self.disconnect=False;self.bad_digest=False
    def read_flash(self,offset,size):
        self.reads+=1
        if self.disconnect and self.reads>1: raise OSError('USB disconnected')
        return bytes(self.memory[offset:offset+size])
    def flash_md5sum(self,offset,size):
        return 'bad' if self.bad_digest else hashlib.md5(self.memory[offset:offset+size]).hexdigest()

class InstallerTests(unittest.TestCase):
    def setUp(self):
        self.temp=tempfile.TemporaryDirectory();self.folder=Path(self.temp.name)
        self.manifest=w.load_bundle(BUNDLE);w.CANCEL.clear();w.WRITE_STARTED=False;w.LOG=None
        self.events=[];self.emitter=patch.object(w,'emit',lambda kind,**data:self.events.append(dict(type=kind,**data)));self.emitter.start()
    def tearDown(self):self.emitter.stop();self.temp.cleanup();w.CANCEL.clear();w.WRITE_STARTED=False
    def test_startup_uses_real_app_descriptor_and_rejects_errors(self):
        text='app_init: Project name: playlink\napp_init: App version: 0.4.7\nPlayLink 0.4.6, offline\ndisplay/touch initialized\nBundled demo speech: ESP_OK'
        self.assertTrue(w.startup_ok(text,'0.4.7'))
        self.assertFalse(w.startup_ok(text,'0.4.10'))
        self.assertFalse(w.startup_ok(text+'\nGuru Meditation','0.4.7'))
        self.assertFalse(w.startup_ok(text.replace('display/touch initialized','display failed'),'0.4.7'))
    def test_bundle_rejects_changed_manifest(self):
        shutil.copytree(BUNDLE,self.folder/'bundle');p=self.folder/'bundle/manifest.json';p.write_bytes(p.read_bytes()+b' ')
        with self.assertRaises(ValueError):w.load_bundle(p.parent)
    def test_bundle_rejects_changed_image(self):
        shutil.copytree(BUNDLE,self.folder/'bundle');(self.folder/'bundle/playlink.bin').write_bytes(b'bad')
        with self.assertRaises(ValueError):w.load_bundle(self.folder/'bundle')
    def test_pinned_amoled_bundle_selects_matching_hardware(self):
        bundle=BUNDLE.parent/'Firmware-Amoled'
        if not (bundle/'playlink.bin').exists():self.skipTest('Local AMOLED binary not supplied')
        try:
            manifest=w.load_bundle(bundle)
            self.assertEqual('waveshare-esp32-s3-touch-amoled-2.06',w.BOARD)
            self.assertEqual(32*1024*1024,w.FLASH_BYTES)
            self.assertEqual('0.4.10',manifest['version'])
        finally:w.load_bundle(BUNDLE)
    def test_amoled_backup_covers_full_32mb(self):
        with patch.object(w,'FLASH_BYTES',32*1024*1024):
            esp=FakeFlash();esp.memory[-4:]=b'TAIL';record={}
            w.backup(esp,self.folder,record)
            saved=Path(record['backup']).read_bytes()
            self.assertEqual(32*1024*1024,len(saved));self.assertEqual(b'TAIL',saved[-4:])
            self.assertTrue(record['backupVerified'])
    def test_lcd_selection_rejects_32mb_hardware_before_backup(self):
        esp=types.SimpleNamespace()
        esp.run_stub=lambda:esp;esp.change_baud=lambda baud:None
        esp.flash_id=lambda:0x1940c8
        esp.hard_reset=lambda:None;esp._port=types.SimpleNamespace(close=lambda:None)
        esp.flash_set_parameters=lambda size:self.fail('wrong flash size accepted')
        import esptool
        with patch.object(esptool,'detect_chip',return_value=esp), patch.object(w,'check_identity',return_value='test'):
            with self.assertRaisesRegex(ValueError,'Select the correct watch model'):
                w.connect('COM5')
    def test_wrong_model_cannot_reuse_lcd_pin(self):
        shutil.copytree(BUNDLE,self.folder/'bundle')
        p=self.folder/'bundle/manifest.json';data=json.loads(p.read_text())
        data['boardId']='waveshare-esp32-s3-touch-amoled-2.06';data['flashBytes']=32*1024*1024
        p.write_text(json.dumps(data))
        with self.assertRaises(ValueError):w.load_bundle(p.parent)
    def test_update_only_selects_application(self):
        self.assertEqual(['application'],[x['kind'] for x in w.install_plan(self.manifest,dict(updateCompatible=True),'update')])
    def test_previous_release_remains_update_compatible(self):
        esp=FakeFlash()
        for item in self.manifest['files']:
            if item['kind']!='new-settings':
                data=(BUNDLE/item['file']).read_bytes()
                esp.memory[item['offset']:item['offset']+len(data)]=data
        esp.memory[0x10000+48:0x10000+80]=b'0.4.3'+bytes(27)
        device=w.inspect_device(esp,self.manifest,'00:01:02:03:04:05')
        self.assertEqual('0.4.3',device['installedVersion'])
        self.assertEqual('0.4.10',device['releaseVersion'])
        self.assertTrue(device['updateCompatible'])
    def test_unknown_layout_cannot_update(self):
        with self.assertRaises(ValueError):w.install_plan(self.manifest,dict(updateCompatible=False),'update')
    def test_setup_includes_reset_and_starter_speech(self):
        plan=w.install_plan(self.manifest,dict(updateCompatible=False),'setup')
        self.assertEqual(set(w.LAYOUT),{x['kind'] for x in plan})
    def test_ports_are_local_only(self):
        self.assertEqual('COM4',w.safe_port('com4'))
        for value in ['COM0','rfc2217://host:1','COM4 & erase','../COM4','']:
            with self.assertRaises(ValueError):w.safe_port(value)
    def test_security_and_wrong_chip_rejected(self):
        esp=types.SimpleNamespace(CHIP_NAME='ESP32',secure_download_mode=False)
        with self.assertRaises(ValueError):w.check_identity(esp)
        esp.CHIP_NAME='ESP32-S3';esp.secure_download_mode=True
        with self.assertRaises(ValueError):w.check_identity(esp)
        esp.secure_download_mode=False;esp.get_security_info=lambda:dict(parsed_flags=dict(SECURE_BOOT_EN=True,SECURE_DOWNLOAD_ENABLE=False))
        with self.assertRaises(ValueError):w.check_identity(esp)
        esp.get_security_info=lambda:dict(parsed_flags=dict(SECURE_BOOT_EN=False,SECURE_DOWNLOAD_ENABLE=False));esp.get_flash_encryption_enabled=lambda:True
        with self.assertRaises(ValueError):w.check_identity(esp)
    def test_cancel_before_backup_does_not_write(self):
        w.CANCEL.set();esp=FakeFlash()
        with self.assertRaises(w.Cancelled):w.backup(esp,self.folder,{})
        self.assertFalse(w.WRITE_STARTED);self.assertEqual(0,esp.reads)
    def test_disconnect_preserves_partial_and_blocks_install(self):
        esp=FakeFlash();esp.disconnect=True
        with self.assertRaises(OSError):w.backup(esp,self.folder,{})
        self.assertFalse((self.folder/'device-backup.bin').exists());self.assertFalse(w.WRITE_STARTED)
    def test_bad_backup_digest_never_marked_verified(self):
        esp=FakeFlash();esp.bad_digest=True;record={}
        with self.assertRaises(OSError):w.backup(esp,self.folder,record)
        self.assertNotIn('backupVerified',record);self.assertFalse((self.folder/'device-backup.bin').exists())
    def test_transient_read_retry_keeps_verified_complete_backup(self):
        broken=FakeFlash();broken.disconnect=True;recovered=FakeFlash();calls=[]
        def retry():calls.append(True);return recovered
        record={};w.backup(broken,self.folder,record,reconnect=retry)
        self.assertEqual(1,len(calls));self.assertTrue(record['backupVerified'])
        self.assertTrue(any(e['type']=='log' and 'Backup read at' in e['message'] for e in self.events))
        self.assertEqual(bytes(recovered.memory),(self.folder/'device-backup.bin').read_bytes())
    def test_setup_and_update_order_with_real_bundle(self):
        for mode in ['setup','update']:
            with self.subTest(mode=mode):
                folder=self.folder/mode;folder.mkdir();esp=FakeFlash();calls=[];before=bytes(esp.memory)
                def write(argv,esp):
                    self.assertTrue(json.loads((folder/'record.json').read_text())['backupVerified'])
                    self.assertEqual(before,(folder/'device-backup.bin').read_bytes())
                    index=argv.index('--flash_size')+2
                    for i in range(index,len(argv),2):
                        address=int(argv[i],0);data=Path(argv[i+1]).read_bytes();esp.memory[address:address+len(data)]=data;calls.append(address)
                with patch.dict('sys.modules',{'esptool':types.SimpleNamespace(main=write)}),patch.object(w,'boot_check',return_value=True):
                    w.install(esp,self.manifest,BUNDLE,dict(updateCompatible=True),mode,folder)
                self.assertEqual([0x10000] if mode=='update' else [0,0x8000,0x9000,0x10000,0x410000],calls)
                record=json.loads((folder/'record.json').read_text());self.assertEqual('ready',record['status'])
                w.WRITE_STARTED=False
    def test_boot_missing_does_not_report_ready(self):
        esp=FakeFlash()
        def write(argv,esp):
            data=(BUNDLE/'playlink.bin').read_bytes();esp.memory[0x10000:0x10000+len(data)]=data
        with patch.dict('sys.modules',{'esptool':types.SimpleNamespace(main=write)}),patch.object(w,'boot_check',return_value=False):
            w.install(esp,self.manifest,BUNDLE,dict(updateCompatible=True),'update',self.folder)
        result=[x for x in self.events if x['type']=='result'][-1];self.assertFalse(result['bootVerified'])
        self.assertEqual('written; startup needs checking',json.loads((self.folder/'record.json').read_text())['status'])

    def test_real_esptool_handoff_does_not_reload_resident_stub(self):
        import builtins
        import esptool
        class ReachedFlashConfiguration(Exception): pass
        class ResidentStub(FakeFlash):
            secure_download_mode=False
            IS_STUB=True
            CHIP_NAME='ESP32-S3'
            def get_chip_description(self): return 'ESP32-S3'
            def get_chip_features(self): return []
            def get_crystal_freq(self): return 40
            def get_usb_mode(self): return None
            def read_mac(self,kind='BASE_MAC'): return (0,1,2,3,4,5) if kind=='BASE_MAC' else None
            def run_stub(self): raise AssertionError('Resident stub must not be uploaded twice')
            def change_baud(self,baud): pass
            def flash_spi_attach(self,value): raise ReachedFlashConfiguration()
        # esptool's argument parser opens images before configuration. Our deliberate
        # early stop skips its normal close path, so own those handles in this test.
        original_open=builtins.open
        with contextlib.ExitStack() as files,patch.object(esptool,'get_port_list',return_value=[]),contextlib.redirect_stdout(io.StringIO()):
            def tracked_open(*args,**kwargs): return files.enter_context(original_open(*args,**kwargs))
            files.enter_context(patch.object(builtins,'open',tracked_open))
            with self.assertRaises(ReachedFlashConfiguration):
                w.install(ResidentStub(),self.manifest,BUNDLE,dict(updateCompatible=True),'update',self.folder)

if __name__=='__main__':unittest.main()

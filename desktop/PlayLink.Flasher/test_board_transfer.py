import hashlib,json,struct,tempfile,unittest
from pathlib import Path
from unittest.mock import patch
import board_transfer as transfer

class Port:
    def __init__(self,mode='normal'):
        self.mode=mode;self.active='previous';self.data=bytearray();self.commands=[];self.replies=[];self.closed=False;self.clock=0;self.dropped=False
    def open(self):assert not self.dtr and not self.rts
    def close(self):self.closed=True
    def flush(self):pass
    def reset_input_buffer(self):pass
    def read_until(self,*args):return self.replies.pop(0) if self.replies else b''
    def time(self):self.clock+=1;return self.clock
    def write(self,data):
        if data==b'\n':return
        prefix,nonce,command,*args=data.decode().strip().split();self.commands.append(command)
        if prefix=='PLCFG':
            self.replies.append(json.dumps(dict(type='config',protocol=1,board=transfer.BOARD,nonce=nonce,ok=True,tileCount=int(args[0]),layouts=[1,4,6])).encode());return
        ok=True
        if command=='BEGIN':self.data=bytearray();self.digest=args[1]
        elif command=='DATA':
            offset=int(args[0]);chunk=bytes.fromhex(args[1]);
            if offset==len(self.data):self.data.extend(chunk)
            else:assert self.data[offset:offset+len(chunk)]==chunk
            if self.mode=='retry' and not self.dropped:self.dropped=True;return
        elif command=='COMMIT':
            ok=self.mode!='reject' and hashlib.sha256(self.data).hexdigest()==self.digest
            if ok:self.active=self.digest
            if self.mode=='lost-commit':return
        elif command=='ABORT':self.data=bytearray()
        self.replies.extend([b'log line\n',json.dumps(dict(type='board',protocol=1,board='wrong' if self.mode=='wrong' else transfer.BOARD,nonce=nonce,ok=ok,capacity=transfer.CAPACITY,received=len(self.data),activeHash=self.active)).encode()])

class Tests(unittest.TestCase):
    def run_send(self,port,cancel=lambda:None):
        data=bytearray(1800);data[:8]=b'PLBOARD1';struct.pack_into('<I',data,8,len(data));struct.pack_into('<I',data,20,6)
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/'board';path.write_bytes(data)
            with patch.object(transfer.time,'monotonic',port.time):return transfer.send('COM4',path,lambda *args:None,cancel,lambda **kw:port)
    def test_success_and_idempotent_chunks(self):
        for mode in ('normal','retry','lost-commit'):
            port=Port(mode);result=self.run_send(port);self.assertTrue(result['ok']);self.assertEqual(port.active,result['sha256']);self.assertTrue(port.closed)
    def test_amoled_can_send_picture_and_speech_package(self):
        with patch.object(transfer,"BOARD","waveshare-esp32-s3-touch-amoled-2.06"):
            result=self.run_send(Port())
            self.assertTrue(result["ok"])
    def test_wrong_board_gets_no_write(self):
        port=Port('wrong')
        with self.assertRaises(ValueError):self.run_send(port)
        self.assertEqual(port.commands,['HELLO']);self.assertEqual(port.active,'previous')
    def test_rejected_commit_keeps_previous(self):
        port=Port('reject')
        with self.assertRaises(OSError):self.run_send(port)
        self.assertEqual(port.active,'previous');self.assertTrue(port.closed)
    def test_cancel_aborts_staging_only(self):
        port=Port();calls=0
        def cancel():
            nonlocal calls
            calls+=1
            if calls==3:raise InterruptedError('cancel')
        with self.assertRaises(InterruptedError):self.run_send(port,cancel)
        self.assertEqual(port.active,'previous');self.assertIn('ABORT',port.commands);self.assertTrue(port.closed)

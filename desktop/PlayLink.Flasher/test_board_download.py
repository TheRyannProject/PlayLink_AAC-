import hashlib,json,struct,tempfile,unittest
from pathlib import Path
from board_download import download
BOARD='waveshare-esp32-s3-touch-amoled-2.06'
class Port:
 def __init__(self,mode='normal'):
  self.mode=mode;self.sent=[];self.lines=[];self.data=bytearray(1800);self.data[:8]=b'PLBOARD1';struct.pack_into('<I',self.data,8,len(self.data));self.closed=False
 def open(self):assert not self.dtr and not self.rts
 def close(self):self.closed=True
 def reset_input_buffer(self):pass
 def flush(self):pass
 def read_until(self,*args):return self.lines.pop(0) if self.lines else b''
 def write(self,data):
  if data==b'\n':return
  _,nonce,command,*args=data.decode().strip().split();self.sent.append(command)
  reply=dict(type='board',protocol=1,board='wrong' if self.mode=='wrong' else BOARD,nonce=nonce,ok=True)
  if command=='EXPORT':reply.update(size=len(self.data),sha256='0'*64 if self.mode=='hash' else hashlib.sha256(self.data).hexdigest())
  if command=='READ':
   offset=int(args[0]);reply.update(offset=offset,data=self.data[offset:offset+512].hex())
  self.lines.append(json.dumps(reply).encode())
class DownloadTests(unittest.TestCase):
 def run_download(self,port,folder,cancel=lambda:None):return download('COM5',Path(folder)/'board.plboard',lambda *args:None,cancel,lambda **kwargs:port)
 def test_download_is_read_only_and_hash_verified(self):
  with tempfile.TemporaryDirectory() as folder:
   port=Port();result=self.run_download(port,folder)
   self.assertEqual(port.data,Path(result['path']).read_bytes());self.assertEqual({'HELLO','EXPORT','READ','CLOSE'},set(port.sent));self.assertTrue(port.closed)
 def test_bad_hash_keeps_no_import(self):
  with tempfile.TemporaryDirectory() as folder:
   port=Port('hash')
   with self.assertRaises(ValueError):self.run_download(port,folder)
   self.assertFalse((Path(folder)/'board.plboard').exists());self.assertEqual('CLOSE',port.sent[-1])
 def test_unknown_board_gets_only_hello(self):
  with tempfile.TemporaryDirectory() as folder:
   port=Port('wrong')
   with self.assertRaises(ValueError):self.run_download(port,folder)
   self.assertEqual(['HELLO'],port.sent)
 def test_cancel_closes_snapshot_without_writes(self):
  with tempfile.TemporaryDirectory() as folder:
   port=Port();calls=0
   def cancel():
    nonlocal calls
    calls+=1
    if calls==3:raise InterruptedError('cancel')
   with self.assertRaises(InterruptedError):self.run_download(port,folder,cancel)
   self.assertEqual('CLOSE',port.sent[-1]);self.assertFalse((Path(folder)/'board.plboard').exists())

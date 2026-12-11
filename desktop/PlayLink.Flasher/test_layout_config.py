import json
import unittest
from unittest.mock import patch
import layout_config as config

class Port:
    def __init__(self,**kwargs): self.sent=[];self.replies=[];self.closed=False;self.mode='normal'
    def open(self): assert not self.dtr and not self.rts
    def reset_input_buffer(self): pass
    def flush(self): pass
    def close(self): self.closed=True
    def write(self,data):
        self.sent.append(data)
        if data==b'\n': return
        _,nonce,command,*args=data.decode().strip().split()
        reply=dict(type='config',protocol=1,board=config.BOARD,nonce=nonce,ok=True,tileCount=int(args[0]) if args else 4,layouts=[1,4,6])
        if self.mode=='amoled':reply['board']='waveshare-esp32-s3-touch-amoled-2.06'
        if self.mode=='wrong-board':reply['board']='other'
        if self.mode=='save-failure' and command=='LAYOUT':reply['ok']=False
        if self.mode=='mismatch' and command=='LAYOUT':reply['tileCount']=4
        self.replies.extend([b'boot log\n',json.dumps(dict(reply,nonce='stale')).encode()+b'\n',json.dumps(reply).encode()+b'\n'])
    def read_until(self,*args):return self.replies.pop(0) if self.replies else b''

class LayoutTests(unittest.TestCase):
    def test_all_layouts_confirm_and_close_without_reset(self):
        for count in (1,4,6):
            p=Port();result=config.configure('COM4',count,lambda **kw:p)
            self.assertEqual(count,result['tileCount']);self.assertTrue(p.closed)
            self.assertIn(b' GET\n',p.sent[1]);self.assertIn(f' LAYOUT {count}\n'.encode(),p.sent[2])
    def test_amoled_layout_protocol(self):
        p=Port();p.mode="amoled"
        self.assertEqual(6,config.configure("COM5",6,lambda **kw:p)["tileCount"])
    def test_wrong_board_never_receives_set(self):
        p=Port();p.mode='wrong-board'
        with self.assertRaises(ValueError):config.configure('COM4',6,lambda **kw:p)
        self.assertEqual(len(p.sent),2);self.assertTrue(p.closed)
    def test_failures_never_report_success(self):
        for mode in ('save-failure','mismatch'):
            p=Port();p.mode=mode
            with self.assertRaises(OSError):config.configure('COM4',6,lambda **kw:p)
            self.assertTrue(p.closed)
    def test_unsupported_firmware_times_out_before_set(self):
        p=Port();p.read_until=lambda *args:b'old firmware log\n'
        with patch.object(config.time,'monotonic',side_effect=[0,0,6]):
            with self.assertRaises(TimeoutError):config.configure('COM4',1,lambda **kw:p)
        self.assertEqual(len(p.sent),2);self.assertTrue(p.closed)
    def test_invalid_inputs_do_not_open(self):
        for port,count in [('COM0',4),('COM4',2),('COM4 --x',6)]:
            with self.assertRaises(ValueError):config.configure(port,count,lambda **kw:self.fail('opened'))

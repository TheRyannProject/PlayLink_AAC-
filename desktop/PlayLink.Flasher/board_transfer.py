"""Verified runtime board transfer; no bootloader, partition-table or firmware writes."""
import hashlib
import json
import secrets
import struct
import time
from pathlib import Path
from serial_lines import read_line
from layout_config import BOARD, BOARDS, exchange as layout_exchange

CAPACITY=0x3f0000

def exchange(port,command,timeout=8,retries=0):
    for attempt in range(retries+1):
        nonce=secrets.token_hex(8)
        port.write(f'PLX {nonce} {command}\n'.encode('ascii'));port.flush()
        end=time.monotonic()+timeout
        while time.monotonic()<end:
            try: reply=json.loads(read_line(port,2048))
            except (ValueError,UnicodeDecodeError):continue
            if not isinstance(reply,dict) or reply.get('type')!='board' or reply.get('nonce')!=nonce:continue
            if reply.get('protocol')!=1 or reply.get('board') not in BOARDS:raise ValueError('Unsupported PlayLink board protocol.')
            if reply.get('ok') is not True:raise OSError('PlayLink rejected the transfer. Its previous board remains active unless commit was already confirmed.')
            return reply
    raise TimeoutError('No board-transfer reply. Install firmware 0.4.6 or later, start normally and close other USB tools.')

def send(port_name,path,status,cancel,serial_factory=None):
    import re
    if not re.fullmatch(r'COM[1-9][0-9]{0,3}',port_name or '',re.I):raise ValueError('Choose a PlayLink USB port.')
    path=Path(path)
    if not 64<=path.stat().st_size<=CAPACITY:raise ValueError('Board package exceeds supported size.')
    data=path.read_bytes()
    if data[:8]!=b'PLBOARD1' or struct.unpack_from('<I',data,8)[0]!=len(data):raise ValueError('Invalid board package.')
    layout=struct.unpack_from('<I',data,20)[0]
    if layout not in (1,4,6):raise ValueError('Invalid board layout.')
    digest=hashlib.sha256(data).hexdigest()
    if serial_factory is None:
        from serial import Serial
        serial_factory=Serial
    port=serial_factory(port=None,baudrate=115200,timeout=.25,write_timeout=3)
    committing=False;begun=False
    try:
        port.dtr=False;port.rts=False;port.port=port_name;port.open();port.reset_input_buffer();port.write(b'\n');port.flush()
        info=exchange(port,'HELLO')
        if type(info.get('capacity')) is not int or info['capacity']<len(data):raise ValueError('This board does not fit on the connected watch.')
        cancel()
        if info.get('activeHash')!=digest:
            status('Preparing watch storage…',0,True)
            begun=True
            exchange(port,f'BEGIN {len(data)} {digest}',timeout=45)
            for offset in range(0,len(data),512):
                cancel();chunk=data[offset:offset+512]
                reply=exchange(port,f'DATA {offset} {chunk.hex()}',retries=2)
                if reply.get('received')!=offset+len(chunk):raise OSError('Watch returned an unexpected transfer position.')
                if offset%8192==0:status('Sending pictures and speech…',int(95*(offset+len(chunk))/len(data)),True)
            cancel();committing=True;status('Verifying and opening your board…',96,False)
            try:reply=exchange(port,'COMMIT',timeout=30)
            except (TimeoutError,OSError):
                reply=exchange(port,'HELLO')
                if reply.get('activeHash')!=digest:raise OSError('Board activation was not confirmed. Reconnect and send again; do not assume it changed.')
            if reply.get('activeHash')!=digest:raise OSError('Watch did not confirm the new board hash.')
        committing=True
        try:
            reply=layout_exchange(port,f'LAYOUT {layout}')
            if reply['tileCount']!=layout:raise OSError('Different layout returned.')
            message='Your board, pictures and speech are saved on PlayLink. Try a familiar phrase.'
        except (TimeoutError,OSError,ValueError):message='Your board and speech are saved. Layout was not confirmed; use Send layout to try that setting again.'
        return dict(ok=True,sha256=digest,message=message)
    except Exception:
        if begun and not committing:
            try:exchange(port,'ABORT',timeout=2)
            except Exception:pass
        raise
    finally:port.close()

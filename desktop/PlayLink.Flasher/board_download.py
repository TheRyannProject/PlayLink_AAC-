"""Read-only snapshot download. Never sends BEGIN, DATA, COMMIT or layout writes."""
import hashlib,re,os,struct
from pathlib import Path
from board_transfer import exchange,CAPACITY

def download(port_name,path,status,cancel,serial_factory=None):
    if not re.fullmatch(r'COM[1-9][0-9]{0,3}',port_name or '',re.I):raise ValueError('Choose a PlayLink USB port.')
    if serial_factory is None:
        from serial import Serial
        serial_factory=Serial
    port=serial_factory(port=None,baudrate=115200,timeout=.25,write_timeout=3)
    opened=False;snapshot=False
    try:
        port.dtr=False;port.rts=False;port.port=port_name;port.open();opened=True;port.reset_input_buffer();port.write(b'\n');port.flush()
        exchange(port,'HELLO');cancel();status('Reading the watch board…',0,True)
        try:
            info=exchange(port,'EXPORT',timeout=30);snapshot=True
        except OSError as exc:raise OSError('Import requires firmware 0.4.8 or later. Update the watch and try again. '+str(exc)) from exc
        size=info.get('size');digest=info.get('sha256')
        if type(size) is not int or not 64<=size<=CAPACITY or not isinstance(digest,str) or not re.fullmatch('[0-9a-f]{64}',digest):raise ValueError('Invalid snapshot size or checksum.')
        data=bytearray()
        while len(data)<size:
            cancel();offset=len(data);reply=exchange(port,f'READ {offset}',retries=2)
            chunk=reply.get('data')
            if reply.get('offset')!=offset or not isinstance(chunk,str) or not re.fullmatch('[0-9a-fA-F]+',chunk) or len(chunk)!=2*min(512,size-offset):raise ValueError('Invalid snapshot chunk.')
            data.extend(bytes.fromhex(chunk))
            if offset%8192==0:status('Importing pictures and recordings…',int(100*len(data)/size),True)
        if hashlib.sha256(data).hexdigest()!=digest:raise ValueError('Watch snapshot checksum failed. No profile was imported.')
        if data[:8]!=b'PLBOARD1' or struct.unpack_from('<I',data,8)[0]!=len(data):raise ValueError('Invalid board snapshot.')
        path=Path(path);path.parent.mkdir(parents=True,exist_ok=True);temporary=path.with_suffix('.partial')
        with temporary.open('xb') as out:out.write(data);out.flush();os.fsync(out.fileno())
        os.replace(temporary,path)
        return dict(ok=True,path=str(path),sha256=digest,board=info['board'],message='Board downloaded. The watch is unchanged.')
    finally:
        if opened and snapshot:
            try:exchange(port,'CLOSE',timeout=2)
            except Exception:pass
        port.close()

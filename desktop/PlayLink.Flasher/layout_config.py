"""Runtime USB layout configuration. Never invokes the bootloader or flash writes."""
import json
import re
import secrets
import time
from serial_lines import read_line

BOARD = 'waveshare-esp32-s3-touch-lcd-1.83'
BOARDS = (BOARD, 'waveshare-esp32-s3-touch-amoled-2.06')

def exchange(port, command, timeout=5):
    nonce=secrets.token_hex(8)
    port.write(f'PLCFG {nonce} {command}\n'.encode('ascii'))
    port.flush()
    end=time.monotonic()+timeout
    while time.monotonic()<end:
        line=read_line(port,1024)
        try: reply=json.loads(line)
        except (ValueError,UnicodeDecodeError): continue
        if not isinstance(reply,dict) or reply.get('type')!='config' or reply.get('nonce')!=nonce: continue
        if reply.get('protocol')!=1 or reply.get('board') not in BOARDS or reply.get('layouts')!=[1,4,6]:
            raise ValueError('This device does not support PlayLink layout settings. Update its PlayLink firmware first.')
        if reply.get('ok') is not True: raise OSError('PlayLink could not save the layout. Reconnect and try again.')
        if type(reply.get('tileCount')) is not int or reply['tileCount'] not in (1,4,6): raise ValueError('Invalid layout reply from device.')
        return reply
    raise TimeoutError('No layout reply. Update PlayLink firmware to 0.4.5 or later, let it start normally, and close other USB tools.')

def configure(port_name,count,serial_factory=None):
    if count not in (1,4,6) or not re.fullmatch(r'COM[1-9][0-9]{0,3}',port_name or '',re.I): raise ValueError('Choose a USB port and a 1, 4 or 6 tile layout.')
    if serial_factory is None:
        from serial import Serial
        serial_factory=Serial
    # Set control signals before opening: do not reset into the bootloader.
    port=serial_factory(port=None,baudrate=115200,timeout=.25,write_timeout=2)
    try:
        port.dtr=False;port.rts=False;port.port=port_name;port.open();port.reset_input_buffer()
        port.write(b'\n');port.flush() # terminate a partial command from a disconnected session
        exchange(port,'GET')
        try: reply=exchange(port,f'LAYOUT {count}')
        except (TimeoutError,OSError) as exc:
            raise OSError('Layout could not be confirmed. Check the watch and send it again. '+str(exc)) from exc
        if reply['tileCount']!=count: raise OSError('The watch returned a different layout. Send it again.')
        return reply
    finally: port.close()

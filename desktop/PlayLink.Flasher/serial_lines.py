"""Bounded buffered USB lines; avoid a Windows ReadFile call for every byte."""
def read_line(port,limit):
    if not hasattr(port,'in_waiting') or not hasattr(port,'read'):return port.read_until(b'\n',limit)
    pending=getattr(port,'_playlink_pending',bytearray());discard=getattr(port,'_playlink_discard',False)
    while True:
        end=pending.find(b'\n')
        if end>=0:
            line=bytes(pending[:end+1]);del pending[:end+1]
            port._playlink_pending=pending;port._playlink_discard=False
            return b'' if discard or len(line)>limit else line
        if len(pending)>limit:pending.clear();discard=True
        chunk=port.read(max(1,min(port.in_waiting,4096)))
        if not chunk:
            port._playlink_pending=pending;port._playlink_discard=discard;return b''
        pending.extend(chunk)

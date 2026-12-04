"""Compile the real storage/parser code against fault-injecting flash/NVS test doubles."""
import argparse,os,subprocess,sys,json,struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--firmware',required=True);p.add_argument('--idf-path',required=True);p.add_argument('--board');p.add_argument('--zig',action='store_true');a=p.parse_args()
f=Path(a.firmware).resolve();core=f/'components/playlink_core';stubs=f/'tests/storage_stubs';cjson=Path(a.idf_path)/'components/json/cJSON';build=f/'tests/build';build.mkdir(exist_ok=True)
if not a.board:
    phrases=[];files=[]
    for i in range(2):
        phrases.append(dict(id=f't{i:03}',label=f'Choice {i}',file=f't{i:03}.wav',icon=f'i{i:03}',category='home',target='',color='#ffffff',page=0,position=i,enabled=True,silent=False))
        pcm=bytes(100)
        wav=b'RIFF'+struct.pack('<I',36+len(pcm))+b'WAVEfmt '+struct.pack('<IHHIIHH',16,1,1,16000,32000,2,16)+b'data'+struct.pack('<I',len(pcm))+pcm
        files.extend([(f't{i:03}.wav',wav),(f'i{i:03}.bgra',bytes([0,0,0,255])*4096)])
    catalog=json.dumps(dict(version=2,phrases=phrases)).encode();pad=(-len(catalog))%4
    offset=64+len(catalog)+pad+len(files)*40;entries=bytearray();payload=bytearray()
    for name,data in files:
        entries.extend(name.encode().ljust(32,b'\0')+struct.pack('<II',len(data),offset));chunk=data+bytes((-len(data))%4);payload.extend(chunk);offset+=len(chunk)
    data=b'PLBOARD1'+struct.pack('<6I',offset,len(catalog),len(files),6,0,1)+b'0'*32+catalog+bytes(pad)+entries+payload
    fixture=build/'synthetic.plboard';fixture.write_bytes(data);a.board=str(fixture)
compiler=[sys.executable,'-m','ziglang','cc'] if a.zig else [os.environ.get('CC','cc')]
exe=build/('test_storage.exe' if os.name=='nt' else 'test_storage')
subprocess.run(compiler+['-D_GNU_SOURCE','-std=c11','-Wall','-Wextra','-Werror','-O1',
    '-I'+str(stubs),'-I'+str(f/'tests/settings_stubs'),'-I'+str(f/'main'),'-I'+str(core/'include'),'-I'+str(cjson),
    str(f/'tests/test_storage.c'),str(f/'main/profile_storage.c'),str(core/'board_package.c'),str(core/'phrases.c'),str(core/'wav.c'),str(cjson/'cJSON.c'),'-o',str(exe)],check=True,env=dict(os.environ,ZIG_GLOBAL_CACHE_DIR=str(build/'cache')))
subprocess.run([str(exe),a.board],check=True)

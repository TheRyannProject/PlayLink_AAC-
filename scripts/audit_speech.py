"""Audit/render local WAVs through the exact firmware speech.c (host shared library).
No originals are changed; comparison WAVs are private local test artifacts.
"""
import argparse,ctypes,csv,json,math,wave
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--library',required=True);p.add_argument('--input',required=True);p.add_argument('--output',required=True);a=p.parse_args()
class Stats(ctypes.Structure):
 _fields_=[('active_rms',ctypes.c_float),('gain',ctypes.c_float),('minimum_limiter_gain',ctypes.c_float),('input_peak',ctypes.c_uint),('output_peak',ctypes.c_uint),('input_full_scale',ctypes.c_uint),('limited_samples',ctypes.c_uint)]
lib=ctypes.CDLL(str(Path(a.library).resolve()));fn=lib.pl_speech_process
fn.argtypes=[ctypes.POINTER(ctypes.c_int16),ctypes.c_size_t,ctypes.POINTER(ctypes.c_float),ctypes.c_size_t,ctypes.POINTER(Stats)];fn.restype=ctypes.c_bool
def db(value):return 20*math.log10(max(value,1e-9)/32768)
def active_rms(values):
 blocks=[(sum(x*x for x in values[i:i+320]),len(values[i:i+320])) for i in range(0,len(values),320)]
 gate=max(64,max(math.sqrt(e/n) for e,n in blocks)*.1)
 selected=[(e,n) for e,n in blocks if e/n>=gate*gate]
 return math.sqrt(sum(e for e,n in selected)/sum(n for e,n in selected)) if selected else 0
out=Path(a.output);out.mkdir(parents=True,exist_ok=True);rows=[]
for source in sorted(Path(a.input).glob('*.wav')):
 with wave.open(str(source),'rb') as f:
  assert (f.getnchannels(),f.getsampwidth(),f.getframerate())==(1,2,16000),source
  raw=f.readframes(f.getnframes())
 n=len(raw)//2;data=(ctypes.c_int16*n).from_buffer_copy(raw);before=list(data);scratch=(ctypes.c_float*(2*n))();s=Stats()
 if not fn(data,n,scratch,2*n,ctypes.byref(s)):raise ValueError('Unsupported length: '+str(source))
 assert max(map(abs,data))<=23170
 # Same 10 ms edge ramps applied by the player after conditioning.
 rendered=list(data)
 for i in range(n):rendered[i]=int(rendered[i]*min(160,i,n-1-i)/160)
 with wave.open(str(out/source.name),'wb') as f:
  f.setparams((1,2,16000,0,'NONE','not compressed'));f.writeframes(bytes((ctypes.c_int16*n)(*rendered)))
 rows.append(dict(file=source.name,seconds=n/16000,before_dbfs=db(active_rms(before)),after_dbfs=db(active_rms(rendered)),gain_db=20*math.log10(s.gain),peak_dbfs=db(s.output_peak),limited_percent=100*s.limited_samples/n,input_full_scale=s.input_full_scale))
if not rows:raise ValueError('No WAVs found')
with (out/'measurements.csv').open('w',newline='',encoding='utf-8') as f:
 w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
summary=dict(files=len(rows),before_spread_db=max(x['before_dbfs'] for x in rows)-min(x['before_dbfs'] for x in rows),after_spread_db=max(x['after_dbfs'] for x in rows)-min(x['after_dbfs'] for x in rows),highest_output_peak_dbfs=max(x['peak_dbfs'] for x in rows),max_limited_percent=max(x['limited_percent'] for x in rows),warning='Digital active-window RMS and sample peaks only; not LUFS, SPL, true peak, intelligibility, speaker power or thermal qualification.')
(out/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8');print(json.dumps(summary,indent=2))

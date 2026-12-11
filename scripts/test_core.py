"""Run actual firmware core tests with a host C compiler and pinned SDK cJSON."""
import argparse
import os
from pathlib import Path
import subprocess
import sys

root = Path(__file__).resolve().parents[1]
p = argparse.ArgumentParser()
p.add_argument('--idf-path', default=os.environ.get('IDF_PATH'))
p.add_argument('--zig', action='store_true', help='Use ziglang installed in this Python environment')
a = p.parse_args()
if not a.idf_path:
    p.error('Pass --idf-path or activate ESP-IDF first')
core = root / 'firmware/components/playlink_core'
cjson = Path(a.idf_path) / 'components/json/cJSON'
if not (cjson / 'cJSON.c').is_file():
    p.error('ESP-IDF cJSON source not found')
build = root / 'firmware/tests/build'
build.mkdir(parents=True, exist_ok=True)
exe = build / ('test_core.exe' if os.name == 'nt' else 'test_core')
compiler = [sys.executable, '-m', 'ziglang', 'cc'] if a.zig else [os.environ.get('CC', 'cc')]
env = dict(os.environ, ZIG_GLOBAL_CACHE_DIR=str(build / 'zig-cache'))
subprocess.run(compiler + ['-std=c11', '-Wall', '-Wextra', '-Werror', '-O1',
    '-I'+str(core/'include'), '-I'+str(cjson), str(root/'firmware/tests/test_core.c'),
    *[str(core/f) for f in ('wav.c','phrases.c','interaction.c','display.c','board_package.c')], str(cjson/'cJSON.c'),
    '-o', str(exe)], check=True, env=env)
subprocess.run([str(exe)], check=True)
recordings = list((root/'firmware/assets/demo_audio').glob('*.wav'))
if recordings:
    subprocess.run([str(exe), *map(str, recordings)], check=True)
else:
    print('No local WAV files supplied; recording validation skipped (public source is audio-free).')

settings_exe = build / ('test_settings.exe' if os.name == 'nt' else 'test_settings')
subprocess.run(compiler + ['-std=c11', '-Wall', '-Wextra', '-Werror', '-O1',
    '-I'+str(root/'firmware/tests/settings_stubs'), '-I'+str(root/'firmware/main'),
    '-I'+str(core/'include'), str(root/'firmware/tests/test_settings.c'),
    str(root/'firmware/main/settings.c'), '-o', str(settings_exe)], check=True, env=env)
subprocess.run([str(settings_exe)], check=True)

speech_exe=build/('test_speech.exe' if os.name=='nt' else 'test_speech')
subprocess.run(compiler+['-std=c11','-Wall','-Wextra','-Werror','-O2',
    '-I'+str(core/'include'),str(root/'firmware/tests/test_speech.c'),str(core/'speech.c'),'-lm','-o',str(speech_exe)],check=True,env=env)
subprocess.run([str(speech_exe)],check=True)

subprocess.run([sys.executable,str(root/"scripts/test_board_storage.py"),"--firmware",str(root/"firmware"),"--idf-path",a.idf_path]+(["--zig"] if a.zig else []),check=True)

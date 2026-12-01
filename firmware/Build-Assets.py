"""Convert the existing desktop art; generate the compiled fallback from sample JSON."""
import json
from pathlib import Path
from PIL import Image, ImageDraw
root = Path(__file__).resolve().parent
config = (root/'assets/sample_config/phrases.json').read_text(encoding='utf-8-sig')
(root/'components/playlink_core/default_phrases.inc').write_text(
    'static const char default_json[] =\n' + ''.join(json.dumps(line)+'\n' for line in config.splitlines(True)) + ';\n')
sources = sorted(p for p in (root/'assets/desktop-pictures').glob('*.png') if p.stem.startswith(('picture_', 'person_')))
out = ['/* Generated from desktop/Pictures.ps1. Do not edit by hand. */', '#include "pictures.h"', '#include <string.h>']
sheet = Image.new('RGB', (8*100, 6*94), '#FFFCF6')
draw = ImageDraw.Draw(sheet)
for i, path in enumerate(sources):
    im = Image.open(path).convert('RGBA')
    raw = im.tobytes('raw', 'BGRA')
    name = path.stem
    out.append(f'static const unsigned char {name}_pixels[] = {{')
    out += [','.join(str(v) for v in raw[j:j+64])+',' for j in range(0,len(raw),64)]
    out.append('};')
    out.append(f'static const lv_image_dsc_t {name} = {{.header={{.magic=LV_IMAGE_HEADER_MAGIC,.cf=LV_COLOR_FORMAT_ARGB8888,.w=64,.h=64,.stride=256}},.data_size={len(raw)},.data={name}_pixels}};')
    x,y=(i%8)*100,(i//8)*94
    sheet.paste(im,(x+18,y),im); draw.text((x+5,y+66),name,fill='#183D43')
out += ['const lv_image_dsc_t *pl_picture(const char *name) {']
out += [f'    if(!strcmp(name,"{p.stem}")) return &{p.stem};' for p in sources]
out += ['    return NULL;', '}']
(root/'main/pictures.c').write_text('\n'.join(out)+'\n')
(root/'main/pictures.h').write_text('#pragma once\n#include "lvgl.h"\nconst lv_image_dsc_t *pl_picture(const char *name);\n')
sheet.save(root/'assets/desktop-pictures/contact-sheet.png')
print(f'Converted {len(sources)} original desktop pictures and fallback catalog.')

#!/usr/bin/env python3
"""Gen-UI 9 (offline nástroj, Pillow): DOČASNÉ placeholdery ilustrací skupin – ořezy z atlasů od Jana (navrhy/atlas-ilustraci).
Zdroj dat = godot-prototyp/nastroje/ilustrace/ilustrace-skupin.csv (sloupce modul;skupina;obrazek;zdroj_obrazku;...).
Zdroj obrazku: 'atlas-4:R:C' = atlas-4, řádek R (0 = M0), sloupec C; 'atlas-6:river' = pevný ořez. Výstup 16:9, 320x180. Finální obrázky se udělají po modulech později."""
import csv, os, sys
from PIL import Image
KOREN = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
ATLAS = os.path.join(KOREN, 'docs/sjednoceni/reporty/gen-ui/navrhy/atlas-ilustraci')
ILU = os.path.join(KOREN, 'godot-prototyp/nastroje/ilustrace')
S = 1536 / 819
def box(zdroj):
    p = zdroj.split(':')
    if p[0] == 'atlas-4' and len(p) == 3:
        r, c = int(p[1]), int(p[2]); x = 228 + 325 * c; y = 80 + 89 * r
        return 'atlas-4.png', (x, y, x + 158, y + 82)
    if zdroj == 'atlas-6:river': return 'atlas-6.png', (1247, 165, 1387, 238)
    raise SystemExit('neznámý zdroj ' + zdroj)
def sestredit169(b):
    x0, y0, x1, y1 = b; w, h = x1 - x0, y1 - y0
    nw = int(h * 16 / 9)
    if nw <= w: x0 += (w - nw) // 2; x1 = x0 + nw
    else: nh = int(w * 9 / 16); y0 += (h - nh) // 2; y1 = y0 + nh
    return (x0, y0, x1, y1)
cache = {}
with open(os.path.join(ILU, 'ilustrace-skupin.csv'), encoding='utf-8') as f:
    for r in csv.DictReader(f, delimiter=';'):
        zdroj = r['zdroj_obrazku']
        if not zdroj.startswith('atlas'): continue
        soubor, b = box(zdroj)
        im = cache.setdefault(soubor, Image.open(os.path.join(ATLAS, soubor)).convert('RGB'))
        out = im.crop(sestredit169(b)).resize((320, 180), Image.LANCZOS)
        cil = os.path.join(KOREN, 'godot-prototyp', r['obrazek'].replace('res://', ''))
        os.makedirs(os.path.dirname(cil), exist_ok=True); out.save(cil); print(r['modul'], r['skupina'], '->', r['obrazek'])

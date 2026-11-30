#!/usr/bin/env python3
"""Debug tileset ze znaků: 16 masek (0–15) + karta 'V' pro spodek. 128×128, RGBA."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

OUT = Path(__file__).resolve().parent / "glyphs"
SIZE = 128
ZNAKY = {
    0: "'",
    1: ">",
    2: "^",
    3: "7",
    4: "<",
    5: "O",
    6: "+",
    7: "T",
    8: "v",
    9: "L",
    10: "|",
    11: "J",
    12: "=",
    13: "U",
    14: "*",
    15: "X",
}
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
# pozadí skoro bílé — odstín směru dodá shader
BG = (236, 230, 214, 255)
INK = (36, 28, 22, 255)
EDGE = (140, 36, 28, 255)  # značka „tady NENÍ soused“
NUM = (60, 50, 42, 255)


def font(size):
    return ImageFont.truetype(FONT, size)


def kresli_masku(maska: int) -> Image.Image:
    im = Image.new("RGBA", (SIZE, SIZE), BG)
    d = ImageDraw.Draw(im)
    # znak uprostřed
    znak = ZNAKY[maska]
    f = font(78)
    bbox = d.textbbox((0, 0), znak, font=f, anchor="lt")
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    # vycentruj podle vizuálního boxu
    x = (SIZE - tw) / 2 - bbox[0]
    y = (SIZE - th) / 2 - bbox[1] + 4
    d.text((x, y), znak, font=f, fill=INK)
    # číslo masky vlevo nahoře
    fn = font(18)
    d.text((6, 3), str(maska), font=fn, fill=NUM)
    # značky hran bez souseda (bit 0 +U vpravo, 1 +V nahoře, 2 −U vlevo, 3 −V dole)
    t = 8
    if (maska & 1) == 0:
        d.rectangle([SIZE - t, 18, SIZE - 1, SIZE - 19], fill=EDGE)
    if (maska & 2) == 0:
        d.rectangle([18, 0, SIZE - 19, t - 1], fill=EDGE)
    if (maska & 4) == 0:
        d.rectangle([0, 18, t - 1, SIZE - 19], fill=EDGE)
    if (maska & 8) == 0:
        d.rectangle([18, SIZE - t, SIZE - 19, SIZE - 1], fill=EDGE)
    # tenký rámeček, ať je dlaždice čitelná i bez značek
    d.rectangle([0, 0, SIZE - 1, SIZE - 1], outline=(80, 70, 60, 180), width=1)
    return im


def kresli_kartu() -> Image.Image:
    im = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # měkký „štít“
    d.rounded_rectangle([16, 8, SIZE - 17, SIZE - 5], radius=16, fill=(236, 230, 214, 230), outline=(80, 70, 60, 220), width=3)
    f = font(78)
    znak = "V"
    bbox = d.textbbox((0, 0), znak, font=f, anchor="lt")
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    x = (SIZE - tw) / 2 - bbox[0]
    y = (SIZE - th) / 2 - bbox[1]
    d.text((x, y), znak, font=f, fill=INK)
    return im


def atlas(imgs):
    n = 4
    a = Image.new("RGBA", (SIZE * n, SIZE * n), (0, 0, 0, 0))
    for i, im in enumerate(imgs):
        a.paste(im, ((i % n) * SIZE, (i // n) * SIZE))
    return a


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    tiles = []
    for m in range(16):
        im = kresli_masku(m)
        im.save(OUT / f"{m:02d}.png")
        tiles.append(im)
        print(f"  {m:02d} '{ZNAKY[m]}'")
    karta = kresli_kartu()
    karta.save(OUT / "16-karta.png")
    atlas(tiles).save(OUT / "atlas-16.png")
    print(f"zapsáno {OUT} (16 + karta + atlas)")


if __name__ == "__main__":
    main()

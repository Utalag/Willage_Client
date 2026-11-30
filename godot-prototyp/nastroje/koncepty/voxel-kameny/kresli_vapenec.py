#!/usr/bin/env python3
"""Bezešvé malované textury vápence (masivní, vrstvený, lavicový). Pillow + numpy, periodický šum."""
from pathlib import Path
import math
import numpy as np
from PIL import Image

N = 1024
BASE = np.array([224, 209, 173], dtype=np.float32)   # #e0d1ad
SVETLA = np.array([236, 228, 210], dtype=np.float32)
STRED = np.array([210, 198, 175], dtype=np.float32)
TMAVA = np.array([168, 155, 132], dtype=np.float32)
SPARA = np.array([120, 110, 95], dtype=np.float32)


def hash_grid(ix, iy, seed):
    v = (ix * 73856093) ^ (iy * 19349663) ^ (seed * 83492791)
    v = np.int64(v)
    v = (v ^ (v >> 13)) * np.int64(1274126177)
    v = v ^ (v >> 16)
    return (v & 0xFFFFFF).astype(np.float32) / 16777216.0


def vnoise(x, y, period, seed):
    """x,y = pixel grids; period in pixels; periodic over N."""
    sx, sy = x / period, y / period
    cells = N / period
    ix, iy = np.floor(sx), np.floor(sy)
    fx, fy = sx - ix, sy - iy
    u = fx * fx * (3 - 2 * fx)
    v = fy * fy * (3 - 2 * fy)

    def g(i, j):
        return hash_grid((i % cells).astype(np.int64), (j % cells).astype(np.int64), seed)

    return (
        g(ix, iy) * (1 - u) * (1 - v)
        + g(ix + 1, iy) * u * (1 - v)
        + g(ix, iy + 1) * (1 - u) * v
        + g(ix + 1, iy + 1) * u * v
    )


def fbm(x, y, period, seed, octaves=4):
    a = np.zeros(x.shape, dtype=np.float32)
    s = 0.0
    t = 1.0
    p = period
    for o in range(octaves):
        a += t * vnoise(x, y, p, seed + o * 17)
        s += t
        t *= 0.5
        p = max(p / 2, 4)
    return a / s


def mix(a, b, t):
    t = t[..., None] if t.ndim == 2 else t
    return a * (1 - t) + b * t


def kresli(rezim: str) -> Image.Image:
    yy, xx = np.mgrid[0:N, 0:N].astype(np.float32)
    n1 = fbm(xx, yy, 180, 11, 5)
    n2 = fbm(xx, yy, 48, 29, 4)
    n3 = fbm(xx, yy, 16, 47, 3)
    grain = (n3 - 0.5) * 0.14
    t = np.clip(n1 * 1.1 - 0.05, 0, 1)
    c = mix(STRED, SVETLA, t)
    c = mix(c, TMAVA, np.clip((n2 - 0.62) * 1.4, 0, 1) * 0.35)
    if rezim == "vrstveny":
        vlny = vnoise(xx, yy, 220, 7) * 28
        p = ((yy + vlny) / N) * 7.0
        pruh = (0.5 + 0.5 * np.sin(p * 2 * math.pi)) ** 1.35
        c = mix(c, TMAVA, 0.28 * (1 - pruh))
        c = mix(c, SVETLA, 0.16 * pruh)
        f = np.mod(p, 1.0)
        spara = 1.0 - np.clip(np.abs(f - 0.5) * 18, 0, 1)
        spara = np.maximum(spara, 1.0 - np.clip(np.minimum(f, 1 - f) * 22, 0, 1))
        c = mix(c, SPARA, 0.45 * np.clip(spara, 0, 1))
    elif rezim == "lavicovy":
        vlny = vnoise(xx, yy, 320, 13) * 18
        p = ((yy + vlny) / N) * 3.0
        f = np.mod(p, 1.0)
        loze = 0.5 + 0.5 * np.sin(p * 2 * math.pi)
        c = mix(c, STRED, np.full_like(n1, 0.15))
        c = mix(c, SVETLA, 0.22 * loze)
        spara = 1.0 - np.clip(np.minimum(f, 1 - f) * 10, 0, 1)
        c = mix(c, SPARA, 0.55 * spara)
        c = mix(c, TMAVA, 0.12 * (1 - loze))
    else:
        c = mix(c, BASE, np.full_like(n1, 0.25))
        flek = np.clip((n1 - 0.55) * 2.2, 0, 1)
        c = mix(c, SVETLA, 0.18 * flek)
    g = 1 + grain
    c = c * np.stack([g, 1 + grain * 0.9, 1 + grain * 0.7], axis=-1)
    c = c + (n3 - 0.5)[..., None] * np.array([8, 7, 5], dtype=np.float32)
    img = np.clip(c, 0, 255).astype(np.uint8)
    return Image.fromarray(img, "RGB")


def seam(im: Image.Image):
    a = np.asarray(im, dtype=np.int16)
    return float(np.abs(a[:, 0] - a[:, -1]).mean()), float(np.abs(a[0] - a[-1]).mean())


def main():
    out = Path(__file__).parent
    for r, jmeno in (("masivni", "vapenec-masivni.png"), ("vrstveny", "vapenec-vrstveny.png"), ("lavicovy", "vapenec-lavicovy.png")):
        im = kresli(r)
        cesta = out / jmeno
        im.save(cesta, "PNG", optimize=True)
        lr, tb = seam(im)
        print(jmeno, cesta.stat().st_size, "L-R", round(lr, 3), "T-B", round(tb, 3))


if __name__ == "__main__":
    main()

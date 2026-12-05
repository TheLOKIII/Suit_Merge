"""Docs 102 (03/12/2026): ve lai mat bang phu la (2 lop x 3 theme) va icon muc tieu Bang / Da cho Thuy Mac / Neon.

Chay:  python Tools/art/gen_ice_goal.py
- Mat bang: tam kinh bang phu ca la (dang theo CardFace_T1 cua theme), canh day sang, vet bong, vet nut;
  lop 2 day hon, them nut + tuyet o goc. Anh 336x352: 336x336 tren = la, 16 px duoi = phan tran (khop CardView BackBottomBleed 0.05).
- Icon muc tieu: lay khoi bang / hon da Velvet, to lai bang ban do do sang -> bang mau theme (128x128).
Ghi de dung ten file cu (giu GUID .meta). Anh cu da chep o SuitMerge_KhoArt/ArtV4/Archive/BangGoal_03-12/.
"""
import math
import os
import random

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

IMG = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "_Game", "ArtV4", "Images")
W, CARD, H = 336, 336, 352
SS = 2  # ve gap doi roi thu nho cho min

THEMES = {
    # ice: mau than bang, deep: mau day (duoi), rim: canh sang, line: vien ngoai, crack: vet nut
    "Velvet": dict(face="Velvet/Card/CardFace_T1.png", out=("Velvet/Blocker/BlockerIce1.png", "Velvet/Blocker/BlockerIce2.png"),
                   ice=(120, 225, 255), deep=(150, 130, 255), rim=(205, 248, 255), line=(70, 40, 125), crack=(235, 250, 255)),
    "Ink": dict(face="Ink/CardFace_T1.png", out=("InkIce1Readable.png", "InkIce2Readable.png"),
                ice=(140, 215, 210), deep=(95, 170, 175), rim=(225, 250, 244), line=(72, 52, 40), crack=(240, 252, 248)),
    "Neon": dict(face="Neon/CardFace_T1.png", out=("NeonIce1Readable.png", "NeonIce2Readable.png"),
                 ice=(80, 200, 255), deep=(90, 110, 255), rim=(185, 242, 255), line=(18, 28, 92), crack=(225, 248, 255)),
}


def arr(img):
    return np.asarray(img, dtype=np.float32) / 255.0


def card_mask(face_path, size):
    a = Image.open(os.path.join(IMG, face_path)).convert("RGBA").getchannel("A").resize((size, size), Image.LANCZOS)
    return a.point(lambda v: 255 if v > 128 else 0)


def shrink(mask, px):
    """Co mat na px diem anh (dem 0 quanh mep de canh anh cung bi co)."""
    if px <= 0:
        return mask
    w, h = mask.size
    pad = Image.new("L", (w + 2 * px + 2, h + 2 * px + 2), 0)
    pad.paste(mask, (px + 1, px + 1))
    for _ in range(px):  # MinFilter 3x3 lap lai: tranh kernel qua lon
        pad = pad.filter(ImageFilter.MinFilter(3))
    return pad.crop((px + 1, px + 1, px + 1 + w, px + 1 + h))


def ice_layer(t, layer):
    s = CARD * SS
    m = card_mask(t["face"], s)
    m = shrink(m, 2 * SS)
    M = arr(m)
    # khoang cach toi canh (xap xi): lam mo mat na
    padm = Image.new("L", (s + 80, s + 80), 0)
    padm.paste(m, (40, 40))
    edge = 1.0 - arr(padm.filter(ImageFilter.GaussianBlur(18 * SS)).crop((40, 40, 40 + s, 40 + s)))
    edge = np.clip(edge * 2.2, 0, 1) * M  # 0 giua la -> 1 sat canh
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32) / s

    ice, deep = np.array(t["ice"], np.float32) / 255, np.array(t["deep"], np.float32) / 255
    k = np.clip(yy * 0.9 + xx * 0.2, 0, 1)[..., None]
    rgb = ice * (1 - k * 0.55) + deep * (k * 0.55)
    rgb = rgb + (1 - rgb) * np.clip(0.35 - yy, 0, 1)[..., None]  # tren sang hon

    base = 0.36 if layer == 1 else 0.50
    edge_a = 0.70 if layer == 1 else 0.85
    a = (base + (edge_a - base) * edge) * M

    out = np.dstack([rgb, a])
    img = Image.fromarray((np.clip(out, 0, 1) * 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(img)

    # vet bong cheo (cat theo mat na)
    shine = Image.new("L", (s, s), 0)
    sd = ImageDraw.Draw(shine)
    for off, wdt, al in ((0.10, 0.11, 185), (0.28, 0.05, 150)):
        x0 = off * s
        sd.polygon([(x0, 0), (x0 + wdt * s, 0), (x0 + wdt * s - 0.55 * s, 0.55 * s), (x0 - 0.55 * s, 0.55 * s)], fill=al)
    shine = shine.filter(ImageFilter.GaussianBlur(3 * SS))
    shine = Image.fromarray((arr(shine) * M * np.clip(1.2 - yy * 1.6, 0, 1) * 255).astype(np.uint8))
    img.alpha_composite(Image.merge("RGBA", (Image.new("L", (s, s), 255),) * 3 + (shine,)))

    # vet nut: duong sang + bong toi canh
    rnd = random.Random(7 + layer)
    cracks = [((0.97, 0.03), 5), ((0.04, 0.96), 4)]
    if layer == 2:
        cracks += [((0.97, 0.62), 4), ((0.30, 0.02), 3), ((0.03, 0.30), 3)]
    crack_img = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    cd = ImageDraw.Draw(crack_img)
    line = tuple(t["line"]); crack = tuple(t["crack"])
    for (cx, cy), n in cracks:
        for i in range(n):
            ang = math.atan2(0.5 - cy, 0.5 - cx) + (i - (n - 1) / 2) * 0.42 + rnd.uniform(-0.12, 0.12)
            pts = [(cx * s, cy * s)]
            length = rnd.uniform(0.14, 0.24 if layer == 1 else 0.30) * s
            for _ in range(3):
                ang += rnd.uniform(-0.35, 0.35)
                step = length / 3
                pts.append((pts[-1][0] + math.cos(ang) * step, pts[-1][1] + math.sin(ang) * step))
            cd.line([(x + 2 * SS, y + 2 * SS) for x, y in pts], fill=line + (120,), width=6 * SS, joint="curve")
            cd.line(pts, fill=crack + (250,), width=5 * SS, joint="curve")
    ca = np.asarray(crack_img).copy()
    ca[..., 3] = (ca[..., 3] * M).astype(np.uint8)
    img.alpha_composite(Image.fromarray(ca, "RGBA"))

    # canh: vien ngoai dam + bang sang day
    rim_w = (14 if layer == 1 else 19) * SS
    outer = m
    inner = shrink(m, rim_w)
    band = arr(outer) - arr(inner)
    rim_rgb = np.array(t["rim"], np.float32) / 255
    rim_col = rim_rgb * (1 - 0.35 * yy[..., None]) + ice * 0.35 * yy[..., None]
    rim = np.dstack([rim_col, band * 0.92])
    img.alpha_composite(Image.fromarray((np.clip(rim, 0, 1) * 255).astype(np.uint8), "RGBA"))
    lo = arr(outer) - arr(shrink(m, 4 * SS))
    li = arr(inner) - arr(shrink(inner, 2 * SS))
    ln = np.array(line, np.float32) / 255
    for band_a, al in ((lo, 0.95), (li, 0.45)):
        img.alpha_composite(Image.fromarray((np.dstack([np.broadcast_to(ln, (s, s, 3)), band_a * al]) * 255).astype(np.uint8), "RGBA"))

    # lop 2: tuyet dong o 2 goc tren + goc duoi phai
    if layer == 2:
        snow = Image.new("L", (s, s), 0)
        nd = ImageDraw.Draw(snow)
        for (cx, cy, r) in ((0.10, 0.06, 0.11), (0.22, 0.03, 0.08), (0.90, 0.05, 0.10), (0.80, 0.02, 0.07), (0.92, 0.95, 0.09)):
            nd.ellipse([(cx - r) * s, (cy - r * 0.6) * s, (cx + r) * s, (cy + r * 0.6) * s], fill=255)
        snow = snow.filter(ImageFilter.GaussianBlur(1.5 * SS))
        sn = arr(snow) * M
        white = np.dstack([np.full((s, s), 250), np.full((s, s), 253), np.full((s, s), 255), sn * 245])
        img.alpha_composite(Image.fromarray(white.astype(np.uint8), "RGBA"))
        # vien snow mong
        img.alpha_composite(Image.fromarray(np.dstack([np.broadcast_to(np.array(t["deep"], np.uint8), (s, s, 3)),
                                                       ((arr(snow) - arr(shrink(snow, 2 * SS))) * M * 110)]).astype(np.uint8), "RGBA"))

    img = img.resize((W, CARD), Image.LANCZOS)
    full = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    full.paste(img, (0, 0))
    return full


def ramp(stops):
    """stops: [(luma 0..1, (r,g,b))] -> bang 256 mau."""
    lut = np.zeros((256, 3), np.float32)
    for i in range(256):
        v = i / 255
        for (a, ca), (b, cb) in zip(stops, stops[1:]):
            if a <= v <= b:
                f = (v - a) / (b - a) if b > a else 0
                lut[i] = np.array(ca) * (1 - f) + np.array(cb) * f
                break
        else:
            lut[i] = stops[-1][1] if v > stops[-1][0] else stops[0][1]
    return lut


GOAL = {
    "Ink": {
        "Ice": ramp([(0.0, (60, 42, 32)), (0.22, (72, 52, 40)), (0.45, (92, 160, 160)), (0.70, (150, 215, 205)), (0.88, (215, 245, 236)), (1.0, (255, 255, 250))]),
        "Stone": ramp([(0.0, (55, 40, 30)), (0.18, (72, 52, 40)), (0.35, (110, 96, 84)), (0.55, (150, 138, 122)), (0.80, (200, 190, 172)), (1.0, (245, 240, 228))]),
    },
    "Neon": {
        "Ice": ramp([(0.0, (12, 18, 70)), (0.22, (18, 28, 92)), (0.45, (60, 120, 255)), (0.70, (80, 205, 255)), (0.88, (185, 242, 255)), (1.0, (255, 255, 255))]),
        "Stone": ramp([(0.0, (12, 18, 70)), (0.18, (18, 28, 92)), (0.35, (60, 72, 140)), (0.55, (95, 112, 190)), (0.80, (150, 170, 235)), (1.0, (225, 235, 255))]),
    },
}


def recolor(src, lut):
    im = Image.open(os.path.join(IMG, src)).convert("RGBA")
    a = np.asarray(im, np.float32)
    luma = (0.299 * a[..., 0] + 0.587 * a[..., 1] + 0.114 * a[..., 2])
    lo, hi = np.percentile(luma[a[..., 3] > 128], [2, 99.5])
    l = np.clip((luma - lo) / max(hi - lo, 1) * 255, 0, 255).astype(np.uint8)
    rgb = lut[l]
    out = np.dstack([rgb, a[..., 3]]).astype(np.uint8)
    return Image.fromarray(out, "RGBA").resize((128, 128), Image.LANCZOS)


def main():
    for name, t in THEMES.items():
        for layer, path in ((1, t["out"][0]), (2, t["out"][1])):
            ice_layer(t, layer).save(os.path.join(IMG, path))
            print("bang", name, layer, path)
    for theme, maps in GOAL.items():
        for kind, lut in maps.items():
            src = "Velvet/Goal/GoalIcon_%s.png" % kind
            dst = "%s/Goal%s.png" % (theme, kind)
            recolor(src, lut).save(os.path.join(IMG, dst))
            print("muc tieu", dst)


if __name__ == "__main__":
    main()

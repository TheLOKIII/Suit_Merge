"""Docs 124 (06/12, bạn chốt): ảnh báo màn KHÓ / RẤT KHÓ cho 3 theme.

1. Nút RẤT KHÓ: tô lại nút đỏ ButtonDanger_Normal / _Pressed của từng theme sang tím (giữ sáng tối, viền, bóng)
   → <Theme>/Button/ButtonVeryHard_Normal.png / _Pressed.png. Màn KHÓ dùng luôn nút đỏ Danger có sẵn.
2. Icon đầu lâu tròn dễ thương 96×96 → <Theme>/UI/UIIconSkull.png (Velvet trắng viền tím đậm, Thủy Mặc kem viền nâu mực,
   Neon trắng viền xanh băng phát sáng).
Ảnh mới cùng tên ở 3 theme → AppSkin (K3b) tự ghép Velvet ↔ theme. File .meta chép từ ảnh gốc (giữ 9-slice), đổi guid.
Docs 126: dải sọc đỏ / tím lặp ngang, viền dải, vòm, đầu lâu to + con ngươi, viền màn hình, ô huy hiệu Home (main_fx).
Chạy: python Tools/art/gen_hard_level.py [--fx]  (từ thư mục gốc project; --fx = chỉ vẽ ảnh Docs 126)
"""
import colorsys
import os
import re
import uuid

from PIL import Image, ImageDraw, ImageFilter

IMG = "Assets/_Game/ArtV4/Images/"
# theme: (hue tím 0..360, hệ số sáng, màu đầu lâu, màu viền, màu ánh ngoài hoặc None)
THEMES = {
    "Velvet": (278, 0.92, (255, 252, 246), (59, 15, 92), None),
    "Ink": (292, 0.80, (246, 234, 206), (58, 36, 20), None),
    "Neon": (268, 0.95, (250, 252, 255), (24, 18, 72), (51, 230, 255)),
}
SS = 4


def meta_copy(src_png, dst_png, border=None):
    """Chép .meta của ảnh gốc (giữ kiểu Sprite / 9-slice / nén) cho ảnh mới, đổi guid. border=None → giữ border gốc."""
    text = open(src_png + ".meta", encoding="utf-8").read()
    text = re.sub(r"guid: [0-9a-f]{32}", "guid: " + uuid.uuid4().hex, text, count=1)
    if border is not None:
        text = re.sub(r"spriteBorder: \{[^}]*\}", "spriteBorder: {x: %d, y: %d, z: %d, w: %d}" % border, text)
    dst_meta = dst_png + ".meta"
    if os.path.exists(dst_meta):  # chạy lại → giữ guid cũ để không mất tham chiếu
        old = re.search(r"guid: ([0-9a-f]{32})", open(dst_meta, encoding="utf-8").read())
        if old:
            text = re.sub(r"guid: [0-9a-f]{32}", "guid: " + old.group(1), text, count=1)
    open(dst_meta, "w", encoding="utf-8", newline="\n").write(text)


def recolor(src, dst, hue, light):
    im = Image.open(src).convert("RGBA")
    px = im.load()
    w, h = im.size
    th = hue / 360.0
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            hh, s, v = colorsys.rgb_to_hsv(r / 255.0, g / 255.0, b / 255.0)
            if s < 0.08:  # điểm sáng trắng giữ nguyên
                continue
            nr, ng, nb = colorsys.hsv_to_rgb(th, min(1.0, s * 1.05), v * light)
            px[x, y] = (int(nr * 255 + 0.5), int(ng * 255 + 0.5), int(nb * 255 + 0.5), a)
    im.save(dst)


def skull(dst, fill, line, glow):
    n = 96 * SS
    im = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    lw = 7 * SS

    def shape(draw, col, grow):
        g = grow
        # sọ tròn + hàm
        draw.ellipse((14 * SS - g, 8 * SS - g, 82 * SS + g, 70 * SS + g), fill=col)
        draw.rounded_rectangle((28 * SS - g, 50 * SS - g, 68 * SS + g, 86 * SS + g), radius=10 * SS + g, fill=col)

    shape(d, line, lw)
    shape(d, fill, 0)
    # mắt to tròn + chấm sáng (dễ thương), mũi tim ngược, răng
    for cx in (34, 62):
        d.ellipse(((cx - 11) * SS, 32 * SS, (cx + 11) * SS, 56 * SS), fill=line)
        d.ellipse(((cx - 5) * SS, 36 * SS, (cx - 0) * SS, 41 * SS), fill=(255, 255, 255, 255))
    d.polygon([(48 * SS, 58 * SS), (43 * SS, 66 * SS), (53 * SS, 66 * SS)], fill=line)
    for tx in (39, 48, 57):
        d.line(((tx * SS, 72 * SS), (tx * SS, 84 * SS)), fill=line, width=3 * SS)
    out = im.resize((96, 96), Image.LANCZOS)
    if glow is not None:
        a = out.split()[3].filter(ImageFilter.GaussianBlur(4))
        halo = Image.new("RGBA", out.size, glow + (0,))
        halo.putalpha(a.point(lambda v: int(v * 0.9)))
        base = Image.new("RGBA", out.size, (0, 0, 0, 0))
        base.alpha_composite(halo)
        base.alpha_composite(out)
        out = base
    out.save(dst)


def main():
    for theme, (hue, light, fill, line, glow) in THEMES.items():
        bdir = IMG + theme + "/Button/"
        for state in ("Normal", "Pressed"):
            src = bdir + "ButtonDanger_" + state + ".png"
            dst = bdir + "ButtonVeryHard_" + state + ".png"
            recolor(src, dst, hue, light)
            meta_copy(src, dst)
            print("  +", dst)
        udir = IMG + theme + "/UI/"
        dst = udir + "UIIconSkull.png"
        skull(dst, fill, line, glow)
        meta_copy(udir + "UIIconBadge.png", dst, border=(0, 0, 0, 0))
        print("  +", dst)


# ---------------------------------------------------------------- Docs 126: hiệu ứng vào màn + huy hiệu Home
# theme: sọc đỏ (sáng, thẫm), sọc tím (sáng, thẫm), viền (màu chính, màu viền ngoài), đầu lâu (ruột, viền), ánh Neon
FX = {
    "Velvet": dict(red=((232, 52, 72), (168, 24, 48)), purple=((156, 70, 228), (98, 34, 168)),
                   edge=((255, 204, 74), (59, 15, 92)), skull=((255, 252, 246), (59, 15, 92)), glow=None),
    "Ink": dict(red=((196, 62, 46), (134, 34, 26)), purple=((132, 70, 150), (84, 38, 100)),
                edge=((246, 234, 206), (58, 36, 20)), skull=((246, 234, 206), (58, 36, 20)), glow=None),
    "Neon": dict(red=((255, 58, 118), (150, 12, 74)), purple=((176, 86, 255), (82, 22, 176)),
                 edge=((51, 230, 255), (24, 18, 72)), skull=((250, 252, 255), (24, 18, 72)), glow=(51, 230, 255)),
}
STRIPE_W, STRIPE_H, PERIOD = 256, 300, 128  # PPU 200 → ô 128×150 đơn vị UI, sọc 64


def shade(c, k):
    return tuple(max(0, min(255, int(v * k))) for v in c)


def stripes(dst, light, dark):
    """Ô sọc chéo lặp ngang (chiều rộng là bội của chu kỳ) + sáng phía trên, tối phía dưới."""
    n = 4
    im = Image.new("RGBA", (STRIPE_W, STRIPE_H))
    px = im.load()
    for y in range(STRIPE_H):
        v = y / (STRIPE_H - 1)
        k = 1.18 - 0.36 * v if v > 0.12 else 1.32  # dải bóng sáng mỏng trên cùng
        for x in range(STRIPE_W):
            cov = 0
            for sy in range(n):
                for sx in range(n):
                    if ((x + sx / n) + (y + sy / n)) % PERIOD < PERIOD / 2:
                        cov += 1
            f = cov / (n * n)
            c = tuple(light[i] * f + dark[i] * (1 - f) for i in range(3))
            px[x, y] = shade(c, k) + (255,)
    im.save(dst)


def edge(dst, main, outline, glow):
    """Viền trên / dưới dải: đường viền tối – vạch sáng – viền tối (kéo giãn ngang)."""
    w, h = 64, 28
    im = Image.new("RGBA", (w, h), outline + (255,))
    d = ImageDraw.Draw(im)
    d.rectangle((0, 6, w, 21), fill=main + (255,))
    d.rectangle((0, 7, w, 10), fill=shade(main, 1.0)[:3] + (255,))
    d.rectangle((0, 7, w, 8), fill=tuple(min(255, c + 60) for c in main) + (255,))
    d.rectangle((0, 18, w, 21), fill=shade(main, 0.72) + (255,))
    if glow is not None:
        d.rectangle((0, 0, w, 1), fill=glow + (120,))
        d.rectangle((0, h - 2, w, h), fill=glow + (120,))
    im.save(dst)


def dome(dst, light, dark, main, outline, glow):
    """Vòm nửa tròn nhô trên dải (đáy phẳng, bị dải che), ruột tối có quầng sáng giữa."""
    W, H = 300, 170
    S = 3
    im = Image.new("RGBA", (W * S, H * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy, r = W * S / 2, H * S, (W / 2 - 4) * S
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=outline + (255,))
    r2 = r - 7 * S
    d.ellipse((cx - r2, cy - r2, cx + r2, cy + r2), fill=main + (255,))
    r3 = r2 - 12 * S
    d.ellipse((cx - r3, cy - r3, cx + r3, cy + r3), fill=outline + (255,))
    r4 = r3 - 4 * S
    d.ellipse((cx - r4, cy - r4, cx + r4, cy + r4), fill=shade(dark, 0.55) + (255,))
    im = im.resize((W, H), Image.LANCZOS)
    # quầng sáng giữa ruột
    halo = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    hd = ImageDraw.Draw(halo)
    hd.ellipse((W / 2 - 90, H - 120, W / 2 + 90, H + 60), fill=light + (150,))
    halo = halo.filter(ImageFilter.GaussianBlur(28))
    inner = Image.new("L", (W * S, H * S), 0)
    ImageDraw.Draw(inner).ellipse((cx - r4, cy - r4, cx + r4, cy + r4), fill=255)
    inner = inner.resize((W, H), Image.LANCZOS)
    halo.putalpha(Image.fromarray(__import__("numpy").minimum(__import__("numpy").array(halo.split()[3]), __import__("numpy").array(inner))))
    im.alpha_composite(halo)
    if glow is not None:
        a = im.split()[3].filter(ImageFilter.GaussianBlur(6))
        g = Image.new("RGBA", im.size, glow + (0,))
        g.putalpha(a.point(lambda v: int(v * 0.7)))
        base = Image.new("RGBA", im.size, (0, 0, 0, 0))
        base.alpha_composite(g)
        base.alpha_composite(im)
        im = base
    im.save(dst)


def big_skull(dst, fill, line, glow):
    """Đầu lâu to 256: hốc mắt trống (con ngươi là ảnh riêng để đảo), má hồng, răng; có bóng dưới cằm."""
    N = 256
    S = 3
    n = N * S
    im = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    u = n / 96.0

    def shape(col, g):
        d.ellipse((10 * u - g, 6 * u - g, 86 * u + g, 72 * u + g), fill=col)
        d.rounded_rectangle((26 * u - g, 50 * u - g, 70 * u + g, 90 * u + g), radius=11 * u + g, fill=col)

    shape(line + (255,), 4.2 * u)
    shape(fill + (255,), 0)
    # bóng dưới (tối nhẹ phía dưới sọ)
    sh = shade(fill, 0.86)
    d.chord((10 * u, 6 * u, 86 * u, 72 * u), 20, 160, fill=sh + (255,))
    d.ellipse((14 * u, 8 * u, 82 * u, 64 * u), fill=fill + (255,))
    # bóng sáng trên trán
    d.ellipse((28 * u, 13 * u, 46 * u, 22 * u), fill=(255, 255, 255, 200))
    # hốc mắt to
    for ex in (33, 63):
        d.ellipse(((ex - 13) * u, 30 * u, (ex + 13) * u, 58 * u), fill=line + (255,))
    # má hồng
    for ex in (20, 76):
        d.ellipse(((ex - 6) * u, 55 * u, (ex + 6) * u, 61 * u), fill=(255, 120, 140, 150))
    # mũi tim ngược + răng
    d.polygon([(48 * u, 58 * u), (43.5 * u, 66 * u), (52.5 * u, 66 * u)], fill=line + (255,))
    d.rounded_rectangle((32 * u, 72 * u, 64 * u, 86 * u), radius=4 * u, fill=line + (255,))
    for tx in (36, 44, 52, 60):
        d.rounded_rectangle(((tx - 3.2) * u, 72.5 * u, (tx + 3.2) * u, 80 * u), radius=1.5 * u, fill=fill + (255,))
    out = im.resize((N, N), Image.LANCZOS)
    if glow is not None:
        a = out.split()[3].filter(ImageFilter.GaussianBlur(9))
        g = Image.new("RGBA", out.size, glow + (0,))
        g.putalpha(a.point(lambda v: int(v * 0.85)))
        base = Image.new("RGBA", out.size, (0, 0, 0, 0))
        base.alpha_composite(g)
        base.alpha_composite(out)
        out = base
    out.save(dst)


def pupil(dst, glow):
    """Con ngươi trắng (tô màu lúc chạy) + chấm sáng."""
    N, S = 48, 4
    im = Image.new("RGBA", (N * S, N * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse((6 * S, 6 * S, 42 * S, 42 * S), fill=(255, 255, 255, 255))
    im = im.resize((N, N), Image.LANCZOS)
    a = im.split()[3].filter(ImageFilter.GaussianBlur(3))
    g = Image.new("RGBA", im.size, (glow or (255, 255, 255)) + (0,))
    g.putalpha(a.point(lambda v: int(v * 0.6)))
    base = Image.new("RGBA", im.size, (0, 0, 0, 0))
    base.alpha_composite(g)
    base.alpha_composite(im)
    base.save(dst)


def vignette(dst):
    """Viền màn hình (trắng, tô đỏ / tím lúc chạy): giữa trong suốt, mép đậm."""
    import numpy as np
    N = 256
    y, x = np.mgrid[0:N, 0:N] / (N - 1) * 2 - 1
    r = np.maximum(np.abs(x) ** 3 + np.abs(y) ** 3, 0) ** (1 / 3)
    a = np.clip((r - 0.62) / 0.38, 0, 1) ** 1.6
    arr = np.zeros((N, N, 4), np.uint8)
    arr[..., :3] = 255
    arr[..., 3] = (a * 255).astype(np.uint8)
    Image.fromarray(arr, "RGBA").save(dst)


def hard_badge(src, dst):
    """Ô huy hiệu ×2 / ×3 trên nút CHƠI = nút VÔ TẬN bỏ ký hiệu ∞ (khung vàng, ruột tím giữ nguyên); coin + chữ do Unity đặt."""
    im = Image.open(src).convert("RGBA")
    px = im.load()
    for y in range(66, 160):  # ruột tím x 38..172 (tâm nút 105); ∞ nằm trong x 44..168
        ref = px[40, y]
        for x in range(41, 170):
            px[x, y] = ref
    im.save(dst)


def main_fx():
    for theme, c in FX.items():
        udir = IMG + theme + "/UI/"
        badge_meta = udir + "UIIconBadge.png"
        for key, name in (("red", "Red"), ("purple", "Purple")):
            light, dark = c[key]
            p = udir + "HardBandStripe" + name + ".png"
            stripes(p, light, dark)
            meta_copy(badge_meta, p, border=(0, 0, 0, 0))
            p = udir + "HardDome" + name + ".png"
            dome(p, light, dark, c["edge"][0], c["edge"][1], c["glow"])
            meta_copy(badge_meta, p, border=(0, 0, 0, 0))
            print("  +", theme, name)
        p = udir + "HardBandEdge.png"
        edge(p, c["edge"][0], c["edge"][1], c["glow"])
        meta_copy(badge_meta, p, border=(0, 0, 0, 0))
        p = udir + "HardSkullBig.png"
        big_skull(p, c["skull"][0], c["skull"][1], c["glow"])
        meta_copy(badge_meta, p, border=(0, 0, 0, 0))
        p = udir + "HardSkullPupil.png"
        pupil(p, c["glow"])
        meta_copy(badge_meta, p, border=(0, 0, 0, 0))
        p = udir + "HardVignette.png"
        vignette(p)
        meta_copy(badge_meta, p, border=(0, 0, 0, 0))
        hdir = IMG + theme + "/Home/"
        src = hdir + "HomeEndlessButton_Normal.png"
        p = hdir + "HomeHardBadge.png"
        hard_badge(src, p)
        meta_copy(src, p)
        print("  +", theme, "skull / edge / vignette / badge")


if __name__ == "__main__":
    import sys
    if "--fx" not in sys.argv:
        main()
    main_fx()

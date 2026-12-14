"""Vẽ bộ ảnh Đá (blocker) dạng ô vuông bo góc, cùng khuôn với ảnh Lá úp / Băng (336x352, mặt 336x336,
đáy trong suốt 16px để khớp khung CardView 'Back'). 3 theme x 3 mức máu.

  python Tools/art/stone_tiles.py preview <out.png>   # chỉ xuất ảnh xem trước
  python Tools/art/stone_tiles.py write               # (HP3 = hình HP2) ghi đè Art/Images/<Theme>/Blocker/<Theme>StoneV2_HP{1,2,3}.png
"""
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SS = 4                      # vẽ to gấp 4 rồi thu nhỏ để khử răng cưa
W, H = 336, 352             # khung giống BlockerIce / BackWarm
FACE = 336                  # mặt đá cao 336 (đáy 16px trong suốt)
THICK = 22                  # độ dày "khối" ở đáy mặt
RADIUS = 46

THEMES = {
    "Velvet": dict(outline=(34, 18, 52), side=(62, 46, 88), top=(138, 124, 168), body=(106, 92, 140),
                   low=(80, 66, 114), facet_hi=(160, 148, 190), facet_lo=(82, 68, 116),
                   crack=(255, 200, 70), crack_edge=(60, 30, 20), glint=(240, 236, 255), neon=None),
    "Ink":    dict(outline=(20, 26, 23), side=(44, 54, 50), top=(132, 146, 136), body=(98, 114, 106),
                   low=(74, 88, 82), facet_hi=(150, 162, 152), facet_lo=(70, 84, 78),
                   crack=(214, 58, 52), crack_edge=(30, 14, 12), glint=(236, 242, 236), neon=None),
    "Neon":   dict(outline=(6, 9, 28), side=(16, 22, 56), top=(58, 76, 140), body=(36, 50, 102),
                   low=(26, 36, 80), facet_hi=(68, 88, 156), facet_lo=(24, 34, 76),
                   crack=(120, 240, 255), crack_edge=(8, 20, 50), glint=(200, 240, 255), neon=(70, 220, 255)),
}


def s(v):
    return int(round(v * SS))


def rr(draw, box, r, fill):
    draw.rounded_rectangle([s(box[0]), s(box[1]), s(box[2]) - 1, s(box[3]) - 1], radius=s(r), fill=fill)


def lerp(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def face_mask():
    m = Image.new("L", (s(W), s(H)), 0)
    rr(ImageDraw.Draw(m), (0, 0, W, FACE), RADIUS, 255)
    return m


def top_mask(inset=7):
    m = Image.new("L", (s(W), s(H)), 0)
    rr(ImageDraw.Draw(m), (inset, inset, W - inset, FACE - THICK), RADIUS - inset, 255)
    return m


def crack_paths(hp, rng=None):
    """Đường nứt vẽ tay (toạ độ thật trên mặt 336). hp 3: 1 vết nhỏ; 2: 1 vết dọc + 2 nhánh; 1: nứt chia khối + mẻ góc."""
    if hp >= 3:
        return [[(198, 8), (190, 30), (202, 50), (194, 70)]]
    if hp == 2:
        return [[(186, 8), (178, 40), (194, 74), (180, 110), (192, 144), (178, 182)],
                [(194, 74), (226, 88), (252, 82)],
                [(180, 110), (148, 124), (126, 118)],
                [(8, 214), (34, 208), (52, 222)]]
    return [[(180, 8), (170, 44), (188, 82), (166, 122), (182, 160), (160, 204), (172, 246), (162, 306)],
            [(188, 82), (232, 98), (270, 90), (328, 104)],
            [(166, 122), (120, 138), (82, 128), (8, 144)],
            [(182, 160), (220, 194), (248, 240), (290, 262)],
            [(160, 204), (114, 226), (92, 270)]]


def make(theme, hp):
    c = THEMES[theme]
    rng = random.Random(hash((theme, "facets")) & 0xFFFF)
    img = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    # 1) khối: viền tối + thành bên (độ dày ở đáy)
    rr(d, (0, 0, W, FACE), RADIUS, c["outline"] + (255,))
    rr(d, (6, 6, W - 6, FACE - 6), RADIUS - 6, c["side"] + (255,))

    # 2) mặt trên: gradient dọc
    tm = top_mask(7)
    grad = Image.new("RGBA", (s(W), s(H)))
    gd = ImageDraw.Draw(grad)
    for y in range(s(H)):
        t = min(1.0, max(0.0, y / s(FACE - THICK)))
        col = lerp(c["top"], c["body"], min(1, t * 1.6)) if t < 0.6 else lerp(c["body"], c["low"], (t - 0.6) / 0.4)
        gd.line([(0, y), (s(W), y)], fill=col + (255,))
    img.paste(grad, (0, 0), tm)

    # 3) vân đá: vài mảng đa giác sáng / tối (cố định theo theme), cắt theo mặt trên
    tex = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
    td = ImageDraw.Draw(tex)
    for i in range(7):
        cx, cy = rng.uniform(40, W - 40), rng.uniform(40, FACE - THICK - 40)
        rx, ry = rng.uniform(22, 46), rng.uniform(12, 26)
        a0 = rng.uniform(0, math.pi)
        pts = []
        for k in range(6):
            a = a0 + k * math.pi / 3 + rng.uniform(-0.25, 0.25)
            pts.append((s(cx + math.cos(a) * rx * rng.uniform(0.8, 1.1)), s(cy + math.sin(a) * ry * rng.uniform(0.8, 1.1))))
        col = c["facet_hi"] if i % 2 == 0 else c["facet_lo"]
        td.polygon(pts, fill=col + (110,))
    for _ in range(40):  # chấm lấm tấm
        x, y = rng.uniform(20, W - 20), rng.uniform(20, FACE - THICK - 20)
        r = rng.uniform(1.2, 2.6)
        td.ellipse([s(x - r), s(y - r), s(x + r), s(y + r)], fill=(c["facet_lo"] if rng.random() < 0.6 else c["facet_hi"]) + (150,))
    raw_tex = tex.copy()
    tex.putalpha(ImageChops.multiply(tex.getchannel("A"), tm))
    img.alpha_composite(tex)
    tex = raw_tex

    # 4) vát cạnh: viền sáng trên-trái, tối dưới-phải trong mặt trên
    bevel = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
    bd = ImageDraw.Draw(bevel)
    bd.rounded_rectangle([s(11), s(11), s(W - 11), s(FACE - THICK - 4)], radius=s(RADIUS - 11),
                         outline=c["facet_hi"] + (200,), width=s(4))
    shade = Image.new("L", (s(W), s(H)), 0)
    sd = ImageDraw.Draw(shade)
    sd.rounded_rectangle([s(15), s(15), s(W - 7), s(FACE - THICK)], radius=s(RADIUS - 9), outline=255, width=s(6))
    shade = ImageChops.multiply(shade, top_mask(7))
    bevel.alpha_composite(Image.merge("RGBA", (*Image.new("RGB", shade.size, c["low"]).split(), shade.point(lambda v: v * 0.55))))
    img.alpha_composite(bevel)

    # 5) viền neon (chỉ Neon)
    if c["neon"]:
        n = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
        ImageDraw.Draw(n).rounded_rectangle([s(26), s(26), s(W - 26), s(FACE - THICK - 20)], radius=s(RADIUS - 24),
                                            outline=c["neon"] + (255,), width=s(4))
        glow = n.filter(ImageFilter.GaussianBlur(s(4)))
        img.alpha_composite(glow); img.alpha_composite(n)
        ImageDraw.Draw(img).ellipse([s(W - 60), s(FACE - THICK - 56), s(W - 44), s(FACE - THICK - 40)], fill=(255, 70, 170, 255))

    # 6) vệt bóng góc trên-trái
    gl = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
    gld = ImageDraw.Draw(gl)
    gld.line([(s(36), s(70)), (s(44), s(44)), (s(70), s(34))], fill=c["glint"] + (210,), width=s(7), joint="curve")
    gld.ellipse([s(82), s(30), s(92), s(40)], fill=c["glint"] + (190,))
    img.alpha_composite(gl)

    # 7) lớp thêm theo máu (giống băng 1 / 2 lớp): HP1 = đá nguyên; HP2 = thêm phiến đá nổi; HP3 = thêm đai kim loại
    if hp >= 2:
        slab_box = (40, 36, W - 40, FACE - THICK - 34)
        sh = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
        rr(ImageDraw.Draw(sh), (slab_box[0], slab_box[1] + 10, slab_box[2], slab_box[3] + 10), 30, c["outline"] + (150,))
        img.alpha_composite(sh.filter(ImageFilter.GaussianBlur(s(4))))
        sl = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
        sd2 = ImageDraw.Draw(sl)
        rr(sd2, (slab_box[0], slab_box[1], slab_box[2], slab_box[3] + 8), 30, c["outline"] + (255,))
        rr(sd2, (slab_box[0] + 4, slab_box[1] + 4, slab_box[2] - 4, slab_box[3] + 4), 26, c["side"] + (255,))
        rr(sd2, (slab_box[0] + 4, slab_box[1] + 4, slab_box[2] - 4, slab_box[3] - 6), 26, c["top"] + (255,))
        rr(sd2, (slab_box[0] + 12, slab_box[1] + 14, slab_box[2] - 8, slab_box[3] - 8), 22, c["body"] + (255,))
        img.alpha_composite(sl)
        smask = Image.new("L", (s(W), s(H)), 0)
        rr(ImageDraw.Draw(smask), (slab_box[0] + 12, slab_box[1] + 14, slab_box[2] - 8, slab_box[3] - 8), 22, 255)
        t2 = tex.transpose(Image.FLIP_LEFT_RIGHT)
        t2.putalpha(ImageChops.multiply(t2.getchannel("A"), smask))
        img.alpha_composite(t2)
        gl2 = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
        ImageDraw.Draw(gl2).line([(s(slab_box[0] + 18), s(slab_box[1] + 44)), (s(slab_box[0] + 22), s(slab_box[1] + 20)), (s(slab_box[0] + 46), s(slab_box[1] + 14))],
                                 fill=c["glint"] + (170,), width=s(5), joint="curve")
        img.alpha_composite(gl2)
    if hp >= 3:
        metal, metal_hi = c["crack"], tuple(min(255, v + 60) for v in c["crack"])
        st = Image.new("RGBA", (s(W), s(H)), (0, 0, 0, 0))
        sd3 = ImageDraw.Draw(st)
        for y in (92, FACE - THICK - 92):
            sd3.rectangle([s(6), s(y - 15), s(W - 6), s(y + 15)], fill=c["outline"] + (255,))
            sd3.rectangle([s(6), s(y - 11), s(W - 6), s(y + 11)], fill=metal + (255,))
            sd3.rectangle([s(6), s(y - 11), s(W - 6), s(y - 5)], fill=metal_hi + (255,))
            for x in (34, W - 34):
                sd3.ellipse([s(x - 8), s(y - 8), s(x + 8), s(y + 8)], fill=c["outline"] + (255,))
                sd3.ellipse([s(x - 5), s(y - 6), s(x + 4), s(y + 3)], fill=metal_hi + (255,))
        st.putalpha(ImageChops.multiply(st.getchannel("A"), face_mask()))
        img.alpha_composite(st)

    return img.resize((W, H), Image.LANCZOS)


def main():
    mode = sys.argv[1] if len(sys.argv) > 1 else "preview"
    if mode == "preview":
        out = sys.argv[2]
        cell, pad = 230, 20
        sheet = Image.new("RGBA", (pad + 4 * (cell + pad), pad + 3 * (cell + pad)), (34, 18, 52, 255))
        base = "E:/Project Unity/Suit Merge/Assets/_Game/Art/Images/"
        backs = {"Velvet": "Velvet/Blocker/BlockerFaceDownWarm.png", "Ink": "InkBackWarm.png", "Neon": "NeonBackWarm.png"}
        for r, t in enumerate(THEMES):
            for col, hp in enumerate((3, 2, 1)):
                im = make(t, hp).resize((cell, int(cell * H / W)), Image.LANCZOS)
                sheet.alpha_composite(im, (pad + col * (cell + pad), pad + r * (cell + pad)))
            b = Image.open(base + backs[t]).convert("RGBA")
            b = b.resize((cell, int(cell * b.size[1] / b.size[0])), Image.LANCZOS)
            sheet.alpha_composite(b, (pad + 3 * (cell + pad), pad + r * (cell + pad)))
        sheet.save(out)
    elif mode == "write":
        base = "E:/Project Unity/Suit Merge/Assets/_Game/Art/Images/"
        for t in THEMES:
            # Game chỉ dùng đá 1 và 2 máu (chủ dự án chốt 14/12) — file HP3 dùng chung hình 2 máu, không vẽ đai kim loại
            for hp, look in ((1, 1), (2, 2), (3, 2)):
                make(t, look).save(f"{base}{t}/Blocker/{t}StoneV2_HP{hp}.png")
                print("wrote", t, hp)


if __name__ == "__main__":
    main()

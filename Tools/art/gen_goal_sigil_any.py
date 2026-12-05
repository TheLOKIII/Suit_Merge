"""Docs 106 (04/12): icon mục tiêu "ô ấn chất bất kỳ" — 1 icon to, không chất, cho 3 theme.

Lấy khung của icon ô ấn Cơ (GoalSigilH) của từng theme, xoá chất (lấp bằng nền lõi theo từng hàng, nền lõi lấy từ cột
không dính chất ở cả icon Cơ lẫn Bích), rồi vẽ ngôi sao ấn 4 cánh + chấm nhỏ màu theo theme.
Chạy: python Tools/art/gen_goal_sigil_any.py  (từ thư mục gốc project)
"""
from PIL import Image, ImageDraw, ImageFilter
import math

IMG = "Assets/_Game/ArtV4/Images/"
THEMES = {
    # tên: (icon Cơ, icon Bích, file ra, màu sao, màu viền sao)
    "Velvet": (IMG + "Velvet/Goal/GoalIcon_SigilH.png", IMG + "Velvet/Goal/GoalIcon_SigilS.png",
               IMG + "Velvet/Goal/GoalIcon_SigilAny.png", (255, 214, 74), (92, 30, 120)),
    "Ink": (IMG + "Ink/GoalSigilH.png", IMG + "Ink/GoalSigilS.png",
            IMG + "Ink/GoalSigilAny.png", (176, 52, 40), (70, 40, 24)),
    "Neon": (IMG + "Neon/GoalSigilH.png", IMG + "Neon/GoalSigilS.png",
             IMG + "Neon/GoalSigilAny.png", (255, 140, 220), (40, 20, 90)),
}
SS = 4


def star(size, cx, cy, r_out, r_in, rot=0.0):
    pts = []
    for i in range(8):
        r = r_out if i % 2 == 0 else r_in
        a = math.radians(rot - 90 + i * 45)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts


def make(h_path, s_path, out_path, fill, line):
    h = Image.open(h_path).convert("RGBA")
    s = Image.open(s_path).convert("RGBA").resize(h.size)
    w, hh = h.size
    hp, sp = h.load(), s.load()

    def diff(a, b):
        return sum(abs(a[k] - b[k]) for k in range(4)) > 24

    glyph = [[diff(hp[x, y], sp[x, y]) for x in range(w)] for y in range(hh)]
    rows = [y for y in range(hh) if any(glyph[y])]
    cols = [x for x in range(w) if any(glyph[y][x] for y in range(hh))]
    y0, y1, x0, x1 = min(rows), max(rows), min(cols), max(cols)
    pad = max(2, w // 40)
    x0, x1, y0, y1 = x0 - pad, x1 + pad, y0 - pad, y1 + pad
    # nới mặt nạ chất 1 vòng (viền khử răng cưa)
    m = Image.new("L", (w, hh), 0)
    mp = m.load()
    for y in range(hh):
        for x in range(w):
            if glyph[y][x]:
                mp[x, y] = 255
    m = m.filter(ImageFilter.MaxFilter(2 * pad + 1))
    mp = m.load()
    out = h.copy()
    op = out.load()
    for y in range(hh):
        x = 0
        while x < w:
            if mp[x, y] == 0:
                x += 1
                continue
            a0 = x
            while x < w and mp[x, y]:
                x += 1
            a1 = x - 1  # đoạn [a0, a1] thuộc chất → nội suy từ 2 điểm nền sát 2 đầu
            l = hp[max(0, a0 - 1), y]
            r = hp[min(w - 1, a1 + 1), y]
            for xx in range(a0, a1 + 1):
                t = (xx - a0 + 1) / (a1 - a0 + 2)
                op[xx, y] = tuple(int(l[k] * (1 - t) + r[k] * t) for k in range(4))
    # làm mịn dọc vùng vừa lấp (nối các hàng)
    blur = out.filter(ImageFilter.GaussianBlur(max(1, w // 64)))
    out.paste(blur, (0, 0), m.filter(ImageFilter.MinFilter(3)))
    # ngôi sao ấn (vẽ lớn rồi thu nhỏ cho mịn)
    big = Image.new("RGBA", (w * SS, hh * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(big)
    cx, cy = (x0 + x1) / 2 * SS, (y0 + y1) / 2 * SS
    R = min(x1 - x0, y1 - y0) / 2 * SS * 0.98
    d.polygon(star(0, cx, cy, R, R * 0.36), fill=line)
    d.polygon(star(0, cx, cy, R * 0.84, R * 0.26), fill=fill)
    hl = tuple(min(255, c + 70) for c in fill)
    d.polygon(star(0, cx - R * 0.08, cy - R * 0.08, R * 0.38, R * 0.12), fill=hl + (200,))
    for k in range(4):  # 4 chấm chéo nhỏ
        a = math.radians(45 + k * 90)
        px, py = cx + R * 0.62 * math.cos(a), cy + R * 0.62 * math.sin(a)
        rr = R * 0.11
        d.ellipse((px - rr * 1.35, py - rr * 1.35, px + rr * 1.35, py + rr * 1.35), fill=line)
        d.ellipse((px - rr, py - rr, px + rr, py + rr), fill=fill)
    small = big.resize((w, hh), Image.LANCZOS)
    out.alpha_composite(small)
    out.save(out_path)
    print("ok", out_path, (x0, y0, x1, y1))


for name, (hpath, spath, outp, fill, line) in THEMES.items():
    make(hpath, spath, outp, fill, line)

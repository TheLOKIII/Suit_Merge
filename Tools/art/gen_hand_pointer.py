"""Docs 108 (05/12): bàn tay hướng dẫn V4 từ ảnh Codex Đợt 35 chỉ ngang sang phải.

Nguồn: ArtV4/Export/DOT35/PoseReference/HandPointer_Right.png (1536×1024, ngón trỏ chỉ sang phải, ngón cái ở trên).
Xoay 90° + 20° ngược chiều kim đồng hồ → ngón trỏ chỉ lên, nghiêng ~20° sang trái (ngón cái bên trái, măng-sét ở đáy).
Cắt sát, chừa lề 16 px, thu về cao 600 px. In ra toạ độ đầu ngón (pivot cho Unity).
Chạy từ thư mục gốc project: python Tools/art/gen_hand_pointer.py
"""
from PIL import Image

SRC = "ArtV4/Export/DOT35/PoseReference/HandPointer_Right.png"
OUT = "Assets/_Game/ArtV4/Images/Common/UI/CommonUIHandPointerV4.png"
TILT = 20.0
HEIGHT = 600
PAD = 16

im = Image.open(SRC).convert("RGBA")
a = im.split()[-1]
# đầu ngón trỏ = điểm đặc xa nhất bên phải (alpha > 192)
w, h = im.size
ap = a.load()
solid = [(x, y) for y in range(0, h, 2) for x in range(0, w, 2) if ap[x, y] > 192]
maxx = max(p[0] for p in solid)
end = [p for p in solid if p[0] >= maxx - 6]  # đầu ngón tròn: lấy giữa các điểm sát mút → trục ngón
tip = (maxx, round(sum(p[1] for p in end) / len(end)))
# lùi vào trong ~3 % chiều rộng ngón để điểm chạm nằm trên móng chứ không ở mép viền
mark = Image.new("L", im.size, 0)
mark.putpixel((tip[0] - 18, tip[1]), 255)

angle = 90.0 + TILT
rot = im.rotate(angle, resample=Image.BICUBIC, expand=True)
mrot = mark.rotate(angle, resample=Image.BILINEAR, expand=True)
bbox = rot.split()[-1].point(lambda v: 255 if v > 8 else 0).getbbox()
rot = rot.crop(bbox)
mrot = mrot.crop(bbox)
mb = mrot.getbbox()
tx, ty = (mb[0] + mb[2]) / 2, (mb[1] + mb[3]) / 2

scale = (HEIGHT - 2 * PAD) / rot.height
nw, nh = round(rot.width * scale), HEIGHT - 2 * PAD
rot = rot.resize((nw, nh), Image.LANCZOS)
out = Image.new("RGBA", (nw + 2 * PAD, HEIGHT), (0, 0, 0, 0))
out.alpha_composite(rot, (PAD, PAD))
# alpha thấp (quầng mờ) → 0, tránh viền nhoè
r, g, b, al = out.split()
al = al.point(lambda v: 0 if v < 24 else v)
out = Image.merge("RGBA", (r, g, b, al))
out.save(OUT)
tipx, tipy = PAD + tx * scale, PAD + ty * scale
print(f"{OUT} {out.size} tip=({tipx:.1f},{tipy:.1f}) pivot=({tipx / out.width:.4f},{1 - tipy / out.height:.4f})")

"""14/12 (bạn chốt "Bom vàng rực"): âm tạo lá Át cho 3 theme, tự tổng hợp bằng NumPy (không cần soundfont).

Dòng thời gian (~1,7 s), file bắt đầu TRƯỚC lúc nổ một đoạn LEAD = 0,12 s (bằng thời gian khựng hình aceHitStop):
  0,00–0,12  hút lên: tiếng gió dâng + quét cao độ (phát lúc khựng hình bắt đầu)
  0,12       BOOM: trống lớn + sub trầm "sóng bụng" + tiếng nổ giòn
  0,14–1,3   hợp âm chiến thắng ngân (trưởng, sáng)
  0,18–1,2   mưa xu vàng leng keng (rải trái / phải) + lấp lánh cao
Velvet: kèn đồng ấm + xu vàng. Thủy Mặc: trống taiko + chuông / cồng ngũ cung. Neon: boom điện tử nhiều sub + hợp âm synth + tiếng "ping" số.
To hơn các âm thường khoảng 3 dB (RMS −15 dBFS thay vì −18 của nhóm Big).

Chạy (thư mục gốc project): python Tools/audio/sfx_ace.py [thư_mục_ra]
  mặc định ghi vào Assets/_Game/Audio/<Theme>/Ace.ogg (cần ffmpeg). Ghi đè file, giữ nguyên .meta.
"""
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sfx_hard_level as H  # noqa: E402  (dùng chung trống, kèn, reverb, finish)
from engine import SR, write  # noqa: E402

RNG = np.random.default_rng(1214)
LEAD = 0.12  # giây trước lúc nổ — khớp EventPlayer.AceSfxLead
H.TARGET_RMS_DB = -15.0


def t_axis(dur):
    return np.arange(int(dur * SR)) / SR


def whoosh(dur=LEAD, f0=180.0, f1=1100.0, gain=1.0):
    """Hút lên: nhiễu lọc dải quét lên + sine quét, to dần rồi cắt ngay trước tiếng nổ."""
    t = t_axis(dur)
    k = t / dur
    n = RNG.standard_normal(len(t))
    lo = H.onepole_lp(n, 2500)
    hi = n - H.onepole_lp(n, 400)
    air = (0.5 * lo + 0.5 * hi) * (0.15 + 0.85 * k ** 2)
    f = f0 * (f1 / f0) ** k
    sweep = np.sin(2 * np.pi * np.cumsum(f) / SR) * k ** 1.5 * 0.6
    env = np.minimum(1, (dur - t) / 0.006)  # cắt sạch sát lúc nổ
    return (air * 0.7 + sweep) * env * gain


def crack(dur=0.35, cutoff=1800.0, decay=0.05):
    """Tiếng nổ giòn: nhiễu cao tắt nhanh."""
    t = t_axis(dur)
    n = RNG.standard_normal(len(t))
    hp = n - H.onepole_lp(n, cutoff)
    return hp * np.exp(-t / decay) * np.minimum(1, t / 0.0015)


def sub_drop(dur=0.9, f0=70.0, f1=32.0, decay=0.38):
    t = t_axis(dur)
    f = f1 + (f0 - f1) * np.exp(-t / 0.08)
    return np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / decay) * np.minimum(1, t / 0.003)


def coin(f=2900.0, dur=0.45, decay=0.11, digital=False):
    """1 đồng xu: các họa âm không điều hòa của đĩa kim loại; Neon = sóng vuông ngắn kiểu 'ping' số."""
    t = t_axis(dur)
    if digital:
        sq = np.sign(np.sin(2 * np.pi * f * t)) * 0.35 + np.sin(2 * np.pi * f * 1.5 * t) * 0.3
        return H.onepole_lp(sq, 7000) * np.exp(-t / (decay * 0.8)) * np.minimum(1, t / 0.001)
    y = np.zeros_like(t)
    for ratio, amp, dk in ((1.0, 1.0, 1.0), (2.76, 0.55, 0.7), (5.40, 0.30, 0.5), (8.93, 0.15, 0.35)):
        y += amp * np.sin(2 * np.pi * f * ratio * t + RNG.uniform(0, 6.28)) * np.exp(-t / (decay * dk))
    return y * np.minimum(1, t / 0.0008) * np.clip((dur - t) / 0.05, 0, 1)


def bell(freq, dur=1.4, decay=0.55):
    """Chuông / cồng (Thủy Mặc): họa âm không điều hòa, ngân dài."""
    t = t_axis(dur)
    y = np.zeros_like(t)
    for ratio, amp, dk in ((0.5, 0.5, 1.4), (1.0, 1.0, 1.0), (1.19, 0.35, 0.8), (2.0, 0.45, 0.6), (2.74, 0.25, 0.4), (4.07, 0.12, 0.3)):
        y += amp * np.sin(2 * np.pi * freq * ratio * t) * np.exp(-t / (decay * dk))
    tail = np.clip((dur - t) / 0.25, 0, 1)  # tắt mềm ở cuối (không tách)
    return y * np.minimum(1, t / 0.002) * tail


def sparkle(dur=0.9, gain=1.0):
    """Lấp lánh cao: nhiễu rất cao, rung biên độ nhanh, tắt dần."""
    t = t_axis(dur)
    n = RNG.standard_normal(len(t))
    hi = n - H.onepole_lp(n, 6000)
    trem = 0.5 + 0.5 * np.sin(2 * np.pi * 23 * t) * np.sin(2 * np.pi * 7 * t)
    return hi * trem * np.exp(-t / 0.3) * np.minimum(1, t / 0.05) * gain


# Nốt (Hz)
C3, E3, G3, C4, E4, G4, C5 = 130.81, 164.81, 196.0, 261.63, 329.63, 392.0, 523.25
D4, A3, A4 = 293.66, 220.0, 440.0

THEMES = {
    "Velvet": dict(bright=8.0, synth=False, wood=0.0, sub=0.6, rev=0.22, digital=False, chord=[C3, G3, C4, E4, G4]),
    "Ink": dict(bright=4.5, synth=False, wood=1.0, sub=0.3, rev=0.30, digital=False, chord=None),
    "Neon": dict(bright=12.0, synth=True, wood=0.0, sub=1.1, rev=0.16, digital=True, chord=[C3, G3, C4, E4, G4, C5]),
}


def ace(th):
    y = np.zeros((int(2.4 * SR), 2))  # dư chỗ: không cắt cụt âm nào (tránh tiếng tách)
    boom = LEAD

    # 1. Hút lên
    H.place(y, whoosh(), 0.0, 0.55 if not th["synth"] else 0.65)

    # 2. BOOM: trống lớn + sub + nổ giòn (hai kênh lệch nhẹ cho rộng)
    big = H.drum(dur=0.9, f0=125, f1=36, decay=0.42, noise=0.9, wood=th["wood"], sub=th["sub"])
    H.place(y, big, boom, 1.0, -0.08)
    H.place(y, big, boom + 0.004, 0.85, 0.08)
    H.place(y, sub_drop(), boom, 0.9 * (0.6 + th["sub"] * 0.5))
    H.place(y, crack(), boom, 0.55, -0.3)
    H.place(y, crack(cutoff=2600, decay=0.035), boom + 0.006, 0.45, 0.3)

    # 3. Hợp âm chiến thắng
    if th["chord"] is not None:
        H.place(y, H.brass(th["chord"], 1.25, attack=0.025, release=0.6, bright=th["bright"], synth=th["synth"]), boom + 0.02, 1.0)
        H.place(y, H.brass([C5 if not th["synth"] else C5 * 2], 0.9, attack=0.05, release=0.45, bright=th["bright"] * 0.7,
                           synth=th["synth"]), boom + 0.16, 0.22, 0.25)
    else:  # Thủy Mặc: cồng + chuông ngũ cung
        H.place(y, bell(C3, dur=1.6, decay=0.7), boom + 0.01, 0.9)
        for i, f in enumerate((C4, D4, E4, G4, A4)):
            H.place(y, bell(f * 2, dur=0.9, decay=0.3), boom + 0.08 + i * 0.07, 0.28, -0.4 + i * 0.2)

    # 4. Mưa xu vàng: dày ở đầu, thưa dần, rải trái / phải
    n_coins = 22 if not th["digital"] else 18
    times = np.sort(boom + 0.06 + RNG.exponential(0.28, n_coins))
    for i, at in enumerate(times):
        if at > 1.45:
            continue
        f = RNG.uniform(2300, 4200) if not th["digital"] else RNG.choice([1568.0, 2093.0, 2637.0, 3136.0])
        g = 0.32 * np.exp(-(at - boom) / 0.7) + 0.06
        H.place(y, coin(f, digital=th["digital"]), at, g, RNG.uniform(-0.8, 0.8))

    # 5. Lấp lánh
    H.place(y, sparkle(), boom + 0.1, 0.18, -0.5)
    H.place(y, sparkle(), boom + 0.16, 0.18, 0.5)

    return H.finish(H.reverb(y, th["rev"], tail=1.0))


def main():
    out_root = sys.argv[1] if len(sys.argv) > 1 else "Assets/_Game/Audio"
    for name, th in THEMES.items():
        y = ace(th)
        path = os.path.join(out_root, name, "Ace.ogg")
        write(path, y)
        print("  +", path, "%.2fs" % (len(y) / SR))


if __name__ == "__main__":
    main()

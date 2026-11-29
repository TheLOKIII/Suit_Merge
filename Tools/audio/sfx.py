"""37 âm/ theme (22 cũ + 15 mới P0 & P1): cùng vai trò, khác chất liệu. Chạy: python3 sfx.py <outdir>"""
import sys, os, numpy as np
from engine import *

THEMES = {
    'Velvet': dict(  # jazz lounge, F lydian/major
        tonic=65, scale=[0, 2, 4, 7, 9, 11, 12, 14],
        pluck=(0, 4), bell=(0, 8), mallet=(0, 11), brass=(0, 61), harp=(0, 46), bass=(0, 32), pad=(0, 49),
        kit=(128, 40), kick=36, snap=38, reverb=0.20, room=0.45, lp=None),
    'Ink': dict(  # ngũ cung D (D E F# A B), đàn tranh, sáo trúc, mõ, trống
        tonic=62, scale=[0, 2, 4, 7, 9, 12, 14, 16],
        pluck=(0, 107), bell=(0, 112), mallet=(0, 108), brass=(0, 77), harp=(0, 107), bass=(0, 107), pad=(0, 89),
        kit=(0, 116), kick=48, snap=60, wood=(0, 115), reverb=0.26, room=0.6, lp=11000),
    'Neon': dict(  # synthwave A minor
        tonic=57, scale=[0, 3, 5, 7, 10, 12, 15, 17],
        pluck=(0, 80), bell=(0, 98), mallet=(0, 81), brass=(0, 62), harp=(0, 80), bass=(0, 38), pad=(0, 90),
        kit=(128, 25), kick=36, snap=39, reverb=0.16, room=0.4, lp=None),
}
CH = dict(pluck=0, bell=1, mallet=2, brass=3, harp=4, bass=5, pad=6, kit=9, wood=7)


def progs(P, roles):
    return {CH[r]: P[r] for r in roles}


def deg(P, i, octv=0):
    s = P['scale']
    return P['tonic'] + s[i % len(s)] + 12 * (i // len(s)) + 12 * octv


def inst(P, roles, notes, length, gain=-4):
    """notes: (t, role, key, vel, dur)"""
    ns = [Note(t, CH[r], k, v, d) for t, r, k, v, d in notes]
    return render(ns, progs(P, roles), length, gain=gain)


# Độ vang chung cho mọi SFX (29/11/2026, giảm vang): lượng vang × REVERB_MIX, cỡ phòng × ROOM_SCALE, phần ngân thêm × TAIL_SCALE.
# 1, 1, 1 = đúng như bản 24/11. Thử nhanh không sửa file: biến môi trường SFX_VANG="mix,room,tail" (vd "1,1,1").
# Chốt 29/11 sau khi nghe thử 4 mức: mức 2 "vừa" (vang ⅓, phòng 0,6, phần ngân thêm 0,45).
REVERB_MIX, ROOM_SCALE, TAIL_SCALE = 0.33, 0.6, 0.45
if os.environ.get('SFX_VANG'):
    REVERB_MIX, ROOM_SCALE, TAIL_SCALE = (float(v) for v in os.environ['SFX_VANG'].split(','))


def fin(P, x, rev=None, tail=0.4, peak=-1.0, rms=None):
    peak = min(peak, -3.0)
    rev = (P['reverb'] if rev is None else rev) * REVERB_MIX
    y = master(x, reverb=rev, room=P['room'] * ROOM_SCALE, lp=P['lp'], tail=tail * TAIL_SCALE, peak_db=peak)
    if rms is not None:
        y = loudness_match(y, rms, peak)
    return y


def drum(P, t, key, vel):
    if P['kit'][0] == 128:
        return (t, 'kit', key, vel, 0.3)
    return (t, 'kit', key, vel, 0.4)


def _stone_crumble(dur=0.28, heavy=1.0):
    """Tổng hợp tiếng đá nứt / vỡ vụn ở dải trung, thân thiện loa điện thoại."""
    n = int(dur * SR)
    out = np.zeros(n)
    # 3-5 tiếng nứt gãy rời rạc lệch nhau vài chục ms
    offsets = [0.0, 0.035, 0.075, 0.13, 0.19] if heavy > 1.0 else [0.0, 0.04, 0.09]
    for idx, off in enumerate(offsets):
        s = int(off * SR)
        if s >= n:
            break
        crack_len = min(n - s, int(0.055 * SR))
        # Tiếng nứt dải trung (800 - 4500 Hz)
        c = bandnoise(crack_len / SR, 850 + idx * 180, 4800, a=0.0005, curve=9.0) * (0.85 - idx * 0.12)
        out[s:s + len(c)] += c
    # Tiếng rào rào mảnh vụn rơi
    grit = bandnoise(dur, 1200, 6500, a=0.004, curve=4.5) * 0.35 * heavy
    out += grit[:n]
    if heavy > 1.0:
        # Thêm cú nện dải trung-trầm khi vỡ hẳn
        thud = sine_thump(0.16, 170, 65, curve=6.0) * 0.65
        out[:len(thud)] += thud
    return out / (np.max(np.abs(out)) + 1e-9)


def build(name):
    P = THEMES[name]
    T = P['tonic']
    out = {}

    # =========================================================================
    # 5A. 22 ÂM ĐÃ CÓ (GIỮ NGUYÊN)
    # =========================================================================
    x = inst(P, ['bell'], [(0, 'bell', deg(P, 4, 1), 72, 0.08)], 0.25)
    place(x, card_tap(0.05, 0.6) * 0.25, 0)
    out['Button'] = fin(P, x, rev=P['reverb'] * 0.5, tail=0.15, peak=-3)

    x = blank(0.3)
    place(x, swish(0.13, 700, 3200, 0.5), 0)
    place(x, inst(P, ['pluck'], [(0.03, 'pluck', deg(P, 4, 1), 40, 0.08)], 0.25), 0, 0.6)
    out['Pick'] = fin(P, x, tail=0.1, peak=-4)

    x = blank(0.25)
    place(x, card_tap(0.14), 0)
    place(x, inst(P, ['pluck'], [(0.005, 'pluck', deg(P, 0, 1), 46, 0.09)], 0.25), 0, 0.45)
    out['Place'] = fin(P, x, rev=P['reverb'] * 0.6, tail=0.1, peak=-2)

    x = inst(P, ['pluck', 'bass'], [(0, 'pluck', deg(P, 3), 78, 0.11), (0.11, 'pluck', deg(P, 3) - 1, 74, 0.2),
                                    (0, 'bass', T - 24 + 6, 60, 0.25)], 0.5)
    place(x, sine_thump(0.12, 140, 70) * 0.35, 0.11)
    out['Invalid'] = fin(P, x, tail=0.2, peak=-3)

    x = blank(0.45)
    place(x, swish(0.2, 2400, 700, 0.45), 0)
    place(x, inst(P, ['mallet'], [(0.04, 'mallet', deg(P, 0, 1), 60, 0.08), (0.10, 'mallet', deg(P, 3, 1), 66, 0.15)], 0.45), 0, 0.8)
    out['Rotate'] = fin(P, x, tail=0.2, peak=-3)

    x = blank(0.4)
    place(x, swish(0.16, 3600, 900, 0.45), 0)
    place(x, card_tap(0.1, 0.5), 0.13, 0.55)
    out['Draw'] = fin(P, x, tail=0.15, peak=-4)

    x = inst(P, ['mallet', 'bell'], [(0.00, 'mallet', deg(P, 0, 1), 80, 0.18), (0.05, 'mallet', deg(P, 2, 1), 84, 0.18),
                                     (0.10, 'mallet', deg(P, 3, 1), 90, 0.25), (0.15, 'bell', deg(P, 5, 1), 70, 0.3)], 0.7)
    place(x, card_tap(0.08, 1.0) * 0.4, 0)
    out['Merge'] = fin(P, x, tail=0.4, peak=-1.5)

    x = inst(P, ['pluck', 'bell', 'pad'], [(0, 'pluck', deg(P, i, 1), 80, 0.35) for i in (0, 2, 3, 5)] +
             [(0.02, 'bell', deg(P, 5, 1), 72, 0.35), (0, 'pad', deg(P, 0), 50, 0.4)], 0.8)
    out['Create'] = fin(P, x, tail=0.4, peak=-2)

    x = inst(P, ['mallet', 'bell'], [(0, 'mallet', deg(P, 3, 1), 88, 0.12), (0.08, 'mallet', deg(P, 0, 2), 96, 0.22),
                                     (0.08, 'bell', deg(P, 0, 2), 64, 0.22)], 0.6)
    out['Combo'] = fin(P, x, tail=0.3, peak=-1.5)

    x = inst(P, ['bell'], [(0, 'bell', deg(P, 3, 2), 64, 0.12)], 0.5)
    out['GoalStep'] = fin(P, x, tail=0.2, peak=-6)

    x = inst(P, ['mallet', 'bell', 'pluck'], [(i * 0.07, 'mallet', deg(P, j, 1), 80 + i * 4, 0.2) for i, j in enumerate((0, 2, 3, 5))] +
             [(0.3, 'pluck', deg(P, k, 1), 76, 0.6) for k in (0, 2, 3)] + [(0.3, 'bell', deg(P, 7, 1), 70, 0.6)], 1.3)
    out['GoalDone'] = fin(P, x, tail=0.5, peak=-1.5)

    x = blank(0.6)
    place(x, swish(0.24, 500, 2600, 0.35), 0)
    place(x, inst(P, ['harp'], [(0.02 + i * 0.035, 'harp', deg(P, i, 0), 55 + i * 4, 0.3) for i in range(5)], 0.6), 0, 0.8)
    out['PopupOpen'] = fin(P, x, tail=0.3, peak=-4)

    if name == 'Velvet':
        chords = [(0, [0, 4, 7, 11]), (0.42, [5, 9, 12, 16]), (0.84, [7, 11, 14, 17]), (1.26, [0, 4, 7, 11, 14])]
    elif name == 'Ink':
        chords = [(0, [0, 7, 12]), (0.42, [2, 9, 14]), (0.84, [7, 14, 19]), (1.26, [0, 7, 12, 16, 19])]
    else:
        chords = [(0, [0, 3, 7]), (0.42, [-4, 0, 3]), (0.84, [-2, 2, 5]), (1.26, [0, 3, 7, 12])]
    ns = []
    for t, ch in chords:
        last = t > 1.2
        for k in ch:
            ns.append((t, 'brass', T + k, 92 if not last else 100, 0.36 if not last else 1.1))
        ns.append((t, 'bass', T - 12 + ch[0], 90, 0.36 if not last else 1.1))
    for i in range(8):
        ns.append((1.26 + i * 0.05, 'mallet', deg(P, i, 1), 70 + i * 3, 0.4))
    ns.append((1.3, 'bell', deg(P, 0, 2), 80, 1.0))
    roles = ['brass', 'bass', 'mallet', 'bell']
    if name == 'Ink':
        ns += [(t, 'kit', 50, 110, 0.4) for t in (0, 0.84, 1.26)]
        roles.append('kit')
        ns = [n if n[1] != 'brass' or n[0] > 1.2 else (n[0], 'pluck', n[2], n[3], n[4]) for n in ns]
        roles.append('pluck')
    elif name == 'Neon':
        ns += [(t, 'kit', 36, 110, 0.2) for t in (0, 0.42, 0.84, 1.26)] + [(t, 'kit', 39, 90, 0.2) for t in (0.21, 0.63, 1.05)]
        roles.append('kit')
    else:
        ns += [(t, 'kit', 49, 70, 0.6) for t in (1.26,)] + [(t, 'kit', 38, 60, 0.2) for t in (0.21, 0.63, 1.05)]
        roles.append('kit')
    x = inst(P, roles, ns, 3.2)
    out['Win'] = fin(P, x, tail=0.8, peak=-1)

    lose_deg = [4, 3, 2, 0]
    ns = [(i * 0.28, 'mallet', deg(P, d, 0), 70 - i * 6, 0.5) for i, d in enumerate(lose_deg)]
    ns += [(0, 'pad', T - 12 + (3 if name != 'Neon' else 0), 45, 1.4), (0.84, 'bass', T - 24, 60, 0.9)]
    x = inst(P, ['mallet', 'pad', 'bass'], ns, 2.0)
    out['Lose'] = fin(P, x, tail=0.6, peak=-3)

    ns = [(i * 0.045, 'bell', deg(P, i, 1), 60 + i * 4, 0.35) for i in range(8)]
    ns += [(0.36, 'pad', deg(P, k, 0), 60, 0.9) for k in (0, 2, 3)] + [(0.36, 'harp', deg(P, k, 1), 74, 0.9) for k in (0, 2, 3, 5)]
    x = inst(P, ['bell', 'pad', 'harp'], ns, 1.8)
    place(x, swish(0.4, 600, 5000, 0.25), 0)
    out['Unlock'] = fin(P, x, tail=0.6, peak=-1.5)

    ns = [drum(P, 0, P['kick'], 120)] + [(0.28, 'brass', deg(P, k, 0), 104, 1.0) for k in (0, 2, 3, 5)] + \
         [(0.28, 'bass', T - 12, 100, 1.0), (0.28, 'bell', deg(P, 0, 2), 90, 1.0)] + \
         [(0.3 + i * 0.04, 'mallet', deg(P, i, 1), 76, 0.4) for i in range(8)]
    roles = ['kit', 'brass', 'bass', 'bell', 'mallet']
    if name == 'Ink':
        ns = [n if n[1] != 'brass' else (n[0], 'pluck', n[2], n[3], n[4]) for n in ns] + [(0.28, 'kit', 50, 120, 0.5)]
        roles.append('pluck')
    x = inst(P, roles, ns, 2.2)
    place(x, sine_thump(0.4, 110, 40, 5) * 0.7, 0)
    place(x, swish(0.28, 400, 6000, 0.35), 0)
    out['Ace'] = fin(P, x, tail=0.8, peak=-1)

    x = inst(P, ['kit'], [drum(P, 0, P['kick'], 115), drum(P, 0.01, P['snap'], 70)], 0.5)
    place(x, sine_thump(0.18, 130, 55, 6) * 0.8, 0)
    place(x, card_tap(0.1, 0.8) * 0.5, 0)
    out['Stamp'] = fin(P, x, rev=P['reverb'] * 0.6, tail=0.2, peak=-1.5)

    x = inst(P, ['bell', 'mallet'], [(0, 'bell', deg(P, 3, 2), 90, 0.25), (0.08, 'bell', deg(P, 0, 3), 96, 0.3),
                                     (0, 'mallet', deg(P, 3, 1), 70, 0.2)], 0.7)
    place(x, bandnoise(0.12, 4000, 12000, 0.001, 6) * 0.15, 0)
    place(x, bandnoise(0.12, 5000, 14000, 0.001, 6) * 0.15, 0.08)
    out['Diamond'] = fin(P, x, tail=0.3, peak=-2)

    x = inst(P, ['mallet'], [(0.02, 'mallet', deg(P, 0, 1), 86, 0.2)], 0.45)
    place(x, sine_thump(0.09, 90, 55, 5) * 0.5, 0)
    place(x, sine_thump(0.09, 90, 55, 5) * 0.35, 0.13)
    out['Heart'] = fin(P, x, tail=0.2, peak=-2)

    x = blank(0.55)
    place(x, swish(0.08, 2000, 6000, 0.6), 0)
    place(x, card_tap(0.1, 0.7) * 0.5, 0.06)
    place(x, inst(P, ['pluck'], [(0.1, 'pluck', deg(P, 2, 1), 78, 0.15), (0.17, 'pluck', deg(P, 4, 1), 84, 0.25)], 0.55), 0)
    out['Club'] = fin(P, x, tail=0.25, peak=-2)

    x = blank(0.6)
    place(x, swish(0.3, 300, 4000, 0.7), 0)
    place(x, inst(P, ['bass', 'pluck'], [(0.18, 'bass', T - 12, 96, 0.3), (0.18, 'pluck', deg(P, 0, 0), 70, 0.2)], 0.6), 0)
    place(x, sine_thump(0.2, 100, 45, 5) * 0.4, 0.18)
    out['Spade'] = fin(P, x, tail=0.25, peak=-1.5)

    return out


def build_new(name):
    """15 âm mới (P0 + P1). Gọi SAU khi đã sinh xong 22 âm cũ của cả 3 theme."""
    P = THEMES[name]
    T = P['tonic']
    out = {}

    # =========================================================================
    # 5B. P0 — BẮT BUỘC CHO BẢN NỘP (9 ÂM)
    # =========================================================================

    # 1. BoosterUndo (0.4-0.5s): Whoosh ngược + 3 nốt đi xuống + tick theo theme
    x = blank(0.45)
    place(x, swish(0.24, 3800, 650, 0.55), 0.0)
    if name == 'Velvet':
        # Vibraphone đi xuống + tick đồng hồ quả lắc
        ns = [(0.05 + i * 0.075, 'mallet', deg(P, d, 1), 82 - i * 6, 0.16) for i, d in enumerate((4, 2, 0))]
        place(x, inst(P, ['mallet'], ns, 0.42), 0)
        place(x, bandnoise(0.025, 2200, 5500, 0.0005, 10) * 0.45, 0.02)
        place(x, bandnoise(0.025, 1800, 4500, 0.0005, 10) * 0.35, 0.22)
    elif name == 'Ink':
        # Koto đi xuống + mõ gỗ (woodblock)
        ns = [(0.05 + i * 0.075, 'pluck', deg(P, d, 1), 84 - i * 6, 0.16) for i, d in enumerate((4, 2, 0))] + \
             [(0.02, 'wood', 64, 75, 0.08), (0.22, 'wood', 60, 65, 0.08)]
        place(x, inst(P, ['pluck', 'wood'], ns, 0.42), 0)
    else:
        # Synth đi xuống + hiệu ứng tua băng ngược (pitch sweep xuống nhanh)
        ns = [(0.05 + i * 0.075, 'pluck', deg(P, d, 1), 80 - i * 6, 0.15) for i, d in enumerate((4, 2, 0))]
        place(x, inst(P, ['pluck'], ns, 0.42), 0)
        place(x, sine_thump(0.18, 950, 180, curve=3.5) * 0.35, 0.0)
    out['BoosterUndo'] = fin(P, x, tail=0.14, peak=-3)

    # 2. BoosterSwap (0.35-0.45s): Hai tiếng bài lướt lệch thời gian (mono-safe) + 2 nốt lên rồi xuống
    x = blank(0.38)
    if name == 'Velvet':
        place(x, swish(0.14, 1200, 3600, 0.5), 0.0)
        place(x, card_tap(0.07, 0.8) * 0.45, 0.05)
        place(x, swish(0.14, 3400, 1100, 0.5), 0.15)
        place(x, card_tap(0.07, 0.7) * 0.45, 0.20)
    elif name == 'Ink':
        # Giấy dó lướt
        place(x, bandnoise(0.13, 1800, 7500, 0.002, 4.0) * 0.55, 0.0)
        place(x, bandnoise(0.13, 1400, 6500, 0.002, 4.0) * 0.50, 0.15)
    else:
        # Hai blip synth lệch thời gian
        place(x, sine_thump(0.11, 320, 880, curve=4.0) * 0.45, 0.0)
        place(x, sine_thump(0.11, 880, 320, curve=4.0) * 0.45, 0.15)
    ns = [(0.04, 'pluck', deg(P, 2, 1), 78, 0.12), (0.18, 'pluck', deg(P, 0, 1), 74, 0.14)]
    place(x, inst(P, ['pluck'], ns, 0.38), 0)
    out['BoosterSwap'] = fin(P, x, tail=0.12, peak=-3)

    # 3. BoosterHammerReady (0.25s): Tiếng nạp ngắn + 1 nốt treo
    x = blank(0.24)
    place(x, bandnoise(0.06, 3500, 9500, 0.001, 7.0) * 0.45, 0.0)
    place(x, swish(0.12, 800, 2800, 0.35), 0.02)
    # Nốt bậc 4 (quãng 5) tạo cảm giác "treo" chờ ra đòn
    place(x, inst(P, ['bell'], [(0.03, 'bell', deg(P, 3, 1), 76, 0.16)], 0.24), 0)
    out['BoosterHammerReady'] = fin(P, x, tail=0.08, peak=-3)

    # 4. BoosterHammerHit (0.35-0.45s): Cú nện transient dải trung + tiếng vỡ nhỏ + 1 nốt bass ngắn
    x = blank(0.38)
    # Transient dải trung để loa điện thoại nghe rõ lực đập
    place(x, bandnoise(0.04, 700, 4200, 0.0005, 9.0) * 0.9, 0.0)
    place(x, sine_thump(0.16, 220, 68, curve=6.5) * 0.85, 0.0)
    place(x, _stone_crumble(0.24, heavy=0.7) * 0.55, 0.03)
    if name == 'Velvet':
        # Búa gỗ đấu giá + contrabass
        place(x, card_tap(0.1, 1.2) * 0.75, 0.0)
        place(x, inst(P, ['bass'], [(0.01, 'bass', T - 12, 95, 0.22)], 0.36), 0)
    elif name == 'Ink':
        # Mõ lớn / trống taiko ngắn + koto trầm
        place(x, inst(P, ['kit', 'bass'], [(0.0, 'kit', 48, 115, 0.25), (0.01, 'bass', T - 12, 95, 0.22)], 0.36), 0)
    else:
        # Cú zap điện + bass synth
        place(x, sine_thump(0.12, 1600, 140, curve=5.0) * 0.65, 0.0)
        place(x, inst(P, ['bass'], [(0.01, 'bass', T - 12, 98, 0.22)], 0.36), 0)
    out['BoosterHammerHit'] = fin(P, x, tail=0.12, peak=-3)

    # 5. BoosterJoker (0.4-0.5s): Lấp lánh ma thuật arpeggio 5-6 nốt đi lên + lục lạc nhỏ
    x = blank(0.42)
    arp_deg = [0, 2, 3, 5, 7, 9]
    ns = [(i * 0.042, 'bell', deg(P, d, 1), 76 + i * 3, 0.18) for i, d in enumerate(arp_deg)]
    if name == 'Ink':
        # Thêm sáo trúc ngắn ở đỉnh
        ns.append((0.18, 'brass', deg(P, 7, 1), 72, 0.20))
        place(x, inst(P, ['bell', 'brass'], ns, 0.42), 0)
    else:
        place(x, inst(P, ['bell'], ns, 0.42), 0)
    # Lớp lục lạc / sparkle dải cao
    for j in range(4):
        place(x, bandnoise(0.05, 5500, 13000, 0.001, 7.0) * 0.28, 0.04 + j * 0.06)
    out['BoosterJoker'] = fin(P, x, tail=0.14, peak=-3)

    # 6. StoneHit (0.25-0.3s): Đá bị gõ, nứt nhỏ, không nốt nhạc, lớp vật liệu theme rất nhẹ
    x = blank(0.26)
    place(x, _stone_crumble(0.24, heavy=0.6) * 0.85, 0.0)
    place(x, sine_thump(0.09, 260, 110, curve=8.0) * 0.5, 0.0)
    if name == 'Velvet':
        # Tiếng chip casino chạm nhẹ
        place(x, bandnoise(0.03, 3200, 7500, 0.0005, 10.0) * 0.25, 0.04)
    elif name == 'Ink':
        # Tiếng hạt cát / bụi mực sột soạt nhẹ
        place(x, bandnoise(0.12, 1600, 5000, 0.003, 5.0) * 0.22, 0.02)
    else:
        # Glitch vỡ pixel ngắn
        place(x, sine_thump(0.04, 1200, 400, curve=9.0) * 0.22, 0.03)
    out['StoneHit'] = fin(P, x, rev=P['reverb'] * 0.5, tail=0.06, peak=-3)

    # 7. StoneBreak (0.5-0.6s): Nứt lớn + đổ vụn + 1 nốt thưởng chủ âm
    x = blank(0.52)
    place(x, _stone_crumble(0.38, heavy=1.35) * 0.9, 0.0)
    if name == 'Velvet':
        # Chip rơi + chuông celesta chủ âm
        place(x, bandnoise(0.04, 3400, 8000, 0.0005, 9.0) * 0.35, 0.08)
        place(x, bandnoise(0.04, 3800, 8500, 0.0005, 9.0) * 0.30, 0.14)
        place(x, inst(P, ['bell'], [(0.10, 'bell', deg(P, 0, 2), 88, 0.32)], 0.50), 0)
    elif name == 'Ink':
        # Nốt kalimba chủ âm thưởng
        place(x, inst(P, ['mallet'], [(0.10, 'mallet', deg(P, 0, 2), 90, 0.32)], 0.50), 0)
    else:
        # Glitch pixel + synth pha lê chủ âm
        place(x, sine_thump(0.05, 1400, 300, curve=8.0) * 0.3, 0.06)
        place(x, inst(P, ['bell'], [(0.10, 'bell', deg(P, 0, 2), 88, 0.32)], 0.50), 0)
    out['StoneBreak'] = fin(P, x, tail=0.14, peak=-3)

    # 8. TierUp (<= 0.25s): Lấp lánh dải cao, mỏng, không transient, không bass
    x = blank(0.22)
    # 2 nốt chuông cao (bậc 5 -> bậc 7/quãng tám) với fade-in mềm để không đè Merge
    ns = [(0.01, 'bell', deg(P, 4, 2), 68, 0.12), (0.06, 'bell', deg(P, 7, 2), 74, 0.14)]
    place(x, inst(P, ['bell'], ns, 0.22), 0)
    place(x, bandnoise(0.14, 6500, 14000, a=0.015, curve=4.0) * 0.22, 0.02)
    out['TierUp'] = fin(P, x, rev=P['reverb'] * 0.6, tail=0.05, peak=-3)

    # 9. CoinGain (0.3-0.4s): Tiếng xu leng keng 3 lớp lệch vài ms + 1 nốt chuông cao
    x = blank(0.34)
    # 3 tiếng kim loại lanh canh ở dải cao
    for i, off in enumerate((0.0, 0.045, 0.095)):
        f_base = 2400 + i * 350 if name != 'Ink' else 1900 + i * 280
        place(x, sine_thump(0.08, f_base, f_base * 1.03, curve=8.0) * (0.45 - i * 0.06), off)
        place(x, bandnoise(0.04, 4500, 11000, 0.0005, 9.0) * 0.3, off)
    place(x, inst(P, ['bell'], [(0.08, 'bell', deg(P, 5, 2), 82, 0.22)], 0.34), 0)
    out['CoinGain'] = fin(P, x, tail=0.10, peak=-3)

    # =========================================================================
    # 5B. P1 — NÊN CÓ (META, UI — 6 FILE GỒM ToggleOn & ToggleOff)
    # =========================================================================

    # 10. Purchase (0.6-0.8s): CoinGain + hợp âm trưởng/chủ âm ngắn "chốt đơn"
    x = blank(0.65)
    for i, off in enumerate((0.0, 0.045, 0.095)):
        f_base = 2400 + i * 350
        place(x, sine_thump(0.08, f_base, f_base * 1.03, curve=8.0) * 0.4, off)
    ns = [(0.14, 'pluck', deg(P, k, 1), 84, 0.42) for k in (0, 2, 3)] + \
         [(0.16, 'bell', deg(P, 5, 1), 80, 0.42), (0.14, 'bass', T - 12, 85, 0.42)]
    place(x, inst(P, ['pluck', 'bell', 'bass'], ns, 0.65), 0)
    out['Purchase'] = fin(P, x, tail=0.20, peak=-3)

    # 11. ThemeEquip (0.6-0.8s): Âm đổi áo — whoosh + hợp âm đặc trưng của theme
    x = blank(0.65)
    place(x, swish(0.24, 500, 3200, 0.45), 0.0)
    if name == 'Velvet':
        # Hợp âm jazz Fmaj9 ấm áp trên Rhodes + vibraphone
        ns = [(0.12, 'pluck', T + k, 82, 0.45) for k in (0, 4, 7, 11, 14)] + \
             [(0.16, 'mallet', deg(P, 4, 1), 76, 0.40)]
        place(x, inst(P, ['pluck', 'mallet'], ns, 0.65), 0)
    elif name == 'Ink':
        # Rải đàn tranh ngũ cung + sáo trúc
        ns = [(0.10 + i * 0.035, 'pluck', deg(P, i, 1), 80, 0.42) for i in range(5)] + \
             [(0.24, 'brass', deg(P, 5, 1), 74, 0.35)]
        place(x, inst(P, ['pluck', 'brass'], ns, 0.65), 0)
    else:
        # Hợp âm synthwave A minor 9 + bass
        ns = [(0.12, 'pad', T + k, 78, 0.45) for k in (0, 3, 7, 10, 14)] + \
             [(0.12, 'bass', T - 12, 88, 0.45), (0.15, 'bell', deg(P, 4, 1), 76, 0.40)]
        place(x, inst(P, ['pad', 'bass', 'bell'], ns, 0.65), 0)
    out['ThemeEquip'] = fin(P, x, tail=0.20, peak=-3)

    # 12a. ToggleOn (0.1s): Click cơ học nhỏ, cao
    x = blank(0.09)
    place(x, card_tap(0.04, 1.1) * 0.5, 0.0)
    place(x, inst(P, ['bell'], [(0.005, 'bell', deg(P, 4, 1), 65, 0.06)], 0.09), 0)
    out['ToggleOn'] = fin(P, x, rev=0.05, tail=0.02, peak=-3)

    # 12b. ToggleOff (0.1s): Click cơ học nhỏ, thấp
    x = blank(0.09)
    place(x, card_tap(0.04, 0.6) * 0.5, 0.0)
    place(x, inst(P, ['bell'], [(0.005, 'bell', deg(P, 0, 1), 60, 0.06)], 0.09), 0)
    out['ToggleOff'] = fin(P, x, rev=0.05, tail=0.02, peak=-3)

    # 13. ChestOpen (0.8-1.0s): Bản lề kẽo kẹt ngắn + bung + lấp lánh
    x = blank(0.82)
    # Bản lề kẽo kẹt nhẹ (0.0 -> 0.22s)
    place(x, bandnoise(0.20, 600, 1800, a=0.01, curve=2.5, sweep=(700, 1400)) * 0.35, 0.0)
    # Cú "bung" mở nắp tại 0.24s
    place(x, sine_thump(0.14, 160, 60, curve=6.0) * 0.7, 0.24)
    place(x, card_tap(0.09, 1.0) * 0.6, 0.24)
    # Lấp lánh phần thưởng (0.28 -> 0.75s)
    ns = [(0.28 + i * 0.045, 'bell', deg(P, i, 1), 74 + i * 3, 0.35) for i in range(6)] + \
         [(0.32, 'pluck', deg(P, k, 1), 78, 0.45) for k in (0, 2, 3)]
    place(x, inst(P, ['bell', 'pluck'], ns, 0.82), 0)
    out['ChestOpen'] = fin(P, x, tail=0.22, peak=-3)

    # 14. BoosterDenied (0.25s): Mềm hơn Invalid + tiếng khóa "cạch"
    x = blank(0.24)
    place(x, card_tap(0.045, 0.5) * 0.55, 0.0)
    ns = [(0.01, 'pluck', deg(P, 2), 62, 0.09), (0.09, 'pluck', deg(P, 2) - 1, 58, 0.12)]
    place(x, inst(P, ['pluck'], ns, 0.24), 0)
    out['BoosterDenied'] = fin(P, x, tail=0.06, peak=-3)

    return out


if __name__ == '__main__':
    outdir = sys.argv[1]
    LOUD = {
        # 5A: 21 âm cũ
        'Button': -24, 'Pick': -23, 'Place': -21, 'Draw': -23, 'Rotate': -22, 'Invalid': -21, 'GoalStep': -24,
        'Merge': -19, 'Create': -19, 'Combo': -19, 'Heart': -20, 'Club': -20, 'Spade': -19, 'Diamond': -21, 'Stamp': -19,
        'PopupOpen': -22, 'GoalDone': -18, 'Win': -16, 'Lose': -19, 'Unlock': -18, 'Ace': -15,
        # 5B P0: 9 âm mới bắt buộc
        'BoosterUndo': -20, 'BoosterSwap': -20, 'BoosterHammerReady': -23, 'BoosterHammerHit': -18,
        'BoosterJoker': -20, 'StoneHit': -21, 'StoneBreak': -18, 'TierUp': -24, 'CoinGain': -21,
        # 5B P1: 6 âm mới meta/UI
        'Purchase': -18, 'ThemeEquip': -19, 'ToggleOn': -24, 'ToggleOff': -24, 'ChestOpen': -17, 'BoosterDenied': -23,
    }
    NEW_KEYS = [
        'BoosterUndo', 'BoosterSwap', 'BoosterHammerReady', 'BoosterHammerHit', 'BoosterJoker',
        'StoneHit', 'StoneBreak', 'TierUp', 'CoinGain',
        'Purchase', 'ThemeEquip', 'ToggleOn', 'ToggleOff', 'ChestOpen', 'BoosterDenied'
    ]

    report_lines = [
        "# Báo cáo SFX — Suit Merge (Đợt P0 & P1)\n",
        "| Tên âm | Theme | Thời lượng (s) | Độ to RMS (dBFS) | Cách tạo | Ghi chú |",
        "|---|---|---:|---:|---|---|"
    ]

    themes = list(sys.argv[2:] or THEMES)
    built = {name: build(name) for name in themes}          # 22 âm cũ, đúng thứ tự như bản gốc
    for name in themes:
        built[name].update(build_new(name))                  # 15 âm mới
    for name in themes:
        res = built[name]
        demo_chunks = []
        gap = np.zeros((int(0.45 * SR), 2), np.float32)  # khoảng nghỉ 0.45s giữa các âm trong bản demo

        for k, y in res.items():
            y = loudness_match(y, LOUD[k], -3.0)
            write(f'{outdir}/{name}/{k}.ogg', y)
            dur = round(len(y) / SR, 2)
            rms_measured = round(20 * np.log10(np.sqrt(np.mean(y ** 2)) + 1e-9), 1)
            print(name, k, dur, 's', f'({rms_measured} dB)')

            if k in NEW_KEYS:
                demo_chunks.extend([y, gap])
                tag = "P0" if k in NEW_KEYS[:9] else "P1"
                report_lines.append(f"| `{k}` | {name} | {dur:.2f} | {rms_measured} | A (Code) | Mới ({tag}) |")

        # Xuất thêm 1 file nghe thử nối liền toàn bộ 15 âm mới của theme này
        if demo_chunks:
            demo_audio = np.concatenate(demo_chunks)
            write(f'{outdir}/_review/DEMO_NEW_SFX_{name}.ogg', demo_audio)

    report_lines.extend([
        "\n## Thay đổi kỹ thuật",
        "- `engine.py`: Giữ nguyên không chỉnh sửa.",
        "- `sfx.py`: Tách 15 âm mới vào `build_new()` (sinh sau 22 âm cũ để âm cũ không đổi); thêm hàm nội bộ `_stone_crumble()` tổng hợp tiếng đá nứt/vỡ dải trung; bổ sung 15 SFX mới (9 P0, 6 P1) vào `build()` và `LOUD`; tự động xuất `_DEMO_NEW_SFX.ogg` trong từng thư mục theme để nghe duyệt liền mạch."
    ])
    os.makedirs(f'{outdir}/_review', exist_ok=True)
    with open(f'{outdir}/_review/SFX_REPORT.md', 'w', encoding='utf-8') as f:
        f.write('\n'.join(report_lines))
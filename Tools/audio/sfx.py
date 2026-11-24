"""22 âm/ theme: cùng vai trò, khác chất liệu. Chạy: python3 sfx.py <outdir>"""
import sys, numpy as np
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


def fin(P, x, rev=None, tail=0.4, peak=-1.0, rms=None):
    peak=min(peak,-3.0)
    y = master(x, reverb=P['reverb'] if rev is None else rev, room=P['room'], lp=P['lp'], tail=tail, peak_db=peak)
    if rms is not None:
        y = loudness_match(y, rms, peak)
    return y


def drum(P, t, key, vel):
    if P['kit'][0] == 128:
        return (t, 'kit', key, vel, 0.3)
    return (t, 'kit', key, vel, 0.4)  # Ink: taiko melodic channel


def build(name):
    P = THEMES[name]
    T = P['tonic']
    out = {}
    kitrole = 'kit'

    # --- Thao tác ---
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

    # --- Lượt chơi ---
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

    # --- Popup / kết quả ---
    x = blank(0.6)
    place(x, swish(0.24, 500, 2600, 0.35), 0)
    place(x, inst(P, ['harp'], [(0.02 + i * 0.035, 'harp', deg(P, i, 0), 55 + i * 4, 0.3) for i in range(5)], 0.6), 0, 0.8)
    out['PopupOpen'] = fin(P, x, tail=0.3, peak=-4)

    # Win fanfare ~2.4s: I  IV  V  I  (scale degrees)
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
        ns += [(0, 'harp', deg(P, i, 0), 60 + i * 3, 0.3) for i in range(0)]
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

    # Lose: gentle descending, not punishing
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

    # Ace ~1.4s: impact + riser + big chord + sparkle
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

    # --- FxTheme: chất ---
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


if __name__ == '__main__':
    outdir = sys.argv[1]
    for name in (sys.argv[2:] or THEMES):
        res = build(name)
        LOUD = {'Button': -24, 'Pick': -23, 'Place': -21, 'Draw': -23, 'Rotate': -22, 'Invalid': -21, 'GoalStep': -24,
                'Merge': -19, 'Create': -19, 'Combo': -19, 'Heart': -20, 'Club': -20, 'Spade': -19, 'Diamond': -21, 'Stamp': -19,
                'PopupOpen': -22, 'GoalDone': -18, 'Win': -16, 'Lose': -19, 'Unlock': -18, 'Ace': -15}
        for k, y in res.items():
            y = loudness_match(y, LOUD[k], -3.0)
            write(f'{outdir}/{name}/{k}.ogg', y)
            print(name, k, round(len(y) / SR, 2), 's')

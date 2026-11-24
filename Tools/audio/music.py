"""Nhạc nền vòng lặp liền mạch cho 3 theme."""
import sys, numpy as np
from engine import *

N = lambda t, ch, k, v, d: Note(t, ch, k, v, d)


def velvet():
    bpm = 92; b = 60 / bpm
    sw = lambda beat: beat * b + (0.11 * b if (beat * 2) % 2 == 1 else 0)  # swing 8ths
    # (root, chord tones rel to root for comping, scale for melody)
    C = {'Fmaj7': (53, [4, 7, 11, 14]), 'Dm7': (50, [3, 7, 10, 14]), 'Gm7': (55, [3, 7, 10, 14]), 'C7': (48, [4, 10, 14, 16]),
         'Am7': (57, [3, 7, 10, 14]), 'D7': (50, [4, 10, 14, 15]), 'F7': (53, [4, 10, 14, 16]), 'Bbmaj7': (58, [4, 7, 11, 14]),
         'Bbm6': (58, [3, 7, 9, 14]), 'C7b9': (48, [4, 10, 13, 16])}
    form = ['Fmaj7', 'Dm7', 'Gm7', 'C7', 'Am7', 'D7', 'Gm7', 'C7', 'Fmaj7', 'F7', 'Bbmaj7', 'Bbm6', 'Am7', 'D7', ('Gm7', 'C7b9'), 'Fmaj7']
    notes = []
    bars = form + form
    for i, ch in enumerate(bars):
        t0 = i * 4
        halves = ch if isinstance(ch, tuple) else (ch, ch)
        hits = [(0, halves[0], 1.2, 52), (2.5, halves[0], 0.8, 46)] if halves[0] == halves[1] else [(0, halves[0], 1.6, 52), (2, halves[1], 1.6, 50)]
        for beat, name, dur, vel in hits:
            root, tones = C[name]
            for k in tones:
                key = root + 12 + k
                while key > 74: key -= 12
                notes.append(N(sw(t0 + beat), 0, key, vel, dur * b))
        # walking bass (quarters)
        r1 = C[halves[0]][0] - 12; r2 = C[halves[1]][0] - 12
        nxt = C[(bars[(i + 1) % len(bars)] if not isinstance(bars[(i + 1) % len(bars)], tuple) else bars[(i + 1) % len(bars)][0])][0] - 12
        walk = [r1, r1 + 7 if halves[0] == halves[1] else r1 + 4, r2 if halves[0] != halves[1] else r1 + 9, nxt - 1 if (i % 2) else nxt + 1]
        for q, k in enumerate(walk):
            notes.append(N((t0 + q) * b, 1, k, 78 if q == 0 else 66, b * 0.92))
        # brushes: ride on 1,2&,3,4& ; brush snare on 2,4 ; hat pedal 2,4
        for beat, key, vel in ((0, 51, 50), (1, 51, 44), (1.5, 51, 36), (2, 51, 48), (3, 51, 44), (3.5, 51, 36)):
            notes.append(N(sw(t0 + beat), 9, key, vel, 0.2))
        for beat in (1, 3):
            notes.append(N(sw(t0 + beat), 9, 38, 38, 0.2)); notes.append(N(sw(t0 + beat), 9, 44, 40, 0.2))
    # vibraphone melody (sparse, motivic). (bar, beat, key, dur_beats)
    A = [(0, 0, 72, 1.5), (0, 1.5, 76, .5), (0, 2, 79, 1.5), (1, 0, 77, 3), (2, 1, 74, .5), (2, 1.5, 77, .5), (2, 2, 81, 1),
         (2, 3, 79, 1), (3, 0, 76, 3), (4, 0, 72, 1.5), (4, 1.5, 76, .5), (4, 2, 79, 1), (5, 0, 78, 2), (5, 2, 81, 2), (6, 0, 79, 3),
         (7, 2, 76, .5), (7, 2.5, 77, .5), (7, 3, 79, 1), (8, 0, 81, 3), (9, 1, 79, .5), (9, 1.5, 81, .5), (9, 2, 84, 2),
         (10, 0, 82, 1.5), (10, 1.5, 81, .5), (10, 2, 77, 2), (11, 0, 80, 3), (12, 0, 79, 1.5), (12, 1.5, 76, .5), (12, 2, 72, 2),
         (13, 0, 78, 3), (14, 0, 77, 1), (14, 1, 74, 1), (14, 2, 76, 1), (14, 3, 73, 1), (15, 0, 72, 3.5)]
    for rep in (0, 1):
        for bar, beat, k, d in A:
            if rep == 1 and bar < 8:  # second chorus: melody an octave-lower answer in first half for variety
                k -= 12 if bar % 2 == 0 else 0
            notes.append(N(sw((rep * 16 + bar) * 4 + beat), 2, k, 72, d * b * 0.95))
    length = len(bars) * 4 * b
    progs = {0: (0, 4), 1: (0, 32), 2: (0, 11), 9: (128, 40)}
    x = render(notes, progs, length + 4, gain=-8)
    y = master(x, reverb=0.22, room=0.55, comp=True, peak_db=-3)
    y = seamless(y[:int((length + 4) * SR)] if len(y) >= int((length + 4) * SR) else np.pad(y, ((0, int((length + 4) * SR) - len(y)), (0, 0))), 4)
    return y, length


def ink():
    bpm = 72; b = 60 / bpm
    D = 62
    penta = [0, 2, 4, 7, 9]
    def pk(i, base=D):
        return base + penta[i % 5] + 12 * (i // 5)
    # chord roots per 2 bars: D, Bm(B), G, A  -> using pentatonic-friendly voicings
    roots = [50, 47, 43, 45]
    notes = []
    bars = 24
    for bar in range(bars):
        r = roots[(bar // 2) % 4]
        t0 = bar * 4
        # koto ostinato: 8ths, pattern of pentatonic degrees around root
        pat = [0, 4, 7, 9, 12, 9, 7, 4]
        for e, k in enumerate(pat):
            key = r + 12 + k
            while (key - D) % 12 not in [0, 2, 4, 7, 9]:
                key -= 1
            notes.append(Note((t0 + e * 0.5) * b, 0, key, 58 if e % 4 == 0 else 44, b * 0.9))
        # pad drone (root + fifth), whole bars
        if bar % 2 == 0:
            notes.append(Note(t0 * b, 1, r, 40, 8 * b)); notes.append(Note(t0 * b, 1, r + 7, 34, 8 * b))
        # woodblock: beat 1 every 2 bars, soft
        if bar % 2 == 0:
            notes.append(Note(t0 * b, 3, 76, 42, 0.2))
        if bar % 8 == 7:
            notes.append(Note((t0 + 3) * b, 4, 50, 70, 0.6))   # taiko at phrase end
            notes.append(Note((t0 + 3.5) * b, 4, 50, 54, 0.6))
    # shakuhachi melody (bar, beat, pentatonic index, dur beats) — bars 4..11 and 16..23
    M = [(0, 0, 7, 2), (0, 2, 8, 2), (1, 0, 9, 3), (1, 3, 8, 1), (2, 0, 7, 4), (3, 0, 5, 1), (3, 1, 6, 1), (3, 2, 7, 2),
         (4, 0, 8, 3), (4, 3, 7, 1), (5, 0, 5, 4), (6, 0, 6, 2), (6, 2, 4, 2), (7, 0, 5, 4)]
    for start in (4, 16):
        for bar, beat, i, d in M:
            notes.append(Note(((start + bar) * 4 + beat) * b, 2, pk(i), 70, d * b * 0.95))
    # tinker bell sparkles
    for bar in range(1, bars, 4):
        notes.append(Note((bar * 4 + 2.5) * b, 5, pk(12), 40, 0.6))
    length = bars * 4 * b
    progs = {0: (0, 107), 1: (0, 89), 2: (0, 77), 3: (0, 115), 4: (0, 116), 5: (0, 112)}
    x = render(notes, progs, length + 5, gain=-8)
    y = master(x, reverb=0.30, room=0.7, lp=12000, comp=True, peak_db=-3)
    n = int((length + 5) * SR)
    y = y[:n] if len(y) >= n else np.pad(y, ((0, n - len(y)), (0, 0)))
    return seamless(y, 5), length


def neon():
    bpm = 104; b = 60 / bpm
    prog = [(57, [0, 3, 7]), (53, [0, 4, 7]), (48, [0, 4, 7]), (55, [0, 4, 7])]  # Am F C G
    notes = []
    bars = 32
    for bar in range(bars):
        r, tri = prog[bar % 4]
        t0 = bar * 4
        # pad whole note
        for k in tri:
            notes.append(Note(t0 * b, 0, r + 12 + k, 50, 4 * b * 0.98))
        # bass 8ths with octave pop
        for e in range(8):
            notes.append(Note((t0 + e * 0.5) * b, 1, r - 12 + (12 if e % 4 == 3 else 0), 84 if e % 2 == 0 else 70, b * 0.42))
        # drums (skip first 2 bars kick for intro feel? keep loopable: always on)
        for beat in range(4):
            if beat in (0, 2):
                notes.append(Note((t0 + beat) * b, 9, 36, 100, 0.2))
            if beat in (1, 3):
                notes.append(Note((t0 + beat) * b, 9, 39, 80, 0.2)); notes.append(Note((t0 + beat) * b, 9, 38, 60, 0.2))
        for e in range(8):
            notes.append(Note((t0 + e * 0.5) * b, 9, 42, 56 if e % 2 else 40, 0.1))
        if bar % 2 == 1:
            notes.append(Note((t0 + 3.5) * b, 9, 46, 50, 0.3))
        # arp 16ths (from bar 4)
        if bar >= 4:
            for s in range(16):
                k = r + 24 + [tri[0], tri[1], tri[2], 12][s % 4]
                notes.append(Note((t0 + s * 0.25) * b, 2, k, 46 if s % 4 else 58, b * 0.2))
    # lead melody bars 8-15 and 24-31 (A minor pentatonic)
    L = [(0, 0, 76, 1), (0, 1, 79, 1), (0, 2, 81, 2), (1, 0, 77, 2), (1, 2, 76, 1), (1, 3, 72, 1), (2, 0, 79, 3), (2, 3, 76, 1),
         (3, 0, 74, 4), (4, 0, 76, 1), (4, 1, 79, 1), (4, 2, 84, 2), (5, 0, 81, 2), (5, 2, 79, 2), (6, 0, 76, 2), (6, 2, 79, 2), (7, 0, 81, 4)]
    for start in (8, 24):
        for bar, beat, k, d in L:
            notes.append(Note(((start + bar) * 4 + beat) * b, 3, k, 78, d * b * 0.92))
    length = bars * 4 * b
    progs = {0: (0, 90), 1: (0, 38), 2: (0, 80), 3: (0, 81), 9: (128, 25)}
    x = render(notes, progs, length + 3, gain=-9)
    y = master(x, reverb=0.16, room=0.45, comp=True, peak_db=-3)
    n = int((length + 3) * SR)
    y = y[:n] if len(y) >= n else np.pad(y, ((0, n - len(y)), (0, 0)))
    return seamless(y, 3), length


if __name__ == '__main__':
    outdir = sys.argv[1]
    for name, fn in (('Velvet', velvet), ('Ink', ink), ('Neon', neon)):
        if len(sys.argv) > 2 and name not in sys.argv[2:]:
            continue
        y, L = fn()
        y = loudness_match(y, -20.0, -3.0)
        write(f'{outdir}/{name}/Music.ogg', y, q=4)
        print(name, 'music', round(len(y) / SR, 1), 's (form', round(L, 1), 's)')

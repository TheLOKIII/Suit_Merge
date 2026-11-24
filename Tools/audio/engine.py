"""Suit Merge audio engine: GeneralUser GS (tinysoundfont) + numpy foley + pedalboard mix."""
import numpy as np, subprocess, os
import tinysoundfont as tsf
import pedalboard as pb

SR = 44100
SF2 = os.path.join(os.path.dirname(__file__), 'GeneralUser-GS.sf2')
_rng = np.random.default_rng(7)


# ---------- instrument rendering ----------
class Note:
    __slots__ = ('t', 'ch', 'key', 'vel', 'dur', 'bend')
    def __init__(s, t, ch, key, vel, dur, bend=None):
        s.t, s.ch, s.key, s.vel, s.dur, s.bend = t, ch, key, vel, dur, bend


def render(notes, programs, length, gain=-6.0, cc=None):
    """notes: list[Note]; programs: {ch: (bank, preset)}; cc: list of (t, ch, ctrl, val). Returns stereo float32 (n,2)."""
    syn = tsf.Synth(gain=gain, samplerate=SR)
    sid = syn.sfload(SF2)
    for ch, (bank, prog) in programs.items():
        syn.program_select(ch, sid, bank, prog, is_drums=(bank == 128))
        syn.control_change(ch, 91, 0)   # no built-in reverb send; we add our own
    ev = []
    for n in notes:
        ev.append((n.t, 1, n))
        ev.append((n.t + n.dur, 0, n))
    for c in (cc or []):
        ev.append((c[0], 2, c))
    ev.sort(key=lambda e: (e[0], e[1]))
    total = int(length * SR)
    out = np.zeros((total, 2), np.float32)
    pos = 0
    for t, kind, n in ev:
        s = min(int(t * SR), total)
        if s > pos:
            buf = np.frombuffer(syn.generate(s - pos), dtype=np.float32).reshape(-1, 2)
            out[pos:s] = buf
            pos = s
        if kind == 1:
            syn.noteon(n.ch, n.key, n.vel)
        elif kind == 0:
            syn.noteoff(n.ch, n.key)
        else:
            syn.control_change(n[1], n[2], n[3])
    if pos < total:
        out[pos:] = np.frombuffer(syn.generate(total - pos), dtype=np.float32).reshape(-1, 2)
    return out


# ---------- foley / synthesis ----------
def env(n, a=0.002, d=None, curve=4.0):
    t = np.arange(n) / SR
    e = np.ones(n)
    na = max(1, int(a * SR))
    e[:na] = np.linspace(0, 1, na)
    tail = np.arange(n - na) / max(1, n - na)
    e[na:] = (1 - tail) ** curve
    return e


def bandnoise(dur, lo, hi, a=0.002, curve=4.0, sweep=None):
    n = int(dur * SR)
    x = _rng.standard_normal(n)
    X = np.fft.rfft(x)
    f = np.fft.rfftfreq(n, 1 / SR)
    X[(f < lo) | (f > hi)] = 0
    y = np.fft.irfft(X, n)
    if sweep:  # (f0,f1) moving bandpass via short-time filtering approximation
        f0, f1 = sweep
        seg = 512
        out = np.zeros(n)
        for i in range(0, n, seg):
            k = i / n
            c = f0 * (f1 / f0) ** k
            sl = x[i:i + seg * 2]
            S = np.fft.rfft(sl, seg * 2)
            ff = np.fft.rfftfreq(seg * 2, 1 / SR)
            S *= np.exp(-((np.log(ff + 1) - np.log(c)) ** 2) / 0.35)
            s2 = np.fft.irfft(S, seg * 2)[:min(seg, n - i)]
            out[i:i + len(s2)] += s2 * np.hanning(seg * 2)[:len(s2)] * 0 + s2
        y = out
    y = y / (np.max(np.abs(y)) + 1e-9)
    return y * env(n, a, curve=curve)


def sine_thump(dur, f0, f1, curve=6):
    n = int(dur * SR)
    t = np.arange(n) / SR
    f = f0 * (f1 / f0) ** (t / dur)
    ph = 2 * np.pi * np.cumsum(f) / SR
    return np.sin(ph) * env(n, 0.001, curve=curve)


def card_tap(dur=0.14, bright=1.0):
    """Paper card meeting felt/wood: sharp click + papery noise + low body."""
    click = bandnoise(0.025, 2500, 9000, 0.0005, curve=8) * 0.8 * bright
    paper = bandnoise(dur, 900, 6000, 0.001, curve=5) * 0.35
    body = sine_thump(dur, 180, 90, curve=7) * 0.6
    out = np.zeros(int(dur * SR))
    out[:len(click)] += click
    out += paper[:len(out)] + body[:len(out)]
    return out


def swish(dur, f0, f1, level=0.6):
    n = int(dur * SR)
    x = _rng.standard_normal(n)
    out = np.zeros(n)
    hop = 256
    win = np.hanning(1024)
    for i in range(0, n - 1024, hop):
        k = i / n
        c = f0 * (f1 / f0) ** k
        S = np.fft.rfft(x[i:i + 1024] * win)
        ff = np.fft.rfftfreq(1024, 1 / SR)
        S *= np.exp(-((np.log(ff + 1) - np.log(c)) ** 2) / 0.25)
        out[i:i + 1024] += np.fft.irfft(S, 1024) * win
    out /= np.max(np.abs(out)) + 1e-9
    shape = np.sin(np.pi * np.linspace(0, 1, n)) ** 1.5
    return out * shape * level


def mono_to_st(x, pan=0.0):
    l = np.cos((pan + 1) * np.pi / 4)
    r = np.sin((pan + 1) * np.pi / 4)
    return np.stack([x * l * 1.414, x * r * 1.414], 1).astype(np.float32)


def place(dst, src, t, gain=1.0):
    s = int(t * SR)
    if src.ndim == 1:
        src = mono_to_st(src)
    e = min(len(dst), s + len(src))
    if e > s:
        dst[s:e] += src[:e - s] * gain
    return dst


def blank(dur):
    return np.zeros((int(dur * SR), 2), np.float32)


# ---------- mixing ----------
def master(x, reverb=0.18, room=0.35, hp=60, lp=None, comp=True, peak_db=-1.0, width=1.0, tail=0.0):
    if tail > 0:
        x = np.concatenate([x, np.zeros((int(tail * SR), 2), np.float32)])
    fx = [pb.HighpassFilter(hp)]
    if lp:
        fx.append(pb.LowpassFilter(lp))
    if comp:
        fx.append(pb.Compressor(threshold_db=-14, ratio=2.5, attack_ms=3, release_ms=120))
    if reverb > 0:
        fx.append(pb.Reverb(room_size=room, damping=0.5, wet_level=reverb, dry_level=1.0, width=width))
    fx.append(pb.Limiter(threshold_db=-1.5, release_ms=60))
    y = pb.Pedalboard(fx)(x.T.astype(np.float32), SR).T
    # trim trailing silence
    a = np.max(np.abs(y), 1)
    nz = np.where(a > 10 ** (-60 / 20))[0]
    if len(nz):
        y = y[:nz[-1] + int(0.02 * SR)]
    # fade last 15 ms
    f = min(len(y), int(0.015 * SR))
    y[-f:] *= np.linspace(1, 0, f)[:, None]
    pk = np.max(np.abs(y)) + 1e-9
    y = y * (10 ** (peak_db / 20) / pk)
    return y.astype(np.float32)


def loudness_match(y, target_rms_db=-18.0, peak_db=-1.0):
    rms = 20 * np.log10(np.sqrt(np.mean(y ** 2)) + 1e-9)
    g = 10 ** ((target_rms_db - rms) / 20)
    y = y * g
    pk = np.max(np.abs(y))
    if pk > 10 ** (peak_db / 20):
        y = y * (10 ** (peak_db / 20) / pk)
    return y


def _decode_peak(path):
    r = subprocess.run(['ffmpeg', '-loglevel', 'error', '-i', path, '-f', 'f32le', '-'], capture_output=True).stdout
    a = np.frombuffer(r, np.float32)
    return float(np.max(np.abs(a))) if len(a) else 0.0


def write(path, y, q=5, max_peak_db=-1.0):
    _write(path, y, q)
    for _ in range(3):
        pk = _decode_peak(path)
        lim = 10 ** (max_peak_db / 20)
        if pk <= lim:
            break
        y = y * (lim / pk * 0.97)
        _write(path, y, q)


def _write(path, y, q=5):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    raw = path + '.f32'
    y.astype(np.float32).tofile(raw)
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'f32le', '-ar', str(SR), '-ac', '2', '-i', raw,
                    '-c:a', 'libvorbis', '-q:a', str(q), path], check=True)
    os.remove(raw)


def seamless(y, tail_s):
    """Fold the render's reverb tail (last tail_s) back onto the start so the loop is seamless."""
    n = int(tail_s * SR)
    body, tail = y[:-n].copy(), y[-n:]
    body[:n] += tail
    return body

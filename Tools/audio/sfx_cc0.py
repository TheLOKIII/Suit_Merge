"""Suit Merge — bước S (01/12/2026): bộ SFX Velvet từ âm THU THẬT, giấy phép CC0.

Nguồn (tải về SuitMerge_KhoArt/Audio/_Nguon_CC0/, mỗi bộ 1 thư mục, giữ file giấy phép):
  kenney_casino, kenney_interface, kenney_rpg, kenney_jingles (Kenney, CC0)
  rubberduck_breaking (rubberduck, CC0) · antumdeluge_xylophone (CC0) · pwl_bell (CC0)
  wubitog_pops (CC0) · starninjas_coins (CC0)
Hướng "pha trộn": thao tác = lá bài / phỉnh thật; ghép / thưởng = xylophone, chuông, pop, kèn sax jazz (hợp nhạc nền lounge).

Mỗi âm = công thức các lớp: (nguồn, bắt đầu s, độ dài s, cao độ bán cung, tốc độ, dB, thời điểm đặt s, bộ lọc thêm).
Xử lý chung Velvet: lọc thấp ≤ 60 Hz, cắt chói > 8,5 kHz, vang phòng nhỏ (lounge), âm vào ≤ 2 ms, đuôi tắt dần,
đưa về RMS nhóm (UI −24 / thao tác −22 / chính −20 / lớn −18) với trần đỉnh (−6 / −4 / −3 / −1) bằng bộ hạn biên mềm.
Chạy: python sfx_cc0.py <thư mục nguồn _Nguon_CC0> <thư mục ra> [--demo]
Cần: numpy, ffmpeg.
"""
import argparse
import subprocess
from pathlib import Path

import numpy as np

SR = 44100

# ------------------------------------------------------------------ nguồn
SRC = {
    "C": "kenney_casino/Audio/",
    "I": "kenney_interface/Audio/",
    "R": "kenney_rpg/OGG/",
    "JS": "kenney_jingles/OGG/jingles_SAX/",
    "JP": "kenney_jingles/OGG/jingles_PIZZA/",
    "JT": "kenney_jingles/OGG/jingles_STEEL/",
    "D": "rubberduck_breaking/",
    "X": "antumdeluge_xylophone/",
    "B": "pwl_bell/",
    "P": "wubitog_pops/3pops/",
    "K": "starninjas_coins/",
    "F": "farfadet46_pop/",
}

GROUP = {
    "Button": "Ui", "ToggleOn": "Ui", "ToggleOff": "Ui", "PopupOpen": "Ui",
    "Pick": "Action", "Place": "Action", "Rotate": "Action", "Draw": "Action", "Invalid": "Action", "BoosterDenied": "Action",
    "BombTick": "Action", "CardFlip": "Action", "BombExplode": "Big",   # E7
    "Win": "Big", "Lose": "Big", "Ace": "Big", "Spade": "Big",   # S9b: ♠ phá 3×3 = khoảnh khắc lớn "Unlock": "Big", "GoalDone": "Big", "ChestOpen": "Big", "Purchase": "Big", "ThemeEquip": "Big",
}
TARGET = {"Ui": (-24, -6), "Action": (-22, -4), "Main": (-20, -3), "Big": (-18, -1)}
STEREO = {"Win", "Lose", "Unlock", "ChestOpen", "GoalDone", "Spade", "BombExplode"}
# Bước S9: âm có đoạn mở đầu cố ý (♠ gom lực 0,16 s trước tiếng BÙM) — không cắt lặng đầu, không đo "âm vào ≤ 1 ms"
KEEP_LEAD = {"Spade"}
SPADE_BOOM = 0.16


def L(src, start=0.0, dur=None, semi=0.0, tempo=1.0, db=0.0, at=0.0, flt="", rev=False, last=False):
    """1 lớp âm. last = lấy <dur> giây CUỐI (vd âm đảo ngược: đoạn to dồn về cuối, khớp đúng điểm nổ)."""
    return dict(src=src, start=start, dur=dur, semi=semi, tempo=tempo, db=db, at=at, flt=flt, rev=rev, last=last)


# Nốt xylophone đồ chơi (file -2: D5 E5 G5 A5 D6) — cắt theo điểm vào nốt tự dò (xem xylo_note)
XYLO = "X:child's_xylophone-2.wav"

# ------------------------------------------------------------------ công thức 36 âm (Velvet)
RECIPES = {
    # --- thao tác: lá bài thật
    # Bước S6 (01/12): Nhấc = "tách" rất ngắn (chỉ khoảnh khắc chạm, không sột soạt), nhỏ hơn Đặt 4 dB; 3 biến thể luân phiên
    "Pick": [L("C:card-place-2.ogg", 0.0, 0.06, semi=3, flt="highpass=f=1200,lowpass=f=6000")],
    "Pick_2": [L("C:chips-collide-2.ogg", 0.0, 0.05, semi=-5, db=-3, flt="highpass=f=1200,lowpass=f=5500")],
    "Pick_3": [L("C:card-slide-4.ogg", 0.0, 0.045, semi=4, flt="highpass=f=1400,lowpass=f=6000")],
    # Đặt = tiếng chính của lượt (giữ mức); 3 biến thể từ 3 bản thu khác nhau
    "Place": [L("C:card-place-1.ogg", 0.0, 0.19), L("R:bookPlace2.ogg", 0.0, 0.12, semi=-5, db=-14, flt="lowpass=f=1500")],
    "Place_2": [L("C:card-place-3.ogg", 0.0, 0.19, flt="lowpass=f=6000"), L("R:bookPlace1.ogg", 0.0, 0.12, semi=-5, db=-14, flt="lowpass=f=1500")],
    "Place_3": [L("C:card-place-4.ogg", 0.0, 0.19, flt="lowpass=f=6000"), L("R:bookPlace3.ogg", 0.0, 0.12, semi=-5, db=-14, flt="lowpass=f=1500")],
    "Rotate": [L("C:card-fan-1.ogg", 0.0, 0.15, semi=1, flt="highpass=f=300,lowpass=f=5200")],
    # Bước S6: Rút = lật / phẩy lá giấy nhẹ (khác hẳn chất trượt của Nhấc), nhỏ hơn Đặt 4 dB; 3 biến thể
    "Draw": [L("R:bookFlip3.ogg", 0.0, 0.18, semi=-4, flt="lowpass=f=2800")],
    "Draw_2": [L("R:bookFlip2.ogg", 0.0, 0.18, semi=-3, flt="lowpass=f=2600")],
    "Draw_3": [L("R:cloth2.ogg", 0.0, 0.18, tempo=1.4, flt="lowpass=f=2800")],
    "Invalid": [L("D:bfh1_wood_hit_02.ogg", 0.0, 0.12, semi=-2, flt="lowpass=f=2500"),
                L("D:bfh1_wood_hit_02.ogg", 0.0, 0.14, semi=-4, db=-3, at=0.1, flt="lowpass=f=2200")],
    # --- giao diện: phỉnh đặt xuống bàn, giấy / vải
    "Button": [L("C:chip-lay-3.ogg", 0.0, 0.09, semi=2)],
    "ToggleOn": [L("C:chip-lay-3.ogg", 0.0, 0.12, semi=5)],
    "ToggleOff": [L("C:chip-lay-3.ogg", 0.0, 0.12, semi=-3)],
    "PopupOpen": [L("R:cloth2.ogg", 0.0, 0.2, tempo=1.6), L("C:card-place-1.ogg", 0.0, 0.1, db=-10, at=0.08)],
    # --- ghép & thưởng: pop + xylophone
    "Merge": [L("P:pop1.ogg", 0.0, 0.18), L(XYLO + "#2", 0.0, 0.33, db=-4, at=0.02)],          # pop + G5
    "Create": [L("C:card-place-2.ogg", 0.0, 0.14, db=-3, flt="lowpass=f=6000"), L(XYLO + "#1", 0.0, 0.26, db=-3, at=0.03)],  # E5
    "Combo": [L("P:pop3.ogg", 0.0, 0.14, db=-6), L(XYLO + "#0", 0.0, 0.4, semi=-2, at=0.01)],   # D5 → C5 (game nâng 12 %/nấc)
    "TierUp": [L("X:child's_xylophone-1.wav", 0.0, 0.9, tempo=1.7), L("B:bell_ding2.wav", 0.0, 0.3, semi=-3, db=-12, at=0.38)],
    "GoalStep": [L(XYLO + "#3", 0.0, 0.36)],                                                     # A5
    "GoalDone": [L("JP:jingles_PIZZA10.ogg", 0.0, 0.8), L("B:bell_ding2.wav", 0.0, 0.5, semi=-1, db=-6, at=0.55)],
    "Ace": [L("JS:jingles_SAX02.ogg", 0.0, 0.87), L("B:bell_ding2.wav", 0.0, 0.6, db=-4, at=0.72), L(XYLO + "#4", 0.0, 0.4, db=-8, at=0.78)],
    "Unlock": [L("R:metalLatch.ogg", 0.0, 0.2, db=-6, flt="lowpass=f=5000"), L("JT:jingles_STEEL10.ogg", 0.0, 0.91, db=-1, at=0.12)],
    "Win": [L("JS:jingles_SAX10.ogg", 0.0, 0.64), L(XYLO, 0.0, 1.7, db=-5, at=0.5),
            L("C:chips-handle-5.ogg", 0.0, 0.8, db=-14, at=0.62, flt="lowpass=f=6000")],
    "Lose": [L("JS:jingles_SAX07.ogg", 0.0, 1.74)],
    # --- hiệu ứng 4 chất (bước S9, 02/12 — bạn chốt: ♠ Nổ phép · ♦ Xu rơi + ting · ♥ Nảy bong bóng · ♣ Chia bài)
    # ♦ 3 tiếng xu leng keng cách 70 ms (×3), cao dần, rồi "ting" pha lê
    "Diamond": [L("K:coin.1.ogg", 0.0, 0.12, semi=-3, flt="lowpass=f=6500"), L("C:chips-collide-1.ogg", 0.0, 0.05, db=-10),
                L("K:coin.4.ogg", 0.0, 0.12, semi=-2, at=0.07, flt="lowpass=f=6500"), L("C:chips-collide-3.ogg", 0.0, 0.05, db=-10, at=0.07),
                L("K:coin.7.ogg", 0.0, 0.12, semi=-1, at=0.14, flt="lowpass=f=6500"), L("C:chips-collide-1.ogg", 0.0, 0.05, semi=2, db=-10, at=0.14),
                L("B:bell_ding2.wav", 0.0, 0.45, semi=5, db=-3, at=0.22), L("I:glass_002.ogg", 0.0, 0.06, semi=12, db=-12, at=0.22)],
    # ♥ "bóp" dày, tròn: pop C5 (như cũ) + pop thấp làm thân + đuôi ngân C5 rất nhỏ; cắt chói > 5 kHz để nấc 3 (+24 %) vẫn êm
    "HeartStep": [L("P:pop1.ogg", 0.0, 0.2, semi=8, flt="lowpass=f=5000"), L("P:pop1.ogg", 0.0, 0.18, semi=-4, db=-5, flt="lowpass=f=3000"),
                  L("F:pop.ogg", 0.0, 0.05, semi=-2, db=-9, flt="lowpass=f=5000"),
                  L("P:pop1.ogg", 0.0, 0.14, semi=10, db=-13, at=0.045, flt="lowpass=f=5000")],   # bóp đôi nhỏ dội lại · game nâng 12 %/nấc
    # ♣ búng 1 lá bài ra bàn "tách" gọn + "ting" nhỏ
    "Club": [L("C:card-slide-6.ogg", 0.0, 0.09, semi=1, flt="lowpass=f=7000"), L("C:card-place-3.ogg", 0.0, 0.13, db=-2, at=0.03, flt="lowpass=f=6500"),
             L(XYLO + "#4", 0.0, 0.22, db=-12, at=0.07)],
    # ♠ Nổ phép: gom lực 0–0,16 s (âm đẩy lá + va chạm ĐẢO NGƯỢC, to dần về điểm nổ) → BÙM trầm ở 0,16 s
    #   (cửa gỗ đóng hạ quãng + "bong" rất trầm + va chạm tròn) → lá bài / phỉnh văng tản → lấp lánh nhỏ
    "Spade": [L("C:card-shove-3.ogg", 0.0, SPADE_BOOM, rev=True, last=True, db=-6, flt="lowpass=f=5000"),
              L("D:bfh1_hit_07.ogg", 0.0, 0.12, semi=-3, rev=True, last=True, db=-8, at=SPADE_BOOM - 0.12, flt="lowpass=f=3000"),
              # S9b (02/12, bạn: "hơi yếu, không lực"): cú đánh sắc đúng đầu BÙM + tầng siêu trầm "ùm"
              L("D:bfh1_hit_01.ogg", 0.0, 0.08, semi=-3, db=-1, at=SPADE_BOOM, flt="lowpass=f=7000"),
              L("D:bfh1_rock_hit_01.ogg", 0.0, 0.1, semi=-4, db=-5, at=SPADE_BOOM, flt="lowpass=f=5000"),
              L("SYN:sub", 0.0, 0.32, db=2, at=SPADE_BOOM),
              L("R:doorClose_4.ogg", 0.123, 0.3, semi=-5, db=3, at=SPADE_BOOM, flt="lowpass=f=1600"),   # bỏ tiếng chốt, lấy cú thịch
              L("I:bong_001.ogg", 0.0, 0.05, semi=-2, at=SPADE_BOOM),
              L("D:bfh1_hit_07.ogg", 0.0, 0.3, semi=-4, db=-1, at=SPADE_BOOM, flt="lowpass=f=3000"),
              L("C:card-shove-1.ogg", 0.0, 0.3, db=-18, at=SPADE_BOOM + 0.04, flt="lowpass=f=6000"),
              L("C:cards-pack-open-1.ogg", 0.0, 0.25, semi=2, db=-18, at=SPADE_BOOM + 0.1, flt="lowpass=f=6000"),
              L("C:chips-collide-1.ogg", 0.0, 0.05, db=-17, at=SPADE_BOOM + 0.14),
              L("C:chips-collide-3.ogg", 0.0, 0.05, semi=-2, db=-19, at=SPADE_BOOM + 0.22),
              L("B:bell_ding2.wav", 0.0, 0.4, semi=12, db=-20, at=SPADE_BOOM + 0.18),
              L("I:glass_005.ogg", 0.0, 0.05, semi=7, db=-17, at=SPADE_BOOM + 0.14)],
    "Stamp": [L("R:bookPlace2.ogg", 0.0, 0.2), L("R:chop.ogg", 0.0, 0.12, semi=-4, db=-10, flt="lowpass=f=2000")],
    # --- booster
    "BoosterUndo": [L("C:card-slide-2.ogg", 0.0, 0.48, rev=True, flt="lowpass=f=5500")],
    "BoosterSwap": [L("C:card-slide-3.ogg", 0.0, 0.26, flt="lowpass=f=5500"), L("C:card-slide-2.ogg", 0.0, 0.24, db=-2, at=0.16, flt="lowpass=f=5500")],
    "BoosterHammerReady": [L("R:metalClick.ogg", 0.0, 0.36, semi=-3, flt="lowpass=f=5500"), L("C:chip-lay-3.ogg", 0.0, 0.1, semi=-2, db=-6)],
    "BoosterHammerHit": [L("D:bfh1_wood_hit_02.ogg", 0.0, 0.3), L("D:bfh1_wood_breaking_03.ogg", 0.0, 0.3, db=-6, at=0.03, flt="lowpass=f=5000"),
                         L("D:bfh1_hit_02.ogg", 0.0, 0.5, db=-6)],
    "BoosterJoker": [L("JP:jingles_PIZZA02.ogg", 0.0, 0.85), L(XYLO + "#4", 0.0, 0.3, db=-9, at=0.6)],
    "BoosterDenied": [L("JS:jingles_SAX09.ogg", 0.0, 0.3, db=0, flt="lowpass=f=4000")],
    # --- vật cản
    "StoneHit": [L("D:bfh1_rock_hit_01.ogg", 0.0, 0.13, flt="lowpass=f=4500"), L("D:bfh1_rock_falling_07.ogg", 0.0, 0.2, db=-3, at=0.03, flt="lowpass=f=4500"), L("D:bfh1_wood_hit_02.ogg", 0.0, 0.15, semi=-5, db=-8)],
    "StoneBreak": [L("D:bfh1_rock_breaking_02.ogg", 0.0, 0.55, flt="lowpass=f=4500"), L("D:bfh1_rock_hit_01.ogg", 0.0, 0.13, db=-3, flt="lowpass=f=4000"), L("D:bfh1_hit_02.ogg", 0.0, 0.4, db=-8)],
    # --- bước E7 (02/12): âm riêng cho vật cản (trước đây mượn Draw / StoneHit / StoneBreak / Button / ToggleOn)
    # Lật lá úp: lá trượt "phạch" + chạm bàn gọn + ting nhỏ (lá lộ mặt)
    "CardFlip": [L("C:card-slide-5.ogg", 0.0, 0.1, semi=2, flt="highpass=f=500,lowpass=f=6500"),
                 L("C:card-place-2.ogg", 0.0, 0.1, db=-4, at=0.06, flt="lowpass=f=6000"),
                 L(XYLO + "#4", 0.0, 0.25, db=-15, at=0.08)],
    # Băng nứt (−1 lớp): tiếng kính rạn mỏng, sắc, ngắn
    "IceCrack": [L("D:bfh1_glass_hit_01.ogg", 0.0, 0.16, semi=3, flt="highpass=f=900,lowpass=f=7500"),
                 L("I:glass_003.ogg", 0.0, 0.06, semi=5, db=-8, at=0.01),
                 L("D:bfh1_hit_05.ogg", 0.0, 0.08, semi=4, db=-14, flt="lowpass=f=4000")],
    # Băng tan hẳn: vỡ băng + mảnh rơi leng keng + lấp lánh nhẹ
    "IceBreak": [L("D:bfh1_glass_breaking_02.ogg", 0.0, 0.5, semi=2, flt="highpass=f=400,lowpass=f=7500"),
                 L("D:bfh1_glass_falling_02.ogg", 0.0, 0.35, semi=3, db=-8, at=0.12, flt="lowpass=f=7000"),
                 L("B:bell_ding2.wav", 0.0, 0.4, semi=12, db=-17, at=0.06)],
    # Bom đếm lùi: tích tắc đồng hồ (game nâng cao độ + to hơn khi CD ≤ 3)
    "BombTick": [L("I:tick_002.ogg", 0.0, 0.07, flt="lowpass=f=6000"),
                 L("C:chip-lay-3.ogg", 0.0, 0.05, semi=7, db=-12)],
    # Gỡ bom: "tách" ngắt kíp kim loại + hai nốt nhẹ nhõm đi lên
    "BombDefuse": [L("R:metalClick.ogg", 0.0, 0.18, semi=2, db=4, flt="lowpass=f=6000"),
                   L("C:chip-lay-3.ogg", 0.0, 0.06, semi=-2, db=-2),
                   L(XYLO + "#2", 0.0, 0.22, db=-11, at=0.12), L(XYLO + "#4", 0.0, 0.32, db=-11, at=0.22)],
    # Bom nổ: BÙM trầm (siêu trầm + cú đánh + cửa đóng hạ quãng) → mảnh vỡ văng (không có đoạn gom lực như ♠)
    "BombExplode": [L("SYN:sub", 0.0, 0.45, db=3),
                    L("D:bfh1_hit_07.ogg", 0.0, 0.35, semi=-6, flt="lowpass=f=2500"),
                    L("R:doorClose_4.ogg", 0.123, 0.3, semi=-7, db=2, flt="lowpass=f=1400"),
                    L("D:bfh1_rock_breaking_01.ogg", 0.0, 0.6, semi=-3, db=-5, at=0.03, flt="lowpass=f=4000"),
                    L("D:bfh1_metal_falling_02.ogg", 0.0, 0.4, db=-16, at=0.18, flt="lowpass=f=5000")],
    # Ô ấn kích hoạt: chuông phép sáng bừng + vút lên + lấp lánh
    "SigilTrigger": [L("I:maximize_004.ogg", 0.0, 0.25, db=-8, flt="lowpass=f=6500"),
                     L("B:bell_ding2.wav", 0.0, 0.6, semi=7, db=-2, at=0.04),
                     L(XYLO + "#4", 0.0, 0.3, db=-9, at=0.06),
                     L("I:glass_005.ogg", 0.0, 0.05, semi=12, db=-15, at=0.1)],
    # --- kinh tế
    "CoinGain": [L("R:handleCoins.ogg", 0.05, 0.55, flt="lowpass=f=5000"), L(XYLO + "#3", 0.0, 0.3, db=-10, at=0.05)],
    "Purchase": [L("R:handleCoins.ogg", 0.05, 0.6, flt="lowpass=f=6500"), L("C:chips-stack-3.ogg", 0.0, 0.35, db=-8, at=0.08, flt="lowpass=f=6000"),
                 L("B:bell_ding2.wav", 0.0, 0.5, db=-6, at=0.32)],
    "ThemeEquip": [L("C:card-fan-2.ogg", 0.05, 0.45, db=-4, flt="lowpass=f=6000"), L("X:child's_xylophone-1.wav", 0.0, 0.9, tempo=1.4, at=0.12)],
    "ChestOpen": [L("R:creak2.ogg", 0.0, 0.7, db=-3), L("R:handleCoins.ogg", 0.05, 0.6, db=-4, at=0.45, flt="lowpass=f=6500"),
                  L("B:bell_ding2.wav", 0.0, 0.6, db=-6, at=0.7)],
}
FILE = {"HeartStep": "Heart"}

# ------------------------------------------------------------------ biến thể theme (bước S7)
# Cùng nguồn + công thức Velvet đã duyệt, đổi màu âm:
#   semi  = cao độ chung (bán cung) — KHÔNG áp cho Combo / HeartStep (giữ gốc C5, game nâng 12 %/nấc)
#   flt   = bộ lọc thêm cho mọi lớp
THEMES = {
    "Velvet": dict(semi=0.0, flt=""),
    # Thủy Mặc: ấm, mềm — trầm 1,5 bán cung, cắt sáng, ấm dải trầm-trung
    "Ink": dict(semi=-1.5, flt="lowpass=f=4200,equalizer=f=280:t=q:w=1.2:g=2"),
    # Neon: sáng, ngân — cao 1,5 bán cung, sáng nhẹ dải cao (vẫn chặn chói > 9 kHz)
    "Neon": dict(semi=1.5, flt="treble=g=4:f=3500,lowpass=f=9500"),
}
KEEP_PITCH = {"Combo", "HeartStep"}
OVERRIDES = {
    "Ink": {
        # nhạc cụ ấm: dây gảy pizzicato thay kèn sax / trống thép
        "Win": [L("JP:jingles_PIZZA10.ogg", 0.0, 0.8), L(XYLO, 0.0, 1.7, db=-5, at=0.62),
                L("C:chips-handle-5.ogg", 0.0, 0.8, db=-16, at=0.75, flt="lowpass=f=4500")],
        "Lose": [L("JP:jingles_PIZZA07.ogg", 0.0, 1.32)],
        "Ace": [L("JP:jingles_PIZZA02.ogg", 0.0, 0.96), L("B:bell_ding4.wav", 0.0, 0.8, semi=5, db=-4, at=0.8)],
        "Unlock": [L("R:metalLatch.ogg", 0.0, 0.2, db=-3, flt="lowpass=f=4000"), L("JP:jingles_PIZZA15.ogg", 0.0, 0.81, at=0.12)],
        "GoalDone": [L("JP:jingles_PIZZA08.ogg", 0.0, 0.57), L("B:bell_ding4.wav", 0.0, 0.7, semi=5, db=-5, at=0.42)],
        "BoosterJoker": [L(XYLO, 0.0, 1.2, tempo=1.5), L("B:bell_ding4.wav", 0.0, 0.5, semi=9, db=-10, at=0.55)],
        "BoosterDenied": [L("JP:jingles_PIZZA09.ogg", 0.0, 0.3, flt="lowpass=f=3500")],
    },
    "Neon": {
        # nhạc cụ sáng: trống thép
        "Win": [L("JT:jingles_STEEL10.ogg", 0.0, 0.91), L(XYLO, 0.0, 1.7, semi=2, db=-6, at=0.62),
                L("C:chips-handle-5.ogg", 0.0, 0.8, db=-14, at=0.8, flt="lowpass=f=7000")],
        "Lose": [L("JT:jingles_STEEL07.ogg", 0.0, 1.55)],
        "Ace": [L("JT:jingles_STEEL02.ogg", 0.0, 1.39), L("B:bell_ding2.wav", 0.0, 0.5, semi=5, db=-8, at=1.0)],
        "Unlock": [L("R:metalLatch.ogg", 0.0, 0.2, db=-6, flt="lowpass=f=6000"), L("JT:jingles_STEEL04.ogg", 0.0, 0.91, at=0.12)],
        "GoalDone": [L("JT:jingles_STEEL08.ogg", 0.0, 0.8), L("B:bell_ding2.wav", 0.0, 0.5, semi=4, db=-6, at=0.45)],
        "BoosterJoker": [L("JT:jingles_STEEL02.ogg", 0.0, 0.95), L(XYLO + "#4", 0.0, 0.3, semi=2, db=-9, at=0.7)],
        "BoosterDenied": [L("JT:jingles_STEEL09.ogg", 0.0, 0.3, flt="lowpass=f=5000")],
    },
}


def recipes_for(theme):
    """Công thức 36 âm (+ biến thể) cho theme: Velvet giữ nguyên; theme khác = thay riêng + cao độ / lọc chung."""
    cfg = THEMES[theme]; out = {}
    for name, layers in RECIPES.items():
        src = OVERRIDES.get(theme, {}).get(name, layers)
        new = []
        for l in src:
            l = dict(l)
            if base(name) not in KEEP_PITCH: l["semi"] = l["semi"] + cfg["semi"]
            if cfg["flt"]: l["flt"] = (l["flt"] + "," if l["flt"] else "") + cfg["flt"]
            new.append(l)
        out[name] = new
    return out


# ------------------------------------------------------------------ xử lý
def decode(path, start, dur, semi, tempo, flt, rev):
    chain = []
    if semi:
        r = 2 ** (semi / 12)
        chain += [f"asetrate={SR * r:.3f}", f"aresample={SR}"]
    if tempo != 1.0:
        t = tempo
        while t > 2.0: chain.append("atempo=2.0"); t /= 2.0
        chain.append(f"atempo={t:.4f}")
    if flt: chain.append(flt)
    if rev: chain.append("areverse")
    cmd = ["ffmpeg", "-v", "error", "-i", str(path), "-ac", "1", "-ar", str(SR)]
    if chain: cmd += ["-af", ",".join(chain)]
    cmd += ["-f", "f32le", "-"]
    x = np.frombuffer(subprocess.run(cmd, capture_output=True, check=True).stdout, dtype=np.float32).copy()
    return x


def trim_lead(x, rel_db=-40):
    a = np.abs(x)
    if a.max() <= 0: return x
    idx = np.where(a > a.max() * 10 ** (rel_db / 20))[0]
    s = max(0, idx[0] - int(0.001 * SR)) if len(idx) else 0
    return x[s:]


def fade(x, fin=0.001, fout=0.03):
    n = len(x); x = x.copy()
    a = min(int(fin * SR), n); b = min(int(fout * SR), n)
    if a: x[:a] *= np.linspace(0, 1, a)
    if b: x[-b:] *= np.linspace(1, 0, b) ** 2
    return x


_xylo_cache = {}


def xylo_note(path, k):
    """Nốt thứ k (0-based) của file xylophone: cắt từ điểm vào nốt k tới điểm vào nốt k+1."""
    if path not in _xylo_cache:
        x = decode(path, 0, None, 0, 1.0, "", False)
        hop = 256; e = np.array([np.sqrt(np.mean(x[i:i + 512] ** 2)) for i in range(0, len(x) - 512, hop)])
        d = np.diff(np.concatenate([[0], e])); thr = e.max() * 0.08
        on = [i for i in range(1, len(e) - 1) if d[i] > thr and e[i] >= e[i - 1]]
        ons = []
        for i in on:
            if not ons or i - ons[-1] > 8: ons.append(i)
        _xylo_cache[path] = (x, [max(0, o * hop - 64) for o in ons])
    x, ons = _xylo_cache[path]
    s = ons[min(k, len(ons) - 1)]
    e = ons[k + 1] if k + 1 < len(ons) else len(x)
    return x[s:e]


def synth(kind, dur):
    """Lớp tự tạo (không phải bản thu): 'sub' = siêu trầm "ùm" — sine trượt 95 → 42 Hz, vào 2 ms, tắt dần mũ."""
    n = int(dur * SR); t = np.arange(n) / SR
    if kind == "sub":
        f = 42 + 53 * np.exp(-t / 0.06)
        ph = 2 * np.pi * np.cumsum(f) / SR
        env = np.minimum(1, t / 0.002) * np.exp(-t / 0.11)
        return (np.sin(ph) * env * 0.9).astype(np.float32)
    raise ValueError(kind)


def layer(root, ly):
    spec = ly["src"]; note = None
    if spec.startswith("SYN:"):
        x = synth(spec[4:], ly["dur"])
        return fade(x, 0.001, 0.03) * 10 ** (ly["db"] / 20)
    if "#" in spec: spec, note = spec.split("#"); note = int(note)
    key, name = spec.split(":", 1)
    path = Path(root) / SRC[key] / name
    if note is not None:
        x = xylo_note(path, note)
        if ly["semi"] or ly["flt"]:
            tmp = Path(root) / "_tmp_note.wav"
            write_wav(tmp, x)
            x = decode(tmp, 0, None, ly["semi"], ly["tempo"], ly["flt"], ly["rev"])
    else:
        x = decode(path, 0, None, ly["semi"], ly["tempo"], ly["flt"], ly["rev"])
    x = trim_lead(x)
    s = int(ly["start"] * SR)
    x = x[s:]
    if ly.get("last"):  # bỏ lặng ở cuối (âm đảo ngược: lặng đầu file gốc thành lặng cuối) để đoạn to nằm sát điểm nổ
        a = np.abs(x); idx = np.where(a > a.max() * 0.02)[0]
        if len(idx): x = x[: idx[-1] + 1]
    if ly["dur"]:
        n = int(ly["dur"] * SR)
        x = x[-n:] if ly.get("last") else x[:n]
    if ly.get("last"):  # đoạn cuối âm đảo ngược: mở mềm 20 ms, kết thúc gọn (sát điểm nổ)
        y = x.copy(); a = min(int(0.02 * SR), len(y)); y[:a] *= np.linspace(0, 1, a) ** 2
        b = min(int(0.003 * SR), len(y)); y[-b:] *= np.linspace(1, 0, b)
        return y * 10 ** (ly["db"] / 20)
    x = fade(x, 0.001, min(0.04, len(x) / SR * 0.3))
    return x * 10 ** (ly["db"] / 20)


def write_wav(path, x):
    import wave
    y = np.clip(x, -1, 1)
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes((y * 32767).astype("<i2").tobytes())


# Vang theo theme: (các phản xạ (giây, mức), đuôi thêm giây)
ROOMS = {
    # Velvet: phòng lounge nhỏ, khô
    "Velvet": ([(0.011, 0.16), (0.019, 0.12), (0.031, 0.09), (0.047, 0.06), (0.071, 0.04)], 0.25),
    # Thủy Mặc: phòng gỗ thoáng hơn, đuôi dài mềm
    "Ink": ([(0.017, 0.2), (0.029, 0.16), (0.043, 0.13), (0.061, 0.1), (0.089, 0.08), (0.13, 0.06), (0.18, 0.04), (0.24, 0.025)], 0.45),
    # Neon: phòng nhỏ + tiếng vọng "ping" ngắn
    "Neon": ([(0.009, 0.12), (0.017, 0.09), (0.029, 0.06), (0.095, 0.2), (0.19, 0.09), (0.285, 0.04)], 0.4),
}
THEME = "Velvet"


def room(x, stereo):
    """Vang phòng theo theme (vài phản xạ sớm + đuôi ngắn), giữ khô là chính."""
    taps, extra = ROOMS[THEME]
    n = len(x) + int(extra * SR)
    left = np.zeros(n, np.float32); left[: len(x)] += x
    right = left.copy()
    for i, (t, g) in enumerate(taps):
        d = int(t * SR)
        tgt = left if i % 2 == 0 else right
        tgt[d: d + len(x)] += x[: max(0, n - d)] * g
        d2 = int(d * 1.13)
        (right if i % 2 == 0 else left)[d2: d2 + len(x)] += x[: max(0, n - d2)] * g * 0.7
    if stereo:
        hd = int(0.012 * SR)  # Haas mở rộng nhẹ
        right = np.concatenate([np.zeros(hd, np.float32), right[:-hd]]) * 0.92 + right * 0.08
        return np.stack([left, right])
    return ((left + right) * 0.5)[None, :]


def limit(y, ceil_db):
    """Hạn biên mềm: không để đỉnh vượt trần (nhìn trước 2 ms, nhả 60 ms)."""
    ceil = 10 ** (ceil_db / 20)
    peak = np.max(np.abs(y), axis=0)
    need = np.minimum(1.0, ceil / np.maximum(peak, 1e-9))
    la = int(0.002 * SR)
    need = np.minimum(need, np.concatenate([need[la:], np.ones(la)]))
    g = np.empty_like(need); cur = 1.0; rel = 1 - np.exp(-1 / (0.06 * SR))
    for i, v in enumerate(need):
        cur = v if v < cur else cur + (v - cur) * rel
        g[i] = cur
    return y * g


# Bước S6: âm thao tác lặp mỗi lượt — nhỏ hơn mức nhóm (dB)
OFFSET = {"Pick": -4.0, "Draw": -4.0}
# S9b: chừa thêm đỉnh (dB) cho âm có cú đánh rất sắc — bộ nén OGG làm đỉnh vọt ~2 dB sau khi mã hoá
MARGIN = {"Spade": 2.5, "BombExplode": 2.5}


def base(name): return name.split("_")[0]


def finish(name, mix):
    grp = GROUP.get(base(name), "Main"); tgt, ceil = TARGET[grp]
    tgt += OFFSET.get(base(name), 0.0)
    if base(name) not in KEEP_LEAD: mix = trim_lead(mix)
    # tắt đuôi: cắt khi đã nhỏ hơn −55 dB so với đỉnh, rồi tắt dần 25 ms
    a = np.abs(mix); thr = a.max() * 10 ** (-55 / 20); idx = np.where(a > thr)[0]
    mix = mix[: idx[-1] + 1] if len(idx) else mix
    y = room(mix, base(name) in STEREO)
    # cắt đuôi vang khi mọi kênh đã nhỏ hơn −50 dB so với đỉnh (không để im lặng thừa)
    a = np.max(np.abs(y), axis=0); idx = np.where(a > a.max() * 10 ** (-50 / 20))[0]
    y = y[:, : idx[-1] + 1] if len(idx) else y
    y = np.stack([fade(c, 0.001, min(0.06, y.shape[1] / SR * 0.35)) for c in y])
    for _ in range(12):  # RMS nhóm + trần đỉnh (lặp tới khi hội tụ)
        rms = np.sqrt(np.mean(y ** 2)); y *= 10 ** ((tgt - 20 * np.log10(rms + 1e-12)) / 20)
        y = limit(y, ceil - 0.5 - MARGIN.get(base(name), 0.0))
    return y


def encode(path, y):
    raw = (np.clip(y.T, -1, 1)).astype("<f4").tobytes()
    ch = y.shape[0]
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(SR), "-ac", str(ch), "-i", "-",
                    "-c:a", "libvorbis", "-q:a", "6", str(path)], input=raw, check=True)


def build(root, out, only=None, theme="Velvet"):
    global THEME
    THEME = theme
    out = Path(out); out.mkdir(parents=True, exist_ok=True)
    done = {}
    for name, layers in recipes_for(theme).items():
        if only and name not in only: continue
        parts = [(int(l["at"] * SR), layer(root, l)) for l in layers]
        n = max(o + len(p) for o, p in parts)
        mix = np.zeros(n, np.float32)
        for o, p in parts: mix[o: o + len(p)] += p
        y = finish(name, mix)
        encode(out / f"{FILE.get(name, name)}.ogg", y)
        done[name] = y
        print(f"  {name:20s} {y.shape[1] / SR:.2f}s {'stereo' if y.shape[0] == 2 else 'mono'}")
    tmp = Path(root) / "_tmp_note.wav"
    if tmp.exists(): tmp.unlink()
    return done


def demo(done, path):
    """Nối 36 âm, cách nhau 0,6 s (Combo / Heart thêm 4 nấc cao dần như trong game)."""
    seg = []
    gap = np.zeros((2, int(0.6 * SR)), np.float32)
    for name, y in done.items():
        st = y if y.shape[0] == 2 else np.vstack([y, y])
        seg += [st, gap]
        if name in ("Combo", "HeartStep"):
            for k in range(1, 5):
                r = 1.12 ** k; idx = np.arange(0, st.shape[1] - 1, r)
                seg += [np.stack([np.interp(idx, np.arange(st.shape[1]), c) for c in st]).astype(np.float32), gap[:, : int(0.15 * SR)]]
            seg.append(gap)
    encode(path, np.concatenate(seg, axis=1))


def turns(done, path, n=10, seed=7):
    """Bước S6: giả lập n lượt đi như lúc chơi — Nhấc (0 s) → kéo → Đặt (0,85 s) → Rút (1,2 s), lượt dài 1,9 s;
    biến thể chọn ngẫu nhiên không lặp bản vừa phát (giống SfxTheme), cao độ lệch ±4 % như AudioService; lượt 3 / 6 / 9 có Ghép."""
    rng = np.random.default_rng(seed)
    last = {}
    def pick(base_name):
        opts = [k for k in (base_name, base_name + "_2", base_name + "_3") if k in done]
        i = last.get(base_name, -1)
        j = int(rng.integers(len(opts)))
        if len(opts) > 1 and j == i: j = (j + 1 + int(rng.integers(len(opts) - 1))) % len(opts)
        last[base_name] = j
        y = done[opts[j]]; y = y if y.shape[0] == 2 else np.vstack([y, y])
        r = rng.uniform(0.96, 1.04); idx = np.arange(0, y.shape[1] - 1, r)
        return np.stack([np.interp(idx, np.arange(y.shape[1]), c) for c in y]).astype(np.float32)
    total = int((n * 1.9 + 1.5) * SR); out = np.zeros((2, total), np.float32)
    def put(t, y):
        o = int(t * SR); out[:, o: o + y.shape[1]] += y[:, : total - o]
    for k in range(n):
        t0 = 0.3 + k * 1.9
        put(t0, pick("Pick")); put(t0 + 0.85, pick("Place")); put(t0 + 1.2, pick("Draw"))
        if k % 3 == 2: put(t0 + 0.95, pick("Merge"))
    encode(path, out)


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("src"); ap.add_argument("out"); ap.add_argument("--demo"); ap.add_argument("--only", nargs="*"); ap.add_argument("--turns"); ap.add_argument("--theme", default="Velvet", choices=list(ROOMS))
    a = ap.parse_args()
    d = build(a.src, a.out, set(a.only) if a.only else None, a.theme)
    if a.demo: demo({k: v for k, v in d.items() if "_" not in k}, a.demo); print("demo:", a.demo)
    if a.turns: turns(d, a.turns); print("lượt đi:", a.turns)

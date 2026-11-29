# Bộ âm thanh Suit Merge v2 (24/11/2026)

Tạo bằng code, không dùng file âm thanh của bên thứ ba ngoài bộ âm sắc nhạc cụ GeneralUser GS.

- `engine.py`: render nhạc cụ từ SoundFont (tinysoundfont), âm foley tổng hợp (lá bài, swish, thump), mix (pedalboard), xuất OGG (ffmpeg, libvorbis).
- `sfx.py`: 21 SFX × 3 theme (16 SfxTheme + 5 FxTheme), cùng vai trò, khác chất liệu.
  - Velvet: jazz lounge F trưởng (EP, celesta, vibraphone, kèn đồng, harp, contrabass, brush kit).
  - Thủy Mặc: ngũ cung D (koto/đàn tranh, shakuhachi/sáo trúc, chuông, kalimba, taiko, mõ).
  - Neon: synthwave La thứ (square/saw lead, synth brass, crystal, synth bass, 808/909).
- **Bổ sung 29/11/2026:** `sfx.py` thêm 15 SFX mới × 3 theme trong hàm `build_new()` (P0: BoosterUndo, BoosterSwap, BoosterHammerReady, BoosterHammerHit, BoosterJoker, StoneHit, StoneBreak, TierUp, CoinGain; P1: Purchase, ThemeEquip, ToggleOn, ToggleOff, ChestOpen, BoosterDenied). Âm mới sinh sau 21 âm cũ nên âm cũ không đổi. Bản nghe thử và báo cáo xuất ra `<out>/_review/` (không đưa vào Unity). Bản trước khi bổ sung: `sfx_backup_22am.py`. Brief: `claude/AUDIO_SFX_BRIEF.md`.
- `music.py`: nhạc nền vòng lặp liền mạch: Velvet 92 BPM jazz 83 s · Thủy Mặc 72 BPM 80 s · Neon 104 BPM 74 s.

Chạy lại: `pip install tinysoundfont pedalboard numpy scipy` + ffmpeg, tải `GeneralUser-GS.sf2` vào cùng thư mục, rồi
`python3 sfx.py <out>` và `python3 music.py <out>`.

Giấy phép GeneralUser GS (S. Christian Collins): dùng tự do cho sáng tác riêng và thương mại (xem LICENSE trong repo gốc mrbumpy409/GeneralUser-GS). Âm thanh đầu ra thuộc dự án.

# Codex — Đợt 3 · Nhóm C: Booster + khu tay bài × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`C · Booster & khu tay`** dưới bảng B (`608:62419`) + `Components · C` cạnh nó. Frame duyệt: `07B` › `Đợt 3 · 23/11/2026 · Booster` dưới frame Đợt 2b (`616:63130`). Không chồng, 0 TMP.

## Nguồn đã duyệt (dùng lại, không vẽ lại)
- Màn `46 / Gameplay`: Velvet `377:50397` · Thủy Mặc `346:44708` · Neon `346:45133`. Trong mỗi màn: `Booster dock / icons only` (Velvet `377:51077`, Ink `420:54028`, Neon `420:54159`), `Hand station / current piece` (`377:51054`, `420:53957`, `420:54082`), khóa `Art/Common/lock`.
- Trạng thái booster: Velvet `Booster/Common/<Undo|Swap|Hammer|Joker>` (hàng 8 trạng thái, vd `323:40419`); Thủy Mặc `Booster/Ink/<X>_<State>` (`333:42427`…); Neon `Booster/Neon/<X>_<State>` (`333:45778`…). 8 trạng thái: Available · Pressed · Selected · Empty (+ giá coin) · Locked (Lx) · Invalid · Using · Cancel (HỦY).

## Cách dựng trong Unity (vì sao tách lớp)
Không xuất 4 booster × 8 trạng thái × 3 theme = 96 ảnh ghép. Code sẽ ghép **nền ô theo trạng thái + icon booster + huy hiệu + chữ (số lượt, "+", "L4", "HỦY", giá)**. Icon mờ khi khóa/không dùng được do code tô màu. Vì vậy chỉ cần các lớp dưới đây.

## Spec slot (master = 2× kích thước Figma)
| Slot | File (`Assets/_Game/ArtV4/Images/<Theme>/` trừ khi ghi Common) | Kích thước | Yêu cầu |
|---|---|---|---|
| **C0 Icon booster (chuẩn hóa)** | `Ink/Neon`: ghi đè `InkUndo/InkSwap/InkHammer/InkJoker.png`, `NeonUndo/…/NeonJoker.png` ở thư mục `Images/` gốc | **256×256** | Hiện là ảnh AI thô 1536×1024, chạm mép, 1,3–1,8 MB. Xuất lại từ component `Booster/Ink|Neon/<X>` (`329:40846`…) ở 2×, căn giữa, lề cạnh dài 6–10%. Velvet đã đạt (không làm) |
| **C1 Nền ô booster** | `BoosterTile.png`, `BoosterTilePressed.png`, `BoosterTileSelected.png`, `BoosterTileDisabled.png` | 2× thân ô trong Figma (đo, ghi vào báo cáo), **9-slice** lề = bán kính bo ×2 | Chỉ nền ô: không icon, không huy hiệu, không chữ. Selected = viền vàng như Figma. Disabled = nền tối mờ của trạng thái Locked/Invalid |
| **C2 Huy hiệu** | `BadgeCount.png`, `BadgeDim.png`, `BadgeCancel.png` | 2× Figma (tròn ~32 → 64×64; HỦY nếu là viên dài thì đo thật) | Nền huy hiệu trơn, không chữ/số. Dim = bản khóa/không dùng được. Cancel = nền cho chữ "HỦY" |
| **C3 Mặt dock** | `DockSurface.png` | 888×160, 9-slice | Ink/Neon: từ `Dock surface` trong màn. **Velvet màn đã duyệt không có mặt dock**: không tạo, ghi "không dùng" trong bảng (code sẽ bỏ qua) |
| **C4 Khóa** | `Images/CommonLock.png` · **Common** | 64×64 | Từ `Art/Common/lock`, căn giữa |
| **A8 Khu tay bài** | `HandStation.png` | 620×310 (Velvet `Art/Velvet/MainDock`) hoặc 620×214 (Ink/Neon `Inset / card rest`) — giữ đúng tỉ lệ từng theme, **9-slice** nếu là khung bo | Khay giữ lá đang cầm (thay `hand-frame` Classic). Không lá bài, không chấm 3 điểm |

## Figma
Component trong `Components · C`: `Booster/<Theme>/Icon` (variant `Type=Undo|Swap|Hammer|Joker`), `Booster/<Theme>/Tile` (variant `State=Normal|Pressed|Selected|Disabled`), `Booster/<Theme>/Badge` (variant `Type=Count|Dim|Cancel`), `UI/<Theme>/DockSurface`, `UI/<Theme>/HandStation`, `UI/Common/Lock`. Dùng lại hình có sẵn; nếu theme nào thiếu một trạng thái thì dựng bằng cùng hình học + bảng màu theme và ghi rõ.

**Frame duyệt `Đợt 3`**: mỗi theme 1 hàng trên nền gameplay của theme:
1. Dock 444×80 ghép lại **từ các lớp mới** (mặt dock + 4 ô + icon + huy hiệu + khóa) đặt cạnh **dock gốc trong màn 46** để so — phải trông như nhau.
2. Hàng 8 trạng thái của Undo ghép từ lớp mới (Available, Pressed, Selected, Empty "+ / 60 coin", Locked "L4", Invalid, Using, Cancel "HỦY") — chữ do text Figma.
3. Khu tay bài 310×151 với 1 lá 8♣ đặt lên, cạnh bản gốc.

## Xuất
Đúng kích thước, nền trong suốt, 4 góc alpha 0; 9-slice: vùng giữa đồng màu. Ghi đè file đã có **được phép** cho 8 icon C0 (giữ `.meta`); file mới chỉ PNG. Master: `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT3/`, kèm **kích thước Figma đo được và lề 9-slice đề xuất** cho từng slot. Không để file tạm. Dừng chờ Claude.

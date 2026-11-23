# Codex — Đợt 5 · Nhóm E: Nút, popup, HUD, chọn màn × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`E · Nút, popup, HUD`** dưới bảng D + `Components · E`. Frame duyệt: `07B` › `Đợt 5 · 23/11/2026 · HUD & nút` dưới frame Đợt 4 (`646:65449`). Không chồng, 0 TMP, không file tạm.

## Hiện trạng
- Unity theme mới có **trạng thái Default** của nút Primary/Secondary/Gold (`<Theme>/ButtonPrimary|Secondary|Gold.png` 840×160, 9-slice 44), `HudPanel` (1000×260, 48), `PopupBody` (1000×900, 56), `PauseFace` (160×168, 36), `ProgressTrack/Fill` (1000×48, 24).
- Code còn dùng ảnh Classic cho: ruy băng tiêu đề popup (`popup-title`), nút đóng (`btn-close`), nút viên/công tắc (`btn-pill`), nút menu HUD (`btn-menu`).
- Figma đã có: bộ `UI/Button` v5 (`456:54628`) **4 loại × 3 cỡ × 3 trạng thái** (Primary, Secondary, Gold, Danger × L/M/S × Default/Pressed/Disabled), đổi theme bằng mode biến (Velvet `323:0`, Thủy Mặc `333:0`, Neon `333:1` — như Card/Playing ở Đợt 2); `UI/Pill` (`456:54713`); màn `05 / Settings` (Velvet `324:40559`, Ink `333:42853`, Neon `333:46204`) có pill BẬT/TẮT; màn `03 / Chọn màn` (Velvet `324:40442`, Ink `333:42778`, Neon `333:46129`) có ô màn; `ribbon` (`251:161`), `button-round` (`251:127`), `level-node` (`251:224`) là bản cấu trúc cũ để tham khảo hình học.

## Spec slot (`Assets/_Game/ArtV4/Images/<Theme>/`)
| Slot | File | Kích thước | Yêu cầu |
|---|---|---|---|
| **E1 Nút 4 loại × 3 trạng thái** | `Button<Primary|Secondary|Gold|Danger><""|Pressed|Disabled>.png` (12 file; 3 file Default đã có → **ghi đè**, giữ `.meta`) | **840×160** cho cả 12 (cùng canvas với file hiện có), 9-slice **44** | Từ `UI/Button` Size=L đúng mode theme, dựng ở 420×80 rồi xuất 2×. Không chữ. Pressed/Disabled cùng khuôn với Default (giống quy tắc Đợt 3b) |
| **E2 Viên/công tắc** | `PillOn.png`, `PillOff.png` | 2× `UI/Pill` (300×68), 9-slice = bán kính ×2 | Lấy từ pill BẬT/TẮT trong màn Settings của theme. Không chữ |
| **E3 Ruy băng tiêu đề popup** | `PopupRibbon.png` | ~2× ruy băng trong popup của theme (đo), 9-slice ngang | Dải tiêu đề đặt trên `PopupBody`. Nếu màn đã duyệt không có ruy băng riêng theo theme, dựng từ `ribbon` (`251:161`) + bảng màu theme và ghi rõ |
| **E4 Nút tròn** | `RoundButton.png` (+ `RoundButtonPressed.png`) | 96×96 | Nền nút tròn cho đóng/quay lại (từ `button-round` + vật liệu theme), không icon |
| **E5 Ô chọn màn 4 trạng thái** | `LevelNodeDone.png`, `LevelNodeCurrent.png`, `LevelNodeOpen.png`, `LevelNodeLocked.png` | 2× ô màn trong `03 / Chọn màn` (đo), 9-slice nếu là khung bo | Lấy từ ô màn đã duyệt. Không số, không chữ "HOÀN THÀNH" (code vẽ). Locked mờ; Current nổi nhất |
| **E6 Icon dùng chung** | `Images/CommonIcon<Play|Pause|Home|Sound|Music|Vibrate|Settings|Close|Retry|Next>.png` · **Common** | 128×128 | Ưu tiên `Icon/Velvet/*` (`302:42026…`) — các màn Ink/Neon đang dùng chung bộ này; thiếu thì lấy `icon/*` (`247:*`) và tô theo phong cách Icon/Velvet. Lề 6–10% |

## Figma
Component trong `Components · E`: `UI/<Theme>/Button` (variant `Type=…, State=…`), `UI/<Theme>/Pill` (`State=On|Off`), `UI/<Theme>/PopupRibbon`, `UI/<Theme>/RoundButton` (`State=Default|Pressed`), `UI/<Theme>/LevelNode` (`State=Done|Current|Open|Locked`), `Icon/Common/<Name>`.
**Frame duyệt `Đợt 5`**, mỗi theme 1 cột trên nền theme:
1. Lưới 4 loại × 3 trạng thái nút có chữ mẫu ("CHƠI", "MUA", "THỬ LẠI", "THOÁT").
2. Popup "TẠM DỪNG" dựng lại từ lớp mới: PopupBody + PopupRibbon + nút tròn đóng + 2 nút (Primary "TIẾP TỤC", Danger "THOÁT") + 3 hàng cài đặt có PillOn/Off + icon chung.
3. Hàng 4 ô chọn màn (01 Done, 02 Done, 03 Current, 04 Locked + khóa) cạnh ô gốc trong màn 03.

## Xuất
Kích thước đúng bảng, nền trong suốt, 4 góc alpha 0, vùng giữa 9-slice một màu. Ghi đè chỉ 3 file Button Default mỗi theme (giữ `.meta`); còn lại chỉ PNG mới. Master `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT5/` — ghi **kích thước Figma đo được và lề 9-slice** từng file. Dừng chờ Claude.

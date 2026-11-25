# Codex — Đợt 11c · Bàn chơi + thay nốt asset v5 trong màn × 3 theme (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` (mục “Bổ sung 24/11”: **bố cục dọc, không dịch 07A/01 sang ngang**). Phạm vi: 6 section luồng (`345:44465…70`), giữ ID frame màn và cỡ 500×1080. Nguồn thay: 07A Components A (bàn), B (lá & chất), C (booster), D (blocker/mục tiêu), E (UI v2), F (Home/điều hướng), H (hiệu ứng), I (theme preview).
> Đợt 11b đã đạt (UI/Button, Close, Pill độc lập, Heading = 0). Đợt này dọn phần còn lại.

## A · Sửa asset bàn chơi (vẽ lại, xuất PNG ghi đè cùng tên)
| File (`Images/<Theme>/`) | Cỡ | Vấn đề hiện tại | Yêu cầu |
|---|---|---|---|
| `OrnT2.png` | 96×96 | Hai vạch xám ngang trông như icon menu/lỗi UI | Dấu bậc **T2 = bậc bạc** (đi cùng viền bạc của `FaceT2`): **cành nguyệt quế bạc nhỏ** (2–3 lá) nổi khối. Thủy Mặc: cành mai mực nho nhỏ màu chàm-bạc; Neon: hai chữ V lồng nhau viền cyan-bạc phát sáng nhẹ. Đọc rõ ở 24 px góc lá. Cùng ngôn ngữ với `OrnJ/Q/K` (bậc vàng) nhưng **bạc** để phân bậc |
| `CellEmpty.png` | 400×400 | Ô trống là khối dẹt một màu | **Ô lõm** vào khung bàn: bóng trong ở cạnh trên-trái, viền sáng mảnh ở cạnh dưới-phải, lòng tối hơn khung bàn 1 bậc, bo góc giữ nguyên; có chất liệu theme rất nhẹ (Velvet nhung, Thủy Mặc giấy, Neon kính lưới). Không làm lẫn với `CellVoid` (ô khuyết đã bỏ hình) |
Kiểm trong frame duyệt: bàn 4×4 có lá 3/7/K/9/Q/5 như ảnh Trọng chụp (lá T1, T2, T3 cạnh nhau) + 3 ô trống, ở cỡ thật.

## B · Thay nốt instance v5 trong màn (mục tiêu **0** instance từ page Lưu trữ)
Kiểm kê của Claude (top-level trong màn, 6 section): `Card/Playing` 286 · `Card/<Theme>` 57 · `Card/Back` 6 · `Booster/*` 72 · `Blocker/*` 56 · `Art/Common` 123 · `UI/Navigation` 24 · `Icon/Velvet` 12 · `UI/<Theme>` (v5) 9 · `Art/Velvet` 4.
| Cũ | Mới |
|---|---|
| `Card/Playing`, `Card/<Theme>/Number/*`, `Card/Back` | Lá bài 07A·B đúng theme của section, đúng hạng/chất/bậc (T1/T2/T3/Ace) |
| `Booster/*`, `Icon/Velvet/Undo…`, `Art/Common/swapPieces/hammer/joker` | Booster 07A·C của theme (ô dock + icon), huy hiệu đếm/khóa Đợt 3 |
| `Blocker/*`, `Art/Common/stone3Final/ice2/bomb/backWarm/backCool` | Blocker 07A·D của theme (đá HP3/2/1, băng 1/2, lá úp ấm/lạnh, ô ấn, bom) |
| `Art/Common/coin` | coin hiện dùng trong 07A (cùng coin ô số dư) |
| `Art/Common/chest`, quà | `ShopCombo`/`ShopGift` 07A·J |
| `Art/Common/inkBackground/neonBackground` (ảnh theme nhỏ) | `ThemeTile`/`ThemePreview` 07A·I |
| `UI/Navigation/*` | thanh điều hướng 07A·F (NavBar + icon + tab chọn) |
| `Icon/Velvet/Pause/Settings` | `RoundButton` + icon Common v2 |
| `UI/<Theme>` v5, `Art/Velvet` v5 còn sót | component 07A tương ứng (avatar/brand/hero Đợt 6) |
Màn gameplay 46/47 (cả 3 theme): HUD + dock booster + nút Pause dùng component 07A; nếu bàn đang là ảnh phẳng thì dựng lại bằng component.

## C · Sửa sót của Đợt 10/11b
- `Shop/<Theme>/PackView/Free` (thẻ Quà mỗi ngày, Quà quảng cáo — màn 49–51): hàng thưởng đang lệch trái, coin ~10 px. Sửa: hàng thưởng **căn giữa**, coin 32 px + số 24 px; thẻ Quà quảng cáo dùng `ShopIconAd` + `ShopCoin2` thay cho 1 đồng xu nhỏ trôi giữa thẻ; thẻ co theo nội dung (bỏ khoảng trống lớn). Nút NHẬN/XEM QC giữ Primary.

## Duyệt
Frame `Đợt 11c · 25/11/2026` dưới `Đợt 11b` (`813:64877`): mỗi theme 1 hàng gồm bàn 4×4 mẫu (cỡ thật), 46 Gameplay, 04 Trước màn, 37 Undo·L4, 41 Đá·L16, 44 Ô ấn·L31, 51 Shop gói cuối (½ cỡ) + 1 dòng **số instance từ page Lưu trữ còn lại = 0** (ghi theo loại nếu chưa về 0 và lý do).

## Xuất
PNG ghi đè: `OrnT2.png`, `CellEmpty.png` × 3 theme (giữ `.meta`). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT11C/`. **Dừng chờ Claude.**

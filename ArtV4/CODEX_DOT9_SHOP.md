# Codex — Đợt 9 · Nhóm I: Shop theme & Bộ sưu tập × 3 theme (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`I · Shop & Bộ sưu tập`** dưới bảng G + `Components · I`. Frame duyệt: `07B` › `Đợt 9 · 24/11/2026 · Shop & Bộ sưu tập` dưới frame Đợt 8 (`708:70440`). Không chồng, 0 TMP, không file tạm. **Không dùng AI**: mọi ảnh ghép từ asset đã duyệt Đợt 1–8.

## Hiện trạng màn đã duyệt
- `06 / Shop · Theme` (Velvet `377:50761`, Thủy Mặc `333:42882`, Neon `333:46233`): mỗi theme 1 thẻ 444×222 gồm ảnh xem trước 152×192 + tên + mô tả + giá + nút. **Lỗi:** ảnh xem trước Velvet chỉ là nền tím trống, Thủy Mặc/Neon là nền theme — không thống nhất, không cho người mua thấy theme trông thế nào khi chơi.
- `08 / Bộ sưu tập` (Velvet `377:50889`, Ink `333:43015`, Neon `333:46366`): ảnh lớn 300×540 + 3 ô theme 140×112 **chỉ có chữ tên + ổ khóa**, không có hình theme.
- `15/16 Collection · Theme đã có/Chưa có` dùng ảnh nền 300×300 làm hình theme.

## Spec slot
### I1 · Ảnh giới thiệu theme (dùng chung, mỗi theme 1 bộ — đặt ở `Assets/_Game/ArtV4/Images/`)
| File | Kích thước | Nội dung |
|---|---|---|
| `ThemePreviewVelvet/Ink/Neon.png` | **600×1080** (2× khung 300×540) | Ảnh chụp gọn **màn chơi thu nhỏ của chính theme đó**: nền Đợt 8 + khung bàn Đợt 1 với 3×3 ô có ~6 lá (đủ 3 bậc T1/T2/T3 + 1 ♣ ♠ ♥ ♦, Đợt 2, font hạng theme) + dock booster Đợt 3 ở dưới. Không chữ, không HUD/số. Đây là ảnh dùng cho Bộ sưu tập và popup chi tiết |
| `ThemeThumbVelvet/Ink/Neon.png` | **304×384** (2× 152×192) | Bản cắt của ThemePreview cho thẻ Shop: giữ phần bàn có lá, bo góc 16px, viền trong 2px màu nhấn theme |
| `ThemeTileVelvet/Ink/Neon.png` | **280×224** (2× 140×112) | Ô nhỏ Bộ sưu tập: phần đặc trưng nhất của theme (Velvet rèm + nơ vàng; Thủy Mặc đèn lồng + trúc; Neon máy arcade + vòng neon) + 2 lá bài của theme, bo góc 20px |

### I2 · Khung UI theo theme đang dùng (`Assets/_Game/ArtV4/Images/<Theme>/`)
| File | Kích thước | Nội dung |
|---|---|---|
| `ShopCard.png` | 888×444, 9-slice | Nền thẻ theme trong Shop (444×222 của màn đã duyệt), không chữ/ảnh |
| `CollectionTile.png`, `CollectionTileSelected.png` | 280×224, 9-slice | Khung ô Bộ sưu tập; Selected = viền vàng/quầng sáng như AvatarFrameSelected Đợt 6b. **Giữa trong suốt** để đặt ThemeTile vào |
| `PreviewFrame.png` | 600×1080, 9-slice | Khung bo góc cho ảnh lớn 300×540 (Bộ sưu tập), giữa trong suốt |

## Figma
- Component `Theme/Common/Preview|Thumb|Tile` (variant `Theme=Velvet|Ink|Neon`) và `UI/<Theme>/ShopCard|CollectionTile|PreviewFrame`.
- **Sửa 3 màn Shop · Theme**: thay `Theme preview / …` bằng instance ThemeThumb đúng theme (Velvet hết trống). **Sửa 3 màn Bộ sưu tập**: ô 140×112 dùng ThemeTile + CollectionTile (ô đang dùng = Selected, ô chưa có = Tile + ổ khóa + phủ tối 45%), ảnh lớn dùng ThemePreview + PreviewFrame. Chỉ thay fill/instance, giữ ID frame màn.
- **Frame duyệt `Đợt 9`**: 3 màn Shop · Theme + 3 màn Bộ sưu tập đã sửa (6 màn 500×1080 cạnh nhau, ½ cỡ) + hàng 3 ThemePreview ở 300×540.

## Xuất
PNG đúng kích thước, 4 góc alpha 0 (trừ ThemePreview đặc), 9-slice vùng giữa đồng nhất. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT9/` (nguồn từng lớp, lề 9-slice). **Nếu Figma báo lỗi khi xuất ảnh lớn**: vẫn ghi đủ node ID vào báo cáo và dừng, Claude sẽ xuất thay. Dừng chờ Claude.

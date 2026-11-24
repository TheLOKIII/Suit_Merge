# Codex — Đợt 10 · Nhóm J: Shop gói (IAP) × 3 theme (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Bố cục Figma đã đổi (24/11):** 07A vẫn ở page `Bài cuối kì`; **07B đã dời sang page `Suit Merge · Lịch sử duyệt` (`727:76126`)**.
> Bảng đích: `07A` › khung mới **`J · Shop gói (IAP)`** đặt **dưới hàng I** (cột trái) + **`Components · J`** cùng hàng (cột phải), giữ bố cục 2 cột. Frame duyệt: `07B` › `Đợt 10 · 24/11/2026 · Shop gói` dưới frame Đợt 9b (`720:75355`). Không chồng, 0 TMP, không file tạm.
> **Không dùng AI** trừ khi nguồn Figma hỏng: mọi art gói đã có ở Figma v5, chỉ dựng lại thành component chuẩn + xuất.

## Hiện trạng
- Màn IAP đã nằm trong luồng: frame **`49 / …` → `64 / …`** trong `01 · <Theme> / Luồng màn hình` (Velvet `345:44465`, Thủy Mặc `345:44467`, Neon `345:44469`). Gồm Shop gói đầu/giữa/cuối, Starter, Gói mini, Đang xử lý, Thành công, Mở theme, Hủy, Chưa hoàn tất, Mất kết nối, QC trước/sau, Đã mua, Hết hạn, Khôi phục.
- Các màn này còn dùng component **v5** ở `02 · Shop gói` › `37 · Shop / Components` (`459:55110`: `Shop/PackCard`, `Shop/PriceButton`, `Shop/CornerTag`, `Shop/SectionRibbon`, `Shop/TimerChip`, `Shop/BonusChip`, `Shop/ItemChip`) và `38 · Art / Shop` (`456:54721`: `Art/Shared/Shop/Coin1–6`, `Combo1–4`, `NoAds`, `Gift`, `HeroRays`).
- Spinner ở màn 54 là hình vòng tạm do Claude vẽ.

## Spec slot
### J1 · Khung theo theme (`Assets/_Game/ArtV4/Images/<Theme>/`)
| File | Kích thước | Nội dung |
|---|---|---|
| `PackCard.png` | 904×668 (2× 452×334), 9-slice | Nền thẻ gói thường; cùng nền dùng cho kiểu Wide/Theme/Free/NoAds (v5 `Shop/PackCard`) và kéo cho Tile 142×224. Cùng ngôn ngữ với `ShopCard` Đợt 9 nhưng **phẳng hơn** để art gói nổi; không chữ |
| `PackCardFeatured.png` | 904×752 (2× 452×376), 9-slice | Thẻ gói nổi bật (Starter, gói khuyên dùng): viền dày + quầng sáng màu nhấn theme (Velvet vàng, Thủy Mặc son đỏ, Neon cyan) |
| `SectionRibbon.png` | 904×96 (2× 452×48), 9-slice ngang | Ruy băng tiêu đề mục (ƯU ĐÃI ĐẶC BIỆT / MIỄN PHÍ / GÓI THEME). **Một bản trung tính sáng** để Unity tô màu theo mục; đuôi cắt chữ V hai đầu giữ nguyên khi kéo |
| `TimerChip.png` | 142×56 (2× 71×28), 9-slice | Chip đếm giờ ưu đãi, nền tối hơn PillOff của theme |

### J2 · Dùng chung (`Assets/_Game/ArtV4/Images/`)
| File | Kích thước | Nội dung |
|---|---|---|
| `ShopCoin1.png` … `ShopCoin6.png` | 256×256 | Xuất lại từ `Art/Shared/Shop/Coin1–6` (đống coin tăng dần). Đạt T1/T3 |
| `ShopCombo1.png` … `ShopCombo4.png` | 256×256 | Từ `Combo1–4` |
| `ShopNoAds.png`, `ShopGift.png` | 256×256 | Từ `NoAds`, `Gift` |
| `ShopHeroRays.png` | 512×512 | Tia sáng sau art gói nổi bật, trắng/vàng nhạt alpha mềm (Unity tô màu) — không áp T3 |
| `ShopCornerTag.png` | 114×56 (2× 57×28) | Nhãn góc “-%”, **không chữ số** (Unity ghi số) |
| `ShopIconClock.png`, `ShopIconAd.png` | 96×96 | Đồng hồ (chip giờ) · nút play xem quảng cáo. Cùng nét icon Common Đợt 5 |
| `ShopSpinner.png` | 192×192 | Vòng đang xử lý: cung 270°, trắng, đầu cung bo tròn, alpha 0 ngoài cung (Unity tô màu nhấn + xoay) |

Nút giá **không làm mới**: dùng `ButtonPrimary` (Normal/Pressed/Disabled) Đợt 5. Chip vật phẩm/thưởng dùng `PillOff` + icon booster Đợt 3.

## Figma
- Component `Shop/<Theme>/PackCard|PackCardFeatured|SectionRibbon|TimerChip` và `Shop/Shared/<Tên>`. Đặt hàng J1/J2 trong bảng J (4 cột Velvet · Thủy Mặc · Neon · Dùng chung, instance đúng cỡ runtime).
- **Thay instance v5 trong 48 màn `49–64` × 3 theme** bằng component J (giữ ID frame màn, chỉ swap instance). Màn 54 thay vòng tạm bằng `ShopSpinner` tô màu nhấn.
- Frame duyệt `Đợt 10`: 3 theme × (49 Shop đầu, 52 Starter, 53 Gói mini, 54 Đang xử lý) ở ½ cỡ + hàng art J2 trên nền `#2A1235` và `#F5EBDD`.

## Xuất
PNG đúng kích thước, 4 góc alpha 0, 9-slice vùng giữa đồng nhất (ghi lề L/B/R/T vào báo cáo). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT10/`. Nếu Figma lỗi khi xuất: ghi đủ node ID và dừng, Claude xuất thay. **Dừng chờ Claude.**

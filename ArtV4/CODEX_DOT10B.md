# Codex — Đợt 10b · Sửa sau duyệt Đợt 10 (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Giữ nguyên tên file, node ID component J và bố cục 07A (Claude đã xếp lại 07A về cột dọc giữa 00 và 01 — **không dịch 07A sang ngang nữa**; nếu cần thêm chiều cao thì nới section và để Claude xếp lại các section bên dưới). Frame duyệt `Đợt 10b · 24/11/2026` dưới Đợt 10 (`741:29678`) trên page `Suit Merge · Lịch sử duyệt`.

## Đạt, giữ nguyên
J1 (PackCard, PackCardFeatured, SectionRibbon, TimerChip × 3 theme), Combo1–4, NoAds, Gift, HeroRays, CornerTag, IconClock, IconAd, Spinner. Thay 48 màn đạt.

## Cần sửa
### 1. Thang Coin1–6 không đọc được “gói lớn hơn” (lỗi chính)
Đo ở 96 px (cỡ thật trong thẻ): **Coin1 và Coin2 gần như giống hệt** (cùng 2 đồng xu nằm), Coin3–6 cùng một đống tròn, Coin4 trông nhỏ hơn Coin3. Người mua phải nhìn được giá trị tăng dần **chỉ bằng hình dáng**, không cần đọc số.
Làm lại 6 hình, mỗi bậc một **dáng (silhouette) khác hẳn**, cùng chất liệu vàng, cùng ánh sáng, cùng ngôi sao 4 cánh trên mặt xu như bản hiện tại:
| File | Dáng |
|---|---|
| `ShopCoin1.png` | 1 đồng xu đứng nghiêng + 1 đồng nằm (nhỏ gọn, nhiều khoảng trống quanh) |
| `ShopCoin2.png` | 1 chồng thấp ~5 xu + 2 xu rơi |
| `ShopCoin3.png` | 2 chồng cao thấp lệch nhau + vài xu |
| `ShopCoin4.png` | 3 chồng + đống xu dưới chân (giống Coin3 hiện tại) |
| `ShopCoin5.png` | Túi vải/bao tiền buộc dây, xu tràn ra |
| `ShopCoin6.png` | Xe đẩy/khay lớn đầy xu, xu xếp tháp cao nhất |
Riêng thang này **cho phép vùng hình nhỏ dần ở bậc thấp**: T3 tính theo **bậc 6** (lề 6–10%); bậc 1 chiếm ~55% cạnh, bậc 2 ~65%, bậc 3 ~75%, bậc 4 ~85%, bậc 5–6 đầy khung — cùng đường đáy (đặt chạm cùng một đường nền ở 90% chiều cao) để xếp cạnh nhau trông như bậc thang. Được dùng AI cho riêng 6 hình này, rồi làm sạch nền, đạt T1/T2.

### 2. Ảnh gói theme trong thẻ `Shop/<Theme>/PackView/Theme` và màn 56
Claude đã đổi `Art/<Theme>/ThemePreview` v5 → `Theme/Common/Tile` Đợt 9 nhưng ô ảnh 116×116 đang **cắt ngang ô Tile** (lộ nửa lá bài ở góc). Sửa trong component PackView/Theme (cả 3 theme): ô ảnh 145×116 (đúng tỉ lệ 280×224), bo góc 12 px, không cắt. Thẻ **Trọn bộ theme**: 2 ô Tile (Thủy Mặc + Neon) chồng lệch nhau 24 px, ô sau xoay -6°. Màn 56 (Mở khóa theme thành công) dùng cùng cách.

### 3. Chip đếm giờ: icon đồng hồ dính vào số
Trong `49 / Shop · Gói (đầu)` × 3 theme, icon đồng hồ chạm chữ `47:59:12`. Sửa composition chip: padding trái 10, icon 20 px, khoảng cách icon–số 6 px, số căn giữa theo chiều dọc.

## Xuất
Ghi đè đúng 6 file Coin; không đổi file khác (trừ khi cần xuất lại component J). Báo cáo + `REVIEW.png` (hàng Coin1–6 ở 96 px trên 2 nền + 3 màn 49/51 sau sửa): `ArtV4/Export/DOT10B/`. **Dừng chờ Claude.**

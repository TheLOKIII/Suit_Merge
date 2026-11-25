# Codex — Đợt 12 · Hoàn thiện asset (đợt asset cuối) (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` (mục “Bổ sung 24/11”: **bố cục dọc, không dịch section sang ngang**; giới hạn 9-slice). Bảng đích: 07A (thêm hàng nếu là slot mới). Frame duyệt `Đợt 12 · 25/11/2026` dưới `Đợt 11c-b` (`840:108624`) trên page `Suit Merge · Lịch sử duyệt`. Không tạo file tạm trong repo (kể cả `Temp/`).
> **Không đụng** ký hiệu bậc góc (`Card/<Theme>/Ornament`) và Pill — Claude tự dọn.

## 1 · App icon + Splash (MỚI — bắt buộc để build APK)
Một bộ chung cho game (dùng nhận diện Velvet Night = theme mặc định). Vẽ AI, cùng chất vẽ nổi khối của game.
| File (`Assets/_Game/ArtV4/Images/App/`) | Cỡ | Nội dung |
|---|---|---|
| `AppIcon.png` | 1024×1024, **đặc, không trong suốt** | Nền nhung tím đậm có quầng sáng; 3 lá bài nghiêng xòe (♥ đỏ, ♠ đen, lá giữa có chữ **A** vàng nổi), hiệu ứng “ghép” lóe sáng giữa các lá. **Không chữ tên game.** Chủ thể nằm trong vùng an toàn tròn đường kính 80% |
| `AppIconFg.png` | 1024×1024, trong suốt | Riêng lớp 3 lá + lóe sáng (icon thích ứng Android), chủ thể trong vòng tròn an toàn **66%** |
| `AppIconBg.png` | 1024×1024, đặc | Riêng lớp nền nhung tím + quầng |
| `SplashLogo.png` | 1200×600, trong suốt | Logo chữ **SUIT MERGE** (dựa `Home/Velvet/BrandLogo`, nét vàng kim viền nâu, có 4 chất nhỏ), to rõ |
| `SplashBg.png` | 1080×2400, đặc | Nền Velvet làm mờ + tối 30% (lấy từ nền Đợt 8), để đặt logo giữa |
Kiểm: icon đọc được ở 48 px (dải xem 48/96/192 trên nền sáng và tối, và trong khung bo tròn kiểu Android).

## 2 · Nhãn giảm giá `ShopCornerTag.png` (vẽ lại, ghi đè)
Hiện là viên thuốc vàng trơn. Làm **nhãn dán dạng ngôi sao nổ/ruy băng chéo đỏ ruby viền vàng**, nổi khối, có chỗ trống giữa cho Unity ghi “-80%”. Cỡ mới **192×128** (2× 96×64). **Không chữ/số.** Cập nhật component J + hàng J2 CornerTag + `CornerTagView` trong các màn 49–53 (chữ trắng viền đỏ đậm ≥ 20 px).

## 3 · Popup hướng dẫn × 3 theme
- **43 Băng · L26**: minh họa “2 LỚP / 1 LỚP” đang là khung băng rỗng → đặt **lá bài thật (vd 10♠) dưới lớp băng** `Ice2`/`Ice1`; “ĐÃ TAN” = lá trơn.
- **45 Bom · L41**: huy hiệu đếm lượt đè lên chữ số góc lá → dời huy hiệu ra **góc trên-phải ngoài mép lá** (chồng 30% lên viền), không che hạng/chất.

## 4 · Kiểm lại + sửa điểm yếu từ nghiệm thu (đo ở cỡ thật, chụp trước/sau)
| Slot / file | Vấn đề | Yêu cầu |
|---|---|---|
| `Ink/CellVoid.png` | Viền ô khuyết gần như không thấy trên khung bàn giấy | Viền nét đứt nâu mực rõ hơn (tương phản ≥ 3:1 với BoardPanel Ink) |
| `Ink/GoalFaceDown`, `Neon/GoalFaceDown` (icon mục tiêu lá úp) | Mờ ở 40 px | Lưng lá có viền đậm + họa tiết to hơn, đọc rõ ở 40 px |
| `Ink/CollectionTileSelected.png` | Quầng sáng ô đang chọn quá nhạt | Viền son đỏ + quầng vàng đậm hơn, nhìn khác ô thường từ xa |
| `*/AvatarFrameSelected.png` (3 theme) | Hơi vuông ở 2× | Tròn đều, dấu ✓ không làm méo vòng |
Nếu kiểm thấy đã đạt thì ghi “đạt, không sửa” kèm ảnh.

## Duyệt / Xuất
Frame Đợt 12: hàng app icon (1024 + 192/96/48 + mô phỏng màn hình chính điện thoại), splash ghép, CornerTag trong màn 49 ×3 theme, popup 43/45 ×3 theme, bảng trước/sau mục 4.
PNG đúng tên/cỡ, T1 (trừ file ghi “đặc”), T2, T3 (logo/icon). Được ghi đè file cùng tên ở mục 2 và 4. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT12/`. **Dừng chờ Claude.**

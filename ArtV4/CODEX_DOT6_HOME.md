# Codex — Đợt 6 · Nhóm F: Home, hồ sơ, avatar, điều hướng × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`F · Home & điều hướng`** dưới bảng E + `Components · F`. Frame duyệt: `07B` › `Đợt 6 · 23/11/2026 · Home` dưới frame Đợt 5b. Không chồng, 0 TMP, không file tạm.

## Quyết định đã chốt (Trọng, 23/11)
1. **Bàn Home giữ kiểu "bàn có 3 lá vẽ sẵn"** cho cả 3 theme (như Velvet bản B). Màn Home đã duyệt của Thủy Mặc/Neon **đã có sẵn** bàn có lá: `UI/Ink/Thủy Mặc · Home · Điểm ghép 8` (`417:52565`), `UI/Neon/Midnight Neon · Home · Điểm ghép 8` (`417:52822`).
2. **6 avatar dùng chung** cho cả 3 theme; mỗi theme có **khung avatar riêng**. Người chơi chọn avatar trong 1 popup.

## Nguồn đã duyệt
Home v6: Velvet `02 / Home` (`377:50295`), Thủy Mặc `333:42745`, Neon `333:46096`. Mỗi màn gồm: `Home / player HUD` (hồ sơ + coin + Settings), `Home / restrained brand`, `Home / painted card table`, `Home / game modes` (thẻ "MÀN 09" + nút Vô tận), `Persistent navigation` (`UI/Navigation/<Theme>/Home|Shop|Collection`). Avatar có sẵn: `412:52506` (Nam), `412:52509` (Nữ). Icon Vô tận: Ink `422:53342`, Neon `422:53525`. Icon điều hướng Ink/Neon `431:530xx`.

## Spec slot
| Slot | File (`Assets/_Game/ArtV4/Images/…`) | Kích thước | Yêu cầu |
|---|---|---|---|
| **F1 Bàn Home** | `InkHomeHero.png`, `NeonHomeHero.png` (**ghi đè**, giữ `.meta`) | **1024×683** (như `VelvetHomeHero`) | Xuất từ component bàn có lá của theme (520×346 → 1024×683, căn như Velvet). Velvet không làm |
| **F2 Ô hồ sơ** | `<Theme>/ProfilePanel.png` | 2× khung trong player HUD, 9-slice | Viên nền chứa avatar + tên + mũi tên; không avatar, không chữ, không mũi tên |
| **F3 Khung avatar** | `<Theme>/AvatarFrame.png`, `<Theme>/AvatarFrameSelected.png` | 256×256 | Vòng khung tròn quanh avatar như trong player HUD; Selected = thêm viền vàng/phát sáng nhẹ theo theme. Giữa trong suốt |
| **F4 Avatar** | `AvatarCommon1…6.png` (thư mục `Images/` gốc) | 256×256, tròn, ngoài vòng alpha 0 | 1–2: từ `412:52506` (Nam), `412:52509` (Nữ). 3–6: **mới bằng AI**, cùng nét vẽ/ánh sáng/khung hình với 2 avatar có sẵn (chân dung bán thân hoạt hình, nền tròn màu trơn): gợi ý nữ tóc ngắn đeo kính · nam lớn tuổi râu bạc · nữ tóc tết · nam trẻ đội mũ lưỡi trai. Đa dạng màu nền, **không** giống người thật/nhân vật có bản quyền |
| **F5 Thương hiệu** | `<Theme>/BrandLogo.png` | 2× `Home / restrained brand` (480×280 Velvet; Ink/Neon đo) | Cụm quạt lá + bảng "SUIT MERGE" đúng theo theme (chữ logo **được phép** vì là logo) |
| **F6 Thẻ "Màn"** | `<Theme>/LevelCard.png` (9-slice) + `<Theme>/IconLevel.png` 128×128 | 2× Figma | Nền thẻ chơi màn (không chữ) + icon quạt lá/cờ bên trái |
| **F7 Nút Vô tận** | `<Theme>/EndlessButton.png` (nền) + `<Theme>/IconEndless.png` 128×128 | 2× Figma | Nền nút vuông + icon vô cực của theme (Velvet lấy từ màn Velvet) |
| **F8 Điều hướng** | `<Theme>/NavBar.png` (9-slice), `<Theme>/NavTabSelected.png` (nền tab nổi), `<Theme>/NavIconHome|Shop|Collection.png` 128×128 | 2× Figma (thanh 500×136) | Tách lớp từ `UI/Navigation/<Theme>/*`: nền thanh, nền tab đang chọn (phần gồ lên), 3 icon. Không chữ |

## Figma
Component trong `Components · F`: `Home/<Theme>/…` cho từng slot, `Avatar/Common/1…6`, `Avatar/<Theme>/Frame` (variant `State=Default|Selected`).
**Frame duyệt `Đợt 6`**, mỗi theme 1 cột:
1. Màn Home 500×1080 **ghép lại từ lớp mới** (hero + brand + player HUD có avatar 1 + coin + Settings + thẻ MÀN 09 + Vô tận + thanh điều hướng tab Home) đặt cạnh màn Home gốc để so.
2. Popup "CHỌN ẢNH ĐẠI DIỆN": dùng PopupBody + PopupRibbon (Đợt 5), lưới 2×3 sáu avatar trong khung theme, avatar 2 ở trạng thái Selected, nút Primary "XONG".
3. Thanh điều hướng 3 trạng thái (tab Shop / Home / Collection đang chọn).

## Xuất
PNG đúng kích thước, nền trong suốt, 4 góc alpha 0, vùng giữa 9-slice một màu. Ghi đè chỉ `InkHomeHero`, `NeonHomeHero` (giữ `.meta`). Master `ArtV4/<Theme>/Masters/` (avatar: `ArtV4/Common/Masters/`). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT6/` — ghi kích thước Figma, lề 9-slice, prompt AI cho avatar 3–6. Dừng chờ Claude.

# Codex — Đợt 8 · Nhóm G: Nền 1080×2400 × 3 theme (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Frame duyệt: `07B` › `Đợt 8 · 24/11/2026 · Nền` dưới frame Đợt 7 (`700:69732`). Bảng 07A: thêm khung **`G · Nền`** dưới bảng H. Không chồng, 0 TMP, không file tạm.

## Quyết định (Trọng, 24/11)
Mỗi theme **1 ảnh nền dùng chung Home + Gameplay**, nâng từ 852×1846 lên **1080×2400** (vừa điện thoại 1080p 20:9). Không làm 1500×3240.

## File
| Theme | File Unity (ghi đè, giữ `.meta`) |
|---|---|
| Velvet | `Assets/_Game/ArtV4/Images/CommonBackground.png` |
| Thủy Mặc | `Assets/_Game/ArtV4/Images/inkBackground.png` |
| Neon | `Assets/_Game/ArtV4/Images/neonBackground.png` |

## Bước 0 — Tìm nguồn gốc độ phân giải cao (bắt buộc, ghi báo cáo)
Nền trong các màn Figma (Home/Gameplay của từng theme) là image fill. Dùng Plugin API `figma.getImageByHash(hash).getSizeAsync()` để đo **kích thước ảnh gốc** đang lưu trong Figma, và tìm trong `ArtV4/<Theme>/Masters`, `ArtV4/Final`, `ArtV4/Production` bản nền lớn nhất. **Nếu có nguồn ≥ 1080×2400 → dùng nguồn đó** (chỉ crop/scale), không AI.

## Bước 1 — Nếu không có nguồn đủ lớn: phóng to có kiểm soát
- Dùng ImageGen ở chế độ **chỉnh ảnh, giữ nguyên bố cục**: phóng to và làm nét chi tiết (vân gỗ, rèm, lá trúc, đèn neon), **không thêm/bớt vật thể, không đổi vị trí, không đổi màu**.
- Khung hình: scale theo chiều cao lên 2400 (rộng ≈1108) rồi **cắt giữa còn 1080** (mất ~14px mỗi bên, chỉ là mép trang trí).
- **Kiểm độ trung thành (bắt buộc):** thu ảnh mới về 852×1846 (cùng cách cắt) và so với ảnh cũ: sai khác trung bình mỗi kênh ≤ 6/255, không vùng nào lệch hình (ghi số đo vào báo cáo, kèm ảnh chênh lệch phóng đại). Không đạt → làm lại.
- Không chữ, không logo, không vật thể mới. Vùng giữa (nơi bàn 5×5 và HUD nằm) giữ tối/đơn giản như bản gốc để không tranh với lá bài.

## Frame duyệt `Đợt 8`
Mỗi theme 1 cột: (1) nền mới ở 540×1200 (½), (2) crop 1:1 cùng một vùng chi tiết (ví dụ rèm/đèn lồng/đèn neon) **cũ vs mới** phóng 2× để thấy độ nét, (3) màn Gameplay đã duyệt đặt lên nền mới (thay nền cũ) để kiểm vẫn hài hòa.

## Xuất
PNG 1080×2400, RGB không cần alpha (nền đặc). Master 2× nếu có vào `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT8/` (nguồn dùng, kích thước nguồn Figma, số đo độ trung thành, prompt AI nếu có, dung lượng file). Dừng chờ Claude.

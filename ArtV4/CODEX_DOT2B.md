# Codex — Đợt 2b · Sửa khung lá Ace Velvet + Neon (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ sửa `CardFaceAce` của Velvet và Neon.** Không đụng Thủy Mặc (đã đạt, là chuẩn tham chiếu), không đụng `OrnA` 3 theme, không đụng slot nào khác của Đợt 2.

## Vì sao sửa
Ace là bậc cao nhất (trên J/Q/K) nhưng hiện trông **kém sang hơn** lá K:
- Velvet: viền tím mảnh, mỏng hơn viền vàng T3 → sai thứ bậc.
- Neon: viền kính tối mảnh, dải hologram gần như không thấy → gần giống lá T1.
Chuẩn đạt: Thủy Mặc `Ink/CardFaceAce.png` — viền sơn đỏ dày, đọc ra ngay là lá đặc biệt.

## Yêu cầu
- **Độ dày viền Ace ≥ viền T3** (`RoyalFace` cùng theme) và rõ ràng nổi hơn khi đặt cạnh nhau ở 84px. Toàn bộ trang trí viền nằm trong 28px ngoài cùng (giữ 9-slice), cạnh dày đáy giữ như T3.
- **Velvet:** viền **vàng foil dày như K** + một **dải men tím đậm** chạy bên trong viền vàng (2 lớp: vàng ngoài, tím trong), 1 đường sáng mảnh ở mép trên-trái. Có thể thêm 4 điểm đinh vàng nhỏ ở 4 góc, nằm trong viền.
- **Neon:** viền **hologram dày** thấy rõ đủ 3 màu chuyển cyan `#3DF2FF` → magenta `#FF2E93` → vàng `#FFE45C` chạy quanh viền, trên nền kính tối; một vệt sáng mảnh bên trong viền. Không phát sáng tràn ra ngoài silhouette (4 góc alpha 0, không halo).
- Mặt giữa: giữ **đúng mặt sáng T1** của theme (thay lại bằng màu T1 như bản trước), vùng giữa 144×144 một màu, alpha 255.
- Cách làm: ưu tiên dựng **vector trong Figma** dựa trên hình học T3 (`451:50475/451:50476`) — viền dày hơn + lớp màu. Chỉ dùng AI nếu vector không đạt chất foil/hologram; khi đó vẫn thay mặt giữa bằng T1.

## Figma
Sửa thẳng variant `Tier=Ace` trong `Card/Velvet/Face` và `Card/Neon/Face` (`Components · B`, giữ ID). Frame duyệt mới `Đợt 2b · 23/11/2026 · Ace` dưới frame Đợt 2 (`608:62637`), không chồng: mỗi theme 1 hàng gồm **K · Ace mới · Ace cũ (mờ 40%)** ở 84px và Ace phóng 1,35×; thêm Thủy Mặc làm chuẩn so.

## Xuất
Ghi đè `Assets/_Game/ArtV4/Images/Velvet/CardFaceAce.png` và `.../Neon/CardFaceAce.png` (200×200). Master mới vào `ArtV4/<Theme>/Masters/` (bản cũ đổi tên `_v1`, không xóa). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT2B/`. Không để file tạm. Dọn TMP. Rồi **dừng** chờ Claude.

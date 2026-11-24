# Codex — Đợt 6b · Khung avatar "đang chọn" phải nhìn ra ngay (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ sửa `AvatarFrameSelected.png` × 3 theme.** Giữ nguyên `AvatarFrame.png`, 6 avatar và mọi slot khác Đợt 6.

## Vì sao sửa
Bản hiện tại chỉ dày hơn bản thường ~3px trên khung 256 (hiển thị 64px → chưa tới 1px). Trong popup "Chọn ảnh đại diện" không thấy avatar nào đang được chọn.

## Yêu cầu (256×256, giữa trong suốt, cùng tâm và cùng đường kính trong với `AvatarFrame`)
1. **Viền dày gấp đôi** bản thường, sáng hơn (vàng foil Velvet · vàng thếp/son Thủy Mặc · cyan-hồng Neon).
2. **Quầng sáng ngoài** mềm theo màu nhấn theme, rộng ~8px, nằm trong canvas (4 góc alpha 0, không bị cắt).
3. **Huy hiệu ✓** tròn ở góc dưới-phải (đường kính ~64px trên 256), dùng đúng kiểu `GoalCheck` của theme (Đợt 4), đè lên viền.
Ở 64px phải phân biệt được ngay trong 1 giây giữa 6 avatar.

## Figma
Sửa variant `State=Selected` trong `Avatar/<Theme>/Frame` (giữ ID). Frame duyệt `Đợt 6b · 24/11/2026 · Avatar chọn` dưới frame Đợt 6: mỗi theme popup "CHỌN ẢNH ĐẠI DIỆN" ở **kích thước thật** (avatar 64px) với avatar 2 Selected, và 1 hàng phóng 2× để so thường/chọn.

## Xuất
Ghi đè 3 PNG (chưa có `.meta`). Master mới `ArtV4/<Theme>/Masters/` (bản cũ `_v1`). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT6B/`. Không file tạm, 0 TMP. Dừng chờ Claude.

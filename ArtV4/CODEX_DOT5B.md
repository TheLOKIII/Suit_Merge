# Codex — Đợt 5b · Nút "Vô hiệu" và ô màn "Khóa" phải đặc (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ sửa 15 file:** `Button<Primary|Secondary|Gold|Danger>Disabled.png` (12) và `LevelNodeLocked.png` (3). Giữ nguyên mọi file khác của Đợt 5.

## Vì sao sửa
Hai trạng thái này đang làm bằng **giảm độ trong suốt** (alpha giữa ô: nút 107/255, ô khóa 133/255). Khi đặt lên nền minh họa (tre, đèn lồng, máy neon), nền **lộ xuyên qua** nút → trông như ảnh lỗi, nhất là Thủy Mặc (ô "04" khóa gần như biến mất trên nền giấy).

## Yêu cầu
- **Alpha 255** ở toàn bộ thân (chỉ mép chống răng cưa mới được <255). 4 góc alpha 0. Cùng khuôn, cùng lề 9-slice như hiện tại (nút 44, ô màn 44).
- **Nút Vô hiệu:** lấy bản Default cùng loại, **giảm bão hòa ~70%** và kéo về tông trung tính tối của theme (Velvet tím xám, Thủy Mặc nâu xám, Neon xanh xám), giảm tương phản viền. Vẫn nhận ra được loại nút (xanh/tím/vàng/đỏ nhạt) nhưng rõ ràng "không bấm được". Gờ đáy giữ như Default.
- **Ô màn Khóa:** lấy bản Open, **giảm bão hòa + tối đi ~25%** (Thủy Mặc: giấy ngả xám be, không trắng mờ). Khi đặt số "04" (màu chữ Open, giảm 40%) và ổ khóa lên vẫn đọc được trên nền theme.

## Figma
Sửa thẳng variant `State=Disabled` trong `UI/<Theme>/Button` và `State=Locked` trong `UI/<Theme>/LevelNode` (`Components · E`), giữ ID. Frame duyệt `Đợt 5b · 23/11/2026 · Vô hiệu & Khóa` dưới frame Đợt 5 (`658:67383`): mỗi theme 1 hàng trên **nền minh họa của theme** (chỗ nhiều chi tiết nhất): 4 nút Default cạnh 4 nút Vô hiệu mới (có chữ), và ô 03 Current · 04 Khóa mới · 04 Khóa cũ (để so).

## Xuất
Ghi đè 15 PNG (chưa có `.meta`). Master mới vào `ArtV4/<Theme>/Masters/` (bản cũ đổi tên `_v1`). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT5B/`, có cột **alpha tâm** từng file. Không file tạm, 0 TMP. Dừng chờ Claude.

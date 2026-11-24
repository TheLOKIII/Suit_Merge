# Codex — Đợt 9b · Lá số trong ảnh giới thiệu theme thiếu chữ hạng (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Chỉ làm lại **9 file**: `ThemePreview/ThemeThumb/ThemeTile` × `Velvet/Ink/Neon` (ghi đè, chưa có `.meta`) + sửa 1 lỗi bố cục trong màn Shop Velvet. Giữ nguyên khung UI (ShopCard, CollectionTile, PreviewFrame).

## Lỗi
1. **Lá số (T1/T2) không có chữ hạng**: trong ThemePreview/Thumb/Tile chỉ K và Q có chữ; các lá ♣, ♦, ♠ còn lại trắng trơn → trông như lá bài lỗi, đúng ở ảnh dùng để bán theme.
2. Màn `06 / Shop · Theme` Velvet (`377:50761`): chữ "Còn thiếu 60 coin" đè lên nút MUA của Midnight Neon.

## Yêu cầu
- Mọi lá trong 3 loại ảnh đều có **chữ hạng** ở góc dưới-phải, cùng cỡ/vị trí như K/Q đang có, đúng **font hạng của theme**: Velvet Abril Fatface Regular · Thủy Mặc Kaisei Tokumin ExtraBold · Neon Oxanium ExtraBold; màu theo chất (đỏ/tối của theme, Đợt 2). Kiểm cả K/Q hiện tại cũng đúng font theme.
- Gợi ý hạng (đủ 3 bậc): ♣ **3** (T1) · ♦ **7** (T2) · ♠ **9** (T2) · ♦ **5** (T1); K, Q giữ nguyên. ThemeTile: lá ♦ phía sau = **8**.
- Sửa Shop Velvet: đặt "Còn thiếu 60 coin" **dưới** hàng nút (hoặc trên giá), không chồng lên nút nào; kiểm luôn 2 màn Shop Thủy Mặc/Neon.

## Figma & xuất
Sửa thẳng component `Theme/Common/Preview|Thumb|Tile` (giữ ID) → các màn Shop/Bộ sưu tập tự cập nhật. Frame duyệt `Đợt 9b · 24/11/2026 · Chữ hạng` dưới frame Đợt 9 (`716:73145`): 3 ThemePreview 300×540 + 3 ThemeTile + màn Shop Velvet đã sửa. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT9B/`. Không file tạm, 0 TMP. Dừng chờ Claude.

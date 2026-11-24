# Codex — Đợt 6c · Đổi trang phục 4 avatar mới (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ làm lại `AvatarCommon3…6.png`.** Giữ nguyên `AvatarCommon1/2` (từ Figma `412:52506`, `412:52509`), khung avatar và mọi slot khác.

## Vì sao (Trọng chốt 24/11)
Cả 6 avatar đang mặc cùng áo vest tím viền vàng của 2 avatar gốc → giống "đồng phục nhân viên", thiếu cá tính khi người chơi chọn ảnh đại diện.

## Yêu cầu
- **Giữ nguyên:** khuôn mặt, kiểu tóc, màu da, nền tròn màu trơn, khung hình bán thân, góc 3/4, ánh sáng ấm, nét vẽ semi-realistic hoạt hình như bản hiện tại. Không viền ngoài (khung theme là lớp riêng). Ngoài vòng tròn alpha 0. 256×256, lề 6–10%.
- **Chỉ đổi trang phục**, mỗi người một kiểu, không lặp màu chủ đạo với áo vest tím của avatar 1–2:
  - 3 (nữ tóc ngắn, kính, nền xanh ô liu): **áo len cổ lọ màu kem**.
  - 4 (nam lớn tuổi râu bạc, nền đất nung): **áo sơ mi kẻ ca rô xanh navy + áo gile len nâu**.
  - 5 (nữ tóc tết, nền xanh mòng két): **áo khoác denim nhạt + áo thun vàng mù tạt**.
  - 6 (nam trẻ đội mũ, nền vàng đất): **hoodie xanh lá đậm** (mũ lưỡi trai đổi sang cùng tông hoodie hoặc đen).
- Cách làm: dùng chính ảnh hiện tại làm ảnh gốc để chỉnh (giữ mặt/tóc/nền), chỉ thay vùng áo. Nếu mặt bị đổi, làm lại đến khi giữ được mặt.
- Không logo/chữ/thương hiệu trên áo. Không giống người thật/nhân vật có bản quyền.

## Figma
Thay ảnh trong `Avatar/Common/3…6` (giữ ID). Frame duyệt `Đợt 6c · 24/11/2026 · Trang phục avatar` dưới frame Đợt 6b: popup "CHỌN ẢNH ĐẠI DIỆN" của cả 3 theme ở kích thước thật (avatar 64px) với 6 avatar mới, và 1 hàng 6 avatar ở 128px cạnh bản cũ (mờ 40%) để so.

## Xuất
Ghi đè 4 PNG `Assets/_Game/ArtV4/Images/AvatarCommon3…6.png` (đã có `.meta` → giữ nguyên). Master mới `ArtV4/Common/Masters/` (bản cũ `_v1`). Báo cáo + `REVIEW.png` + prompt AI: `ArtV4/Export/DOT6C/`. Không file tạm, 0 TMP. Dừng chờ Claude.

# Codex — Đợt 1b · Sửa 2 slot của Đợt 1 (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` trước (đã sửa T3). **Chỉ làm 2 việc dưới đây**, không đụng slot khác của Đợt 1 (A1, A2, A4, A6, A7, A5 Velvet/Neon đã duyệt).
> Bảng đích: `07A` › `A · Bàn & tay` (`580:61567`), component trong `Components · A` (`584:61564`). Frame duyệt mới trong `07B` (`580:61660`): `Đợt 1b · 23/11/2026 · Sửa A3 + cung Thủy Mặc`, đặt **ngay dưới** frame `Đợt 1` (`588:61610`), không chồng.

## Việc 1 — A3 Ô không tồn tại (`CellVoid`) × 3 theme — LÀM BẰNG VECTOR, KHÔNG DÙNG AI
**Vì sao sửa:** bản cũ là ô đen bóng viền dày, nổi hơn lá bài, đọc như vật cản/bom. Ý nghĩa đúng là "chỗ này không có ô" → phải **lùi ra sau**.
**Hình mới:**
- 400×400, **ruột trong suốt hoàn toàn** (không fill) → khi đặt lên bàn sẽ lộ nền khung bàn A1.
- Chỉ có **1 viền nét đứt** hình chữ nhật bo góc, lùi vào trong ~8% mỗi cạnh (khoảng 32px), bo góc bằng bo góc của ô trống A2 cùng theme.
- Nét: dày 6px, gạch 18 / hở 14, đầu nét tròn. Màu = màu viền/đường kẻ đậm nhất của khung bàn theme đó, **độ mờ 35%**. Không bóng, không glow, không gradient, không ký hiệu.
  - Velvet: dùng màu viền vàng tối của BoardPanel Velvet.
  - Thủy Mặc: màu mực nâu/đen của khung bàn Thủy Mặc (**không dùng cam**).
  - Neon: màu viền tím/xanh tối của khung Neon, **không phát sáng**.
- Kiểm tra bằng mắt: đặt cạnh A2 trên bàn → phải thấy rõ khác ô trống, nhưng mắt **không** bị kéo về nó trước lá bài.
**Figma:** sửa thẳng 3 variant `State=Void` có sẵn (`587:61569` Velvet, `587:61581` Thủy Mặc, `587:61593` Neon): xóa ảnh AI bên trong variant, vẽ viền vector. Giữ nguyên ID component để mọi instance tự cập nhật. File `*_ai.png` cũ của CellVoid giữ lại trong Masters, không xóa.
**Xuất:** ghi đè `Assets/_Game/ArtV4/Images/<Velvet|Ink|Neon>/CellVoid.png` (400×400). Master vector không cần PNG master.

## Việc 2 — A5 Cung xoay Thủy Mặc (`Ink/FXRotateArc.png`)
**Vì sao sửa:** đầu mũi tên là ngọc xám, trông như mảnh đá, lệch dáng so với Velvet/Neon.
**Hình mới:**
- Làm lại **cả cung** (thân + đầu) bằng đổi vật liệu từ `ArtV4/Velvet/Masters/FXRotateArc_master.png`. **Dáng, độ cong, độ dày, vị trí và kích thước đầu mũi tên phải trùng bản Velvet** (chồng 2 bản lên nhau, viền alpha lệch ≤ 2%).
- Vật liệu Thủy Mặc: thân **sơn mài đỏ son** viền mực nâu đen, có vệt sáng nhẹ trên-trái; đầu mũi tên **cùng vật liệu với thân** (sơn đỏ), có thể thêm 1 viền ngọc bích xanh mảnh ở mép. **Không** xám, **không** đá, **không** nét cọ loang ra ngoài silhouette.
- Nền trong suốt, 4 góc alpha 0, không halo trên `#2A1235` và `#F5EBDD`.
- Nếu ảnh AI không giữ được dáng: tách alpha của bản Velvet làm mặt nạ, tô vật liệu Thủy Mặc vào trong mặt nạ (cho phép, ưu tiên đúng dáng hơn chi tiết).
**Figma:** thay ảnh trong component `FX/Ink/RotateArc` (`584:61565`), giữ ID. Master mới: `ArtV4/Ink/Masters/FXRotateArc_master.png` (bản cũ đổi tên `FXRotateArc_master_v1.png`, không xóa).
**Xuất:** ghi đè `Assets/_Game/ArtV4/Images/Ink/FXRotateArc.png` (320×80).

## Frame duyệt `Đợt 1b`
- Hàng 1: bàn 5×5 của **cả 3 theme** (dựng lại như Đợt 1, 468×468) có 2 ô A3 mới + vài lá bài, để so độ "chìm" của A3.
- Hàng 2: 3 cung xoay Velvet / Thủy Mặc mới / Neon xếp ngang cùng tỉ lệ, dưới mỗi cung ghi tên theme; thêm 1 bản Thủy Mặc cũ mờ 40% ghi "cũ" để so.

## Báo cáo
`ArtV4/Export/DOT1B/REPORT.txt` + `REVIEW.png` (ảnh frame Đợt 1b). Bảng: slot · theme · node ID · file · kích thước · T1 · T2 · lệch dáng so Velvet (với A5). Ghi rõ chưa đạt và vì sao. Dọn TMP. Rồi **dừng** chờ Claude.

# Codex — Đợt 18 · Ảnh đại diện theme (27/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` và quy tắc khóa phong cách Velvet v3 trước.
> Phản hồi của Trọng (27/11): khung hình theme trong Shop "chỉ ghép ảnh vào", ảnh không phù hợp. Ảnh hiện tại là ảnh chụp màn hình bàn cũ (khay nâu/khay tối, lá còn icon bậc ở góc — đã bỏ từ 25/11), không cùng phong cách cartoon.
> Claude đã sửa bố cục thẻ Shop; Codex **chỉ vẽ ảnh + khung**, không sửa màn.

## Nội dung ảnh (3 theme chung bố cục, khác vật liệu)
Một **poster minh họa** thể hiện cảm giác theme, KHÔNG phải ảnh chụp màn hình:
- Giữa: bàn chơi của theme (theo bàn Home hero đã chốt: bàn tròn có 3 lá 8♦ 8♠ 8♥ nằm trên), nhìn chéo nhẹ từ trên.
- Nền sau: Velvet = sân khấu rèm tím, đèn vàng · Thủy Mặc = giấy dó, núi mực, tre, hoa mai, sơn mài đỏ · Midnight Neon = kính tối, viền neon cyan–tím, ánh hologram.
- Lá bài đúng phong cách lá của theme (Velvet: kem viền vàng; Ink: giấy ngà nét mực; Neon: trắng xanh viền cyan). **Không icon bậc ở góc lá.**
- Casual cartoon bóng bẩy (khối chunky, viền tối dày, cel-shading 2–3 tông + 1 highlight). Không chữ/số ngoài hạng trên lá.

## Slot (giữ ID — vẽ lại vào chính component để Shop + Bộ sưu tập tự cập nhật)
| Slot | Component (ID) | Kích thước | Ghi chú |
|---|---|---|---|
| T1 | `Theme/Common/Thumb` (715:71119), 3 variant | 304×384 | Ảnh dọc trong thẻ Shop (hiển thị 124×158, khung bo góc cắt ảnh) — chủ thể giữa, lề 8% |
| T2 | `Theme/Common/Preview` (714:70939), 3 variant | 600×1080 | Ảnh lớn ở Bộ sưu tập / Chi tiết theme — cùng tranh T1, dọc cao hơn |
| T3 | `Theme/Common/Tile` (714:71266), 3 variant | 280×224 | Ô nhỏ chọn theme — crop ngang của cùng tranh |
| T4 | `Shop/Velvet/ThemeCoverFrame` (mới, trong `Components · P` 972:45153) | 132×166, 9-slice lề 24 | Khung vàng chunky bo góc, lòng trong suốt, đặt đè lên T1 trong thẻ Shop; cùng nét viền `Shop/Velvet/PackPanel` |

Vẽ **Velvet trước** → Ink/Neon giữ đúng bố cục, chỉ đổi vật liệu.

## Figma
- Thay fill ảnh trong 9 variant T1–T3 (giữ ID, giữ kích thước). Xóa lớp con cũ (ảnh chụp bàn/lá cũ) bên trong variant.
- Frame duyệt 07B: `Đợt 18 · <ngày> · Ảnh theme` — 3 theme cạnh nhau ở cả 3 kích thước + 1 thẻ Shop mẫu có khung T4.
- Xuất PNG → `Assets/_Game/ArtV4/Images/<Theme>/ThemeThumb.png`, `ThemePreview.png`, `ThemeTile.png`; `Assets/_Game/ArtV4/Images/CommonShopThemeCoverFrame.png`. Báo cáo `ArtV4/Export/DOT18/`.
- Lưu lên Figma ngay khi xong từng theme. Không tạo node cấp page.

## Kiểm
3 ảnh T1 cạnh nhau: nhìn thoáng phân biệt ngay 3 theme; cùng bố cục, cùng góc nhìn. Ở 124×158 vẫn đọc được bàn + 3 lá. Báo cáo rồi dừng chờ Claude.

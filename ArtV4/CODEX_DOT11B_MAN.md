# Codex — Đợt 11b · Dựng lại màn bằng bộ UI v2 × 3 theme (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` (**đặc biệt mục “Bổ sung 24/11”: bố cục dọc, không dịch 07A/01 sang ngang**). Nguồn component: 07A › `Components · E` (bộ UI v2 Đợt 11a). Mẫu bố cục: frame `Đợt 11 · Prototype UI v2 · Velvet` (`763:58151`) và popup Cài đặt trong `Đợt 11a` (`784:58888`), page `Suit Merge · Lịch sử duyệt`.
> Phạm vi: **màn trong 6 section luồng** — Velvet `345:44465` (luồng) / `345:44466` (popup), Thủy Mặc `345:44467` / `345:44468`, Neon `345:44469` / `345:44470`. **Giữ ID frame màn và cỡ 500×1080.** Lá bài/booster/blocker trong màn hướng dẫn & gameplay **để Đợt 11c**, đợt này không đụng.

## Phần A · Thay UI cũ trên MỌI màn (cơ học, cả 3 theme)
Hiện ~190 màn còn instance v5 từ page Lưu trữ: `UI/Button`, `Art/Common/close`, `UI/Pill`, khối “Heading” chữ nhật phẳng. Thay hết:
| Cũ | Mới (`UI/<Theme>/…` Đợt 11a) | Quy tắc |
|---|---|---|
| `UI/Button` | `Button` đúng **vai trò theo nhãn** | **Primary**: TIẾP TỤC, CHƠI, BẮT ĐẦU, VÀO CHƠI THỬ, DÙNG NGAY, DÙNG THEME, NHẬN, ĐÃ HIỂU, XÁC NHẬN MUA, TUYỆT, THỬ LẠI (sau lỗi) · **Gold**: mọi nút có giá (MUA…, “500 coin”, “49.000đ”, MUA COIN) — **giá nằm trong nút: icon coin ≥ 40 px + số ≥ 30 px**, giá tiền thật không có coin · **Secondary**: ĐỂ SAU, QUAY LẠI, HỦY, CHƠI THỬ, VỀ SHOP, VỀ CỬA HÀNG, XEM GÓI KHÁC, VỀ HOME (ở Pause), CÀI ĐẶT, CHƠI LẠI · **Danger**: BỎ VÁN, THOÁT, XÁC NHẬN BỎ |
| `Art/Common/close` | `RoundClose` 56 px, đặt chồng góc trên-phải khung popup (như mẫu) | |
| “Heading” chữ nhật + chữ tiêu đề | `PopupRibbon` + chữ trắng viền đậm (Baloo 2 ExtraBold) | màn full-screen (Shop, Bộ sưu tập, Chọn màn) giữ thanh tiêu đề nhưng dùng `PopupRibbon` ở đầu màn |
| Khối nền popup phẳng (`Popup body`, “Purchase details”…) | `PopupBody` (khung+lòng theo theme) | |
| `UI/Pill` BẬT/TẮT | `Toggle` (rãnh + núm) | |
| `UI/Pill` số dư / ô coin header | `BalancePill` + coin 28–32 px + số + `PlusButton` | |
| Tab GÓI/THEME/BOOSTER | `TabOn` / `TabOff` | |
**Mỗi màn tối đa 1 nút Primary hoặc 1 Gold làm nút chính**; các nút còn lại Secondary hoặc dạng chữ. Chiều cao nút tối thiểu 48. Chữ trên nút: trắng + viền đậm cùng tông (Neon xanh chanh: viền xanh rêu đậm, đủ tương phản).

## Phần B · Dựng lại bố cục các màn yếu (cả 3 theme)
1. **05 Cài đặt** → popup như mẫu `763:58307`/Đợt 11a: ruy băng, nút Đóng, 4 hàng `SettingsRow` + `IconBadge` + icon chung 52 px (Âm thanh, Nhạc nền, Rung, Ngôn ngữ) + Toggle; Ngôn ngữ = nút Secondary nhỏ “TIẾNG VIỆT”. Dưới: dòng chữ “Điều khoản · Quyền riêng tư · Hỗ trợ” + “Phiên bản 1.0.0 · ID …”. **Bỏ nút XONG, bỏ Khôi phục giao dịch.**
2. **07 Shop · Booster** → mỗi thẻ: icon booster lớn (≥ 88 px) trong huy hiệu, tên + “Mở từ màn X”, **nút Gold có coin + giá bên trong**; booster chưa mở (theo màn hiện tại 09: Hammer L18, Joker L23) = thẻ tối 45% + `CommonLock` + nút Disabled “MÀN 18”. Header: tiêu đề + `BalancePill` + `PlusButton` (sửa ô số dư trống/coin lơ lửng). Bỏ gạch chân lỗi dưới “UNDO”. Tab dùng TabOn/Off.
3. **06 Shop · Theme**: header + tab như trên; nút mua theme = Gold có coin; theme đang dùng = nút Disabled “ĐANG DÙNG”.
4. **09 Theme · Chi tiết, 10 Thiếu coin, 11 Xác nhận mua, 12 Mua thành công, 13–16 (chơi thử/Bộ sưu tập)** → khung `PopupBody`, ảnh theme **lớn** (ThemePreview Đợt 9 + PreviewFrame, cao ≥ 360) thay ảnh nền nhỏ, mô tả ngắn 2 dòng, **1 nút chính + 1 nút phụ** (10: MUA COIN = Gold chính, CHƠI THỬ = Secondary, QUAY LẠI = chữ hoặc nút Đóng). Bỏ dòng chú thích chữ xám nhỏ ở góc trên.
5. **19 Pause, 20 Xác nhận bỏ ván, 21–23 kết thúc ván, 24–30 popup thông báo** → khung popup + ruy băng + nút Đóng; Pause: TIẾP TỤC (Primary), CHƠI LẠI + CÀI ĐẶT (Secondary), BỎ VÁN (Danger) — có thể dạng 3 nút tròn icon + 1 nút lớn.
6. **49–51 Shop gói**: thêm liên kết chữ nhỏ **“Khôi phục giao dịch”** cuối danh sách (51) → mở 54 rồi 64 (cập nhật sơ đồ luồng IAP làn 6: điểm vào = cuối Shop gói, không còn Cài đặt).
7. **Sửa nhỏ 11a:** núm toggle Thủy Mặc khi bật bị trùng màu rãnh → đổi núm thành **ngọc trắng/ngà** (ghi đè `Ink/ToggleKnob.png`, cùng cỡ). Ô số dư trong bảng E: coin 28–32 px, không thu nhỏ.

## Duyệt
Frame `Đợt 11b · 25/11/2026` dưới `Đợt 11a` (`784:58888`) trên page Lịch sử duyệt: mỗi theme 1 hàng gồm 05, 07, 06, 09, 10, 19, 51 (½ cỡ, 250×540) + 1 dòng ghi số instance v5 còn lại trong 6 section (**mục tiêu 0 cho `UI/Button`, `Art/Common/close`, `UI/Pill`**; lá bài/booster/blocker v5 được phép còn — để 11c).

## Xuất
Không cần PNG mới (trừ `Ink/ToggleKnob.png`). Báo cáo `ArtV4/Export/DOT11B/REPORT.txt` (số màn đã thay theo section, số instance v5 trước/sau theo loại, danh sách màn đổi bố cục) + `REVIEW.png`. **Dừng chờ Claude.**

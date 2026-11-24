# ĐIỀU CHỈNH 1 cho CODEX_PROMPT_SuitMerge_Asset_v6_FINAL (21/11/2026)

> Do người dùng (Trọng) duyệt. Các điểm dưới đây **thay thế** điểm tương ứng trong prompt v6 FINAL. Điểm nào không nhắc tới thì giữ nguyên.

## Đã kiểm tra trước (chỉ đọc, 21/11 22:0x)
- Art v4 (270:39744): 5.857 instance, 100% main component nằm trên chính page này, 0 mất main.
- Bài cuối kì (0:1): 4.354 instance, 100% main nằm trên chính page này, 0 mất main.
- Archive (445:53019): 1.103 instance, tất cả trỏ về component của Art v4; 0 component; không page nào trỏ vào Archive.
→ Chuyển node bằng `appendChild` giữ được liên kết. Không có phụ thuộc chéo.

## Đ1. KHÔNG xóa page Archive
- Bước D: **chỉ xóa page "Suit Merge — Art v4" (270:39744)**, và chỉ khi page đã trống (0 node con).
- Page "Suit Merge — Archive" (445:53019): **giữ nguyên nội dung**, đổi tên thành **"Suit Merge — Lưu trữ nháp v4"**, chuyển xuống **cuối** danh sách page.
- Sau lượt này file còn đúng **6 page**: Bài cuối kì (đầu), Thực hành 4, Bài giữa kỳ, User Flow, Bài thực hành, Suit Merge — Lưu trữ nháp v4 (cuối).

## Đ2. Tách phần tham khảo game gốc (Cards Up!) ra section riêng
- Trước bước C1, di chuyển section **"12 · Tham khảo · Mood & Reference" (218:1393)** — đang nằm trong `262:3811 › 225:3328 F · Tham khảo` — ra thành con của một section cấp cao **mới** trên page 0:1 tên **"R · Tham khảo game gốc — Cards Up!"**.
- Vị trí: ngay **sau section 00 · Bìa, mục lục, quyết định** và **trước 01**.
- Dùng `appendChild`, **giữ node ID**, không sửa/không nén/không thay ảnh. Kiểm tra sau khi chuyển: 218:1393 vẫn chứa đủ **7 node có image fill**.
- Phần còn lại của "F · Tham khảo" (tiêu đề, mô tả) để nguyên trong 99.

## Đ3. Hoãn toàn bộ Bước E (dọn variable/style)
- **Không xóa** variable collection, mode, text style, paint style, effect style nào trong lượt này. Ghi "Hoãn theo yêu cầu người dùng" vào changelog.

## Đ4. Frame 00 "Bắt đầu tại đây" (357:46786) là ảnh phẳng (0 lớp con)
- Không cố sửa chữ trong ảnh. Muốn cập nhật mục lục theo section mới (có R) thì **tạo frame mục lục mới bằng text thật** đặt cạnh frame 00 trong section 00, **không xóa** frame 00.

## Đ5. Điểm dừng an toàn
- Sau khi xong **Bước C** (đã chuyển hết, đã sắp section, Art v4 trống), **DỪNG**, gửi ảnh chụp page "Bài cuối kì" + số liệu kiểm tra (instance mất main = 0, node ID frame 26–28 không đổi, 218:1393 có 7 ảnh). **Chỉ làm Bước D khi người dùng trả lời "xóa Art v4".**

## Tiêu chí nghiệm thu bổ sung
- [ ] Section "R · Tham khảo game gốc — Cards Up!" nằm sau 00, chứa 218:1393 với đủ 7 ảnh.
- [ ] Page Archive còn nguyên, đã đổi tên "Suit Merge — Lưu trữ nháp v4", nằm cuối.
- [ ] Không variable/style nào bị xóa.

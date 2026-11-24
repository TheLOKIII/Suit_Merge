# Velvet Night — bản duyệt R3

[Xem Home + gameplay](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=384-51271) · [Thử chuyển tab và trạng thái booster](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=377-50294) · [Motion chọn tab](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=384-51718).

Đây là bước duyệt Velvet Night theo hướng vừa chốt, trước khi áp dụng sang Thủy Mặc và Midnight Neon. Chỉ chỉnh trang Suit Merge — Art v4; các bản trước vẫn được giữ để so sánh.

- Home bỏ khung đếm số màn vượt qua và câu hướng dẫn ghép. Nút chơi là thao tác chính; Vô tận nhỏ hơn phía dưới.
- Điều hướng đổi thành Shop — Home — Bộ sưu tập. Tab đang chọn có bệ nâng, icon lớn hơn, nhãn và dấu chọn. Các tab khác không hiện nhãn thường trực. Có ví dụ cả ba màn và video chuyển trạng thái.
- Gameplay dùng nền tím dịu riêng, bỏ các chi tiết vàng sáng phía sau bàn và điều khiển. Hốc chính giữ Piece đang cầm, hốc phụ có các mép bài Next xếp sau và dấu chuyển tiếp. Không dùng các dòng “Lá đang cầm” / “Tiếp theo”.
- Booster chỉ dùng icon và badge số lượng; bỏ bốn nhãn tên. Chạm búa xem trạng thái chọn mục tiêu và nút hủy. Chạm Joker bị chặn xem lời giải thích ngắn rồi tự trở lại. Đây là các trạng thái prototype, không thực hiện tiêu hao booster hoặc luật bàn chơi.
- Blocker giữ khổ và góc nhìn của lá bài, có chất liệu và cạnh rõ hơn: ba cấp đá, hai lưng bài, hai lớp băng, khung đếm bom thường/nguy hiểm, bốn ấn sàn. Số/chất và đếm ngược vẫn là layer riêng. Không thêm hình minh họa nhân vật cho J/Q/K.

## Ảnh và nguồn

`Masters/` chứa 11 ảnh được chọn, tạo bằng công cụ imagegen tích hợp: Stone3/2/1, BackWarm/Cool, Ice2/1, BombSafe/Danger, QuietBG và MainDock. `prompts.json` cùng `generation-notes.json` ghi prompt, vai trò tham khảo và bản bị loại. Các ảnh blocker là bề mặt/overlay front-on, không phải icon vật thể rời.

`Previews/review-png.png`: cặp màn hình mới. `review.mp4`: chuyển động nhấc bài. `nav.mp4`: chuyển tab. Các frame kiểm tra nằm trong `nav-check.png` và `hand-check.png`.

Trong Figma, UI/chữ/số/bố cục vẫn chỉnh sửa được; ảnh xuất toàn màn chỉ dùng làm bản xem. Prototype có kích thước thiết kế 500 × 1080. Những số như 640 coin, điểm 1.450 hay kỷ lục 2.800 là trạng thái minh họa. Bàn có blocker được ghi là bàn mẫu.

## Phạm vi kiểm tra

Đã xem ở kích thước màn chơi và lấy frame video để kiểm tra vị trí thẻ, độ đọc số/chất, nhịp nhấc bài và ba trạng thái tab. `validation.json` kiểm tra ảnh không trống, thứ tự tab, việc bỏ tiến độ Home và nhãn booster. Chưa đưa hướng R3 vào scene Unity hoặc nhân sang hai theme còn lại trong bước duyệt này. Các chức năng Shop/Collection và gameplay mới không được triển khai bằng prototype.

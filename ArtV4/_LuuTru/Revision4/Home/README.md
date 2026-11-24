# Velvet Night — Home R4

Figma review: https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=401-52089
Home gốc đã sửa trực tiếp: node 377:50295. Bản Home trong cặp review R3 cũng đã thay bằng bản mới (401:52618).
Phạm vi chỉ trang Suit Merge — Art v4; chưa sửa Unity, Loading, Shop hoặc Collection.

## Đã làm
- Bỏ nhãn chương và nội dung chia chương khỏi Home.
- Tạo ảnh bàn mới: rương/chồng bài nhỏ lùi về sau, mặt nỉ rộng, đường may và ánh sáng tiếp xúc.
- Ba lá 8 dùng card component sẵn có, cùng hàng trong hốc mặt bàn; giữ hai màu chất đỏ/đen.
- Timeline 5 giây: bài trượt vào → ba 8 ghép thành 9♦ với sáng ngắn → trở về. Đây là hoạt cảnh giới thiệu, không phải logic Unity.
- Logo: banner mới không chữ, J/Q/K là card native cùng 62px; giãn quạt để không che chữ; SUIT MERGE là text Baloo 2 ExtraBold.
- Nút Chơi dùng ảnh mép bài ngà + viền vàng + nền nỉ tím; có Default và Pressed.
- Vô tận dùng cùng chất liệu, nhỏ hơn, có chồng bài và dấu vô tận; kỷ lục làm dòng phụ.
- Bệ điều hướng ảnh mới nối chân sân khấu, không còn thanh kem nổi. Shop trái, Home giữa, Bộ sưu tập phải.
- Home icon là bàn bài thu nhỏ. Có 3 component chọn Shop/Home/Collection với bước nâng, ánh sáng và nhãn trạng thái.
- Nút Chơi và tab Shop/Collection giữ liên kết prototype tới các màn hiện có. Các màn đích chưa được áp dụng bệ mới trong lượt này.

## Kiểm tra
- Đã xem toàn màn Home, bảng trạng thái nút/tab.
- Đã kiểm tra video tại 1s (3 lá trên bàn) và 2.6s (lá 9 xuất hiện).
- Asset bitmap chỉ dùng cho chất liệu; text, lá bài, vùng bấm, hierarchy và trạng thái là lớp native Figma.

## Tệp
Masters/ chứa 4 ảnh gốc đã tạo. Previews/ có ảnh Home, bảng review, component, video home-merge.mp4 và hai frame kiểm tra.
state.json và finish-state.json lưu ID. build.js là lịch sử dựng lần đầu, KHÔNG chạy lại nguyên khối trên file hiện tại.


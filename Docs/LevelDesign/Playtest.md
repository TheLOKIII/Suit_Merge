# Đo thời gian chơi Suit Merge trong Unity

1. Bấm Play và chơi các màn thông thường. Nên dùng một phiên Play cho mỗi người thử. Khi nghỉ, mở menu tạm dừng.
2. Kết thúc ván hoặc dừng Play. Chọn **Suit Merge → Playtest → Mở thư mục số liệu**. Mỗi phiên có thư mục riêng trong `PlaytestReports` ở gốc dự án, đặt tên theo thời điểm ghi ván đầu tiên và mã phiên.
3. Mở `TongHop.csv` để xem theo màn, `TungVan.csv` để xem từng lần thử. Nếu Excel đọc sai, dùng **Data → From Text/CSV**, chọn UTF-8, dấu phẩy phân cột và dấu chấm thập phân. Nếu Excel khóa tệp, xem đường dẫn bản mới trong Console. Bản có hậu tố số chứa cả các ván trước đó, tránh cộng trùng.

## Cách đọc số liệu

- Giây chơi gồm thời gian suy nghĩ và hiệu ứng trong lượt khi ván đang diễn ra. Bộ đếm tạm ngừng khi mất focus, tạm dừng, chuyển cảnh, chạy giới thiệu, hiện bảng mở khóa, hướng dẫn chướng ngại, hộp thoại booster hoặc chờ hồi sinh. Để cửa sổ Game được chọn khi chơi.
- Bấm chơi lại đếm số ván bắt đầu từ nút chơi lại, kể cả trong menu tạm dừng. Vào lại từ Home tăng tổng ván nhưng không tăng số lần bấm chơi lại.
- Hồi sinh tiếp tục cùng ván. Nhật ký giữ lý do thua đầu tiên. Bảng tổng hợp chỉ đếm lý do thua cuối cùng của ván thua. Dừng Play lúc game đã báo thua và đang chờ hồi sinh vẫn tính thua.
- Dừng Play, rời màn hoặc khởi động lại khi đang chơi được tính là dở dang. Tổng giây gồm cả ván dở dang. Trung bình ván kết thúc chỉ gồm thắng và thua. Trung bình ván thắng chỉ tính các ván thắng. Ô trống nghĩa là chưa có mẫu phù hợp.
- Chỉ ghi trong Unity Editor, bỏ qua Vô tận, thử giao diện và màn thử riêng của nhà phát triển. Tệp được lưu cục bộ khi chốt ván. Nếu Unity gặp sự cố giữa ván, ván đó có thể bị mất.

## Dùng cho báo cáo

Để tính thời gian trung bình mỗi ván trên nhiều phiên, gộp nhật ký từng ván, lọc kết quả Thắng và Thua rồi lấy trung bình cột Giây chơi. Ghi kèm số người thử và số ván. Với màn 10, đối chiếu cả số lần hồi sinh và số ván thua. Hỏi thêm người chơi về đoạn họ thấy căng thẳng vì thời gian một mình chưa đo được cảm giác này.

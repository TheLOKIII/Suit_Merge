# Suit Merge · Nhịp màn 9–10 và lịch học cơ chế

## Đã áp dụng trong game

Hai phiên trước đều kết thúc màn 9 ở lượt 8 với 2.645 điểm. Ở phiên sau, màn 5 mất 34,92 giây và 15 lượt, màn 10 mất 31,78 giây và 13 lượt. Đây là số liệu của cùng một người chơi. Chưa có thời gian người chơi cho lần chỉnh này.

- **Màn 9** giữ hai cách mở bằng Bích hoặc Tép. Tạo một lá 9 và đạt 2.750 điểm. Sau ba lá mở đầu, tập trung ghép 7♦ để tạo 8, rồi xen 7♦ vào các lượt có 8♦. Mục tiêu là để người chơi tự chuẩn bị cho lần ghép sau. Mức 2.645 điểm cũ chưa đủ qua màn.
- **Màn 10** có hai lá 8♦ ở hàng trên. Dùng Bích ở giữa ngay sẽ dọn rộng nhưng mất cả hai lá. Đặt Bích sang bên và giữ cặp 8♦ cho lượt 7 sẽ tạo được lá 9 sớm. Cả hai hướng đều còn cơ hội qua màn. Tăng từ một lên ba lá 9, hạ điểm từ 3.300 xuống 3.200 để tập trung vào ghép bài. Giữ 24 lá, ba hiệu ứng đã học, không ép ô đặt.

### Kiểm tra sau chỉnh sửa

Mỗi màn chạy 1.000 ván cho mỗi cách chơi, seed 1–1.000, không hồi sinh. Bot hỗn hợp có xác suất 25% chọn ô ngẫu nhiên mỗi lượt, còn lại ưu tiên điểm. Lượt trung bình, tỷ lệ bài dùng và số ô trống ít nhất trung bình lấy từ bot hỗn hợp. Tỷ lệ bài dùng tính theo số lượt chia kích thước bộ bài vì các màn này chỉ có lá đơn.

| Màn | Lượt TB | Bài dùng | Ô trống ít nhất TB | Thắng ưu tiên điểm | Thắng hỗn hợp | Thắng hoàn toàn ngẫu nhiên |
|---|---:|---:|---:|---:|---:|---:|
| 5 | 14,8 | 57% | 14,2 | 100% | 100% | 92,9% |
| 8 | 11,3 | 57% | 7,0 | 100% | 100% | 98,5% |
| 9 | 13,3 | 53% | 17,2 | 100% | 100% | 73,9% |
| 10 | 17,9 | 75% | 14,3 | 100% | 100% | 66,2% |

Màn 10 dự kiến gây áp lực qua số lá còn lại. Bàn không chật hơn màn 5 theo chỉ số ô trống. Khi chơi thử lại, hỏi người chơi lúc nào họ bắt đầu nhìn số lá còn lại và liệu họ có thấy cách gỡ hay chỉ chờ bài. Kiểm tra riêng người chơi mới vì đặt hoàn toàn ngẫu nhiên vẫn có thể thua.

## Đề xuất ban đầu cho các màn hướng dẫn

Xem [phiên bản đã áp dụng và kiểm tra](HuongDan-11-20.md) để đối chiếu các điều chỉnh sau mô phỏng.

### Bàn hướng dẫn

| Màn | Hiện tại | Phương án thử |
|---|---|---|
| 1–2 | 4×4 | Giữ để làm mốc so sánh |
| 3, 6, 11 | 5×5, trống 19, 23, 21 ô | Dùng 4×4, đặt ví dụ chính gần tâm. Màn 6 chừa ô cho Tép sinh lá. Màn 11 có hai cụm, chỉ trỏ tay ở cụm đầu. |
| 8 | 5×5, trống 7 ô | Giữ 5×5 để thấy vùng Bích dọn 3×3. Đổi các lá mồi cho lần kích hoạt thứ hai và thứ ba. |
| 13 | 5×5, trống 22 ô | Thử 4×5, giữ hai khoảng trống đặt được khối ngang và dọc. Cho xoay một lần có hướng dẫn rồi tự đặt một khối. |
| 16, 21, 26, 31, 41 | 5×5 | Giữ kích thước nếu cần không gian xử lý vật cản. Chỉ đặt một cụm cần chú ý, tạm giảm tỷ lệ khối đôi ở các lượt đầu. |

Khi thu nhỏ bàn hướng dẫn, chỉ giảm số hàng và cột. Giữ cách hiển thị gốc của BoardView để ô vuông tự vừa khung theo kích thước lưới thực tế.

Màn 8 hiện cho 5♠ liên tiếp từ lượt 7 đến 19, màn 12 cho 7♥ từ lượt 9 đến 17. Thử cho một ví dụ có chỉ dẫn, một tình huống lặp lại khác vị trí rồi một lựa chọn giữa hai nước hợp lệ. Xen lá có thể dùng ở cụm phụ, tránh chèn lá vô dụng chỉ để kéo dài. Giữ lá cứu ở cuối và đo lại tỷ lệ thắng, số lượt, lỗi hết chỗ.

### Lịch đề xuất

| Màn | Vai trò |
|---|---|
| 11–12 | Mở Cơ ở 11, tự ghép Cơ ở 12. Bỏ yêu cầu Đổi lá ở 12 khi chuyển lịch. |
| 13–15 | Học xoay Khối đôi ở 13, tự đặt ở 14, phối hợp Cơ và Khối đôi ở 15. Dời mục tiêu Át đầu tiên sang 20. |
| 16–20 | Đá ở 16, tự phá ở 17, Búa ở 18, áp dụng ở 19. Màn 20 dùng mục tiêu Át với Đá đã học, chuyển Đá hai lớp sang màn luyện sau đó. |
| 21–25 | Lá úp ở 21, luyện ở 22, Đổi lá ở 23, tự lựa chọn ở 24, tổng hợp ở 25. |
| 26–30 | Băng ở 26, luyện ở 27, Joker ở 28, phối hợp ở 29, tổng hợp ở 30. |
| 31–35 | Ô ấn ở 31, luyện ở 32, bàn khuyết ở 33, ứng dụng ở 34–35. |
| 36–40 | Ôn và phối hợp, không thêm cơ chế bắt buộc. Có thể dạy Đá hai lớp ở 36 nếu cần tách khỏi màn 20. |
| 41–50 | Bom ở 41, luyện riêng ở 42, phối hợp từ 43 và giữ màn nghỉ 46. |

Khi chuyển Đổi lá từ 12 sang 23 và Joker từ 23 sang 28, cần cập nhật đồng thời ShopCatalog, danh sách booster trong JSON, gợi ý Đổi lá, quà mở khóa và kiểm thử. Kiểm tra lại khả năng vượt màn 12–27 khi công cụ được mở muộn hơn. Giữ quyền đã mở của người chơi cũ.

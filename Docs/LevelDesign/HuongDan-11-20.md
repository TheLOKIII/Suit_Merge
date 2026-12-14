# Suit Merge · Bản chỉnh màn hướng dẫn và màn 11–20

## Nội dung đã áp dụng

- Màn 3, 6, 11, 16, 41 dùng bàn 4×4. Màn 13, 21, 31 dùng 4 hàng × 5 cột. Ô vuông tự vừa khung theo số hàng và cột thực tế, giữ lề và khoảng cách gốc. Màn 8 vẫn cần vùng dọn Bích 3×3 giữa các lá xung quanh. Màn 26 giữ 5×5 vì thử thu nhỏ làm tăng số ván kẹt khi gỡ Băng.
- Màn 3 và 6 có thêm lựa chọn ghép phụ. Màn 8 xen 4, 5 và 6 thay cho chuỗi 13 lá 5♠. Màn 11 dạy tạo 8♥, màn 12 tự tìm cách ghép 6♥ thành 9 và nối lên 10. Bỏ hướng dẫn Đổi lá ở màn 12 và chuỗi 9 lá 7♥ liên tiếp.
- Màn 13 giảm từ 36 xuống 24 lá và từ 3.000 xuống 1.500 điểm. Xoay khối đầu tiên rồi tự xử lý khối sau. Màn 14 yêu cầu tạo Q và đạt 1.250 điểm. Màn 15 kết hợp Khối đôi và Cơ, tạo Q và đạt 2.500 điểm.
- Màn 16 chỉ cách phá Đá cạnh ô ghép. Màn 17 tự phá 4 trong 6 viên. Màn 18 học Búa, màn 19 phá 5 trong 8 viên và đạt 2.900 điểm. Màn 20 là mục tiêu Át đầu tiên với một hàng Đá một lớp.
- Màn 21 hướng dẫn lật bài. Màn 23 dạy Đổi lá, màn 28 mở Joker. Màn 30 dùng Đá một lớp. Màn 31 luyện Ô ấn, màn 36 giới thiệu Đá hai lớp và màn 37 cho luyện lại. Màn 41 cho người chơi gỡ quả bom thứ hai sau bước mẫu.
- Lịch booster mới cho tiến trình mới là Hoàn tác 4, Búa 18, Đổi lá 23, Joker 28. File lưu cũ đã nhận Đổi lá hoặc Joker giữ quyền dùng theo mốc cũ. Chơi lại màn 23 sau khi đã nhận quà không ép đổi lần nữa. Không xóa tiến độ hay nhật ký cũ.

## Kết quả mô phỏng

Mỗi màn trong bảng có 300 ván cho từng chiến thuật, cùng bộ bài của màn, seed bot 1–300, không hồi sinh. Bot ưu tiên điểm tối đa trước mắt, sau đó xét lá kề cùng hạng. Bot hỗn hợp có 25% xác suất chọn nước hợp lệ ngẫu nhiên ở mỗi lượt và ưu tiên điểm ở các lượt khác. Bot ngẫu nhiên chọn trong các nước hợp lệ. Các bot tuân thủ ô chỉ dẫn, xoay khối khi cần và dùng Đổi ở bước hướng dẫn. Cột lượt là trung bình của bot hỗn hợp.

| Màn | Lượt TB | Thắng hỗn hợp | Thắng ưu tiên điểm | Thắng ngẫu nhiên |
|---:|---:|---:|---:|---:|
| 1 | 6,4 | 300/300 | 100,0% | 100,0% |
| 2 | 7,7 | 300/300 | 100,0% | 100,0% |
| 3 | 7,4 | 300/300 | 100,0% | 94,7% |
| 4 | 12,1 | 300/300 | 100,0% | 100,0% |
| 5 | 14,8 | 300/300 | 100,0% | 90,7% |
| 6 | 8,1 | 300/300 | 100,0% | 100,0% |
| 7 | 13,0 | 300/300 | 100,0% | 100,0% |
| 8 | 10,9 | 300/300 | 100,0% | 84,7% |
| 9 | 13,3 | 300/300 | 100,0% | 72,3% |
| 10 | 17,9 | 300/300 | 100,0% | 66,0% |
| 11 | 7,3 | 300/300 | 100,0% | 93,0% |
| 12 | 10,9 | 298/300 | 100,0% | 83,3% |
| 13 | 11,9 | 296/300 | 100,0% | 33,0% |
| 14 | 15,9 | 296/300 | 100,0% | 18,0% |
| 15 | 19,8 | 285/300 | 100,0% | 4,0% |
| 16 | 11,2 | 296/300 | 100,0% | 57,7% |
| 17 | 17,6 | 291/300 | 99,7% | 13,7% |
| 18 | 10,3 | 299/300 | 100,0% | 38,3% |
| 19 | 23,1 | 296/300 | 100,0% | 5,0% |
| 20 | 24,0 | 299/300 | 100,0% | 20,0% |
| 21 | 16,7 | 278/300 | 98,7% | 40,3% |
| 23 | 22,3 | 292/300 | 100,0% | 3,0% |
| 26 | 11,3 | 277/300 | 98,7% | 18,0% |
| 28 | 25,8 | 277/300 | 100,0% | 0,0% |
| 30 | 29,0 | 79/300 | 56,3% | 0,0% |
| 31 | 12,1 | 291/300 | 98,3% | 26,3% |
| 36 | 23,5 | 299/300 | 100,0% | 2,7% |
| 37 | 23,2 | 218/300 | 81,3% | 10,0% |
| 41 | 6,0 | 296/300 | 100,0% | 71,0% |

## Những điểm cần đối chiếu khi chơi thật

- So sánh màn 13 với mốc cũ 77,39 giây và 21 lượt. Ghi xem người chơi có tự xoay được khối thứ hai hay cần nhắc lại.
- Màn 15 và 20 là hai cao trào. Kiểm tra mức chênh với màn 14 và 19. Màn 19 vẫn có thể dài nếu người chơi tập trung ghi điểm mà bỏ qua Đá.
- Màn 30 và 37 cần theo dõi riêng vì tỷ lệ thắng hỗn hợp thấp hơn các màn học. Không dùng tỷ lệ thắng mô phỏng để kết luận về thời gian, cảm giác chơi hay khả năng học của người thật.
- Khi ghi báo cáo, lưu nhật ký phiên mới riêng với phiên trước. Các file Word và PDF cũ chưa phản ánh bản này.

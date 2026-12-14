# Suit Merge · Phiên chơi 20 màn và kết quả sửa bàn ngày 13/12/2026

## Dữ liệu người chơi trước khi sửa

Phiên bắt đầu lúc 17 giờ 40 phút 07 giây. Đã đối chiếu [nhật ký từng ván](../../PlaytestReports/20261213_174019_795_b26eab/TungVan.csv) và [tổng hợp](../../PlaytestReports/20261213_174019_795_b26eab/TongHop.csv) trên máy. Hai phiên dừng sớm ở màn 1 không được gộp vào phiên này. Mọi màn đều thắng ở ván đầu, không chơi lại, không hồi sinh. Cột chênh lệch bằng thời gian phiên này trừ [phiên trước](../../PlaytestReports/20261213_170007_534_d8000f/TungVan.csv). Dấu gạch ngang là chưa có dữ liệu so sánh.

| Màn | Giây | Lượt | Điểm | Giây/lượt | Giây phiên trước | Chênh lệch (giây) |
|---:|---:|---:|---:|---:|---:|---:|
| 1 | 11,10 | 6 | 330 | 1,85 | 14,08 | -2,98 |
| 2 | 13,05 | 8 | 540 | 1,63 | 12,41 | +0,64 |
| 3 | 12,27 | 7 | 1.110 | 1,75 | 12,68 | -0,41 |
| 4 | 22,20 | 12 | 915 | 1,85 | 24,60 | -2,40 |
| 5 | 23,32 | 11 | 1.950 | 2,12 | 34,92 | -11,60 |
| 6 | 13,58 | 7 | 780 | 1,94 | 20,72 | -7,14 |
| 7 | 20,91 | 12 | 1.310 | 1,74 | 23,67 | -2,76 |
| 8 | 21,32 | 10 | 1.270 | 2,13 | 22,55 | -1,23 |
| 9 | 22,35 | 12 | 2.960 | 1,86 | 14,72 | +7,63 |
| 10 | 32,53 | 17 | 6.570 | 1,91 | 31,78 | +0,75 |
| 11 | 10,08 | 6 | 480 | 1,68 | 18,49 | -8,41 |
| 12 | 18,72 | 8 | 1.515 | 2,34 | 24,49 | -5,77 |
| 13 | 80,13 | 12 | 1.655 | 6,68 | 77,39 | +2,74 |
| 14 | 35,33 | 16 | 2.040 | 2,21 | — | — |
| 15 | 32,40 | 17 | 2.550 | 1,91 | — | — |
| 16 | 13,05 | 8 | 630 | 1,63 | — | — |
| 17 | 23,57 | 12 | 970 | 1,96 | — | — |
| 18 | 14,70 | 5 | 1.590 | 2,94 | — | — |
| 19 | 58,53 | 26 | 4.000 | 2,25 | — | — |
| 20 | 49,17 | 22 | 103.180 | 2,23 | — | — |

| Nhóm | Tổng giây | Giây TB/màn | Lượt | Điểm |
|---|---:|---:|---:|---:|
| 1–10 | 192,63 | 19,26 | 102 | 17.735 |
| 11–20 | 335,68 | 33,57 | 132 | 118.610 |
| 1–20 | 528,31 | 26,42 | 234 | 136.345 |

- Bảng trên giữ nguyên số liệu gốc. Tổng 528,31 giây và hai dòng trung bình có màn 13 bao gồm thời gian chụp ảnh. Khi loại riêng thời gian màn 13, 19 màn còn lại có tổng 448,18 giây, trung bình 23,59 giây/màn, trung vị 21,32 giây. Nhóm 11–20 còn 9 mẫu thời gian, trung bình 28,39 giây. Chưa có trung bình hợp lệ cho đủ 20 màn.
- Màn 8 → 9 → 10 tăng từ 10 lên 12 rồi 17 lượt. Màn 10 dài hơn màn 5 khoảng 9,21 giây. Trong phiên này, hai mốc đều phù hợp với nhịp tăng đã đặt ra.
- Người chơi xác nhận đã dừng để chụp ảnh lỗi bàn ở màn 13. Giữ kết quả thắng, 12 lượt và 1.655 điểm. Loại số đo 80,13 giây khỏi phân tích nhịp độ, chờ đo lại trên bàn 4×4.
- Màn 19 dài hơn màn 20 khoảng 9,36 giây. Khi chơi lại cần kiểm tra thời gian tìm cách phá viên Đá cuối. Không suy ra số vật cản còn lại lúc thắng từ nhật ký cũ vì tệp chưa ghi chỉ số này.

## Các thay đổi sau phiên chơi

Bộ 50 màn có 8 bàn 4×4, 41 bàn 5×5 và 1 bàn 6×6. Màn 13 chuyển từ 4×5 sang 4×4, chuyển hai ô gợi ý sang hàng 3, cột 2 và 3, đếm từ 1. Màn 21, 30, 31, 39, 45 và 49 chuyển sang 5×5. Màn 50 vốn là hình vuông 6×6 nên giữ nguyên. Không đổi khung, tỷ lệ ô hay cách vẽ bàn. Hai màn 51 và 52 có sẵn cũng dùng bàn vuông, không chỉnh dữ liệu.

Mỗi mục tiêu phá hoặc lật phải xử lý toàn bộ loại vật cản được nêu. Đá nhiều lớp được tính theo viên. Mục tiêu kích hoạt Ô ấn dùng số lần kích hoạt. Các loại phụ không có mục tiêu dọn không bắt buộc phải biến mất.

| Màn | Loại | Trước (yêu cầu/có trên bàn) | Sau (yêu cầu/có trên bàn) |
|---:|---|---:|---:|
| 16 | Đá | 3/4 | 3/3 |
| 17 | Đá | 4/6 | 4/4 |
| 19 | Đá | 5/8 | 5/5 |
| 21 | Lá úp | 4/5 | 4/4 |
| 24 | Lá úp | 6/8 | 6/6 |
| 25 | Đá | 5/6 | 5/5 |
| 29 | Băng | 6/8 | 6/6 |
| 35 | Đá | 7/8 | 6/6 |
| 37 | Băng | 6/8 | 6/6 |
| 48 | Băng | 6/12 | 6/6 |

Cả 15 màn có mục tiêu dọn vật cản trong 50 màn đã khớp số lượng. Trình sửa màn cảnh báo khi bàn chữ nhật hoặc có nhiều vật cản hơn mục tiêu cùng loại. Kiểm thử tự động kiểm tra kích thước bàn và số vật cản của từng mục tiêu.

## Mô phỏng sau khi sửa

300 ván cho mỗi chiến thuật ở mỗi màn được chỉnh, seed 1–300, không hồi sinh. Bot ưu tiên điểm chọn nước ghi điểm tốt nhất trước mắt. Bot hỗn hợp có 25% xác suất chọn nước hợp lệ ngẫu nhiên mỗi lượt. Cả hai tuân theo ô hướng dẫn. Các số liệu dưới đây dùng để kiểm tra khả năng hoàn thành, không phải thời gian hoặc tỷ lệ thắng của người chơi thật.

| Màn | Thắng ưu tiên điểm | Thắng hỗn hợp | Lượt TB hỗn hợp |
|---:|---:|---:|---:|
| 13 | 100,0% | 293/300 | 11,8 |
| 16 | 99,0% | 292/300 | 10,7 |
| 17 | 100,0% | 291/300 | 16,8 |
| 19 | 99,0% | 287/300 | 24,6 |
| 21 | 94,7% | 278/300 | 15,2 |
| 24 | 66,7% | 139/300 | 30,8 |
| 25 | 61,0% | 82/300 | 33,5 |
| 29 | 69,0% | 148/300 | 32,5 |
| 30 | 57,3% | 103/300 | 24,8 |
| 31 | 98,7% | 295/300 | 11,3 |
| 35 | 44,7% | 53/300 | 27,8 |
| 37 | 90,3% | 229/300 | 25,7 |
| 39 | 59,7% | 60/300 | 23,4 |
| 45 | 51,7% | 49/300 | 21,2 |
| 48 | 81,7% | 202/300 | 30,6 |
| 49 | 46,7% | 83/300 | 18,2 |

Cần theo dõi màn 35 và 45 khi chơi thật vì tỷ lệ thắng của bot hỗn hợp dưới 20%. Chưa xác minh giao diện trực tiếp trong Play Mode.

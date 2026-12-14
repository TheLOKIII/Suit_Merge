# Suit Merge · Báo cáo chơi thử sau khi cân bằng 6 màn

**Ngày 14/12/2026 · Unity Editor · 1 người chơi · 7 ván · Màn 15, 20, 24, 25, 29 và 30**

Người chơi vượt qua **5/6 màn**, trong đó 4 màn hoàn thành ngay lần đầu. Màn 25 đã dài hơn màn 24 theo đúng nhịp dự kiến. Hai màn cần kiểm tra trước khi chốt là **15 và 29**. Người chơi hết bài trong cả hai lần thử màn 15 và vẫn thua ở màn 29 sau khi hồi sinh.

## 1. Kết quả phiên chơi

| Chỉ số | Kết quả |
|---|---:|
| Tổng thời gian chơi | 7 phút 03,75 giây |
| Thời gian trung bình mỗi ván | 60,54 giây |
| Tổng số lượt đánh | 163 |
| Thắng ngay lần đầu | 4/6 màn (66,7%) |
| Tổng số ván thắng | 5/7 ván (71,4%) |
| Ván thua / dở dang | 2 / 0 |
| Hồi sinh | 2 lần, 1 ván sau đó thắng |
| Lý do thua cuối ván | Hết bài ở cả 2 ván |
| Thua do đầy bàn, kẹt khối đôi hoặc bom nổ | 0 |

Thời gian tính theo bộ đếm chơi thực tế của Unity. Màn 15 có hai ván riêng, tổng cộng 103,23 giây. Nhật ký ghi 0 lần bấm nút chơi lại. Hồi sinh tiếp tục cùng ván.

## 2. Nhật ký từng ván

| Màn | Ván | Giây chơi | Lượt | Điểm | Hồi sinh | Kết quả |
|---:|---:|---:|---:|---:|---:|---|
| 15 | 1 | 47,31 | 18 | 2.535 | 0 | Thua do hết bài |
| 15 | 2 | 55,92 | 21 | 3.885 | 1 | Hết bài, hồi sinh rồi thắng |
| 20 | 1 | 44,75 | 18 | 102.900 | 0 | Thắng |
| 24 | 1 | 67,76 | 26 | 5.300 | 0 | Thắng |
| 25 | 1 | 79,63 | 29 | 3.455 | 0 | Thắng |
| 29 | 1 | 79,93 | 36 | 5.750 | 1 | Hồi sinh rồi lại hết bài, thua |
| 30 | 1 | 48,45 | 15 | 202.040 | 0 | Thắng |

## 3. So sánh trước và sau khi chỉnh bộ bài

Mỗi dòng đối chiếu ván gần nhất ngày 13/12 với ván đầu tiên ngày 14/12. Cả sáu ván cũ đều thắng. Ở màn 15 và 29, thời gian mới là thời gian đến khi thua, nên không dùng để tính mức tăng thời gian hoàn thành màn.

| Màn | Số lá cũ → mới | Giây cũ | Giây mới | Thay đổi | Lượt cũ → mới | Kết quả mới |
|---:|---:|---:|---:|---:|---:|---|
| 15 | 28 → 20 | 38,49 | 47,31 | +22,9% | 19 → 18 | Thua |
| 20 | 32 → 32 | 42,00 | 44,75 | +6,5% | 22 → 18 | Thắng |
| 24 | 40 → 32 | 35,23 | 67,76 | +92,3% | 16 → 26 | Thắng |
| 25 | 40 → 36 | 28,39 | 79,63 | +180,5% | 14 → 29 | Thắng |
| 29 | 39 → 31 | 45,78 | 79,93 | +74,6% | 23 → 36 | Thua |
| 30 | 38 → 28 | 58,99 | 48,45 | -17,9% | 27 → 15 | Thắng |

**Cụm 24–25.** Trước khi chỉnh, màn 25 ngắn hơn màn 24 khoảng 6,84 giây. Sau chỉnh, màn 25 dài hơn 11,87 giây và cần thêm 3 lượt. Nhịp tăng đã thể hiện trong phiên này.

**Cụm 29–30.** Màn 29 kéo dài 36 lượt kể cả hồi sinh. Màn 30 hoàn thành sau 15 lượt. Cần chơi lại để kiểm tra liệu màn 29 có thường xuyên gây áp lực lớn hơn màn 30 hay không.

## 4. Đối chiếu với mô phỏng

Kết quả dưới đây dùng bot Greedy, 300 ván mỗi màn với seed của dự án. Hai cột tỉ lệ thắng thuộc về bot. Mẫu một người chơi chưa đủ để ước tính tỉ lệ thắng của người chơi nói chung.

| Màn | Vai trò | Bot thắng trước hồi sinh | Bot thắng tính cả hồi sinh | Lượt TB của bot | Lượt người chơi ở ván đầu |
|---:|---|---:|---:|---:|---:|
| 15 | Peak | 80% | 100% | 17,3 | 18 |
| 20 | Peak | 46% | 59% | 25,6 | 18 |
| 24 | Buildup | 62% | 99% | 24,4 | 26 |
| 25 | Peak | 49% | 79% | 34,1 | 29 |
| 29 | Buildup | 64% | 64% | 23,9 | 36 |
| 30 | Peak | 40% | 60% | 23,0 | 15 |

Màn 29 đáng ưu tiên vì hồi sinh không làm tăng tỉ lệ thắng hiển thị của bot và người chơi cũng thua sau hồi sinh. Nhật ký chỉ xác nhận hết bài. Chưa xác định người chơi thiếu K, còn Băng hay thiếu cả hai mục tiêu.

## 5. Đề xuất cho vòng thử tiếp theo

Các thay đổi dưới đây là phương án thử nghiệm, chưa áp dụng vào dự án.

| Ưu tiên | Màn | Việc cần kiểm chứng |
|---|---:|---|
| Cao | 29 | Ghi số Băng còn lại và tiến độ tạo K khi hết bài. So sánh bộ 31 lá với 35 lá, theo dõi khả năng thắng sau hồi sinh. |
| Cao | 15 | So sánh 20 và 22 lá. Kiểm tra người chơi có thể thắng sát cuối mà không cần hồi sinh hay không. |
| Theo dõi | 30 | Giữ cấu hình hiện tại, chơi lại để xem đường tạo hai Át trong 15 lượt có dễ lặp lại không. |
| Theo dõi | 24–25 | Chơi liền hai màn, ghi nhận màn 24 có gây mệt trước cao trào và màn 25 có đòi hỏi lựa chọn đáng cân nhắc không. |
| Giữ | 20 | Giữ nguyên bộ bài. Theo dõi thêm kết quả của người chơi mới. |

Khi so sánh hai cấu hình, giữ nguyên bàn, mục tiêu và seed. Ghi riêng kết quả trước và sau hồi sinh. Hỏi người chơi ở lượt nào họ bắt đầu lo hết bài để đối chiếu cảm giác áp lực với số lượt thực tế.

## 6. Nguồn dữ liệu

- Phiên 14/12 — [Từng ván](../../PlaytestReports/20261214_195537_673_15762f/TungVan.csv) · [Tổng hợp](../../PlaytestReports/20261214_195537_673_15762f/TongHop.csv)
- Đối chứng 13/12 — [Màn 15](../../PlaytestReports/20261213_211159_900_38c208/TungVan.csv) · [Màn 20](../../PlaytestReports/20261213_211833_983_9852a5/TungVan.csv) · [Màn 24, 25, 29, 30](../../PlaytestReports/20261213_225128_683_fe52d4/TungVan.csv)
- [Hướng dẫn cân nhịp khó L1–30](../../Assets/_Game/Docs/_HUONG_DAN_CAN_NHIP_KHO_L1-30.md) · [Quy ước đo thời gian](Playtest.md)

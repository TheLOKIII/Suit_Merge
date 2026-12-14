# Suit Merge · Hồ sơ thiết kế 50 màn

## Cập nhật màn 14–16 sau phiên chơi lại 13–20

Ở [phiên chơi lại](../../PlaytestReports/20261213_180706_128_519f30/TungVan.csv), màn 14 dài hơn màn 15 lần thứ hai liên tiếp. Màn 16 kết thúc sau 4 lượt, trong đó nước mẫu đã phá hai viên Đá. Bản mới giữ nguyên kích thước bàn, phần thưởng và điều kiện thắng của cả ba màn.

| Màn | Người chơi trước chỉnh | Thay đổi | Lượt TB mô phỏng trước → sau | Thắng sau chỉnh |
|---|---:|---|---:|---:|
| 14 | 38,38 giây · 17 lượt | Bỏ các lá 6 đầu ván, đưa Khối đôi thứ hai và nhóm lá J đến sớm hơn | 15,9 → 12,8 | 300/300 |
| 15 | 35,05 giây · 16 lượt | Hai cụm 8♥ có thể tạo hai lá J. Giữ tâm trống để nối 10♦ → J → Q ở lượt 17 | 19,8 → 18,7 | 297/300 |
| 16 | 8,05 giây · 4 lượt | Nước mẫu phá một viên. Hai viên còn lại ở hai bên, người chơi tự chọn ô để phá từng viên | 10,7 → 9,4 | 296/300 |

Mỗi bản dùng 300 ván bot hỗn hợp mỗi màn, seed 1–300. Bot có 25% xác suất chọn nước hợp lệ ngẫu nhiên mỗi lượt, còn lại ưu tiên điểm, không hồi sinh. Số ván có ít nhất một chuỗi ghép liên tiếp ở màn 15 tăng từ 127 lên 182. Kiểm thử riêng xác nhận đường thắng bằng chuỗi ở tâm và đường phá Đá ở các lượt 1, 2, 7. Khi chơi lại, đo thời gian mới cho cả ba màn và kiểm tra xem người chơi có tự thực hiện được hai lần phá Đá sau hướng dẫn hay không.

Xem thêm [phiên chơi 20 màn và cập nhật bàn vuông, mục tiêu vật cản](Playtest-20-BanVuong.md) và [bản chỉnh hướng dẫn trước đó](HuongDan-11-20.md).

## Cập nhật sau phiên 17 giờ ngày 13/12/2026

Đã thay màn 9 và 10 trong Unity. Xem [kết quả kiểm tra, phân tích bàn hướng dẫn và lịch mở cơ chế đề xuất](NhipDo-09-50.md). Thông số màn 9 và 10 trong các bảng dưới đây thuộc phiên bản trước.

## Bản chơi ngày 13/12/2026 · Màn 1–12

Bản chỉnh sau phiên chơi 10 màn đầu. Bảng này thay thế thông số màn 1–12 trong phần lịch sử và các bản in cũ. Chưa đo lại thời gian chơi của người sau chỉnh sửa.

| Màn | Ý đồ và thay đổi | Lượt TB ưu tiên điểm | Thắng khi đặt ngẫu nhiên 25% số lượt | Thắng khi đặt hoàn toàn ngẫu nhiên |
|---|---|---:|---:|---:|
| 1 | Giữ bài tập ghép cùng hạng | 6,0 | 500/500 | 100% |
| 2 | Chỉ rõ chuỗi 2 → 3 → 4, tự tạo 5 | 7,1 | 500/500 | 100% |
| 3 | Giữ phần học Rô | 6,0 | 500/500 | 100% |
| 4 | Giữ bài tập tạo hai lá 6 | 11,1 | 500/500 | 100% |
| 5 | Cao trào nhỏ, chọn ghép ngay hoặc chờ 4♦ để nối hai lần nhân điểm, đích 1.950 | 13,1 | 500/500 | 92,6% |
| 6 | Hướng dẫn hai bước tạo lá phụ bằng Tép rồi dùng cả hai lá 6 | 7,0 | 500/500 | 100% |
| 7 | Tự tạo hai lá 8, không khóa ô | 12,0 | 500/500 | 100% |
| 8 | Dọn vùng quanh Bích, kích hoạt ba lần | 10,3 | 500/500 | 99% |
| 9 | Chọn mở bằng Bích hoặc Tép, tạo 9 và đạt 2.350 điểm | 10,3 | 500/500 | 91,2% |
| 10 | Màn Khó, tạo 9 và đạt 3.300 điểm trong 24 lá, không mở cơ chế mới | 16,3 | 500/500 | 76,4% |
| 11 | Giảm áp lực, học 5♥ × 3 → 8♥ rồi tự tạo lá 8 thứ hai | 6,1 | 500/500 | 94,2% |
| 12 | Dùng Đổi lá để nối 6♥ → 9 → 10 rồi tự ghép 7♥ | 9,3 | 500/500 | 99,8% |

Mỗi màn chạy 500 ván cho mỗi chiến thuật, seed 1–500, theo ô hướng dẫn, không hồi sinh. Bot ưu tiên điểm thắng 500/500 ở từng màn. Bot hỗn hợp chọn ngẫu nhiên với xác suất 25% mỗi lượt, còn lại ưu tiên điểm. Trong nhóm này, 483/500 ván màn 5 và 434/500 ván màn 10 có ít nhất một lượt ghép liên tiếp. Lệnh chạy cục bộ là `dotnet run --project Tools/verify/LevelSim -- opening 500`.

**Kiểm tra khi chơi lại.** Ở màn 5, quan sát xem người chơi có nhận ra lợi ích của việc chờ 4♦. Ở màn 10, hỏi lúc nào họ thấy căng nhất và nước đi nào giúp họ gỡ bàn. Ở màn 11, xem họ có tự giải thích được vì sao ba lá 5♥ tạo thành 8♥. Tỷ lệ thắng của bot không đo được các cảm nhận này.

## Hồ sơ trước lần chỉnh trên

[Bản in 20 trang, có sơ đồ bàn và biểu đồ](SuitMerge-LevelDesign.pdf) · [Dữ liệu màn](../../Assets/_Game/Data/Levels) · [Kiểm thử đường giải](../../Assets/_Game/Tests/EditMode/LevelDataTests.cs)

## Cách đọc

- Mỗi phiên bản dùng 300 ván Greedy mỗi màn, 15.000 ván mỗi phiên bản. Bộ bài được cố định theo file. Bot thử các vị trí, ưu tiên điểm tức thời, rồi số lá kề cùng hạng, phân giải hòa bằng seed 1–300. Bot tuân thủ ô hướng dẫn và không dùng booster.
- Mốc trước là bản game trước đợt thiết kế cuối kỳ. Cột sau đo thắng trước hồi sinh. Cột có hồi sinh cộng cả số ván cứu được sau tối đa một lần. Số lượt trung bình gồm cả phần chơi tiếp sau hồi sinh. Các lý do thua tính ở lần thua đầu tiên.
- Để đo lại một màn, nạp JSON bằng LevelLoader cùng GameConfig của dự án và gọi `LevelSimulator.Run(level, BotKind.Greedy, 300, config, true)`. Dùng `WinRate`, `WinRateWithRevive`, `AverageTurns` và `FirstLoseReason`. Cùng một seed bộ bài, bot không đại diện cho một nhóm người chơi thực.
- Tham khảo bài 01 trang 3 cho phạm vi cá nhân. Cấu trúc 50 màn và 10 bản chi tiết dựa trên bài 03 trang 16–19 của phần giữa kỳ. Chưa có bảng trọng số riêng cho cuối kỳ trong bộ tài liệu đã đọc.

## Nhật ký cân bằng

| Màn | Thay đổi | Trước | Sau | Lượt TB trước → sau |
|---|---|---:|---:|---:|
| L1 | Lời dẫn cùng hạng và tăng số lá 3 | 100% | 100% | 8.3 → 6 |
| L2 | Thêm cơ hội nối 4 | 100% | 100% | 7.6 → 5 |
| L3 | Ôn Rô, mốc 900 điểm | 99% | 100% | 17.3 → 6 |
| L4 | Thêm lá 5 cho đường tạo 6 | 98,7% | 100% | 20.8 → 11.1 |
| L5 | Cặp 4♦, mở 4♣ rồi 4♦, 1.000 điểm, seed 5059 | 72,3% | 100% | 25 → 7.2 |
| L6 | Thêm lá 6 để tập ghép tiếp | 100% | 100% | 11 → 7 |
| L7 | Cặp 6♣ và 7♦, tám lá đầu không khóa ô | 94,7% | 100% | 17.7 → 8.1 |
| L8 | Thêm cơ hội ghép Bích lần hai | 93,3% | 100% | 13.6 → 6.6 |
| L9 | Hai đường mở đầu, cần 9 và 1.350 điểm | 73,3% | 100% | 23.6 → 8 |
| L10 | Màn Khó, 14 lá, kết thúc bằng 6♥ | 100% | 100% | 8.8 → 11.1 |
| L24 | Lật 6 trong 8 lá úp thay vì 7 | 37% | 67% | 30.8 → 25.6 |
| L25 | Phá 5 trong 6 Đá, giữ bốn lần Bích | 10,7% | 34,3% | 40 → 37.9 |
| L29 | Một Đá giữa bàn, phá 6 trong 8 Băng | 11,3% | 54,7% | 30 → 27.8 |
| L37 | Phá 6 trong 8 Băng | 36% | 83% | 36.8 → 25.4 |
| L42 | Hai Bom tăng từ 10 lên 11 lượt | 59,7% | 94,7% | 34.8 → 34.6 |
| L48 | Phá 6 trong 12 Băng, vẫn cần hai Q | 62,3% | 81% | 29.2 → 20.1 |
| L49 | Thay mốc 15.000 điểm bằng kích 2 trong 3 ấn | 66% | 53% | 25.5 → 31.5 |

## Tiến trình và kết quả theo màn

| Màn | Loại | Mức | Bài toán | Mục tiêu | Lá | Seed | Trước | Sau | Có hồi sinh | Lượt TB mới |
|---|---|---:|---|---|---:|---:|---:|---:|---:|---:|
| L1 | Onboarding | 1 | Ghép theo hạng | Tạo 2 lá ≥ 4 | 12 | 1001 | 100% | 100% | 100% | 6 |
| L2 | Onboarding | 1 | Một nước tạo hai bước ghép | Tạo 1 lá ≥ 5 | 14 | 2001 | 100% | 100% | 100% | 5 |
| L3 | Onboarding | 1 | Rô nhân ba điểm | 900 điểm | 20 | 3001 | 99% | 100% | 100% | 6 |
| L4 | Relief | 1 | Sửa một nước đặt sai | Tạo 2 lá ≥ 6 | 24 | 4001 | 98,7% | 100% | 100% | 11.1 |
| L5 | Buildup | 2 | Ghép ngay hay đợi Rô? | 1000 điểm | 26 | 5059 | 72,3% | 100% | 100% | 7.2 |
| L6 | Onboarding | 1 | Chuồn sinh thêm lá | Tạo 2 lá ≥ 7 | 20 | 6001 | 100% | 100% | 100% | 7 |
| L7 | Relief | 2 | Tự nối hai cụm bài | Tạo 1 lá ≥ 8 | 30 | 7001 | 94,7% | 100% | 100% | 8.1 |
| L8 | Onboarding | 2 | Mở khoảng trống bằng Bích | 2 lần Bích | 20 | 8003 | 93,3% | 100% | 100% | 6.6 |
| L9 | Buildup | 3 | Giữ cụm hay dọn bàn? | Tạo 1 lá ≥ 9 + 1350 điểm | 25 | 9006 | 73,3% | 100% | 100% | 8 |
| L10 | Peak | 4 | Nước cuối với Cơ | Tạo 1 lá ≥ 9 | 14 | Cố định | 100% | 100% | 100% | 11.1 |
| L11 | Peak | 3 | Tự tạo J sau bài học về Cơ | Tạo 1 lá ≥ J | 26 | 26 | 42,3% | 42,3% | 51% | 21.4 |
| L12 | Relief | 2 | Dùng hai cụm 7♥ để luyện tạo 10, giới thiệu Đổi lá | Tạo 2 lá ≥ 10 | 26 | 12032 | 86,7% | 86,7% | 89% | 17.4 |
| L13 | Onboarding | 2 | Xoay khối đôi để giữ một cặp ô trống kề cạnh | 3000 điểm | 36 | 13002 | 100% | 100% | 100% | 19.2 |
| L14 | Buildup | 3 | Chọn hướng đặt đôi để nối J thành Q | Tạo 1 lá ≥ Q | 30 | 14071 | 53,3% | 53,3% | 53,7% | 18.4 |
| L15 | Peak | 4 | Lần đầu biến nhóm K thành Át | 1 Át | 28 | 15011 | 49,3% | 49,3% | 54,7% | 22.4 |
| L16 | Onboarding | 2 | Phân biệt ô neo sát Đá với lá bị hút vào nhóm | Xử lý 3 Đá | 32 | 16003 | 99% | 99% | 99,7% | 14.3 |
| L17 | Relief | 2 | Tự chọn 5 trong 6 Đá để phá | Xử lý 5 Đá | 37 | 17012 | 86,3% | 86,3% | 91% | 20.9 |
| L18 | Relief | 2 | Mở lối giữa Đá để tạo hai J | Tạo 2 lá ≥ J | 30 | 18036 | 91,3% | 91,3% | 92% | 12 |
| L19 | Buildup | 3 | Chọn bước vừa phá Đá vừa tạo điểm | Xử lý 7 Đá + 4500 điểm | 44 | 19010 | 62,3% | 62,3% | 83,3% | 35.9 |
| L20 | Peak | 4 | Đánh đổi giữa mở không gian và tạo Át | 1 Át | 32 | 20011 | 39% | 39% | 43,7% | 24.4 |
| L21 | Onboarding | 2 | Lật bài bằng cách đặt neo sát lá úp | Xử lý 4 lá úp | 34 | 21002 | 90% | 90% | 94,3% | 18.1 |
| L22 | Relief | 2 | Lập kế hoạch lại sau khi biết hạng lá vừa lật | Tạo 2 lá ≥ 10 | 30 | 22015 | 86,7% | 86,7% | 91,3% | 11 |
| L23 | Relief | 3 | Dùng hai cặp Rô để hồi nhịp | 4500 điểm | 38 | 23003 | 87% | 87% | 98,7% | 29.5 |
| L24 | Buildup | 3 | Tạo K trong khi tự chọn lá úp có thể bỏ qua | Tạo 1 lá ≥ K + Xử lý 6 lá úp | 40 | 24006 | 37% | 67% | 74,7% | 25.6 |
| L25 | Peak | 4 | Chọn tâm nổ Bích để phá nhiều Đá mỗi lần | 4 lần Bích + Xử lý 5 Đá | 40 | 25013 | 10,7% | 34,3% | 66,7% | 37.9 |
| L26 | Onboarding | 2 | Quan sát Băng tan trước khi dùng lá bên dưới | Xử lý 5 Băng | 26 | 26003 | 98,7% | 98,7% | 99% | 8.4 |
| L27 | Relief | 3 | Tận dụng J sau khi phá Băng để tạo Q | Tạo 2 lá ≥ Q | 32 | 27005 | 85,7% | 85,7% | 91% | 19.5 |
| L28 | Relief | 3 | Tìm đường ghi điểm bằng Rô quanh lá đóng băng | 4500 điểm | 40 | 28008 | 92,3% | 92,3% | 99,7% | 28.2 |
| L29 | Buildup | 3 | Bảo toàn chỗ đặt khối đôi trong lúc mở đường tới K | Xử lý 6 Băng + Tạo 1 lá ≥ K | 39 | 29008 | 11,3% | 54,7% | 62,3% | 27.8 |
| L30 | Peak | 5 | Giải phóng các K ở hai phía để tạo hai Át | 2 Át | 38 | 30010 | 40,7% | 40,7% | 92,3% | 28.1 |
| L31 | Onboarding | 2 | So sánh neo trên và ngoài Ô ấn khi ghép lẫn chất | 3 lần dùng ấn | 30 | 31004 | 96,3% | 96,3% | 97,3% | 14.4 |
| L32 | Relief | 3 | Chọn lúc tiêu ấn Rô cho điểm cao | 5500 điểm | 40 | 32009 | 81,3% | 81,3% | 96,7% | 33.1 |
| L33 | Relief | 3 | Tạo hai K trên bàn khuyết góc | Tạo 2 lá ≥ K | 34 | 33011 | 94,7% | 94,7% | 99% | 19.4 |
| L34 | Buildup | 4 | Khai thác ấn Cơ để rút ngắn đường lên K | 1 Át | 38 | 34005 | 65,7% | 65,7% | 67,3% | 29.5 |
| L35 | Peak | 4 | Chia ô neo giữa mục tiêu phá Đá và tạo Át | 1 Át + Xử lý 7 Đá | 43 | 35008 | 33% | 33% | 45,3% | 33.4 |
| L36 | Relief | 3 | Tự xây chuỗi trên bàn trống, đo thời lượng nghỉ | 4000 điểm | 42 | 36004 | 89% | 89% | 99% | 35.3 |
| L37 | Relief | 3 | Mở Băng để tận dụng ấn Bích | Xử lý 6 Băng | 42 | 37006 | 36% | 83% | 86,7% | 25.4 |
| L38 | Relief | 3 | Lật lá rồi khai thác các ấn Rô | 6500 điểm | 44 | 38002 | 93,7% | 93,7% | 97,3% | 33.1 |
| L39 | Buildup | 4 | Chọn thứ tự mở Lá úp và Băng để tạo ba K | Tạo 3 lá ≥ K | 42 | 39001 | 54% | 54% | 80,7% | 34.3 |
| L40 | Peak | 5 | Phân bổ nước ghép giữa hai Át và mười Đá | 2 Át + Xử lý 10 Đá | 44 | 40006 | 26,7% | 26,7% | 36,7% | 36.4 |
| L41 | Onboarding | 3 | Học gỡ hai Bom trước hạn | Xử lý 2 Bom | 32 | 41040 | 100% | 100% | 100% | 4 |
| L42 | Relief | 3 | Giải quyết Bom rồi chuyển sang ghi điểm | 4500 điểm | 42 | 42002 | 59,7% | 94,7% | 100% | 34.6 |
| L43 | Relief | 3 | Lựa chọn thời điểm mở lá úp khi Bom đang đếm | Tạo 2 lá ≥ K | 38 | 43007 | 96,3% | 96,3% | 96,7% | 16 |
| L44 | Buildup | 4 | Xếp thứ tự cứu ba Bom có hạn khác nhau | Xử lý 3 Bom | 42 | 44001 | 54,3% | 54,3% | 99,7% | 10.7 |
| L45 | Peak | 5 | Xử lý hai Bom Q mà vẫn hướng tới hai Át | 2 Át | 46 | 45002 | 39,7% | 39,7% | 53,3% | 37 |
| L46 | Relief | 3 | Tự xây chuỗi ghi điểm trên bàn trống | 5500 điểm | 46 | 46001 | 94,7% | 94,7% | 99,7% | 32.3 |
| L47 | Relief | 3 | Dùng ấn Cơ giữa hai Q, chú ý hạn Bom | 1 Át | 42 | 47001 | 94% | 94% | 100% | 11.1 |
| L48 | Relief | 3 | Tạo hai Q mà không cần dọn sạch Băng | Xử lý 6 Băng + Tạo 2 lá ≥ Q | 47 | 48011 | 62,3% | 81% | 89% | 20.1 |
| L49 | Buildup | 4 | Kích hai ấn giữa lúc gỡ Bom và tạo Át | 2 Át + 2 lần dùng ấn | 48 | 49003 | 66% | 53% | 82,3% | 31.5 |
| L50 | Peak | 5 | Tự lập kế hoạch qua ba mốc Át, dự trữ chỗ đặt đôi | 3 Át | 52 | 50014 | 41,3% | 41,3% | 41,7% | 43.7 |

## Nhịp chơi của mười màn đầu

Đo riêng mỗi màn bằng 1.000 ván Greedy và 1.000 ván chọn ô hợp lệ ngẫu nhiên, không hồi sinh, không booster, tuân thủ ô hướng dẫn. Greedy hoàn thành cả 10.000 ván. Bot ngẫu nhiên thua 2 ván L5 và 5 ván L9. Không có ván thua ở các màn còn lại trong mẫu. Số liệu phản ánh tỉ lệ theo ván, chưa đo tỉ lệ hoàn thành cả hành trình của người mới.

L10 là cao trào về không gian. Sau lượt đầu bắt buộc, 13 ô trống đều kề ít nhất một cặp 6♥. Có 12 lá trung gian trước lá 6♥ cuối. Mỗi lượt trung gian tiêu nhiều nhất một ô. Những lá này không thể tạo 6 khác chất hay kích nổ Bích để phá các cặp 6♥. Nếu chưa thắng ở lượt 11 nhờ 8♦, người chơi có thể dùng 6♥ ở lượt 14. Cả hai đường đều dùng luật ghép chung. Bot ngẫu nhiên thắng sau trung bình 12,5 lượt. Kiểm thử gồm cả trạng thái còn đúng một ô. Cần hỏi người chơi thật về cảm giác căng thẳng ngay trước khi thắng.

## Chi tiết mở đầu

Hàng và cột tính từ 1. Dữ liệu JSON đánh số từ 0. L1–9 thưởng 20 xu mỗi màn. L10 là màn Khó đầu tiên, thưởng 40 × 2 = 80 xu. L4 mở Hoàn tác. Vượt L10 mở Vô tận.

### [L1 · Ghép theo hạng](../../Assets/_Game/Data/Levels/level_001.json)

**Tạo 2 lá ≥ 4** · Đọc hạng trước khi nhìn chất. Hai lần ghép đầu cho thấy lá kết quả xuất hiện đúng tại ô vừa đặt.

- **Điểm tắc** — Người chơi có thể chờ một lá trùng cả hạng lẫn chất. Lời dẫn mới xác nhận nhóm khác chất vẫn hợp lệ.
- **Cách xử lý** — Đặt 2♠ ở H1 C3 rồi 3♥ ở H2 C3. Sau khi có 4♥, người chơi tự tìm đường tạo lá thứ hai.
- **Quan sát** — Sau hai lượt bắt buộc, người chơi có tự tạo nhóm khác chất?

### [L2 · Một nước tạo hai bước ghép](../../Assets/_Game/Data/Levels/level_002.json)

**Tạo 1 lá ≥ 5** · Tổ chức bốn lá xung quanh một ô trống. Cùng một điểm đặt giải quyết liên tiếp hai nhóm.

- **Điểm tắc** — Người chơi thấy hai lá 2 nhưng có thể chưa nhận ra hai lá 3 vuông góc với chúng.
- **Cách xử lý** — Đặt 2♦ ở H2 C2. Lá 3♦ ra đúng giao điểm và tiếp tục thành 4♦. Hai lá 4 ở hàng cuối còn nguyên để hướng tới lá 5.
- **Quan sát** — Người chơi có chỉ đúng vị trí lá 4 và giải thích được vì sao có hai lần ghép?

### [L3 · Rô nhân ba điểm](../../Assets/_Game/Data/Levels/level_003.json)

**900 điểm** · Ba lá 4♦ giúp so sánh điểm cơ bản và phần thưởng đồng chất trên cùng một bước ghép.

- **Điểm tắc** — Dễ hiểu nhầm Rô nhân toàn bộ điểm của ván. Lời dẫn minh họa chính xác phép tính đầu tiên.
- **Cách xử lý** — Đặt 4♦ vào giữa cặp 4♦ ở H3 C3. Lá 5♦ đem về 5 × 3 × 10 × 3 = 450 điểm. Còn 450 điểm để người chơi tự kiếm.
- **Quan sát** — Sau màn này, người chơi có phân biệt được ghép thường và ghép Rô khi xem lá kế tiếp?

### [L4 · Sửa một nước đặt sai](../../Assets/_Game/Data/Levels/level_004.json)

**Tạo 2 lá ≥ 6** · Dùng tình huống sai có thể khôi phục để giới thiệu Hoàn tác. Đây là khoảng nghỉ trước bài kiểm tra điểm.

- **Điểm tắc** — Một lá 4♠ đã nằm xa cặp 4 ở giữa. Việc đặt sẵn giúp người chơi hiểu công dụng của Undo ngay khi mở khóa.
- **Cách xử lý** — Hoàn tác nước ở H1 C1. Đặt lại 4♠ tại H3 C2 theo gợi ý, tạo 5♠ cạnh khoảng trống. Tiếp tục dựng hai nhóm tạo 6.
- **Quan sát** — Người chơi có nhận ra lá nào trở về tay và ghép lại được sau khi hoàn tác?

### [L5 · Ghép ngay hay đợi Rô?](../../Assets/_Game/Data/Levels/level_005.json)

**1000 điểm** · Cho người chơi so sánh hai cách dùng cặp 4♦. Lá đầu là 4♣ và lá kế tiếp là 4♦. Cả hai đều không khóa ô.

- **Điểm tắc** — Đặt 4♣ vào khe sẽ lấy ngay 150 điểm. Nếu nhìn khay kế tiếp, người chơi có thể dành khe này cho lần ghép 450 điểm.
- **Cách xử lý** — Đặt 4♣ ở H1 C1 để không chạm cặp 4♦. Tiếp theo đặt 4♦ ở H2 C3. Sau đó tận dụng lá 5♣ và hai lá 6 ở dưới.
- **Quan sát** — Có bao nhiêu người tự nhìn lá kế tiếp và giữ khe trống? Ghi riêng điểm sau hai lượt.

### [L6 · Chuồn sinh thêm lá](../../Assets/_Game/Data/Levels/level_006.json)

**Tạo 2 lá ≥ 7** · Từ một lần ghép, cho người chơi thấy cả lá kết quả và một lá mới cùng hạng, cùng chất.

- **Điểm tắc** — Hiệu ứng dễ bị hiểu là cộng điểm. Hai lá 6 xuất hiện theo cột giúp quan sát và lập tức sử dụng chúng.
- **Cách xử lý** — Đặt 5♣ ở H2 C4. Một 6♣ xuất hiện tại ô neo và một 6♣ ở H1 C4. Đặt 6♥ ở H3 C4 để tạo 7. Tự tìm lá 7 thứ hai.
- **Quan sát** — Người chơi có chỉ ra lá sinh thêm trước khi đặt 6♥?

### [L7 · Tự nối hai cụm bài](../../Assets/_Game/Data/Levels/level_007.json)

**Tạo 1 lá ≥ 8** · Bỏ chỉ tay sau L6. Đặt hai lá 6♣ cách nhau một ô và một 7♦ phía dưới để người chơi tự tạo cầu nối.

- **Điểm tắc** — Đặt lá đầu vào khe giữa hai lá 6 sẽ làm mất cơ hội nhanh nhất. Giữ trống hai ô dọc giữa bàn là chìa khóa.
- **Cách xử lý** — Để 5♥ ở góc dưới trái. Lượt 2 đặt 6♣ ở H2 C3. Giữ H3 C3 trống để lượt 8 dùng 7♥ nối hai lá 7♣ phía trên với 7♦ phía dưới.
- **Quan sát** — Người chơi có chủ động dùng Chuồn, hay chỉ thắng nhờ các lượt ghép khác? Ghi lượt tạo 8 đầu tiên.

### [L8 · Mở khoảng trống bằng Bích](../../Assets/_Game/Data/Levels/level_008.json)

**2 lần Bích** · Đổi từ bàn thoáng sang bàn đông lá. Lần kích hoạt đầu có chỉ dẫn, lần thứ hai người chơi tự tìm tâm nổ.

- **Điểm tắc** — Tìm đủ ba lá Bích cùng hạng chỉ giải quyết một nửa bài toán. Vị trí neo quyết định vùng được dọn.
- **Cách xử lý** — Đặt 6♠ ở H3 C3 để tạo 7♠ và dọn sáu lá xung quanh. Tận dụng vùng mới mở để tạo thêm một lần nổ Bích.
- **Quan sát** — Lần thứ hai, người chơi có dự đoán đúng các ô sẽ bị dọn trong vùng 3×3?

### [L9 · Giữ cụm hay dọn bàn?](../../Assets/_Game/Data/Levels/level_009.json)

**Tạo 1 lá ≥ 9 + 1350 điểm** · Cùng một ô trung tâm phục vụ hai chiến lược. Khay kế tiếp báo trước 6♣ khi người chơi đang cầm 7♠.

- **Điểm tắc** — Đánh 7♠ ngay giải phóng chỗ nhưng xóa cặp 6♣ và lá 8♦. Để dành tâm cho Chuồn giúp tạo 9 sớm hơn.
- **Cách xử lý** — Đặt 7♠ ở H5 C5, sau đó 6♣ ở H3 C3 để tạo chuỗi ra 8♣. Đặt 8♠ ở H2 C3 để tạo 9. Đã có 1.050 điểm và còn cần 300 điểm.
- **Quan sát** — Trước khi đặt 7♠, người chơi có nhận ra cái giá của vụ nổ? Ghi cách giải và số lần nhìn khay.

### [L10 · Nước cuối với Cơ](../../Assets/_Game/Data/Levels/level_010.json)

**Tạo 1 lá ≥ 9** · Màn Khó đầu tiên. Sau nước 5♥ tạo 8♥ có 13 ô trống. Bộ 14 lá cố định tạo sức ép khi số chỗ và số lá cùng giảm.

- **Điểm tắc** — Giữ một ô có thể nối các lá 8. Nếu dùng hết những ô đó, người chơi vẫn có cơ hội nhờ các cặp 6♥ ở hai phía.
- **Cách xử lý** — Lượt 11 có thể đặt 8♦ ở H3 C2 để tạo 9 nếu khe còn trống. Nếu bỏ lỡ, lá 6♥ cuối cùng đặt vào bất kỳ ô trống nào cũng chạm một cặp 6♥ và tạo ít nhất hạng 9.
- **Quan sát** — Họ có thấy căng khi còn vài ô rồi nhẹ nhõm lúc ghép được? Ghi lượt thắng, số ô trống và cảm nhận sau ván.

## Thư viện tương tác

| Cơ chế | Mở | Bài toán | Tương tác đáng kiểm tra |
|---|---:|---|---|
| Rô | 3 | Trì hoãn ghép để tối ưu điểm | Nhân ba riêng bước đồng chất |
| Chuồn | 6 | Dự đoán vị trí sinh lá | Ưu tiên ô gần nhất, cùng khoảng cách 1 xét trên, phải, dưới, trái |
| Bích | 8 | Chọn tâm 3×3 | Dọn chỗ có thể phá một cụm đang cần giữ |
| Cơ | 10 | Dùng số lá trong nhóm để nhảy hạng | Ba lá 5 thành 8, ba lá 6 thành 9 |
| Khối đôi | 13 | Giữ hai ô trống kề cạnh | Có ô trống chưa bảo đảm đặt được |
| Đá | 16 | Chọn ô ra lá kề cạnh | Neo kề giảm 1 HP, nổ Bích giảm 2 HP, không cộng dồn cùng bước |
| Lá úp | 21 | Lập lại kế hoạch sau khi lật | Neo kề lật lá, Bích xóa trong vùng |
| Băng | 26 | Giải phóng lá đúng thứ tự | Neo kề giảm lớp, Búa giữ lá, Bích xóa cả lá |
| Ô ấn | 31 | Chọn vị trí ghép lẫn chất | Ghép đồng chất ưu tiên hiệu ứng nhóm, giữ ấn |
| Bom | 41 | Ưu tiên hạn xử lý | Ghép nhóm chứa Bom hoặc dọn bằng Bích |

## Số ván thua trước hồi sinh

Bảng ghi số ván thua theo từng lý do trên 300 ván. Các dòng không thay đổi cho phép so sánh với màn bên cạnh.

| Màn | Hết lá | Đầy bàn | Kẹt đôi | Bom nổ |
|---|---:|---:|---:|---:|
| L1 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L2 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L3 | 3 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L4 | 4 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L5 | 83 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L6 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L7 | 16 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L8 | 20 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L9 | 80 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L10 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L11 | 173 → 173 | 0 → 0 | 0 → 0 | 0 → 0 |
| L12 | 40 → 40 | 0 → 0 | 0 → 0 | 0 → 0 |
| L13 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L14 | 140 → 140 | 0 → 0 | 0 → 0 | 0 → 0 |
| L15 | 152 → 152 | 0 → 0 | 0 → 0 | 0 → 0 |
| L16 | 3 → 3 | 0 → 0 | 0 → 0 | 0 → 0 |
| L17 | 41 → 41 | 0 → 0 | 0 → 0 | 0 → 0 |
| L18 | 25 → 25 | 0 → 0 | 1 → 1 | 0 → 0 |
| L19 | 103 → 103 | 5 → 5 | 5 → 5 | 0 → 0 |
| L20 | 167 → 167 | 4 → 4 | 12 → 12 | 0 → 0 |
| L21 | 30 → 30 | 0 → 0 | 0 → 0 | 0 → 0 |
| L22 | 39 → 39 | 1 → 1 | 0 → 0 | 0 → 0 |
| L23 | 39 → 39 | 0 → 0 | 0 → 0 | 0 → 0 |
| L24 | 144 → 56 | 6 → 4 | 39 → 39 | 0 → 0 |
| L25 | 267 → 196 | 1 → 1 | 0 → 0 | 0 → 0 |
| L26 | 4 → 4 | 0 → 0 | 0 → 0 | 0 → 0 |
| L27 | 43 → 43 | 0 → 0 | 0 → 0 | 0 → 0 |
| L28 | 23 → 23 | 0 → 0 | 0 → 0 | 0 → 0 |
| L29 | 90 → 70 | 39 → 13 | 137 → 53 | 0 → 0 |
| L30 | 160 → 160 | 5 → 5 | 13 → 13 | 0 → 0 |
| L31 | 11 → 11 | 0 → 0 | 0 → 0 | 0 → 0 |
| L32 | 54 → 54 | 2 → 2 | 0 → 0 | 0 → 0 |
| L33 | 3 → 3 | 3 → 3 | 10 → 10 | 0 → 0 |
| L34 | 100 → 100 | 2 → 2 | 1 → 1 | 0 → 0 |
| L35 | 95 → 95 | 42 → 42 | 64 → 64 | 0 → 0 |
| L36 | 33 → 33 | 0 → 0 | 0 → 0 | 0 → 0 |
| L37 | 176 → 36 | 4 → 3 | 12 → 12 | 0 → 0 |
| L38 | 12 → 12 | 4 → 4 | 3 → 3 | 0 → 0 |
| L39 | 134 → 134 | 1 → 1 | 3 → 3 | 0 → 0 |
| L40 | 183 → 183 | 17 → 17 | 20 → 20 | 0 → 0 |
| L41 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| L42 | 14 → 16 | 0 → 0 | 0 → 0 | 107 → 0 |
| L43 | 6 → 6 | 5 → 5 | 0 → 0 | 0 → 0 |
| L44 | 0 → 0 | 0 → 0 | 1 → 1 | 136 → 136 |
| L45 | 93 → 93 | 0 → 0 | 0 → 0 | 88 → 88 |
| L46 | 16 → 16 | 0 → 0 | 0 → 0 | 0 → 0 |
| L47 | 0 → 0 | 0 → 0 | 0 → 0 | 18 → 18 |
| L48 | 12 → 0 | 62 → 35 | 39 → 22 | 0 → 0 |
| L49 | 0 → 36 | 0 → 0 | 0 → 0 | 102 → 105 |
| L50 | 176 → 176 | 0 → 0 | 0 → 0 | 0 → 0 |

## Phiếu chơi thử chưa thu dữ liệu

Dùng hồ sơ thử mới. Không gợi ý cách giải. Ghi quyết định đầu tiên rồi hỏi lý do. Với hai phiên bản, đổi thứ tự giữa các nhóm. Theo dõi cả người bỏ dở. Không dùng dữ liệu mô phỏng điền thay.

| Mã người | Màn | Bản | Lần | Lượt | Giây | Thắng hoặc lý do thua | Trợ giúp | Hành vi quan sát | Sửa gì tiếp |
|---|---|---|---:|---:|---:|---|---|---|---|
| | | | | | | | | | |

Tính tỷ lệ thắng lần đầu trên số người bắt đầu màn. Tỷ lệ hoàn thành tính cả những người thắng khi chơi lại. Đo tỷ lệ chuyển màn bằng số người bắt đầu màn kế chia cho số người hoàn thành màn trước trong cùng khoảng quan sát.

# Velvet Night — bản sửa blocker theo giai đoạn

Figma: https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=390-51469
Phạm vi: chỉ trang Suit Merge — Art v4. Đây là bản thiết kế và timeline Figma; chưa thay asset hoặc logic Unity trong lượt sửa này.

## Đá
- Dùng một ảnh StoneBase duy nhất, chia mask thành ba vùng A/B/C.
- HP3: A+B+C; HP2: B+C; HP1: C; HP0: không còn mảnh, ô trống.
- Phần còn lại giữ nguyên texture, vị trí, ánh sáng và mép ngoài; không dùng ba ảnh sinh độc lập.
- Đã ẩn các lá bài thường đặt sai bên dưới đá trong các bàn Velvet R3, kể cả bản review.
- Mảnh vỡ mô phỏng trong timeline: tách, dịch chuyển và mờ dần.

## Băng
- Hai lớp: lá bị lạnh + film băng mỏng dùng chung, bên ngoài có vỏ băng dày.
- 2→1: bỏ vỏ dày và tinh thể góc.
- 1→0: tan film và màu lạnh, trả lại lá bài thường.
- Giữ số/chất rõ, không thay hình dáng lá bài.

## Bom
- Giữ thân bài theo hệ card hiện tại.
- Bỏ dây quanh bài, khung kim loại và mặt nạ chữ L gây mảng vuông.
- Bộ đếm nhỏ nằm trong góc phải trên: vàng ở trạng thái thường, cam đỏ khi còn 3.
- Thân bài và Counter UI là hai lớp riêng; khi chọn Hammer, chỉ thân bài opacity 0.5, số đếm vẫn 1.0.

## Tệp
- Masters: ảnh gốc tạo mới và các trạng thái xuất từ component Figma.
- Previews/review.png: bảng so sánh toàn bộ trạng thái.
- Previews/board.png: bản đặt trực tiếp trên bàn ở trạng thái chọn Hammer.
- Previews/damage-stages.mp4: timeline 2.5 giây, đá mất mảnh và băng tan từng lớp.
- Previews/motion-mid.png, motion-end.png: ảnh kiểm tra timeline.
- state.json: ID nguồn, component và frame review.
- build.js: mã dựng lần đầu, có thao tác xóa/dựng; KHÔNG chạy lại nguyên khối trên file đã chỉnh.

Đã kiểm tra ảnh export và frame giữa/cuối của video. Các theme khác chưa được áp dụng thay đổi blocker này.


# Velvet Night — Home R5
Figma review: https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=408-52071
Demo timeline: node 408:52438. Home gốc: 377:50295.

## Phạm vi và thay đổi
Chỉ trang Suit Merge — Art v4. Home được sửa bố cục; Shop/Collection chỉ được đổi footer và liên kết chuyển scene. Chưa thay Unity.
- Logo giảm từ 360 xuống 240px (2/3 kích thước trước).
- Khu hồ sơ có avatar mặc định, tên minh họa Người chơi / Khách. Đây là thiết kế giao diện, chưa có lưu hoặc đăng nhập người chơi.
- Coin và Settings có bề mặt ngà sáng, chữ tối, vùng bấm rõ. Coin 640 là số minh họa.
- Hero là một ảnh riêng: ba lá 8 nằm đúng phối cảnh trên nỉ, bóng tiếp xúc cùng ánh sáng; không còn card overlay và khay đen. Chất đỏ/đen.
- Hai chế độ cùng hàng: nút màn hiện tại dùng biểu tượng chia bài + play; Vô tận dùng ảnh vòng ∞ và bài quay vòng, không còn dòng kỷ lục.
- Footer thấp 112px, toàn chiều ngang, không khung vòm hoặc nhãn nổi. Shop trái / Home giữa / Collection phải. Tab chọn sáng và nâng nhẹ.
- Liên kết Home–Shop–Collection dùng Smart Animate 0.38s, Ease In And Out; cấu trúc/tên lớp và vị trí footer thống nhất.
- Vô tận nối màn 352:45753; Settings nối 324:40559; Coin nối Shop. Nút Màn 09 nối Gameplay hiện có.
- Bảng review R4 được ẩn và đánh dấu ARCHIVE; cặp review cũ được cập nhật Home mới.

## Media và kiểm tra
Previews/home.png: bản xem Home.
Previews/review.png: Home, Shop, Collection đặt cùng tỷ lệ.
Previews/scene-transition.mp4: demo timeline fade nội dung giữa ba màn, footer cố định. Đây là demo chuyển cảnh dựng bằng lớp native; không phải bản ghi thao tác click prototype hoặc Unity.
Đã kiểm tra Home và các frame Shop/Collection trong video.
Masters/Hero.png và Avatar.png là ảnh dùng hiện tại. Icon Vô tận cuối cùng là Masters/Endless-cutout.png; Endless.png là bản trung gian.
state.json, finish-state.json lưu ID; build.js và finish.js là lịch sử dựng, không chạy lại nguyên khối trên file hiện tại.

Các lớp chữ, hồ sơ/HUD, nút bấm, điều hướng và màn scene vẫn là native Figma; chỉ hero và các icon riêng dùng bitmap.


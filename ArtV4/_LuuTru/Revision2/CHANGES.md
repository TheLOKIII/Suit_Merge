# Revision 2 — Loading, Home, card-surface blockers

[Velvet Night](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=371-48876) · [Thủy Mặc](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=371-49579) · [Midnight Neon](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=371-50308)

- Sửa tại master 39 trạng thái blocker/sigil và các cổng asset cũ để cập nhật các màn, tutorial, motion đang tham chiếu. Có 12 master overlay riêng cho băng/bom. Overlay không bake số hoặc mặt lá.
- Ba cảnh Home mới được tạo bằng imagegen tích hợp, dùng banner cúp hiện có làm tham khảo phong cách. Prompt gốc: `home-prompts.json`. Ảnh được lưu trong `ArtV4/Production/Masters/{Velvet,Ink,Neon}HomeHero.png` và `Assets/_Game/ArtV4/Images`.
- Logo có chất/hạng native trước khi xuất. Hàng J/Q/K Loading nhỏ hơn và chạy sóng. Home có cảnh bàn bài, chương, màn tiếp tục, tiến độ và kỷ lục.
- Đã kiểm tra frame video 0/0,6/1,6 giây, sửa chồng chữ ở phần trăm tải, hướng dẫn dưới bàn và nền đỡ cho booster. Bàn chứa blocker là bàn mẫu, không phải cấu hình màn 09.
- Unity: 154 PNG, 3 theme catalog, scene ArtV4Preview với 3 chế độ xem. Play Mode chạy 9 tổ hợp, 0 lỗi. `preview-validation.json` và `preview-check.log` chứa kết quả. Đây là kiểm tra chức năng dựng preview; chưa kiểm tra đồ họa trên điện thoại.
- Giữ nguyên các scene game hiện có và dữ liệu level. Gameplay blocker/shop/collection vẫn là phần tích hợp tiếp theo. Loading demo có API nhận tiến độ thật, nhưng không thay loader của game hiện có.
- Font trong workspace được so hash với bản trước khi chạy Unity và được giữ nguyên. Không chỉnh trang Figma khác ngoài Suit Merge — Art v4.

Các file JS dựng Figma trong thư mục này là hồ sơ thao tác, không phải script idempotent để chạy lặp vào file đã có. Gói ZIP là phần bổ sung cho dự án Suit Merge hiện tại, không phải game hoàn chỉnh độc lập.

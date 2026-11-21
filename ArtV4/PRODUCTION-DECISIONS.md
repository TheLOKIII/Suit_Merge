# Nguồn luật được người dùng cung cấp — 15/11/2026

## Booster
- Undo L4, tặng 3, giá60: hoàn tác toàn lượt đơn/đôi và hiệu ứng; không undo lượt có bom nổ.
- Swap L12, giá80: đổi nguyên Current Piece với Next, gồm đơn/đôi. Cấm khi Next scripted tutorial hoặc không có Next. Không tính lượt/bom. Cứu khối đôi chỉ khi Next đơn. Animation hai Piece đi cung tròn 350ms.
- Hammer L18, giá120: đá vỡ ngay; băng mất hết, giữ lá; úp lật; ba trường hợp kiểm tra merge theo luật. Lá thường xóa không điểm. Cấm bom/ô trống/ấn trống. Không tính lượt/bom. Cứu khối đôi khi phá tạo được cặp trống.
- Joker L23, giá150: chỉ Current đơn; Current đôi hiển thị opacity40%. Khớp mọi rank, trung tính, không phá nhóm đồng chất; Cơ tính N gồm Joker. Rank/nhóm và suit tie-break còn là giả định.

## Blocker
- Đá L16: HP1–3; HP3 từ L20. Kề merge -1HP; Bích -2; Hammer phá ngay. Vỡ +50×HP ban đầu và goal+1. Mỗi đá có ít nhất một ô trống kề. HP3 hai xích+khóa, HP2 đứt một xích, HP1 nứt lớn lõi cam.
- Lá úp L21: warm H/D, cool C/S, không merge khi úp; merge kề lật và kiểm tra chain; Bích xóa tính rank ẩn; Hammer lật.
- Băng L26:1–2 lớp; kề merge -1; hết lớp kiểm tra merge. Bích xóa lá, Hammer giữ lá và phá hết băng. Băng2 chỉ GĐ4.
- Ô ấn L31: sàn một chất, tiêu hao khi merge lẫn chất có kết quả ở đúng ô. Đồng chất dùng hiệu ứng nhóm và giữ ấn; Chuồn spawn không kích hoạt; Bích không xóa sàn. H/S tối đa2 ở Relief.
- Bom L41: phụ kiện trên lá có rank/suit, đếm6–10, giảm mỗi lượt Piece một/đôi một lần; băng không dừng. Merge hoặc Bích gỡ. 0 nổ biến ô trống kề8 thành đáHP1, không thua ngay; cấm Hammer và Undo lượt nổ. Dây nâu4–10, dây đỏ/pulse≤3.
- Kề4 không chéo; mỗi blocker tối đa một hit kề/merge.

## Shop / Bộ sưu tập
- Velvet Night free mặc định; Thủy Mặc500; Midnight Neon700. Mỗi theme đổi toàn bộ hình ảnh, BGM và8SFX.
- Shop Theme: đã có -> Bộ sưu tập; đủ tiền Mua/Chơi thử; thiếu tiền chỉ Chơi thử và thiếuX.
- Trial: replay level gần nhất đã qua, không thưởng; kết thúc popup mua. Mua xác nhận/trừ coin/hỏi dùng ngay.
- Shop Booster: 60/80/120/150. In-game hết số lượng badge+, giá dưới nút.
- Coin tab chưa có nội dung; bản thiết kế để trạng thái chưa mở, không dựng IAP hoặc quảng cáo giả như chức năng đã có.
- Collection chỉ Theme: Back/title/owned count; preview300x540;3thẻ140x180; Dùng/Đang dùng/Mua ở Shop.
- Persistence dự kiến ownedThemes/equippedTheme; debug5tap logo mở3theme.

## Còn là giả định / chưa chốt
1. Hammer đá tính +50×HP ban đầu (theo ghi chú giả định của người dùng).
2. Cùng merge vừa kề vừa Bích chỉ dùng Bích.
3. Joker chọn nhóm lớn nhất, tie rankcao; kết quả lẫn chất lấy suit đầu row-major.
4. Joker không tạo merge: chưa có luật. Asset có trạng thái đứng chờ trung tính; không tự chốt cách tiêu hao/biến đổi.
5. Sau bom nổ, lá trở lại bình thường: giả định.

Art được sản xuất theo biểu diễn các luật; các giả định không tự trở thành tính năng runtime đã duyệt.

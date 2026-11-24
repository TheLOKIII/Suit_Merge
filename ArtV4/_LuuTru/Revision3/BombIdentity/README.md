# Bom — nhận diện bằng thân bom và ngòi cháy

Chỉ chỉnh trang Suit Merge — Art v4, các component bom Velvet R3 và instance sử dụng chúng. Chưa cập nhật Unity hoặc theme khác.

- Thân bom tròn, cổ ngòi, dây ngòi và tia lửa; số đếm nằm trong thân bom.
- 4–10: dây ngòi nâu, thân mận tím. ≤3: dây và thân đỏ.
- Thân lá bài và cụm bom tách riêng: chọn Hammer làm mờ bài, giữ bom rõ.
- Frame review có nhịp cảnh báo scale 1→1.035→1, chu kỳ 0.6 giây. Đây là demo timeline, không phải logic đếm lượt trong Unity.
- Đã kiểm tra ảnh trên bàn và frame video ở đỉnh nhịp.

Figma review: https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=397-51799

build.js là lịch sử dựng, không chạy lại nguyên khối trên file hiện tại. state.json lưu ID component/frame. Hai PNG BombSafe/BombDanger xuất 4x theo export settings của component.

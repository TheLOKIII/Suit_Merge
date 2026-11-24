# Sửa đá, băng và số đếm bom — Velvet R3

[Xem trạng thái búa đang chọn](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=384-50897) · [Xem Home/gameplay](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=384-51271).

- Đá bỏ hai đai ngang và khóa lớn, dùng mặt đá vát rộng, ít chi tiết vụn, hai/ một/ không còn nẹp góc. Vết nứt và lõi ấm phân biệt ba mức HP. Ba ảnh mới được tạo bằng imagegen tích hợp và thay trực tiếp vào master Velvet R3.
- Băng có viền cyan-trắng dày, cạnh băng lớn hơn và mặt bài lạnh màu rõ hơn; hạng/chất vẫn giữ đỏ–đen, không bị che. Một lớp có rạn/gãy, hai lớp dày hơn.
- Bộ đếm dùng số 23px đậm, nền vàng khi bình thường và cam–đỏ khi nguy hiểm. Nền bộ đếm xuất riêng trong CounterSafe.png / CounterDanger.png; số vẫn là text editable.
- Khi dùng búa, phần làm mờ của bom chỉ che thân lá và dừng trước vùng số. Khi tích hợp Unity, nên tách CardBody và CountdownUI để alpha của thân lá không làm tối bộ đếm. Luật búa vẫn không dùng lên bom.

Đã kiểm tra trực tiếp màn chọn búa ở kích thước 500×1080: thân bom mờ nhưng bộ đếm 3 vẫn sáng, cả hai lá băng giữ rõ số 10 và chất Bích. Các master cập nhật nên các bản màn đang dùng chúng cùng thay đổi. Phạm vi vẫn là bản duyệt Velvet trong Figma; chưa đổi scene Unity hoặc hai theme còn lại.

Masters/ gồm 5 ảnh bề mặt/overlay mới và 2 nền badge bộ đếm. Previews/board.png là cận cảnh bàn ở trạng thái chọn búa; review-png.png là bản xem chung. Previous/ trong workspace giữ ảnh cũ để so sánh. prompts.json ghi các prompt và vai trò ảnh tham khảo; counter-state.json ghi các layer được sửa. Video review R3 trước đó là bản trước lần sửa chất liệu này; dùng Figma và các PNG mới để duyệt hiện tại.

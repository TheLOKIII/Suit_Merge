# Codex — Đợt 15a · Velvet Night v3: hệ nút + bộ popup + bộ minh họa hướng dẫn + logo (25/11/2026)

> Bối cảnh: chủ dự án duyệt lại bản Velvet và thấy popup quá đơn sơ, tiêu đề ruy băng trông phẳng như vector, nút quá giống nhau, logo bị cắt chữ. Từ giờ **Velvet Night là bản classic, làm thật kỹ trước**; Thủy Mặc/Neon làm sau dựa trên Velvet đã chốt.
> Phân vai: **Codex vẽ asset bằng ảnh AI (ImageGen) và dựng component trong Figma; Claude ghép màn.** Codex **không** sửa trang "Bài cuối kì".
> Đọc `ArtV4/CODEX_RULES_THEME.md` (bổ sung 24/11 và 25/11 tối: file Figma có 3 trang; không dịch section sang ngang).

## Phong cách chung (Velvet Night)
Nhung tím đậm + viền vàng kim chạm khắc + đá quý nhỏ, ánh sáng sân khấu ấm, 2.5D bóng mịn kiểu game casual cao cấp (tham khảo độ hoàn thiện của Royal Match / Cards Up!). **Mọi asset là ảnh vẽ có khối, chất liệu, ánh sáng — không nền phẳng một màu, không viền vector đều nét.** Không chữ/số trong art (trừ logo M6).

## M1 · Hệ nút v3 — khác nhau ở CẢ màu lẫn dáng, màu = ý nghĩa
| Slot | Ý nghĩa (khi nào dùng) | Dáng & chất liệu | Kích thước master |
|---|---|---|---|
| `ButtonPrimary` | Hành động chính duy nhất của màn/popup: TIẾP TỤC, BẮT ĐẦU, CHƠI TIẾP, ĐÃ HIỂU | Viên thuốc to, ngọc lục bảo bóng, viền vàng dày, vệt sáng trên, bóng đổ dưới rõ → nặng thị giác nhất | 840×176 |
| `ButtonBuy` | Tiêu tiền (coin hoặc VNĐ) | Viên vàng kim, **bên trái có hốc tròn lõm** để đặt icon coin/₫ (Claude đặt icon + giá), viền nâu đồng | 840×176, hốc Ø 132 cách mép trái 22 |
| `ButtonSecondary` | Hành động phụ an toàn: CHƠI LẠI, QUAY LẠI, CHỌN MÀN | **Bảng nhung tím trầm, ít bóng**, viền vàng mảnh, góc bo nhỏ hơn primary (dáng "bảng" chứ không phải "viên") → nhẹ hơn primary rõ rệt; không dùng xanh dương sáng nữa | 840×160 |
| `ButtonDanger` | Mất tiến độ, chỉ trong popup xác nhận: RỜI VÁN, BỎ CUỘC | Viên đỏ hồng ngọc, viền vàng sẫm, **góc vát nhẹ** khác primary | 840×160 |
Mỗi slot đủ 3 trạng thái `Normal / Pressed / Disabled` (Pressed: tối hơn + lún 6 px; Disabled: xám tím, mất bóng). 9-slice ngang, lề ≤ 80 px, giữa đồng màu để giãn 280–420 px UI. Chữ do Claude đặt (trắng, viền đậm), nên lòng nút phải đủ tối/đủ bão hòa cho chữ trắng tương phản ≥ 4,5:1.
Kiểm: đặt 4 nút cạnh nhau ở cỡ 360×64 UI, nhìn thumbnail 25% vẫn phân biệt được bằng dáng (không chỉ bằng màu).

## M2 · Ruy băng tiêu đề popup `TitleBanner`
Ruy băng đỏ nhung có **bảng giữa nổi khối + hai đuôi gấp nếp có bóng tối ở nếp gấp**, viền vàng kim chạm, 2 viên đá nhỏ ở hai đầu bảng giữa. Vẽ liền một ảnh (không ghép bảng + đuôi phẳng). 1400×300, 9-slice ngang (lề trái/phải ≥ 300 bao trọn đuôi), vùng chữ giữa cao ≥ 150 px và đủ rộng cho 14 ký tự ở 44 px UI.

## M3 · Khung popup v3
- `PopupFrame` 1000×1300: khung vàng kim chạm hoa văn, lòng nhung tím có vân vải, **mép trên có hốc lõm để ruy băng M2 ngồi vào**, góc dưới có 2 hoa văn nhỏ. 9-slice (lề ≤ 120), giãn cao 420–1100 UI.
- `InsetPanel` 600×600: ô lõm nhung tím sẫm hơn, viền vàng mảnh, đổ bóng trong — chứa minh họa/nội dung. 9-slice lề 48.
- `Divider` 900×60: đường chỉ vàng có hình thoi giữa (ngăn cách nội dung).
- `DimVignette` 1080×2400: lớp tối phủ màn khi mở popup, tối ở mép, giữa trong hơn (alpha 0,55→0,8).

## M4 · Bộ minh họa hướng dẫn (thay mũi tên/cung vẽ vector hiện tại)
Popup hướng dẫn cơ chế (31–45) sẽ được Claude ghép bằng **lá bài thật + ô bàn thật + các mảnh dưới đây**:
- `TutorialStage` 900×560: khay nhung xanh-tím có viền gỗ vàng, mặt khay như bàn chơi thu nhỏ (giữa đồng màu, 9-slice lề 64).
- `ArrowCurve` 400×200 và `ArrowStraight` 360×120: mũi tên vàng kim vẽ tay có khối (kiểu nét cọ dày, có viền tối + vệt sáng), nền trong suốt.
- `StepBadge` 120×120: huy hiệu tròn vàng có lòng tím để Claude đặt số 1/2/3.
- `TapRipple` 240×240: vòng sóng chạm trắng-vàng; `MergeBurst` 400×400: chùm sáng nổ khi ghép (trắng-vàng, tô màu được); `CheckMark` 160×160 (dấu tích xanh lục trong vòng vàng) và `CrossMark` 160×160 (dấu X đỏ trong vòng vàng) để minh họa đúng/sai.

## M5 · Hero icon cho popup (512², đặt trên ruy băng như các popup Thua/Kỷ lục)
`HeroPause` (đồng hồ cát nhung-vàng), `HeroLeave` (cửa vòm sân khấu hé mở), `HeroBoardFull` (bàn 5×5 thu nhỏ đầy lá, có dấu chấm than), `HeroUnlock` (ổ khóa vàng bật mở + tia sáng), `HeroLose` (3 lá bài úp rơi, ánh sáng lạnh), `HeroGift` (hộp quà nhung tím nơ vàng). Cùng góc nhìn 3/4, cùng nguồn sáng trên-trái, bóng đổ mềm.

## M6 · Logo `BrandLogo` (ngoại lệ duy nhất được có chữ)
Chữ **SUIT MERGE** (đúng chính tả, chữ in hoa, 2 dòng hoặc 1 dòng) kiểu chữ dày bo tròn có viền vàng + bóng khối, phía trên là quạt 3 lá J♦ Q♠ K♥, phía dưới ruy băng tím. 1400×800 + bản nhỏ 700×400. Ảnh không được cắt chữ, không chữ thừa. Gửi 2 phương án để chọn.

## Figma
- Trang **"Suit Merge · Asset xuất Unity"**, trong 07A: tạo frame `Components · M · Velvet v3` đặt **ngay dưới `Components · L`** (cùng cột x, chỉ tăng y; nếu cần nới 07A thì chỉ nới chiều cao). Component tên `Button/Velvet/Primary|Buy|Secondary|Danger` (variant `State=Normal/Pressed/Disabled`), `Popup/Velvet/TitleBanner|Frame|InsetPanel|Divider|DimVignette`, `Tutorial/Velvet/Stage|ArrowCurve|ArrowStraight|StepBadge|TapRipple|MergeBurst|CheckMark|CrossMark`, `Hero/Velvet/Pause|Leave|BoardFull|Unlock|Lose|Gift`, `Brand/Velvet/Logo` (variant `Size=Large/Small`). Component 9-slice dựng 9 rect CROP như Đợt 13.
- Frame duyệt `Đợt 15a · Velvet v3` trên trang **backlog**, trong mục A (07B), dưới đợt 14: hàng 1 = 4 nút × 3 trạng thái ở cỡ 360×64 có chữ mẫu; hàng 2 = popup mẫu ghép sẵn (Frame + TitleBanner + InsetPanel + Primary + Secondary) ở 430×520; hàng 3 = bộ M4 + M5; hàng 4 = 2 phương án logo.

## Xuất
`Assets/_Game/ArtV4/Images/Velvet/` tên file = tên slot: `ButtonPrimary.png` (ghi đè bản cũ), `ButtonPrimaryPressed.png`, `ButtonPrimaryDisabled.png`, `ButtonBuy*.png`, `ButtonSecondary*.png` (ghi đè), `ButtonDanger*.png` (ghi đè), `TitleBanner.png`, `PopupFrame.png`, `InsetPanel.png`, `Divider.png`, `DimVignette.png`, `Tutorial*.png`, `Hero*.png`, `BrandLogo.png` (ghi đè) + `BrandLogoSmall.png`. Master: `ArtV4/Velvet/Masters/`. Báo cáo border 9-slice + `REVIEW.png`: `ArtV4/Export/DOT15A/`. Không file tạm trong repo, không commit git. **Dừng chờ Claude duyệt.**

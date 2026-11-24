# Codex — Đợt 11 · Mẫu thử: ảnh vẽ cho Toggle, nút tròn Đóng, icon Cài đặt (Velvet) (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ Velvet, chỉ mẫu thử** để Trọng duyệt hướng trước khi làm 3 theme.
> Frame mẫu: page `Suit Merge · Lịch sử duyệt` › 07B › **`Đợt 11 · Prototype UI v2 · Velvet` (`763:58151`)**. Đọc kỹ frame này: nút chữ nhật (vector 3 lớp, màu theo vai trò) **đã duyệt hướng, giữ nguyên**. Phần **Toggle, nút tròn Đóng và icon trong popup Cài đặt** Trọng chê là “vector giả, không tự nhiên” → làm lại bằng **ảnh vẽ (AI)** cùng chất với icon booster/Icon/Velvet/Sound (vẽ nổi khối, viền nâu đậm, ánh sáng trên-trái, bóng đổ mềm).

## Cần vẽ (PNG nền trong suốt, làm sạch viền, đạt T1/T2)
| File (`ArtV4/Export/DOT11P/`) | Kích thước | Nội dung |
|---|---|---|
| `ToggleTrackOn.png` | 232×112 | Rãnh toggle dạng viên thuốc, lòng **xanh lục ngọc phát sáng nhẹ** (đang bật), viền vàng kim mảnh, lòng lõm có bóng trong. **Không vẽ chữ, không vẽ ✓** |
| `ToggleTrackOff.png` | 232×112 | Cùng dáng, lòng **tím than tối**, không sáng. Không ký hiệu |
| `ToggleKnob.png` | 104×104 | Núm tròn **vàng kim bóng** như đồng xu dày có ngôi sao 4 cánh dập nổi giữa (cùng ngôi sao trên coin), bóng đổ dưới. Núm đặt lên rãnh: bật = bên phải, tắt = bên trái — trạng thái đọc bằng **vị trí núm + màu rãnh** |
| `RoundClose.png` | 144×144 | Nút tròn **đỏ ruby bóng** viền vàng kim, dấu **X trắng dày được vẽ nổi** (có khối, cạnh bo, bóng nhẹ) — không phải nét vector mảnh. Có môi dưới tối tạo khối như nút chữ nhật |
| `IconSound.png`, `IconSoundOff.png` | 128×128 | Loa vàng kim + sóng âm (Off: loa + dấu gạch chéo đỏ vẽ nổi) |
| `IconMusic.png`, `IconMusicOff.png` | 128×128 | Nốt nhạc đôi vàng kim (Off: có gạch chéo đỏ) |
| `IconVibrate.png` | 128×128 | Điện thoại nghiêng có 2 cặp sóng rung hai bên — đọc rõ ở 52 px |
| `IconLanguage.png` | 128×128 | Quả địa cầu xanh-vàng + bong bóng thoại nhỏ |
Icon chiếm ~84% cạnh dài (giống bộ icon hiện có), cùng hướng sáng.

## Ghép vào frame mẫu `763:58151`
- Trong khung **Kit**: thay 2 toggle vector (`Toggle/On`, `Toggle/Off`) và `RoundButton/red/Close` bằng ảnh mới (toggle = rãnh + núm; giữ cỡ 116×56 và 72×72).
- Trong **`MỚI · 05 Cài đặt (popup)` (`763:58307`)**: thay toggle ở 3 hàng, nút Đóng, và icon trong huy hiệu (Âm thanh, Nhạc nền, Rung, Ngôn ngữ thay chữ “Aa”) — icon 52 px trong huy hiệu 76 px.
- Thêm một hàng nhỏ dưới Kit: `Toggle On / Off` ở 3 cỡ 116×56 · 88×42 · 64×32 để kiểm đọc được ở cỡ nhỏ.
- Đặt các ảnh làm component tạm trong frame `763:58151` (tên `Proto/Velvet/<Tên>`), không thêm node cấp page, không đụng 07A.

## Xuất
PNG ở `ArtV4/Export/DOT11P/` + `REVIEW.png` (frame 763:58151 sau ghép, 1×) + `REPORT.txt` ngắn (nguồn, kích thước, T1). **Dừng chờ Claude.**

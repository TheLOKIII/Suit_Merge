# Codex — Đợt 17 · Velvet v3 bổ sung (26/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` và quy tắc khóa phong cách Velvet v3 trước. **Chỉ Velvet.**
> Phong cách bắt buộc = Đợt 16 đã duyệt: casual cartoon bóng bẩy, khối chunky bo tròn, viền tối dày, cel-shading 2–3 tông + 1 vệt highlight, màu bão hòa (tím #7B2CBF/#5A1E8C, vàng #FFC83D, xanh lục #22C55E, đỏ #EF4444). **Cấm** nhung tối, vàng chạm khắc, filigree, vân vải, đá quý li ti, chân dung tả thực. Không chữ/số trong ảnh.
> Mọi asset đặt cạnh ảnh mẫu (`CommonUndo`, `ShopCoin3/6`, `CommonVictory`, `coin`, `CommonBackground`) và cạnh bộ M/N/O khi duyệt.
> Claude ghép màn; Codex **chỉ vẽ + dựng component**, không sửa màn trong section 1–9.

## Figma
- Component mới trong khung mới **`Components · P · Velvet v3 bổ sung`** đặt ngay dưới `Components · O · Velvet gameplay` (`940:44898`) trong 07A. Tên `<Nhóm>/Velvet/<Tên>`, trạng thái bằng variant `State=…`.
- Slot ghi "giữ ID" = vẽ lại **vào chính component đó** (không tạo bản mới) để màn tự cập nhật.
- 9-slice: dựng 9 rectangle như Đợt 13/16; kiểm kéo ×2, ×4 không méo góc.
- Frame duyệt trong 07B: `Đợt 17a · <ngày> · Home, HUD, kết màn, hướng dẫn` và `Đợt 17b · <ngày> · Shop + asset còn vector`.
- Xuất PNG @2x kích thước hiển thị → `Assets/_Game/ArtV4/Images/Velvet/`; master `ArtV4/Velvet/Masters/`; báo cáo `ArtV4/Export/DOT17A/`, `ArtV4/Export/DOT17B/`.
- **Làm 17a → báo cáo + REVIEW.png → làm tiếp 17b → báo cáo → dừng chờ Claude.** Lưu lên Figma theo từng nhóm (H, G, R, T, S, V) ngay khi xong nhóm đó, để mất kết nối không mất việc. Không tạo node cấp page (lần trước còn sót instance `UI/Velvet/RoundClose` 936:228408 ở 0,0 — để nguyên, Claude xử lý).

## Đợt 17a

### H · Home (phản hồi: avatar, nút cài đặt, nút Vô tận, nền lệch phong cách; thanh điều hướng không rõ đang ở màn nào)
| Slot | Component | Hiển thị | Yêu cầu |
|---|---|---|---|
| H1 | `Home/Velvet/Background` | 540×1170 (xuất 1080×2340) | Nền sân khấu tím sáng cùng họ `CommonBackground`: rèm tím cartoon 2 bên, đèn vàng ấm, sàn sân khấu; giữa trống để đặt logo + bàn hero; nửa dưới tối dần nhẹ để nút đọc rõ. |
| H2 | `Home/Velvet/ProfileCard` | 9-slice 240×76 | Thẻ hồ sơ dạng viên thuốc tím đậm viền vàng, đầu trái chừa chỗ tròn cho avatar. |
| H3 | `Avatar/Velvet/Frame` (giữ ID) | 72×72 | Khung tròn vàng chunky, lòng trong suốt. |
| H4 | `Avatar/Common/1…6` (giữ ID) | 128×128 | Vẽ lại 6 avatar kiểu cartoon chibi (đầu + vai, mắt to, viền dày, nền tròn màu phẳng), 3 nam 3 nữ đa dạng. Bỏ hẳn kiểu chân dung tả thực. |
| H5 | `UI/Velvet/SettingsButton` | 64×64, State=Normal/Pressed | Một khối duy nhất: nút tròn tím viền tối, bánh răng vàng nổi. Không chồng lên nút khác. |
| H6 | `Home/Velvet/EndlessButton` | 112×112, State=Normal/Pressed | Nút ô vuông bo tròn dày như `Game/Velvet/BoosterTile`, biểu tượng ∞ vàng-cam bóng. Cùng bộ với `Button/Velvet/PlayXL`. |
| H7 | `Nav/Velvet/TabActive` (giữ ID) | 180×150 | Tab đang chọn phải nổi hẳn: đế vàng sáng nhô cao khỏi thanh, quầng sáng. Thêm `Nav/Velvet/TabIdle` 160×120 (đế chìm, tối hơn) cho 2 tab còn lại. |

### G · Gameplay (phản hồi: thanh điểm/tiến trình sơ sài, nút pause lệch phong cách, banner Búa/Joker sơ sài)
| Slot | Component | Hiển thị | Yêu cầu |
|---|---|---|---|
| G1 | `Game/Velvet/GoalBar` | 9-slice, Part=Track/Fill 320×32 | Rãnh lõm tím tối + thanh đầy vàng-cam bóng có vệt sáng. |
| G2 | `Game/Velvet/GoalStar` | 44×44 | Ngôi sao mốc cuối thanh. |
| G3 | `Game/Velvet/PauseButton` | 64×64, State=Normal/Pressed | Một khối: nút tròn tím, 2 vạch pause vàng nổi. Cùng bộ với H5. |
| G4 | `Game/Velvet/HintBanner` | 9-slice 420×72 | Băng gợi ý khi đang dùng Búa/Joker: ruy băng tím-hồng kiểu `Popup/Velvet/TitleBanner` nhưng thấp, 2 đầu gập; chừa trái 64px cho icon booster. |
| G5 | `Popup/Velvet/CloseButton` | 64×64, State=Normal/Pressed | Nút tròn đỏ, dấu X trắng dày. Sẽ thay toàn bộ `UI/Velvet/RoundClose` cũ. |

### R · Kết màn (phản hồi: thắng và thua không tương phản)
Thắng = ấm, sáng, rực. Thua = lạnh, trầm nhưng không ảm đạm. Cùng dáng khung, khác vật liệu/màu.
| Slot | Component | Hiển thị | Yêu cầu |
|---|---|---|---|
| R1 | `Popup/Velvet/TitleBanner` thêm variant `Mood=Neutral/Win/Lose` (Neutral = bản hiện tại, giữ ID) | 700×150 | Win: ruy băng vàng-cam lấp lánh. Lose: ruy băng xanh slate/xám tím, đầu ruy băng rủ xuống. |
| R2 | `Popup/Velvet/Frame` thêm `Mood=Neutral/Lose` (giữ ID) | 500×650 | Lose: viền bạc-xanh thay vàng, lòng tím xám. |
| R3 | `FX/Velvet/WinRays` | 600×600 | Tia sáng vàng tỏa tròn sau hero. |
| R4 | `FX/Velvet/Confetti` | 500×300 | Kim tuyến rơi tím/vàng/xanh lục. |
| R5 | `Result/Velvet/Star` State=On/Off | 96×96 | Sao lớn 3 sao kết màn; Off = xám lõm. |
| R6 | `Hero/Velvet/Trophy` | 256×256 | Cúp vàng không chữ. |
| R7 | `Hero/Velvet/Lose` (giữ ID) | 256×256 | Hộp bài rỗng, giọt mồ hôi, tông lạnh; khác hẳn hero Endless (chồng lá tím). |
| R8 | `Hero/Velvet/CoinShort` | 256×256 | Túi coin xẹp, vài đồng lăn ra (popup Chưa đủ coin). |

### T · Hiệu ứng cho popup hướng dẫn (phản hồi: hướng dẫn sơ sài, không thấy hiệu ứng; thừa ký hiệu)
Claude dựng mỗi hướng dẫn thành 2 ô TRƯỚC → SAU bằng lá bài thật; Codex vẽ lớp hiệu ứng đặt chồng lên lá/ô.
| Slot | Component | Hiển thị | Yêu cầu |
|---|---|---|---|
| T1 | `Tutorial/Velvet/MiniBoard` | 9-slice 200×200 | Khay bàn mini cùng chất `Game/Velvet/BoardPanel`. |
| T2 | `FX/Velvet/Blast3x3` | 180×180 | Vùng nổ 3×3 (Bích): khung cam-đỏ phát sáng + mảnh vỡ ở rìa. |
| T3 | `FX/Velvet/SpawnSparkle` | 120×120 | Lấp lánh xanh lục quanh lá mới sinh (Chuồn). |
| T4 | `FX/Velvet/RankUp` | 80×110 | Mũi tên đỏ-vàng chunky hướng lên (Cơ nâng hạng). |
| T5 | `FX/Velvet/ScoreBurst` | 120×120 | Nền nổ vàng cho nhãn ×3 ĐIỂM (Rô); Claude đặt chữ. |
| T6 | `FX/Velvet/HitImpact` | 120×120 | Vết đập + vết nứt (Búa phá blocker). |
| T7 | `FX/Velvet/SwapArrows` | 120×80 | 2 mũi tên cong đổi chỗ (Swap). |
| T8 | `FX/Velvet/MergeGlow` | 140×140 | Vòng sáng quanh lá vừa ghép (nếu `Tutorial/Velvet/MergeBurst` đủ dùng thì ghi "dùng lại"). |

## Đợt 17b

### S · Shop (bộ Đợt 13 vẽ trước khi khóa phong cách → sai: nhung tối, vàng chạm khắc)
Vẽ lại giữ ID: `Shop/Velvet/TitlePlaque` (864:59504), `Shop/Velvet/SectionHeader` 5 màu (864:59520), `Shop/Velvet/PackPanel` Normal/Featured (864:59523), `Shop/Velvet/ItemSlot` (864:59524), `Shop/Velvet/ItemTray` (864:59525). Kích thước/9-slice giữ như Đợt 13. Bảng tiêu đề + thanh mục cùng bộ với `Popup/Velvet/TitleBanner`.

### V · Asset còn vector đang dùng trên màn → vẽ lại giữ ID
- `Shop/Shared/Coin1…6`: 6 cọc coin tăng dần; Coin3/Coin6 dùng lại ảnh đã duyệt ShopCoin3/6, vẽ thêm 1/2/4/5 cùng nét.
- `Shop/Shared/HeroRays` (có thể dùng chung R3), `Shop/Shared/IconClock`, `Shop/Shared/Spinner`.
- `Goal/Velvet/Icon` (mọi variant): icon mục tiêu cùng nét booster.
- `UI/Velvet/IconBadge` (đế icon trong Cài đặt), `UI/Velvet/CollectionTile`, `UI/Velvet/PreviewFrame`.
- `Booster/Velvet/Tile`: nếu trùng chức năng `Game/Velvet/BoosterTile` thì không vẽ, ghi vào báo cáo.
- `UI/Common/HandPointer`: bàn tay găng trắng cartoon viền dày.

## Kiểm trước khi báo cáo
T1–T6 theo quy tắc + so cạnh ảnh mẫu. Riêng: H5, G3, G5, H6 đặt cạnh nhau phải cùng một bộ nút; R1–R2 Win cạnh Lose phân biệt được ngay; 6 avatar trong khung H3 cạnh nút H5 cùng nét cartoon. Ghi rõ slot nào chưa đạt và lý do.
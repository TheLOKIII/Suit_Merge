# Codex — Đợt 11a · Bộ UI v2 × 3 theme (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Mẫu đã duyệt:** frame `Đợt 11 · Prototype UI v2 · Velvet` (`763:58151`, page `Suit Merge · Lịch sử duyệt`) — Trọng duyệt hướng ngày 24/11. Đợt này **thay bộ nút/khung phẳng Đợt 5** bằng bộ v2 cho cả 3 theme. Chưa dựng lại màn (đó là 11b).
> Bảng đích: 07A › bảng **E · Nút, popup, HUD** + `Components · E` (thay component cũ, **giữ tên file Unity** để Unity thay thẳng). Hàng mới thêm vào cuối bảng E. Frame duyệt `Đợt 11a · 24/11/2026` dưới frame mẫu 763:58151. Không dịch 07A sang ngang.

## Nguyên tắc chung (đã duyệt trên mẫu)
- **Nút chữ nhật = vector 3 lớp** như mẫu: viền tối · thân gradient 3 điểm · môi dưới 6 px · vệt bóng trên · đốm sáng. Pressed = lún 4 px, mất môi. Disabled = xám. **Không chữ trong PNG** (Unity ghi chữ trắng viền đậm).
- **Toggle, nút tròn, icon = ảnh vẽ (AI)** cùng chất nổi khối như mẫu (sáng trên-trái, viền đậm, bóng mềm). Xuất **2×**.
- **Màu theo vai trò** (slot Unity giữ tên cũ): `ButtonPrimary` = đi tiếp (xanh lá) · `ButtonGold` = chi tiêu (vàng cam) · `ButtonSecondary` = lựa chọn phụ · `ButtonDanger` = rời bỏ (đỏ). Màu phụ chọn theo **tương phản với nền theme**, không theo vật liệu:
| Theme | Primary | Gold (chi tiêu) | Secondary | Danger | Khung popup | Lòng popup |
|---|---|---|---|---|---|---|
| Velvet | xanh lá tươi (như mẫu) | vàng cam (như mẫu) | **xanh dương** (như mẫu) | đỏ | vàng kim | nhung tím |
| Thủy Mặc (nền giấy sáng) | xanh ngọc bích đậm | hổ phách/cam sơn mài | **chàm mực (xanh tím than)** | son đỏ | gỗ sơn son viền đồng | giấy dó kem, vân mực nhạt |
| Neon (nền xanh đêm) | xanh chanh neon có quầng | cam vàng | **hồng tím (magenta)** | đỏ | kim loại tối viền neon cyan | kính tối xanh đêm |

## Sửa 3 điểm sau duyệt mẫu
1. `IconSound/IconSoundOff`: vẽ lại thành **loa thùng có 2–3 sóng âm** (🔊), không dùng loa phóng thanh.
2. `ToggleTrackOff`: lòng rãnh **sáng hơn** (tím/xám nhạt theo theme) để luôn thấy hình viên thuốc ở 64×32 trên nền hàng tối.
3. `ToggleKnob`: **bỏ ngôi sao 4 cánh** (trùng coin). Velvet = ngọc trai/đá quý trắng ngà viền vàng; Thủy Mặc = nút ngọc bích tròn; Neon = bi kính phát sáng cyan.

## Slot và file (theme = `Assets/_Game/ArtV4/Images/<Theme>/`, dùng chung = `Images/`)
| File | Cỡ PNG (2×) | 9-slice | Ghi chú |
|---|---|---|---|
| `ButtonPrimary/Gold/Secondary/Danger` + `…Pressed` + `…Disabled` (12 file/theme) | 840×160 | ghi lề L/B/R/T (đủ ôm bo góc + môi dưới) | vector 3 lớp, **thay file cũ cùng tên** |
| `RoundButton.png`, `RoundButtonPressed.png` | 192×192 | — | nút tròn trơn theo theme (để đặt icon Pause/Settings…) — thay file 96² cũ |
| `RoundClose.png`, `RoundClosePressed.png` | 192×192 | — | **mới**: nút tròn đỏ có X vẽ nổi (như mẫu), mỗi theme viền đúng vật liệu |
| `ToggleTrackOn.png`, `ToggleTrackOff.png` | 464×224 | — | **mới**, thay vai trò PillOn/PillOff trong Cài đặt |
| `ToggleKnob.png` | 208×208 | — | **mới** |
| `PopupBody.png` | 1000×900 | lề 72 | khung + lòng popup v2 (như mẫu, mỗi theme vật liệu riêng), thay file cũ |
| `PopupRibbon.png` | 720×160 | lề ngang ~110 | ruy băng tiêu đề có 2 đuôi cắt chữ V (như mẫu), thay file cũ |
| `SettingsRow.png` | 840×184 | lề 48 | **mới**: rãnh hàng lõm trong popup |
| `IconBadge.png` | 152×152 | — | **mới**: huy hiệu tròn viền theo theme, lòng sáng để đặt icon |
| `TabOn.png`, `TabOff.png` | 240×96 | lề 40/0/40/0 | **mới**: tab GÓI/THEME/BOOSTER trong Shop |
| `BalancePill.png` | 320×96 | lề 48/0/48/0 | **mới**: ô số dư (coin đặt trái, số giữa) |
| `PlusButton.png` | 96×96 | — | **mới**: nút “+” tròn xanh lá vẽ nổi cạnh ô số dư |
| **Dùng chung** `CommonIconSound/SoundOff/Music/MusicOff/Vibrate/Language/Play/Pause/Home/Settings/Close/Retry/Next.png` | 256×256 | — | **13 icon vẽ AI vàng kim nổi khối** như mẫu (thay 10 icon phẳng cũ + 3 mới). Dùng chung 3 theme |

## Figma
- Component trong `Components · E`, tên `UI/<Theme>/<Tên>` (variant `State=`), icon `Icon/Common/<Tên>`. Bảng E: thay ô cũ bằng instance mới đúng cỡ runtime; thêm hàng cho slot mới.
- Frame duyệt `Đợt 11a`: mỗi theme 1 cột gồm 4 nút × 3 trạng thái, toggle On/Off (3 cỡ), nút tròn + Close, popup Cài đặt dựng lại như mẫu (popup + ruy băng + 4 hàng + toggle + icon), tab On/Off, ô số dư + nút “+”. Thêm hàng 13 icon ở 52 px trên `#2A1235` và `#F5EBDD`.

## Xuất
PNG đúng tên/cỡ, 4 góc alpha 0, làm sạch viền, 9-slice vùng giữa đồng nhất. **Được phép ghi đè file cũ cùng tên trong `Assets/_Game/ArtV4/Images/`** (đợt này thay bộ Đợt 5 có chủ đích; Claude đã duyệt). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT11A/` (lề 9-slice từng file). **Dừng chờ Claude.**

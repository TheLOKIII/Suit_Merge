# Codex — Đợt 20b (vá .meta) + Đợt 21 · Asset Thủy Mặc đầy đủ (27/11/2026)

## Đợt 20b · Vá 9-slice nút (làm trước)
Báo cáo Đợt 20: 12 PNG nút compact có tổng lề trong `.meta` cũ ≥ kích thước ảnh mới → Unity sẽ lỗi sprite border.
**Ngoại lệ (Claude duyệt):** chỉ trong 12 file `.meta` đó, chỉ sửa dòng `spriteBorder: {x, y, z, w}` (x trái, y dưới, z phải, w trên) theo bảng border đã ghi trong `ArtV4/Export/DOT20/REPORT.txt`. Không đụng dòng nào khác, không đổi `guid`. Sao lưu `.meta` gốc vào `ArtV4/Export/DOT20/Backup/`. Ghi bảng trước/sau vào `ArtV4/Export/DOT20/REPORT_META.txt`.

## Đợt 21 · Thủy Mặc (Ink) — phạm vi ĐẦY ĐỦ như Velvet (Trọng chốt 27/11)
> Đọc `ArtV4/CODEX_RULES_THEME.md`, quy tắc khóa phong cách Velvet v3. Velvet đã khóa = hình gốc. Ink giữ nguyên dáng, bố cục, tỉ lệ, kích thước, tên variant — chỉ đổi vật liệu: tre, sơn mài đỏ son, ngọc ngà, giấy dó ấm, điểm mực loang; viền mực đậm. **Vẫn là casual cartoon bóng bẩy** (khối chunky, viền tối dày, cel-shading 2–3 tông + 1 highlight) — KHÔNG thủy mặc tả thực, không nét cọ mờ nhòe. Không chữ/số trong ảnh.

### Quy tắc đặt tên (bắt buộc — Claude ghép ~70 màn bằng script hoán đổi theo tên)
- Mỗi component Velvet `<Nhóm>/Velvet/<Tên>` → tạo `<Nhóm>/Ink/<Tên>`: cùng tên đuôi, cùng tập variant (tên + giá trị y hệt), cùng kích thước component, cùng tên lớp con nếu là 9-slice (`slice/TL`…).
- Component Ink đã có (Shop/Ink/TitlePlaque, SectionHeader, PackPanel, ItemSlot, ItemTray, PackCardFeatured, TimerChip, PackView/Hero, PriceView/Normal, TimerView, RewardView, RewardIcon/*, Home/Ink/EndlessButton): vẽ lại vào chính nó (giữ ID) cho khớp phong cách cartoon + đồng bộ dáng với bản Velvet hiện tại; sửa variant/kích thước cho khớp Velvet nếu lệch.
- Component mới đặt trong khung mới `Components · Q · Thủy Mặc v3` dưới `Components · P` (972:45153) trong 07A.

### KHÔNG làm (Claude tự làm)
`Button/*` (nút dựng bằng lớp — Claude đổi màu), `Screen/*`, `Nav/*/Navigation`, `HUD/*/WalletV3`, `Map/*` (màn chọn màn đã bỏ), `PreLevel/*/LevelBadge`. Dùng chung không vẽ lại: `Shop/Shared/*`, `Avatar/Common/*`, `Theme/Common/*`, `Icon/Common/*`, `Booster/*/Icon` (Ink đã có), lá bài/chất/blocker Ink đã có.

### Đợt 21a · Trong trận, popup, hướng dẫn (lưu Figma theo từng nhóm)
- Popup: `Popup/Ink/Frame` (Mood=Neutral/Lose), `TitleBanner` (Mood=Neutral/Win/Lose), `InsetPanel`, `Divider`, `DimVignette`, `CloseButton` (State=Normal/Pressed)
- Hero: `Hero/Ink/Pause, Leave, BoardFull, Unlock, Lose, Gift, Record, Offline, Trophy, CoinShort`
- Tutorial + FX: `Tutorial/Ink/Stage, ArrowCurve, ArrowStraight, StepBadge, TapRipple, MergeBurst, CheckMark, CrossMark, MiniBoard`; `FX/Ink/WinRays, Confetti, Blast3x3, SpawnSparkle, RankUp, ScoreBurst, HitImpact, SwapArrows, MergeGlow`; `Result/Ink/Star` (On/Off)
- Gameplay: `Game/Ink/HudPanel, HudChip, BoardPanel, Cell (Empty/Void), BoosterTile (Normal/Pressed/Selected/Disabled), BadgeCount, BadgeLock, HandStation, GoalBar (Track/Fill), GoalStar, PauseButton (Normal/Pressed), HintBanner`
- Frame duyệt 07B `Đợt 21a · <ngày> · Thủy Mặc trong trận`: mỗi asset Ink đặt cạnh bản Velvet cùng kích thước. Báo cáo `ArtV4/Export/DOT21A/` → làm tiếp 21b.

### Đợt 21b · Màn chính, Shop, cài đặt
- Home: `Home/Ink/Background` (540×1170: giấy dó, núi mực xa, tre, hoa mai, cột sơn mài; giữa trống cho logo + bàn), `ProfileCard`, `EndlessButton`; `UI/Ink/SettingsButton`; `Nav/Ink/Bar, TabActive, TabIdle, IconShop, IconHome, IconCollection`
- Tiền tệ / loading / thương hiệu: `Currency/Ink/Pill, Coin, Plus`; `Loading/Ink/Track, Fill`; `Brand/Ink/Logo` (cùng 4 variant Option/Size, chữ SUIT MERGE vẽ liền)
- Shop: 13 component Shop/Ink đã có (vẽ lại giữ ID) + `Shop/Ink/ThemeCoverFrame`
- Cài đặt / hồ sơ: `UI/Ink/ToggleTrack` (On/Off), `ToggleKnob`, `IconBadge`; `Avatar/Ink/Frame` (Default/Selected)
- Frame duyệt 07B `Đợt 21b · <ngày> · Thủy Mặc màn chính`. Báo cáo `ArtV4/Export/DOT21B/`.

### Xuất
PNG @2x → `Assets/_Game/ArtV4/Images/Ink/` cùng quy ước tên như Velvet Đợt 20 (thay Velvet bằng Ink). Trùng tên file cũ → `ArtV4/Export/DOT21*/Replacements`. 9-slice ghi border trong báo cáo.

### Kiểm
T1–T6; mỗi cặp Velvet/Ink cùng dáng, cùng kích thước, khác vật liệu. Script kiểm cuối: với mọi component /Velvet/ trong danh sách trên, tồn tại /Ink/ cùng tên + cùng tập variant + cùng kích thước — in bảng thiếu/lệch. 0 node TMP, 0 node cấp page. Báo cáo rồi dừng chờ Claude.

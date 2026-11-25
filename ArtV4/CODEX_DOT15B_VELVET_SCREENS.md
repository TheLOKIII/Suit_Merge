# Codex — Đợt 15b · Velvet Night v3: màn chính (Loading, Home, thanh điều hướng, số dư, bản đồ chọn màn, trước màn) (25/11/2026)

> Đợt 15a đã duyệt đạt; Claude đã ghép lại ~50 popup Velvet bằng bộ kit 15a. Đợt này vẽ art cho các **màn chính**. Cùng phong cách 15a (nhung tím, vàng kim chạm, đá quý, ánh sáng sân khấu, 2.5D có khối). **Không vector phẳng, không chữ/số trong art.** Chỉ theme Velvet.
> Phân vai giữ nguyên: Codex vẽ + dựng component; Claude ghép màn. Không sửa trang "Bài cuối kì". Đọc `CODEX_RULES_THEME.md` (3 trang Figma, không dịch section ngang).

## Lỗi chủ dự án chỉ ra cần art mới để sửa
- Thanh điều hướng = nền phẳng + "cục" tab nhô ra không ăn khớp → cần **một thanh liền khối**.
- Ô coin: icon coin bé so với khung, số trông xấu → cần **ô số dư có icon coin to tràn mép**.
- Chọn màn chỉ là lưới ô số → cần **bản đồ đường đi** thể hiện tiến trình.
- Popup trước màn: ô "Bài trong deck" lạc lõng → cần **thẻ mục tiêu** đẹp, bỏ ô deck.

## N1 · Thanh điều hướng
- `NavBar` 1080×280: khay gỗ-nhung tím uốn cong nhẹ, viền vàng trên, **3 hốc lõm đều nhau** cho 3 tab, liền một ảnh (giữa đồng màu ngang để 9-slice lề ≤ 200).
- `NavTabActive` 360×300: bục nhung đỏ-tím nổi cao, viền vàng sáng, quầng sáng dưới — đặt khít vào 1 hốc, nhô lên trên mép thanh ~60 px (vẽ phần nhô **có chân hòa vào thanh**, không lơ lửng).
- `NavIconShop`, `NavIconHome`, `NavIconCollection` 256²: rương báu mở / lâu đài sân khấu nhỏ / quạt 3 lá có khung — cùng góc 3/4, ghi đè bản cũ.

## N2 · Số dư & nút cộng
- `CurrencyPill` 520×140: viên nhung tím sẫm lõm, viền vàng, **hốc tròn bên trái để coin to (Ø 150) tràn ra ngoài mép trái ~30 px**. 9-slice ngang (lề trái 180, phải 60).
- `CurrencyCoin` 200²: đồng xu vàng dày có hình thoi Velvet, nghiêng nhẹ, viền sáng.
- `PlusButton` 150²: nút tròn xanh lục ngọc lục bảo, dấu + vàng nổi (cùng chất liệu Primary 15a). Ghi đè bản cũ.

## N3 · Bản đồ chọn màn
- `MapBackground` 1080×4800 (lặp dọc liền mạch trên/dưới): hành lang lâu đài nhung về đêm, rèm, đèn chùm, sàn thảm; **đường đi trải thảm vàng uốn lượn** từ dưới lên trên (vẽ sẵn đường, giữa đường đủ chỗ cho nút 150 px), 2–3 khoảng trống ven đường cho cột mốc.
- `LevelNode` 4 trạng thái, 200²: `Done` (đĩa vàng bóng, viền tím), `Current` (đĩa to hơn phát sáng, quầng xung quanh), `Open` (đĩa tím chưa chơi), `Locked` (đĩa đá xám tối có ổ khóa nhỏ khắc). Số màn do Claude đặt.
- `LevelStars` 200×80: 3 ngôi sao vàng nhỏ (bản sáng) + `LevelStarsEmpty` (bản xám) — đặt dưới node Done.
- `MilestoneNode` 260²: huy hiệu khiên vàng có lòng đỏ, khung lớn hơn node thường — lòng để trống cho Claude đặt icon booster/blocker.
- `AvatarPin` 220×260: ghim vàng hình giọt có lòng tròn trống (Claude đặt avatar), đặt trên node Current.
- `ChapterBanner` 1000×220: bảng tên chương ruy băng vàng-tím (khác TitleBanner popup: dáng bảng treo có dây), 9-slice ngang; + `ChapterProgressTrack` 700×56 và `ChapterProgressFill` 700×56 (9-slice ngang lề 28).

## N4 · Trước màn & Loading
- `GoalCard` 320×360: thẻ mục tiêu dọc nhung tím viền vàng, nửa trên có hốc tròn lớn cho icon mục tiêu, nửa dưới lõm cho chữ (9-slice dọc).
- `LevelBadge` 300×300: huy chương vàng lớn có lòng đỏ trống (Claude ghi "MÀN 09").
- `LoadingTrack` 900×80 + `LoadingFill` 900×80: rãnh nhung lõm viền vàng + dải vàng óng có vệt sáng (9-slice ngang lề 40).
- `PlayButtonXL` 900×240: biến thể lớn của Primary (ngọc lục bảo), **có hốc tròn bên trái chứa tam giác play vàng vẽ liền** — dùng cho nút CHƠI ở Home/Trước màn. Đủ Normal/Pressed.

## N5 · Hero bổ sung (512², cùng bộ 15a)
`HeroRecord` (vương miện vàng có đá đỏ + tia sáng), `HeroOffline` (chuông cửa hàng/bảng hiệu nghiêng có dấu đứt kết nối, không dùng biểu tượng wifi thương hiệu).

## Figma & xuất
- Trang "Suit Merge · Asset xuất Unity", 07A: frame `Components · N · Velvet v3 màn chính` đặt **ngay dưới `Components · M`** (cùng x, chỉ tăng y). Tên component: `Nav/Velvet/Bar|TabActive|IconShop|IconHome|IconCollection`, `Currency/Velvet/Pill|Coin|Plus`, `Map/Velvet/Background|Node (State=Done/Current/Open/Locked)|Stars (Fill=On/Off)|Milestone|AvatarPin|ChapterBanner|ChapterTrack|ChapterFill`, `PreLevel/Velvet/GoalCard|LevelBadge`, `Loading/Velvet/Track|Fill`, `Button/Velvet/PlayXL (State=Normal/Pressed)`, `Hero/Velvet/Record|Offline`.
- Frame duyệt `Đợt 15b · Velvet v3` ở trang backlog, mục A (07B), dưới Đợt 15a: thanh điều hướng ghép thử 3 trạng thái tab; ô số dư "12.540" ở 260×70; một đoạn bản đồ 500×1080 có 8 node đủ trạng thái + 1 milestone + avatar pin + banner chương; thẻ mục tiêu ×2; loading bar 60%; PlayXL có chữ "CHƠI".
- PNG → `Assets/_Game/ArtV4/Images/Velvet/` tên = tên slot (`NavBar.png`, `NavTabActive.png`, `NavIconShop.png`…, `CurrencyPill.png`, `CurrencyCoin.png`, `PlusButton.png`, `MapBackground.png`, `LevelNodeDone/Current/Open/Locked.png` (ghi đè), `LevelStars.png`, `LevelStarsEmpty.png`, `MilestoneNode.png`, `AvatarPin.png`, `ChapterBanner.png`, `ChapterTrack.png`, `ChapterFill.png`, `GoalCard.png`, `LevelBadge.png`, `LoadingTrack.png`, `LoadingFill.png`, `ButtonPlayXL.png`, `ButtonPlayXLPressed.png`, `HeroRecord.png`, `HeroOffline.png`). Master `ArtV4/Velvet/Masters/`. Báo cáo + border 9-slice + `REVIEW.png` ở `ArtV4/Export/DOT15B/`. Không commit git. **Dừng chờ Claude duyệt.**

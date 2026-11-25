# Codex — Đợt 16 · Velvet: VẼ LẠI bộ 15a + 15b theo ĐÚNG phong cách đã chốt + bộ gameplay mới (25/11/2026)

## Vì sao làm lại
Chủ dự án duyệt màn ghép và kết luận: art Đợt 15a/15b (nhung tối, vàng chạm khắc cổ điển, vân vải, ánh sáng sân khấu "tranh vẽ thật") **lệch phong cách** với art đã chốt trước đó và với nền màn. Nút, chữ, coin, thanh điều hướng không ăn khớp với nền tím sáng; một số asset bị kéo giãn méo.

## PHONG CÁCH CHUẨN (bắt buộc) — "casual cartoon bóng bẩy"
Lấy đúng các ảnh đã duyệt làm mẫu, đặt cạnh khi tạo ảnh và so trước khi xuất:
`Assets/_Game/ArtV4/Images/CommonUndo.png`, `swapPieces.png`, `hammer.png`, `joker.png` (icon booster) · `ShopCoin3.png`, `ShopCoin6.png` (rương vàng) · `CommonVictory.png` (cúp + kèn + ruy băng "CHIẾN THẮNG") · `ShopGift.png`, `coin.png` · nền `CommonBackground.png`.
Đặc điểm phải giữ:
- Khối **đơn giản, chunky, bo tròn**, ít chi tiết nhỏ; đọc rõ ở cỡ 48 px.
- **Viền ngoài tối dày** (tím/nâu đậm, ~3–5% cạnh ngắn), đều nét.
- Đổ bóng kiểu **cel-shading 2–3 tông** + gradient mượt, **một vệt highlight trắng bóng** phía trên-trái; không texture vải/gỗ/kim loại thật, **không hoa văn chạm khắc, không filigree, không đá quý nhỏ li ti**, không ánh sáng điện ảnh.
- Bảng màu sáng, bão hòa, khớp nền: tím **#7B2CBF / #5A1E8C / #9D4EDD**, hồng-tím ruy băng **#C03BE0**, vàng **#FFC83D / #F59E0B** viền nâu cam **#B45309**, xanh lục nút **#22C55E → #15803D**, đỏ **#EF4444 → #B91C1C**, kem **#FFF4D6**.
- Ruy băng tiêu đề kiểu `CommonVictory.png` (dải hồng-tím, đuôi gấp, phẳng bóng), **không** ruy băng nhung đỏ.
Bất kỳ ảnh nào trông "tranh sơn dầu / hiện thực / cổ điển" → loại, vẽ lại.

## Chống kéo giãn méo (lỗi đợt trước)
- Nút: **không có hốc icon nướng sẵn trong art** (hốc bị nén khi nút ngắn). Nút = thân 9-slice sạch; icon coin/₫/play là ảnh riêng Claude đặt lên.
- Mọi asset 9-slice: góc nằm trọn trong lề, **phần giữa đồng màu hoàn toàn** (không vệt sáng giữa, không chi tiết giữa) để giãn ngang 2–4 lần không lộ.
- Asset không giãn (icon, hero, huy chương, node bản đồ) xuất đúng tỉ lệ dùng, Claude không resize lệch tỉ lệ.

## A · Vẽ lại bộ 15a/15b (giữ nguyên TÊN slot, KÍCH THƯỚC master, ID component; chỉ thay art)
1. Nút `Primary` (xanh lục), `Buy` (vàng, **bỏ hốc**), `Secondary` (tím nhạt #A855F7 viền tím đậm — vẫn phải khác Primary về dáng: Primary bo tròn viên thuốc cao hơn, Secondary hình chữ nhật bo góc vừa, thấp hơn), `Danger` (đỏ) × Normal/Pressed/Disabled. `ButtonPlayXL` (xanh lục, không hốc).
2. `TitleBanner` = ruy băng hồng-tím kiểu CHIẾN THẮNG; `PopupFrame` = khung tím #6D28D9 lòng #4C1D95 viền vàng dày bo tròn, **không hoa văn góc**; `InsetPanel` lõm tím đậm; `Divider` đơn giản; `DimVignette` giữ.
3. Bộ `Tutorial*` (khay, mũi tên, huy hiệu, gợn, nổ, tích, X) và 6 `Hero*` + `HeroRecord`, `HeroOffline` vẽ lại cùng phong cách cúp/rương.
4. `NavBar` + `NavTabActive` + 3 `NavIcon*`: thanh tím bóng viền vàng **phẳng, cao vừa** (master 1080×220, 9-slice ngang), tab active = ô vàng bo tròn nổi nhẹ, **không bục nhô cao**. Icon tab cùng phong cách rương vàng.
5. `CurrencyPill` (viên tím đậm bóng viền vàng, giữa đồng màu, 9-slice), `CurrencyCoin` = **dùng đúng `coin.png` đã duyệt** (không vẽ coin mới), `PlusButton` xanh lục.
6. Bản đồ: `MapBackground` (cùng tông nền `CommonBackground`: tím sáng, rèm, cột, **đường đi vàng kem đơn giản**), `LevelNode*` 4 trạng thái (đĩa tròn chunky: vàng/xanh lục phát sáng/tím/xám có khóa), `LevelStars`, `MilestoneNode`, `AvatarPin`, `ChapterBanner`, `ChapterTrack/Fill`.
7. `GoalCard`, `LevelBadge`, `LoadingTrack/Fill`, `BrandLogo` (logo chữ SUIT MERGE cartoon dày viền nâu kiểu chữ "CHIẾN THẮG", đúng chính tả).

## B · Bộ GAMEPLAY mới (chủ dự án yêu cầu sửa bố cục chơi)
- `HudPanel` 1000×200 **thấp gọn** (thay bảng điểm hiện quá to): viên tím bóng viền vàng, chia 3 ngăn lõm: [Màn] [Điểm] [Mục tiêu], 9-slice ngang. Kèm `HudChip` 300×120 (ngăn lõm rời).
- `BoardPanel` 936×936 9-slice: khay tím đậm có viền vàng dày + bóng đổ ngoài rõ để **tách khỏi nền**.
- `CellEmpty` 400×400: ô lõm **sáng hơn nền khay một bậc** (#3B1366 lòng, viền trong #8B5CF6 sáng) để ô nổi rõ, không chìm; `CellVoid` giữ tối.
- `BoosterTile` + `Pressed` + `Selected` + `Disabled` 300×300: **nút vuông bo tròn dày như phím game** (thân tím #8B5CF6→#6D28D9, viền vàng, mặt lõm nhẹ chứa icon, đáy dày 3D), Selected viền xanh lục phát sáng. `BadgeCount` tròn đỏ viền trắng; `BadgeLock` tròn xám có ổ khóa.
- `HandStation` 9-slice: khay giữ lá đang cầm cùng chất liệu khay bàn.

## Figma & xuất
- Thay art **trong chính các component 15a (Components · M) và 15b (Components · N)** — giữ ID để màn đã ghép tự cập nhật. Bộ B: component `Game/Velvet/HudPanel|HudChip|BoardPanel|Cell (State=Empty/Void)|BoosterTile (State=Normal/Pressed/Selected/Disabled)|BadgeCount|BadgeLock|HandStation` trong frame mới `Components · O · Velvet gameplay` ngay dưới Components · N (chỉ tăng y).
- Frame duyệt `Đợt 16 · Velvet restyle` (backlog, mục A, dưới 15b): **đặt từng asset mới cạnh ảnh mẫu phong cách** (booster icon, rương, cúp) trên nền `CommonBackground`; popup mẫu; nút 4 loại ở 360×64 và 200×56 (chứng minh không méo); một bàn chơi 5×5 mẫu có HUD gọn + dock 4 booster.
- PNG → `Assets/_Game/ArtV4/Images/Velvet/` ghi đè đúng tên cũ; slot mới: `HudChip.png`, `BadgeLock.png`. Báo cáo + border + REVIEW: `ArtV4/Export/DOT16/`. Không commit git, không sửa trang Bài cuối kì. **Dừng chờ Claude duyệt.**

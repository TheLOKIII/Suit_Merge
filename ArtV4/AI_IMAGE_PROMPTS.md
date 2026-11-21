# Suit Merge v6 — Prompt ảnh AI

Độ phân giải là kích thước nguồn, trước khi xuất sprite. Các câu được ghi “tái tạo” dùng để dựng lại khi kho không giữ nguyên văn prompt đã chạy. Bộ bài, chất, rank, viền, ô bàn, chữ HUD và lớp phủ cần chỉnh sửa vẫn dùng vector hoặc text.

**Prompt chủ đạo v5 (nguyên văn)**

> Polished casual mobile game 2.5D asset, slight three-quarter view, top-left illumination, thick dark warm outline, soft contained shadow, readable at 64px, no lettering, no digits, no UI panel, transparent background, tight centered square composition. Currency icon family for Suit Merge.

**Prompt chỉnh vật liệu booster v5 (nguyên văn)**

> Edit this supplied Suit Merge game icon. Preserve EXACT outer silhouette, component count, layout, pose, camera, orientation, object proportions and negative space of the source. Change ONLY surface materials/colors. Same polished casual game art with slight 3/4 view, light from upper left, thick dark colored outline, rounded dimensional volume, soft shadow. One centered icon, crisp readable at 64px, transparent background with original padding, 1024px square, no text, no additional objects. No redesign, no new ornament silhouette. Theme materials:

## Nền

Câu lệnh chung để xuất lại: “Upscale the exact supplied background proportionally from 852×1846 to 1495×3240. Preserve composition, hue, contrast, seal placement and the quiet gameplay area. Do not redraw, add objects, introduce lettering or crop.” Giữ khung component 500×1080 và node ID khi thay fill. Figma có thể xuất khung ở @3x, nhưng kích thước xuất không phản ánh kích thước nguồn.

| Component | Nguồn | Theme | Prompt hoặc tư liệu gốc |
|---|---:|---|---|
| Art/Velvet/Background/Home | 852×1846 | Velvet Night | Curtain-framed enchanted purple hall, plush grape floor, warm gold star and corner ornaments, quiet dark central 85%. Xem [prompt nền gốc](v8-prompts.md). |
| Art/Velvet/Background/Gameplay | 852×1846 | Velvet Night | Tái tạo từ QuietBG.png: muted deep plum card theatre, subtle curtains at the edges, matte quiet board area, no foreground ornament. |
| Art/Ink/Background/Home | 852×1846 | Thủy Mặc | Cozy ink-painting scholar pavilion by a jade lake, bamboo, paper lanterns, rounded wooden arch, faded parchment center; red seals only at outer corners. |
| Art/Ink/Background/Gameplay | 852×1846 | Thủy Mặc | Dùng chung nguồn Home; giữ nguyên khoảng trống giữa cho bàn và HUD. |
| Art/Neon/Background/Home | 852×1846 | Midnight Neon | Cartoon futuristic arcade hall, plum-blue machines, cyan edge tubes, magenta canopy, quiet deep navy center, subtle hex floor at bottom. |
| Art/Neon/Background/Gameplay | 852×1846 | Midnight Neon | Dùng chung nguồn Home; giữ nguyên khoảng trống giữa cho bàn và HUD. |

Nguồn Figma theo thứ tự bảng: `482:60304`, `482:60306`, `482:60308`, `482:60310`, `482:60312`, `482:60314`. Prompt nền Ink/Neon nguyên văn ở [production-prompts.json](production-prompts.json), khóa `background`.

## Booster

Dùng prompt chỉnh vật liệu ở trên cho Ink và Neon. Nguồn Velvet lấy từ gói production, các file 512 là bản xuất.

| Component | Nguồn | Theme | Chủ thể hoặc biến thể vật liệu |
|---|---:|---|---|
| Booster/Velvet/Undo | 1254×1254 | Velvet Night | Tái tạo: single broad curling back arrow, gold face and aubergine inlay. |
| Booster/Velvet/Swap | 1254×1254 | Velvet Night | Two ivory pieces, one single and one joined pair, with two broad circular gold arrows. |
| Booster/Velvet/Hammer | 1312×1199 | Velvet Night | Chunky gold mallet at 45°, aubergine grip, head upper left. Xem [prompt Hammer](v5-image-prompts.md). |
| Booster/Velvet/Joker | 1199×1312 | Velvet Night | Ivory card with purple and gold jester mask and two-bell cap, no suit or rank. |
| Booster/Ink/Undo | 1254×1254 | Thủy Mặc | Giữ dáng Undo Velvet; bamboo, red lacquer, ivory jade. |
| Booster/Ink/Swap | 1254×1254 | Thủy Mặc | Giữ dáng Swap Velvet; bamboo, red lacquer, ivory jade. |
| Booster/Ink/Hammer | 1254×1254 | Thủy Mặc | Giữ dáng Hammer Velvet; bamboo, red lacquer, ivory jade. |
| Booster/Ink/Joker | 1254×1254 | Thủy Mặc | Giữ dáng Joker Velvet; bamboo, red lacquer, ivory jade. |
| Booster/Neon/Undo | 1254×1254 | Midnight Neon | Giữ dáng Undo Velvet; charcoal glass, pearl ceramic, cyan-violet inlay. |
| Booster/Neon/Swap | 1254×1254 | Midnight Neon | Giữ dáng Swap Velvet; charcoal glass, pearl ceramic, cyan-violet inlay. |
| Booster/Neon/Hammer | 1254×1254 | Midnight Neon | Giữ dáng Hammer Velvet; charcoal glass, pearl ceramic, cyan-violet inlay. |
| Booster/Neon/Joker | 1254×1254 | Midnight Neon | Giữ dáng Joker Velvet; charcoal glass, pearl ceramic, cyan-violet inlay. |

## Shop dùng chung

Áp dụng prompt chủ đạo. Mô tả từng chủ thể dưới đây là câu lệnh tái tạo, đối chiếu trực tiếp với master hiện có trong `V5/Masters`.

| Component | Nguồn | Theme | Chủ thể |
|---|---:|---|---|
| Art/Shared/Shop/Coin1 | 1254×1254 | Dùng chung | One gold coin at a slight tilt. |
| Art/Shared/Shop/Coin2 | 1254×1254 | Dùng chung | Small tight stack of gold coins. |
| Art/Shared/Shop/Coin3 | 1254×1254 | Dùng chung | Several gold coins with one upright foreground coin. |
| Art/Shared/Shop/Coin4 | 1254×1254 | Dùng chung | Fuller mound of gold coins and two short stacks. |
| Art/Shared/Shop/Coin5 | 1254×1254 | Dùng chung | Large rounded pile of gold coins with broad readable highlights. |
| Art/Shared/Shop/Coin6 | 1254×1254 | Dùng chung | Largest gold coin bundle, strong centered shape and compact edges. |
| Art/Shared/Shop/Combo1 | 1254×1254 | Dùng chung | Small coin-and-booster reward bundle. |
| Art/Shared/Shop/Combo2 | 1254×1254 | Dùng chung | Medium coin-and-booster reward bundle. |
| Art/Shared/Shop/Combo3 | 1254×1254 | Dùng chung | Large coin-and-booster reward bundle with greater visual volume. |
| Art/Shared/Shop/Combo4 | 1254×1254 | Dùng chung | Largest premium coin-and-booster reward bundle. |
| Art/Shared/Shop/NoAds | 1254×1254 | Dùng chung | Readable small no-ads illustration; use approved silhouette, without words. |
| Art/Shared/Shop/Gift | 1254×1254 | Dùng chung | Wrapped reward gift with a chunky ribbon and distinct silhouette. |
| Art/Shared/Shop/HeroRays | 1254×1254 | Dùng chung | Soft gold radial rays on alpha, strongest at the center, fade toward the edges; no chest, object or text. |

## Băng, Đá, Bom

| Component | Nguồn | Theme | Chủ thể hoặc prompt |
|---|---:|---|---|
| Art/Velvet/Ice2 | 1254×1254 | Velvet Night | Two-layer translucent cyan ice rim with two large attached corner clusters and an empty center. |
| Art/Velvet/Ice1 | 1254×1254 | Velvet Night | Single fractured ice rim, empty center, keep rank and suit corners readable. |
| Art/Velvet/Stone3 | 1254×1254 | Velvet Night | Rounded slate-lavender stone, broad clean faces, clear intact state. |
| Art/Velvet/Stone2 | 1254×1254 | Velvet Night | Same stone with one broad branching crack and two clear remaining portions. |
| Art/Velvet/Stone1 | 1254×1254 | Velvet Night | Same rounded square, deep amber Y seam and near-break state. |
| Blocker/Velvet/BombDanger | 336×352, PNG overlay | Velvet Night | Small cartoon fuse and blank counter badge over one corner; keep the underlying card readable and the countdown editable. |
| Blocker/Ink/Ice1–2, Stone1–3, BombDanger | Vector trong Figma; ảnh tham chiếu production | Thủy Mặc | Warm parchment, jade and honey wood; preserve hollow ice, obvious stone damage and a separate countdown. |
| Blocker/Neon/Ice1–2, Stone1–3, BombDanger | Vector trong Figma; ảnh tham chiếu production | Midnight Neon | Midnight glass and restrained cyan accents; preserve hollow ice, obvious stone damage and a separate countdown. |

Xem câu lệnh gốc cho [Băng và Đá](Revision3/BlockerRefinement/prompts.json), [Bom](Revision3/ReviewPackage/prompts.json) và [vật liệu Ink/Neon](production-theme-prompts.json). Kích thước v5 được đối chiếu với [audit ảnh nguồn](V5/QA/source-image-audit.json).


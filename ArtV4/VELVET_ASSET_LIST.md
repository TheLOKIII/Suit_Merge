# Suit Merge — Danh sách asset Velvet Night (v1 · 21/11/2026)

> Theme đầu tiên, làm 100% trước khi nhân sang Thủy Mặc / Midnight Neon. Nguồn chuẩn: Figma page "Bài cuối kì" (`0:1`). Đích Unity: `Assets/_Game/ArtV4/Images/Velvet/` + `ArtV4/Data/Velvet/*.asset`.
> Người lập: Claude (PM/Dev). Người tạo ảnh: Codex. Người duyệt cuối: Trọng.

## 0. Phát hiện chính (đọc trước)

1. **Art Velvet trong Figma đã gần đủ**; slot runtime `ArtV4/Data/Velvet/Theme.asset` cũng đã được gán sprite. **Nhưng `Game.unity` vẫn chạy bộ Classic v2** (`Data/Theme/*.asset`, `Assets/_Game/Images/`). Bộ Velvet mới chỉ hiện trong scene `ArtV4Preview.unity`.
   → Nút thắt hiện tại là **Dev (nối theme vào runtime)**, không phải thiếu ảnh. Việc này Claude làm (mục 9).
2. Một số slot Velvet đang **mượn sprite Classic v2**: `fx-flash`, `fx-edge`, 4 badge chất, `hand-pair-h/v`, `rotate-arrow`. Đây là phần art thật sự còn thiếu.
3. Nhiều ảnh runtime đang là **master cỡ lớn** (booster 1254–1312px, `coin.png` 1536×1024, `VelvetHomeHero` 1536×1024) → nặng bộ nhớ, sai kế hoạch "runtime sprite tối ưu từ master".
4. Nền `CommonBackground.png` chỉ **852×1846** (mục tiêu 1500×3240).

Ký hiệu trạng thái: ✅ đạt · ⚠️ có nhưng cần sửa/tối ưu · 🔁 đang mượn Classic, phải làm mới · ❌ chưa có.
Người làm: **CX** = Codex (tạo/sửa ảnh, Figma, export) · **CL** = Claude (Unity, code, kiểm tra).

## 1. Tiêu chí đạt chung (mọi asset ảnh)

| # | Tiêu chí | Cách kiểm |
|---|---|---|
| T1 | PNG RGBA, nền trong suốt thật (không ô cờ giả, không nền trắng) | Đọc kênh alpha: 4 góc = 0 |
| T2 | Không viền halo trắng/đen quanh vật thể | Phóng to 400% trên nền tối và nền sáng |
| T3 | Padding quanh vật thể 6–10% mỗi cạnh, vật thể căn giữa | Đo bounding box alpha > 0 |
| T4 | Cùng ngôn ngữ hình với banner chiến thắng đã duyệt (`casual-v6-victory-header.png`): 2.5D casual, sáng từ trên-trái, viền tối ấm dày, bóng mềm | So cạnh nhau trên 1 bảng |
| T5 | Đọc rõ ở kích thước hiển thị thật (icon booster 64px, chất 28–32px, FX 84px) | Xuất thu nhỏ, xem trên màn chơi |
| T6 | Không chữ, không số bake vào ảnh (rank, đếm bom, giá, điểm là TMP/text) | Kiểm bằng mắt |
| T7 | Kích thước runtime theo bảng mục 8, master lưu riêng | So pixel |
| T8 | Có component trong Figma đúng quy ước `<Nhóm>/Velvet/<Tên>`, state bằng variant | Tra Figma |
| T9 | Import Unity: Sprite (2D and UI), PPU 100, alpha is transparency, nút/panel co giãn có 9-slice border | Inspector |
| T10 | Hiển thị đúng trong `ArtV4Preview.unity` và (sau mục 9) trong `Game.unity` | Chụp màn hình Play mode |

## 2. Lá bài & chất (CardTheme)

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| C1 | Mặt bài thường | `Card/Velvet/Number/*`, variant `Suit×Tier` (35 · `451:50382`) | `CardFace.png` 200×200 | ✅ | — | |
| C2 | Mặt bài J/Q/K | `Card/Velvet/Royal/*` | `RoyalFace.png` 200×200 | ✅ | — | |
| C3 | Bóng bài | atlas 26 | `CardShadow.png` | ✅ | — | |
| C4 | 4 chất H/D/C/S (men bóng) | `Suit/Velvet/*` | `SuitH/D/C/S.png` 160×160 | ✅ | Kiểm T5 ở 28px | CL |
| C5 | Lá Ace (sự kiện) | `Card/Special/Ace` | ❌ không có slot | ❌ | Export + thêm slot/hiệu ứng Ace | CX+CL |
| C6 | Lưng bài ấm/lạnh (Lá úp) | `Art/Common/backWarm/backCool` | `backWarm/backCool.png` 336×352 | ✅ | — | |
| C7 | Rank font | — | `Baloo2-Bold SDF` | ⚠️ | Art Bible cũ ghi Abril Fatface cho Velvet; chốt 1 font | Trọng |

## 3. Bàn, ô, tay bài

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| B1 | Khung bàn 5×5 / 4×4 | 11 · Velvet bàn chơi (ảnh phẳng) | Classic `board-panel.png` | 🔁 | Dựng component `UI/Velvet/BoardPanel` 9-slice, export | CX |
| B2 | Ô trống | — | Classic `cell-empty.png` | 🔁 | `UI/Velvet/Cell` State=Empty | CX |
| B3 | Ô không tồn tại / khóa | — | Classic `cell-locked.png` | 🔁 | `UI/Velvet/Cell` State=Locked | CX |
| B4 | Khối đôi ngang/dọc (khung tay) | — | Classic `hand-pair-h/v.png` | 🔁 | `UI/Velvet/HandPair` H/V | CX |
| B5 | Mũi tên xoay khối đôi (**cung 4:1**, runtime 320×80, hiển thị 160×40 × 2) | `FX/Velvet/RotateArc` (Đợt 0b); icon vuông `FX/Velvet/RotateArrow` `544:61510` chỉ để dự phòng | Classic `rotate-arrow.png` 320×80 | 🔁 | **Đợt 0b** | CX |
| B6 | Khung "Up next" | — | Classic `up-next-card.png` | 🔁 | `UI/Velvet/NextFrame` | CX |
| B7 | Ngón tay hướng dẫn | — | Classic `hand-pointer.png` | 🔁 | Icon ảnh AI | CX |

## 4. Booster (ArtV4ThemeData.boosters + state)

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| K1 | Undo | `Booster/Velvet/Undo` / `Icon/Velvet/Undo` | `CommonUndo.png` 1254² | ⚠️ | Xuất runtime 256²; giữ master | CX |
| K2 | Swap | `Art/Common/swapPieces` | `swapPieces.png` 1254² | ⚠️ | Như K1 | CX |
| K3 | Hammer | `Art/Common/hammer` | `hammer.png` 1312×1199 | ⚠️ | Như K1, ép vuông | CX |
| K4 | Joker | `Art/Common/joker` | `joker.png` 1199×1312 | ⚠️ | Như K1, ép vuông | CX |
| K5 | 8 trạng thái nút booster | variant `State=Available…Cancel` (10 · `323:40274`) | ❌ | ❌ | Dựng bằng layer chung (khung + badge số + khóa), không gen ảnh từng state | CX+CL |

## 5. Blocker & ô ấn

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| X1 | Đá HP3/2/1 | `Blocker/Common/Stone3/2/1` | `stone3/2/1Final.png` 336×352 | ✅ | — (P0, L16) | |
| X2 | Băng 2/1 lớp (overlay rỗng giữa) | `Blocker/Common/Ice2/1` | `ice2Readable / ice1ReadableFinal.png` | ✅ | Xác nhận đã bỏ lá 10♠ cố định (G1) | CL |
| X3 | Bom thường / nguy hiểm | `Blocker/Common/BombSafe/BombDanger` | `bomb.png`, `VelvetBombSafe.png` | ✅ | Số đếm là TMP | |
| X4 | Ô ấn 4 chất | `Blocker/Sigil/H/D/C/S` | `VelvetSigilH/D/C/S.png` | ✅ | — | |
| X5 | Mảnh vỡ đá / băng (particle) | 21 · Giai đoạn vỡ (ảnh phẳng) | ❌ | ❌ | 3 texture mảnh 128² (đá, băng, bụi) | CX |
| X6 | Icon mục tiêu "phá blocker" | — | ❌ | ❌ | Icon 128² | CX |

## 6. HUD, nút, popup (UiTheme + ArtV4ThemeData)

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| U1 | Nút Primary/Secondary/Gold | `Type×Size×State` (36 · `456:54626`) | `ButtonPrimary/Secondary/Gold.png` 840×160 | ⚠️ | Thiếu state Pressed/Disabled; `buttonPurple` đang trùng Secondary; thêm Danger | CX |
| U2 | Panel HUD | atlas 26 | `HudPanel.png` 1000×260 | ✅ | Đặt 9-slice | CL |
| U3 | Thân popup | atlas 26 | `PopupBody.png` 1000×900 | ✅ | Đặt 9-slice | CL |
| U4 | Progress track/fill | atlas 26 | `ProgressTrack/Fill.png` | ✅ | — | |
| U5 | Nút Pause | `Icon/Velvet/Pause` | `PauseFace.png` | ✅ | — | |
| U6 | Icon Home/Settings/Sound/Play | `Icon/Velvet/*` | `CommonHome/Settings.png` 1254² | ⚠️ | Xuất runtime 128² | CX |
| U7 | Icon điều hướng Shop/Collection | `UI/Navigation/Velvet/*` | `shop.png` 1312×1199, `collection.png` | ⚠️ | Xuất runtime 128² | CX |
| U8 | Icon coin | `Art/Common/coin` | `coin.png` **1536×1024** | ⚠️ | Làm lại vuông 256² | CX |
| U9 | Icon mục tiêu điểm | — | đang dùng `coin.png` | 🔁 | Icon riêng (ngôi sao/điểm) | CX |
| U10 | Ribbon/banner tiêu đề popup | `Art/Velvet/Ribbon` | Classic `popup-title.png` | 🔁 | Export Ribbon 9-slice | CX |
| U11 | Banner thắng / thua | `CommonVictory`, `defeatHeader` | 1774×887 | ✅ | — | |
| U12 | Toggle on/off | `toggle` (v3) | ❌ | ❌ | `UI/Velvet/Toggle` State=On/Off | CX |
| U13 | Level node (khóa/mở/đang/xong) | `level-node` (v3) | ❌ | ❌ | 4 state | CX |

## 7. Nền, thương hiệu, Home

| ID | Asset | Figma | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|---|
| G1 | Nền gameplay | `Art/Velvet/Background/Gameplay` | `CommonBackground.png` **852×1846** | ⚠️ | Upscale/tạo lại **1500×3240**, giữ bố cục (G2 cũ) | CX |
| G2 | Nền Home | `Art/Velvet/Background/Home` | ❌ | ❌ | Như G1 | CX |
| G3 | Logo | `Art/Common/logoFrame` | `logoFrame.png` 840×460 | ✅ | — | |
| G4 | Ảnh Home hero | `Art/Velvet/Hero` / `HomeDiorama` | `VelvetHomeHero.png` 1536×1024 | ⚠️ | Xuất runtime ≤1024 rộng | CX |
| G5 | Avatar nam/nữ | `UI/Velvet/Avatar*` | ❌ | ❌ | Export 256² | CX |
| G6 | Ảnh preview theme (Shop/Collection) | `Art/Velvet/ThemePreview` | ❌ | ❌ | Export 300×540 | CX |

## 8. Texture hiệu ứng (FxTheme) — phần "hiệu ứng" của theme

| ID | Asset | Unity hiện tại | TT | Việc cần làm | Ai |
|---|---|---|---|---|---|
| F1 | Ring / Glow / Spark / Rays | Velvet 200² | ✅ | Kiểm additive trên nền tím | CL |
| F2 | Flash toàn màn | Classic `fx-flash.png` | 🔁 | Texture Velvet tím-vàng 256² | CX |
| F3 | Edge glow (cảnh báo bàn đầy) | Classic `fx-edge.png` | 🔁 | 9-slice viền vàng-đỏ | CX |
| F4 | 4 badge hiệu ứng chất (♦×3, ♣ spawn, ♠ 3×3, ♥ +N) | Classic `badge-red/pink/blue/dark` | 🔁 | 4 badge men bóng viền vàng 128², chữ/số bằng TMP | CX |
| F5 | 6 overlay ô (valid/merge/spade/club/hint/invalid) | Velvet 200² | ✅ | — | |
| F6 | Mảnh/sao bay khi merge, coin bay | ❌ | ❌ | Sprite sheet nhỏ 4–8 frame 128² | CX |
| F7 | Hiệu ứng Ace (+100.000) | ❌ | ❌ | Burst vàng + rays lớn 512² | CX |

> Hiệu ứng chuyển động (timing, easing, particle system, shake) là **code/prefab Unity** do CL làm, dựa trên timeline 23 · Velvet (`347:45308`). Codex chỉ cung cấp texture.

## 9. Việc Dev (Claude) để asset Velvet thật sự lên game

| ID | Việc | Điều kiện xong |
|---|---|---|
| D1 | Cho `Game.unity` dùng `ArtV4/Data/Velvet/Theme.asset` thay `Data/Theme/*` (theme switcher runtime) | Play `Game.unity` thấy bài, nút, nền Velvet |
| D2 | Thêm slot còn thiếu: board/cell, Ace, booster state, toggle, level node, avatar | Không còn sprite Classic trong Velvet |
| D3 | Import setting chuẩn (T9) + Sprite Atlas `Velvet` | 1 atlas, draw call giảm |
| D4 | Hiệu ứng 4 chất + Ace theo timeline 23 | So video với timeline, đúng ms |

## 10. Thứ tự đợt

| Đợt | Nội dung | Kết thúc khi |
|---|---|---|
| **0** | **B5 mũi tên xoay** — thử trọn quy trình Codex tạo ảnh → Figma component → export → Unity | Đạt T1–T10 trên 1 asset |
| 1 | Tối ưu runtime ảnh đang quá cỡ: K1–K4, U6–U8, G4 (không gen mới) | File runtime đúng mục 8, master giữ |
| 2 | Thay toàn bộ 🔁: B1–B4, B6–B7, U9–U10, F2–F4 | Velvet không còn mượn Classic |
| 3 | Bổ sung ❌: C5, K5, X5–X6, U12–U13, G2, G5–G6, F6–F7 | Đủ slot |
| 4 | G1 nền 1500×3240 | — |
| song song | D1 → D4 (Claude) | `Game.unity` chạy Velvet hoàn chỉnh |

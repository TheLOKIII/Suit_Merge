# PROMPT CHO CODEX — Velvet · Đợt 0 · Mũi tên xoay khối đôi (B5)

> Giao bởi Claude (PM/Dev), 21/11/2026. Mục tiêu chính **không phải** cái icon mà là **thử trọn quy trình** tạo ảnh → Figma → export → Unity trên 1 asset, để biết quy trình có chạy được trước khi làm hàng loạt. Danh sách đầy đủ: `ArtV4/VELVET_ASSET_LIST.md`.

## Phạm vi được phép
- **Được ghi:** `ArtV4/Velvet/Masters/`, `Assets/_Game/ArtV4/Images/Velvet/`, và trên Figma file `bSfY039Oi20HAK9UP40ycW` page **"Bài cuối kì" (`0:1`)** chỉ trong frame mới nêu ở bước 3.
- **Không được:** sửa script `.cs`, scene, prefab, `.asset`, file `.meta`; không xóa/đổi tên node có sẵn trong Figma; không đổi page; không commit git.

## Bối cảnh
- Unity hiện gán slot `rotateArrow` của Velvet bằng ảnh Classic `Assets/_Game/Images/UI/rotate-arrow.png` → lạc phong cách.
- Icon hiện cạnh khối đôi khi người chơi xoay piece (4 trạng thái xoay, ngang/dọc). Kích thước hiển thị ~48–56px trên nền tím đậm của bàn.
- Chuẩn phong cách: `ArtV4/casual-v6-victory-header.png` (banner cúp/kèn đã duyệt) và 4 booster Velvet (`Assets/_Game/ArtV4/Images/` → `CommonUndo.png`, `swapPieces.png`, `hammer.png`, `joker.png`).

## Bước 1 — Tạo ảnh
Dùng prompt chủ đạo v5 (giữ nguyên văn) + chủ thể:

> Polished casual mobile game 2.5D asset, slight three-quarter view, top-left illumination, thick dark warm outline, soft contained shadow, readable at 64px, no lettering, no digits, no UI panel, transparent background, tight centered square composition. **Subject: a single chunky rotate arrow curving clockwise around an empty center (about 270° of a circle) with a broad rounded arrowhead, polished gold face with deep aubergine inlay groove, matching the Suit Merge Velvet Night booster icon family.**

- Tạo **3 phương án**, master **1024×1024**.
- Nếu công cụ **không xuất được alpha thật**: tạo trên nền đặc `#FF00FF`, tách nền, khử viền màu (defringe/decontaminate). **Ghi rõ đã dùng cách nào** — đây là thông tin quan trọng nhất của Đợt 0.
- Lưu cả 3: `ArtV4/Velvet/Masters/FXRotateArrow_v1.png`, `_v2.png`, `_v3.png`.

## Bước 2 — Tự kiểm và chọn 1
Chọn phương án đạt nhiều tiêu chí nhất (xem `VELVET_ASSET_LIST.md` mục 1):
- T1: 4 góc alpha = 0; T2: không halo khi đặt trên nền `#2A1235` và `#F5EBDD`;
- T3: padding 6–10% mỗi cạnh; T4: cùng nét với 4 booster Velvet; T5: thu về 48px vẫn đọc ra "xoay";
- T6: không chữ/số. Mũi tên phải **một chiều rõ ràng** (thuận kim đồng hồ), không nhầm với icon Undo (Undo cong ngược chiều, chỉ ~180°).

Đổi tên bản được chọn thành `ArtV4/Velvet/Masters/FXRotateArrow_master.png`.

## Bước 3 — Figma (nguồn chuẩn)
Trên page `0:1`, trong section **05 · Blocker, hiệu ứng, chuyển động** (`531:39782`), tạo frame mới **"41 · Velvet / Đợt 0 — Mũi tên xoay"**, đặt ở chỗ trống, không chồng frame khác. Bên trong:
1. Component **`FX/Velvet/RotateArrow`**, khung 128×128, image fill = master (fit), giữ alpha.
2. Bảng so sánh: icon cũ Classic `rotate-arrow.png` | icon mới, mỗi cái ở 128px và 48px, trên nền `#2A1235` và `#F5EBDD`.
3. Một mock nhỏ: khối đôi Velvet (dùng instance lá bài có sẵn) + icon 48px ở vị trí xoay.
4. Text ghi chú: phương án chọn, cách tách nền, kích thước nguồn.

## Bước 4 — Export sang Unity
- Export **từ component Figma** `FX/Velvet/RotateArrow` ra PNG **128×128** (và bản @2x 256×256), không lấy thẳng từ master.
- Lưu: `Assets/_Game/ArtV4/Images/Velvet/FXRotateArrow.png` (128) và `FXRotateArrow@2x.png` (256).
- **Không** tạo `.meta`, **không** gán vào `FX.asset` — Claude làm phần Unity.

## Bước 5 — Báo cáo (bắt buộc, ngắn)
1. Công cụ tạo ảnh có xuất alpha thật không? Nếu không, cách tách nền và kết quả kiểm halo.
2. Ảnh chụp frame 41 (get_screenshot).
3. Đường dẫn + kích thước pixel 5 file (3 phương án, master, 2 export) và kết quả đo T1, T3.
4. Thời gian và số lần gọi tạo ảnh đã dùng.
5. Vướng mắc / đề xuất sửa quy trình cho đợt hàng loạt.

Sau báo cáo: **dừng**, chờ Claude duyệt. Không tự làm asset khác.

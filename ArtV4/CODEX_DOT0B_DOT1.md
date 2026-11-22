# Codex — Velvet · Đợt 0b + Đợt 1 (22/11/2026)

> Đọc `ArtV4/CODEX_RULES_VELVET.md` trước. Làm 0b → dọn dẹp → Đợt 1, báo cáo 1 lần ở cuối.

## Đợt 0b — Cung mũi tên xoay khối đôi (B5, làm lại)

**Vì sao làm lại:** Unity (`HandView.cs`) không dùng icon vuông. Khi cầm khối đôi, game đặt **2 ảnh cung 160×40** (nhân `PairScale`), cách tâm khối 88: cung A phía trên (xoay 0°), cung B phía dưới (xoay 180°); khối dọc thì trái/phải (±90°). `preserveAspect = false` → ảnh phải đúng tỉ lệ **4:1**. Bản Classic hiện tại: `Assets/_Game/Images/UI/rotate-arrow.png` 320×80.

**Chủ thể (thêm vào prompt chủ đạo v5):**
> A single wide shallow arc arrow, like the top quarter of a circle seen from the front, spanning the full width, thick rounded gold body with a deep aubergine inlay groove, one broad rounded arrowhead at the RIGHT end pointing down and right (clockwise), the left end tapered and rounded. Wide horizontal composition, arc centered vertically with empty transparent space above and below. Matches the Suit Merge Velvet Night booster icon family.

- Từ ảnh vuông trả về: cắt dải ngang chứa cung, chuẩn hóa master **1280×320** (tỉ lệ 4:1, padding 8%).
- Figma: trong frame `41` (`544:61506`), thêm component **`FX/Velvet/RotateArc`** 320×80. Đổi tên frame thành `41 · Velvet / Đợt 0–0b — Mũi tên xoay`. **Giữ** `FX/Velvet/RotateArrow` (icon vuông), không xóa.
- Mock bắt buộc: khối đôi **ngang** (2 instance lá Velvet cạnh nhau) + 2 instance cung 160×40 ở trên (0°) và dưới (180°), cách tâm 88; khối đôi **dọc** + 2 cung xoay −90°/+90°. Nhìn vào phải hiểu ngay "chạm để xoay theo chiều kim đồng hồ".
- Export 1x **320×80** → `Assets/_Game/ArtV4/Images/Velvet/FXRotateArc.png` (file mới).

## Dọn dẹp
- Xóa **đúng** node SVG thử nghiệm 24×24 bạn đã upload lên page "Bài cuối kì" trong thread "Kết nối dự án Figma". Kiểm tra tên + ID trước khi xóa, ghi ID vào báo cáo.

## Đợt 1 — Xuất bản runtime cho ảnh đang quá cỡ (không tạo ảnh mới)

Unity đang dùng thẳng master 1–1,5k px cho icon hiển thị 42–64px → nặng bộ nhớ. Chỉ **xuất lại** từ component Figma đã có; không sửa hình.

| ID | File Unity hiện tại | Component Figma nguồn | Export (vuông, căn giữa, padding 8%) | Ghi vào |
|---|---|---|---|---|
| K1 | `CommonUndo.png` 1254² | `Icon/Velvet/Undo` (`302:42032`) | 256×256 | `ArtV4/Velvet/Export/CommonUndo.png` |
| K2 | `swapPieces.png` 1254² | `Art/Common/swapPieces` (`323:40328`) | 256×256 | `…/Export/swapPieces.png` |
| K3 | `hammer.png` 1312×1199 | `Art/Common/hammer` (`323:40277`) | 256×256 | `…/Export/hammer.png` |
| K4 | `joker.png` 1199×1312 | `Art/Common/joker` (`323:40280`) | 256×256 | `…/Export/joker.png` |
| U6 | `CommonHome.png`, `CommonSettings.png` 1254² | `Icon/Velvet/Home`, `Icon/Velvet/Settings` | 128×128 | `…/Export/CommonHome.png`, `CommonSettings.png` |
| U7 | `shop.png` 1312×1199, `collection.png` | `Art/Common/shop`, `Art/Common/collection` | 128×128 | `…/Export/shop.png`, `collection.png` |
| U8 | `coin.png` **1536×1024** | `Art/Common/coin` | 256×256 (cắt sát đồng xu rồi căn giữa) | `…/Export/coin.png` |
| G4 | `VelvetHomeHero.png` 1536×1024 | `Art/Velvet/Hero` | 1024×683 (giữ tỉ lệ, không vuông) | `…/Export/VelvetHomeHero.png` |

- Nếu component nguồn chứa ảnh có nền/khung khác với file Unity hiện tại, **dừng ở asset đó và ghi chú**, không tự chọn.
- Giữ **nguyên tên file** như cột "File Unity hiện tại" để Claude thay mà không mất liên kết.
- Không cần frame duyệt riêng cho Đợt 1; chỉ cần 1 ảnh ghép so sánh trước/sau ở kích thước hiển thị (64px cho K1–K4, 42px cho U6–U8) lưu `ArtV4/Velvet/Export/DOT1_compare.png`.

## Báo cáo
Theo mục 7 của file quy tắc: `ArtV4/Velvet/Export/DOT0B_DOT1_REPORT.txt`. Dừng, chờ Claude duyệt.

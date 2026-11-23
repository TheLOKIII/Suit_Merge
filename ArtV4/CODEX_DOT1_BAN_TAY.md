# Codex — Đợt 1 · Nhóm A: Bàn & tay × 3 theme (22/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` trước. Bảng đích trên Figma: `07A` › `A · Bàn & tay` (`580:61567`). Frame duyệt: `07B` (`580:61660`) › `Đợt 1 · <ngày> · Bàn & tay`.

## Bước 0 — Kiểm kê (bắt buộc, ghi vào báo cáo)
Với từng slot A1–A7 × 3 theme, tìm trên Figma cách phần tử đó **đang được vẽ trong màn đã duyệt**:
- Gameplay Velvet / Thủy Mặc / Neon trong section `01` (`345:44465`, `345:44467`, `345:44469`) và bàn mẫu trong `06` (frame 14 `353:46478`, 15 `329:41362`).
- Ghi: có sẵn dạng component/vector (ID) hay chỉ là ảnh phẳng/không có.
Quy tắc: **có sẵn → dùng lại đúng hình đó**; không có → tạo AI theo mục 1 của file quy tắc (Velvet trước, Ink/Neon đổi vật liệu).

## Bước 1 — Spec từng slot (lấy từ code Unity, không đổi)
| Slot | Dùng trong Unity | Runtime (px, PPU 200) | Yêu cầu hình |
|---|---|---|---|
| **A1 Khung bàn** | `GameSceneBuilder` › board panel, **9-slice lề 44** mọi cạnh; co giãn cho 5×5 và 4×4 | **936×936** | Khay bàn bo góc; 4 góc gọn trong 44px; phần giữa phẳng/đồng màu để ô bài nằm lên; không vẽ ô vào khung |
| **A2 Ô trống** | `CellView.emptySprite`, ô 84 trên bàn | **400×400** | Ô lõm nhẹ, đọc rõ là "chỗ đặt bài"; viền mềm |
| **A3 Ô không tồn tại** | `CellView.lockedSprite` | **400×400** | Khác hẳn A2 (tối hơn/khoét trống/họa tiết chặn); **không giống đá** (đá là blocker riêng) |
| **A4 Khung khối đôi** | `FxTheme.handPairH/V`; hiện 252×132 (ngang) × PairScale | **504×264** và **264×504** | Khay/viền ôm 2 lá đặt cạnh nhau; giữa trong suốt hoặc rất nhẹ; bản dọc = cùng thiết kế xoay 90°, vẽ lại cho ánh sáng đúng hướng trên-trái |
| **A5 Cung xoay** | `FxTheme.rotateArrow`, 2 cung 160×40 quanh khối đôi | **320×80** | Velvet ✅ (`562:61541`). **Chỉ làm Ink + Neon** bằng đổi vật liệu từ `ArtV4/Velvet/Masters/FXRotateArc_master.png`, giữ nguyên dáng |
| **A6 Khung "Kế tiếp"** | Ô xem lá kế tiếp cạnh tay bài (`GameSceneBuilder` › `up-next-card`) | **164×200** | Khung nhỏ chứa 1 lá thu nhỏ; giữa trong suốt; không chữ |
| **A7 Ngón tay hướng dẫn** | `HintPointerView`, hiện 120×149 | **240×298** · **Common** | Bàn tay hoạt hình chỉ ngón trỏ, găng trắng viền tối ấm, trung tính để hợp cả 3 theme |

## Bước 2 — Figma
- Component mới trong khung `Components · A` cạnh bảng A (trong 07A). Tên:
  `UI/<Theme>/BoardPanel`, `UI/<Theme>/Cell` (variant `State=Empty|Void`), `UI/<Theme>/HandPair` (variant `Axis=H|V`), `FX/<Theme>/RotateArc`, `UI/<Theme>/NextFrame`, `UI/Common/HandPointer`.
- Đặt instance vào đúng ô của bảng A, cập nhật chữ trạng thái.
- Frame duyệt `Đợt 1` trong 07B: với **mỗi theme** một cột gồm: bàn 5×5 dựng từ A1 + A2 (+ 2 ô A3 + vài lá bài instance của theme đó) ở kích thước hiển thị 468×468; khối đôi ngang trong A4 kèm 2 cung A5; khung A6 có 1 lá; ngón tay A7 chỉ vào 1 ô. Ba cột cạnh nhau để so.

## Bước 3 — Xuất
- Từ component Figma, đúng kích thước runtime ở bảng trên.
- Tên file: `BoardPanel.png`, `CellEmpty.png`, `CellVoid.png`, `HandPairH.png`, `HandPairV.png`, `FXRotateArc.png`, `NextFrame.png` → `Assets/_Game/ArtV4/Images/<Theme>/` (Velvet bỏ qua `FXRotateArc.png` vì đã có); `CommonHandPointer.png` → `Assets/_Game/ArtV4/Images/`.
- Master: `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT1/`.

## Báo cáo rồi dừng.

# Codex — Đợt 14 · Asset hướng dẫn & thao tác booster (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` (mục “Bổ sung 24/11”: **bố cục dọc, không dịch section sang ngang** — kể cả 00B, 07A; 9-slice; chữ). Claude đã dựng xong 7 màn mới 65–71 × 3 theme trong section 01 (dòng “NHÁNH HƯỚNG DẪN & THAO TÁC”). Các màn đó dùng **instance**, nên khi Codex vẽ lại component thì màn tự cập nhật. **Codex không sửa/di chuyển màn trong section 01.**

## Việc: vẽ art cho 2 component đang là placeholder (viền nét đứt vàng)
Nằm trong 07A → frame `Components · L`:
| Component | Velvet | Thủy Mặc | Midnight Neon |
|---|---|---|---|
| `UI/<T>/TutorialBubble` (set, variant `Tail=Down` / `Tail=Up`, 360×140: thân 360×116 + đuôi 36×24) | `897:92501` | `897:92505` | `897:92509` |
| `FX/<T>/CellTarget` (100×100, phủ lên 1 ô bàn 100×100) | `895:88054` | `895:88059` | `895:88064` |

### L1 · TutorialBubble — bong bóng lời dẫn (chữ do màn ghi, **không chữ trong art**)
- Thân bo góc, lòng **sáng** (chữ màu tối đặt lên: Velvet #3A1A48, Thủy Mặc #3B2414, Neon #0B1A3A → tương phản ≥ 4,5:1). Viền theo vật liệu theme, có bóng đổ mềm để nổi trên lớp tối 66%.
  - Velvet: giấy kem ấm, viền vàng kim chạm nhẹ, góc có điểm nhung tím nhỏ.
  - Thủy Mặc: giấy dó, viền nét bút lông mực nâu-đen, 1 dấu triện đỏ nhỏ ở góc.
  - Neon: kính mờ xanh-trắng sáng (frosted), viền neon cyan phát sáng nhẹ. **Lòng phải đủ sáng cho chữ tối.**
- Đuôi là mảnh riêng (để Unity xoay/đặt theo mục tiêu), cùng vật liệu, nối liền mép thân không lộ đường ghép.
- 9-slice: thân giãn được ngang 280–420 px, dọc 96–160 px mà góc/viền không méo. Lề ≤ 48 px @2x.

### L2 · CellTarget — vòng chọn mục tiêu (Búa: phủ lên lá; Joker: phủ lên ô trống)
- Khung vuông bo góc 100×100, **lòng trong suốt hoàn toàn** (thấy lá/ô bên dưới), viền sáng dày ~6–8 px + quầng glow ra ngoài ~6 px, 4 góc có dấu nhấn (corner bracket) để đọc là “chọn được”. Unity sẽ cho nhấp nháy alpha/scale — **không vẽ nhiều frame**.
  - Velvet: vàng kim ấm. Thủy Mặc: đỏ son (đọc rõ trên nền giấy sáng — không dùng vàng nhạt). Neon: cyan.
- Phải đọc rõ khi đè lên **cả lá bài sáng màu lẫn ô trống tối** (kiểm tra ở màn 68 và 69).

## Figma
- Thay lòng placeholder trong các component trên bằng art (image fill/vector), **giữ nguyên tên, kích thước, variant, ID**. Bỏ nét đứt placeholder.
- Frame duyệt `Đợt 14 · 25/11/2026` trên page **Suit Merge · Lịch sử duyệt** (`727:76126`), đặt dưới frame đợt gần nhất: mỗi theme 1 hàng gồm Bubble Down + Up (kèm 1 câu chữ mẫu), CellTarget đè lên 1 lá + 1 ô trống, trên nền màn của theme. Chụp thêm 3 màn 65, 68, 69 mỗi theme (screenshot, không sửa màn).

## Xuất (mỗi theme `Velvet` / `Ink` / `Neon`)
`Assets/_Game/ArtV4/Images/<Theme>/`:
- `TutorialBubble.png` — chỉ thân, 720×232 @2x, PNG trong suốt, ghi border 9-slice vào báo cáo.
- `TutorialTail.png` — đuôi chỉ xuống, 72×48 @2x (Unity xoay 180° cho Tail=Up).
- `CellTarget.png` — 216×216 @2x (gồm cả glow), tâm trong suốt.
Master: `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT14/`. Không file tạm trong repo, không commit git. **Dừng chờ Claude duyệt.**

# Codex — Đợt 7 · Nhóm H: Ảnh hiệu ứng × 3 theme (24/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`H · Hiệu ứng`** dưới bảng F + `Components · H`. Frame duyệt: `07B` › `Đợt 7 · 24/11/2026 · Hiệu ứng` dưới frame Đợt 6c. Không chồng, 0 TMP, không file tạm.

## Cách Unity dùng ảnh hiệu ứng (đọc kỹ trước khi làm)
- `FxTheme` dùng **ảnh trắng, nền trong suốt; Unity tự tô màu** theo chất (♦ vàng, ♥ hồng, ♣ xanh, ♠ đỏ) hoặc vàng Ace. Vì vậy ảnh FX **phải là mặt nạ trắng/xám** (độ sáng = độ đậm), **không tô màu**.
- Hiện trạng: `Ring`, `Spark` **giống hệt nhau ở 3 theme** (cùng 1 file); `Glow`, `Rays` theo theme nhưng cùng kiểu; `flash` (chớp khung bàn), `edgeGlow` (viền cảnh báo bàn sắp đầy), 4 nền huy hiệu chất (`badgeDiamond/Heart/Club/Spade`: chữ "×3", "+2 RANK" nằm trên) **vẫn mượn Classic** (`Images/Effects/fx-flash` 128² 9-slice 48, `fx-edge` 256² 9-slice 64, `badge-*` 240×148 9-slice ngang 68).
- Pháo giấy (confetti) màn Ace hiện chỉ dùng `spark` tô màu.

## Spec slot (`Assets/_Game/ArtV4/Images/<Theme>/`)
| Slot | File | Kích thước | Yêu cầu |
|---|---|---|---|
| **H1 Vòng & tia lấp lánh theo phong cách theme** | `Ring.png`, `Spark.png` (Thủy Mặc + Neon **ghi đè**, giữ `.meta`; Velvet giữ nguyên) | 200×200, **mặt nạ trắng** | Thủy Mặc: vòng **nét bút lông** đậm nhạt, có vệt khô; spark = **giọt mực bắn** 4–6 tia. Neon: vòng **lục giác/vạch quét** nét mảnh sắc; spark = **ngôi sao 4 cánh kiểu pixel/chữ thập**. Giữ độ dày tương đương bản Velvet để đọc ở 84px |
| **H2 Chớp khung bàn** | `FxFlash.png` | 256×256, 9-slice 64 | Mặt nạ trắng đặc hình chữ nhật bo góc **đúng bán kính góc của `BoardPanel` theme** (Đợt 1) |
| **H3 Viền cảnh báo** | `FxEdgeGlow.png` | 256×256, 9-slice 64 | Viền phát sáng **phía trong** cùng bo góc với H2, giữa trong suốt, mờ dần vào trong ~40px. Trắng |
| **H4 Nền huy hiệu chất** | `BadgeFxDiamond/Heart/Club/Spade.png` | 240×128, 9-slice ngang 68 | Viên nền **có màu** (không phải mặt nạ) theo chất + vật liệu theme: Velvet men bóng viền vàng; Thủy Mặc con dấu son/giấy (♦ vàng thếp, ♥ son hồng, ♣ ngọc bích, ♠ mực đỏ sẫm); Neon kính tối viền neon đúng màu chất. Không chữ. Chữ trắng 28px phải đọc rõ trên đó |
| **H5 Mảnh pháo giấy** | `Confetti1/2/3.png` | 64×64, **mặt nạ trắng** | 3 hình khác nhau theo theme: Velvet dải ruy băng xoắn · ngôi sao · hình thoi; Thủy Mặc **cánh hoa mai** · lá trúc · giọt mực; Neon ô vuông pixel · tam giác · vạch sáng |
| **H6 Bảng "ACE!"** | `AceBanner.png` | 640×200, 9-slice ngang | Bảng/ruy băng phía sau chữ "ACE!" và điểm thưởng (code vẽ chữ): Velvet ruy băng tím-vàng · Thủy Mặc cuộn thư/bảng sơn mài đỏ thếp vàng · Neon biển LED kính tối viền hologram. Không chữ |

Dùng lại từ Figma nếu có (`Card/MergeGlow` `471:60134`, `fx-badge` `177:716` làm hình học tham khảo, vật liệu theme lấy từ Đợt 1–6). Các hình mới (H1 Ink/Neon, H5, H6) cho phép AI; **mặt nạ trắng phải chuyển về trắng tinh + alpha** (không còn màu).

## Figma
Component `FX/<Theme>/<Tên>` trong `Components · H`. **Frame duyệt `Đợt 7`**, mỗi theme 1 cột trên nền gameplay theme, mô phỏng tĩnh 4 khoảnh khắc ở kích thước thật:
1. Merge: 3 lá ♦ + Ring tô vàng + 6 Spark tô vàng + Glow.
2. Hiệu ứng chất: 4 huy hiệu H4 có chữ "×3", "+2 RANK", "SINH LÁ", "DỌN 3×3".
3. Bàn sắp đầy: BoardPanel + FxEdgeGlow tô đỏ `#D8483F` 70%; và FxFlash tô trắng 40% phủ bàn.
4. Màn Ace: lá Ace (Đợt 2) + Rays tô vàng + AceBanner có chữ "ACE!" + "+100.000" + 12 mảnh Confetti tô 4 màu chất.

## Xuất
Kích thước đúng bảng, 4 góc alpha 0, vùng giữa 9-slice đồng nhất (H2 trắng đặc, H3 trong suốt). Mặt nạ: kiểm **RGB = 255 ở mọi pixel có alpha > 0**. Ghi đè chỉ `Ring`/`Spark` của Ink/Neon (giữ `.meta`). Master `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT7/` (ghi lề 9-slice, nguồn, prompt AI). Dừng chờ Claude.

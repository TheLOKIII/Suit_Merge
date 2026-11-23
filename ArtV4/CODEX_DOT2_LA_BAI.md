# Codex — Đợt 2 · Nhóm B: Lá bài & chất × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` trước. Bảng đích mới trên Figma: `07A` (`580:61564`) › tạo khung **`B · Lá bài & chất`** đặt **dưới** bảng A (`580:61567`) và khung `Components · B` cạnh nó; giãn 07A cho vừa, không chồng 07B (`580:61660`, x 15730). Frame duyệt: `07B` › `Đợt 2 · 23/11/2026 · Lá bài & chất`, đặt dưới frame Đợt 1b (`597:62092`).

## Vì sao có đợt này
Unity hiện chỉ có 1 mặt lá + 1 mặt "Royal" và **4 chất giống hệt nhau ở cả 3 theme**. Màn chơi đã duyệt trên Figma (`46 / Gameplay`: Velvet `377:50397`, Thủy Mặc `346:44708`, Neon `346:45133`) dùng bộ `Card/Playing` (`451:50424`) có **3 bậc**: T1 (2–5) mặt trơn · T2 (6–10) khung bạc + ký hiệu 2 vạch · T3 (J/Q/K) khung vàng + ký hiệu kiếm/hoa/vương miện; mỗi theme đổi màu mặt lá, Neon dùng **chất rỗng viền**. Đợt này đưa đúng những gì đã duyệt ra thành sprite.

## Nguyên tắc riêng nhóm B (bắt buộc)
- **Lớp thông tin không đổi:** chất góc trên-trái, rank góc dưới-phải (code vẽ, **không** có trong sprite mặt lá). Mặt lá luôn **sáng**. Đỏ (♥♦) / tối (♣♠) giữ nguyên sắc như Figma.
- **Mặt lá không chứa chất, rank, ký hiệu bậc** — chỉ nền + khung + độ dày cạnh. Ký hiệu bậc là sprite riêng.
- **Có sẵn trên Figma → dùng lại đúng hình**, không vẽ lại bằng AI. AI chỉ dùng cho slot B6 (Ace).

## Bước 0 — Kiểm kê (ghi vào báo cáo)
Với từng theme, mở instance `Card/Playing` trong `46 / Gameplay` của theme đó, ghi: màu/gradient mặt lá T1/T2/T3, màu viền, độ dày cạnh, chất là component nào và override gì (Neon: rỗng viền), ký hiệu T2/J/Q/K là node nào. Nếu theme nào không có lá T3 trong màn gameplay thì tìm trong `47 / Endless gameplay` cùng theme; vẫn không có → ghi rõ và dựng theo Velvet + đổi màu theo bảng màu theme.

## Bước 1 — Spec slot (master 200 = lá 84 trong game, hệ số 2,381)
| Slot | File Unity (`Assets/_Game/ArtV4/Images/<Theme>/`) | Kích thước | Yêu cầu |
|---|---|---|---|
| **B1 Mặt T1** | `CardFace.png` (ghi đè) | 200×200, 9-slice 28 | Mặt lá T1 + cạnh dày, đúng màu theme; **không** chất/rank |
| **B2 Mặt T2** | `CardFaceT2.png` (mới) | 200×200, 9-slice 28 | Mặt + khung bạc T2 của theme |
| **B3 Mặt T3** | `RoyalFace.png` (ghi đè) | 200×200, 9-slice 28 | Mặt + khung vàng T3 của theme (bỏ vạch ngang ở đáy bản cũ) |
| **B4 Ký hiệu bậc** | `OrnT2.png`, `OrnJ.png`, `OrnQ.png`, `OrnK.png` (mới) | 96×96 mỗi file | Ký hiệu góc trên-phải: 2 vạch (T2), kiếm (J), hoa (Q), vương miện (K); màu theo theme; trong game cao ~20px |
| **B5 Bốn chất** | `SuitH/D/C/S.png` (ghi đè) | 160×160 | Velvet + Thủy Mặc: chất đặc như Figma. **Neon: chất rỗng viền** đúng override trong màn Neon. Phải đọc rõ ở **26px** (cỡ thật trên lá) |
| **B6 Lá Ace** | `CardFaceAce.png` (mới) 200×200 9-slice 28 + `OrnA.png` (mới) 96×96 | | **Bậc cao nhất (T4)**, khác hẳn T3 nhưng cùng bố cục lá. Velvet: khung tím-vàng foil, ánh sáng nhẹ; Thủy Mặc: viền sơn mài đỏ thếp vàng, ký hiệu = con dấu son; Neon: viền hologram cyan → magenta → vàng. Mặt giữa vẫn sáng, để code vẽ chất + "A". `OrnA` = biểu tượng Ace của theme (vòng nguyệt quế/ngôi sao, con dấu son, chip hologram) |

**Không làm trong đợt này:** bóng lá (`CardShadow`, dùng chung 1 bản, đã đạt) · lưng lá (đã đạt) · font rank (Claude làm trong Unity: Abril Fatface / Kaisei Tokumin ExtraBold / Oxanium ExtraBold, đúng như Figma).

**Nguồn tạo B6:** Velvet dùng AI (ImageGen) làm master từ `Card/Special/Ace` (`486:60863`) + khung T3, rồi Thủy Mặc/Neon **giữ dáng, đổi vật liệu** (prompt "chỉnh vật liệu booster v5"). Sau AI, phần mặt giữa phải được thay lại bằng đúng mặt sáng T1 của theme (để chữ đọc được) — chỉ giữ khung và cạnh từ ảnh AI.

## Bước 2 — Figma
- Component trong `Components · B`, tên: `Card/<Theme>/Face` (variant `Tier=T1|T2|T3|Ace`), `Card/<Theme>/Ornament` (variant `Type=T2|J|Q|K|A`), `Suit/<Theme>/<H|D|C|S>`. Velvet và Thủy Mặc nếu chất giống hệt nhau thì Thủy Mặc dùng **instance** của chất Velvet, không tạo bản trùng (ghi chú trong bảng).
- Bảng B: hàng = slot B1–B6, cột = Velvet · Thủy Mặc · Neon · Dùng chung (`CardShadow` và lưng lá ghi ✅ có sẵn).
- **Frame duyệt `Đợt 2`**: mỗi theme 1 cột, trên nền gameplay của theme đó:
  1. Dàn 4×5 lá ở **84px**: 4 chất × (2, 5, 6, 10, J/Q/K, A) dùng face + ornament + chất mới, rank vẽ bằng font của theme (Abril Fatface Regular / Kaisei Tokumin ExtraBold / Oxanium ExtraBold, cỡ như Figma).
  2. Hàng thử đọc: các cặp dễ nhầm **6/9, 8/3, 10/J, Q/K** ở 84px và ở 41px (lá "Kế tiếp" thu nhỏ).
  3. 1 lá Ace phóng 1,35× (cỡ màn Ace).

## Bước 3 — Xuất
- Từ component Figma, đúng kích thước bảng trên, nền trong suốt. Mặt lá: 4 góc alpha 0, vùng giữa (trừ lề 28) **một màu hoặc gradient dọc mượt** để 9-slice không vệt.
- Ghi đè đúng tên file đã có (giữ nguyên file `.meta`, không tạo `.meta`); file mới chỉ PNG, Claude tạo `.meta`.
- Master: `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png` (ảnh frame Đợt 2): `ArtV4/Export/DOT2/`.

## Báo cáo rồi dừng
Bảng: slot · theme · nguồn (Figma node / AI) · file · kích thước · T1 · T2 · đọc được ở 26px (chất) / 41px (lá nhỏ). Ghi rõ chỗ chưa đạt. Dọn TMP. Dừng chờ Claude.

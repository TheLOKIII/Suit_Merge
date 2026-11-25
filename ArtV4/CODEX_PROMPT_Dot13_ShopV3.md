# Codex — Đợt 13 · Shop v3 một trang cuộn · art Velvet (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` trước. **Chỉ làm Velvet.** Thủy Mặc/Neon làm sau khi Trọng duyệt bản Velvet (đổi vật liệu, giữ dáng).
> Bố cục đã được Claude dựng sẵn trên Figma (file `bSfY039Oi20HAK9UP40ycW`, page "Bài cuối kì") — Codex **chỉ thay art vào các component khung chờ**, không sửa bố cục màn.
> - Khung chờ: `07A` › `Components · J` (`738:17203`), nhóm "SHOP V3" ở cuối khung (y ≈ 5080).
> - Frame duyệt: `07B` › `Đợt 13 · 25/11/2026 · Shop một trang (Velvet)` (`865:59503`) — 4 màn 500×1080 + toàn trang. Mọi instance tự cập nhật khi component có art.

## Vì sao làm lại (phản hồi của Trọng, 25/11)
1. Tiêu đề "CỬA HÀNG" lệch phong cách: bảng đỏ là một kiểu, đuôi ruy băng phía sau là vector phẳng → cần **một khối vẽ liền**.
2. Shop tách 3 tab (Gói/Theme/Booster) → đã gộp **một trang cuộn**, mỗi mục mở đầu bằng **thanh tiêu đề tràn ngang** (kiểu "Ưu đãi đặc biệt / Không quảng cáo / Combo" của game tham khảo).
3. Thẻ gói sơ sài, chỉ là khung vẽ phẳng → cần **thân thẻ vẽ có khối**, ô thưởng lõm, khay thưởng.

## Chuẩn hình (áp cho mọi slot)
- Cùng nét với `ArtV4/casual-v6-victory-header.png` và 4 booster Velvet: vẽ casual có khối, viền vàng kim đúc, sơn mài đỏ thẫm / nhung tím, sáng trên-trái, bóng mềm dưới. **Không vector phẳng, không chữ/số.**
- Tiêu đề màn (S1) và thanh tiêu đề mục (S2) phải **nhìn ra cùng một bộ**: cùng kiểu viền vàng, cùng độ bóng, cùng hướng sáng.
- Thân thẻ phải tách khỏi nền tím của màn: lòng thẻ tối hơn nền một bậc, viền sáng rõ.

## Slot
| Slot | Component (ID) | Hiển thị | Xuất (@2x) | Yêu cầu hình |
|---|---|---|---|---|
| S1 Bảng tiêu đề màn | `Shop/Velvet/TitlePlaque` (`864:59504`) | 300×76 | 600×152 | Bảng sơn mài đỏ thẫm viền vàng, **đuôi ruy băng vẽ liền vào bảng** (không tách lớp). Lòng bảng đủ phẳng cho chữ trắng viền đỏ sẫm cỡ 34. |
| S2 Thanh tiêu đề mục | `Shop/Velvet/SectionHeader` (`864:59520`), 5 variant `Color=Red/Orange/Purple/Blue/Green` | 500×64 | 1000×128 mỗi màu | Dải ngang mảnh **chạy tràn hết 2 mép** + bảng giữa rộng ≈ 720/1000 chứa chữ (cỡ 27, trắng viền tối). Vẽ **Red** làm master → 4 màu còn lại chỉ đổi màu, giữ nguyên dáng, viền vàng giữ nguyên. |
| S3 Thân thẻ gói | `Shop/Velvet/PackPanel` (`864:59523`), variant `Type=Normal / Featured` | co giãn (141→452 rộng, 200→460 cao) | master 512×512, 9-slice lề 96 | Normal: viền tím-vàng nhạt, lòng nhung tím tối. Featured: viền vàng dày, ánh kim, quầng sáng nhẹ mép trên. Góc gọn trong 96px; giữa đồng màu để co giãn. |
| S4 Ô thưởng | `Shop/Velvet/ItemSlot` (`864:59524`) | 72×72 (dùng 52–104) | 144×144 | Ô lõm bo góc, viền vàng mảnh, lòng tối; icon booster/coin đặt lên, số "×3" đè góc dưới-phải. |
| S5 Khay thưởng | `Shop/Velvet/ItemTray` (`864:59525`) | 184×184 | master 256×256, 9-slice lề 48 | Khay lõm sâu hơn thân thẻ, chứa lưới ô thưởng của Gói khởi đầu. |

## Figma
- Đặt art vào **chính component khung chờ** (không tạo component mới):
&#x20; - S1, S4: thay fill thành IMAGE (FILL), **xóa nét đứt vàng** (`strokes = []`, `dashPattern = []`).
&#x20; - S2: mỗi variant xóa 2 rectangle chờ (`Band`, `Plaque`), thêm 1 rectangle 500×64 fill IMAGE, constraint STRETCH/STRETCH.
&#x20; - S3, S5 (9-slice): trong component dựng 9 rectangle `slice/TL, T, TR, L, C, R, BL, B, BR`; góc cố định (S3: 48×48 hiển thị, S5: 24×24), cạnh STRETCH theo 1 chiều, giữa STRETCH 2 chiều; mỗi rect fill IMAGE `scaleMode: CROP` cắt đúng phần của master. Xóa fill/nét chờ của component. Kiểm: instance 452×460 và 141×200 không méo góc.
- Sau khi thay: chụp `REVIEW.png` từ frame `865:59503` (4 màn + toàn trang).
- Không sửa gì khác trong 07B/01; không đụng màn cũ 49–51, 06, 07 (Claude thay sau khi Trọng duyệt).

## Xuất
- Từ component Figma, kích thước ở cột "Xuất".
- File → `Assets/_Game/ArtV4/Images/Velvet/`: `ShopTitlePlaque.png`, `ShopSectionHeader_Red.png` … `_Green.png`, `ShopPackPanel_Normal.png`, `ShopPackPanel_Featured.png` (512², ghi border 96 trong báo cáo), `ShopItemSlot.png`, `ShopItemTray.png` (256², border 48).
- Master: `ArtV4/Velvet/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT13/`.

## Kiểm trước khi báo cáo
T1–T6 như quy tắc. Thêm:
- S1 đặt cạnh S2 trên màn thật: cùng một bộ, không còn chỗ nào là vector phẳng.
- Chữ trắng trên S1/S2 đọc rõ ở mọi màu S2.
- Thân thẻ S3 tách khỏi nền màn `#2A1235`; Featured nổi hơn Normal ở khoảng cách nhìn điện thoại.

## Báo cáo rồi dừng, chờ Claude duyệt.

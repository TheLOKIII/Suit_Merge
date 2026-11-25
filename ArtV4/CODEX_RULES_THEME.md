# Quy tắc cố định cho Codex — Suit Merge · bộ 3 theme (v2 · 22/11/2026)

> Thay `CODEX_RULES_VELVET.md`. Đọc **trước mỗi đợt**. File đợt nói *làm gì*; file này nói *làm thế nào*. Giao việc: Claude. Duyệt cuối: Trọng.
> Kế hoạch tổng + ma trận slot: `ArtV4/KE_HOACH_BO_THEME_HOAN_CHINH.md`. Figma: file `bSfY039Oi20HAK9UP40ycW`, page "Bài cuối kì" (`0:1`).

## 1. Theme và cách tạo
- 3 theme: **Velvet** (gốc) · **Ink** = Thủy Mặc · **Neon** = Midnight Neon. Một số slot **Common** (dùng chung).
- **Velvet dựng hình gốc trước.** Ink và Neon **giữ nguyên dáng, bố cục, tỉ lệ** của Velvet, **chỉ đổi vật liệu/màu** bằng "Prompt chỉnh vật liệu booster v5" trong `ArtV4/AI_IMAGE_PROMPTS.md`:
  - Ink: bamboo, red lacquer, ivory jade, warm parchment, ink-wash accents.
  - Neon: charcoal glass, pearl ceramic, restrained cyan–violet edge light.
- Nếu màn Figma đã duyệt của theme (section `01 · Luồng màn hình × 3 theme`, `06 · Bàn mẫu`) **đã vẽ sẵn** phần tử đó: ưu tiên **dùng lại đúng hình đó** (instance/clone làm component), chỉ tạo ảnh AI khi không có.
- Chuẩn phong cách: `ArtV4/casual-v6-victory-header.png` + 4 booster Velvet. Không chữ/số trong ảnh.

## 2. Phạm vi ghi
| Được | Không được |
|---|---|
| File mới trong `ArtV4/<Theme>/Masters/`, `ArtV4/Export/<Đợt>/` | Sửa `.cs`, `.unity`, `.prefab`, `.asset`, `.meta` |
| **File mới** trong `Assets/_Game/ArtV4/Images/<Theme>/` (Common → `Assets/_Game/ArtV4/Images/`, tiền tố `Common`) | Ghi đè PNG đã có trong `Assets/` (bản thay để ở `ArtV4/Export/<Đợt>/`, Claude thay) |
| Node **bên trong section `07A`** (`580:61564`) **và `07B`** (`580:61660`) | Tạo node cấp page; xóa/đổi tên/di chuyển node ngoài 07A/07B; commit git |

## 3. Figma — giữ file gọn
- **07A · Thư viện xuất Unity:** mỗi nhóm là 1 bảng (hàng = slot, cột = Velvet · Thủy Mặc · Midnight Neon · Dùng chung). Đặt **instance** của component vào đúng ô, ở **kích thước runtime**; đổi chữ "❌ thiếu" của ô thành `✅ <tên component> · <tên file Unity>`. Thêm nhóm mới thì làm bảng giống bảng `A · Bàn & tay` (`580:61567`), đặt dưới bảng trước, nới section cho vừa.
- **Component mới** đặt trong khung `Components · <Nhóm>` cạnh bảng của nhóm đó trong 07A (không rải ra nơi khác). Tên `<Nhóm>/<Theme>/<Tên>`, trạng thái bằng variant `State=…`.
- Trước khi tạo: tìm component cùng chức năng; có rồi thì dùng instance, **không tạo bản trùng**.
- **07B · Duyệt đợt:** 1 frame/đợt, tên `Đợt N · <ngày> · <nhóm>`; 3 theme đặt cạnh nhau trên mock màn thật ở kích thước hiển thị.
- Node tạm tên `TMP …`, xóa ngay trong cùng lần gọi. Cuối đợt chạy script kiểm: **0 node `TMP`**, **0 node cấp page mới**, mọi component mới nằm trong 07A.

## 4. Mạng
Sandbox chặn mạng (lỗi trông như DNS). Bước upload/download Figma: **xin chạy ngoài sandbox đúng lệnh đó**. Không điều khiển giao diện Figma desktop.

## 5. Chuẩn hóa master (script)
bbox với alpha > 32 → căn giữa → padding 8% theo **cạnh dài** → canvas đúng tỉ lệ đích. Asset 9-slice: góc nằm gọn trong lề slice, phần giữa đồng màu/lặp được. Ghi số đo vào báo cáo.

## 6. Kiểm trước khi báo cáo
T1 4 góc alpha = 0 (trừ asset nền đặc) · T2 không halo trên `#2A1235` và `#F5EBDD` · T3 padding cạnh dài 6–10%, lệch tâm ≤ 2% (**không áp** cho khung, ảnh 9-slice, khung bao, nền tràn viền — loại này được chạm sát mép) · T4 cùng nét với bộ của theme · T5 rõ ở kích thước hiển thị · T6 không chữ/số · T8 đúng tên/đúng chỗ trong 07A. **So 3 theme cạnh nhau: cùng dáng, cùng vị trí, khác vật liệu.**

## 7. Xuất và báo cáo
- Xuất **từ component Figma** ở kích thước runtime ghi trong file đợt. Lỗi Figma → dừng, báo; không tự thay bằng resize master.
- Báo cáo `ArtV4/Export/<Đợt>/REPORT.txt` (bảng: slot · theme · nguồn [Figma có sẵn / AI] · node ID · file · kích thước · T1/T3) + ảnh `REVIEW.png` + tóm tắt chat. Ghi rõ ô nào **chưa đạt** và vì sao. Rồi **dừng** chờ Claude.

## Bổ sung 24/11 (sau Đợt 10–11a)
- **Bố cục page `Bài cuối kì` xếp DỌC: 00 → 07A → 01 → R, x = 0.** Không bao giờ dịch 07A hay 01 sang ngang. Cần thêm chỗ thì chỉ nới chiều cao section đang sửa và ghi vào báo cáo; Claude tự xếp lại các section bên dưới.
- **9-slice:** tổng lề trên + dưới (pixel PNG) chia PPU nhập ×100 phải ≤ chiều cao nhỏ nhất của phần tử trên màn (đơn vị UI 500×1080). Nút v2 nhập PPU 300 → nút cao tối thiểu 48. Ghi rõ chiều cao tối thiểu trong báo cáo.
- **Chữ trên nút do Unity/màn ghi:** chữ trắng + viền màu đậm cùng tông nút. Nút màu sáng (Neon xanh chanh, vàng) phải dùng viền chữ đậm đủ tương phản (≥ 4.5:1 giữa viền và thân nút).

## Bổ sung 25/11 tối · Tổ chức lại file Figma thành 3 trang
- **Bài cuối kì** = BẢN CHỐT: 00 Bìa → 00B Tổng quan asset → 01 Luồng màn hình × 3 theme (01–71) → R Tham khảo. Xếp dọc, x = 0. Không đặt asset nháp/cũ ở đây.
- **Suit Merge · Asset xuất Unity** = chỉ section 07A (bảng slot + Components A–L). Component mới đặt vào Components tương ứng ở trang này.
- **Suit Merge · Asset cũ & lịch sử (backlog)** = A Lịch sử duyệt + Changelog (frame duyệt đợt mới đặt trong 07B ở đây) · B Component ngừng dùng · C Biến thể khám phá · D Section cũ · E Nháp v4 · F Bản thử.
- Trang "Suit Merge · Lịch sử duyệt" đã gộp vào trang backlog (không còn). Asset bị thay thế → dời sang backlog mục B, không xóa.

# Codex — Đợt 26b · 3 asset Velvet mới cho bản sửa nhóm A/B (29/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` trước. **Chỉ Velvet** (Ink/Neon làm ở đợt sau).
> Phong cách = Velvet v3 đã khóa (Đợt 16): casual cartoon bóng bẩy, khối chunky bo tròn, viền tối dày, cel-shading 2–3 tông + 1 vệt highlight, màu bão hòa (tím #7B2CBF/#5A1E8C, vàng #FFC83D, xanh lục #22C55E, đỏ #EF4444). **Không chữ/số trong ảnh.**
> Claude đã sửa các màn trên page `Full Asset Velvet` (1085:130483) và sẽ tự ghép 3 asset này vào màn. Codex **chỉ vẽ + dựng component + xuất PNG**, không sửa màn nào trên page `Full Asset Velvet` hay `Bài cuối kì`.

## Bối cảnh (để vẽ đúng ý)
- **Hồi sinh:** người chơi thua thì hiện 1 popup Hồi sinh chung (xem quảng cáo, 1 lần/màn). Hero này đứng trên popup đó, phải mang cảm giác **tích cực, "cho thêm cơ hội"**, khác hẳn hero thua.
- **Thua vì Bom:** luật mới — Bom đếm về 0 là thua. Cần hero riêng cho màn thua này.
- **Bộ bài:** HUD màn chơi thêm bộ đếm số lá còn lại, đặt ngay dưới ô KẾ TIẾP (ô 84×84). Icon chồng lá, số do Unity (TextMeshPro) ghi bên cạnh.

## Slot
| Slot | Component | Hiển thị (xuất @2x) | Yêu cầu |
|---|---|---|---|
| V1 | `Hero/Velvet/Revive` | 256×256 (512×512) | Trái tim đỏ bóng chunky, quanh là vòng mũi tên xoay vàng (ý "làm lại / hồi sinh"), vài tia lấp lánh vàng-trắng. Tông ấm, sáng. Không vẽ biểu tượng quảng cáo/nút play (icon quảng cáo `Shop/Shared/IconAd` đã có, Claude đặt trên nút). Cùng khổ, cùng cách căn với 10 hero hiện có (`Hero/Velvet/Lose`, `Gift`, `Unlock`…). |
| V2 | `Hero/Velvet/BombLose` | 256×256 (512×512) | Quả bom tím cùng họ `Blocker/Velvet/BombDanger` vừa nổ: mây khói xám-tím cuộn tròn, vài tia lửa cam nhỏ, 2–3 mảnh lá bài văng ra. Tổng thể vẫn **tông trầm/lạnh như `Hero/Velvet/Lose`** để đọc ra là thua, không rực như ăn mừng. |
| V3 | `Game/Velvet/DeckStack` | 48×48 (96×96) | Chồng 3 lá úp xếp lệch nhẹ, thấy rõ độ dày của chồng. Mặt lưng tím đậm, viền vàng, giữa có ngôi sao 4 cánh vàng đơn giản. **Bắt buộc phân biệt được** với `Blocker/Velvet/FaceDownWarm`, `Blocker/Velvet/FaceDownCool` và `Goal/Velvet/Icon · Type=FaceDown` (lá úp là blocker trên bàn từ L21) — đặt cạnh 3 cái này khi duyệt. Phải đọc rõ ở 48×48 trên nền `Game/Velvet/HudPanel`. |

## Figma
- Đặt 3 component mới vào khung `Components · P · Velvet v3 bổ sung` (`972:45153`) trên trang **Suit Merge · Asset xuất Unity** (`910:103847`), cạnh nhóm Hero / Game tương ứng; nới khung nếu cần. Thêm dòng vào bảng slot 07A như quy tắc §3.
- Frame duyệt `Đợt 26b · <ngày> · Hồi sinh, Bom, Bộ bài` trong 07B (trang backlog, section A). Trong frame: V1, V2 đặt cạnh `Hero/Velvet/Lose`, `Hero/Velvet/Gift`; V3 đặt cạnh 3 asset lá úp nêu trên và trên một bản thu nhỏ HUD màn chơi (ô KẾ TIẾP + bộ đếm "18").
- Không tạo node cấp page; xóa mọi node `TMP`.

## Xuất
- `Assets/_Game/ArtV4/Images/Velvet/Hero/HeroRevive.png`, `.../Velvet/Hero/HeroBombLose.png`, `.../Velvet/Game/GameDeckStack.png` (file mới, không ghi đè file nào).
- Master: `ArtV4/Velvet/Masters/`. Kiểm T1–T6 như quy tắc §6.
- Báo cáo `ArtV4/Export/DOT26B/REPORT.txt` + `REVIEW.png` (3 asset trên nền `#2A1235` và `#F5EBDD`). Không commit git. Báo cáo rồi **dừng chờ Claude**.

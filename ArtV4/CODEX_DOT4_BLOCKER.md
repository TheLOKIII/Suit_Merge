# Codex — Đợt 4 · Nhóm D: Icon mục tiêu + mảnh vỡ blocker × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. Bảng đích: `07A` › khung mới **`D · Mục tiêu & mảnh vỡ`** dưới bảng C (`627:63269`) + `Components · D`. Frame duyệt: `07B` › `Đợt 4 · 23/11/2026 · Mục tiêu & mảnh vỡ` dưới frame Đợt 3b. Không chồng, 0 TMP, không file tạm.

## Vì sao có đợt này
1. **Icon mục tiêu** (`GoalItemView` trong Unity) hiện vẫn dùng bộ Classic `goal-icon` (`177:846`): sao điểm, dấu ✓, 4 chất trong vòng tròn, ô ấn, đá, lá úp, băng, bom. Mục tiêu "phá blocker" và "kích hoạt ô ấn" còn **rơi về icon ngôi sao** vì chưa có ảnh. Cần bộ icon riêng mỗi theme.
2. **Mảnh vỡ** khi phá đá/băng chưa có ở theme nào (ma trận D: ❌).

## Nguồn có sẵn (dùng lại)
- Blocker theo theme 84×88: Velvet `377:50059…377:50162`, Thủy Mặc `341:44408…341:44518`, Neon `341:44543…341:44655` (Stone3/2/1, FaceDownWarm/Cool, Ice2/1, BombSafe/Danger, SigilH/D/C/S). Ảnh Unity: `Assets/_Game/ArtV4/Images/` (`stone3Final`, `InkStone`, `NeonStone`, `ice2Readable`, `InkIce2Readable`, …, `<Theme>Sigil<H|D|C|S>`).
- Chất theo theme: `Components · B` (Đợt 2). Bảng màu, viền, cách bo của từng theme: theo HUD panel `Thông tin màn & mục tiêu` trong màn 46 (Velvet `377:50456`, Ink `420:53933`, Neon `420:54058`).

## D1 · Bộ icon mục tiêu (14 icon / theme, 128×128, hiển thị 40–64px)
| File (`Assets/_Game/ArtV4/Images/<Theme>/`) | Nội dung |
|---|---|
| `GoalScore.png` | Ngôi sao điểm theo vật liệu theme |
| `GoalCheck.png` | Dấu ✓ hoàn thành (huy hiệu tròn nhỏ, xanh ngọc/teal hợp theme) |
| `GoalSuitH/D/C/S.png` | Huy hiệu tròn theme + chất Đợt 2 ở giữa (Neon: chất rỗng viền) |
| `GoalSigilH/D/C/S.png` | Huy hiệu ô ấn: thu gọn từ `Sigil<X>` của theme, đọc ra là "ô sàn có dấu chất", **khác rõ** GoalSuit (ví dụ nền ô vuông bo + dấu chất, không dùng vòng tròn) |
| `GoalStone.png`, `GoalIce.png`, `GoalFaceDown.png`, `GoalBomb.png` | Thu gọn từ blocker của theme (Stone3, Ice2, FaceDownWarm, BombDanger) — bỏ chi tiết nhỏ để đọc ở 40px; không số đếm bom |
- **Một hệ hình:** cùng khung huy hiệu/cùng độ dày viền/cùng hướng sáng trong 1 theme; 3 theme cùng bố cục, khác vật liệu.
- Không chữ, không số. Lề cạnh dài 6–10%, căn giữa. Mục tiêu "Tạo lá X" và "Ace" **không làm** (code dùng mặt lá Đợt 2).
- Ưu tiên dựng **vector/ghép trong Figma** từ nguồn có sẵn; AI chỉ khi cần thu gọn blocker mà vector không đạt.

## D2 · Mảnh vỡ (hạt hiệu ứng, code bắn ra 6–10 mảnh khi phá)
| File | Kích thước | Nội dung |
|---|---|---|
| `DebrisStone1/2/3.png` | 64×64 | 3 mảnh đá **khác hình** (góc cạnh, 3–5 cạnh), chất liệu y hệt đá của theme |
| `DebrisIce1/2/3.png` | 64×64 | 3 mảnh băng khác hình, trong mờ, có cạnh sáng — đúng màu băng của theme |
| `DebrisPuff.png` | 128×128 | 1 cụm bụi/khói mềm sáng màu theo theme (Velvet bụi tím-kem, Thủy Mặc mực loang nhạt, Neon hạt sáng cyan) — tâm đặc, mép mờ dần về alpha 0 |
- **Cách làm ưu tiên:** cắt mảnh trực tiếp từ texture blocker của theme (mặt nạ đa giác + viền sáng mép trên-trái) để chắc chắn cùng chất liệu. Nếu không đạt mới dùng AI (Velvet trước, Thủy Mặc/Neon đổi vật liệu).
- Không bóng đổ, không halo, 4 góc alpha 0. Đọc được ở 16–24px.

## Figma
Component trong `Components · D`: `Goal/<Theme>/Icon` (variant `Type=Score|Check|SuitH|…|Bomb`), `FX/<Theme>/Debris` (variant `Type=Stone1|Stone2|Stone3|Ice1|Ice2|Ice3|Puff`).
**Frame duyệt `Đợt 4`**, mỗi theme 1 cột trên nền gameplay theme:
1. Panel mục tiêu thật (copy `Thông tin màn & mục tiêu` của theme) với 3 kiểu mục tiêu thay icon mới: phá 6 đá, kích hoạt 4 ô ấn ♥, tạo 3 lá ♦ — ở **64px và 40px**.
2. Lưới 14 icon ở 64px cạnh bộ Classic cũ để so.
3. Mô phỏng 1 khung hình "đá vỡ" và "băng vỡ": blocker ở giữa + 8 mảnh văng quanh + 1 cụm bụi, ở kích thước thật (ô 84px).

## Xuất
PNG mới vào `Assets/_Game/ArtV4/Images/<Theme>/` (không `.meta`). Master `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT4/` (bảng: file · nguồn · kích thước · T1 · T2 · T3 · đọc ở 40px/16px). Dừng chờ Claude.

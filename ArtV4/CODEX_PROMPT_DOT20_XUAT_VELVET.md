# Codex — Đợt 20 · Xuất Velvet (đã khóa) sang Unity (27/11/2026)

> Velvet v3 đã được Trọng KHÓA. Đợt này **không vẽ gì mới** — chỉ xuất và thay file. Đọc `ArtV4/CODEX_RULES_THEME.md`.
> **Ngoại lệ quy tắc ghi (Claude duyệt):** trong đợt này Codex được **ghi đè PNG Velvet đã có** trong `Assets/_Game/ArtV4/Images/Velvet/` (và `Common*` dùng chung) — không sửa `.cs/.unity/.prefab/.asset/.meta`. Trước khi ghi đè: sao lưu bản cũ vào `ArtV4/Export/DOT20/Backup/` giữ nguyên đường dẫn tương đối.

## 1. Thay file đang chờ
- Chép mọi file trong `ArtV4/Export/DOT17*/Replacements`, `DOT18/Replacements`, `DOT19/Replacements` vào đúng chỗ trong `Assets/_Game/ArtV4/Images/` (bản mới nhất thắng nếu trùng tên).

## 2. Xuất lại từ Figma (file `bSfY039Oi20HAK9UP40ycW`, page "Bài cuối kì")
Xuất **mọi component Velvet + Common** trong các khung 07A sau, @2x kích thước component, tên theo quy ước `<Nhóm><Tên>[_<State>].png`:
- `Components · M · Velvet v3` (915:43144), `Components · N · Velvet v3 màn chính` (931:44209), `Components · O · Velvet gameplay` (940:44898), `Components · P · Velvet v3 bổ sung` (972:45153)
- Shop trong `Components · J` (738:17203): `Shop/Velvet/*` và `Shop/Shared/*`
- Đã vẽ lại ở Đợt 16–19 nhưng nằm khung khác: `Avatar/Common/1–6`, `Avatar/Velvet/Frame`, `UI/Velvet/ToggleTrack`, `UI/Velvet/ToggleKnob`, `UI/Velvet/IconBadge`, `Icon/Common/Sound|Music|Vibrate|Language`, `Theme/Common/Thumb|Preview|Tile` (3 variant), `UI/Common/HandPointer`, `Goal/Velvet/Icon`, `Booster/Velvet/Icon`.
Bỏ qua: `Screen/Velvet/*` (màn ghép, không phải sprite) và `Nav/Velvet/Navigation` (Unity dựng từ Bar/TabActive/TabIdle/Icon).

## 3. Bộ nút v4 (quan trọng)
Claude đã dựng lại 26 variant nút **bằng lớp hình** (không còn ảnh) để hết vệt nhòe vùng chữ. Unity hiện vẫn dùng PNG nút cũ bị nhòe.
- Component: `Button/Velvet/Primary|Buy|Secondary|Danger` × `State=Normal|Pressed|Disabled` (915:43146, 915:43150, 915:43154, 915:43158), `Button/Velvet/PlayXL` (931:44237), `UI/Velvet/Button` 12 variant (656:66737).
- Mỗi variant: tạo bản tạm `TMP` co ngang còn bề rộng = 2×bán kính góc + 8 px, giữ chiều cao, xuất @2x, xóa bản tạm. Lớp `Art cũ` đang ẩn — giữ ẩn.
- 9-slice cho Unity: border trái/phải = bán kính góc (Primary/Buy/Danger 26, Secondary 20, PlayXL 32) ×2, trên 12×2, dưới 14×2. Ghi vào báo cáo.
- Ghi đè `Button*` cũ cùng tên; tên cũ khác quy ước thì ghi bảng đối chiếu cũ → mới.

## 4. Báo cáo `ArtV4/Export/DOT20/`
- `REPORT.txt`: component · node ID · file · kích thước · 9-slice border · mới/ghi đè.
- Danh sách PNG trong `Images/Velvet/` không còn component tương ứng (ứng viên bỏ) — chỉ liệt kê, không xóa.
- `REVIEW.png`: lưới toàn bộ PNG đã xuất trên nền `#2A1235`.
- Kiểm T1–T3; 0 node `TMP`, 0 node cấp page mới. Không commit git. Báo cáo rồi dừng chờ Claude.

# Codex — Đợt 22 · Asset Midnight Neon đầy đủ (27/11/2026)

Giống hệt Đợt 21 (Thủy Mặc) — đọc lại `ArtV4/CODEX_PROMPT_DOT21_THUY_MAC.md` và làm y nguyên quy trình (cùng danh sách 21a/21b, cùng quy tắc đặt tên, cùng cách xuất/kiểm), chỉ khác:
- Theme: `Neon` (thay `/Ink/` bằng `/Neon/`). Vật liệu: kính tối than chì, gốm ngọc trai, viền sáng neon cyan–tím **tiết chế**; nền tím-xanh đêm. Vẫn casual cartoon bóng bẩy (khối chunky, viền tối dày, cel-shading 2–3 tông + 1 highlight) — không cyberpunk tả thực, không glow mờ nhòe che hình.
- Khung mới: `Components · R · Midnight Neon v3` đặt dưới `Components · Q · Thủy Mặc v3` (1037:55291).
- Component Neon đã có (Shop/Neon/TitlePlaque, SectionHeader, PackPanel, ItemSlot, ItemTray, PackCardFeatured, TimerChip, PackView/Hero, PriceView/Normal, TimerView, RewardView, RewardIcon/*, Home/Neon/EndlessButton…): vẽ lại vào chính nó (giữ ID), khớp dáng Velvet.
- `Home/Neon/Background` 540×1170: phòng kính tối, đèn neon cyan–tím viền trần, sàn phản chiếu; giữa trống cho logo + bàn.
- Frame duyệt 07B: `Đợt 22a · <ngày> · Neon trong trận`, `Đợt 22b · <ngày> · Neon màn chính` (mỗi asset Neon cạnh bản Velvet).
- Xuất `Assets/_Game/ArtV4/Images/Neon/`; báo cáo `ArtV4/Export/DOT22A/`, `DOT22B/`.
- Không làm: `Button/*`, `Screen/*`, `Nav/*/Navigation`, `HUD/*/WalletV3`, `Map/*`, `PreLevel/*/LevelBadge` (Claude đã có / tự làm).
- Kiểm cuối: mọi component /Velvet/ trong danh sách Đợt 21 có bản /Neon/ cùng tên + cùng variant + cùng kích thước; 0 TMP, 0 node cấp page. Báo cáo rồi dừng chờ Claude.
- Lưu ý từ Đợt 21: nhiều asset Ink chỉ đổi màu, ít chất liệu. Neon cần thấy rõ chất kính + viền neon trên khung lớn (Popup Frame, PackPanel, HudPanel, BoardPanel, TitleBanner); icon nhỏ giữ đơn giản.

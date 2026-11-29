# Codex — Đợt 19 · Cài đặt + vá băng gợi ý (27/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` và quy tắc khóa phong cách Velvet v3. Chỉ Velvet. Giữ ID, vẽ lại vào chính component.
> Phản hồi Trọng 27/11: toggle và icon trong Cài đặt vẫn là art cũ (kim loại/tả thực), lệch phong cách cartoon.

| Slot | Component (ID) | Kích thước | Yêu cầu |
|---|---|---|---|
| S1 | `UI/Velvet/ToggleTrack` (779:30819), variant On/Off | giữ kích thước | Rãnh viên thuốc chunky viền tối dày. On = xanh lục #22C55E bóng; Off = tím xám trầm. Cùng kết cấu nút v4 (đế + thân gradient dọc + dải bóng trên). Giữa đồng màu theo chiều ngang. |
| S2 | `UI/Velvet/ToggleKnob` (779:30809) | giữ | Núm tròn trắng kem bóng, viền tối dày, 1 chấm highlight; không kim loại. |
| S3 | `Icon/Common/Sound`, `Icon/Common/Music`, `Icon/Common/Vibrate`, `Icon/Common/Language` (tìm theo tên trong 07A) | giữ | Icon cartoon cùng nét icon booster: loa, nốt nhạc đôi, điện thoại rung có vạch rung, quả cầu + bong bóng chat. Vàng/tím chủ đạo, viền tối dày. |
| S4 | `Game/Velvet/HintBanner` (976:45161) | 9-slice 420×72 | Vá: cột giữa còn đường nối khi kéo rộng. Cột giữa phải giống hệt nhau từng pixel theo chiều ngang. |

Frame duyệt 07B: `Đợt 19 · <ngày> · Cài đặt` — popup Cài đặt (màn 05) chụp trước/sau + băng gợi ý kéo 300/420/480. Xuất PNG vào `Assets/_Game/ArtV4/Images/Velvet/` (bản trùng tên để `ArtV4/Export/DOT19/Replacements`). Không tạo node cấp page. Báo cáo rồi dừng chờ Claude.

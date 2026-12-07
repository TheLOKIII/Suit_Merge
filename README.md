# Suit Merge

Game giải đố ghép lá bài theo chất (♥ ♦ ♣ ♠) trên bàn ô vuông màn dọc: kéo lá đơn hoặc khối đôi thả xuống bàn, ghép 3 lá cùng hạng để lên hạng cao hơn và kích hoạt hiệu ứng chất, vượt qua 50 màn chơi (cùng chế độ Vô tận) với 3 chủ đề hình ảnh & âm thanh (**Velvet**, **Thủy Mặc**, **Neon**).

## Yêu cầu
- **Unity 6000.3.15f1** (Unity 6.3 LTS), Universal Render Pipeline 2D.
- Các gói Unity (gồm **Unity Ads 4.4.2**, **Unity IAP 5.1.2**, Input System, uGUI, TextMeshPro) tự tải theo `Packages/manifest.json` khi mở dự án.

## Mở & chạy dự án
1. Tải về: `git clone https://github.com/TheLOKIII/Suit_Merge.git`
2. Mở Unity Hub → **Add** → chọn thư mục dự án → mở bằng **Unity 6000.3.15f1**.
3. Mở scene `Assets/_Game/Scenes/Loading.unity` và bấm **Play**.

## Cấu trúc dự án (`Assets/_Game/`)
Mọi nội dung của game nằm gọn trong **`Assets/_Game/`**, tách riêng từng nhóm chức năng rõ ràng:

| Thư mục | Nội dung |
|---|---|
| `Assets/_Game/Art/` | **100% Hình ảnh & Atlas:** `Images/` (ảnh 3 theme Velvet, Ink, Neon, Common, App), `Effects/` (ảnh hiệu ứng & chất dùng chung), `Atlas/` (4 Sprite Atlas) |
| `Assets/_Game/Audio/` | **100% Âm thanh:** 153 hiệu ứng SFX & 3 bản nhạc nền chia theo `Velvet/`, `Ink/`, `Neon/` |
| `Assets/_Game/Data/` | **100% Dữ liệu & Cấu hình:** `Levels/` (50 màn L1–L50), `Localization/` (`strings.json` Việt/Anh), `Config/` (cấu hình quảng cáo mẫu), `Themes/` (skin, bảng âm, hiệu ứng & tài nguyên 3 theme) |
| `Assets/_Game/Fonts/` | **100% Font & Material chữ:** font Baloo 2, material viền/bóng chữ theo `Velvet/`, `Ink/`, `Neon/` và font số hạng `Rank/` |
| `Assets/_Game/Prefabs/` | **Prefab dùng lặp lúc chơi:** lá bài (`Cards/`) và ô bàn chơi (`Velvet/Cell_Velvet`) |
| `Assets/_Game/Scenes/` | **3 Scene chính:** `Loading.unity` → `Home.unity` → `Game.unity` |
| `Assets/_Game/Scripts/Core/` | **Tầng Luật chơi** (C# thuần, không phụ thuộc Unity): bàn chơi, ghép 3, hiệu ứng chất, vật cản, booster, tiến trình, luật QC/IAP/Firebase, bot mô phỏng |
| `Assets/_Game/Scripts/View/` | **Tầng Hiển thị:** bàn, lá bài, tay kéo lá, HUD, Cửa hàng, Bộ sưu tập, 21 popup, hoạt ảnh, đổi theme |
| `Assets/_Game/Scripts/App/` | **Tầng Điều phối & Dịch vụ:** luồng Loading / Home / Game, lưu tiến trình, Unity Ads, Unity IAP 5, Firebase Analytics & Crashlytics |
| `Assets/_Game/Scripts/Editor/` | **Công cụ Unity Editor (menu `Suit Merge`):** `Builders/` (21 script tự dựng toàn bộ scene & UI) và `Tools/` (kiểm tra level, mô phỏng, tối ưu, build, Firebase) |
| `Assets/_Game/Tests/EditMode/` | **Bộ test tự động** (620+ bài test kiểm tra luật game, màn chơi và cấu trúc dự án) |

> **Lưu ý về Prefab:** Toàn bộ 21 popup, HUD và trang Cửa hàng/Home được hệ thống `Scripts/Editor/Builders/` dựng tự động vào 3 scene (qua menu **Suit Merge › Velvet › Dựng lại tất cả**) để đồng bộ giao diện 3 theme, nên `Prefabs/` chỉ giữ các đối tượng nhân bản lặp lại khi chơi (lá bài, ô bàn).

## Bản quyền
- Font **Baloo 2** — SIL Open Font License (xem `Assets/_Game/Fonts/OFL.txt`).

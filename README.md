# Suit Merge

[Hồ sơ thiết kế 50 màn và kết quả mô phỏng](Docs/LevelDesign/README.md) · [Bản in 20 trang](Docs/LevelDesign/SuitMerge-LevelDesign.pdf)

![Unity](https://img.shields.io/badge/Unity-6000.3%20LTS-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-URP%202D-239120?logo=csharp&logoColor=white)
![Levels](https://img.shields.io/badge/Levels-50%20%2B%20Endless-6A3DE8)
![Themes](https://img.shields.io/badge/Themes-Velvet%20%7C%20Ink%20%7C%20Neon-E6A817)
![Tests](https://img.shields.io/badge/EditMode%20Tests-639%20Passed-2EA44F)
![Languages](https://img.shields.io/badge/Languages-VI%20%7C%20EN-0969DA)

**Suit Merge** là tựa game giải đố ghép lá bài theo chất (**♥ Cơ · ♦ Rô · ♣ Chuồn · ♠ Bích**) trên bàn ô vuông màn hình dọc, phát triển bằng **Unity 6 (URP 2D)**. Người chơi kéo thả lá đơn hoặc khối đôi lên bàn, ghép 3 lá cùng hạng để thăng hạng tới lá Át, kích hoạt hiệu ứng chất đặc trưng và chinh phục **50 màn chơi** cùng chế độ **Vô tận (Endless)**.

---

## Tính năng nổi bật

- **Cơ chế ghép bài & 4 hiệu ứng chất riêng biệt:**
  - Ghép 3+ lá cùng hạng để thăng hạng và tạo chuỗi **Chain / Combo**; mở rộng chiến thuật với **khối đôi xoay 4 hướng**.
  - Mỗi chất kích hoạt kỹ năng riêng khi ghép đồng chất: **♦ Rô** (nhân điểm), **♥ Cơ** (nhảy bậc), **♣ Chuồn** (lan tỏa), **♠ Bích** (nổ phép phá vật cản).
- **50 màn chơi cân bằng bằng mô phỏng + Chế độ Vô tận:**
  - Phân nhịp độ khó rõ ràng (Màn thường, Màn Khó ×2 coin, Màn Rất Khó ×3 coin với hiệu ứng & âm thanh riêng).
  - **5 loại vật cản:** Đá nhiều máu, Lá úp, Băng 2 lớp, Ô Ấn kích hoạt chất và Bom đếm ngược.
  - **4 Booster chiến thuật:** Hoàn tác (*Undo*), Đổi lá (*Swap*), Búa (*Hammer*), Lá vạn năng (*Joker*).
- **3 Chủ đề toàn ứng dụng (Theme):**
  - **Velvet** (mặc định), **Thủy Mặc** (*Ink*), **Midnight Neon** (*Neon*) — đổi đồng bộ toàn bộ hình ảnh, font số hạng lá bài, hiệu ứng FX, nhạc nền và 45 hiệu ứng âm thanh SFX.
  - Tối ưu bộ nhớ bằng cơ chế **nạp lười theo theme** (`Resources/Skins`).
- **Song ngữ Việt – Anh hoàn chỉnh:**
  - Tự động đổi toàn bộ giao diện, hướng dẫn, định dạng dấu phân cách số và quy đổi giá Cửa hàng (**VNĐ ↔ USD chuẩn Google Play**).
- **Tích hợp sẵn dịch vụ vận hành & tối ưu di động:**
  - **Unity LevelPlay 9.7.1** (quảng cáo Unity Ads dạng đấu giá: Rewarded + Interstitial), **Unity IAP 5.1.2** (15 gói sản phẩm + Khôi phục giao dịch), **Firebase Analytics & Crashlytics**.
  - Tối ưu dung lượng build: nén ảnh nền tảng **ASTC / BC7**, **4 Sprite Atlas V2** theo theme và nén **Vorbis 50%** cho 153 file SFX.

---

## Kiến trúc mã nguồn

Dự án tách bạch rõ ràng theo kiến trúc 4 tầng để giữ phần luật chơi độc lập hoàn toàn với Unity Engine:

```text
SuitMerge.Core   (C# thuần, 0 phụ thuộc Unity — luật chơi, 50 màn, vật cản, booster, Shop, bot mô phỏng)
       ▲
SuitMerge.View   (Hiển thị UI, bàn chơi, lá bài, hoạt ảnh, HUD, 21 popup, Cửa hàng, đổi theme)
       ▲
SuitMerge.App    (Điều phối 3 scene Loading → Home → Game, lưu tiến độ, Ads, IAP, Firebase)

SuitMerge.Editor (Bộ tự dựng 3 scene & công cụ cân bằng level, tối ưu tài nguyên, xuất build)
SuitMerge.Tests  (639 EditMode Unit Tests kiểm tra tự động luật game, màn chơi và cấu trúc dự án)
```

---

## Tổ chức thư mục (`Assets/_Game/`)

Toàn bộ tài nguyên và mã nguồn nằm gọn trong **`Assets/_Game/`**, phân chia rành mạch theo từng nhóm chức năng:

| Thư mục | Vai trò |
|---|---|
| `Assets/_Game/Art/` | **Hình ảnh & Atlas:** `Images/` (ảnh 3 theme Velvet, Ink, Neon, Common, App), `Shared/` (ảnh hiệu ứng & chất dùng chung), `Atlas/` (4 Sprite Atlas) |
| `Assets/_Game/Audio/` | **Âm thanh:** 153 hiệu ứng SFX & 3 bản nhạc nền chia riêng theo `Velvet/`, `Ink/`, `Neon/` |
| `Assets/_Game/Data/` | **Dữ liệu & Cấu hình:** `Levels/` (50 màn L1–L50), `Localization/` (`strings.json` Việt/Anh), `Config/` (cấu hình mẫu), `Themes/` (dữ liệu skin, bảng âm, hiệu ứng 3 theme) |
| `Assets/_Game/Fonts/` | **Font & Material chữ:** Baloo 2, material viền/bóng theo 3 theme và font số hạng `Rank/` |
| `Assets/_Game/Prefabs/` | **Prefab dùng lặp lúc chơi:** lá bài (`Cards/`) và ô bàn chơi (`Cell_Velvet.prefab`) |
| `Assets/_Game/Scenes/` | **3 Scene chính:** `Loading.unity` → `Home.unity` → `Game.unity` |
| `Assets/_Game/Scripts/` | **Mã nguồn C#** chia 4 tầng `Core/`, `View/`, `App/` và `Editor/` (`Builders/`, `Tools/`) |
| `Assets/_Game/Tests/` | **639 bài test tự động** (`EditMode/`) đảm bảo ổn định luật chơi & cân bằng màn |

> **Cơ chế dựng giao diện:** Toàn bộ 21 popup, HUD và các màn hình Home / Cửa hàng / Bộ sưu tập được hệ thống `Scripts/Editor/Builders/` tự dựng đồng bộ vào 3 scene (qua menu **Suit Merge › Dựng scene › Dựng lại tất cả**), giúp thay đổi bố cục và 3 theme luôn nhất quán.

---

## Hướng dẫn mở & chạy dự án

### Yêu cầu
- **Unity `6000.3.15f1`** (Unity 6.3 LTS), Universal Render Pipeline (URP 2D).
- Các gói phụ thuộc (**Unity LevelPlay 9.7.1**, **Unity IAP 5.1.2**, **External Dependency Manager**, Input System, uGUI, TextMeshPro) tự động tải theo `Packages/manifest.json`.

### Các bước chạy
1. Tải mã nguồn về máy:
   ```bash
   git clone https://github.com/TheLOKIII/Suit_Merge.git
   ```
2. Mở **Unity Hub** → **Add** → chọn thư mục dự án → mở bằng **Unity `6000.3.15f1`**.
3. Mở scene `Assets/_Game/Scenes/Loading.unity` và nhấn **Play**.

### Lưu ý khi mở từ GitHub
Vì lý do bảo mật, một số tệp **không được đưa lên kho mã công khai**:

| Không có trong repo | Ảnh hưởng khi chạy bản tải về |
|---|---|
| Firebase Unity SDK (`Assets/Firebase/`) và `google-services.json` | Game vẫn chạy bình thường; các sự kiện Analytics chỉ được ghi ra Console với tiền tố `[Suit Merge · Firebase]` |
| Mã quảng cáo thật (`monetization_config.local.json`) | Tệp mẫu `monetization_config.json` chỉ chứa giá trị giả; nút xem quảng cáo báo *"Chưa tải được quảng cáo"* |
| Player Settings đã chỉnh (tên công ty, mã gói, màn dọc, biểu tượng) | Được ghi lại tự động bằng menu **Suit Merge › Build › 1 · Cài đặt build** trước khi build |

Toàn bộ mã nguồn, dữ liệu 50 màn, hình ảnh, âm thanh và 3 scene đều có đầy đủ trong repo.

---

## Build

Thực hiện lần lượt trong menu **Suit Merge › Build** của Unity Editor:

1. **1 · Cài đặt build (Player Settings)** — ghi tên công ty, mã gói `com.vutrong.suitmerge`, phiên bản `1.0.0`, màn hình dọc, cửa sổ Windows 540×1200 và biểu tượng ứng dụng.
2. **2 · Kiểm trước build** — kiểm tra đủ 3 scene và đủ dữ liệu 3 theme.
3. **Build APK (Android)**, **Build Windows** hoặc **Build cả hai** — bản build được xuất ra thư mục `Builds/` (không đưa lên git).

> Build Android cần cài module **Android Build Support** trong Unity Hub (Android dùng IL2CPP, ARM64). Trước khi build Android, chạy **Assets › External Dependency Manager › Android Resolver › Force Resolve** để tải thư viện Android của LevelPlay và Firebase.

---

## Bản quyền tài nguyên
- Font **Baloo 2** — SIL Open Font License (`Assets/_Game/Fonts/OFL.txt`).
- Các font số hạng lá bài (`Abril Fatface`, `Kaisei Tokumin`, `Oxanium`) — SIL Open Font License (`Assets/_Game/Fonts/Rank/`).

# Codex — Đợt 13b · Shop v3 cho Thủy Mặc + Midnight Neon (25/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md` (mục “Bổ sung 24/11”: **bố cục dọc, không dịch section sang ngang**, kể cả 00B và 07A). Đợt 13 (Velvet) **đã duyệt đạt**. Từ đây Claude của cuộc trò chuyện này quản lý toàn bộ Shop v3; Codex **chỉ làm art + component** theo spec này.
> Claude đang tự làm song song: ghép trang Shop v3 vào các màn luồng (06, 07, 49–51) và thêm “Khôi phục giao dịch”. **Codex không đụng màn luồng (section 01) và frame 865:59503.**

## Việc
Làm bộ S1–S5 cho **Thủy Mặc** và **Midnight Neon**: **giữ nguyên dáng, kích thước, lề 9-slice, cách dựng** như bộ Velvet đã duyệt (xem `CODEX_PROMPT_Dot13_ShopV3.md` và component `864:59504…59525`), chỉ đổi vật liệu:
| Slot | Thủy Mặc (nền giấy sáng) | Midnight Neon (nền xanh đêm) |
|---|---|---|
| S1 TitlePlaque | Bảng **gỗ sơn son** đỏ thẫm viền đồng, đuôi ruy băng **giấy dó** vẽ liền | Bảng **kim loại tối** viền neon cyan phát sáng nhẹ, đuôi ruy băng kính tối vẽ liền |
| S2 SectionHeader ×5 màu | Dải giấy/lụa + bảng sơn mài; viền đồng giữ nguyên ở mọi màu | Dải kính tối + bảng kim loại; viền neon giữ nguyên ở mọi màu |
| S3 PackPanel Normal/Featured | Lòng **giấy dó kem** (tối hơn nền màn #F5EBDD một bậc), viền gỗ nâu; Featured viền đồng-vàng dày + quầng ấm | Lòng **kính xanh đêm**, viền kim loại; Featured viền neon cyan dày + quầng |
| S4 ItemSlot | Ô lõm giấy, viền nâu mực mảnh | Ô lõm kính, viền cyan mảnh |
| S5 ItemTray | Khay gỗ lõm | Khay kim loại lõm |
Chữ trên S1/S2 là trắng viền đậm (do màn ghi) → **lòng bảng phải đủ tối** để chữ trắng đọc rõ ở cả Thủy Mặc. Không chữ/số trong art.

## Figma
- Tạo component **`Shop/Ink/…` và `Shop/Neon/…`** cùng tên lá, cùng variant (`Color=Red/Orange/Purple/Blue/Green`, `Type=Normal/Featured`) như Velvet, đặt trong `Components · J` ngay dưới nhóm SHOP V3 Velvet (y ≈ 5080 trở xuống). Cách dựng S3/S5 9-slice giống Velvet (9 rect CROP).
- Thêm hàng vào bảng J (`738:16964`) cho cột Thủy Mặc/Neon của 5 slot. **Nếu cần nới chiều cao: chỉ nới section 07A, không đổi x của bất kỳ section nào; ghi lại trong báo cáo.**
- Frame duyệt `Đợt 13b · 25/11/2026` trên page Lịch sử duyệt, dưới Đợt 13 (`865:59503`): mỗi theme 1 hàng gồm S1 + 5 màu S2 + S3 Normal/Featured ở 452×460 và 141×200 + S4 + S5, đặt trên nền màn của theme.

## Xuất
`Assets/_Game/ArtV4/Images/Ink/` và `.../Neon/`: `ShopTitlePlaque.png` (600×152), `ShopSectionHeader_<Màu>.png` ×5 (1000×128), `ShopPackPanel_Normal/Featured.png` (512², border 96), `ShopItemSlot.png` (144²), `ShopItemTray.png` (256², border 48). Master: `ArtV4/<Theme>/Masters/`. Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT13B/`. Không file tạm trong repo. **Dừng chờ Claude.**

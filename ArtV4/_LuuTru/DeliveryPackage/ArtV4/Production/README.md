# Suit Merge — Art v4

Bộ hình ảnh và giao diện mới nằm trong đúng trang **Suit Merge — Art v4** của file Figma đã cung cấp.

[Mở trang hướng dẫn và chọn theme](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=357-46786).

## Đã bàn giao

- Ba theme: Velvet Night, Thủy Mặc, Midnight Neon. Mỗi theme có nền, chất liệu bài, button/HUD/panel, bốn booster, blocker, banner thắng và cách chuyển động riêng. Một số icon điều hướng và dấu nhận diện thương hiệu dùng chung.
- 48 màn/trạng thái mỗi theme, tổng 144: Loading, Home, chọn màn, trước màn, Level, Endless, Settings, Shop, Collection, mua/chơi thử theme, các popup kết quả, tạm dừng, hết chỗ, mở khóa và tutorial.
- Bộ 48 tổ hợp bài thường 2–K × bốn chất; tám master số/hoàng gia mỗi theme. Số và chất là layer riêng. J/Q/K chỉ có viền/chi tiết nhấn, không có nhân vật. ♥♦ đỏ; ♣♠ đen.
- Bốn booster × tám trạng thái mỗi theme. Giá/mở khóa: Undo 60/L4; Swap 80/L12; Hammer 120/L18; Joker 150/L23.
- 13 trạng thái blocker/ô ấn mỗi theme: đá HP3/2/1; hai lưng bài; băng 2/1; bom an toàn/nguy hiểm; bốn chất ấn. Băng chỉ nằm góc trên phải/dưới trái, không che chất và số.
- Sáu họ goal với các trạng thái đầu/tiến độ/hoàn thành; mẫu tay đơn, đôi ngang/dọc, Next và preview đặt hợp lệ/sai.
- 36 demo timeline Figma, kèm ba MP4. Đây là demo chuyển động; không thay thế event gameplay của Unity.
- 136 PNG nhập Unity: 75 sprite UI cắt riêng, raster artwork và ba atlas nguồn. 27 WAV: mỗi theme có một loop nhạc 32 giây và tám SFX mới.

## Mở trong Unity

1. Mở `Assets/_Game/ArtV4/Scenes/ArtV4Preview.unity`, bấm Play. Ba nút trên cùng đổi theme; đây là scene xem asset riêng, không phải level có thể chơi.
2. Cấu hình nằm ở `Assets/_Game/ArtV4/Data/{Velvet,Ink,Neon}`: Cards, UI, FX, Audio, Theme và prefab Card.
3. Menu **Suit Merge → Art v4 → Build asset pack and preview** nhập lại ảnh và dựng lại các cấu hình/scene xem thử. Menu này ghi đè các asset được sinh trong thư mục ArtV4; không dùng để giữ chỉnh sửa thủ công trên các file sinh đó.
4. Khi nối vào game, gán CardTheme/UiTheme/FxTheme/SfxTheme tương ứng. Những scene Game/Sandbox hiện tại chưa được thay toàn bộ giao diện. Layout bài trong scene xem thử đã theo bản mới; CardView hiện có vẫn giữ layout cũ và cần cập nhật khi tích hợp.

PNG dùng PPU 200, Clamp, Bilinear, không mipmap. Sprite UI có border 9-slice trong `Assets/_Game/ArtV4/Data/import-specs.json`. Số hạng, số đếm bom, giá, goal và chữ trên nút không được bake vào artwork. Không đưa PNG atlas nguyên tấm vào một Image gameplay; dùng các sprite đã cắt.

## Phân biệt asset và tính năng

**Đã kiểm tra trong Unity:** compile thành công; nhập 136 PNG; ba bộ cấu hình không thiếu tham chiếu; scene xem thử được tạo. Báo cáo: `unity-validation.json` và `unity-build.log`.

**Chưa triển khai gameplay mới:** luật Swap/Hammer/Joker, blocker P1, Shop/Collection/save/theme switching của game thật. Asset, màn hình và tutorial của chúng đã chuẩn bị trong Figma. Không coi prototype navigation hoặc preview scene là bằng chứng đã code các tính năng này.

**Luật còn mở:** Joker thả vào ô không tạo merge. Các điểm người dùng đánh dấu giả định vẫn là giả định: tie-break rank/chất của Joker; ưu tiên sát thương Bích so với kề cạnh; điểm đá do Hammer; lá bom sau khi nổ. Nguồn chi tiết nằm trong `../PRODUCTION-DECISIONS.md`.

Shop dùng đúng theme 0/500/700 coin và bốn giá booster; số dư 640 là trạng thái minh họa. Tab Coin bị bỏ do chưa có nội dung chốt. Không có IAP hoặc quảng cáo nhận coin giả. Màn 09 dùng goal tạo 9/1 lần, 2.800 điểm và thưởng 20 coin theo JSON hiện tại.

Audio mới là **bản tổng hợp thử**, chưa phải âm thanh thu/master cuối. Thủy Mặc sử dụng âm gảy tổng hợp, không phải bản thu đàn tranh. Các event chưa thay âm trong SfxTheme vẫn kế thừa âm hiện có. `Audio/audio-validation.json` xác nhận file không im lặng hoặc clipping; chưa đánh giá âm thanh bằng nghe trên thiết bị.

## Tệp và nguồn

- `Masters/`: artwork raster được chọn. `Atlases/`: xuất sạch từ Figma, không có chữ/số. Bản băng cũ bị loại nằm ngoài gói ở `ArtV4/SourceDrafts`.
- `Previews/`: video và các frame đầu/giữa/cuối đã dùng kiểm tra chuyển động.
- `asset-manifest.json` / `.csv`: kích thước, theme, node Figma nguồn và đường dẫn ảnh Unity. `figma-index.json`: ID các nhóm giao diện, blocker, motion và atlas.
- `generate-audio.cjs`: nguồn âm thanh tổng hợp; `prepare-unity.cjs`, `slice-atlases.cjs`, `build-manifest.cjs`: các bước đóng gói.
- Ảnh vật thể/nền được tạo bằng công cụ tạo ảnh theo hướng casual 2.5D đã duyệt. Icon chất giữ từ component Figma hiện có; chữ dùng font Baloo 2 của dự án. Prompt và lịch sử nguồn nằm trong các file `ArtV4/production-*-prompts.json`.

Unity có scene và cấu hình tham chiếu script/font của dự án này; đây không phải một package Unity độc lập cho dự án trống.

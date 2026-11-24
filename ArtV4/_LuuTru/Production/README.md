# Suit Merge — Art v4 · Revision 2

Bộ hình ảnh và giao diện mới nằm trong đúng trang **Suit Merge — Art v4** của file Figma đã cung cấp.

[Xem Loading / Home / Blocker đã sửa](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=371-48876). [Trang hướng dẫn và chọn theme](https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW/?node-id=357-46786).

## Thay đổi theo feedback mới

- Loading: ba lá trên logo có hạng/chất; hàng J/Q/K phía dưới nhỏ hơn 20%, lượn sóng lệch nhịp theo chu kỳ 1,2 giây. Figma có thanh tải và các mốc phần trăm không chồng chữ.
- Home: cảnh bàn bài riêng được tạo ảnh cho từng theme, ví coin, chương hiện tại, nút chơi theo màn, tiến độ 8/10 và kỷ lục Vô tận. Không bổ sung mạng sống, No Ads hoặc Quest khi game chưa có luật cho chúng. Tiến độ/coin hiện là dữ liệu minh họa của bản thiết kế.
- Blocker trên bàn không dùng icon vật thể. Đá là ô bài có dải khóa chìm/vết nứt; lá úp dùng mặt sau cùng khổ bài; băng bám viền; bom dùng khung đếm tích hợp; ấn nằm ở sàn. Component được sửa tại master nên các bản màn, tutorial và motion dùng chúng cùng cập nhật.
- Hàng booster có nền đỡ để không lẫn vào họa tiết. Đã bỏ chữ hướng dẫn chồng nhau. Bàn có blocker được ghi là bàn mẫu, không gắn nhầm vào luật mở khóa của màn 09.
- `Previews/*-revision2.mp4` và `.png` là bản xem mới. Các MP4 motion cũng đã xuất lại bằng bộ surface mới.

## Đã bàn giao

- Ba theme: Velvet Night, Thủy Mặc, Midnight Neon. Mỗi theme có nền, chất liệu bài, button/HUD/panel, bốn booster, blocker, banner thắng và cách chuyển động riêng. Một số icon điều hướng và dấu nhận diện thương hiệu dùng chung.
- 48 màn/trạng thái mỗi theme, tổng 144: Loading, Home, chọn màn, trước màn, Level, Endless, Settings, Shop, Collection, mua/chơi thử theme, các popup kết quả, tạm dừng, hết chỗ, mở khóa và tutorial.
- Bộ 48 tổ hợp bài thường 2–K × bốn chất; tám master số/hoàng gia mỗi theme. Số và chất là layer riêng. J/Q/K chỉ có viền/chi tiết nhấn, không có nhân vật. ♥♦ đỏ; ♣♠ đen.
- Bốn booster × tám trạng thái mỗi theme. Giá/mở khóa: Undo 60/L4; Swap 80/L12; Hammer 120/L18; Joker 150/L23.
- 13 trạng thái blocker/ô ấn mỗi theme: đá HP3/2/1; hai lưng bài; băng 2/1; bom an toàn/nguy hiểm; bốn chất ấn. Viền băng mỏng với vết rạn ở góc trên phải/dưới trái, không che chất và số. Các overlay được xuất riêng để ghép trên hạng/chất bất kỳ.
- Sáu họ goal với các trạng thái đầu/tiến độ/hoàn thành; mẫu tay đơn, đôi ngang/dọc, Next và preview đặt hợp lệ/sai.
- 36 demo timeline Figma, kèm ba MP4. Đây là demo chuyển động; không thay thế event gameplay của Unity.
- 154 PNG nhập Unity: 75 sprite UI cắt riêng, surface/overlay, raster artwork và ba atlas nguồn. 27 WAV: mỗi theme có một loop nhạc 32 giây và tám SFX mới.

## Mở trong Unity

1. Mở `Assets/_Game/ArtV4/Scenes/ArtV4Preview.unity`, bấm Play. Hàng đầu đổi theme; hàng thứ hai chọn Loading, Home hoặc Blocker/Bài. Scene mặc định mở Home. Đây là scene xem asset riêng, không phải level có thể chơi.
2. Cấu hình nằm ở `Assets/_Game/ArtV4/Data/{Velvet,Ink,Neon}`: Cards, UI, FX, Audio, Theme và prefab Card.
3. Menu **Suit Merge → Art v4 → Build asset pack and preview** nhập lại ảnh và dựng lại các cấu hình/scene xem thử. Menu này ghi đè các asset được sinh trong thư mục ArtV4; không dùng để giữ chỉnh sửa thủ công trên các file sinh đó.
4. Khi nối vào game, gán CardTheme/UiTheme/FxTheme/SfxTheme tương ứng. Những scene Game/Sandbox hiện tại chưa được thay toàn bộ giao diện. Layout bài trong scene xem thử đã theo bản mới; CardView hiện có vẫn giữ layout cũ và cần cập nhật khi tích hợp.

PNG dùng Clamp, Bilinear, không mipmap. UI xuất @2x dùng PPU 200; surface xuất @4x dùng PPU 400 theo `Assets/_Game/ArtV4/Data/native-imports.json`. Sprite UI có border 9-slice trong `Assets/_Game/ArtV4/Data/import-specs.json`. Số hạng bài chơi, số đếm bom, giá, goal và chữ trên nút không bake vào artwork; logo thương hiệu là ảnh xuất từ chữ/component Figma. Không đưa PNG atlas nguyên tấm vào một Image gameplay; dùng các sprite đã cắt.

Thứ tự ghép lớp: sàn/ấn → mặt bài + chất/hạng → băng → khung/số đếm bom → VFX. `Theme.bomb` là overlay nguy hiểm, `safeBombOverlay` là bản bình thường; số đếm vẫn là text riêng. `sigils[]` theo thứ tự H/D/C/S.

Loading trong scene xem thử có tiến độ demo và tự sang Home. Khi nối với loader thật, tắt `animateLoadingDemo` và gọi `SetLoadingProgress(float)` bằng tiến độ thật. Không dùng thời gian demo làm tiến độ tải của game nộp.

## Phân biệt asset và tính năng

**Đã kiểm tra trong Unity:** compile thành công; nhập 154 PNG; ba bộ cấu hình không thiếu tham chiếu. Đã chạy Play Mode qua 9 tổ hợp (3 theme × Loading/Home/Blocker), kiểm tra canvas/ảnh/chữ và không ghi nhận lỗi runtime. Báo cáo nhập: `unity-validation.json`; kiểm tra Play Mode: `../Revision2/preview-validation.json`. Hình ảnh/chuyển động được kiểm tra bằng bản Figma và frame xuất từ video; đây không phải kiểm tra đồ họa trên thiết bị di động.

**Chưa triển khai gameplay mới:** luật Swap/Hammer/Joker, blocker P1, Shop/Collection/save/theme switching của game thật. Asset, màn hình và tutorial của chúng đã chuẩn bị trong Figma. Không coi prototype navigation hoặc preview scene là bằng chứng đã code các tính năng này.

**Luật còn mở:** Joker thả vào ô không tạo merge. Các điểm người dùng đánh dấu giả định vẫn là giả định: tie-break rank/chất của Joker; ưu tiên sát thương Bích so với kề cạnh; điểm đá do Hammer; lá bom sau khi nổ. Nguồn chi tiết nằm trong `../PRODUCTION-DECISIONS.md`.

Shop dùng đúng theme 0/500/700 coin và bốn giá booster; số dư 640 là trạng thái minh họa. Tab Coin bị bỏ do chưa có nội dung chốt. Không có IAP hoặc quảng cáo nhận coin giả. Màn 09 dùng goal tạo 9/1 lần, 2.800 điểm và thưởng 20 coin theo JSON hiện tại.

Audio mới là **bản tổng hợp thử**, chưa phải âm thanh thu/master cuối. Thủy Mặc sử dụng âm gảy tổng hợp, không phải bản thu đàn tranh. Các event chưa thay âm trong SfxTheme vẫn kế thừa âm hiện có. `Audio/audio-validation.json` xác nhận file không im lặng hoặc clipping; chưa đánh giá âm thanh bằng nghe trên thiết bị.

## Tệp và nguồn

- `Masters/`: artwork raster được chọn. `Atlases/`: xuất sạch từ Figma, không có chữ/số. Bản băng cũ bị loại nằm ngoài gói ở `ArtV4/SourceDrafts`.
- `Previews/`: video và các frame đầu/giữa/cuối đã dùng kiểm tra chuyển động.
- `asset-manifest.json` / `.csv`: kích thước, theme, node Figma nguồn và đường dẫn ảnh Unity. `figma-index.json`: ID các nhóm giao diện, blocker, motion và atlas.
- `generate-audio.cjs`: nguồn âm thanh tổng hợp; `prepare-unity.cjs`, `slice-atlases.cjs`, `build-manifest.cjs`: các bước đóng gói.
- Cảnh Home, nền và icon chức năng được tạo bằng công cụ tạo ảnh theo hướng casual 2.5D đã duyệt. Blocker Revision 2 dùng layer hình học chỉnh sửa được để khớp mặt bài, không dùng icon vật thể. Icon chất giữ từ component Figma hiện có; chữ dùng font Baloo 2 của dự án. Prompt Home mới nằm tại `ArtV4/Revision2/home-prompts.json`, dùng công cụ imagegen tích hợp.

Unity có scene và cấu hình tham chiếu script/font của dự án này; đây không phải một package Unity độc lập cho dự án trống.

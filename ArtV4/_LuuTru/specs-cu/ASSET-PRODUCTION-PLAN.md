# Suit Merge — kế hoạch hoàn thiện asset

Nguồn: Scripts/Core, Scripts/View, Data/Levels trong dự án hiện tại; ghi chú tham khảo ở trang Figma gốc; các quyết định hình ảnh trong cuộc trò chuyện. Đây là kế hoạch, không phải chứng nhận các tính năng đã được triển khai.

## 1. Phạm vi và nguyên tắc

- Phong cách: casual hoạt hình 2.5D như banner cúp/kèn đã duyệt; khối tròn, viền rõ, ánh sáng rộng, tím/vàng chủ đạo ở theme đầu.
- Lá bài: chất trên trái, hạng dưới phải; H/D đỏ, C/S đen; J/Q/K dùng chữ và trang trí nhẹ, không có nhân vật.
- Gameplay ghép nhóm cùng hạng kề 4 hướng; chất quyết định hiệu ứng khi nhóm cùng chất và hiệu ứng đã mở.
- Không thêm điều khiển hoặc mô tả cơ chế chỉ vì có icon đẹp. Tăng hạng là hiệu ứng Cơ, không phải booster độc lập trong enum hiện tại.
- Asset minh họa: tạo ảnh. Chữ, hạng, số đếm, progress, vùng chạm, button states và layout: layer/code chỉnh sửa được.
- Hoàn thiện một theme và kiểm tra trong Unity trước khi nhân sang hai theme khác.

## 2. Trạng thái thực tế

- BoosterType: Undo, Swap, Hammer, Joker. Level 1–3 không mở booster, level 4–10 khai báo Undo. Core/View/Boosters chưa có triển khai hoàn chỉnh. Sandbox có snapshot/restore; nguồn Endless chưa được khôi phục đầy đủ theo ghi chú hiện tại.
- BlockerType: Stone, FaceDown, Ice, Bomb. Cell có Sigil. LevelLoader hiện từ chối token blocker, Board.FromTokens mới nhận ô trống, ô không tồn tại và lá thường. Các mục tiêu SigilTrigger/ClearBlocker mới khai báo, GoalTracker chưa cộng tiến độ cho chúng.
- Có Level và Endless, bàn 4x4/5x5, lá đơn/khối đôi, 4 hiệu ứng chất, các popup thắng/thua/tạm dừng/cài đặt/chọn màn/hết chỗ khối đôi/mở khóa.
- Nhóm K tạo Ace như một sự kiện; Ace không phải lá thường nằm lâu trên bàn. Có 48 tổ hợp hạng/chất thường: 2–10, J,Q,K × 4.
- Level 09 thực tế: tạo hạng 9 một lần và đạt 2.800 điểm, mở Undo; không được dùng hàng nút mẫu làm cấu hình level thật.

## 3. Danh mục asset và trạng thái

### Bài, bàn, tay bài

- Mặt bài thường, mặt J/Q/K nhấn nhẹ, bóng bài, lưng bài, 4 chất, chữ hạng editable; 48 tổ hợp dựng từ component dùng chung.
- Joker riêng; Ace dùng cho khoảnh khắc nâng cấp/kết thúc chuỗi và icon mục tiêu.
- Bàn 4x4/5x5; ô trống, có bài, ô không tồn tại, đặt hợp lệ, đặt không hợp lệ, chọn, vùng ảnh hưởng và bàn gần đầy.
- Tay bài đơn; khối đôi ngang/dọc; Next đơn/đôi; mũi tên xoay; thứ tự xử lý 1/2; vùng kéo và preview.

### Booster — bốn loại

| Booster | Định hướng hình | Cần làm rõ/kiểm tra luật |
|---|---|---|
| Undo | Đồng hồ cát vàng tím hoặc mũi tên quay lại, chọn một biểu tượng chính | Trạng thái phục hồi, tiêu hao, hỗ trợ Endless |
| Swap | Hai lá bài với mũi tên đổi | Popup hiện mô tả đổi lá Next; chốt chính xác đối tượng đổi, không dùng hình hai ô trên bàn nếu không đổi chúng |
| Hammer | Búa hoạt hình vàng/tím cùng nét với cúp | Chọn đối tượng phá; tương tác đá/băng/bom/ô không tồn tại |
| Joker | Lá bài đặc biệt với biểu tượng mặt nạ/mũ hề | Chọn hạng khớp, xử lý nhiều nhóm, chất trung tính và hiệu ứng chất |

Mỗi booster cần: ảnh gốc trong suốt, icon nhỏ, locked, available, pressed, selected/targeting, hết số lượng, bị chặn bởi luật, trạng thái đang dùng; số lượng hoặc giá chỉ hiển thị khi có cơ chế thực. Có vùng chọn hợp lệ/không hợp lệ, nút hủy và tutorial ngắn. Trạng thái được dựng bằng layer dùng chung, không cần tạo ảnh AI riêng cho từng trạng thái.

### Blocker và ô đặc biệt

| Loại | Asset cần có | Luật còn phụ thuộc |
|---|---|---|
| Đá | 3/2/1 HP theo hướng tham khảo, nứt tăng dần, hit, vỡ, mảnh nhỏ, icon mục tiêu | HP cuối cùng, nguồn gây sát thương, mất mấy HP mỗi sự kiện |
| Lá úp | Lưng bài khác lá đang chờ rút, dấu niêm phong nếu dùng, sắp lật, lật, lộ bài, icon mục tiêu | Điều kiện lật và thời điểm được ghép |
| Băng | Overlay 2/1 lớp theo hướng tham khảo, nứt, tan, mảnh, icon mục tiêu | Số lớp, cách giảm lớp và tương tác Bích/búa |
| Bom | Vật thể, số đếm editable, bình thường/nguy hiểm/0, gỡ, nổ, icon mục tiêu | Khi nào giảm đếm, gỡ bằng gì, nổ gây hậu quả gì; config hiện có ngưỡng nguy hiểm 3 |
| Ô ấn | 4 chất, nền không che bài, chưa kích hoạt/đang chờ/kích hoạt/hoàn thành | Điều kiện khớp chất, một lần hay lặp lại, tác động khi bị Bích hoặc blocker che |

Ô không tồn tại không phải đá và không tự có cơ chế phá. Băng/bom không được che hạng và chất. Luôn có preview trên bài 10/J/Q/K, cạnh bàn và nhóm đang ghép.

### HUD và UI

- Level: mã màn, điểm hiện tại khi cần, lá deck còn lại, mục tiêu từ dữ liệu level, pause độc lập, booster mở theo màn.
- Endless: điểm, kỷ lục, tín hiệu kỷ lục mới, Next và booster theo luật chế độ; không áp mục tiêu level vào Endless.
- Sáu họ mục tiêu dữ liệu: CreateRank, Score, Ace, SuitTrigger, SigilTrigger, ClearBlocker. Mỗi họ có icon, tiến độ, hoàn thành. Sigil/blocker đánh dấu chờ runtime.
- Nút primary/secondary/close/back; play, pause, home, retry, next, audio/music on/off, settings; toggle; level tile locked/available/current/completed; khung tutorial, ngón tay, tooltip.
- Pause dùng màu kem trầm đã duyệt; thao tác chính giữ độ nổi cao hơn thao tác phụ.

### Màn và popup

- Loading/khởi động, Home/chọn chế độ, chọn màn, gameplay Level 4x4 và 5x5, Endless, tutorial. Đây là phạm vi thiết kế bắt buộc theo yêu cầu cập nhật.
- Level Complete, Level Fail, Endless Game Over/kỷ lục mới, Pair No Space, Pause, Settings, Unlock.
- Shop, Bộ sưu tập, chọn theme và preview nằm trong phạm vi thiết kế bắt buộc. Nội dung mua, giá, tiền tệ, điều kiện mở khóa và lưu tiến độ cần khóa theo luật trước khi tích hợp.
- Popup hết chỗ khối đôi hiển thị đúng khối đang cầm; Swap/Hammer chỉ hiện nếu dùng hợp lệ. Không dùng chung lời thua hết deck và hết ô.
- Popup thắng: banner/cúp/kèn hiện có, điểm/mục tiêu thật; coin/chest chỉ đi theo reward thực tế, không thêm sao xếp hạng khi chưa có luật.

## 4. Hiệu ứng, animation và âm thanh

Danh sách event cần mapping: nhấn nút; chọn/kéo; xoay khối đôi; preview hợp lệ/sai; đặt; gom nhóm; tạo bài; chain/combo; 4 hiệu ứng chất; Ace; Joker; booster chọn/hủy/dùng; blocker hit/nứt/vỡ/lật/tan/nổ; sigil; cập nhật/hoàn thành goal; cảnh báo bàn đầy; draw/next; thắng/thua/mở khóa; đổi theme.

- Cơ: bước tăng hạng. Rô: x3 điểm. Chuồn: sinh thêm bài. Bích: vùng 3x3 quanh neo, không biến thành booster búa.
- Tham khảo thời lượng: press 80–140ms; chọn/đặt 100–200ms; một merge 250–450ms; hit blocker 120–200ms; mở popup 350–700ms. Thời lượng cuối theo EventPlayer và tốc độ xử lý chain.
- Giao shader/material/particle/layer hoặc sequence cần thiết cùng thông số pivot, timing, sorting và easing. Không coi storyboard hay file video là runtime.
- Rà bộ audio hiện có, giữ event mapping; bổ sung âm búa, undo, swap, joker, các blocker và sigil sau khi luật chốt. Không bắt buộc sáng tác lại mọi âm chỉ để đủ số lượng.
- Kiểm tra spam input, chain dài, pause giữa animation, giảm chuyển động và bật/tắt âm thanh.

## 5. Theme

Chung một nét vẽ casual và quy tắc đọc. Mỗi theme thay background, board/cell, chất liệu mặt/lưng bài, icon/booster, blocker, khung popup/banner, button skin, particle và cách chuyển động.

- Theme đầu: sân khấu tím/vàng hiện tại; tên theme chốt riêng sau, tránh kéo lại phong cách kim loại chân thực của Velvet cũ.
- Thủy Mặc: thư phòng/giấy/gỗ/ngọc, khối mềm cách điệu; mực loang/giấy bung cho chuyển động.
- Midnight Neon: sân khấu máy móc/đèn, khối hoạt hình cùng nét; xung sáng/quét năng lượng cho chuyển động.
- Đỏ/đen của chất và vị trí hạng giữ nguyên. Ô bị chặn, mục tiêu, warning phải có cùng ý nghĩa qua các theme.
- Làm một board có đá/băng/bom và một popup thắng/booster tương ứng để chứng minh khác biệt trước khi nhân cả bộ.

## 6. Thứ tự và đầu ra

| Đợt | Nội dung | Điều kiện xong |
|---|---|---|
| A — Khóa nội dung | Bảng luật–asset–state, đối chiếu 10 level, chốt booster/blocker chưa có | Không còn icon không có chức năng; rõ live/planned/needs decision |
| B — Bộ gameplay chuẩn | Cards, board, hand/Next, HUD Level/Endless, 4 booster và trạng thái | Duyệt trên màn chơi thật, không chỉ xem sprite lớn |
| C — Blocker | Đá trước, sau đó lá úp/băng/bom/ấn | Có đủ state sheet, kết hợp blocker với bài và hướng dẫn; luật chốt trước final |
| D — Flow UI | Loading, Home, chọn màn, tutorial, Shop, Bộ sưu tập, theme, toàn bộ popup, settings, unlock | Có sơ đồ điều hướng đầy đủ và mọi trạng thái cần thiết; nội dung theo trạng thái thật |
| E — Runtime | Sprite import, prefabs, atlas, theme config, event animation/audio | Chạy được Unity; kiểm tra cả 4x4,5x5,Level,Endless |
| F — Hai theme còn lại | Làm lại skin đầy đủ theo inventory đã chốt | Khác hình và chuyển động; không đổi luật và độ rõ |
| G — Bàn giao | Export, manifest, checklist, video demo, nguồn và prompt | Không thiếu refs, layer/state/tên file rõ, artifact có thể sử dụng |

Không ước tính số sprite hoặc thời gian cố định trước khi chốt trạng thái blocker và phạm vi runtime. Đợt B phải thay nút Tăng hạng mẫu bằng booster thật. Theme expansion chỉ sau khi theme đầu qua QA.

## 7. Figma và bàn giao Unity

Chỉ trang Suit Merge — Art v4: tổ chức 00 Overview/Status, 01 Foundations, 02 Cards/Board/Hand, 03 Boosters, 04 Blockers/Sigil, 05 HUD/Controls, 06 Scenes/Popups, 07 Motion, 08 Themes, 09 Export. Đây là các khu vực trong cùng trang; giữ màn hiện tại truy cập nhanh.

Mỗi asset ghi: ID, tên, cơ chế, theme, trạng thái, nguồn ảnh/vector/text, kích thước thiết kế, kích thước export, pivot, slicing, atlas, mục tiêu sử dụng, tình trạng Figma/Unity/QA. Component và nguồn ảnh nằm riêng khu review. Không xóa phần chưa làm chỉ vì chưa xuất hiện trong màn mẫu.

Ảnh AI: icon minh họa chức năng/booster, background, props, blocker, banner. Icon phải dùng công cụ tạo ảnh, lấy banner cúp/kèn đã duyệt làm chuẩn phong cách. Text/rank/count: TMP hoặc text Figma. Nút/panel co giãn: 9-slice. Overlay/FX có alpha, nguồn và seed/prompt khi có. Không bake số đếm bom, điểm hay chữ vào ảnh.

Thống nhất PPU, scale, padding, import và atlas sau khi kiểm tra prefab thật; không đổi hàng loạt theo một con số trong mockup cũ. Runtime sprite tối ưu từ master, không dùng ảnh gen 1024px cho mọi nút nhỏ. Theme dùng atlas riêng, common UI tách khi phù hợp.

## 8. Các quyết định còn thiếu

1. Swap đổi đúng đối tượng nào; Undo phục hồi và tiêu hao thế nào; Hammer phá đối tượng nào; Joker chọn hạng/nhóm theo luật nào.
2. Đá bị đánh bằng sự kiện nào; điều kiện lật; giảm lớp băng; bom đếm theo lượt hay thời gian và cách gỡ; điều kiện ô ấn.
3. Phạm vi runtime cuối kỳ và số theme cần chạy được. Loading/Home/Shop/Bộ sưu tập đã nằm trong phạm vi thiết kế; còn phải chốt luật mua, coin, tiến độ và lưu dữ liệu của các màn này.

Các điểm này là quyết định gameplay. Có thể làm concept hình trước nhưng chưa chốt final animation và hướng dẫn cho tới khi rõ luật.

## 9. Yêu cầu bổ sung bắt buộc — icon và toàn bộ màn hình

### Icon tạo bằng ảnh và tính đồng bộ

- Dùng công cụ tạo ảnh cho icon minh họa chức năng và booster; không thay bằng ký tự hoặc vector phẳng làm kết quả cuối.
- Tham chiếu bắt buộc: casual-v6-victory-header.png, banner cúp/kèn đã được chấp nhận. Cùng nét hoạt hình tròn, mức độ nổi, bề dày viền, hướng sáng, bảng màu và độ chi tiết.
- Tạo từng icon có silhouette đúng chức năng; kiểm tra trên nút thật và cạnh các icon khác. Không coi việc dùng chung prompt là đủ chứng minh đồng bộ.
- File icon nền trong suốt, không chứa mặt nút hoặc chữ. Số lượng, giá, khóa, trạng thái chọn/disabled là layer riêng.
- Kiểm tra viền alpha, khoảng trống quanh vật thể, độ sắc ở kích thước nhỏ, tương phản trên nền nút, nhất quán giữa icon mới và banner.
- Khác theme bằng vật liệu và tạo hình, vẫn cùng ngôn ngữ casual; không chuyển sang kim loại chân thực, ảnh chụp hoặc phong cách khác.

### Inventory màn hình tối thiểu

| Nhóm | Màn hình và trạng thái bắt buộc |
|---|---|
| Khởi động | Splash/loading; tiến trình tải; chuyển vào Home; lỗi tải/thử lại nếu thực tế có luồng lỗi |
| Home | Điểm vào Level, Endless, Shop, Bộ sưu tập, Theme, Settings; nhận diện game và các điều khiển chính |
| Chọn màn | Màn mở/khóa/đang chọn/đã hoàn thành, xem mục tiêu và booster trước khi chơi |
| Gameplay Level | 4x4, 5x5, các họ mục tiêu, deck còn lại, booster, blocker, khối đôi |
| Gameplay Endless | Điểm, kỷ lục, bài kế, cảnh báo đầy bàn, kỷ lục mới |
| Hướng dẫn | Luật ghép, khối đôi, hiệu ứng chất, từng booster, từng blocker và ô ấn |
| Settings | Truy cập từ Home và Pause; âm thanh/nhạc bật tắt, ngôn ngữ nếu dùng, các tùy chọn thực sự được hỗ trợ |
| Pause | Tiếp tục, chơi lại, mở Settings, về Home/chọn màn và xác nhận bỏ ván khi cần |
| Kết quả | Thắng Level, thua Level, kết thúc Endless, kỷ lục mới; các biến thể nguyên nhân thua |
| Hết chỗ khối đôi | Khối đang cầm, phương án cứu hợp lệ, bỏ cuộc |
| Shop | Danh sách sản phẩm, chi tiết gói/vật phẩm, đủ/thiếu tiền, xác nhận mua, mua thành công; lỗi giao dịch chỉ nếu có giao dịch thực |
| Bộ sưu tập | Tổng quan, lọc/nhóm nếu cần, đã có/chưa có, chi tiết vật phẩm, điều kiện mở, tiến độ hoàn thành |
| Theme | Danh sách, xem trước trên gameplay, đang dùng, đã mở/chưa mở, áp dụng |
| Mở khóa/phần thưởng | Booster, cơ chế, theme, vật phẩm sưu tập; reward coin/chest theo luật được chốt |
| Xác nhận & thông báo | Chơi lại, bỏ ván, thiếu tiền, không dùng được booster, hoàn thành mở khóa và trạng thái rỗng khi có |

Không coi mỗi nhóm là một Unity scene độc lập: popup, panel, màn nội dung có thể tái sử dụng scene. Phạm vi thiết kế vẫn phải bao phủ đầy đủ trải nghiệm người chơi.

Mỗi màn có: mục đích, điểm vào/ra, các nút và hành vi, nội dung thật/mẫu, trạng thái, asset liên quan, chuyển động chuyển cảnh và mapping runtime. Home, Shop và Bộ sưu tập không chỉ là các nút dẫn tới frame trống.

Shop mặc định thiết kế theo kinh tế trong game; không tự thêm IAP, quảng cáo, đăng nhập, subscription, năng lượng hay hệ thống mạng xã hội. Luật kinh tế và nội dung sưu tập chưa chốt phải ghi rõ trong manifest, không coi là đã chạy.

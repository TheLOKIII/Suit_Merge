# Suit Merge — Changelog Asset v5
Ngày thực hiện: 18/11/2026
File Figma: https://www.figma.com/design/bSfY039Oi20HAK9UP40ycW?node-id=270-39744

## Trạng thái bàn giao
Đã lưu các chỉnh sửa lớn trên Figma. **Chưa nghiệm thu hoàn chỉnh.**
Figma MCP trả về: "You've reached the Figma MCP tool call limit on the Education plan."
Không thể cập nhật tiếp frame 40, chụp đủ màn, xuất lại atlas/nền hoặc sửa các lỗi vừa tìm thấy.
Frame 40 (445:53020) đã được tạo và xếp đúng vị trí nhưng nội dung vẫn là bản ghi tiến độ ban đầu. File này là changelog chi tiết thay thế trong lúc bị giới hạn.

## A — Minh họa luật chơi
| Mã | Thay đổi đã lưu | Node / bằng chứng |
|---|---|---|
| A1 | Rô: ba 7♦ → 8♦, điểm ×3; ba theme | 327:40943 / 333:43885 / 333:47224 |
| A2 | Chuồn: ba 5♣ → 6♣ và 6♣ sinh ở ô viền xanh | 327:40977 / 333:43898 / 333:47237 |
| A3 | Bích: ba 6♠ → 7♠, vùng 3×3 đỏ | 327:41011 / 333:43911 / 333:47250 |
| A4 | Cơ: ba 5♥ → 8♥, công thức 5+3=8 | 327:41045 / 333:43924 / 333:47263 |
| A5 | Khối đôi: hai lá nối nhau, mũi tên xoay và số 1/2 | 327:40909 / 333:43872 / 333:47211 |
| A6 | Motion merge: 5♥, 5♣, 5♠ → 6♠ | 347:45308 / 347:45744 / 347:46348 |
| A7 | Motion lá úp: lưng đỏ → J♦ | Các timeline 23–25 |
| A8 | Motion Rô: thêm ba lá 7♦ vào minh họa xu/×3 | Các timeline 23–25 |
| A9 | Dựng lại ba bàn Endless, không có nhóm merge nằm yên | 352:45753 / 352:46051 / 352:46472 |
| A10 | Kiểm tra 22 bàn 4×4/5×5, sửa hai nhóm 8 nằm yên ở bàn Victory mẫu. Sau sửa bộ kiểm tra trả 0 nhóm sai trên các bàn đã nhận diện. Frame 14 dùng goal/hand preview, không phải bàn trạng thái tĩnh. | 333:45066 / 333:48401; QA/board-audit.json |

Tutorial 31 cũng đã sửa lá kết quả nhóm lẫn chất thành 9♠ theo lá đặt; thêm minh họa riêng cho Undo, Swap, Hammer, Joker, ba HP đá, hai lớp băng, lá úp, ô ấn và bom trong cả ba theme.

## B — Hiển thị
| Mã | Thay đổi đã lưu | Node |
|---|---|---|
| B1 | Panel điểm Endless Thủy Mặc dùng màu theme, chữ tương phản | 352:46051 |
| B2 | Dời tiêu đề VÔ TẬN khỏi huy hiệu; kiểm tra cả Neon | 352:46051 / 352:46472 |
| B3 | Pause 19 của ba theme dùng panel auto layout, bốn nút ở trong | 327:40595 / 333:43638 / 333:46977 |
| B4 | Tiêu đề Pause Neon đã sáng rõ | 333:46977 |
| B5 | Sửa tên section Thủy Mặc / Midnight Neon | 345:44467 / 345:44469 |
| B6 | Dời hướng dẫn Hammer khỏi Next | 329:42243 |
| B7 | Hiện lại hai slot Ice với art đang dùng | 329:40867 / 329:40895 |
| B8 | Cân lại vị trí bàn/nút Home Velvet; thêm VÔ TẬN | 377:50295 |

Lưu ý: B3 chỉ áp dụng màn 19 trong brief. **Màn 48 Endless pause chưa được sửa hoàn chỉnh**, xem danh sách còn lại.

## C — Bài
| Mã | Thay đổi |
|---|---|
| C1 | Suit component 32px trong ô 84px; đỏ cho ♥♦, đen cho ♣♠ |
| C2 | Suit inset 8px; rank x18/y35 trong khung 58×41, cỡ 36; đã kiểm tra các preview đại diện, chưa QA hết các màn |
| C3 | T1 viền mảnh; T2 viền bạc và dấu góc; J/Q/K viền vàng, gia huy kiếm/hoa/vương miện |
| C4 | Cùng Card/Playing, đổi font và nét suit qua Production mode: Abril Fatface / Kaisei Tokumin / Oxanium |
| C5 | Card/MergeGlow có bốn biến thể chất; màu hiệu ứng tách khỏi màu suit |

Thư viện 35: **451:50382**. Card/Playing: **451:50424**, 20 biến thể dùng prop Rank để biểu diễn 48 lá.
Đã thay 714 instance bài thường/JQK nhận diện được; 9 lá A dùng trong goal preview đã thay tiếp bằng Card/Special/Ace **486:60863**.
Glow: **471:60134**. Ace là badge mục tiêu/hiệu ứng, không thêm Ace nằm yên vào bàn.

## D — Component và token
| Mã | Đã làm | Phần còn lại |
|---|---|---|
| D1 | UI/Button 36 biến thể, auto layout, Label. Thay 245 frame Button / tìm thấy trên Art v4; sau đợt thay còn 0 frame tên Button /. 245 là số thực tế trong file ở thời điểm sửa, khác số 267 của bản brief. Bản cũ chuyển Archive. | Rà tiếp một số nhãn dài của nút Shop cũ sau thay; chưa nghiệm thu toàn bộ prototype |
| D2 | 131 badge nền/chữ đã chuyển sang UI/Pill | Còn 2 ứng viên Pill không khớp tự động với text, cần xem tay |
| D3 | Tạo sáu text style yêu cầu, áp dụng cho text native theo nhóm; bỏ cỡ lẻ ở phần UI native đã xử lý | Text mới ở vài minh họa và override do thu nhỏ preview cần audit style cuối |
| D4 | Production có ba mode đúng tên; chuyển binding màu Art v4 nhận diện được; explicit mode trên ba luồng và component liên quan | Collection Art v4 cũ vẫn được giữ vì còn nguồn/Archive; chưa audit toàn bộ binding sau cùng |
| D5 | Đổi tên 270 component/set theo Card, Suit, Booster, Blocker, UI, Icon, Art; variant giữ tên State/Type bình thường | Chưa audit tên toàn cục sau lượt tạo cuối |
| D6 | 81 popup/tutorial trong section 02/04/06 đã có panel auto layout; Shop mới dùng auto layout; chuyển HUD và dock booster | 3 màn Endless pause 48 và một số màn xác nhận/theme cũ trong luồng chính còn cần gom/kiểm tra |
| D7 | Bàn 468×468, ô 84×84, gap6, padding12; bàn 4×4 tính ô106.5 để giữ cùng khung468 | Atlas xuất lại và kiểm tra runtime Unity chưa thực hiện |

UI library 36: **456:54626**; UI/Button **456:54628**; UI/Pill **456:54713**.
Production collection **VariableCollectionId:323:40263**, mode **323:0 / 333:0 / 333:1**.
Đã đọc BoardView Unity: mặc định 84/6/12, phù hợp quyết định. Không sửa code gameplay trong lượt này.

## E — Ảnh AI và xuất
| Mã | Đã làm | Giới hạn |
|---|---|---|
| E1 | Dùng prompt gốc thống nhất, góc nhẹ 3/4, sáng trên trái, viền tối, bóng mềm, alpha, không chữ | Xem AI_ART_GUIDE.md |
| E2 | 13 ảnh Shop mới + 8 biến thể booster Ink/Neon mới, nguồn1254px. Đã xuất tại dự án25 icon256,12 booster512 và atlas bổ sung1536×1536 có manifest tọa độ | Đây là atlas raster bổ sung; ba atlas Figma26–28 và nền vẫn chưa xuất lại. Masters không đưa trực tiếp vào atlas |
| E3 | Tạo 6 component nền Home/Gameplay cho ba theme; export@3x =1500×3240 | Chưa tải PNG nền xuất mới. Raster nguồn cũ được giữ nguyên, export lớn không tạo thêm chi tiết gốc |
| E4 | Tiếp tục dùng trạng thái component/opacity/overlay từ cùng ảnh nguồn | Không gen lại các trạng thái nhấn/khóa/mờ |
| E5 | 8 booster edit dựa trên bốn ảnh Velvet, giữ bố cục, dáng và góc; đổi vật liệu Thủy Mặc/Neon. Đã cập nhật nguồn và ảnh sao trong Shop | Cần QA silhouette toàn bộ ở 64px trước chốt |
| E6 | Có công cụ gen ảnh nên không cần placeholder fallback | Không áp dụng |

Nguồn 13 ảnh Shop: thư viện **456:54721**.
Nguồn nền 09: **309:41968**.
Các PNG trong Masters là ảnh nguồn lớn; không phải bộ atlas cuối.

## F — Bố cục
| Mã | Đã lưu |
|---|---|
| F1 | Page Archive riêng **445:53019**, di chuyển section cũ **421:53129**, giữ bản cũ các nút và các bản trước sửa |
| F2 | Xếp gốc theo thứ tự 00–40. 01/02 cùng hàng Velvet, 03/04 Thủy Mặc, 05/06 Neon; thư viện nối tiếp theo hàng. Gom avatar nữ ba theme trong section32 **472:60278** |
| F3 | Cập nhật bìa **357:46786**: mục lục, Shop gói, Changelog, ghi chú và đường dẫn bàn giao |

Giữ nguyên node atlas **348:45729 / 348:45797 / 348:45865**.

## Shop mới
Section39 **461:56190** có **36 frame 500×1080** = 12 trạng thái/màn mỗi theme:
đầu / giữa / cuối Shop Gói; Starter; chi tiết; mua thành công; hủy; thất bại; trước/sau quảng cáo; đã mua; hết hạn.
Bao phủ chín nhóm yêu cầu của brief, có thêm nhánh hủy và thất bại riêng.

- Gói mặc định, Theme, Booster; coin cố định; nav Shop/Home/Bộ sưu tập.
- Catalog đủ Starter, NoAds, ba gói Theme, bốn Combo, sáu Coin, Daily50, Ads30.
- Giá và số lượng theo bảng v5. Giá VND chỉ mô phỏng.
- Component: Shop/SectionRibbon, PackCard 5 loại, PriceButton 3 trạng thái, CornerTag, BonusChip, TimerChip, ItemChip. Library37 **459:55110**.
- Có tag −80%, timer47:59:12, giá109.000₫ gạch, nhãn phần trăm coin và tag combo.
- Gói Theme có preview theme; tab Theme/Booster cũ đã bổ sung tab Gói.
- Nối các nhánh demo Starter/Mini, NoAds đã mua, quảng cáo; coin bay và số lượng tăng trên popup Success.
- **Prototype hiện là luồng minh họa**, không có biến giao dịch/cập nhật save thật và chưa nối chi tiết riêng cho mọi gói.

Điểm mở:
- Velvet Shop: **461:56191**
- Thủy Mặc Shop: **464:55953**
- Neon Shop: **464:56341**
- Velvet Success: **463:55841**
- Video đã render và xem khung0.6s/1.8s: QA/shop-success.mp4

## Kiểm tra đã hoàn thành
- Đọc spec từ Downloads/SUIT_MERGE_SPEC.md khi không tìm thấy bản ở root repo.
- Bộ kiểm tra 22 bàn: hai lỗi static merge được sửa, 0 nhóm lỗi còn lại trên các bàn nhận diện.
- Đã xem screenshot đại diện Card, Home, tutorial Rô, Pause Neon, Gameplay Ink, Shop cuối Ink, Shop đầu Velvet, Success.
- Đã render video thưởng, xem giữa/cuối: coin bay và counter0→250→500, Undo0→1→2→3 hoạt động.
- Lưu được 24 ảnh full500×1080 từ get_screenshot vào QA/Screens và 4 contact sheet; kế hoạch tổng183 màn bị dừng bởi giới hạn MCP. Không coi các màn chưa xem là đã đạt.

## Lỗi / công việc bắt buộc còn lại
1. **Pause48 Endless (3 theme): nút Chơi lại và Về Home còn ngoài panel.** Cần cùng cách auto layout như Pause19.
2. **Banner thua: chữ HẾT BÀI bị lớp ảnh che, ribbon trống.** Cần đưa title lên trên ảnh/banner, rà cả ba theme và các popup kết quả.
3. Màn mở khóa cơ chế17 vẫn có minh họa đá cũ dạng phẳng; thay bằng blocker hiện hành như tutorial41.
4. Rà/cắt gọn nhãn thiếu coin trong Shop Theme cũ. Kiểm tra các main scene09–18 còn dùng bố cục tay.
5. Chốt D2/D3/D4/D5 bằng audit toàn cục: hai pill còn lại, style mới, binding và tên.
6. Chụp/kiểm tra đủ183 màn, tương phản4.5:1, chữ thân≥13, không cắt/đè. Không có báo cáo contrast toàn bộ ở bản này.
7. Render kiểm tra motion A6–A8 sau thay bài. Request export timeline23 bị chặn quota; chỉ video ShopSuccess đã xác minh.
8. Xuất/tải lại nền1500×3240 và atlas Figma26–28; kiểm tra trên Unity. Bộ PNG raster mới đã có25 icon256/12 booster512 và atlas bổ sung tại Export/. Chưa import hoặc kiểm tra runtime Unity.
9. Cập nhật nội dung frame40 Changelog v5 bằng bản này, sau khi các lỗi trên được xử lý.
10. Gói AI HeroRays mới thêm sau lượt chụp đầu; ảnh QA của Shop đầu cần chụp lại.
11. Coin1/Coin2 đang gần nhau về số lượng/dáng; cần tách rõ hai cấp coin nhỏ khi làm lượt chỉnh tiếp theo.

Không đổi luật, level unlock, giá booster hoặc giá theme. Không thực hiện giao dịch thật.


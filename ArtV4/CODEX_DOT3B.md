# Codex — Đợt 3b · Làm lại 4 nền nút booster × 3 theme (23/11/2026)

> Đọc `ArtV4/CODEX_RULES_THEME.md`. **Chỉ làm C1** (`BoosterTile`, `BoosterTilePressed`, `BoosterTileSelected`, `BoosterTileDisabled`) cho Velvet, Thủy Mặc, Neon. Giữ nguyên icon C0, huy hiệu C2, mặt dock C3, khóa C4, khu tay A8.

## Vì sao sửa
1. **Thủy Mặc:** Normal và Disabled là nâu sẫm, nhưng Pressed/Selected lấy từ bộ trạng thái cũ màu giấy sáng (`333:42439…`) → khi nhấn nút sẽ chớp nâu → trắng.
2. **Cả 3 theme:** Normal lấy khuôn ô trong màn gameplay (Velvet 96×70, Ink/Neon 102×63), 3 trạng thái còn lại lấy khuôn component trạng thái 114×71 → không cùng khuôn. Pressed lại **sáng và to hơn** Normal nên đọc như "nổi lên", không phải "ấn xuống".

## Yêu cầu
- **Một khuôn duy nhất mỗi theme = khuôn `BoosterTile.png` (Normal) hiện tại**: cùng canvas, cùng bo góc, cùng vị trí gờ đáy, cùng lề 9-slice. 4 file cùng kích thước.
- **Normal:** giữ nguyên bản hiện tại.
- **Pressed:** cùng khuôn, mặt **tối hơn ~12%**, gờ đáy **mỏng còn ~1/3**, mặt dịch xuống đúng phần gờ đã mất (cảm giác lún xuống). Không phóng to, không sáng hơn.
- **Selected:** Normal + **viền vàng** như Selected Velvet đã duyệt (dày bằng bản hiện tại), không đổi màu mặt.
- **Disabled:** cùng khuôn, mặt tối mờ theo sắc Disabled hiện tại của theme (Thủy Mặc nâu sẫm, Neon xanh đêm, Velvet tím tối).
- Thủy Mặc: **không còn màu giấy sáng** ở bất kỳ trạng thái nào.
- Vùng giữa (trừ lề 9-slice) một màu; 4 góc alpha 0; không halo.

## Figma
Sửa thẳng variant `State=Normal|Pressed|Selected|Disabled` trong `Booster/<Theme>/Tile` (`Components · C`), giữ ID. Frame duyệt mới `Đợt 3b · 23/11/2026 · Nền nút` dưới frame Đợt 3 (`627:63470`): mỗi theme 1 hàng gồm 4 trạng thái mới (có icon Undo + huy hiệu "3") + hàng 8 trạng thái Undo ghép lại như Đợt 3, và dock 4 booster.

## Xuất
Ghi đè 12 file `Assets/_Game/ArtV4/Images/<Theme>/BoosterTile*.png` (chưa có `.meta`, chỉ PNG). Master mới vào `ArtV4/<Theme>/Masters/` (bản cũ đổi tên `_v1`). Báo cáo + `REVIEW.png`: `ArtV4/Export/DOT3B/`, ghi **kích thước và lề 9-slice** từng file. Không file tạm, 0 TMP. Dừng chờ Claude.

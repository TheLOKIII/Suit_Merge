# Quy tắc cố định cho Codex — Suit Merge · Velvet Night (v1 · 22/11/2026)

> Đọc file này **trước mỗi đợt**. File đợt (`CODEX_DOT*.md`) chỉ nói *làm gì*; file này nói *làm thế nào*. Giao việc: Claude (PM/Dev). Duyệt cuối: Trọng.
> Danh sách asset + tiêu chí T1–T10: `ArtV4/VELVET_ASSET_LIST.md`. Bản đồ Figma: page "Bài cuối kì" (`0:1`), file `bSfY039Oi20HAK9UP40ycW`.

## 1. Phạm vi ghi
| Được | Không được |
|---|---|
| Tạo file mới trong `ArtV4/Velvet/Masters/`, `ArtV4/Velvet/Export/` | Sửa `.cs`, `.unity`, `.prefab`, `.asset`, `.meta` |
| Tạo **file mới** trong `Assets/_Game/ArtV4/Images/Velvet/` (tên chưa tồn tại) | **Ghi đè** file PNG đã có trong `Assets/` → bản thay thế để ở `ArtV4/Velvet/Export/`, Claude tự thay trong Unity |
| Tạo frame/component mới trên page `0:1`, trong section được chỉ định | Xóa/đổi tên node có sẵn (trừ khi file đợt nói rõ ID); đổi page; commit git |

## 2. Mạng (quan trọng)
- Sandbox mặc định của Codex **chặn mạng** → lỗi trông giống "không phân giải DNS". Không phải lỗi máy.
- Mọi bước cần mạng (upload/download Figma, curl): **xin chạy lệnh ngoài sandbox**, đúng lệnh đó. **Không** chuyển sang điều khiển giao diện Figma desktop bằng computer use.

## 3. Tạo ảnh AI
- Prompt nền: "Prompt chủ đạo v5" trong `ArtV4/AI_IMAGE_PROMPTS.md` + câu chủ thể của đợt. Chuẩn phong cách: `ArtV4/casual-v6-victory-header.png` và 4 booster Velvet.
- Tạo **2–3 phương án**/asset, chọn 1. Công cụ trả 1254² dù yêu cầu khác → chuẩn hóa theo bước 4.
- Lưu: `ArtV4/Velvet/Masters/<Tên>_v1..v3.png` và `<Tên>_master.png`.

## 4. Chuẩn hóa master (bắt buộc, bằng script)
1. Tính bounding box với **alpha > 32** (bỏ bóng mờ).
2. **Căn giữa** vật thể theo bbox đó; padding đều **8% mỗi cạnh** theo cạnh dài; canvas đúng tỉ lệ đích.
3. Ghi lại số đo: kích thước, bbox, padding 4 cạnh, 4 góc alpha.

## 5. Figma (nguồn chuẩn để duyệt và xuất)
- Component tên `<Nhóm>/Velvet/<Tên>`, kích thước = kích thước hiển thị trong Unity (bảng của đợt), image fill = master, `FIT`.
- Mỗi đợt có **1 frame duyệt** trong section được chỉ định: component + so sánh với bản Classic + đặt trên mock màn thật ở **kích thước hiển thị**.
- **Export từ component Figma** (download_assets / exportAsync) ở kích thước runtime ghi trong bảng. Nếu Figma lỗi: dừng và báo, **không tự thay bằng resize master**.

## 6. Kiểm tra trước khi báo cáo (T1–T6, T8)
T1 4 góc alpha = 0 · T2 không halo trên `#2A1235` và `#F5EBDD` · T3 padding 6–10%, lệch tâm ≤ 2% · T4 cùng nét booster Velvet · T5 đọc rõ ở kích thước hiển thị · T6 không chữ/số · T8 component đúng tên. T7/T9/T10 do Claude kiểm.

## 7. Báo cáo cuối đợt (≤ 15 dòng, file `ArtV4/Velvet/Export/<DOT>_REPORT.txt` + tóm tắt trong chat)
Bảng mỗi asset: tên · phương án chọn · kích thước master/export · T1/T3 đo được · đường dẫn file · node ID Figma. Kèm ảnh chụp frame duyệt. Ghi rõ asset nào **chưa đạt** và vì sao. Sau đó **dừng**, chờ Claude duyệt.

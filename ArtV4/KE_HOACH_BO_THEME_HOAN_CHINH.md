# Kế hoạch hoàn thiện bộ 3 theme — Suit Merge (v2 · 22/11/2026)

> Thay thế `KE_HOACH_ASSET_22-23_11.md`. Kế hoạch chia theo **phạm vi và chất lượng**, không theo giờ. Một đợt chỉ "xong" khi qua đủ cổng kiểm; không cắt hạng mục để kịp giờ.

## 1. Đích đến — thế nào là "hoàn chỉnh"

Bộ theme gồm **Velvet Night** (mặc định), **Thủy Mặc**, **Midnight Neon**. Hoàn chỉnh khi đủ 5 điều:

1. **Đủ slot:** mỗi theme có đủ toàn bộ slot trong ma trận mục 3; slot "dùng chung" có đúng 1 bản. **0 sprite Classic** trong 3 theme.
2. **Chỉn chu từng asset:** đạt T1–T10 (`VELVET_ASSET_LIST.md` mục 1; T3 tính theo cạnh dài).
3. **Nhất quán trong theme:** cùng bảng màu, nét viền, hướng sáng, độ chi tiết; đặt tất cả asset của 1 theme trên 1 bảng vẫn nhìn ra một bộ.
4. **Nhất quán giữa theme:** cùng hình khối/vị trí/kích thước cho cùng chức năng (đổi vật liệu, không đổi cách đọc). Đỏ/đen của chất giữ nguyên.
5. **Chạy đúng trong Unity:** 3 file `ArtV4/Data/<Theme>/*.asset` gán đủ; scene `ArtV4Preview` đổi qua 3 theme ở mọi chế độ (Loading, Home, Gameplay, Blocker/Bài) không lỗi hiển thị.

## 2. Nguyên tắc sản xuất

**Làm theo nhóm chức năng, đủ 3 theme trong cùng một đợt.** Velvet dựng hình gốc → Thủy Mặc và Neon **giữ nguyên dáng, đổi vật liệu** (prompt "chỉnh vật liệu" đã dùng cho booster v5). Lý do:
- Cùng một lần đọc code/kiểm kích thước cho cả 3 theme → lỗi kiểu "mũi tên vuông" hay "bàn có lá" chỉ sửa một lần.
- Giữ dáng chung bảo đảm điều 4.
- Duyệt cạnh nhau 3 theme dễ thấy lệch tông hơn duyệt từng theme riêng.

**Cổng kiểm mỗi đợt (đi tuần tự, không bỏ cổng):**
1. *Spec* (Claude): đọc code Unity, chốt kích thước/tỉ lệ/9-slice/cách dùng từng slot → file đợt.
2. *Tạo* (Codex): Velvet master → Ink/Neon bằng chỉnh vật liệu → chuẩn hóa bằng script.
3. *Figma* (Codex): đặt vào thư viện 07A + khung duyệt 07B (3 theme cạnh nhau, trên mock màn thật).
4. *QA tự động* (Claude): đo T1–T3, so tên, kiểm node rác.
5. *Duyệt* (Trọng): xem khung duyệt, chấp nhận/yêu cầu sửa.
6. *Tích hợp* (Claude): xuất → Unity → gán vào 3 theme → chụp `ArtV4Preview` 3 theme.
7. *Đóng đợt*: cập nhật ma trận, commit.

## 3. Ma trận slot (V = Velvet · I = Thủy Mặc · N = Neon · S = dùng chung)

Trạng thái lúc lập: ✅ có, đạt · ⚠️ có, cần sửa · 🔁 mượn Classic · ❌ thiếu · ❓ chưa kiểm (Đợt 0 sẽ điền).

### A. Bàn & tay
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Khung bàn 5×5/4×4 (9-slice) | 🔁 | ❓ | ❓ | |
| Ô trống · Ô không tồn tại | 🔁 | ❓ | ❓ | |
| Khung khối đôi ngang/dọc | 🔁 | ❓ | ❓ | |
| Cung xoay 4:1 | ✅ | 🔁 | 🔁 | Đợt 0b đã có V |
| Khung "Kế tiếp" | 🔁 | ❓ | ❓ | |
| Ngón tay hướng dẫn | 🔁 | — | — | S nếu trung tính |

### B. Lá bài & chất
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Mặt bài thường / J-Q-K | ✅ | ⚠️ | ❓ | I thiếu `Card/Ink/Royal/C` |
| 4 chất | ✅ | ❓ | ❓ | I: nét mực (G6 v6) cần xác nhận |
| Bóng bài | ✅ | ❓ | ❓ | |
| Lưng ấm/lạnh (Lá úp) | ✅ | ✅ | ✅ | |
| Lá Ace (sự kiện) | ⚠️ | ❌ | ❌ | `Card/Special/Ace` chưa theo theme |
| Font hạng | ⚠️ | ⚠️ | ⚠️ | Cần chốt (mục 6) |

### C. Booster
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Icon Undo/Swap/Hammer/Joker | ✅ | ✅ | ✅ | V đã tối ưu 256²; I/N cần kiểm cỡ |
| Bộ trạng thái (khung, số lượng, khóa, chọn, hết) | ❌ | ⚠️ | ⚠️ | Dựng bằng layer chung theo theme |

### D. Blocker & ô ấn
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Đá HP3/2/1 | ✅ | ✅ | ✅ | |
| Băng 2/1 | ✅ | ✅ | ✅ | |
| Bom thường/nguy hiểm | ✅ | ✅ | ✅ | |
| Ô ấn 4 chất | ✅ | ✅ | ✅ | |
| Mảnh vỡ đá/băng/bụi | ❌ | ❌ | ❌ | |
| Icon mục tiêu phá blocker | ❌ | ❌ | ❌ | |

### E. HUD, nút, popup
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Nút Primary/Secondary/Gold/Danger × Default/Pressed/Disabled | ⚠️ | ❓ | ❓ | Unity mới có Default |
| Panel HUD · thân popup · ruy băng tiêu đề | ⚠️ | ❓ | ❓ | Ruy băng V còn Classic; cần 9-slice |
| Thanh tiến độ | ✅ | ❓ | ❓ | |
| Nút Pause · Settings vuông | ✅ | ❓ | ❓ | |
| Toggle On/Off | ❌ | ❌ | ❌ | |
| Nút màn (khóa/mở/đang/xong) | ❌ | ❌ | ❌ | |
| Icon mục tiêu (điểm, Ace, 4 chất, ô ấn, blocker) | 🔁 | ❓ | ❓ | |
| Banner thắng/thua | ✅ | ✅ | ✅ | |

### F. Home, điều hướng, thương hiệu (Home v6 = Figma `02 / Home`)
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Logo | S ✅ | | | |
| Bàn Home (hero) | ✅ | ✅ | ✅ | V có lá vẽ sẵn, I/N bàn trống — cần thống nhất (mục 6) |
| Ô hồ sơ + avatar | ❌ | ❌ | ❌ | Có component Avatar Nam/Nữ |
| Ô coin · icon coin | ✅ | ❓ | ❓ | |
| Thẻ "Màn" + icon | ❌ | ❌ | ❌ | |
| Nút/icon Vô tận | ❌ | ⚠️ | ⚠️ | Có component cả 3 |
| Thanh điều hướng + 3 tab (thường/đang chọn) | ❌ | ⚠️ | ⚠️ | Có component cả 3 |

### G. Nền
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Nền Home 1500×3240 | ❌ | ❌ | ❌ | Nguồn hiện 852×1846 |
| Nền Gameplay 1500×3240 | ⚠️ | ⚠️ | ⚠️ | |

### H. Hiệu ứng (texture)
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Ring/Glow/Spark/Rays | ✅ | ❓ | ❓ | |
| 6 overlay ô | ✅ | ❓ | ❓ | |
| Flash · viền cảnh báo | 🔁 | ❓ | ❓ | |
| 4 badge hiệu ứng chất | 🔁 | ❓ | ❓ | |
| Lấp lánh / xu bay (sprite sheet) | ❌ | ❌ | ❌ | |
| Burst Ace | ❌ | ❌ | ❌ | |
| MergeGlow | ✅ | ❓ | ❓ | |

### I. Shop & Bộ sưu tập
| Slot | V | I | N | Ghi chú |
|---|---|---|---|---|
| Art gói Shop (Coin1–6, Combo1–4, NoAds, Gift, HeroRays) | S ✅ | | | |
| Ảnh preview theme 300×540 | ❌ | ❌ | ❌ | |
| Thẻ theme trong Bộ sưu tập | ❓ | ❓ | ❓ | |

### J. Âm thanh (theo quyết định 14/11: mỗi theme có BGM + 8 SFX)
| Slot | V | I | N |
|---|---|---|---|
| BGM + 8 SFX | ❓ | ❓ | ❓ |

## 4. Bố cục Figma (không làm rối file)

Thêm **2 section** sau `07 · Xuất Unity`; không xóa/di chuyển gì có sẵn ngoài frame 41:
- **07A · Thư viện xuất Unity** — đúng ma trận mục 3: mỗi nhóm A–I là một khung; trong khung mỗi **hàng = 1 slot**, **4 cột = Velvet · Thủy Mặc · Neon · Dùng chung**. Ô trống hiển thị nhãn ❌. Mỗi ô là instance/component ở **kích thước runtime**, tên `<Nhóm>/<Theme>/<Tên>`.
- **07B · Duyệt đợt** — khung duyệt mỗi đợt (3 theme cạnh nhau + mock màn thật). Frame 41 chuyển vào đây.

Quy tắc giữ gọn (thêm vào `CODEX_RULES_VELVET.md` → đổi tên `CODEX_RULES_THEME.md`): chỉ làm trong 07A/07B · dùng lại component có sẵn, không tạo bản trùng · node tạm `TMP` xóa ngay · cuối đợt script kiểm 0 node rác, 0 node cấp page mới.

## 5. Các đợt (theo thứ tự ưu tiên chơi được → đẹp)

| Đợt | Nội dung | Tạo ảnh mới |
|---|---|---|
| **0 · Hạ tầng** | Commit · dựng 07A/07B · đặt mọi asset đang có vào ma trận · script kiểm kê điền hết ❓ · chốt 4 quyết định mục 6 | Không |
| **1 · Bàn & tay** | Nhóm A × 3 theme | Có |
| **2 · Lá bài & chất** | Nhóm B: vá thiếu, Ace theo theme, font | Ít |
| **3 · Booster** | Nhóm C: bộ trạng thái theo theme | Ít |
| **4 · Blocker** | Nhóm D: mảnh vỡ, icon mục tiêu | Có |
| **5 · HUD & nút** | Nhóm E × 3 | Có |
| **6 · Home & điều hướng** | Nhóm F × 3 | Có |
| **7 · Hiệu ứng** | Nhóm H × 3 | Có |
| **8 · Nền** | Nhóm G × 3 | Upscale |
| **9 · Shop & Bộ sưu tập** | Nhóm I | Xuất |
| **10 · Nghiệm thu bộ theme** | Chạy 5 điều kiện mục 1 trên cả 3 theme; bảng so sánh 3 theme cạnh nhau; commit | Không |

Âm thanh (J) là track riêng, kiểm ở Đợt 0, xử lý sau khi hình xong.

## 6. Quyết định cần chốt trước Đợt 1
1. **Bàn Home:** cả 3 theme vẽ sẵn 3 lá (như Velvet B) hay cả 3 bàn trống + lá thật? Đề xuất **bàn trống + lá thật** cho cả 3 (lá đổi theo skin, làm hiệu ứng được) — nghĩa là tạo bản B không lá cho Velvet.
2. **Avatar mặc định:** nam hay nữ.
3. **Font hạng:** một font chung (Baloo2, đang dùng) hay mỗi theme một font như Art Bible (Abril Fatface / Kaisei Tokumin / Oxanium).
4. **Âm thanh** có nằm trong phạm vi hoàn thiện lần này không.

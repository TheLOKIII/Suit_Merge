using System;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước B5 (29/11): chạy lần lượt B1 → B2 → B3 → K1 (Loading + Home, gồm Cài đặt B4) → K2 (Cửa hàng) → K3 (Bộ sưu tập + Theme) → K3b (Mở bán theme) → C1 (Hồi sinh) → C2 (Hướng dẫn) → D2 (Thanh booster) → D3 (Mở khoá booster) → D4 (Búa + Joker) → Âm thanh v2 bằng 1 lần bấm (dùng sau "Cập nhật scene Game",
    /// vì menu đó gán lại giao diện cũ). Bước nào lỗi thì dừng và báo tên bước; chi tiết lỗi ở Console.
    /// </summary>
    public static class VelvetAllBuilder
    {
        [MenuItem("Suit Merge/Velvet/Dựng lại tất cả (B1 → B3, K1, K2, K3, K3b, C1, C2, D2, D3, D4, âm thanh + cân độ to, bố cục co giãn)", priority = 39)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var steps = new (string name, Action run)[]
            {
                ("R0 · Bỏ ghim bố cục (về khung 500×1080 để dựng)", VelvetResponsiveBuilder.Unpin),
                ("B1 · Màn chơi", VelvetB1Builder.Apply),
                ("B2 · Popup trong trận", VelvetB2Builder.Apply),
                ("B3 · Màn kết quả", VelvetB3Builder.Apply),
                ("K1 · Loading + Home (gồm Cài đặt B4)", VelvetK1Builder.Apply),
                ("K2 · Cửa hàng", VelvetK2Builder.Apply),
                ("K3 · Bộ sưu tập + Theme", VelvetK3Builder.Apply),
                ("K3b · Mở bán theme", VelvetK3bBuilder.Apply),
                ("C1 · Hồi sinh", VelvetC1Builder.Apply),
                ("C2 · Hướng dẫn lần đầu", VelvetC2Builder.Apply),
                ("D2 · Thanh booster", VelvetD2Builder.Apply),
                ("D3 · Mở khoá + hướng dẫn booster", VelvetD3Builder.Apply),
                ("D4 · Búa + Joker", VelvetD4Builder.Apply),
                ("E6 · Giới thiệu vật cản", VelvetE6Builder.Apply),
                ("F4 · Hoàn thành 50 màn", VelvetF4Builder.Apply),
                ("Âm thanh v2", VelvetAudioBuilder.Apply),
                ("Cân độ to (bước A)", () => { if (!AudioBalanceMenu.Balance(false)) VelvetPopupKit.LastFailed = true; }),
                ("R · Bố cục co giãn (vùng an toàn + ghim theo vùng)", VelvetResponsiveBuilder.Apply),
            };
            VelvetPopupKit.Batch = true;
            try
            {
                foreach (var (name, run) in steps)
                {
                    VelvetPopupKit.LastFailed = false;
                    run();
                    if (!VelvetPopupKit.LastFailed) continue;
                    EditorUtility.DisplayDialog("Velvet", $"Lỗi ở bước {name} — các bước sau chưa chạy.\nChi tiết xem Console.", "OK");
                    return;
                }
                Debug.Log("[Velvet] Đã dựng lại tất cả B1 → B3, K1, K2, K3, K3b, C1, C2, âm thanh v2.");
                EditorUtility.DisplayDialog("Velvet", "Đã dựng lại B1 → B3 (màn chơi, popup trong trận, màn kết quả), K1 (Loading + Home + Cài đặt), K2 (Cửa hàng), K3 + K3b (Bộ sưu tập, mở bán theme), C1 (Hồi sinh), C2 (Hướng dẫn) và gắn âm thanh v2.\nMở scene Loading rồi bấm Play để thử. Chi tiết xem Console.", "OK");
            }
            finally
            {
                VelvetPopupKit.Batch = false;
                VelvetPopupKit.LastFailed = false;
            }
        }
    }
}

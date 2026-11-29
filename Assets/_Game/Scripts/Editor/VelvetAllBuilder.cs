using System;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước B5 (29/11): chạy lần lượt B1 → B2 → B3 → B4 (+ bước Âm thanh: gắn âm thanh v2) trên scene Game bằng 1 lần bấm (dùng sau "Cập nhật scene Game",
    /// vì menu đó gán lại giao diện cũ). Bước nào lỗi thì dừng và báo tên bước; chi tiết lỗi ở Console.
    /// </summary>
    public static class VelvetAllBuilder
    {
        [MenuItem("Suit Merge/Velvet/Dựng lại tất cả (B1 → B4 + âm thanh)", priority = 39)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var steps = new (string name, Action run)[]
            {
                ("B1 · Màn chơi", VelvetB1Builder.Apply),
                ("B2 · Popup trong trận", VelvetB2Builder.Apply),
                ("B3 · Màn kết quả", VelvetB3Builder.Apply),
                ("B4 · Cài đặt", VelvetB4Builder.Apply),
                ("Âm thanh v2", VelvetAudioBuilder.Apply),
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
                Debug.Log("[Velvet] Đã dựng lại tất cả B1 → B4 + âm thanh v2 trên scene Game.");
                EditorUtility.DisplayDialog("Velvet", "Đã dựng lại B1 → B4 (màn chơi, popup trong trận, màn kết quả, Cài đặt) và gắn âm thanh v2.\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            finally
            {
                VelvetPopupKit.Batch = false;
                VelvetPopupKit.LastFailed = false;
            }
        }
    }
}

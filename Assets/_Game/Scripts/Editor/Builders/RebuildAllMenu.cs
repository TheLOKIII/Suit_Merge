using System;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Nút "Dựng lại tất cả": chạy lần lượt mọi bộ dựng scene (Loading, Home, Game) theo đúng thứ tự phụ thuộc,
    /// rồi gắn âm, cân độ to và ghim bố cục co giãn. Bước nào lỗi thì dừng và báo tên bước; chi tiết lỗi ở Console.
    /// Thứ tự quan trọng: Cửa hàng / Bộ sưu tập sửa Home do "Loading + Home" dựng, nên luôn chạy cả chuỗi.
    /// </summary>
    public static class RebuildAllMenu
    {
        [MenuItem("Suit Merge/Dựng scene/Dựng lại tất cả", priority = 0)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Dựng scene", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var steps = new (string name, Action run)[]
            {
                ("Bỏ ghim bố cục (về khung 500×1080 để dựng)", ResponsiveLayoutBuilder.Unpin),
                ("Màn chơi", GameScreenBuilder.Apply),
                ("Popup trong trận", InGamePopupBuilder.Apply),
                ("Màn kết quả", ResultScreenBuilder.Apply),
                ("Loading + Home (gồm Cài đặt, Cheat)", LoadingHomeBuilder.Apply),
                ("Cửa hàng", ShopBuilder.Apply),
                ("Bộ sưu tập + Theme", CollectionBuilder.Apply),
                ("Mở bán theme + bảng đổi theme", ThemeSkinBuilder.Apply),
                ("Hồi sinh", RevivePopupBuilder.Apply),
                ("Hướng dẫn lần đầu", TutorialBuilder.Apply),
                ("Thanh booster", BoosterBarBuilder.Apply),
                ("Mở khoá + hướng dẫn booster", BoosterUnlockBuilder.Apply),
                ("Búa + Joker", HammerJokerBuilder.Apply),
                ("Giới thiệu vật cản", BlockerIntroBuilder.Apply),
                ("Hoàn thành 50 màn", AllLevelsClearedBuilder.Apply),
                ("Âm thanh", AudioSlotBuilder.Apply),
                ("Cân độ to", () => { if (!AudioBalanceMenu.Balance(false)) UiBuildKit.LastFailed = true; }),
                ("Bố cục co giãn (vùng an toàn + ghim theo vùng)", ResponsiveLayoutBuilder.Apply),
            };
            UiBuildKit.Batch = true;
            try
            {
                foreach (var (name, run) in steps)
                {
                    UiBuildKit.LastFailed = false;
                    run();
                    if (!UiBuildKit.LastFailed) continue;
                    EditorUtility.DisplayDialog("Dựng scene", $"Lỗi ở bước {name} — các bước sau chưa chạy.\nChi tiết xem Console.", "OK");
                    return;
                }
                Debug.Log($"[Dựng scene] Đã dựng lại tất cả ({steps.Length} bước).");
                EditorUtility.DisplayDialog("Dựng scene", "Đã dựng lại Loading, Home, Game (màn chơi, popup, kết quả, cửa hàng, bộ sưu tập, theme, hồi sinh, hướng dẫn, booster, vật cản), gắn âm thanh, cân độ to và bố cục co giãn.\nMở scene Loading rồi bấm Play để thử. Chi tiết xem Console.", "OK");
            }
            finally
            {
                UiBuildKit.Batch = false;
                UiBuildKit.LastFailed = false;
            }
        }
    }
}

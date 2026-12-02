using System.IO;
using SuitMerge.App;
using SuitMerge.Core.Level;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước E (vật cản): mở thẳng level giới thiệu vật cản lúc đang Play — các level này nằm ở Data/Levels/VatCan/,
    /// CHƯA vào danh sách level chính (tiến trình vẫn dừng ở L13 tới bước F). Màn thử không ghi tiến trình, không cộng coin.
    /// Búa mở ở L18: muốn thử Búa đập đá ở L16 → menu Suit Merge › Booster (thử) › mở sớm cả 4 booster.
    /// </summary>
    public static class BlockerDevMenu
    {
        private const string Root = "Suit Merge/Vật cản (thử)/";
        private const string Folder = "Assets/_Game/Data/Levels/VatCan/";

        [MenuItem(Root + "Mở L16 · Phá Đá", priority = 1)]
        private static void L16() => Open(16);

        [MenuItem(Root + "Mở L21 · Lật Lá úp", priority = 2)]
        private static void L21() => Open(21);

        [MenuItem(Root + "Mở L26 · Phá Băng", priority = 3)]
        private static void L26() => Open(26);

        [MenuItem(Root + "Mở L31 · Kích hoạt Ô Ấn", priority = 4)]
        private static void L31() => Open(31);

        [MenuItem(Root + "Mở L41 · Gỡ Bom", priority = 5)]
        private static void L41() => Open(41);

        [MenuItem(Root + "Mở L16 · Phá Đá", true)]
        [MenuItem(Root + "Mở L41 · Gỡ Bom", true)]
        [MenuItem(Root + "Mở L31 · Kích hoạt Ô Ấn", true)]
        [MenuItem(Root + "Mở L26 · Phá Băng", true)]
        [MenuItem(Root + "Mở L21 · Lật Lá úp", true)]
        private static bool CanOpen() => EditorApplication.isPlaying;

        [MenuItem(Root + "Xem lại giới thiệu vật cản (xoá cờ đã xem)", priority = 20)]
        private static void ResetGuides()
        {
            foreach (BlockerKind k in (BlockerKind[])System.Enum.GetValues(typeof(BlockerKind))) SaveData.SetBlockerGuideSeen(k, false);
            Debug.Log("[Suit Merge] (Thử vật cản) đã xoá cờ giới thiệu 5 vật cản — vào lại L16 / L21 / L26 / L31 / L41 để xem popup.");
        }

        [MenuItem("Suit Merge/Hoàn thành (thử)/Hiện popup HOÀN THÀNH 50 MÀN", priority = 1)]
        private static void DevFinish()
        {
            var b = Object.FindAnyObjectByType<SuitMerge.App.GameBootstrap>();
            if (b == null)
            {
                Debug.LogWarning("[Suit Merge] Hãy Play scene Game trước.");
                return;
            }
            b.DevShowFinish();
        }

        [MenuItem("Suit Merge/Hoàn thành (thử)/Hiện popup HOÀN THÀNH 50 MÀN", true)]
        private static bool CanDevFinish() => EditorApplication.isPlaying;

        [MenuItem("Suit Merge/Hoàn thành (thử)/Xoá cờ đã xem (thắng L50 sẽ hiện lại)", priority = 2)]
        private static void ResetFinish()
        {
            SaveData.FinishSeen = false;
            Debug.Log("[Suit Merge] Đã xoá cờ popup hoàn thành.");
        }

        private static void Open(int id)
        {
            string path = $"{Folder}level_{id:000}.json";
            if (!File.Exists(path)) path = $"Assets/_Game/Data/Levels/level_{id:000}.json"; // bước F: level đã vào danh sách chính (L16 từ F1)
            if (!File.Exists(path))
            {
                EditorUtility.DisplayDialog("Vật cản (thử)", "Không thấy " + path, "OK");
                return;
            }
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            if (!r.Ok)
            {
                Debug.LogError($"[Suit Merge] {path} lỗi:\n  • " + string.Join("\n  • ", r.Errors));
                return;
            }
            Debug.Log($"[Suit Merge] (Thử vật cản) mở L{id} — {LevelLoader.Summary(r.Level)} · không ghi tiến trình, không cộng coin");
            SceneFlow.PlayDevLevel(r.Level);
        }
    }
}

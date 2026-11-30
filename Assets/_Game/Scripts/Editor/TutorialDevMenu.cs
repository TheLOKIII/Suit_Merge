using SuitMerge.App;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước C2: menu thử hướng dẫn lần đầu L1 — xoá / đặt cờ "đã xem" (lưu trong PlayerPrefs, dùng được cả khi không Play).
    /// Xoá cờ rồi vào L1 (chơi mới hoặc CHƠI LẠI) là thấy lại 3 bước Figma 65–67.
    /// </summary>
    public static class TutorialDevMenu
    {
        private const string Root = "Suit Merge/Hướng dẫn (thử)/";
        private const int Level = 1;

        [MenuItem(Root + "Xem lại hướng dẫn L1 (xoá cờ đã xem)", priority = 1)]
        private static void Reset()
        {
            SaveData.SetTutorialSeen(Level, false);
            Debug.Log("[Suit Merge] Hướng dẫn L1: đã xoá cờ — vào L1 (hoặc CHƠI LẠI) sẽ hiện lại 3 bước.");
        }

        [MenuItem(Root + "Coi như đã xem hướng dẫn L1 (chơi tự do)", priority = 2)]
        private static void MarkSeen()
        {
            SaveData.SetTutorialSeen(Level, true);
            Debug.Log("[Suit Merge] Hướng dẫn L1: coi như đã xem — vào L1 là chơi tự do (không khoá ô gợi ý).");
        }
    }
}

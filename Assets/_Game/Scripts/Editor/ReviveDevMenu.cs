using SuitMerge.App;
using SuitMerge.Core.Model;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước C1: menu thử Hồi sinh khi đang Play scene Game — ép thua ngay theo 3 kiểu (Figma 72 / 73 / 74)
    /// để khỏi phải chơi tới lúc thua. Mỗi ván vẫn chỉ hồi sinh 1 lần (ép thua lần 2 → màn thua).
    /// </summary>
    public static class ReviveDevMenu
    {
        private const string Root = "Suit Merge/Hồi sinh (thử)/";

        [MenuItem(Root + "Thua ngay · Hết bài (chỉ Level, popup 72)", priority = 1)]
        private static void OutOfCards() => Force(LoseReason.OutOfCards);

        [MenuItem(Root + "Thua ngay · Bàn đầy (popup 73)", priority = 2)]
        private static void BoardFull() => Force(LoseReason.BoardFull);

        [MenuItem(Root + "Thua ngay · Khối đôi hết chỗ (popup 74)", priority = 3)]
        private static void PairNoSpace() => Force(LoseReason.NoSpaceForPair);

        [MenuItem(Root + "Thua ngay · Hết bài (chỉ Level, popup 72)", true)]
        [MenuItem(Root + "Thua ngay · Bàn đầy (popup 73)", true)]
        [MenuItem(Root + "Thua ngay · Khối đôi hết chỗ (popup 74)", true)]
        private static bool CanForce() => EditorApplication.isPlaying;

        private static void Force(LoseReason reason)
        {
            var game = Object.FindAnyObjectByType<GameBootstrap>();
            if (game == null)
            {
                Debug.LogWarning("[Suit Merge] Thử hồi sinh: chỉ dùng được khi đang Play ở scene Game.");
                return;
            }
            game.DevForceLose(reason);
        }
    }
}

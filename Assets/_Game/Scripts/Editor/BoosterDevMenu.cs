using SuitMerge.App;
using SuitMerge.Core.Level;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước D2: menu thử thanh booster — cộng / xoá lượt trong kho, cộng / xoá coin, mở sớm cả 4 booster ở Level
    /// (game mới có L1–L13, Búa L18 / Joker L23 chưa tới được), xoá cờ mở khoá / hướng dẫn (bước D3).
    /// Dùng được cả khi không Play (kho lưu trong PlayerPrefs).
    /// </summary>
    public static class BoosterDevMenu
    {
        private const string Root = "Suit Merge/Booster (thử)/";

        [MenuItem(Root + "+5 mỗi booster", priority = 1)]
        private static void AddFive()
        {
            for (int i = 0; i < 4; i++) SaveData.SetBooster((BoosterType)i, SaveData.GetBooster((BoosterType)i) + 5);
            Done("+5 mỗi booster");
        }

        [MenuItem(Root + "Về 0 cả 4 booster (thử popup 26 HẾT LƯỢT)", priority = 2)]
        private static void Zero()
        {
            for (int i = 0; i < 4; i++) SaveData.SetBooster((BoosterType)i, 0);
            Done("4 booster về 0");
        }

        [MenuItem(Root + "+500 coin", priority = 20)]
        private static void AddCoins()
        {
            SaveData.Coins += 500;
            Done("+500 coin");
        }

        [MenuItem(Root + "Coin về 30 (thử popup 29 THIẾU COIN)", priority = 21)]
        private static void LowCoins()
        {
            SaveData.Coins = 30;
            Done("coin = 30");
        }

        [MenuItem(Root + "Mở sớm cả 4 ở Level (bật / tắt)", priority = 40)]
        private static void ToggleUnlock()
        {
            BoosterController.DevUnlockAll = !BoosterController.DevUnlockAll;
            Done(BoosterController.DevUnlockAll ? "Level mở sớm cả 4 booster: BẬT" : "Level mở sớm cả 4 booster: TẮT (theo màn)");
        }

        [MenuItem(Root + "Mở sớm cả 4 ở Level (bật / tắt)", true)]
        private static bool ToggleUnlockCheck()
        {
            Menu.SetChecked(Root + "Mở sớm cả 4 ở Level (bật / tắt)", BoosterController.DevUnlockAll);
            return true;
        }

        [MenuItem(Root + "Hiện MỞ KHÓA Búa ngay (đang Play, +1 Búa)", priority = 50)]
        private static void UnlockHammer() => ShowUnlock(BoosterType.Hammer);

        [MenuItem(Root + "Hiện MỞ KHÓA Joker ngay (đang Play, +1 Joker)", priority = 51)]
        private static void UnlockJoker() => ShowUnlock(BoosterType.Joker);

        [MenuItem(Root + "Hiện MỞ KHÓA Búa ngay (đang Play, +1 Búa)", true)]
        [MenuItem(Root + "Hiện MỞ KHÓA Joker ngay (đang Play, +1 Joker)", true)]
        private static bool CanShowUnlock() => EditorApplication.isPlaying;

        /// <summary>Bước D4: game mới có L1–L13 nên chưa tới L18 / L23 — hiện popup 28 + nhận quà ngay để thử.</summary>
        private static void ShowUnlock(BoosterType type)
        {
            var controller = Object.FindAnyObjectByType<BoosterController>();
            if (controller == null)
            {
                Debug.LogWarning("[Suit Merge] Booster (thử): chỉ dùng được khi đang Play ở scene Game.");
                return;
            }
            controller.ShowUnlock(type, SuitMerge.Core.Shop.ShopCatalog.BoosterUnlockLevel(type));
            Done("hiện MỞ KHÓA " + type + " (bật thêm \"Mở sớm cả 4 ở Level\" để dùng ở L1–L13)");
        }

        [MenuItem(Root + "Xoá cờ mở khoá / hướng dẫn / gợi ý (xem lại popup 28 · 37 · 38)", priority = 60)]
        private static void ResetFlags()
        {
            for (int i = 0; i < 4; i++)
            {
                SaveData.SetBoosterUnlockSeen((BoosterType)i, false);
                SaveData.SetBoosterGuideSeen((BoosterType)i, false);
                SaveData.SetBoosterHintSeen((BoosterType)i, false);
            }
            Done("xoá cờ: vào L4 / L12 sẽ hiện lại MỞ KHÓA (+ quà), lần đầu bấm ô hiện hướng dẫn, L4 lượt 5 hiện gợi ý");
        }

        private static void Done(string what)
        {
            var game = EditorApplication.isPlaying ? Object.FindAnyObjectByType<GameBootstrap>() : null;
            if (game != null)
            {
                game.RefreshCoins();
                var controller = game.GetComponent<BoosterController>();
                if (controller != null) controller.Refresh();
            }
            Debug.Log($"[Suit Merge] Booster (thử): {what} — kho Hoàn tác {SaveData.GetBooster(BoosterType.Undo)} · Đổi lá {SaveData.GetBooster(BoosterType.Swap)} · " +
                      $"Búa {SaveData.GetBooster(BoosterType.Hammer)} · Joker {SaveData.GetBooster(BoosterType.Joker)} · coin {SaveData.Coins}");
        }
    }
}

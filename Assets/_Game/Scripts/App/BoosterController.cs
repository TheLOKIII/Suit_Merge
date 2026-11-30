using SuitMerge.Core.Level;
using SuitMerge.Core.Session;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Boosters;
using SuitMerge.View.Localization;
using SuitMerge.View.Skins;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước D2 (30/11): thanh booster trong màn chơi — nối BoosterBarView ↔ GameSession (luật D1) ↔ kho booster / coin (SaveData)
    /// ↔ 3 popup Figma 26 / 27 / 29. Thứ tự khi bấm 1 ô (Core BoosterRules.OnTap):
    /// <list type="bullet">
    /// <item>khoá → rung + bong bóng "Mở ở Màn 12" (chơi thử theme: "Không dùng booster khi chơi thử");</item>
    /// <item>luật chặn → popup 27 CHƯA DÙNG ĐƯỢC (không trừ lượt);</item>
    /// <item>còn lượt → dùng ngay, trừ 1;</item>
    /// <item>hết lượt → popup 26 "MUA 1 LƯỢT": đủ coin thì trừ coin + dùng luôn, thiếu thì popup 29 → MUA COIN → hỏi bỏ ván → Cửa hàng.</item>
    /// </list>
    /// Búa / Joker: bước D4 mới dùng được (bấm = bong bóng "Sắp có").
    /// </summary>
    public class BoosterController : MonoBehaviour
    {
        [SerializeField] private GameBootstrap game;
        [SerializeField] private BoosterBarView bar;
        [SerializeField] private BoosterOutPopup outPopup;
        [SerializeField] private BoosterDeniedPopup deniedPopup;
        [SerializeField] private BoosterNoCoinPopup noCoinPopup;

        private void OnEnable()
        {
            if (bar != null) bar.TileClicked += OnTileClicked;
            if (outPopup != null)
            {
                outPopup.BuyClicked += OnBuy;
                outPopup.Closed += OnPopupClosed;
            }
            if (deniedPopup != null) deniedPopup.Closed += OnPopupClosed;
            if (noCoinPopup != null)
            {
                noCoinPopup.BuyCoinsClicked += OnBuyCoins;
                noCoinPopup.Closed += OnPopupClosed;
            }
            SaveData.Changed += Refresh;
            Loc.Changed += Refresh;
        }

        private void OnDisable()
        {
            if (bar != null) bar.TileClicked -= OnTileClicked;
            if (outPopup != null)
            {
                outPopup.BuyClicked -= OnBuy;
                outPopup.Closed -= OnPopupClosed;
            }
            if (deniedPopup != null) deniedPopup.Closed -= OnPopupClosed;
            if (noCoinPopup != null)
            {
                noCoinPopup.BuyCoinsClicked -= OnBuyCoins;
                noCoinPopup.Closed -= OnPopupClosed;
            }
            SaveData.Changed -= Refresh;
            Loc.Changed -= Refresh;
        }

        /// <summary>Chỉ để thử (menu Suit Merge › Booster (thử)): Level cũng mở cả 4 booster.</summary>
        public static bool DevUnlockAll { get; set; }

        private bool Unlocked(BoosterType type) =>
            BoosterRules.IsUnlocked(type, game.BoosterContext, game.LevelId)
            || (DevUnlockAll && game.BoosterContext == BoosterContext.Level);

        /// <summary>Booster đã có cách dùng trong màn (D2: Hoàn tác, Đổi lá; Búa / Joker ở D4).</summary>
        public static bool IsPlayable(BoosterType type) => type == BoosterType.Undo || type == BoosterType.Swap;

        public bool AnyPopupShown =>
            (outPopup != null && outPopup.IsShown) || (deniedPopup != null && deniedPopup.IsShown) ||
            (noCoinPopup != null && noCoinPopup.IsShown);

        public void ApplySkin(GameSkin skin)
        {
            if (bar != null) bar.ApplySkin(skin);
        }

        /// <summary>Vẽ lại 4 ô theo kho + luật lúc này (GameBootstrap gọi sau mỗi lần vẽ lại bàn).</summary>
        public void Refresh()
        {
            if (bar == null || game == null || game.Session == null || !game.Session.IsStarted) return;
            BoosterContext context = game.BoosterContext;
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                bool unlocked = Unlocked(type);
                BoosterDenyReason deny = game.Session.CanUse(type);
                string label = context == BoosterContext.Level ? "L" + ShopCatalog.BoosterUnlockLevel(type) : null;
                bar.SetTile(type, BoosterRules.TileState(unlocked, deny), SaveData.GetBooster(type), label);
            }
        }

        public void HideAll()
        {
            if (outPopup != null) outPopup.HideImmediate();
            if (deniedPopup != null) deniedPopup.HideImmediate();
            if (noCoinPopup != null) noCoinPopup.HideImmediate();
            if (bar != null) bar.HideBubble();
        }

        // ------------------------------------------------------------------ bấm ô

        private void OnTileClicked(BoosterType type)
        {
            if (game == null || !game.BoostersIdle || AnyPopupShown) return;
            BoosterContext context = game.BoosterContext;
            bool unlocked = Unlocked(type);
            BoosterTileView tile = bar.Tile(type);

            if (unlocked && !IsPlayable(type))
            {
                AudioService.Play(SfxId.Button);
                bar.ShowBubble(type, Loc.Get("booster.coming_soon"));
                return;
            }

            BoosterDenyReason deny = game.Session.CanUse(type);
            switch (BoosterRules.OnTap(unlocked, deny, SaveData.GetBooster(type)))
            {
                case BoosterTapAction.Locked:
                    AudioService.Play(SfxId.BoosterDenied);
                    if (tile != null) tile.Shake();
                    bar.ShowBubble(type, context == BoosterContext.Trial
                        ? Loc.Get("booster.trial_locked")
                        : Loc.Format("booster.locked_at", ShopCatalog.BoosterUnlockLevel(type)));
                    break;

                case BoosterTapAction.Denied:
                    AudioService.Play(SfxId.BoosterDenied);
                    if (tile != null) tile.Shake();
                    Debug.Log($"[Suit Merge] Booster {type} chưa dùng được: {deny}");
                    OpenPopup();
                    deniedPopup.Show(type, deny);
                    break;

                case BoosterTapAction.Use:
                    Use(type);
                    break;

                case BoosterTapAction.OfferBuy:
                    OpenPopup();
                    outPopup.Show(type, ShopCatalog.BoosterPrice(type), SaveData.Coins);
                    break;
            }
        }

        /// <summary>Trừ 1 lượt rồi dùng (Core từ chối thì không trừ).</summary>
        private void Use(BoosterType type)
        {
            if (!game.UseBooster(type)) return;
            Wallet wallet = SaveData.LoadWallet();
            BoosterRules.TryConsume(wallet, type);
            SaveData.StoreWallet(wallet); // → Changed → Refresh
            Debug.Log($"[Suit Merge] Dùng {type} — còn {wallet.Booster(type)} lượt");
        }

        // ------------------------------------------------------------------ popup

        /// <summary>Popup 26 MUA 1 LƯỢT: đủ coin → trừ coin, +1 lượt, dùng luôn (quyết định 30/11); thiếu → popup 29.</summary>
        private void OnBuy(BoosterType type)
        {
            if (game.Session.CanUse(type) != BoosterDenyReason.None) // phòng hờ: luật đổi trong lúc popup mở
            {
                OnPopupClosed();
                return;
            }
            Wallet wallet = SaveData.LoadWallet();
            if (!BoosterRules.TryBuyOne(wallet, type))
            {
                noCoinPopup.Show(type, ShopCatalog.BoosterPrice(type), wallet.Coins);
                return;
            }
            SaveData.StoreWallet(wallet);
            AudioService.Play(SfxId.Purchase);
            game.RefreshCoins();
            Debug.Log($"[Suit Merge] Mua 1 lượt {type} — {ShopCatalog.BoosterPrice(type)} coin (còn {wallet.Coins})");
            game.SetBoosterModal(false);
            Use(type);
        }

        /// <summary>Popup 29 MUA COIN → hỏi bỏ ván ("RỜI VÁN?") → Home, Cửa hàng mục Coin.</summary>
        private void OnBuyCoins() => game.AskLeaveForShop();

        private void OpenPopup() => game.SetBoosterModal(true);

        private void OnPopupClosed()
        {
            if (!AnyPopupShown) game.SetBoosterModal(false);
        }
    }
}

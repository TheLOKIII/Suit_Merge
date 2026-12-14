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
    /// Bước D4: Búa → chế độ chọn mục tiêu (chỉ trừ lượt khi đập trúng, huỷ không mất); Joker → lá đơn trên tay thành Joker.
    /// </summary>
    public class BoosterController : MonoBehaviour
    {
        [SerializeField] private GameBootstrap game;
        [SerializeField] private BoosterBarView bar;
        [SerializeField] private BoosterOutPopup outPopup;
        [SerializeField] private BoosterDeniedPopup deniedPopup;
        [SerializeField] private BoosterNoCoinPopup noCoinPopup;
        [Header("Bước D3 — Figma 28 / 37–38")]
        [SerializeField] private BoosterUnlockPopup unlockPopup;
        [SerializeField] private BoosterGuidePopup guidePopup;

        /// <summary>Bước D3: popup MỞ KHÓA booster đóng (true = DÙNG THỬ NGAY).</summary>
        public event System.Action<BoosterType, bool> UnlockClosed;
        /// <summary>Bước D3: ô booster đang được bàn tay chỉ vào đổi.</summary>
        public event System.Action PointingChanged;

        /// <summary>Bước D3: ô đang mời bấm (bàn tay + nhịp phóng to); null = không.</summary>
        public BoosterType? Pointing { get; private set; }
        private bool _pointUntilUsed;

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
            if (unlockPopup != null) unlockPopup.Closed += OnUnlockClosed;
            if (guidePopup != null) guidePopup.Closed += OnGuideClosed;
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
            if (unlockPopup != null) unlockPopup.Closed -= OnUnlockClosed;
            if (guidePopup != null) guidePopup.Closed -= OnGuideClosed;
            SaveData.Changed -= Refresh;
            Loc.Changed -= Refresh;
        }

        /// <summary>Chỉ để thử (menu Suit Merge › Booster (thử)): Level cũng mở cả 4 booster.</summary>
        public static bool DevUnlockAll { get; set; }

        private bool Unlocked(BoosterType type) =>
            BoosterRules.IsUnlocked(type, game.BoosterContext, game.LevelId)
            || (game.BoosterContext == BoosterContext.Level && SaveData.HasPreviousUnlock(type, game.LevelId))
            || (DevUnlockAll && game.BoosterContext == BoosterContext.Level);

        /// <summary>Booster đã có cách dùng trong màn (bước D4: cả 4).</summary>
        public static bool IsPlayable(BoosterType type) => true;

        /// <summary>Bước D4: ô "đang chọn" (Búa chờ chọn mục tiêu); null = không.</summary>
        public void SetSelected(BoosterType? type)
        {
            if (bar != null) bar.SetSelected(type);
        }

        /// <summary>Docs 106: ô booster nổi trên lớp tối chọn mục tiêu (bấm lại để huỷ); null = hạ xuống.</summary>
        public void RaiseAboveOverlay(BoosterType? type)
        {
            if (bar != null) bar.RaiseAboveOverlay(type);
        }

        public bool AnyPopupShown =>
            (outPopup != null && outPopup.IsShown) || (deniedPopup != null && deniedPopup.IsShown) ||
            (noCoinPopup != null && noCoinPopup.IsShown) || (guidePopup != null && guidePopup.IsShown) ||
            (unlockPopup != null && unlockPopup.IsShown);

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
            if (unlockPopup != null) unlockPopup.HideImmediate();
            if (guidePopup != null) guidePopup.HideImmediate();
            if (bar != null) bar.HideBubble();
            PointAt(null);
        }

        // ------------------------------------------------------------------ Bước D3: mở khoá + bàn tay chỉ ô

        /// <summary>Booster (đã có cách dùng) vừa tới màn mở khoá mà chưa nhận popup MỞ KHÓA + quà — theo thứ tự.</summary>
        public System.Collections.Generic.List<BoosterType> PendingUnlocks(int levelId)
        {
            var list = new System.Collections.Generic.List<BoosterType>();
            if (unlockPopup == null || game.BoosterContext != BoosterContext.Level) return list;
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                if (IsPlayable(type) && BoosterRules.ShouldOfferUnlock(type, levelId, SaveData.BoosterUnlockSeen(type))) list.Add(type);
            }
            return list;
        }

        /// <summary>Popup MỞ KHÓA (Figma 28): cộng quà + đánh dấu ngay khi hiện (thoát giữa chừng cũng không nhận lại).</summary>
        public void ShowUnlock(BoosterType type, int levelId)
        {
            int gift = BoosterRules.UnlockGift(type);
            Wallet wallet = SaveData.LoadWallet();
            wallet.SetBooster(type, wallet.Booster(type) + gift);
            SaveData.SetBoosterUnlockSeen(type, true);
            SaveData.StoreWallet(wallet);
            Debug.Log($"[Suit Merge] MỞ KHÓA {type} ở màn {levelId} — quà ×{gift} (kho {wallet.Booster(type)})");
            AudioService.Play(SfxId.Unlock, vary: false);
            unlockPopup.Show(type, levelId, gift);
        }

        /// <summary>
        /// Docs 104 (04/12): booster đang được hướng dẫn sau popup MỞ KHÓA (DÙNG THỬ NGAY / ĐÃ HIỂU của Hoàn tác) — bàn tay chạm ô,
        /// rồi chỉ tiếp bước sau (Búa: ô cần đập · Joker: ô kéo Joker vào) tới khi dùng xong.
        /// </summary>
        public BoosterType? Guiding { get; private set; }

        /// <summary>Kết thúc hướng dẫn booster <paramref name="type"/> (đã đập / đã đặt Joker / đã Hoàn tác…).</summary>
        public void EndGuide(BoosterType type)
        {
            if (Guiding == type) Guiding = null;
        }

        private void OnUnlockClosed(BoosterType type, bool tryNow)
        {
            SaveData.SetBoosterGuideSeen(type, true);
            if (tryNow)
            {
                Guiding = type;
                // Docs 106: popup MỞ KHÓA vừa giải thích → không mở thêm popup hướng dẫn lần đầu (cả 4 booster), bấm ô là dùng luôn
                PointAt(type, untilUsed: true);
            }
            UnlockClosed?.Invoke(type, tryNow);
        }

        /// <summary>Bàn tay chỉ + ô nhịp phóng to. <paramref name="untilUsed"/> = giữ tới khi dùng (DÙNG THỬ NGAY);
        /// false = tắt khi người chơi đặt lá tiếp (gợi ý L4).</summary>
        public void PointAt(BoosterType? type, bool untilUsed = false)
        {
            Pointing = type;
            _pointUntilUsed = untilUsed;
            if (bar != null) bar.SetPulse(type);
            PointingChanged?.Invoke();
        }

        /// <summary>GameBootstrap gọi sau mỗi lượt đặt lá: gợi ý 1 lượt thì tắt.</summary>
        public void OnTurnPlayed()
        {
            if (Pointing.HasValue && !_pointUntilUsed) PointAt(null);
        }

        public Vector3 TileCenterWorld(BoosterType type) => bar != null ? bar.TileCenterWorld(type) : Vector3.zero;
        public Vector3 TileTopWorld(BoosterType type) => bar != null ? bar.TileTopWorld(type) : Vector3.zero;

        /// <summary>Gợi ý L4 lượt 5 (spec 12.4): bong bóng giữ lâu + bàn tay chỉ ô (tắt khi đặt lá tiếp / bấm ô).</summary>
        public void ShowHint(BoosterType type, string text)
        {
            if (bar != null) bar.ShowBubble(type, text, 4f);
            PointAt(type, untilUsed: false);
        }

        /// <summary>Lần đầu bấm 1 booster → popup hướng dẫn (Figma 37–40); ĐÃ HIỂU → bấm tiếp như thường.</summary>
        private void OnGuideClosed(BoosterType type)
        {
            SaveData.SetBoosterGuideSeen(type, true);
            game.SetBoosterModal(false);
            OnTileClicked(type);
        }

        // ------------------------------------------------------------------ bấm ô

        private void OnTileClicked(BoosterType type)
        {
            if (game == null) return;
            if (type == BoosterType.Hammer && game.InHammerMode) // bấm lại ô Búa = huỷ chọn mục tiêu
            {
                game.CancelHammer();
                return;
            }
            if (!game.BoostersIdle || AnyPopupShown) return;
            BoosterContext context = game.BoosterContext;
            bool unlocked = Unlocked(type);
            BoosterTileView tile = bar.Tile(type);

            if (unlocked && guidePopup != null && !SaveData.BoosterGuideSeen(type)) // bước D3: lần đầu bấm → hướng dẫn
            {
                AudioService.Play(SfxId.Button);
                OpenPopup();
                guidePopup.Show(type, ShopCatalog.BoosterUnlockLevel(type));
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
                    if (Pointing == type) PointAt(null);
                    bool free = Guiding == type;
                    Use(type, free);
                    if (type == BoosterType.Undo || type == BoosterType.Swap) EndGuide(type); // Búa / Joker: còn bước chọn ô
                    break;

                case BoosterTapAction.OfferBuy:
                    if (Pointing == type) PointAt(null);
                    OpenPopup();
                    outPopup.Show(type, ShopCatalog.BoosterPrice(type), SaveData.Coins);
                    break;
            }
        }

        /// <summary>Trừ 1 lượt rồi dùng (Core từ chối hoặc đang trong lượt dùng thử hướng dẫn mở khoá thì không trừ). Búa: vào chế độ chọn mục tiêu, trừ khi đập trúng.</summary>
        private void Use(BoosterType type, bool free = false)
        {
            if (type == BoosterType.Hammer)
            {
                game.BeginHammer(() =>
                {
                    if (!free) Consume(BoosterType.Hammer);
                });
                return;
            }
            if (!game.UseBooster(type)) return;
            if (!free) Consume(type);
        }

        private static void Consume(BoosterType type)
        {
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

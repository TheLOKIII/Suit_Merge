using System;
using System.Collections;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2 (Figma 49 / 50 / 07 / 51): tab Cửa hàng — tiêu đề + ví coin, trang cuộn dọc gồm Ưu đãi đặc biệt
    /// (Gói khởi đầu) · Không quảng cáo · Combo · Booster · Coin · Quà miễn phí · Khôi phục giao dịch.
    /// Chỉ hiển thị + báo sự kiện; ShopController (App) quyết định mua / tặng.
    /// </summary>
    public class ShopPage : MonoBehaviour
    {
        [Header("Thanh trên")]
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private Button coinPlusButton;

        [Header("Cuộn")]
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform starterSection;
        [Tooltip("Bước K3: mục Theme (Figma 06).")]
        [SerializeField] private RectTransform themeSection;
        [SerializeField] private RectTransform comboSection;
        [SerializeField] private RectTransform coinSection;

        [Header("Gói khởi đầu")]
        [SerializeField] private TextMeshProUGUI starterTimer;

        [Header("Gỡ quảng cáo")]
        [SerializeField] private GameObject noAdsBuy;
        [SerializeField] private GameObject noAdsOwned;

        [Header("Booster")]
        [SerializeField] private ShopBoosterTile[] boosterTiles;

        [Header("Quà miễn phí")]
        [SerializeField] private Button dailyButton;
        [SerializeField] private GameObject dailyWait;
        [SerializeField] private TextMeshProUGUI dailyWaitText;
        [SerializeField] private Button adButton;
        [SerializeField] private TextMeshProUGUI adLabel;
        [SerializeField] private GameObject adWait;
        [SerializeField] private TextMeshProUGUI adWaitText;

        [SerializeField] private Button restoreButton;

        [Header("Theme (bước K3b, Figma 06)")]
        [Tooltip("Thẻ Velvet, Thủy Mặc, Midnight Neon theo thứ tự.")]
        [SerializeField] private ThemeShopCard[] themeCards = System.Array.Empty<ThemeShopCard>();
        [Tooltip("Thẻ TRỌN BỘ THEME (cao 359) — chỉ hiện khi chưa có theme nào.")]
        [SerializeField] private RectTransform allThemesCard;

        /// <summary>Bấm nút giá của 1 gói (mua ngay).</summary>
        public event Action<string> BuyClicked;
        /// <summary>Bấm thân thẻ của 1 gói (xem chi tiết).</summary>
        public event Action<string> DetailsClicked;
        public event Action<BoosterType> BoosterClicked;
        public event Action DailyClicked;
        public event Action AdClicked;
        public event Action RestoreClicked;
        public event Action CoinsClicked;
        /// <summary>Bước K3b: nút coin "Chỉ theme" / CHƠI THỬ / ảnh theme / DÙNG THEME của 1 thẻ theme.</summary>
        public event Action<string> ThemeCoinClicked;
        public event Action<string> ThemeTrialClicked;
        public event Action<string> ThemeDetailsClicked;
        public event Action<string> ThemeUseClicked;

        public enum Section { Top, Combo, Coins, Theme }

        private bool _ready;
        private ShopProductHook[] _productHooks = Array.Empty<ShopProductHook>();
        private Coroutine _scrollRun;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            _productHooks = GetComponentsInChildren<ShopProductHook>(true);
            foreach (ShopProductHook hook in _productHooks)
            {
                ShopProductHook h = hook;
                h.Button.onClick.AddListener(() =>
                {
                    if (h.Details) DetailsClicked?.Invoke(h.ProductId);
                    else BuyClicked?.Invoke(h.ProductId);
                });
            }
            foreach (ShopBoosterTile tile in boosterTiles)
            {
                ShopBoosterTile t = tile;
                if (t != null && t.BuyButton != null) t.BuyButton.onClick.AddListener(() => BoosterClicked?.Invoke(t.Type));
            }
            if (dailyButton != null) dailyButton.onClick.AddListener(() => DailyClicked?.Invoke());
            if (adButton != null) adButton.onClick.AddListener(() => AdClicked?.Invoke());
            if (restoreButton != null) restoreButton.onClick.AddListener(() => RestoreClicked?.Invoke());
            if (coinPlusButton != null) coinPlusButton.onClick.AddListener(() => CoinsClicked?.Invoke());
            foreach (ThemeShopCard card in themeCards)
            {
                if (card == null) continue;
                card.CoinClicked += id => ThemeCoinClicked?.Invoke(id);
                card.TrialClicked += id => ThemeTrialClicked?.Invoke(id);
                card.DetailsClicked += id => ThemeDetailsClicked?.Invoke(id);
                card.UseClicked += id => ThemeUseClicked?.Invoke(id);
            }
        }

        private void Awake() => Init();

        public void SetCoins(int coins, bool animate)
        {
            Init();
            if (coinCounter != null) coinCounter.Set(coins, animate);
        }

        /// <summary>
        /// Q24-A / Q25-A: cập nhật giá tiền (VNĐ ↔ USD hoặc giá thực từ Store), giá gốc bị gạch và dấu phân cách
        /// số coin trên tất cả 15 thẻ gói trong Cửa hàng mà không cần dựng lại scene.
        /// </summary>
        public void SetPrices(Func<string, string> storeLocalizedPrice)
        {
            Init();
            bool english = Loc.IsEnglish;
            foreach (ShopProductHook hook in _productHooks)
            {
                if (hook == null || hook.Details) continue;
                ShopProduct p = ShopCatalog.ById(hook.ProductId) ?? ThemeCatalog.ProductById(hook.ProductId);
                if (p == null) continue;

                string storePrice = storeLocalizedPrice?.Invoke(p.Id);
                string displayPrice = ShopPriceFormat.ResolvePrice(p.PriceVnd, english, storePrice);

                Transform priceTf = hook.transform.Find("Chữ") ?? hook.transform.Find("Giá");
                if (priceTf != null && priceTf.TryGetComponent(out TextMeshProUGUI priceLabel))
                    priceLabel.text = displayPrice;

                if (p.FullPriceVnd > p.PriceVnd)
                {
                    Transform oldTf = hook.transform.Find("Giá cũ") ?? hook.transform.Find("Giá lẻ (giữ số, không dịch)");
                    if (oldTf != null && oldTf.TryGetComponent(out TextMeshProUGUI oldLabel))
                        oldLabel.text = "<s>" + ShopPriceFormat.Format(p.FullPriceVnd, english) + "</s>";
                }

                if (p.Reward.Coins > 0 && hook.transform.parent != null)
                {
                    Transform coinTf = hook.transform.parent.Find("Số coin");
                    if (coinTf != null)
                    {
                        if (coinTf.TryGetComponent(out TextMeshProUGUI directCoin))
                            directCoin.text = Loc.Number(p.Reward.Coins);
                        else
                        {
                            Transform numTf = coinTf.Find("Số");
                            if (numTf != null && numTf.TryGetComponent(out TextMeshProUGUI rowCoin))
                                rowCoin.text = Loc.Number(p.Reward.Coins);
                        }
                    }
                }
            }
        }

        /// <summary>Thẻ Gói khởi đầu: ẩn cả mục khi chưa / hết bán.</summary>
        public void SetStarter(bool visible, string timer)
        {
            if (starterSection != null) starterSection.gameObject.SetActive(visible);
            if (visible && starterTimer != null) starterTimer.text = timer;
        }

        public void SetNoAdsOwned(bool owned)
        {
            if (noAdsBuy != null) noAdsBuy.SetActive(!owned);
            if (noAdsOwned != null) noAdsOwned.SetActive(owned);
        }

        /// <summary>Mở / khoá 4 ô booster (theo thứ tự Undo, Swap, Hammer, Joker).</summary>
        public void SetBoostersUnlocked(Func<BoosterType, bool> unlocked)
        {
            foreach (ShopBoosterTile tile in boosterTiles)
                if (tile != null) tile.SetUnlocked(unlocked(tile.Type));
        }

        /// <summary>Quà mỗi ngày: sẵn sàng → nút NHẬN; đã nhận → nút xám đếm ngược tới 0 giờ.</summary>
        public void SetDaily(bool ready, string wait)
        {
            if (dailyButton != null) dailyButton.gameObject.SetActive(ready);
            if (dailyWait != null) dailyWait.SetActive(!ready);
            if (!ready && dailyWaitText != null) dailyWaitText.text = wait;
        }

        /// <summary>Quà quảng cáo: còn lượt → "XEM · 2/3"; hết → nút xám đếm ngược.</summary>
        public void SetAd(bool available, string label, string wait)
        {
            if (adButton != null) adButton.gameObject.SetActive(available);
            if (adWait != null) adWait.SetActive(!available);
            if (available && adLabel != null) adLabel.text = label;
            if (!available && adWaitText != null) adWaitText.text = wait;
        }

        /// <summary>Cuộn tới đầu mục (mượt 0,35 giây).</summary>
        /// <summary>
        /// Bước K3b: trạng thái các thẻ theme + xếp lại mục THEME (Figma 06: thẻ đầu y 80, cách nhau 16; thẻ đã có cao 228,
        /// chưa có 284; TRỌN BỘ 359 cuối mục).
        /// </summary>
        public void SetThemes(Func<string, bool> owned, string equipped, bool allThemes)
        {
            Init();
            if (themeSection == null) return;
            float y = 80f;
            foreach (ThemeShopCard card in themeCards)
            {
                if (card == null) continue;
                float h = card.Set(owned(card.ThemeId), card.ThemeId == equipped);
                Top((RectTransform)card.transform, y);
                y += h + 16f;
            }
            if (allThemesCard != null)
            {
                allThemesCard.gameObject.SetActive(allThemes);
                if (allThemes)
                {
                    Top(allThemesCard, y);
                    y += allThemesCard.sizeDelta.y + 16f;
                }
            }
            float height = y - 16f;
            var le = themeSection.GetComponent<LayoutElement>();
            if (le != null) le.minHeight = le.preferredHeight = height;
            themeSection.sizeDelta = new Vector2(themeSection.sizeDelta.x, height);
            if (content != null) LayoutRebuilder.MarkLayoutForRebuild(content);
        }

        private static void Top(RectTransform rt, float y) =>
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(y + (1f - rt.pivot.y) * rt.sizeDelta.y));

        public void ScrollTo(Section section)
        {
            if (scroll == null || content == null || !isActiveAndEnabled) return;
            RectTransform target = section == Section.Coins ? coinSection
                : section == Section.Combo ? comboSection
                : section == Section.Theme ? themeSection
                : null;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            float y = target != null ? -target.anchoredPosition.y : 0f;
            float max = Mathf.Max(0f, content.rect.height - scroll.viewport.rect.height);
            y = Mathf.Clamp(y, 0f, max);
            scroll.StopMovement();
            if (_scrollRun != null) StopCoroutine(_scrollRun);
            _scrollRun = StartCoroutine(ScrollRun(y));
        }

        private IEnumerator ScrollRun(float targetY)
        {
            const float duration = 0.35f;
            float from = content.anchoredPosition.y;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(Mathf.Clamp01(t / duration));
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Lerp(from, targetY, k));
                yield return null;
            }
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, targetY);
            _scrollRun = null;
        }
    }
}

using System;
using SuitMerge.Core.Level;
using SuitMerge.View.Localization;
using SuitMerge.View.Skins;
using SuitMerge.View.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 02 Home): thẻ người chơi (avatar + tên) · ví coin + nút + · bánh răng · logo · bàn bài ·
    /// CHƠI / MÀN N · VÔ TẬN · thanh điều hướng. Tab Cửa hàng / Bộ sưu tập hiện trang riêng (bước K2 / K3 làm nội dung).
    /// Chỉ hiển thị + báo sự kiện; HomeController (App) quyết định làm gì.
    /// </summary>
    public class HomeView : MonoBehaviour
    {
        [Header("Thanh trên")]
        [SerializeField] private Button profileButton;
        [SerializeField] private Image avatarImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private Button coinButton;
        [SerializeField] private Button settingsButton;

        [Header("Trang chủ")]
        [SerializeField] private Button playButton;
        [SerializeField] private TextMeshProUGUI playLevelText;
        [SerializeField] private Button endlessButton;
        [Tooltip("Docs 116: ổ khoá trên nút VÔ TẬN (hiện khi người chơi mới chưa qua L10).")]
        [SerializeField] private Image endlessLockIcon;
        [Tooltip("Docs 116: nhãn dưới nút VÔ TẬN — khoá thì đổi sang \"SAU MÀN 10\".")]
        [SerializeField] private LocalizedLabel endlessLabel;

        [Header("Docs 124: màn KHÓ / RẤT KHÓ trên nút CHƠI")]
        [Tooltip("Ảnh nút CHƠI: [0] thường, [1] KHÓ (đỏ), [2] RẤT KHÓ (tím). AppSkinSwap đổi theo theme.")]
        [SerializeField] private Sprite[] playNormal;
        [SerializeField] private Sprite[] playPressed;
        [Tooltip("Material bóng chữ CHƠI / MÀN theo màu nút: [0] xanh, [1] đỏ, [2] tím.")]
        [SerializeField] private Material[] playTextMats;
        [SerializeField] private TextMeshProUGUI playText;
        [Tooltip("Huy hiệu ×2 / ×3 góc trên-phải nút CHƠI (ẩn ở màn thường).")]
        [SerializeField] private GameObject playBadge;
        [SerializeField] private TextMeshProUGUI playBadgeText;

        [Header("Tab")]
        [SerializeField] private NavBar navBar;
        [Tooltip("Nội dung từng tab theo thứ tự NavBar: Cửa hàng, Trang chủ, Bộ sưu tập.")]
        [SerializeField] private GameObject[] pages;

        [Header("Bước K2: thanh trên + nền theo tab")]
        [Tooltip("Thanh trên của từng tab theo thứ tự NavBar (cùng 1 đối tượng được dùng cho nhiều tab). Trống = không đổi.")]
        [SerializeField] private GameObject[] tabHeaders;
        [Tooltip("Ảnh nền phủ kín màn hình (Canvas/Nền).")]
        [SerializeField] private Image background;
        [Tooltip("Nền của từng tab theo thứ tự NavBar (trống = giữ nền hiện tại).")]
        [SerializeField] private Sprite[] tabBackgrounds;

        public event Action ProfileClicked;
        /// <summary>Bước K2: vừa chuyển sang tab (vd mở Cửa hàng → báo ưu đãi hết hạn).</summary>
        public event Action<int> TabShown;
        public event Action CoinsClicked;
        public event Action SettingsClicked;
        public event Action PlayClicked;
        public event Action EndlessClicked;
        /// <summary>Docs 116: bấm VÔ TẬN khi còn khoá (nút đã tự rung, nhãn nháy vàng).</summary>
        public event Action EndlessLockedClicked;

        private static readonly Color LockedTint = new Color(0.55f, 0.55f, 0.62f, 1f);
        private static readonly Color HintYellow = new Color(1f, 0.85f, 0.3f, 1f);
        private bool _endlessLocked;
        private Coroutine _shake;
        private Vector3? _endlessHome;
        private Color? _endlessLabelColor;

        private string _playerName = "";
        private int _levelId;
        private Hardness _hardness;

        private void Awake()
        {
            profileButton.onClick.AddListener(() => ProfileClicked?.Invoke());
            coinButton.onClick.AddListener(() => CoinsClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            endlessButton.onClick.AddListener(OnEndless);
            if (navBar != null) navBar.TabChanged += ShowPage;
            Loc.Changed += Refresh;
        }

        private void OnDestroy()
        {
            if (navBar != null) navBar.TabChanged -= ShowPage;
            Loc.Changed -= Refresh;
        }

        /// <summary>Avatar + tên (rỗng = "Người chơi" theo ngôn ngữ).</summary>
        public void SetProfile(Sprite avatar, string playerName)
        {
            if (avatarImage != null && avatar != null) avatarImage.sprite = avatar;
            _playerName = playerName ?? "";
            Refresh();
        }

        /// <summary>Số coin ở ví; <paramref name="animate"/> = đếm dần (bước K2, khi mua / nhận quà).</summary>
        public void SetCoins(int coins, bool animate = false)
        {
            if (coinText == null) return;
            var counter = coinText.GetComponent<CoinCounter>();
            if (counter != null) counter.Set(coins, animate);
            else coinText.text = Loc.Number(coins);
        }

        public int CurrentTab => navBar != null ? navBar.Current : NavBar.Home;

        /// <summary>Level nút CHƠI sẽ vào (chữ "MÀN 09").</summary>
        public void SetLevel(int levelId) => SetLevel(levelId, Hardness.Normal);

        /// <summary>Docs 124: màn KHÓ → nút đỏ "MÀN 15 · KHÓ" + ×2; RẤT KHÓ → nút tím "MÀN 30 · RẤT KHÓ" + ×3.</summary>
        public void SetLevel(int levelId, Hardness hardness)
        {
            _levelId = levelId;
            _hardness = hardness;
            ApplyPlayLook();
            Refresh();
        }

        private void ApplyPlayLook()
        {
            int k = (int)_hardness;
            var img = playButton != null ? playButton.targetGraphic as Image : null;
            if (img != null && playNormal != null && k < playNormal.Length && playNormal[k] != null)
                img.sprite = AppSkinSwap.Themed(playNormal[k]);
            if (playButton != null && playPressed != null && k < playPressed.Length && playPressed[k] != null)
            {
                SpriteState st = playButton.spriteState;
                st.pressedSprite = AppSkinSwap.Themed(playPressed[k]);
                playButton.spriteState = st;
            }
            if (playTextMats != null && k < playTextMats.Length && playTextMats[k] != null)
            {
                Material m = AppSkinSwap.ThemedFont(playTextMats[k]);
                if (playText != null) playText.fontSharedMaterial = m;
                if (playLevelText != null) playLevelText.fontSharedMaterial = m;
            }
            int mult = HardnessRules.CoinMultiplier(_hardness);
            if (playBadge != null) playBadge.SetActive(mult > 1);
            if (playBadgeText != null) playBadgeText.text = "×" + mult;
        }

        /// <summary>Chuyển tab (vd bấm ví coin → Cửa hàng).</summary>
        public void SelectTab(int tab)
        {
            if (navBar != null) navBar.Select(tab);
            ShowPage(tab);
        }

        private void ShowPage(int tab)
        {
            for (int i = 0; i < pages.Length; i++)
                if (pages[i] != null) pages[i].SetActive(i == tab);

            if (tabHeaders != null && tabHeaders.Length > 0)
            {
                foreach (GameObject h in tabHeaders)
                    if (h != null) h.SetActive(false);
                if (tab >= 0 && tab < tabHeaders.Length && tabHeaders[tab] != null) tabHeaders[tab].SetActive(true);
            }

            if (background != null && tabBackgrounds != null && tab >= 0 && tab < tabBackgrounds.Length && tabBackgrounds[tab] != null)
            {
                background.sprite = tabBackgrounds[tab];
                var fitter = background.GetComponent<AspectRatioFitter>();
                if (fitter != null) fitter.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
            }
            TabShown?.Invoke(tab);
        }

        /// <summary>Docs 116: Vô tận khoá tới khi xong L10 — nút xám mờ + ổ khoá, nhãn "SAU MÀN 10".</summary>
        public void SetEndlessLocked(bool locked)
        {
            _endlessLocked = locked;
            if (endlessButton.targetGraphic != null) endlessButton.targetGraphic.color = locked ? LockedTint : Color.white;
            if (endlessLockIcon != null) endlessLockIcon.gameObject.SetActive(locked);
            if (endlessLabel != null)
            {
                endlessLabel.Key = locked ? "home.endless_locked" : "home.endless";
            }
        }

        private void OnEndless()
        {
            if (!_endlessLocked)
            {
                EndlessClicked?.Invoke();
                return;
            }
            EndlessLockedClicked?.Invoke();
            if (_shake != null) StopCoroutine(_shake);
            _shake = StartCoroutine(ShakeLocked());
        }

        /// <summary>Nút rung ngang nhẹ, nhãn nháy vàng rồi về trắng.</summary>
        private System.Collections.IEnumerator ShakeLocked()
        {
            var rt = (RectTransform)endlessButton.transform;
            Vector3 home = _endlessHome ??= rt.localPosition; // bấm liên tục → không lệch dần
            TMP_Text label = endlessLabel != null ? endlessLabel.GetComponent<TMP_Text>() : null;
            Color baseColor = label == null ? Color.white : _endlessLabelColor ??= label.color; // màu theo theme (AppSkinSwap)
            const float duration = 0.45f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                rt.localPosition = home + new Vector3(Mathf.Sin(k * Mathf.PI * 6f) * 7f * (1f - k), 0f, 0f);
                if (label != null) label.color = Color.Lerp(HintYellow, baseColor, k * k);
                yield return null;
            }
            rt.localPosition = home;
            if (label != null) label.color = baseColor;
            _shake = null;
        }

        private void Refresh()
        {
            if (nameText != null) nameText.text = string.IsNullOrEmpty(_playerName) ? Loc.Get("home.player") : _playerName;
            if (playLevelText != null)
            {
                string level = Loc.Format("home.level", _levelId.ToString("00"));
                playLevelText.text = _hardness == Hardness.Normal ? level
                    : level + " · " + Loc.Get(_hardness == Hardness.VeryHard ? "level.very_hard" : "level.hard");
            }
        }
    }
}

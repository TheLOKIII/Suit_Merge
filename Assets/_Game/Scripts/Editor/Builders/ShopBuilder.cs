using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Home;
using SuitMerge.View.Shop;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.UiBuildKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K2 (30/11): Cửa hàng trong scene Home (dựng sau K1).
    /// 1. Gom thanh trên của Home (thẻ người chơi, ví, ⚙, nút chọn level thử) vào 1 nhóm — tab Cửa hàng có thanh trên riêng.
    /// 2. Thay trang "Sắp có…" của tab Cửa hàng bằng trang cuộn Figma 49 / 50 / 07 / 51 (mục Theme để K3).
    /// 3. Dựng popup 18 Mua booster · 52 Ưu đãi khởi đầu · 53 Chi tiết gói · 54 Đang xử lý · 55–64 Kết quả (1 popup dùng chung).
    /// 4. Ô booster ở Trước màn có huy hiệu số lượt (Figma 04).
    /// Toạ độ = Figma (trang "Full Asset Velvet", khung 500×1080, trên-trái). Chạy lại = dựng lại phần Cửa hàng.
    /// </summary>
    public static class ShopBuilder
    {
        private const string HomePath = "Assets/_Game/Scenes/Home.unity";
        private const string HeaderGroup = "Thanh trên · Trang chủ";

        /// <summary>Thanh trên của Home (con trực tiếp của DesignFrame, tên do K1 đặt).</summary>
        private static readonly string[] HomeHeaderItems =
        {
            "Thẻ người chơi", "Avatar", "Khung avatar", "Tên", "Khách", "Ví", "Coin", "Số coin", "Nút +", "Nút cài đặt", CheatPanelBuilder.ButtonName
        };

        private static readonly string[] BoosterNames = { "Undo", "Swap", "Hammer", "Joker" };
        private static readonly string[] BoosterKeys = { "booster.undo", "booster.swap", "booster.hammer", "booster.joker" };
        private static readonly string[] BoosterVi = { "HOÀN TÁC", "ĐỔI LÁ", "BÚA", "JOKER" };

        // Figma tokens (Shop v3)
        internal static readonly Color Cream = new Color32(0xFF, 0xF3, 0xD6, 0xFF);
        internal static readonly Color Lilac = new Color32(0xE3, 0xCC, 0xF2, 0xFF);
        internal static readonly Color Gold = new Color32(0xFF, 0xD4, 0x5A, 0xFF);
        private static readonly Color TimerGold = new Color32(0xFF, 0xE3, 0xA3, 0xFF);
        private static readonly Color OldPrice = new Color32(0xB7, 0x9C, 0xC8, 0xFF);
        internal static readonly Color GrayText = new Color32(0xF1, 0xEE, 0xF5, 0xFF);
        private static readonly Color Discount = new Color32(0xFF, 0xE1, 0x4D, 0xFF);
        /// <summary>Bản sửa R1: tỉ lệ viền khung ShopPackPanel cho thẻ Coin hẹp 141 (0,3 thay vì 0,5 → lòng rộng 109).</summary>
        internal const float CoinCardFrameScale = 0.3f;
        private static readonly Color PopupTimer = new Color32(0xFF, 0xD2, 0x7A, 0xFF);
        private static readonly Color PopupOld = new Color32(0xB7, 0x9B, 0xC2, 0xFF);
        private static readonly Color ShadowPurple = new Color32(0x3B, 0x0F, 0x5C, 0xE6);

        private static StringBuilder _log;
        internal static Material _matCard, _matGold, _matGreen, _matGray, _matPurple;

        [MenuItem("Suit Merge/Dựng scene/Cửa hàng (Home)", priority = 17)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Khung K2", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            _log = new StringBuilder("[Khung K2] Cửa hàng:\n");
            try
            {
                Build();
                AssetDatabase.SaveAssets();
                Debug.Log(_log.ToString());
                if (!UiBuildKit.Batch)
                    EditorUtility.DisplayDialog("Khung K2",
                        "Đã dựng Cửa hàng vào scene Home.\nMở scene Loading rồi bấm Play, sang tab CỬA HÀNG để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                UiBuildKit.LastFailed = true;
                if (!UiBuildKit.Batch) EditorUtility.DisplayDialog("Khung K2", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static void Build()
        {
            if (!File.Exists(HomePath)) throw new Exception("Chưa có scene Home — chạy menu K1 trước.");
            var scene = EditorSceneManager.OpenScene(HomePath, OpenSceneMode.Single);
            var view = Object.FindAnyObjectByType<HomeView>(FindObjectsInactive.Include);
            var home = Object.FindAnyObjectByType<HomeController>(FindObjectsInactive.Include);
            if (view == null || home == null) throw new Exception("Scene Home thiếu HomeView / HomeController — chạy lại K1.");
            var frame = (RectTransform)view.transform;
            var canvas = (RectTransform)frame.parent;
            Materials();

            // 1. Thanh trên Home
            RectTransform header = GroupHomeHeader(frame);
            var coinText = header.Find("Số coin");
            if (coinText != null && coinText.GetComponent<CoinCounter>() == null) coinText.gameObject.AddComponent<CoinCounter>();

            // 2. Trang Cửa hàng
            ShopPage page = BuildShopPage(frame);

            // 3. Popup
            BoosterBuyPopup boosterPopup = BuildBoosterPopup(canvas);
            ShopOfferPopup starterPopup = BuildStarterPopup(canvas);
            ShopOfferPopup packPopup = BuildPackPopup(canvas);
            ShopProcessingPopup processing = BuildProcessing(canvas);
            ShopResultPopup result = BuildResult(canvas);

            // ShopController
            var old = Object.FindAnyObjectByType<ShopController>(FindObjectsInactive.Include);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var shop = new GameObject("ShopController").AddComponent<ShopController>();
            SetRef(shop, "page", page);
            SetRef(shop, "boosterPopup", boosterPopup);
            SetRef(shop, "starterPopup", starterPopup);
            SetRef(shop, "packPopup", packPopup);
            SetRef(shop, "processingPopup", processing);
            SetRef(shop, "resultPopup", result);
            SetRef(shop, "heroGift", S("Velvet/Hero/HeroGift"));
            SetRef(shop, "heroCross", S("Velvet/Tutorial/TutorialCrossMark"));
            SetRef(shop, "heroOffline", S("Velvet/Hero/HeroOffline"));
            SetRef(shop, "heroCoins", S("Common/Shop/CommonShopCoin4"));
            SetRef(shop, "heroNoAds", S("Common/Shop/CommonShopNoAds"));
            SetRef(shop, "heroClock", S("Common/Shop/CommonShopIconClock"));
            SetRef(shop, "starterHero", S("Common/Shop/CommonShopCoin6"));
            SetRefs(shop, "comboHeroes", Enumerable.Range(1, 4).Select(i => (Object)S("Common/Shop/CommonShopCombo" + i)).ToList());
            SetRef(home, "shop", shop);

            // HomeView: trang, thanh trên, nền theo tab
            var homePage = frame.Find("Trang chủ");
            var collection = frame.Find("Bộ sưu tập");
            if (homePage == null || collection == null) throw new Exception("Scene Home thiếu trang \"Trang chủ\" / \"Bộ sưu tập\" — chạy lại K1.");
            SetArray(view, "pages", new[] { page.gameObject, homePage.gameObject, collection.gameObject });
            SetArray(view, "tabHeaders", new[] { null, header.gameObject, header.gameObject });
            var bg = canvas.Find("Nền");
            SetRef(view, "background", bg != null ? bg.GetComponent<Image>() : null);
            SetRefs(view, "tabBackgrounds", new List<Object> { S("Velvet/Shop/ShopBackground"), S("Velvet/Home/HomeBackground"), S("Velvet/Home/HomeBackground") });
            page.gameObject.SetActive(false);
            header.gameObject.SetActive(true);

            // 4. Huy hiệu số lượt ở Trước màn
            PreLevelBadges(canvas);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            _log.AppendLine("  = Đã lưu " + HomePath);
        }

        internal static void Materials()
        {
            Color shadow = new Color32(0x14, 0x03, 0x1F, 0xB3);
            _matCard = OutlineMat("Shop Outline", new Color32(0x2A, 0x0F, 0x38, 0xFF), 0.2f, shadow);
            _matGold = OutlineMat("Shop Gold", new Color32(0x6A, 0x35, 0x00, 0xFF), 0.2f, new Color32(0x6A, 0x35, 0x00, 0xE6));
            _matGreen = OutlineMat("Shop Green", new Color32(0x0C, 0x45, 0x18, 0xFF), 0.2f, new Color32(0x0C, 0x45, 0x18, 0xE6));
            _matGray = OutlineMat("Shop Gray", new Color32(0x2F, 0x2A, 0x3A, 0xFF), 0.15f, new Color32(0x2F, 0x2A, 0x3A, 0xE6));
            _matPurple = OutlineMat("Shop Purple", new Color32(0x2B, 0x0F, 0x60, 0xFF), 0.15f, new Color32(0x2B, 0x0F, 0x60, 0xE6));
        }

        // ------------------------------------------------------------------ 1. Thanh trên Home

        private static RectTransform GroupHomeHeader(RectTransform frame)
        {
            var group = frame.Find(HeaderGroup) as RectTransform;
            if (group == null)
            {
                group = Place(NewUI(HeaderGroup, frame), 0, 0, 500, 1080);
                var first = frame.Find(HomeHeaderItems[0]);
                if (first != null) group.SetSiblingIndex(first.GetSiblingIndex());
            }
            int moved = 0;
            foreach (string name in HomeHeaderItems)
            {
                Transform t = frame.Find(name);
                if (t == null) continue;
                t.SetParent(group, false);
                moved++;
            }
            _log.AppendLine($"  · {HeaderGroup}: gom {moved} phần (ẩn khi mở tab Cửa hàng)");
            return group;
        }

        // ------------------------------------------------------------------ 2. Trang Cửa hàng

        private static ShopPage BuildShopPage(RectTransform frame)
        {
            Transform old = frame.Find("Cửa hàng");
            int index = old != null ? old.GetSiblingIndex() : 0;
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var page = Place(NewUI("Cửa hàng", frame), 0, 0, 500, 1080);
            page.SetSiblingIndex(index);
            var view = page.gameObject.AddComponent<ShopPage>();

            // Vùng cuộn (Figma Đợt 30 "Shop / Scroll viewport" 0,128 500×822: dưới vùng tiêu đề, trên thanh điều hướng) — mép trên / dưới mờ dần
            var viewport = Place(NewUI("Vùng cuộn", page), 0, 128, 500, 822);
            var hit = viewport.gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0f);
            var mask = viewport.gameObject.AddComponent<RectMask2D>();
            mask.softness = new Vector2Int(0, 24);
            var content = NewUI("Nội dung", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 14, 48); // U5: dải mục đầu ở y 142 (Figma Đợt 30), không chạm ví treo
            layout.spacing = 30f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = false; // R3: mục giữ rộng 500, căn giữa trên màn rộng (không giãn ngang)
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.1f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.135f;
            scroll.scrollSensitivity = 30f;

            RectTransform starter = StarterSection(content, out TextMeshProUGUI timer);
            (GameObject noAdsBuy, GameObject noAdsOwned) = NoAdsSection(content);
            RectTransform combo = ComboSection(content);
            List<Object> tiles = BoosterSection(content);
            RectTransform coins = CoinSection(content);
            GiftRefs gifts = GiftSection(content);
            Button restore = RestoreSection(content);

            // Thanh trên Cửa hàng (Figma Đợt 30 "Tiêu đề màn · tràn ngang")
            CoinCounter counter = ScreenHeader(page, "Thanh trên · Cửa hàng", "CỬA HÀNG", "nav.shop", out Button plus);

            SetRef(view, "coinCounter", counter);
            SetRef(view, "coinPlusButton", plus);
            SetRef(view, "scroll", scroll);
            SetRef(view, "content", content);
            SetRef(view, "starterSection", starter);
            SetRef(view, "comboSection", combo);
            SetRef(view, "coinSection", coins);
            SetRef(view, "starterTimer", timer);
            SetRef(view, "noAdsBuy", noAdsBuy);
            SetRef(view, "noAdsOwned", noAdsOwned);
            SetRefs(view, "boosterTiles", tiles);
            SetRef(view, "dailyButton", gifts.DailyButton);
            SetRef(view, "dailyWait", gifts.DailyWait);
            SetRef(view, "dailyWaitText", gifts.DailyWaitText);
            SetRef(view, "adButton", gifts.AdButton);
            SetRef(view, "adLabel", gifts.AdLabel);
            SetRef(view, "adWait", gifts.AdWait);
            SetRef(view, "adWaitText", gifts.AdWaitText);
            SetRef(view, "restoreButton", restore);
            _log.AppendLine("  + Trang Cửa hàng (Figma 49 / 50 / 07 / 51): Ưu đãi đặc biệt · Không quảng cáo · Combo ×4 · Booster ×4 · Coin ×6 · Quà miễn phí · Khôi phục");
            return view;
        }

        /// <summary>
        /// Bản sửa UI U5 (Figma Đợt 30 "Tiêu đề màn · tràn ngang"): dải tím tràn hết chiều ngang ở mép trên (500×114, mép dưới viền vàng),
        /// tiêu đề 48 căn giữa có viền + bóng, ví coin treo ở mép dưới bên phải (y 92…148). Dùng chung Cửa hàng + Bộ sưu tập.
        /// </summary>
        internal static CoinCounter ScreenHeader(RectTransform page, string name, string vi, string key, out Button plus)
        {
            var hud = Place(NewUI(name, page), 0, 0, 500, 150);
            // Thân dải kéo dài thêm 300 lên trên khung thiết kế: màn cao hơn 1080 vẫn kín tới mép trên.
            NewImage("Dải tiêu đề", hud, S("Velvet/UI/ScreenHeaderBand"), 0, -300, 500, 114 + 300, sliced: true);
            var title = NewText(vi, hud, vi, 0, 22, 500, 70, 48, Color.white);
            Localize(title, key);
            StyleTitle(title, new Color32(0x3A, 0x05, 0x3A, 0xFF), "Shop", 48f);
            NewImage("Ví", hud, S("Velvet/Currency/CurrencyPillV2"), 326, 98, 150, 44, sliced: true);
            NewImage("Coin", hud, S("Velvet/Currency/CurrencyCoin"), 312, 94, 52, 52);
            var coinText = NewText("Số coin", hud, "0", 364, 103, 84, 38, 24, Color.white);
            TextShadow(coinText, "Shadow Purple", ShadowPurple);
            plus = ImageButton(hud, "Nút +", "Velvet/Currency/CurrencyPlus", 446, 100, 40, 40);
            return coinText.gameObject.AddComponent<CoinCounter>();
        }

        /// <summary>1 mục trong trang cuộn: cao cố định (LayoutElement), con đặt theo toạ độ Figma tính từ đỉnh mục.</summary>
        internal static RectTransform Section(RectTransform content, string name, float height)
        {
            var sec = Place(NewUI(name, content), 0, 0, 500, height);
            var le = sec.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return sec;
        }

        internal static void SectionHeader(RectTransform sec, string color, string key, string vi)
        {
            // U5: dải mục sạch Đợt 30 (viên thuốc lõi phẳng, viền vàng), chữ 30 căn giữa phần lõi
            NewImage("Dải tiêu đề", sec, S("Velvet/Shop/ShopSectionBandV2_" + color), 0, 0, 500, 64, sliced: true);
            var t = NewText("Tiêu đề mục", sec, vi, 0, 0, 500, 60, 30, Color.white);
            Localize(t, key);
            t.fontSharedMaterial = _matCard;
        }

        internal static Image Card(Transform parent, string name, float x, float y, float w, float h, bool featured) =>
            NewImage(name, parent, S(featured ? "Velvet/Shop/ShopPackPanel_Featured" : "Velvet/Shop/ShopPackPanel_Normal"), x, y, w, h, sliced: true);

        /// <summary>Thẻ bấm được (mở chi tiết gói) — không nhún để khỏi rung cả thẻ khi kéo cuộn.</summary>
        private static void CardHook(Image card, string productId)
        {
            card.raycastTarget = true;
            var btn = card.gameObject.AddComponent<Button>();
            btn.targetGraphic = card;
            btn.transition = Selectable.Transition.None;
            Hook(card.gameObject, productId, details: true);
        }

        internal static void Hook(GameObject go, string productId, bool details)
        {
            var hook = go.AddComponent<ShopProductHook>();
            var so = new SerializedObject(hook);
            so.FindProperty("productId").stringValue = productId;
            so.FindProperty("details").boolValue = details;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static TextMeshProUGUI CardText(Transform parent, string name, string text, float x, float y, float w, float h, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, Material mat = null)
        {
            var t = NewText(name, parent, text, x, y, w, h, size, color);
            t.alignment = align;
            if (mat != null) t.fontSharedMaterial = mat;
            return t;
        }

        /// <summary>Nút Velvet v4 (UIButton_Gold / Primary / Secondary, 9-slice) nhún khi bấm; chữ do nơi gọi thêm vào.</summary>
        internal static Button UiButton(Transform parent, string kind, string name, float x, float y, float w, float h, bool disabled = false)
        {
            string baseName = "Velvet/Button/UIButton_" + kind;
            var img = NewImage(name, parent, S(baseName + (disabled ? "_Disabled" : "_Default")), x, y, w, h, sliced: true);
            img.raycastTarget = !disabled;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S(baseName + "_Pressed");
            st.disabledSprite = S(baseName + "_Disabled");
            btn.spriteState = st;
            btn.interactable = !disabled;
            if (!disabled) img.gameObject.AddComponent<ButtonPress>();
            CenterPivot(img.rectTransform);
            return btn;
        }

        /// <summary>Chữ phủ kín nút (chừa đế dày phía dưới), căn giữa.</summary>
        internal static TextMeshProUGUI ButtonLabel(Button btn, string text, float size, Material mat, string key = null)
        {
            var label = NewUI("Chữ", btn.transform);
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(8f, 6f);
            label.offsetMax = new Vector2(-8f, 0f);
            var t = label.gameObject.AddComponent<TextMeshProUGUI>();
            Style(t, size, Color.white);
            t.text = text;
            t.characterSpacing = 2f;
            t.fontSharedMaterial = mat;
            Localize(t, key);
            return t;
        }

        /// <summary>Hàng "icon coin + số" căn giữa trong khung (x, y, w, h).</summary>
        internal static TextMeshProUGUI CoinRow(Transform parent, string name, float x, float y, float w, float h, float icon, float size, Color color, string text, Material mat)
        {
            var row = Place(NewUI(name, parent), x, y, w, h);
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.spacing = 4f;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;
            var img = NewImage("Coin", row, S("Common/Shop/CommonShopCoinBalance"), 0, 0, icon, icon);
            var le = img.gameObject.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = icon;
            le.minHeight = le.preferredHeight = icon;
            var t = NewText("Số", row, text, 0, 0, 10, h, size, color);
            t.fontSharedMaterial = mat;
            return t;
        }

        /// <summary>Ô vật phẩm vuông (ItemSlot) + icon + số lượng góc dưới-phải.</summary>
        internal static void ItemSlot(Transform parent, string name, float x, float y, float size, Sprite icon, float iconSize, float iconDx, float iconDy, string count, float countSize)
        {
            var slot = Place(NewUI(name, parent), x, y, size, size);
            NewImage("Ô", slot, S("Velvet/Shop/ShopItemSlot"), 0, 0, size, size);
            NewImage("Icon", slot, icon, iconDx, iconDy, iconSize, iconSize);
            float h = countSize + 6f;
            CardText(slot, "Số lượng", count, 0, size - h - 2f, size - 4f, h, countSize, Color.white, TextAlignmentOptions.MidlineRight, _matCard);
        }

        /// <summary>
        /// Docs 120 (bạn chốt "ôm góc, không vượt mép phải"): ảnh nhãn 384×256, hình nổ chiếm x 34–350, y 30–224.
        /// Mép phải hình nổ cách mép phải thẻ <see cref="TagInset"/>; đỉnh hình nổ chồng lên viền trên <paramref name="overhang"/> px.
        /// Chữ chỉ nằm trong phần giữa hình nổ (68 % × 40 %), tự co. Tâm xoay ở giữa (nhịp đập).
        /// </summary>
        internal static Image CornerTag(Transform card, float cardW, float w, float h, string text, float size, string key = null, float overhang = 14f)
        {
            var tag = NewImage("Nhãn góc", card, S("Common/Shop/CommonShopCornerTag"), TagX(cardW, w), TagY(h, overhang), w, h);
            tag.raycastTarget = false;
            var t = CardText(tag.transform, "Chữ", text, w * 0.16f, h * 0.3f, w * 0.68f, h * 0.4f, size, Color.white, TextAlignmentOptions.Center, _matCard);
            AutoSize(t, 10f, size);
            Localize(t, key);
            CenterPivot(tag.rectTransform);
            return tag;
        }

        internal const float TagInset = 4f;
        internal static float TagX(float cardW, float w) => cardW - TagInset - w * 350f / 384f;
        internal static float TagY(float h, float overhang) => -overhang - h * 30f / 256f;

        /// <summary>Docs 120: chữ tự co PHẢI có cỡ min / max (để mặc định 0 → chữ cỡ 0, không hiện — lỗi giá nút "Theme +").</summary>
        internal static TextMeshProUGUI AutoSize(TextMeshProUGUI t, float min, float max)
        {
            t.enableAutoSizing = true;
            t.fontSizeMin = min;
            t.fontSizeMax = max;
            return t;
        }

        internal static Sprite BoosterIcon(int i) => S("Velvet/Booster/BoosterIcon_" + BoosterNames[i]);

        internal static string Vnd(int amount) => amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', '.') + "₫";

        // ---- Ưu đãi đặc biệt (Gói khởi đầu) — mục 491

        private static RectTransform StarterSection(RectTransform content, out TextMeshProUGUI timer)
        {
            ShopProduct p = ShopCatalog.Starter;
            var sec = Section(content, "Mục · Ưu đãi đặc biệt", 491);
            SectionHeader(sec, "Red", "shop.sec_offer", "ƯU ĐÃI ĐẶC BIỆT");
            var card = Card(sec, "Thẻ · Gói khởi đầu", 24, 80, 452, 411, featured: true);
            CardHook(card, p.Id);
            Transform c = card.transform;
            Localize(CardText(c, "Tên gói", "GÓI KHỞI ĐẦU", 0, 32, 452, 38, 34, Cream, mat: _matCard), "shop.starter");
            Localize(CardText(c, "Dòng phụ", "Cơ hội đầu tiên · chỉ mua được một lần", 0, 80, 452, 19, 17, Lilac), "shop.starter_sub");

            // Docs 120: tia sáng xoay tại tâm, nằm trong ô cắt bằng lòng thẻ (không lấn viền)
            RectTransform rays = MaskedRays(c, 452, 411, 322, 194, 230);
            Image glow = TrayGlow(c, 34, 117, 184, 184);
            NewImage("Khay thưởng", c, S("Velvet/Shop/ShopItemTray"), 34, 117, 184, 184, sliced: true);
            float[,] pos = { { 48, 131 }, { 132, 131 }, { 48, 215 }, { 132, 215 } };
            for (int i = 0; i < 4; i++)
                ItemSlot(c, "Ô " + BoosterNames[i], pos[i, 0], pos[i, 1], 72, BoosterIcon(i), 52, 10, 6,
                    "×" + p.Reward.Booster((BoosterType)i), 20);
            NewImage("Hình gói", c, S("Common/Shop/CommonShopCombo2"), 242, 109, 160, 160);
            CoinRow(c, "Số coin", 242, 259, 160, 38, 38, 34, Gold, Num(p.Reward.Coins), _matCard);

            // Docs 120: đồng hồ trong ô viên vàng (cùng kiểu popup), giá gạch nằm trong nút, thẻ có đủ hiệu ứng mời mua
            (TextMeshProUGUI t, RectTransform clock, Image pillGlow) = TimerPill(c, 32, 320, 196, 52, 22);
            timer = t;
            var buy = UiButton(c, "Gold", "Nút giá", 244, 316, 176, 64);
            TextMeshProUGUI price = ButtonLabel(buy, Vnd(p.PriceVnd), 28, _matGold);
            PriceStack(buy, price, Vnd(p.FullPriceVnd), Vnd(p.PriceVnd));
            Hook(buy.gameObject, p.Id, details: false);
            Image shine = Shine(buy);
            Image tag = CornerTag(c, 452, 124, 83, "−80%", 26);
            Highlight(card.gameObject, rays, new[] { tag.rectTransform }, buy, shine, glow, new Graphic[] { pillGlow }, clock);
            return sec;
        }

        internal static string Num(int n) => n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', '.');

        // ---- Không quảng cáo — mục 288

        private static (GameObject buy, GameObject owned) NoAdsSection(RectTransform content)
        {
            ShopProduct p = ShopCatalog.NoAds;
            var sec = Section(content, "Mục · Không quảng cáo", 288);
            SectionHeader(sec, "Orange", "shop.sec_noads", "KHÔNG QUẢNG CÁO");
            var card = Card(sec, "Thẻ · Gỡ quảng cáo", 24, 80, 452, 208, featured: false);
            Transform c = card.transform;
            NewImage("Hình", c, S("Common/Shop/CommonShopNoAds"), 27, 40, 124, 124);
            Localize(CardText(c, "Tên gói", "GỠ QUẢNG CÁO", 155, 32, 262, 34, 30, Cream, TextAlignmentOptions.MidlineLeft, _matCard), "shop.noads");
            var sub = CardText(c, "Dòng phụ", "Không còn quảng cáo xen giữa các màn chơi", 155, 72, 262, 36, 16, Lilac, TextAlignmentOptions.TopLeft);
            sub.textWrappingMode = TextWrappingModes.Normal;
            sub.lineSpacing = -14f;
            Localize(sub, "shop.noads_sub");
            ItemSlot(c, "Ô coin", 155, 114, 64, S("Common/Shop/CommonShopCoinBalance"), 46, 9, 5, Num(p.Reward.Coins), 18);

            var buy = UiButton(c, "Gold", "Nút giá", 231, 115, 176, 62);
            ButtonLabel(buy, Vnd(p.PriceVnd), 28, _matGold);
            Hook(buy.gameObject, p.Id, details: false);
            var owned = UiButton(c, "Secondary", "Đã mua", 231, 115, 176, 62, disabled: true);
            ButtonLabel(owned, "ĐÃ MUA", 24, _matGray, "shop.owned").color = GrayText;
            owned.gameObject.SetActive(false);
            return (buy.gameObject, owned.gameObject);
        }

        // ---- Combo — mục 1036

        private static RectTransform ComboSection(RectTransform content)
        {
            // Bản sửa UI U5 (Figma Đợt 30 "PackCardV2"): thẻ 452×262 chia 2 phần rõ — vùng sáng (hình gói + coin + 4 ô booster)
            // và dải tím (tên gói + nút giá) — khung vàng ruột trong suốt phủ lên trên; thẻ cách nhau 16.
            const float cardH = 262f, step = 278f, first = 78f;
            var sec = Section(content, "Mục · Combo", first + 3 * step + cardH);
            SectionHeader(sec, "Blue", "shop.sec_combo", "COMBO");
            string[] keys = { "shop.combo_mini", "shop.combo_power", "shop.combo_super", "shop.combo_legend" };
            string[] vi = { "GÓI MINI", "GÓI SỨC MẠNH", "GÓI SIÊU CẤP", "GÓI HUYỀN THOẠI" };
            for (int k = 0; k < 4; k++)
            {
                ShopProduct p = ShopCatalog.Combos[k];
                bool featured = k >= 2; // Phổ biến / Tốt nhất
                var card = NewImage("Thẻ · " + vi[k], sec, null, 24, first + k * step, 452, cardH);
                card.color = new Color(1f, 1f, 1f, 0f); // vùng bấm trong suốt (mở chi tiết gói)
                CardHook(card, p.Id);
                Transform c = card.transform;
                NewImage("Vùng sáng", c, S("Velvet/Shop/ShopPackCardV2_Content"), 9, 9, 434, 160, sliced: true);
                NewImage("Dải tên", c, S("Velvet/Shop/ShopPackCardV2_Band"), 9, 169, 434, 84, sliced: true);
                NewImage("Khung", c, S(featured ? "Velvet/Shop/ShopPackCardV2_FrameFeatured" : "Velvet/Shop/ShopPackCardV2_Frame"), 0, 0, 452, cardH, sliced: true);
                NewImage("Hình gói", c, S("Common/Shop/CommonShopCombo" + (k + 1)), 26, 14, 124, 124);
                CoinRow(c, "Số coin", 26, 132, 124, 38, 28, 24, Gold, Num(p.Reward.Coins), _matCard);
                float[] xs = { 178, 242, 306, 370 };
                for (int i = 0; i < 4; i++)
                    ItemSlot(c, "Ô " + BoosterNames[i], xs[i], 54, 58, BoosterIcon(i), 42, 8, 4, "×" + p.Reward.Booster((BoosterType)i), 18);
                var name = CardText(c, "Tên gói", vi[k], 30, 185, 220, 52, 30, Cream, TextAlignmentOptions.MidlineLeft, _matCard);
                name.enableAutoSizing = true; // "GÓI HUYỀN THOẠI" / bản dịch dài tự co, không tràn sang nút giá
                name.fontSizeMin = 18f;
                name.fontSizeMax = 30f;
                Localize(name, keys[k]);
                var buy = UiButton(c, "Gold", "Nút giá", 252, 181, 176, 60);
                ButtonLabel(buy, Vnd(p.PriceVnd), 26, _matGold);
                Hook(buy.gameObject, p.Id, details: false);
                if (k == 2) CornerTag(c, 452, 124, 83, "Phổ biến", 22, "shop.tag_popular");
                if (k == 3) CornerTag(c, 452, 124, 83, "Tốt nhất", 22, "shop.tag_best");
            }
            return sec;
        }

        // ---- Booster — mục 592

        private static List<Object> BoosterSection(RectTransform content)
        {
            var sec = Section(content, "Mục · Booster", 592);
            SectionHeader(sec, "Purple", "shop.sec_booster", "BOOSTER");
            float[,] pos = { { 24, 80 }, { 258, 80 }, { 24, 344 }, { 258, 344 } };
            var tiles = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                var card = Card(sec, "Ô booster · " + BoosterVi[i], pos[i, 0], pos[i, 1], 218, 248, featured: false);
                Transform c = card.transform;
                NewImage("Ô", c, S("Velvet/Shop/ShopItemSlot"), 57, 14, 104, 104);
                NewImage("Icon", c, BoosterIcon(i), 72, 29, 75, 75);
                Localize(CardText(c, "Tên", BoosterVi[i], 0, 124, 218, 27, 24, Cream, mat: _matCard), BoosterKeys[i]);
                var unlock = CardText(c, "Mở từ màn", "Mở từ màn " + ShopCatalog.BoosterUnlockLevel(type), 0, 157, 218, 17, 15, Lilac);

                // Bản sửa UI (01/12): nút nằm trọn trong viền vàng trong của thẻ (viền trong cách mép 27) — trước đây 25…193 × 180…234 tràn ra ngoài
                var buy = UiButton(c, "Gold", "Nút giá", 36, 176, 146, 44);
                CoinRow(buy.transform, "Giá", 0, 1, 146, 36, 28, 24, Color.white, ShopCatalog.BoosterPrice(type).ToString(), _matGold);

                var locked = Place(NewUI("Khoá", c), 0, 0, 218, 248);
                var lockedBtn = UiButton(locked, "Secondary", "Nút MÀN", 36, 176, 146, 44, disabled: true);
                var lockedLabel = ButtonLabel(lockedBtn, "MÀN " + ShopCatalog.BoosterUnlockLevel(type), 20, _matGray);
                lockedLabel.color = GrayText;
                var dim = NewImage("Phủ tối", locked, S("Velvet/Shop/ShopPackPanel_Normal"), 0, 0, 218, 248, sliced: true);
                dim.color = new Color(0f, 0f, 0f, 0.45f);
                NewImage("Ổ khoá", locked, S("Common/UI/CommonUILock"), 150, 86, 44, 44);

                var tile = card.gameObject.AddComponent<ShopBoosterTile>();
                SetEnum(tile, "type", i);
                SetRef(tile, "buyButton", buy);
                SetRef(tile, "openLook", buy.gameObject);
                SetRef(tile, "lockedLook", locked.gameObject);
                SetRef(tile, "unlockText", unlock);
                SetRef(tile, "lockedLabel", lockedLabel);
                bool open = i == 0; // xem trước trong Editor: Hoàn tác mở, 3 ô còn lại khoá (lúc chạy theo level thật)
                buy.gameObject.SetActive(open);
                locked.gameObject.SetActive(!open);
                tiles.Add(tile);
            }
            return tiles;
        }

        // ---- Coin — mục 512

        private static RectTransform CoinSection(RectTransform content)
        {
            var sec = Section(content, "Mục · Coin", 512);
            SectionHeader(sec, "Orange", "shop.sec_coin", "COIN");
            float[] xs = { 24, 179, 334 };
            float[] ys = { 80, 303 };
            for (int i = 0; i < 6; i++)
            {
                ShopProduct p = ShopCatalog.CoinPacks[i];
                var card = Card(sec, "Ô coin · " + Num(p.Reward.Coins), xs[i % 3], ys[i / 3], 141, 209, featured: i >= 4);
                // Bản sửa R1 (01/12): thẻ hẹp 141 → viền khung mỏng 0,3 (lòng 16…125 × 16…193) thay vì 0,5 (lòng chỉ 27…114);
                // hình / số / nút dồn vào trong lòng, nút không còn tràn qua viền vàng.
                card.pixelsPerUnitMultiplier = 100f / (card.sprite.pixelsPerUnit * CoinCardFrameScale);
                Transform c = card.transform;
                NewImage("Hình", c, S("Common/Shop/CommonShopCoin" + (i + 1)), 26.5f, 18, 88, 88);
                CardText(c, "Số coin", Num(p.Reward.Coins), 0, 106, 141, 29, 24, Gold, mat: _matCard);
                var buy = UiButton(c, "Gold", "Nút giá", 20, 140, 101, 44);
                var price = ButtonLabel(buy, Vnd(p.PriceVnd), 20, _matGold);
                price.characterSpacing = 0f;
                price.enableAutoSizing = true; // "999.000₫" tự co trong nút 101
                price.fontSizeMin = 14f;
                price.fontSizeMax = 20f;
                Hook(buy.gameObject, p.Id, details: false);
                string tag = ShopCatalog.CoinPackTags[i];
                if (!string.IsNullOrEmpty(tag)) CornerTag(c, 141, 76, 51, tag, 15, overhang: 8f);
            }
            return sec;
        }

        // ---- Quà miễn phí — mục 331

        private sealed class GiftRefs
        {
            public Button DailyButton, AdButton;
            public GameObject DailyWait, AdWait;
            public TextMeshProUGUI DailyWaitText, AdWaitText, AdLabel;
        }

        private static GiftRefs GiftSection(RectTransform content)
        {
            var sec = Section(content, "Mục · Quà miễn phí", 331);
            SectionHeader(sec, "Green", "shop.sec_free", "QUÀ MIỄN PHÍ");
            var refs = new GiftRefs();

            // Bản sửa R1 (01/12): lòng thẻ 218×251 là 27…191 × 27…224 (viền vàng trong) — trước đây nút 25…193 × 183…237 tràn ra ngoài.
            var daily = Card(sec, "Ô · Quà mỗi ngày", 24, 80, 218, 251, featured: false).transform;
            NewImage("Hình", daily, S("Common/Shop/CommonShopGift"), 67, 28, 84, 84);
            Localize(CardText(daily, "Tên", "QUÀ MỖI NGÀY", 0, 114, 218, 25, 22, Cream, mat: _matCard), "shop.daily");
            CoinRow(daily, "Số coin", 0, 142, 218, 30, 28, 24, Gold, ShopCatalog.DailyGiftCoins.ToString(), _matCard);
            refs.DailyButton = UiButton(daily, "Primary", "Nút NHẬN", 33, 176, 152, 44);
            ButtonLabel(refs.DailyButton, "NHẬN", 24, _matGreen, "btn.claim");
            var dWait = UiButton(daily, "Secondary", "Chờ", 33, 176, 152, 44, disabled: true);
            refs.DailyWaitText = ButtonLabel(dWait, "05:12:30", 20, _matGray);
            refs.DailyWaitText.color = GrayText;
            refs.DailyWait = dWait.gameObject;
            refs.DailyWait.SetActive(false);

            var ad = Card(sec, "Ô · Quà quảng cáo", 258, 80, 218, 251, featured: false).transform;
            NewImage("Hình", ad, S("Common/Shop/CommonShopIconAd"), 67, 28, 84, 84);
            Localize(CardText(ad, "Tên", "XEM QUẢNG CÁO", 0, 114, 218, 25, 22, Cream, mat: _matCard), "shop.ad");
            CoinRow(ad, "Số coin", 0, 142, 218, 30, 28, 24, Gold, ShopCatalog.AdGiftCoins.ToString(), _matCard);
            refs.AdButton = UiButton(ad, "Primary", "Nút XEM", 33, 176, 152, 44);
            refs.AdLabel = ButtonLabel(refs.AdButton, "XEM · 3/3", 22, _matGreen);
            var aWait = UiButton(ad, "Secondary", "Chờ", 33, 176, 152, 44, disabled: true);
            refs.AdWaitText = ButtonLabel(aWait, "05:12:30", 20, _matGray);
            refs.AdWaitText.color = GrayText;
            refs.AdWait = aWait.gameObject;
            refs.AdWait.SetActive(false);
            return refs;
        }

        // ---- Khôi phục giao dịch — mục 68

        private static Button RestoreSection(RectTransform content)
        {
            var sec = Section(content, "Khôi phục giao dịch", 68);
            var btn = UiButton(sec, "Secondary", "Nút KHÔI PHỤC", 100, 8, 300, 52);
            ButtonLabel(btn, "KHÔI PHỤC GIAO DỊCH", 18, _matPurple, "shop.restore").characterSpacing = 0f;
            return btn;
        }

        /// <summary>Nút ảnh (không 9-slice) nhún khi bấm.</summary>
        internal static Button ImageButton(Transform parent, string name, string sprite, float x, float y, float w, float h)
        {
            var img = NewImage(name, parent, S(sprite), x, y, w, h);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.None;
            img.gameObject.AddComponent<ButtonPress>();
            CenterPivot(img.rectTransform);
            return btn;
        }

        // ------------------------------------------------------------------ 3. Popup

        /// <summary>Nút "Nút b" (ButtonBuy 324×64): ô trái cho icon coin / "₫", chữ bên phải icon.</summary>
        internal static (Button btn, TextMeshProUGUI label) BuyButton(RectTransform panel, float x, float y, float w, float h)
        {
            var img = NewImage("Nút mua", panel, S("Velvet/Button/ButtonBuy_Normal"), x, y, w, h, sliced: true);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S("Velvet/Button/ButtonBuy_Pressed");
            st.disabledSprite = S("Velvet/Button/ButtonBuy_Disabled");
            btn.spriteState = st;
            img.gameObject.AddComponent<ButtonPress>();
            CenterPivot(img.rectTransform);
            var label = NewUI("Chữ", img.transform);
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(52f, 6f);
            label.offsetMax = new Vector2(-16f, 0f);
            var t = label.gameObject.AddComponent<TextMeshProUGUI>();
            Style(t, 24f, Color.white);
            t.characterSpacing = 2f;
            t.fontSharedMaterial = _matGold;
            return (btn, t);
        }

        internal static TextMeshProUGUI AutoTitle(RectTransform panel)
        {
            var title = panel.Find("Tiêu đề").GetComponent<TextMeshProUGUI>();
            title.enableAutoSizing = true;
            title.fontSizeMin = 20f;
            // Docs 118: "ƯU ĐÃI KHỞI ĐẦU" ở cỡ 40 tràn ra 2 đuôi ruy băng → chữ chỉ nằm trong THÂN ruy băng (lề 22 mỗi bên), tối đa 34
            title.fontSizeMax = 34f;
            title.margin = new Vector4(22f, 0f, 22f, 0f);
            return title;
        }

        /// <summary>Khay vật phẩm 308 (Figma 52 / 53 / 55): 5 ô 84 xếp 3 + 2; lúc chạy RewardTray xếp lại theo số vật phẩm.</summary>
        private static RewardTray BuildTray(RectTransform panel, float x, float y)
        {
            var tray = NewImage("Khay thưởng", panel, S("Velvet/Shop/ShopItemTray"), x, y, 308, 212, sliced: true);
            var slots = new List<Object>();
            var icons = new List<Object>();
            var counts = new List<Object>();
            float[,] pos = { { 16, 16 }, { 112, 16 }, { 208, 16 }, { 64, 112 }, { 160, 112 } };
            for (int i = 0; i < 5; i++)
            {
                var slot = Place(NewUI("Ô vật phẩm " + (i + 1), tray.transform), pos[i, 0], pos[i, 1], 84, 84);
                NewImage("Ô", slot, S("Velvet/Shop/ShopItemSlot"), 0, 0, 84, 84);
                icons.Add(NewImage("Icon", slot, i == 0 ? S("Common/Shop/CommonShopCoinBalance") : BoosterIcon(i - 1), 14, 8, 56, 56));
                counts.Add(CardText(slot, "Số lượng", i == 0 ? "500" : "×1", 0, 54, 78, 30, 19, Color.white, TextAlignmentOptions.MidlineRight, _matCard));
                slots.Add(slot);
            }
            var view = tray.gameObject.AddComponent<RewardTray>();
            SetRefs(view, "slots", slots);
            SetRefs(view, "icons", icons);
            SetRefs(view, "counts", counts);
            SetRef(view, "coinIcon", S("Common/Shop/CommonShopCoinBalance"));
            SetRefs(view, "boosterIcons", Enumerable.Range(0, 4).Select(i => (Object)BoosterIcon(i)).ToList());
            return view;
        }

        // ---- Figma 18 Mua booster

        private static BoosterBuyPopup BuildBoosterPopup(RectTransform canvas)
        {
            var root = Root(canvas, "BoosterBuyPopup (Velvet)");
            var panel = Panel(root, 437f, 618.5f, Mood.Neutral, null, "MUA BÚA?");
            SettingsPopupBuilder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            var title = AutoTitle(panel);
            var icon = NewImage("Hình booster", panel, BoosterIcon(2), 140, -125, 150, 150);
            icon.transform.SetAsFirstSibling();

            Inset(panel, 31, 100, 368, 104);
            var l1 = CardText(panel, "Giá 1 lượt", "Giá 1 lượt", 55, 114, 180, 32, 20, TextLabel, TextAlignmentOptions.MidlineLeft);
            Localize(l1, "shop.price_one");
            var price = CardText(panel, "Giá", "120", 215, 114, 160, 35, 22, TextValue, TextAlignmentOptions.MidlineRight);
            var l2 = CardText(panel, "Bạn đang có", "Bạn đang có", 55, 154, 180, 32, 20, TextLabel, TextAlignmentOptions.MidlineLeft);
            Localize(l2, "shop.you_have");
            var have = CardText(panel, "Đang có", "640", 215, 154, 160, 35, 22, TextValue, TextAlignmentOptions.MidlineRight);
            Divider(panel, 218);
            (Button buy, TextMeshProUGUI buyLabel) = BuyButton(panel, 53, 253, 324, 64);
            buyLabel.text = "MUA 120";
            var coin = NewImage("Icon giá", buy.transform, S("Common/Shop/CommonShopCoinBalance"), 10, 6, 50, 50);
            var cancel = Btn(panel, ButtonKind.Secondary, 53, 329, 324, 56, "btn.cancel", "HỦY");

            var popup = root.gameObject.AddComponent<BoosterBuyPopup>();
            SetRef(popup, "icon", icon);
            SetRefs(popup, "boosterIcons", Enumerable.Range(0, 4).Select(i => (Object)BoosterIcon(i)).ToList());
            SetRef(popup, "titleText", title);
            SetRef(popup, "priceText", price);
            SetRef(popup, "haveText", have);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "buyLabel", buyLabel);
            SetRef(popup, "buyCoinIcon", coin.gameObject);
            SetRef(popup, "cancelButton", cancel);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + BoosterBuyPopup (Velvet) (Figma 18: giá 1 lượt / đang có, MUA, HỦY)");
            return popup;
        }

        // ---- Figma 52 Ưu đãi khởi đầu

        private static ShopOfferPopup BuildStarterPopup(RectTransform canvas)
        {
            var root = Root(canvas, "StarterPopup (Velvet)");
            var panel = Panel(root, 730f, 529.5f, Mood.Neutral, null, "ƯU ĐÃI KHỞI ĐẦU"); // Docs 118: +17 cho ô đồng hồ + nút 78
            SettingsPopupBuilder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            var title = AutoTitle(panel);
            var sub = CardText(panel, "Phụ đề", "Chào mừng bạn vượt qua màn 10!", 40, 100, 350, 30, 19, Cream, mat: _matCard);
            // Docs 118: tia sáng xoay sau hình gói (vẽ trước → nằm dưới)
            var rays = NewImage("Tia sáng", panel, S("Common/Shop/CommonShopHeroRays"), 95, 92, 240, 240);
            rays.raycastTarget = false;
            CenterPivot(rays.rectTransform); // Docs 120: xoay tại tâm hình gói (trước xoay quanh góc trên-trái → quét khắp popup)
            sub.transform.SetAsLastSibling(); // dòng chào nằm trên tia sáng
            var hero = NewImage("Hình gói", panel, S("Common/Shop/CommonShopCoin6"), 140, 137, 150, 150);
            var discount = CardText(panel, "Giảm giá", "−80%", 280, 138, 110, 45, 28, Discount, mat: _matCard);
            CenterPivot(discount.rectTransform); // nhịp đập quanh tâm chữ
            Image glow = TrayGlow(panel, 61, 290);
            RewardTray tray = BuildTray(panel, 61, 290);
            // Docs 118 (bạn chốt): đồng hồ trong ô viên thuốc nền tối viền vàng, icon 34, chữ 24 vàng
            // Docs 120 (bạn chốt "viên vàng sáng"): ô 300×58 nền vàng, chữ tím đậm 28, icon + chữ căn giữa, viền ánh nhấp nháy, đồng hồ tích tắc
            (TextMeshProUGUI timer, RectTransform clock, Image pillGlow) = TimerPill(panel, 65, 513, 300, 58, 28);
            Divider(panel, 580);
            // Docs 118 (bạn chốt): giá gạch NẰM TRONG nút — 109.000₫ nhỏ gạch đỏ ở trên, 22.000₫ to ở dưới; nút cao 78
            (Button buy, TextMeshProUGUI price) = BuyButton(panel, 53, 602, 324, 78);
            TextMeshProUGUI old = PriceStack(buy, price, "109.000₫", "22.000₫");
            DongSign(buy);
            Image shine = Shine(buy);
            Highlight(panel.gameObject, rays.rectTransform, new[] { discount.rectTransform }, buy, shine, glow, new Graphic[] { pillGlow }, clock);

            var popup = root.gameObject.AddComponent<ShopOfferPopup>();
            SetRef(popup, "titleText", title);
            SetRef(popup, "hero", hero);
            SetRef(popup, "subText", sub);
            SetRef(popup, "discountText", discount);
            SetRef(popup, "tray", tray);
            SetRef(popup, "timerText", timer);
            SetRef(popup, "timerIcon", clock);
            SetRef(popup, "oldPriceText", old);
            SetRef(popup, "priceText", price);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + StarterPopup (Velvet) (Figma 52: −80%, 5 vật phẩm, đếm 48 giờ, giá gạch) · Docs 118: ô đồng hồ, giá gạch trong nút, tia sáng / nhịp đập / vệt sáng");
            return popup;
        }

        // ------------------------------------------------------------------ Docs 118: giá gạch trong nút, ô đồng hồ, hiệu ứng mời mua

        private static readonly Color StrikeRed = new Color32(0xFF, 0x9A, 0x9A, 0xFF);

        /// <summary>
        /// Giá trong nút 2 tầng: <paramref name="oldText"/> nhỏ gạch đỏ ở trên, <paramref name="newText"/> to ở dưới (nhãn có sẵn của nút).
        /// Trả chữ giá cũ. Vùng chữ giữ lề trái / phải của nhãn gốc (ô "₫" của BuyButton vẫn nằm trái).
        /// </summary>
        internal static TextMeshProUGUI PriceStack(Button btn, TextMeshProUGUI price, string oldText, string newText)
        {
            RectTransform lr = price.rectTransform;
            var oldRt = NewUI("Giá cũ", btn.transform);
            oldRt.anchorMin = new Vector2(0f, 0.62f);
            oldRt.anchorMax = new Vector2(1f, 1f);
            oldRt.offsetMin = new Vector2(lr.offsetMin.x, 0f);
            oldRt.offsetMax = new Vector2(lr.offsetMax.x, -5f);
            var old = oldRt.gameObject.AddComponent<TextMeshProUGUI>();
            Style(old, 18f, StrikeRed);
            old.text = "<s>" + oldText + "</s>";
            old.fontSharedMaterial = _matGold;
            lr.anchorMax = new Vector2(1f, 0.66f);
            lr.offsetMax = new Vector2(lr.offsetMax.x, 0f);
            price.fontSize = 30f;
            price.text = newText;
            return old;
        }

        private static readonly Color TimerInk = new Color32(0x4A, 0x10, 0x6B, 0xFF);

        /// <summary>
        /// Docs 120 (bạn chốt "viên vàng sáng"): ô nền vàng kim (ảnh nút Gold, không bấm được) + viền ánh vàng nhạt phía sau
        /// (OfferHighlight nhấp nháy); icon đồng hồ + chữ tím đậm cỡ cố định xếp thành 1 cụm CĂN GIỮA ô (HorizontalLayoutGroup).
        /// </summary>
        internal static (TextMeshProUGUI timer, RectTransform icon, Image glow) TimerPill(Transform parent, float x, float y, float w, float h, float size)
        {
            var glow = NewImage("Ánh ô đồng hồ", parent, S("Velvet/Button/UIButton_Gold_Default"), x - 5f, y - 5f, w + 10f, h + 10f, sliced: true);
            glow.color = new Color(1f, 0.93f, 0.55f, 0.6f);
            glow.raycastTarget = false;
            var pill = NewImage("Ô đồng hồ", parent, S("Velvet/Button/UIButton_Gold_Default"), x, y, w, h, sliced: true);
            pill.raycastTarget = false;
            var row = NewUI("Cụm giữa", pill.transform);
            row.anchorMin = Vector2.zero;
            row.anchorMax = Vector2.one;
            row.offsetMin = new Vector2(8f, 6f); // chừa đế nút phía dưới
            row.offsetMax = new Vector2(-8f, 0f);
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.spacing = 6f;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;
            float icon = Mathf.Round(size * 1.3f);
            var clock = NewImage("Đồng hồ", row, S("Common/Shop/CommonShopIconClock"), 0, 0, icon, icon);
            clock.raycastTarget = false;
            var le = clock.gameObject.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = icon;
            le.minHeight = le.preferredHeight = icon;
            var timer = NewText("Đếm giờ", row, "Còn 47:59:12", 0, 0, 10, h - 6f, size, TimerInk);
            return (timer, clock.rectTransform, glow);
        }

        /// <summary>Docs 120: tia sáng trong ô cắt RectMask2D bằng lòng thẻ (viền trong cách mép 27) — xoay tại tâm (cx, cy) tính từ góc thẻ.</summary>
        internal static RectTransform MaskedRays(Transform card, float cardW, float cardH, float cx, float cy, float size)
        {
            const float inset = 27f;
            var clip = Place(NewUI("Vùng tia sáng", card), inset, inset, cardW - 2f * inset, cardH - 2f * inset);
            clip.gameObject.AddComponent<RectMask2D>();
            clip.SetAsFirstSibling(); // nằm dưới chữ / hình của thẻ
            var rays = NewImage("Tia sáng", clip, S("Common/Shop/CommonShopHeroRays"), cx - inset - size / 2f, cy - inset - size / 2f, size, size);
            rays.raycastTarget = false;
            CenterPivot(rays.rectTransform);
            return rays.rectTransform;
        }

        /// <summary>Viền ánh vàng sau khay vật phẩm (cùng ảnh khay, nở 6 px, tô vàng — OfferHighlight làm sáng / tối).</summary>
        internal static Image TrayGlow(Transform parent, float trayX, float trayY, float w = 308f, float h = 212f)
        {
            var g = NewImage("Ánh vàng khay", parent, S("Velvet/Shop/ShopItemTray"), trayX - 6f, trayY - 6f, w + 12f, h + 12f, sliced: true);
            g.color = new Color(1f, 0.82f, 0.3f, 0.6f);
            g.raycastTarget = false;
            return g;
        }

        /// <summary>Vệt sáng lướt qua nút: ô cắt RectMask2D (thụt vào khỏi góc bo) + dải sáng nghiêng 18° (ảnh tạo lúc chạy).</summary>
        internal static Image Shine(Button btn)
        {
            var host = NewUI("Vệt sáng", btn.transform);
            host.anchorMin = Vector2.zero;
            host.anchorMax = Vector2.one;
            host.offsetMin = new Vector2(10f, 10f);
            host.offsetMax = new Vector2(-10f, -6f);
            host.gameObject.AddComponent<RectMask2D>();
            host.SetSiblingIndex(0); // dưới chữ
            var bandRt = NewUI("Dải sáng", host);
            bandRt.anchorMin = bandRt.anchorMax = bandRt.pivot = new Vector2(0.5f, 0.5f);
            bandRt.sizeDelta = new Vector2(44f, ((RectTransform)btn.transform).rect.height * 1.8f);
            bandRt.localRotation = Quaternion.Euler(0f, 0f, -18f);
            var band = bandRt.gameObject.AddComponent<Image>();
            band.color = new Color(1f, 1f, 1f, 0.55f);
            band.raycastTarget = false;
            band.enabled = false;
            return band;
        }

        /// <summary>Gắn OfferHighlight (tia sáng xoay, nhãn nhịp đập, nút phập phồng + vệt sáng, khay ánh vàng).</summary>
        internal static OfferHighlight Highlight(GameObject host, RectTransform rays, RectTransform[] beats, Button pulse, Image shine, Graphic glow,
            Graphic[] extraGlows = null, RectTransform tick = null)
        {
            var h = host.AddComponent<OfferHighlight>();
            SetRef(h, "rays", rays);
            if (beats != null) SetRefs(h, "beats", beats.Cast<Object>().ToList());
            SetRef(h, "pulseButton", pulse != null ? pulse.transform : null);
            SetRef(h, "shine", shine);
            SetRef(h, "glow", glow);
            if (extraGlows != null) SetRefs(h, "extraGlows", extraGlows.Cast<Object>().ToList());
            SetRef(h, "tick", tick);
            return h;
        }

        /// <summary>Ký hiệu "₫" ở ô trái nút mua (Figma "Ký hiệu ₫" 48×45, chữ 28).</summary>
        private static void DongSign(Button buy)
        {
            var t = NewText("Ký hiệu ₫", buy.transform, "₫", 10, 7, 48, 45, 28, Color.white);
            t.fontSharedMaterial = _matGold;
        }

        // ---- Figma 53 Chi tiết gói Combo

        private static ShopOfferPopup BuildPackPopup(RectTransform canvas)
        {
            var root = Root(canvas, "PackPopup (Velvet)");
            var panel = Panel(root, 669f, 529.5f, Mood.Neutral, null, "GÓI MINI");
            SettingsPopupBuilder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            var title = AutoTitle(panel);
            var rays = NewImage("Tia sáng", panel, S("Common/Shop/CommonShopHeroRays"), 95, 50, 240, 240); // Docs 118
            rays.raycastTarget = false;
            CenterPivot(rays.rectTransform); // Docs 120: xoay tại tâm
            var hero = NewImage("Hình gói", panel, S("Common/Shop/CommonShopCombo1"), 140, 95, 150, 150);
            Localize(CardText(panel, "Nội dung", "Nhận đủ coin và bộ booster dưới đây.", 40, 248, 350, 32, 20, TextBody), "shop.pack_body");
            Image glow = TrayGlow(panel, 61, 292);
            RewardTray tray = BuildTray(panel, 61, 292);
            Divider(panel, 518);
            (Button buy, TextMeshProUGUI price) = BuyButton(panel, 53, 553, 324, 64);
            price.text = "49.000₫";
            price.fontSize = 28f; // Docs 118: giá to hơn
            DongSign(buy);
            Image shine = Shine(buy);
            Highlight(panel.gameObject, rays.rectTransform, null, buy, shine, glow);

            var popup = root.gameObject.AddComponent<ShopOfferPopup>();
            SetRef(popup, "titleText", title);
            SetRef(popup, "hero", hero);
            SetRef(popup, "tray", tray);
            SetRef(popup, "priceText", price);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + PackPopup (Velvet) (Figma 53: hình gói, 5 vật phẩm, giá)");
            return popup;
        }

        // ---- Figma 54 Đang xử lý

        private static ShopProcessingPopup BuildProcessing(RectTransform canvas)
        {
            var root = Root(canvas, "ShopProcessingPopup (Velvet)");
            var panel = Panel(root, 379f, 540.5f, Mood.Neutral, "shop.processing", "ĐANG XỬ LÝ");
            AutoTitle(panel);
            var spinner = NewImage("Vòng chờ", panel, S("Common/Shop/CommonShopSpinner"), 140, 95, 150, 150);
            CenterPivot(spinner.rectTransform);
            var body = Wrap(CardText(panel, "Nội dung", "Đang chờ cửa hàng xác nhận. Đừng đóng game, thường mất 1–5 giây.", 40, 248, 350, 64, 20, TextBody));
            Localize(body, "shop.processing_body");
            Divider(panel, 324);

            var popup = root.gameObject.AddComponent<ShopProcessingPopup>();
            SetRef(popup, "spinner", spinner.rectTransform);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + ShopProcessingPopup (Velvet) (Figma 54: vòng chờ xoay)");
            return popup;
        }

        // ---- Figma 55 / 57–64 Kết quả

        private static ShopResultPopup BuildResult(RectTransform canvas)
        {
            var root = Root(canvas, "ShopResultPopup (Velvet)");
            var panel = Panel(root, 457f, 602f, Mood.Neutral, null, "MUA THÀNH CÔNG");
            var title = AutoTitle(panel);
            var hero = NewImage("Hình minh hoạ", panel, S("Velvet/Hero/HeroGift"), 125, -148, 180, 180);
            hero.transform.SetAsFirstSibling();
            var body = Wrap(CardText(panel, "Nội dung", "Vật phẩm đã được thêm vào túi của bạn.", 40, 100, 350, 64, 20, TextBody));
            RewardTray tray = BuildTray(panel, 61, 176);
            var divider = Divider(panel, 306);
            var primary = Btn(panel, ButtonKind.Primary, 53, 341, 324, 64, null, "TUYỆT!");
            var secondary = Btn(panel, ButtonKind.Secondary, 53, 417, 324, 56, null, "VỀ CỬA HÀNG");
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);

            var popup = root.gameObject.AddComponent<ShopResultPopup>();
            SetRef(popup, "panel", panel);
            SetRef(popup, "hero", hero);
            SetRef(popup, "ribbon", panel.Find("Ruy băng"));
            SetRef(popup, "titleText", title);
            SetRef(popup, "bodyText", body);
            SetRef(popup, "tray", tray);
            SetRef(popup, "divider", divider.rectTransform);
            SetRef(popup, "primaryButton", primary);
            SetRef(popup, "primaryLabel", primary.GetComponentInChildren<TextMeshProUGUI>());
            SetRef(popup, "secondaryButton", secondary);
            SetRef(popup, "secondaryLabel", secondary.GetComponentInChildren<TextMeshProUGUI>());
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + ShopResultPopup (Velvet) (Figma 55 / 57–64: dùng chung, khung tự co theo nội dung)");
            return popup;
        }

        // ------------------------------------------------------------------ 4. Trước màn: số lượt booster

        private static void PreLevelBadges(RectTransform canvas)
        {
            var popup = canvas.Find("PreLevelPopup (Velvet)")?.GetComponent<PreLevelPopup>();
            if (popup == null) throw new Exception("Scene Home thiếu PreLevelPopup (Velvet) — chạy lại K1.");
            var panel = popup.transform.Find("Panel");
            var badges = new List<GameObject>();
            var texts = new List<Object>();
            foreach (string b in BoosterNames)
            {
                var slot = panel.Find("Booster " + b);
                if (slot == null) throw new Exception("Trước màn thiếu ô Booster " + b);
                var old = slot.Find("Số lượt");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var badge = NewImage("Số lượt", slot, S("Velvet/Game/GameBadgeCount"), 49, -8, 24, 24);
                var t = NewText("Số", badge.transform, "3", 0, 1, 24, 22, 14, Color.white);
                t.fontSharedMaterial = _matCard;
                badge.gameObject.SetActive(false);
                badges.Add(badge.gameObject);
                texts.Add(t);
            }
            SetArray(popup, "boosterCountBadges", badges);
            SetRefs(popup, "boosterCountTexts", texts);
            _log.AppendLine("  · Trước màn: huy hiệu số lượt booster (Figma 04 \"3\")");
        }
    }
}

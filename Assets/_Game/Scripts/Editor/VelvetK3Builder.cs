using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Collection;
using SuitMerge.View.Home;
using SuitMerge.View.Shop;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.VelvetPopupKit;
using static SuitMerge.EditorTools.VelvetK2Builder;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K3 đợt 1 (30/11): scene Home (dựng sau K1 + K2).
    /// 1. Mục Theme trong Cửa hàng (Figma 06) chèn sau "Không quảng cáo". Bước K3b: dựng đủ bản bán — Thủy Mặc / Neon
    ///    "Chỉ theme" coin · "Theme + quà" ₫ · CHƠI THỬ, thẻ TRỌN BỘ THEME; mỗi thẻ có phần "đã có" (DÙNG THEME / ĐANG DÙNG),
    ///    ShopPage.SetThemes bật / tắt lúc chạy. (Đợt 1 cũ: nút xám SẮP RA MẮT.)
    /// 2. Tab Bộ sưu tập (Figma 08) thay trang "Sắp có…".
    /// 3. Popup theme dùng chung cho Figma 15 / 16.
    /// Chạy lại = dựng lại phần K3. Chạy lại K2 thì phải chạy lại K3 (K2 dựng lại cả trang Cửa hàng).
    /// </summary>
    public static class VelvetK3Builder
    {
        private const string HomePath = "Assets/_Game/Scenes/Home.unity";
        private const string ThemeSectionName = "Mục · Theme";

        private static readonly string[] Ids = { "Velvet", "Ink", "Neon" };
        private static readonly string[] NameKeys = { "theme.velvet", "theme.ink", "theme.neon" };
        private static readonly string[] NameVi = { "Velvet Night", "Thủy Mặc", "Midnight Neon" };
        private static readonly string[] DescKeys = { "theme.velvet_desc", "theme.ink_desc", "theme.neon_desc" };
        private static readonly string[] DescVi = { "Sân khấu tím · mặc định", "Giấy dó · sơn mài · hoa mai", "Kính tối · ánh sáng hologram" };

        private static readonly Color OwnedText = new Color32(0xFF, 0xE7, 0xA3, 0xFF);
        private static readonly Color UsingGreen = new Color32(0x99, 0xF0, 0x6B, 0xFF);
        private static readonly Color ShadowPurple = new Color32(0x3B, 0x0F, 0x5C, 0xE6);

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Khung/K3 · Bộ sưu tập + Theme (scene Home)", priority = 32)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Khung K3", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            _log = new StringBuilder("[Khung K3] Bộ sưu tập + Theme:\n");
            try
            {
                Build();
                AssetDatabase.SaveAssets();
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch)
                    EditorUtility.DisplayDialog("Khung K3",
                        "Đã dựng tab Bộ sưu tập + mục Theme trong Cửa hàng (scene Home).\nMở scene Loading rồi bấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Khung K3", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static void Build()
        {
            if (!File.Exists(HomePath)) throw new Exception("Chưa có scene Home — chạy menu K1 + K2 trước.");
            var scene = EditorSceneManager.OpenScene(HomePath, OpenSceneMode.Single);
            var view = Object.FindAnyObjectByType<HomeView>(FindObjectsInactive.Include);
            var home = Object.FindAnyObjectByType<HomeController>(FindObjectsInactive.Include);
            var shopPage = Object.FindAnyObjectByType<ShopPage>(FindObjectsInactive.Include);
            if (view == null || home == null) throw new Exception("Scene Home thiếu HomeView / HomeController — chạy lại K1.");
            if (shopPage == null) throw new Exception("Scene Home chưa có Cửa hàng — chạy K2 trước K3.");
            var frame = (RectTransform)view.transform;
            var canvas = (RectTransform)frame.parent;
            Materials();

            // 1. Mục Theme trong Cửa hàng
            RectTransform themeSection = ThemeSection(shopPage);
            SetRef(shopPage, "themeSection", themeSection);

            // 2. Tab Bộ sưu tập
            CollectionPage page = BuildCollectionPage(frame);
            ThemeInfoPopup popup = BuildThemePopup(canvas);

            var old = Object.FindAnyObjectByType<CollectionController>(FindObjectsInactive.Include);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var controller = new GameObject("CollectionController").AddComponent<CollectionController>();
            SetRef(controller, "page", page);
            SetRef(controller, "popup", popup);
            SetRefs(controller, "previews", Ids.Select(id => (Object)S("Common/Theme/CommonThemePreview_" + id)).ToList());
            SetRef(home, "collection", controller);

            // HomeView: trang 3 = Bộ sưu tập (có thanh trên riêng → ẩn thanh trên Home), nền như Cửa hàng
            var so = new SerializedObject(view);
            var pages = so.FindProperty("pages");
            var headers = so.FindProperty("tabHeaders");
            var bgs = so.FindProperty("tabBackgrounds");
            if (pages.arraySize < 3 || headers.arraySize < 3 || bgs.arraySize < 3) throw new Exception("HomeView chưa có 3 trang / thanh trên — chạy lại K2.");
            pages.GetArrayElementAtIndex(2).objectReferenceValue = page.gameObject;
            headers.GetArrayElementAtIndex(2).objectReferenceValue = null;
            bgs.GetArrayElementAtIndex(2).objectReferenceValue = S("Velvet/Shop/ShopBackground");
            so.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            _log.AppendLine("  = Đã lưu " + HomePath);
        }

        // ------------------------------------------------------------------ 1. Mục Theme (Figma 06)

        private static RectTransform ThemeSection(ShopPage shopPage)
        {
            Transform content = shopPage.transform.Find("Vùng cuộn/Nội dung");
            if (content == null) throw new Exception("Trang Cửa hàng thiếu \"Vùng cuộn/Nội dung\" — chạy lại K2.");
            Transform old = content.Find(ThemeSectionName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform noAds = content.Find("Mục · Không quảng cáo");

            // Bước K3b (Figma 06): header 64 · Velvet 228 · Thủy Mặc / Neon 284 (đã có → 228) · TRỌN BỘ 359; cách nhau 16.
            // Lúc chạy ShopPage.SetThemes xếp lại theo theme đã có (thẻ co lại, TRỌN BỘ ẩn khi đã có 1 theme).
            var sec = Section((RectTransform)content, ThemeSectionName, 1283);
            sec.SetSiblingIndex(noAds != null ? noAds.GetSiblingIndex() + 1 : 1);
            SectionHeader(sec, "Purple", "shop.sec_theme", "THEME");
            float[] ys = { 80, 324, 624 };
            var cards = new List<Object>();
            for (int i = 0; i < 3; i++) cards.Add(ThemeCard(sec, i, ys[i]));
            RectTransform all = AllThemesCard(sec, 924);
            SetRefs(shopPage, "themeCards", cards);
            SetRef(shopPage, "allThemesCard", all);
            _log.AppendLine("  + Cửa hàng · mục Theme (Figma 06): Velvet · Thủy Mặc 500 coin / 49.000₫ · Midnight Neon 700 coin / 69.000₫ · CHƠI THỬ · TRỌN BỘ 99.000₫");
            return sec;
        }

        /// <summary>1 thẻ theme Figma 06: phần BÁN (chưa có, cao 284) + phần ĐÃ CÓ (cao 228) — ThemeShopCard bật / tắt lúc chạy.</summary>
        private static ThemeShopCard ThemeCard(RectTransform sec, int i, float y)
        {
            bool velvet = i == 0;
            var card = Card(sec, "Thẻ theme · " + NameVi[i], 24, y, 452, velvet ? 228 : 284, featured: false);
            Transform c = card.transform;
            var thumb = NewImage("Ảnh theme", c, S("Common/Theme/CommonThemeThumb_" + Ids[i]), 32, 37, 124, 157);
            thumb.raycastTarget = true;
            var thumbBtn = thumb.gameObject.AddComponent<Button>();
            thumbBtn.targetGraphic = thumb;
            thumbBtn.transition = Selectable.Transition.None;
            NewImage("Khung vàng", c, S("Velvet/Shop/ShopThemeCoverFrame"), 28, 32, 132, 166, sliced: true);
            Localize(CardText(c, "Tên", NameVi[i], 174, 32, 250, 34, 30, Cream, TextAlignmentOptions.MidlineLeft, _matCard), NameKeys[i]);
            Localize(CardText(c, "Mô tả", DescVi[i], 174, 74, 250, 18, 16, Lilac, TextAlignmentOptions.MidlineLeft), DescKeys[i]);

            // Đã có: DÙNG THEME (xanh) / ĐANG DÙNG (xám) + gợi ý
            var owned = Place(NewUI("Đã có", c), 0, 0, 452, 228);
            var use = UiButton(owned, "Primary", "Nút DÙNG THEME", 174, 100, 252, 56);
            ButtonLabel(use, "DÙNG THEME", 24, _matGreen, "btn.use_theme");
            var inUse = UiButton(owned, "Secondary", "Nút ĐANG DÙNG", 174, 100, 252, 56, disabled: true);
            ButtonLabel(inUse, "ĐANG DÙNG", 24, _matGray, "theme.in_use").color = GrayText;
            Localize(CardText(owned, "Gợi ý", "Đổi theme trong Bộ sưu tập", 174, 164, 250, 18, 16, Gold, TextAlignmentOptions.MidlineLeft), "theme.change_hint");

            GameObject sale = null;
            Button coinBtn = null, trialBtn = null;
            if (!velvet)
            {
                ThemeInfo info = ThemeCatalog.All[i];
                var g = Place(NewUI("Bán", c), 0, 0, 452, 284);
                sale = g.gameObject;
                Localize(CardText(g, "Chỉ theme", "Chỉ theme", 174, 116, 120, 20, 18, Color.white, TextAlignmentOptions.MidlineLeft), "shop.theme_only");
                coinBtn = UiButton(g, "Gold", "Nút coin", 308, 100, 116, 52);
                CoinRow(coinBtn.transform, "Giá", 0, 1, 116, 44, 32, 26, Color.white, Num(info.CoinPrice), _matGold);
                Localize(CardText(g, "Theme + quà", "Theme + quà", 174, 160, 130, 20, 18, Color.white, TextAlignmentOptions.MidlineLeft), "shop.theme_gift");
                ShopReward r = info.Bundle.Reward;
                ItemSlot(g, "Ô coin", 174, 184, 52, S("Common/Shop/CommonShopCoinBalance"), 37, 7, 3, Num(r.Coins), 15);
                for (int b = 0; b < 4; b++)
                    if (r.Booster((BoosterType)b) > 0)
                        ItemSlot(g, "Ô booster", 232, 184, 52, BoosterIcon(b), 37, 7, 3, "×" + r.Booster((BoosterType)b), 15);
                var bundle = UiButton(g, "Gold", "Nút gói", 308, 172, 116, 52);
                ButtonLabel(bundle, Vnd(info.Bundle.PriceVnd), 22, _matGold);
                Hook(bundle.gameObject, info.Bundle.Id, details: false);
                trialBtn = UiButton(g, "Secondary", "Nút CHƠI THỬ", 32, 208, 124, 46);
                ButtonLabel(trialBtn, "CHƠI THỬ", 19, _matPurple, "btn.try");
            }

            var view = card.gameObject.AddComponent<ThemeShopCard>();
            var so = new SerializedObject(view);
            so.FindProperty("themeId").stringValue = ThemeCatalog.All[i].Id;
            so.ApplyModifiedPropertiesWithoutUndo();
            SetRef(view, "thumbButton", thumbBtn);
            SetRef(view, "saleGroup", sale);
            SetRef(view, "coinButton", coinBtn);
            SetRef(view, "trialButton", trialBtn);
            SetRef(view, "ownedGroup", owned.gameObject);
            SetRef(view, "useButton", use);
            SetRef(view, "inUseLook", inUse.gameObject);
            owned.gameObject.SetActive(velvet);
            use.gameObject.SetActive(false);
            return view;
        }

        /// <summary>Figma 06 "TRỌN BỘ THEME": 2 ảnh theme · 1.000 coin · 4 booster ×3 · "Lẻ: 118.000₫" · nút 99.000₫ · nhãn Tiết kiệm.</summary>
        private static RectTransform AllThemesCard(RectTransform sec, float y)
        {
            ShopProduct p = ThemeCatalog.AllThemes;
            var card = Card(sec, "Thẻ · TRỌN BỘ THEME", 24, y, 452, 359, featured: true);
            Transform c = card.transform;
            Localize(CardText(c, "Tên", "TRỌN BỘ THEME", 0, 32, 452, 36, 32, Cream, TextAlignmentOptions.Center, _matCard), "shop.all_themes");
            Localize(CardText(c, "Mô tả", "Cả hai theme + coin + đủ 4 booster", 0, 78, 452, 19, 17, Lilac), "shop.all_themes_sub");
            NewImage("Ảnh Thủy Mặc", c, S("Common/Theme/CommonThemeThumb_Ink"), 39, 132, 86, 109);
            NewImage("Khung Thủy Mặc", c, S("Velvet/Shop/ShopThemeCoverFrame"), 36, 129, 92, 116, sliced: true);
            NewImage("Ảnh Neon", c, S("Common/Theme/CommonThemeThumb_Neon"), 92, 119, 86, 109);
            NewImage("Khung Neon", c, S("Velvet/Shop/ShopThemeCoverFrame"), 90, 115, 92, 116, sliced: true);
            CoinRow(c, "Số coin", 251, 135, 112, 34, 34, 30, Gold, Num(p.Reward.Coins), _matCard);
            float[] xs = { 194, 252, 310, 368 };
            for (int b = 0; b < 4; b++)
                ItemSlot(c, "Ô booster " + b, xs[b], 177, 52, BoosterIcon(b), 37, 7, 3, "×" + p.Reward.Booster((BoosterType)b), 15);
            var retail = CardText(c, "Giá lẻ", "Lẻ: " + Vnd(p.FullPriceVnd), 32, 288, 200, 20, 18, new Color32(0xB7, 0x9C, 0xC8, 0xFF), TextAlignmentOptions.MidlineLeft);
            retail.name = "Giá lẻ (giữ số, không dịch)";
            var buy = UiButton(c, "Gold", "Nút giá", 244, 267, 176, 62);
            ButtonLabel(buy, Vnd(p.PriceVnd), 28, _matGold);
            Hook(buy.gameObject, p.Id, details: false);
            CornerTag(c, 350, -30, 112, 75, "Tiết kiệm", 25, "shop.tag_save");
            return card.rectTransform;
        }

        // ------------------------------------------------------------------ 2. Tab Bộ sưu tập (Figma 08)

        private static CollectionPage BuildCollectionPage(RectTransform frame)
        {
            Transform old = frame.Find("Bộ sưu tập");
            int index = old != null ? old.GetSiblingIndex() : frame.childCount;
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var page = Place(NewUI("Bộ sưu tập", frame), 0, 0, 500, 1080);
            page.SetSiblingIndex(index);
            var view = page.gameObject.AddComponent<CollectionPage>();

            // Thanh trên: vùng tiêu đề tràn ngang giống Cửa hàng (bản sửa UI U5, Figma Đợt 30)
            CoinCounter counter = VelvetK2Builder.ScreenHeader(page, "Thanh trên · Bộ sưu tập", "BỘ SƯU TẬP", "nav.collection", out Button plus);

            // "Đã có" nằm bên trái, dưới dải tiêu đề, không chạm ví treo (x 312…488, y 92…148)
            // Bản sửa 02/12 (Docs 87): chữ 18 nằm thẳng trên nền trang bị chìm (nhất là Thủy Mặc nền kem) → đặt trong ô ví sạch
            // CurrencyPillV2 (theo theme qua AppSkin, không vệt mờ) + dấu ✓, chữ 21 trắng có viền / bóng tối.
            NewImage("Nền Đã có", page, S("Velvet/Currency/CurrencyPillV2"), 22, 124, 250, 46, sliced: true); // dải tiêu đề tới y 114 → cách 10
            NewImage("Dấu Đã có", page, S("Velvet/Tutorial/TutorialCheckMark"), 30, 130, 34, 34);
            var owned = CardText(page, "Đã có", "Đã có 1/3 theme", 72, 124, 192, 46, 21, Color.white, TextAlignmentOptions.MidlineLeft);
            owned.enableAutoSizing = true;
            owned.fontSizeMin = 15f;
            owned.fontSizeMax = 21f;
            TextShadow(owned, "Shadow Purple", ShadowPurple);

            var preview = NewImage("Ảnh lớn", page, S("Common/Theme/CommonThemePreview_Velvet"), 100, 185, 300, 540);
            preview.preserveAspect = false;
            NewImage("Khung ảnh lớn", page, S("Velvet/Shop/ShopThemeCoverFrame"), 100, 185, 300, 540, sliced: true);

            float[] xs = { 28, 178, 328 };
            var tiles = new List<Object>();
            for (int i = 0; i < 3; i++)
            {
                var tile = Place(NewUI("Ô theme · " + NameVi[i], page), xs[i], 750, 140, 112);
                var art = NewImage("Ảnh", tile, S("Common/Theme/CommonThemeTile_" + Ids[i]), 0, 0, 140, 112);
                art.preserveAspect = false;
                art.raycastTarget = true;
                var dim = NewImage("Phủ tối", tile, null, 4, 4, 132, 104);
                dim.color = new Color(0f, 0f, 0f, 0.45f);
                NewImage("Khung", tile, S("Velvet/Shop/ShopThemeCoverFrame"), 0, 0, 140, 112, sliced: true);
                var lockIcon = NewImage("Ổ khoá", tile, S("Common/UI/CommonUILock"), 48, 20, 44, 44);
                var coming = CardText(tile, "Sắp ra mắt", "Sắp ra mắt", 0, 64, 140, 18, 14, OwnedText, mat: _matPurple);
                Localize(coming, "theme.coming_tag");
                var name = CardText(tile, "Tên", NameVi[i], 6, 86, 128, 19, 16, Color.white, mat: _matPurple);

                var btn = tile.gameObject.AddComponent<Button>();
                btn.targetGraphic = art;
                btn.transition = Selectable.Transition.None;
                tile.gameObject.AddComponent<SuitMerge.View.Animation.ButtonPress>();
                CenterPivot(tile);

                var t = tile.gameObject.AddComponent<ThemeTile>();
                SetRef(t, "button", btn);
                SetRef(t, "nameText", name);
                SetRef(t, "dim", dim.gameObject);
                SetRef(t, "lockIcon", lockIcon.gameObject);
                SetRef(t, "comingTag", coming.gameObject);
                bool velvet = i == 0;
                dim.gameObject.SetActive(!velvet);
                lockIcon.gameObject.SetActive(!velvet);
                coming.gameObject.SetActive(!velvet);
                tiles.Add(t);
            }

            // "✓ ĐANG DÙNG VELVET NIGHT": dấu ✓ là ảnh (font không có ký tự ✓), cả hàng căn giữa
            var row = Place(NewUI("Đang dùng", page), 50, 889, 400, 29);
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.spacing = 6f;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;
            var check = NewImage("Dấu ✓", row, S("Velvet/Goal/GoalIcon_Check"), 0, 0, 24, 24);
            var le = check.gameObject.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = 24;
            le.minHeight = le.preferredHeight = 24;
            var usingText = NewText("Chữ", row, "ĐANG DÙNG VELVET NIGHT", 0, 0, 10, 29, 18, UsingGreen);
            usingText.fontSharedMaterial = OutlineMat("Shop Dark", new Color32(0x25, 0x12, 0x2B, 0xFF), 0.15f, new Color32(0x25, 0x12, 0x2B, 0xB3));

            SetRef(view, "coinCounter", counter);
            SetRef(view, "coinPlusButton", plus);
            SetRef(view, "ownedText", owned);
            SetRef(view, "preview", preview);
            SetRefs(view, "tiles", tiles);
            SetRef(view, "usingText", usingText);
            _log.AppendLine("  + Tab Bộ sưu tập (Figma 08): Đã có n/3 · ảnh lớn · 3 ô theme (khoá + Sắp ra mắt) · ✓ ĐANG DÙNG");
            return view;
        }

        // ------------------------------------------------------------------ 3. Popup theme (Figma 15 / 16)

        private static ThemeInfoPopup BuildThemePopup(RectTransform canvas)
        {
            var root = Root(canvas, "ThemeInfoPopup (Velvet)");
            var panel = Panel(root, 645f, 547.5f, Mood.Neutral, null, "THỦY MẶC");
            VelvetB4Builder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = VelvetB4Builder.CloseButton(panel, 386, -10);
            var title = panel.Find("Tiêu đề").GetComponent<TextMeshProUGUI>();
            title.enableAutoSizing = true;
            title.fontSizeMin = 20f;
            title.fontSizeMax = 40f; // bản sửa UI 01/12: tiêu đề to hơn

            var preview = NewImage("Ảnh theme", panel, S("Common/Theme/CommonThemePreview_Ink"), 126, 107, 179, 322);
            preview.preserveAspect = false;
            NewImage("Khung ảnh theme", panel, S("Velvet/Shop/ShopThemeCoverFrame"), 120, 106, 191, 324, sliced: true);
            var mark = NewImage("Đã có", panel, S("Velvet/Tutorial/TutorialCheckMark"), 276, 96, 44, 44);
            var body = Wrap(CardText(panel, "Nội dung", "Đã có trong Bộ sưu tập.", 40, 450, 350, 32, 20, TextBody));
            var divider = Divider(panel, 494);
            var action = Btn(panel, ButtonKind.Primary, 53, 529, 324, 64, null, "DÙNG THEME");
            var disabled = Btn(panel, ButtonKind.Secondary, 53, 529, 324, 64, null, "ĐANG DÙNG");
            disabled.interactable = false;
            disabled.GetComponent<Image>().raycastTarget = false;
            var disabledLabel = disabled.GetComponentInChildren<TextMeshProUGUI>();
            disabledLabel.color = GrayText;
            disabledLabel.fontSharedMaterial = _matGray;
            disabled.gameObject.SetActive(false);

            var popup = root.gameObject.AddComponent<ThemeInfoPopup>();
            SetRef(popup, "panel", panel);
            SetRef(popup, "titleText", title);
            SetRef(popup, "preview", preview);
            SetRef(popup, "ownedMark", mark.gameObject);
            SetRef(popup, "bodyText", body);
            SetRef(popup, "divider", divider.rectTransform);
            SetRef(popup, "actionButton", action);
            SetRef(popup, "actionLabel", action.GetComponentInChildren<TextMeshProUGUI>());
            SetRef(popup, "disabledLook", disabled.gameObject);
            SetRef(popup, "disabledLabel", disabledLabel);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + ThemeInfoPopup (Velvet) (Figma 15 / 16: ảnh theme, ✓, 1 nút; dùng cho Sắp ra mắt + ĐÃ HIỂU)");
            return popup;
        }
    }
}

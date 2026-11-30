using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.App;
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
    /// 1. Mục Theme trong Cửa hàng (Figma 06) chèn sau "Không quảng cáo": Velvet ĐANG DÙNG; Thủy Mặc + Neon giữ ảnh / tên / mô tả,
    ///    phần giá + CHƠI THỬ thay bằng nút xám SẮP RA MẮT (thẻ thấp lại 228 như thẻ Velvet); ẩn thẻ TRỌN BỘ THEME.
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

            // Header 64 · 3 thẻ 228 cách nhau 16 (Figma: thẻ đầu y 80); thẻ TRỌN BỘ THEME ẩn tới K3b
            var sec = Section((RectTransform)content, ThemeSectionName, 796);
            sec.SetSiblingIndex(noAds != null ? noAds.GetSiblingIndex() + 1 : 1);
            SectionHeader(sec, "Purple", "shop.sec_theme", "THEME");
            float[] ys = { 80, 324, 568 };
            for (int i = 0; i < 3; i++)
            {
                var card = Card(sec, "Thẻ theme · " + NameVi[i], 24, ys[i], 452, 228, featured: false);
                Transform c = card.transform;
                NewImage("Ảnh theme", c, S("Common/Theme/CommonThemeThumb_" + Ids[i]), 32, 37, 124, 157);
                NewImage("Khung vàng", c, S("Velvet/Shop/ShopThemeCoverFrame"), 28, 32, 132, 166, sliced: true);
                Localize(CardText(c, "Tên", NameVi[i], 174, 32, 250, 34, 30, Cream, TextAlignmentOptions.MidlineLeft, _matCard), NameKeys[i]);
                Localize(CardText(c, "Mô tả", DescVi[i], 174, 74, 250, 18, 16, Lilac, TextAlignmentOptions.MidlineLeft), DescKeys[i]);
                bool velvet = i == 0;
                var btn = UiButton(c, "Secondary", velvet ? "Nút ĐANG DÙNG" : "Nút SẮP RA MẮT", 174, 100, 252, 56, disabled: true);
                ButtonLabel(btn, velvet ? "ĐANG DÙNG" : "SẮP RA MẮT", 24, _matGray, velvet ? "theme.in_use" : "theme.coming").color = GrayText;
                var hint = CardText(c, "Gợi ý", velvet ? "Đổi theme trong Bộ sưu tập" : "Có trong bản cập nhật tới", 174, 164, 250, 18, 16,
                    velvet ? Gold : Lilac, TextAlignmentOptions.MidlineLeft);
                Localize(hint, velvet ? "theme.change_hint" : "theme.coming_hint");
            }
            _log.AppendLine("  + Cửa hàng · mục Theme (Figma 06): Velvet ĐANG DÙNG · Thủy Mặc / Midnight Neon SẮP RA MẮT (ẩn TRỌN BỘ THEME tới K3b)");
            return sec;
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

            // Thanh trên (giống Cửa hàng)
            NewImage("Bảng tiêu đề", page, S("Velvet/Shop/ShopTitlePlaque"), 16, 22, 300, 76);
            var title = NewText("BỘ SƯU TẬP", page, "BỘ SƯU TẬP", 16, 33, 300, 45, 28, Color.white);
            Localize(title, "nav.collection");
            TextShadow(title, "Shop Title", new Color32(0x33, 0x00, 0x0D, 0xB3));
            NewImage("Ví", page, S("Velvet/Currency/CurrencyPill"), 316, 38, 150, 44, sliced: true);
            NewImage("Coin", page, S("Velvet/Currency/CurrencyCoin"), 302, 34, 52, 52);
            var coinText = NewText("Số coin", page, "0", 354, 43, 84, 38, 24, Color.white);
            TextShadow(coinText, "Shadow Purple", ShadowPurple);
            var counter = coinText.gameObject.AddComponent<CoinCounter>();
            Button plus = ImageButton(page, "Nút +", "Velvet/Currency/CurrencyPlus", 436, 40, 40, 40);

            var owned = CardText(page, "Đã có", "Đã có 1/3 theme", 28, 124, 444, 22, 18, OwnedText);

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
            title.fontSizeMax = 32f;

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

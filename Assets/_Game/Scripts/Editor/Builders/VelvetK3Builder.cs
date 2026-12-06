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
        private static readonly Color DescLight = new Color32(0xF1, 0xE4, 0xFA, 0xFF); // Docs 120: mô tả sáng hơn Lilac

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
            var sec = Section((RectTransform)content, ThemeSectionName, 1328); // Docs 120: thẻ bán 300, TRỌN BỘ 372
            sec.SetSiblingIndex(noAds != null ? noAds.GetSiblingIndex() + 1 : 1);
            SectionHeader(sec, "Purple", "shop.sec_theme", "THEME");
            float[] ys = { 80, 324, 640 };
            var cards = new List<Object>();
            for (int i = 0; i < 3; i++) cards.Add(ThemeCard(sec, i, ys[i]));
            RectTransform all = AllThemesCard(sec, 956);
            SetRefs(shopPage, "themeCards", cards);
            SetRef(shopPage, "allThemesCard", all);
            _log.AppendLine("  + Cửa hàng · mục Theme (Figma 06): Velvet · Thủy Mặc 500 coin / 49.000₫ · Midnight Neon 700 coin / 69.000₫ · CHƠI THỬ · TRỌN BỘ 99.000₫");
            return sec;
        }

        /// <summary>1 thẻ theme Figma 06: phần BÁN (chưa có, cao 284) + phần ĐÃ CÓ (cao 228) — ThemeShopCard bật / tắt lúc chạy.</summary>
        private static ThemeShopCard ThemeCard(RectTransform sec, int i, float y)
        {
            bool velvet = i == 0;
            var card = Card(sec, "Thẻ theme · " + NameVi[i], 24, y, 452, velvet ? ThemeShopCard.OwnedHeight : ThemeShopCard.SaleHeight, featured: false);
            Transform c = card.transform;
            // Docs 118: ảnh + khung trong 1 khối — ThemeShopCard căn giữa khối theo chiều cao thẻ (bán 270 / đã có 228)
            var thumbRoot = Place(NewUI("Khối ảnh", c), 28, 31, 132, 166);
            var thumb = NewImage("Ảnh theme", thumbRoot, S("Common/Theme/CommonThemeThumb_" + Ids[i]), 4, 5, 124, 157);
            thumb.raycastTarget = true;
            var thumbBtn = thumb.gameObject.AddComponent<Button>();
            thumbBtn.targetGraphic = thumb;
            thumbBtn.transition = Selectable.Transition.None;
            NewImage("Khung vàng", thumbRoot, S("Velvet/Shop/ShopThemeCoverFrame"), 0, 0, 132, 166, sliced: true);
            Localize(CardText(c, "Tên", NameVi[i], 176, 26, 250, 34, 30, Cream, TextAlignmentOptions.MidlineLeft, _matCard), NameKeys[i]);
            // Docs 120: mô tả sáng hơn + bóng chữ tối (trước mờ nhạt)
            var desc = CardText(c, "Mô tả", DescVi[i], 176, 64, 250, 20, 16, DescLight, TextAlignmentOptions.MidlineLeft);
            TextShadow(desc, "Shadow Purple", ShadowPurple);
            Localize(desc, DescKeys[i]);

            // Đã có: DÙNG THEME (xanh) / ĐANG DÙNG (xám) + gợi ý
            var owned = Place(NewUI("Đã có", c), 0, 0, 452, 228);
            var use = UiButton(owned, "Primary", "Nút DÙNG THEME", 174, 100, 252, 56);
            ButtonLabel(use, "DÙNG THEME", 24, _matGreen, "btn.use_theme");
            var inUse = UiButton(owned, "Secondary", "Nút ĐANG DÙNG", 174, 100, 252, 56, disabled: true);
            ButtonLabel(inUse, "ĐANG DÙNG", 24, _matGray, "theme.in_use").color = GrayText;
            Localize(CardText(owned, "Gợi ý", "Đổi theme trong Bộ sưu tập", 174, 164, 250, 18, 16, Gold, TextAlignmentOptions.MidlineLeft), "theme.change_hint");

            GameObject sale = null;
            Button coinBtn = null;
            if (!velvet)
            {
                ThemeInfo info = ThemeCatalog.All[i];
                var g = Place(NewUI("Bán", c), 0, 0, 452, ThemeShopCard.SaleHeight);
                sale = g.gameObject;
                // Docs 118 (bạn chốt "2 nút to chứa cả nội dung"): mỗi gói = 1 nút rộng ghi luôn nội dung bên trái, giá bên phải.
                // Bỏ CHƠI THỬ (bạn yêu cầu).
                coinBtn = UiButton(g, "Gold", "Nút coin", 176, 94, 252, 56); // Docs 120: thẻ bán 300 → 2 nút nằm gọn trong viền (lòng tới y 273)
                Localize(CardText(coinBtn.transform, "Nội dung", "Chỉ theme", 16, 0, 130, 52, 20, Color.white, TextAlignmentOptions.MidlineLeft, _matGold),
                    "shop.theme_only");
                CoinRow(coinBtn.transform, "Giá", 136, 2, 104, 46, 30, 26, Color.white, Num(info.CoinPrice), _matGold);

                ShopReward r = info.Bundle.Reward;
                var bundle = UiButton(g, "Gold", "Nút gói", 176, 160, 252, 90);
                Localize(CardText(bundle.transform, "Nội dung", "Theme +", 14, 8, 120, 22, 17, Color.white, TextAlignmentOptions.MidlineLeft, _matGold),
                    "shop.theme_gift");
                ItemSlot(bundle.transform, "Ô coin", 14, 32, 46, S("Common/Shop/CommonShopCoinBalance"), 33, 6, 3, Num(r.Coins), 13);
                float sx = 64;
                for (int b = 0; b < 4; b++)
                    if (r.Booster((BoosterType)b) > 0)
                    {
                        ItemSlot(bundle.transform, "Ô booster", sx, 32, 46, BoosterIcon(b), 33, 6, 3, "×" + r.Booster((BoosterType)b), 13);
                        sx += 50;
                    }
                // Docs 120: chữ tự co PHẢI có cỡ min / max — trước để mặc định 0 nên giá ₫ có cỡ 0 (mất giá)
                var bundlePrice = CardText(bundle.transform, "Giá", Vnd(info.Bundle.PriceVnd), sx + 2, 6, 240 - sx - 2, 76, 24, Color.white, TextAlignmentOptions.MidlineRight, _matGold);
                VelvetK2Builder.AutoSize(bundlePrice, 16f, 26f);
                Hook(bundle.gameObject, info.Bundle.Id, details: false);
            }

            var view = card.gameObject.AddComponent<ThemeShopCard>();
            var so = new SerializedObject(view);
            so.FindProperty("themeId").stringValue = ThemeCatalog.All[i].Id;
            so.ApplyModifiedPropertiesWithoutUndo();
            SetRef(view, "thumbButton", thumbBtn);
            SetRef(view, "saleGroup", sale);
            SetRef(view, "coinButton", coinBtn);
            SetRef(view, "trialButton", null); // Docs 118: bỏ CHƠI THỬ
            SetRef(view, "thumbRoot", thumbRoot);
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
            var card = Card(sec, "Thẻ · TRỌN BỘ THEME", 24, y, 452, AllThemesHeight, featured: true);
            Transform c = card.transform;
            // Docs 120: tiêu đề + mô tả căn trái để nhãn TIẾT KIỆM to (ôm góc phải) không đè chữ; mô tả sáng + bóng chữ
            var title = CardText(c, "Tên", "TRỌN BỘ THEME", 32, 28, 250, 38, 32, Cream, TextAlignmentOptions.MidlineLeft, _matCard);
            VelvetK2Builder.AutoSize(title, 22f, 32f);
            Localize(title, "shop.all_themes");
            var desc = CardText(c, "Mô tả", "Cả hai theme + coin + đủ 4 booster", 32, 72, 390, 20, 17, DescLight, TextAlignmentOptions.MidlineLeft);
            TextShadow(desc, "Shadow Purple", ShadowPurple);
            Localize(desc, "shop.all_themes_sub");
            // Docs 120: tia sáng xoay TẠI TÂM cụm 2 ảnh theme, nằm trong ô cắt bằng lòng thẻ (trước xoay quanh góc → quét cả màn hình)
            RectTransform rays = VelvetK2Builder.MaskedRays(c, 452, AllThemesHeight, 117, 187, 220);
            NewImage("Ảnh Thủy Mặc", c, S("Common/Theme/CommonThemeThumb_Ink"), 30, 128, 104, 132);
            NewImage("Khung Thủy Mặc", c, S("Velvet/Shop/ShopThemeCoverFrame"), 26, 124, 112, 140, sliced: true);
            NewImage("Ảnh Neon", c, S("Common/Theme/CommonThemeThumb_Neon"), 100, 110, 104, 132);
            NewImage("Khung Neon", c, S("Velvet/Shop/ShopThemeCoverFrame"), 96, 106, 112, 140, sliced: true);
            // Docs 120: khay thu vào trong viền (x 222…412, ánh vàng tới 418 < viền trong 425)
            Image glow = VelvetK2Builder.TrayGlow(c, 222, 104, 190, 142);
            NewImage("Khay quà", c, S("Velvet/Shop/ShopItemTray"), 222, 104, 190, 142, sliced: true);
            // Docs 120 (bạn chốt "hàng coin to trên cùng"): ô ví tối viền vàng + icon 46 + "1.000" cỡ 36 vàng
            var coinPill = NewImage("Ô coin", c, S("Velvet/Currency/CurrencyPillV2"), 232, 114, 170, 54, sliced: true);
            coinPill.pixelsPerUnitMultiplier = 2f;
            coinPill.raycastTarget = false;
            CoinRow(c, "Số coin", 232, 114, 170, 54, 46, 36, Gold, Num(p.Reward.Coins), _matCard);
            float[] xs = { 226, 272, 318, 364 };
            for (int b = 0; b < 4; b++)
                ItemSlot(c, "Ô booster " + b, xs[b], 182, 44, BoosterIcon(b), 31, 6, 3, "×" + p.Reward.Booster((BoosterType)b), 13);
            // Docs 118 (bạn chốt): giá lẻ gạch NẰM TRONG nút như popup ƯU ĐÃI — 118.000₫ nhỏ gạch đỏ trên, 99.000₫ to dưới
            var buy = UiButton(c, "Gold", "Nút giá", 96, 270, 260, 70);
            TextMeshProUGUI price = ButtonLabel(buy, Vnd(p.PriceVnd), 30, _matGold);
            VelvetK2Builder.PriceStack(buy, price, Vnd(p.FullPriceVnd), Vnd(p.PriceVnd)).name = "Giá lẻ (giữ số, không dịch)";
            Hook(buy.gameObject, p.Id, details: false);
            Image shine = VelvetK2Builder.Shine(buy);
            RectTransform tag = SaveTag(c, p);
            VelvetK2Builder.Highlight(c.gameObject, rays, new[] { tag }, buy, shine, glow);
            return card.rectTransform;
        }

        /// <summary>Docs 120: thẻ TRỌN BỘ cao 372 (trước 359) — nút giá nằm gọn trong lòng thẻ (tới y 345).</summary>
        internal const float AllThemesHeight = 372f;

        /// <summary>
        /// Docs 120 (bạn chốt "to vừa 190×126"): nhãn "TIẾT KIỆM 16%" ôm góc trên phải, KHÔNG vượt mép phải thẻ
        /// (hình nổ x 34–350 / 384, y 30–224 / 256 của ảnh). "TIẾT KIỆM" tối đa 22, "16%" tối đa 36 vàng; % tính từ giá.
        /// </summary>
        private static RectTransform SaveTag(Transform card, ShopProduct p)
        {
            const float w = 190f, h = 126f;
            var tag = NewImage("Nhãn TIẾT KIỆM", card, S("Common/Shop/CommonShopCornerTag"), VelvetK2Builder.TagX(452f, w), VelvetK2Builder.TagY(h, 26f), w, h);
            tag.raycastTarget = false;
            CenterPivot(tag.rectTransform); // nhịp đập quanh tâm
            tag.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -6f);
            int pct = Mathf.RoundToInt(100f * (1f - (float)p.PriceVnd / p.FullPriceVnd));
            var top = CardText(tag.transform, "Chữ", "TIẾT KIỆM", w * 0.2f, h * 0.26f, w * 0.6f, h * 0.24f, 22, Color.white, TextAlignmentOptions.Center, _matCard);
            VelvetK2Builder.AutoSize(top, 12f, 22f);
            Localize(top, "shop.tag_save");
            var num = CardText(tag.transform, "Phần trăm (giữ số)", pct + "%", w * 0.2f, h * 0.47f, w * 0.6f, h * 0.31f, 36, Gold, TextAlignmentOptions.Center, _matCard);
            VelvetK2Builder.AutoSize(num, 16f, 36f);
            return tag.rectTransform;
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

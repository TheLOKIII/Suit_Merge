using System;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Boosters;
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
    /// Bước D2 (30/11): thanh booster dùng thật trên scene Game (Figma 46) thay thanh 4 ô khoá của B1, bong bóng nhắc nhỏ,
    /// 3 popup Figma 26 HẾT LƯỢT · 27 CHƯA DÙNG ĐƯỢC · 29 CHƯA ĐỦ COIN, BoosterController nối vào GameBootstrap.
    /// Chạy SAU B1 / K1 (cần "Velvet · Giao diện"); "Dựng lại tất cả" đã gồm bước này. Chạy lại = dựng lại.
    /// </summary>
    public static class BoosterBarBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string VelvetRoot = "Velvet · Giao diện";
        private const string OldBar = "Thanh booster (khoá)";
        private const string BarName = "Thanh booster";
        private const string BubbleName = "Bong bóng booster";
        private const string ShadowMatPath = "Assets/_Game/Fonts/Velvet/Baloo2 Velvet Shadow.mat"; // B1 tạo

        private static readonly string[] Icons = { "Undo", "Swap", "Hammer", "Joker" };
        private static readonly Color BadgeText = new Color32(0xFF, 0xF4, 0xD6, 0xFF);   // Figma số trên huy hiệu
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);
        private static readonly Color TextCream = new Color32(0xFF, 0xF3, 0xE0, 0xFF);
        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);
        private static readonly Color TextGreen = new Color32(0x7C, 0xF0, 0xA0, 0xFF);
        private static readonly Color TextBubble = new Color32(0x3A, 0x1A, 0x48, 0xFF);
        private static readonly Rect Banner = new Rect(7, -14, 392, 97);
        private static readonly Rect TitleRect = new Rect(55, -4, 296, 51);

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Dựng scene/Thanh booster (Game)", priority = 22)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet D2", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet D2] Thanh booster:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");
                Transform frame = canvas.transform.Find("DesignFrame");
                Transform velvet = frame != null ? frame.Find(VelvetRoot) : null;
                if (velvet == null) throw new Exception("Không thấy \"" + VelvetRoot + "\" — chạy B1 (hoặc Dựng lại tất cả) trước.");
                ShopBuilder.Materials(); // chữ vàng của nút mua

                BoosterBarView bar = BuildBar(velvet, (RectTransform)frame);
                var popupCanvas = (RectTransform)canvas.transform;
                BoosterOutPopup outPopup = BuildOutPopup(popupCanvas);
                BoosterDeniedPopup deniedPopup = BuildDeniedPopup(popupCanvas);
                BoosterNoCoinPopup noCoinPopup = BuildNoCoinPopup(popupCanvas);

                var controller = bootstrap.GetComponent<BoosterController>();
                if (controller == null) controller = bootstrap.gameObject.AddComponent<BoosterController>();
                SetRef(controller, "game", bootstrap);
                SetRef(controller, "bar", bar);
                SetRef(controller, "outPopup", outPopup);
                SetRef(controller, "deniedPopup", deniedPopup);
                SetRef(controller, "noCoinPopup", noCoinPopup);
                SetRef(bootstrap, "boosters", controller);
                _log.AppendLine("  · BoosterController trên " + bootstrap.name + " — nối GameBootstrap.boosters");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet D2", "Đã dựng thanh booster + popup 26 / 27 / 29.\nThử nhanh: Play → menu Suit Merge › Booster (thử). Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet D2", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ thanh (Figma 46)

        private static BoosterBarView BuildBar(Transform velvet, RectTransform frame)
        {
            foreach (string name in new[] { OldBar, BarName })
            {
                Transform old = velvet.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            Transform oldBubble = frame.Find(BubbleName);
            if (oldBubble != null) Object.DestroyImmediate(oldBubble.gameObject);

            var bar = Place(NewUI(BarName, velvet), 0, 0, 500, 1080);
            var shadow = AssetDatabase.LoadAssetAtPath<Material>(ShadowMatPath);
            var tiles = new Object[4];
            for (int i = 0; i < 4; i++)
            {
                float x = 31 + 112 * i;
                var tile = NewImage("Ô " + Icons[i], bar, S("Velvet/Game/GameBoosterTile_Normal"), x, 874, 102, 102);
                tile.raycastTarget = true;
                NewImage("Icon", tile.transform, S("Velvet/Booster/BoosterIcon_" + Icons[i]), 19, 17, 64, 64);
                var badge = NewImage("Số lượng", tile.transform, S("Velvet/Game/GameBadgeCount"), 75, 2, 28, 28);
                var count = NewText("Số", badge.transform, "0", 2, 3, 24, 26, 16, BadgeText);
                count.fontStyle = FontStyles.Bold;
                var lockBadge = NewImage("Khoá", tile.transform, S("Velvet/Game/GameBadgeLock"), 75, 2, 28, 28);
                // Tên "Mở ở …" để bộ dựng K3b (nếu chạy lại) nhận ra chữ nằm trên nền
                int unlock = ShopCatalog.BoosterUnlockLevel((BoosterType)i);
                var level = NewText("Mở ở L" + unlock, tile.transform, "L" + unlock, 0, 70, 102, 30, 20, Color.white);
                if (shadow != null) level.fontSharedMaterial = shadow;

                var view = tile.gameObject.AddComponent<BoosterTileView>();
                SetRef(view, "tile", tile);
                SetRef(view, "icon", tile.transform.Find("Icon").GetComponent<Image>());
                SetRef(view, "countBadge", badge.gameObject);
                SetRef(view, "countBadgeImage", badge);
                SetRef(view, "countText", count);
                SetRef(view, "lockBadge", lockBadge.gameObject);
                SetRef(view, "lockBadgeImage", lockBadge);
                SetRef(view, "levelText", level);
                SetRef(view, "normalSprite", S("Velvet/Game/GameBoosterTile_Normal"));
                SetRef(view, "pressedSprite", S("Velvet/Game/GameBoosterTile_Pressed"));
                SetRef(view, "selectedSprite", S("Velvet/Game/GameBoosterTile_Selected"));
                SetRef(view, "disabledSprite", S("Velvet/Game/GameBoosterTile_Disabled"));
                tiles[i] = view;
            }

            // Bong bóng nhắc: con cuối của DesignFrame (nằm trên khay tay / KẾ TIẾP), đuôi chỉ xuống ô booster
            var bubble = NewImage(BubbleName, frame, S("Velvet/UI/UITutorialBubble_Down"), 115, 770, 270, 105);
            bubble.preserveAspect = false;
            var bubbleText = Wrap(NewText("Chữ", bubble.transform, "Mở ở Màn 12", 16, 12, 238, 56, 17, TextBubble));
            bubbleText.lineSpacing = -14f;
            var group = bubble.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            bubble.gameObject.SetActive(false);

            var barView = bar.gameObject.AddComponent<BoosterBarView>();
            SetRefs(barView, "tiles", tiles);
            SetRef(barView, "bubble", bubble.rectTransform);
            SetRef(barView, "bubbleText", bubbleText);
            SetRef(barView, "bubbleGroup", group);
            _log.AppendLine("  + " + BarName + " (Figma 46: 4 ô 102 ở y 874, huy hiệu số / ổ khoá 28, nhãn L4…L23) — xoá \"" + OldBar + "\" của B1");
            _log.AppendLine("  + " + BubbleName + " (bong bóng Velvet 270×105, tự tắt sau 1,6 giây)");
            return barView;
        }

        // ------------------------------------------------------------------ popup chung

        private static RectTransform PopupPanel(RectTransform canvas, string name, float height, float top, string titleKey, string titleVi)
        {
            var root = Root(canvas, name);
            var panel = Panel(root, height, top + height / 2f, Mood.Neutral, titleKey, titleVi);
            SettingsPopupBuilder.Widen(panel, 430f, Banner, TitleRect);
            return panel;
        }

        private static Image HeroImage(RectTransform panel, Sprite sprite, float x, float y, float size)
        {
            var hero = NewImage("Hình minh hoạ", panel, sprite, x, y, size, size);
            hero.transform.SetAsFirstSibling();
            return hero;
        }

        private static TextMeshProUGUI Line(Transform panel, string name, string vi, float x, float y, float w, float h, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = NewText(name, panel, vi, x, y, w, h, size, color);
            t.alignment = align;
            return t;
        }

        private static Object[] BoosterIcons() =>
            Enumerable.Range(0, 4).Select(i => (Object)S("Velvet/Booster/BoosterIcon_" + Icons[i])).ToArray();

        // ------------------------------------------------------------------ 26 HẾT HOÀN TÁC

        private static BoosterOutPopup BuildOutPopup(RectTransform canvas)
        {
            const string name = "BoosterOutPopup (Velvet)";
            var panel = PopupPanel(canvas, name, 452f, 335f, null, "HẾT HOÀN TÁC");
            var title = ShopBuilder.AutoTitle(panel);
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            // Figma: icon booster 150 ở (175, 210) của khung 500 → (140, −125) trong khung popup
            var hero = HeroImage(panel, S("Velvet/Booster/BoosterIcon_Undo"), 140, -125, 150);

            var body = Line(panel, "Dòng hết lượt", "Bạn đã hết lượt Hoàn tác", 31, 92, 368, 27, 17, TextLilac);
            Inset(panel, 31, 128, 368, 132);
            NewImage("Ô icon", panel, S("Velvet/Shop/ShopItemSlot"), 47, 146, 96, 96);
            var slotIcon = NewImage("Icon booster", panel, S("Velvet/Booster/BoosterIcon_Undo"), 59, 158, 72, 72);
            var nameText = Line(panel, "Tên", "HOÀN TÁC", 159, 150, 220, 38, 24, Color.white, TextAlignmentOptions.MidlineLeft);
            var desc = Line(panel, "Mô tả", "Rút lại nước vừa đặt, lá quay về tay.", 159, 184, 226, 54, 17, TextCream, TextAlignmentOptions.TopLeft);
            desc.textWrappingMode = TextWrappingModes.Normal;
            desc.lineSpacing = -8f;
            Divider(panel, 276);
            (Button buy, TextMeshProUGUI buyLabel) = ShopBuilder.BuyButton(panel, 53, 312, 324, 64);
            buyLabel.text = "60  ·  MUA 1 LƯỢT";
            NewImage("Icon coin", buy.transform, S("Common/Shop/CommonShopCoinBalance"), 13, 9, 44, 44);
            var have = Line(panel, "Đang có", "Bạn đang có 640 coin", 31, 384, 368, 26, 16, TextLilac);

            var popup = panel.parent.gameObject.AddComponent<BoosterOutPopup>();
            SetRef(popup, "hero", hero);
            SetRef(popup, "slotIcon", slotIcon);
            SetRefs(popup, "icons", BoosterIcons());
            SetRef(popup, "titleText", title);
            SetRef(popup, "bodyText", body);
            SetRef(popup, "nameText", nameText);
            SetRef(popup, "descText", desc);
            SetRef(popup, "buyLabel", buyLabel);
            SetRef(popup, "haveText", have);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "closeButton", close);
            popup.gameObject.SetActive(false);
            _log.AppendLine("  + " + name + " (Figma 26: khung 430×452 đỉnh y 335, ô booster + mô tả, nút vàng \"60 · MUA 1 LƯỢT\", ✕)");
            return popup;
        }

        // ------------------------------------------------------------------ 27 CHƯA DÙNG ĐƯỢC

        private static BoosterDeniedPopup BuildDeniedPopup(RectTransform canvas)
        {
            const string name = "BoosterDeniedPopup (Velvet)";
            var panel = PopupPanel(canvas, name, 572f, 353f, "booster.denied_title", "CHƯA DÙNG ĐƯỢC");
            ShopBuilder.AutoTitle(panel);
            var hero = HeroImage(panel, S("Velvet/Booster/BoosterIcon_Joker"), 140, -125, 150);

            var reason = Line(panel, "Lý do", "Joker chỉ biến được lá đơn", 31, 92, 368, 32, 20, TextGold);
            Inset(panel, 31, 132, 368, 170);
            NewImage("Ô icon", panel, S("Velvet/Shop/ShopItemSlot"), 167, 146, 96, 96);
            var slotIcon = NewImage("Icon booster", panel, S("Velvet/Booster/BoosterIcon_Joker"), 179, 158, 72, 72);
            NewImage("Dấu chéo", panel, S("Velvet/Tutorial/TutorialCrossMark"), 245, 138, 44, 44);
            var nameText = Line(panel, "Tên", "JOKER", 31, 254, 368, 27, 17, TextCream);
            var body = Wrap(Line(panel, "Giải thích", "Lá trên tay đang là khối đôi. Đặt khối đôi xuống, Joker sẽ dùng được ở lá đơn tiếp theo.",
                31, 316, 368, 54, 17, TextCream));
            var note = Line(panel, "Chưa trừ lượt", "Chưa trừ lượt Joker", 31, 384, 368, 27, 17, TextGreen);
            Divider(panel, 420);
            var ok = Btn(panel, ButtonKind.Primary, 53, 456, 324, 64, "btn.got_it", "ĐÃ HIỂU");

            var popup = panel.parent.gameObject.AddComponent<BoosterDeniedPopup>();
            SetRef(popup, "hero", hero);
            SetRef(popup, "slotIcon", slotIcon);
            SetRefs(popup, "icons", BoosterIcons());
            SetRef(popup, "reasonText", reason);
            SetRef(popup, "nameText", nameText);
            SetRef(popup, "bodyText", body);
            SetRef(popup, "noteText", note);
            SetRef(popup, "okButton", ok);
            popup.gameObject.SetActive(false);
            _log.AppendLine("  + " + name + " (Figma 27: khung 430×572 đỉnh y 353, lý do vàng, ô booster gạch chéo, \"Chưa trừ lượt …\", ĐÃ HIỂU)");
            return popup;
        }

        // ------------------------------------------------------------------ 29 CHƯA ĐỦ COIN

        private static BoosterNoCoinPopup BuildNoCoinPopup(RectTransform canvas)
        {
            const string name = "BoosterNoCoinPopup (Velvet)";
            var panel = PopupPanel(canvas, name, 492f, 311f, "booster.nocoin_title", "CHƯA ĐỦ COIN");
            ShopBuilder.AutoTitle(panel);
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            // Figma: túi coin 200 ở (150, 151) của khung 500 → (115, −160)
            HeroImage(panel, S("Velvet/Hero/HeroCoinShort"), 115, -160, 200);

            var body = Line(panel, "Câu thiếu", "Mua Búa cần 120 coin. Bạn còn thiếu", 31, 92, 368, 29, 18, TextCream);
            NewImage("Coin", panel, S("Common/Shop/CommonShopCoinBalance"), 148, 128, 60, 60);
            var shortText = Line(panel, "Số thiếu", "40", 212, 118, 120, 87, 54, TextGold, TextAlignmentOptions.MidlineLeft);
            shortText.fontStyle = FontStyles.Bold;
            Inset(panel, 31, 206, 368, 118);
            var have = Line(panel, "Bạn có", "Bạn có 80", 55, 222, 160, 27, 17, TextCream, TextAlignmentOptions.MidlineLeft);
            var need = Line(panel, "Cần", "Cần 120", 230, 222, 110, 27, 17, TextCream, TextAlignmentOptions.MidlineRight);
            var needIcon = NewImage("Icon booster", panel, S("Velvet/Booster/BoosterIcon_Hammer"), 344, 220, 30, 30);
            NewImage("Thanh nền", panel, S("Velvet/Loading/LoadingTrack"), 55, 264, 320, 30, sliced: true);
            var fill = NewImage("Thanh đầy", panel, S("Velvet/Loading/LoadingFill"), 55, 264, 213, 30, sliced: true);
            Divider(panel, 340);
            (Button buy, TextMeshProUGUI buyLabel) = ShopBuilder.BuyButton(panel, 53, 376, 324, 64);
            buyLabel.text = "MUA COIN";
            Localize(buyLabel, "btn.buy_coins");
            NewImage("Icon coin", buy.transform, S("Common/Shop/CommonShopCoinBalance"), 13, 9, 44, 44);

            var popup = panel.parent.gameObject.AddComponent<BoosterNoCoinPopup>();
            SetRef(popup, "needIcon", needIcon);
            SetRefs(popup, "icons", BoosterIcons());
            SetRef(popup, "bodyText", body);
            SetRef(popup, "shortText", shortText);
            SetRef(popup, "haveText", have);
            SetRef(popup, "needText", need);
            SetRef(popup, "fill", fill.rectTransform);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "closeButton", close);
            popup.gameObject.SetActive(false);
            _log.AppendLine("  + " + name + " (Figma 29: khung 430×492 đỉnh y 311, số thiếu 54 vàng, Bạn có / Cần + thanh, nút MUA COIN, ✕)");
            return popup;
        }
    }
}

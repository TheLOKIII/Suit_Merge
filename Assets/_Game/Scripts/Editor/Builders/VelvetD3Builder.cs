using System;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Boosters;
using SuitMerge.View.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.VelvetPopupKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước D3 (30/11): popup MỞ KHÓA booster (Figma 28) + popup hướng dẫn booster (Figma 37 Hoàn tác · 38 Đổi lá) trên
    /// scene Game; lá minh hoạ vẽ bằng prefab lá thật lúc chạy (BoosterCardSlot). Nối vào BoosterController.
    /// Chạy SAU D2; "Dựng lại tất cả" đã gồm bước này. Chạy lại = dựng lại.
    /// </summary>
    public static class VelvetD3Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";

        private static readonly string[] Icons = { "Undo", "Swap", "Hammer", "Joker" };
        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);
        private static readonly Color TextCream = new Color32(0xFF, 0xF3, 0xE0, 0xFF);

        private static StringBuilder _log;
        private static UiTheme _theme;

        [MenuItem("Suit Merge/Velvet/D3 · Mở khoá + hướng dẫn booster (scene Game)", priority = 47)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet D3", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet D3] Mở khoá + hướng dẫn booster:\n");
            try
            {
                var controller = Object.FindAnyObjectByType<BoosterController>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (controller == null || canvas == null) throw new Exception("Không thấy BoosterController / Canvas — chạy D2 trước.");
                _theme = Load<UiTheme>(UiThemePath);
                if (_theme == null) throw new Exception("Không thấy " + UiThemePath);

                var rt = (RectTransform)canvas.transform;
                BoosterUnlockPopup unlock = BuildUnlock(rt);
                BoosterGuidePopup guide = BuildGuide(rt);
                SetRef(controller, "unlockPopup", unlock);
                SetRef(controller, "guidePopup", guide);
                _log.AppendLine("  · Nối BoosterController.unlockPopup / guidePopup");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet D3", "Đã dựng popup MỞ KHÓA booster (28) + hướng dẫn (37 / 38).\nThử: menu Suit Merge › Booster (thử) › Xoá cờ mở khoá / hướng dẫn, rồi vào L4 / L12.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet D3", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ dùng chung

        private static TextMeshProUGUI Line(Transform parent, string name, string vi, float x, float y, float w, float h, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, string key = null)
        {
            var t = NewText(name, parent, vi, x, y, w, h, size, color);
            t.alignment = align;
            Localize(t, key);
            return t;
        }

        /// <summary>Ô lá minh hoạ (lá thật vẽ lúc chạy).</summary>
        private static void CardSlot(Transform parent, string card, float x, float y, float size)
        {
            var slot = Place(NewUI("Lá " + card, parent), x, y, size, size);
            var view = slot.gameObject.AddComponent<BoosterCardSlot>();
            SetRef(view, "theme", _theme);
            var so = new SerializedObject(view);
            so.FindProperty("card").stringValue = card;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform Group(Transform parent, string name)
        {
            var g = NewUI(name, parent);
            g.anchorMin = Vector2.zero;
            g.anchorMax = Vector2.one;
            g.offsetMin = g.offsetMax = Vector2.zero;
            return g;
        }

        private static Object[] BoosterIcons() =>
            Enumerable.Range(0, 4).Select(i => (Object)S("Velvet/Booster/BoosterIcon_" + Icons[i])).ToArray();

        // ------------------------------------------------------------------ 28 MỞ KHÓA

        private static BoosterUnlockPopup BuildUnlock(RectTransform canvas)
        {
            const string name = "BoosterUnlockPopup (Velvet)";
            var root = Root(canvas, name);
            var panel = Panel(root, 604f, 373f + 302f, Mood.Neutral, null, "MỞ KHÓA ĐỔI LÁ");
            var title = VelvetK2Builder.AutoTitle(panel);
            Hero(panel, "Velvet/Hero/HeroUnlock"); // Docs 106: bỏ ✕ — popup giới thiệu chỉ còn 1 nút ĐÃ HIỂU

            // Docs 104 (04/12): bỏ dòng "Màn xx · Booster mới" → khối minh hoạ dời lên 34; nội dung vào khung nổi bật bên dưới
            var art = ArtBlock(panel);
            Inset(art, 31, 130, 368, 164);
            var illus = new GameObject[4];
            illus[0] = UnlockIllustration(art, "Minh hoạ Hoàn tác", "7H", "booster.lbl.placed", "Vừa đặt", 0, "7H", "booster.lbl.back", "Về tay");
            illus[1] = UnlockIllustration(art, "Minh hoạ Đổi lá", "8C", "booster.lbl.hand", "Trên tay", 1, "7D", "booster.lbl.next", "Kế tiếp");
            (TextMeshProUGUI desc, TextMeshProUGUI note) = ContentBox(panel, 31, 268, 368, 106,
                "Đổi lá trên tay với lá Kế tiếp", "Không tốn lượt đi · Bom không đếm lùi.");
            Line(panel, "Quà mở khóa", "Quà mở khóa:", 70, 392, 180, 29, 18, TextCream, TextAlignmentOptions.MidlineRight, "booster.gift");
            NewImage("Ô quà", panel, S("Velvet/Shop/ShopItemSlot"), 258, 380, 56, 56);
            var giftIcon = NewImage("Icon quà", panel, S("Velvet/Booster/BoosterIcon_Swap"), 266, 388, 40, 40);
            var giftText = Line(panel, "Số quà", "×1", 290, 414, 40, 29, 16, Color.white, TextAlignmentOptions.MidlineLeft);
            giftText.fontStyle = FontStyles.Bold;
            Divider(panel, 452);
            var tryBtn = Btn(panel, ButtonKind.Primary, 53, 488, 324, 64, "btn.got_it", "ĐÃ HIỂU"); // Docs 106: cả 4 booster

            var popup = root.gameObject.AddComponent<BoosterUnlockPopup>();
            SetRef(popup, "titleText", title);
            SetRef(popup, "subText", null);
            SetRef(popup, "descText", desc);
            SetRef(popup, "noteText", note);
            SetRef(popup, "tryLabel", tryBtn.GetComponentInChildren<TextMeshProUGUI>(true));
            SetRef(popup, "giftIcon", giftIcon);
            SetRef(popup, "giftText", giftText);
            SetRefs(popup, "icons", BoosterIcons());
            SetArray(popup, "illustrations", illus);
            SetRef(popup, "tryButton", tryBtn);
            SetRef(popup, "closeButton", null);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + " + name + " (Figma 28: khung 430×604 đỉnh y 373, ổ khoá, lá thật + icon booster, quà ×N; Docs 106: chỉ nút ĐÃ HIỂU)");
            return popup;
        }

        /// <summary>Docs 104: khoảng dòng "Màn xx" vừa bỏ — khối minh hoạ (và minh hoạ Búa / Joker của D4) dời lên chừng này.</summary>
        public const float ArtLift = 34f;
        public const string ArtBlockName = "Khối minh hoạ";

        /// <summary>Docs 104: nhóm phủ cả khung, dời lên <see cref="ArtLift"/> — chứa ô minh hoạ + các hình minh hoạ booster.</summary>
        private static RectTransform ArtBlock(RectTransform panel)
        {
            var g = Group(panel, ArtBlockName);
            g.anchoredPosition = new Vector2(0f, ArtLift);
            return g;
        }

        /// <summary>
        /// Docs 104 (04/12): khung nội dung nổi bật — dòng chính chữ đậm vàng có viền / bóng, dòng phụ kem tự xuống dòng.
        /// Từ khoá trong chuỗi bọc *…* được tô màu dòng chính lúc chạy (<see cref="SuitMerge.View.Localization.TextAccent"/>).
        /// Docs 106: dòng chính xuống tối đa 2 dòng (tự co 16–24, không tràn khung); dòng phụ (tự co 13–19) nằm ngay dưới phần chữ
        /// dòng chính thật sự chiếm (<see cref="ContentBoxLayout"/>).
        /// </summary>
        public static (TextMeshProUGUI head, TextMeshProUGUI body) ContentBox(RectTransform panel, float x, float y, float w, float h,
            string headVi, string bodyVi)
        {
            var box = Inset(panel, x, y, w, h);
            var head = Wrap(Line(panel, "Mô tả", headVi, x + 10, y + 6, w - 20, HeadMaxHeight, 24, TextGold));
            head.alignment = TextAlignmentOptions.Top;
            head.lineSpacing = -14f;
            head.fontStyle = FontStyles.Bold;
            head.enableAutoSizing = true;
            head.fontSizeMin = 16f;
            head.fontSizeMax = 24f;
            TextShadow(head, "Popup Headline", TitleShadowNeutral);
            var body = Wrap(Line(panel, "Ghi chú", bodyVi, x + 12, y + 40, w - 24, h - 46, 19, TextCream));
            body.alignment = TextAlignmentOptions.Top;
            body.enableAutoSizing = true;
            body.fontSizeMin = 13f;
            body.fontSizeMax = 19f;
            var layout = box.gameObject.AddComponent<ContentBoxLayout>();
            SetRef(layout, "head", head);
            SetRef(layout, "body", body);
            return (head, body);
        }

        /// <summary>Docs 106: ô dòng chính cao đủ 2 dòng chữ 24.</summary>
        public const float HeadMaxHeight = 54f;

        /// <summary>Figma 28: lá 84 trái (71, 146) + chú thích · icon booster 64 giữa (183, 158) · lá 84 phải (275, 146) + chú thích.</summary>
        private static GameObject UnlockIllustration(RectTransform panel, string name, string left, string leftKey, string leftVi,
            int icon, string right, string rightKey, string rightVi)
        {
            var g = Group(panel, name);
            CardSlot(g, left, 71, 146, 84);
            Line(g, "Chú thích trái", leftVi, 53, 240, 120, 26, 16, TextCream, key: leftKey);
            NewImage("Icon booster", g, S("Velvet/Booster/BoosterIcon_" + Icons[icon]), 183, 158, 64, 64);
            CardSlot(g, right, 275, 146, 84);
            Line(g, "Chú thích phải", rightVi, 257, 240, 120, 26, 16, TextCream, key: rightKey);
            g.gameObject.SetActive(false);
            return g.gameObject;
        }

        // ------------------------------------------------------------------ 37 / 38 HƯỚNG DẪN

        private static BoosterGuidePopup BuildGuide(RectTransform canvas)
        {
            const string name = "BoosterGuidePopup (Velvet)";
            const float height = 490f; // Docs 106: bỏ dòng "Mở ở màn N" (34) — nội dung vào khung nổi bật như popup MỞ KHÓA
            var root = Root(canvas, name);
            var panel = Panel(root, height, 274f + height / 2f, Mood.Neutral, null, "HOÀN TÁC");
            var title = VelvetK2Builder.AutoTitle(panel);

            var art = ArtBlock(panel); // minh hoạ Hoàn tác / Đổi (D4 thêm Búa / Joker vào cùng khối) dời lên 34
            NewImage("Vùng minh hoạ", art, S("Velvet/Popup/PopupReviveArea"), 48, 124, 334, 135.47f, sliced: true);
            Line(art, "TRƯỚC", "TRƯỚC", 58, 128, 146, 24, 15, TextLilac, key: "revive.before");
            Line(art, "SAU", "SAU", 226, 128, 146, 24, 15, TextLilac, key: "revive.after");

            var illus = new GameObject[4];
            // Figma 37: bàn mini 6♣ [7♥] 6♠ (lá giữa vừa đặt) → lá 7♥ về tay
            var undo = Group(art, "Minh hoạ Hoàn tác");
            var before = Tray(undo, "Trước", 58);
            for (int i = 0; i < 3; i++)
            {
                NewImage("Ô", before, S("Velvet/Game/GameCell_Empty"), 8.8f + 45.7f * i, 14, 40.5f, 40.5f);
                CardSlot(before, new[] { "6C", "7H", "6S" }[i], 8.8f + 45.7f * i, 14, 40.5f);
            }
            Caption(before, "booster.lbl.placed", "Vừa đặt");
            var after = Tray(undo, "Sau", 226);
            CardSlot(after, "7H", 47.5f, 8.8f, 51);
            Caption(after, "booster.lbl.back", "Về tay");
            NewImage("Mũi tên", undo, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 199.07f, 16, 5.33f);
            illus[0] = undo.gameObject;

            // Figma 38: [8♥ trên tay | 9♠ kế tiếp] → [9♠ | 8♥]
            var swap = Group(art, "Minh hoạ Đổi lá");
            SwapTray(swap, "Trước", 58, "8H", "9S");
            SwapTray(swap, "Sau", 226, "9S", "8H");
            NewImage("Mũi tên đổi", swap, S("Velvet/FX/FXSwapArrows"), 198, 193.07f, 34, 22.67f);
            illus[1] = swap.gameObject;
            undo.gameObject.SetActive(false);
            swap.gameObject.SetActive(false);

            (TextMeshProUGUI desc, TextMeshProUGUI note) = ContentBox(panel, 38, 237, 354, 106,
                "Rút lại nước vừa đặt", "Lá quay về tay, hiệu ứng được hoàn lại.");
            Divider(panel, 352f);
            var ok = Btn(panel, ButtonKind.Primary, 53, 386f, 324, 64, "btn.got_it", "ĐÃ HIỂU");

            var popup = root.gameObject.AddComponent<BoosterGuidePopup>();
            SetRef(popup, "titleText", title);
            SetRef(popup, "levelText", null);
            SetRef(popup, "descText", desc);
            SetRef(popup, "noteText", note);
            SetArray(popup, "illustrations", illus);
            SetRef(popup, "okButton", ok);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + " + name + " (Figma 37 / 38: khung 430×490 đỉnh y 274, ô TRƯỚC → SAU lá thật, khung nội dung, ĐÃ HIỂU; Docs 106 bỏ \"Mở ở màn N\")");
            return popup;
        }

        private static RectTransform Tray(Transform parent, string name, float x) =>
            NewImage(name, parent, S("Velvet/Popup/PopupReviveTray"), x, 156, 146, 91.47f, sliced: true).rectTransform;

        private static void Caption(Transform tray, string key, string vi) =>
            Line(tray, "Chú thích", vi, 0, 66, 146, 20, 12.3f, TextLilac, key: key);

        private static void SwapTray(Transform parent, string name, float x, string hand, string next)
        {
            var tray = Tray(parent, name, x);
            CardSlot(tray, hand, 14.07f, 8.8f, 51);
            Line(tray, "Trên tay", "Trên tay", 4.4f, 63.3f, 70.4f, 20, 12.3f, TextLilac, key: "booster.lbl.hand");
            CardSlot(tray, next, 80.9f, 8.8f, 51);
            Line(tray, "Kế tiếp", "Kế tiếp", 71.2f, 63.3f, 70.4f, 20, 12.3f, TextLilac, key: "booster.lbl.next");
        }
    }
}

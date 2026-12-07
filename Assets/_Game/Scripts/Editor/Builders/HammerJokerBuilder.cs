using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Animation;
using SuitMerge.View.Boosters;
using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using SuitMerge.View.Skins;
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
    /// Bước D4 (30/11): Búa + Joker trên scene Game —
    /// <list type="bullet">
    /// <item>lớp chọn mục tiêu (Figma 68 / 69): băng gợi ý + lớp tối khoét lỗ quanh bàn + nút huỷ;</item>
    /// <item>mặt lá Joker (D4: cả 3 bộ lá tạm dùng icon Joker Velvet);</item>
    /// <item>ảnh búa cho hiệu ứng đập; hình popup 27 "Lá đơn ✓ / Khối đôi ✗";</item>
    /// <item>minh hoạ Búa / Joker cho popup MỞ KHÓA (28) + hướng dẫn 39 / 40.</item>
    /// </list>
    /// Chạy SAU D2 + D3; "Dựng lại tất cả" đã gồm bước này. Chạy lại = dựng lại.
    /// </summary>
    public static class HammerJokerBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";
        private const string OverlayName = "Chọn mục tiêu booster";
        private const string JokerIcon = "Velvet/Booster/BoosterIcon_Joker";

        private static readonly string[] Icons = { "Undo", "Swap", "Hammer", "Joker" };
        private static readonly Color Dim = new Color32(0x0B, 0x04, 0x14, 0x8C);
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);
        private static readonly Color TextCream = new Color32(0xFF, 0xF3, 0xE0, 0xFF);
        private static readonly Color TagGold = new Color32(0x6A, 0x35, 0x00, 0xFF);

        private static StringBuilder _log;
        private static UiTheme _theme;

        [MenuItem("Suit Merge/Dựng scene/Búa + Joker (Game)", priority = 24)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet D4", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet D4] Búa + Joker:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                var player = Object.FindAnyObjectByType<EventPlayer>(FindObjectsInactive.Include);
                var denied = Object.FindAnyObjectByType<BoosterDeniedPopup>(FindObjectsInactive.Include);
                var unlock = Object.FindAnyObjectByType<BoosterUnlockPopup>(FindObjectsInactive.Include);
                var guide = Object.FindAnyObjectByType<BoosterGuidePopup>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");
                if (denied == null || unlock == null || guide == null) throw new Exception("Thiếu popup booster — chạy D2 và D3 trước.");
                Transform frame = canvas.transform.Find("DesignFrame");
                if (frame == null) throw new Exception("Không thấy Canvas/DesignFrame — chạy B1 trước.");
                _theme = Load<UiTheme>(UiThemePath);

                SetRef(bootstrap, "targetOverlay", BuildOverlay((RectTransform)frame));
                if (player != null)
                {
                    SetRef(player, "hammerSprite", S("Velvet/Booster/BoosterIcon_Hammer"));
                    _log.AppendLine("  · EventPlayer.hammerSprite = icon Búa (búa giáng xuống ô)");
                }
                JokerFaces();
                DeniedPairArt(denied);
                UnlockArt(unlock);
                GuideArt(guide);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet D4", "Đã dựng Búa + Joker (Figma 68 / 69 / 27 / 39 / 40).\nThử: Play → menu Suit Merge › Booster (thử). Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet D4", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ dùng chung

        private static TextMeshProUGUI Line(Transform parent, string name, string vi, float x, float y, float w, float h, float size, Color color,
            string key = null, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = NewText(name, parent, vi, x, y, w, h, size, color);
            t.alignment = align;
            Localize(t, key);
            return t;
        }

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
            Transform old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var g = NewUI(name, parent);
            g.anchorMin = Vector2.zero;
            g.anchorMax = Vector2.one;
            g.offsetMin = g.offsetMax = Vector2.zero;
            return g;
        }

        /// <summary>Ghi khối minh hoạ vào ô <paramref name="index"/> của mảng illustrations (giữ các ô khác).</summary>
        private static void SetIllustration(Object popup, int index, GameObject go)
        {
            var so = new SerializedObject(popup);
            SerializedProperty arr = so.FindProperty("illustrations");
            if (arr.arraySize < 4) arr.arraySize = 4;
            arr.GetArrayElementAtIndex(index).objectReferenceValue = go;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(false);
        }

        // ------------------------------------------------------------------ Figma 68 / 69

        private static BoosterTargetOverlay BuildOverlay(RectTransform frame)
        {
            Transform old = frame.Find(OverlayName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = Place(NewUI(OverlayName, frame), 0, 0, 500, 1080);

            // Lớp tối khoét lỗ (24, 206, 452 × 452) quanh bàn — 4 mảnh, chạm vào = huỷ
            var dim = NewUI("Lớp tối", root);
            Place(dim, 0, 0, 500, 1080);
            var catchers = new List<Object>();
            foreach ((string n, Rect r) in new[]
                     {
                         ("Trên", new Rect(0, -200, 500, 406)), ("Dưới", new Rect(0, 658, 500, 622)),
                         ("Trái", new Rect(-200, 206, 224, 452)), ("Phải", new Rect(476, 206, 224, 452))
                     })
            {
                var img = NewImage(n, dim, null, r.x, r.y, r.width, r.height);
                img.color = Dim;
                img.raycastTarget = true;
                catchers.Add(img.gameObject.AddComponent<UiClickRelay>());
            }
            var board = NewImage("Vùng bàn", root, null, 24, 206, 452, 452);
            board.color = new Color(0f, 0f, 0f, 0f);
            board.raycastTarget = true;
            var boardRelay = board.gameObject.AddComponent<UiClickRelay>();

            // Băng gợi ý (Figma 68: 14, 120, 430 × 72) + icon 56 + chữ + nút huỷ 56
            var banner = NewUI("Băng gợi ý", root);
            Place(banner, 0, 0, 500, 1080);
            var bannerImg = NewImage("Băng", banner, S("Velvet/Game/GameHintBanner"), 14, 120, 430, 72, sliced: true);
            RegisterSkinImage(bannerImg, GameSkinSlot.HintBanner); // Đợt 31: băng đổi theo theme
            var icon = NewImage("Icon booster", banner, S("Velvet/Booster/BoosterIcon_Hammer"), 32, 124, 56, 56);
            // Docs 106 (04/12): bỏ nút ✕ (mờ, khó thấy) — dòng 2 nhắc "Bấm lại Búa để huỷ"; chữ rộng thêm chỗ nút cũ
            var text = Line(banner, "Gợi ý", "Chọn một lá hoặc vật cản để phá\nBấm lại Búa để huỷ", 96, 126, 336, 60, 19, Color.white,
                align: TextAlignmentOptions.MidlineLeft);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.lineSpacing = -10f;
            text.enableAutoSizing = true;
            text.fontSizeMin = 13f;
            text.fontSizeMax = 19f;

            var overlay = root.gameObject.AddComponent<BoosterTargetOverlay>();
            SetRef(overlay, "dim", dim.gameObject);
            SetRefs(overlay, "dimCatchers", catchers);
            SetRef(overlay, "boardCatcher", boardRelay);
            SetRef(overlay, "banner", banner.gameObject);
            SetRef(overlay, "icon", icon);
            SetRefs(overlay, "icons", Enumerable.Range(0, 4).Select(i => (Object)S("Velvet/Booster/BoosterIcon_" + Icons[i])).ToList());
            SetRef(overlay, "text", text);
            SetRef(overlay, "cancelButton", null);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + " + OverlayName + " (Figma 68 / 69: băng 430×72 ở y 120, icon 56; lớp tối khoét lỗ 452×452 quanh bàn; Docs 106: bỏ ✕, bấm lại Búa để huỷ)");
            return overlay;
        }

        /// <summary>
        /// Đợt 31: thêm 1 Image vào GameSkinApplier (đổi ảnh theo theme). K3b chạy trước D4 nên không quét được lớp D4 dựng lại;
        /// tiện dọn luôn các mục trỏ tới object đã xoá.
        /// </summary>
        private static void RegisterSkinImage(Image img, GameSkinSlot slot)
        {
            var applier = Object.FindAnyObjectByType<GameSkinApplier>(FindObjectsInactive.Include);
            if (applier == null) { _log.AppendLine("  ! Chưa có GameSkinApplier (chạy K3b) — băng gợi ý giữ ảnh Velvet"); return; }
            var so = new SerializedObject(applier);
            SerializedProperty arr = so.FindProperty("images");
            for (int i = arr.arraySize - 1; i >= 0; i--)
            {
                Object o = arr.GetArrayElementAtIndex(i).FindPropertyRelative("image").objectReferenceValue;
                if (o == null || o == img) arr.DeleteArrayElementAtIndex(i);
            }
            arr.arraySize++;
            SerializedProperty e = arr.GetArrayElementAtIndex(arr.arraySize - 1);
            e.FindPropertyRelative("image").objectReferenceValue = img;
            e.FindPropertyRelative("slot").enumValueIndex = (int)slot;
            so.ApplyModifiedPropertiesWithoutUndo();
            _log.AppendLine("  · GameSkinApplier: băng gợi ý đổi theo theme (Thủy Mặc / Neon: GameHintBannerV2)");
        }

        // ------------------------------------------------------------------ mặt lá Joker

        private static void JokerFaces()
        {
            Sprite joker = S(JokerIcon);
            int n = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:CardTheme"))
            {
                var theme = AssetDatabase.LoadAssetAtPath<CardTheme>(AssetDatabase.GUIDToAssetPath(guid));
                if (theme == null || theme.jokerFace != null) continue;
                theme.jokerFace = joker;
                EditorUtility.SetDirty(theme);
                n++;
            }
            _log.AppendLine($"  · Mặt lá Joker = icon Joker Velvet cho {n} bộ lá chưa có (Thủy Mặc / Neon sẽ thay ảnh riêng sau)");
        }

        // ------------------------------------------------------------------ Figma 27: Joker + khối đôi

        private static void DeniedPairArt(BoosterDeniedPopup popup)
        {
            var panel = (RectTransform)popup.transform.Find("Panel");
            // Gom các phần của hình chung (D2) vào 1 nhóm để bật / tắt cùng lúc
            Transform generic = panel.Find("Hình chung");
            if (generic == null)
            {
                generic = Group(panel, "Hình chung");
                foreach (string n in new[] { "Ô icon", "Icon booster", "Dấu chéo", "Tên" })
                {
                    Transform c = panel.Find(n);
                    if (c != null) c.SetParent(generic, true);
                }
            }
            var art = Group(panel, "Hình Joker khối đôi");
            CardSlot(art, "8H", 81, 150, 84);
            NewImage("Dấu đúng", art, S("Velvet/Tutorial/TutorialCheckMark"), 141, 138, 44, 44);
            Line(art, "Lá đơn", "Lá đơn", 48, 248, 150, 27, 17, TextCream, "booster.lbl.single");
            CardSlot(art, "6C", 231, 156, 72);
            CardSlot(art, "6S", 305, 156, 72);
            NewImage("Dấu chéo", art, S("Velvet/Tutorial/TutorialCrossMark"), 353, 138, 44, 44);
            Line(art, "Khối đôi", "Khối đôi (đang cầm)", 214, 248, 184, 27, 17, TextCream, "booster.lbl.pair_held");
            art.gameObject.SetActive(false);
            SetRef(popup, "genericArt", generic.gameObject);
            SetRef(popup, "jokerPairArt", art.gameObject);
            _log.AppendLine("  · Popup 27: thêm hình \"Lá đơn ✓ / Khối đôi (đang cầm) ✗\" (Joker gặp khối đôi), hình chung gom thành nhóm");
        }

        // ------------------------------------------------------------------ Figma 28 (Búa / Joker)

        private static void UnlockArt(BoosterUnlockPopup popup)
        {
            // Docs 104: minh hoạ nằm trong khối minh hoạ của D3 (đã dời lên vì bỏ dòng "Màn xx")
            var root = (RectTransform)popup.transform.Find("Panel");
            var panel = root.Find(BoosterUnlockBuilder.ArtBlockName) as RectTransform ?? root;
            var hammer = Group(panel, "Minh hoạ Búa");
            CardSlot(hammer, "7S", 71, 146, 84);
            Line(hammer, "Chú thích trái", "Trên bàn", 53, 240, 120, 26, 16, TextCream, "booster.lbl.board");
            NewImage("Icon booster", hammer, S("Velvet/Booster/BoosterIcon_Hammer"), 183, 158, 64, 64);
            NewImage("Vỡ", hammer, S("Velvet/FX/FXHitImpact"), 275, 146, 84, 84);
            Line(hammer, "Chú thích phải", "Vỡ", 257, 240, 120, 26, 16, TextCream, "booster.lbl.broken");
            SetIllustration(popup, 2, hammer.gameObject);

            var joker = Group(panel, "Minh hoạ Joker");
            CardSlot(joker, "5H", 71, 146, 84);
            Line(joker, "Chú thích trái", "Trên tay", 53, 240, 120, 26, 16, TextCream, "booster.lbl.hand");
            NewImage("Icon booster", joker, S("Velvet/Tutorial/TutorialArrowStraight"), 199, 187, 32, 10.7f);
            NewImage("Lá Joker", joker, S(JokerIcon), 275, 146, 84, 84);
            Line(joker, "Chú thích phải", "Thành Joker", 257, 240, 120, 26, 16, TextCream, "booster.lbl.joker");
            SetIllustration(popup, 3, joker.gameObject);
            _log.AppendLine("  · Popup 28: minh hoạ Búa (7♠ → vỡ) + Joker (5♥ → Joker)");
        }

        // ------------------------------------------------------------------ Figma 39 / 40

        private static void GuideArt(BoosterGuidePopup popup)
        {
            var root = (RectTransform)popup.transform.Find("Panel");
            var panel = root.Find(BoosterUnlockBuilder.ArtBlockName) as RectTransform ?? root; // Docs 106: khối minh hoạ dời lên

            // 39: TRƯỚC 8♥ [đá + búa] 6♣ → SAU 8♥ [nổ] 6♣ + nhãn PHÁ NGAY
            var hammer = Group(panel, "Minh hoạ Búa");
            var before = Tray(hammer, "Trước", 58);
            MiniRow(before, "8H", null, "6C");
            // Docs 90 (03/12): đá mới Đợt 32 (AppSkin đổi sang đá của theme); chưa có ảnh thì dùng đá cũ
            Sprite stone = AssetDatabase.LoadAssetAtPath<Sprite>(ThemeSkinBuilder.GuideStonePath) ?? S("Velvet/Blocker/BlockerStone1");
            NewImage("Đá", before, stone, 54.5f, 14, 40.5f, 40.5f);
            NewImage("Búa", before, S("Velvet/Booster/BoosterIcon_Hammer"), 74, 2, 30, 30);
            var after = Tray(hammer, "Sau", 226);
            MiniRow(after, "8H", null, "6C");
            NewImage("Nổ", after, S("Velvet/FX/FXHitImpact"), 50.5f, 10, 48.5f, 48.5f);
            var tag = NewImage("Nhãn", after, null, 33, 64, 80, 20); // Figma 39: nhãn vàng "PHÁ NGAY"
            tag.color = new Color32(0xF6, 0xC9, 0x4A, 0xFF);
            Line(tag.transform, "Chữ", "PHÁ NGAY", 0, 0, 80, 20, 11, TagGold, "booster.tag_smash").fontStyle = FontStyles.Bold;
            NewImage("Mũi tên", hammer, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 199.07f, 16, 5.33f);
            SetIllustration(popup, 2, hammer.gameObject);

            // 40: TRƯỚC 5♥ "Trên tay" → SAU lá Joker "Thành Joker"
            var joker = Group(panel, "Minh hoạ Joker");
            var b = Tray(joker, "Trước", 58);
            CardSlot(b, "5H", 47.5f, 8.8f, 51);
            Line(b, "Chú thích", "Trên tay", 0, 66, 146, 20, 12.3f, TextLilac, "booster.lbl.hand");
            var a = Tray(joker, "Sau", 226);
            NewImage("Lá Joker", a, S(JokerIcon), 47.5f, 8.8f, 51, 51);
            Line(a, "Chú thích", "Thành Joker", 0, 66, 146, 20, 12.3f, TextLilac, "booster.lbl.joker");
            NewImage("Mũi tên", joker, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 199.07f, 16, 5.33f);
            SetIllustration(popup, 3, joker.gameObject);
            _log.AppendLine("  · Popup 39 / 40: minh hoạ Búa (đá → vỡ, PHÁ NGAY) + Joker (5♥ → Joker)");
        }

        private static RectTransform Tray(Transform parent, string name, float x) =>
            NewImage(name, parent, S("Velvet/Popup/PopupReviveTray"), x, 156, 146, 91.47f, sliced: true).rectTransform;

        /// <summary>3 ô mini 40,5 ở y 14 (như popup 37); null = ô trống.</summary>
        private static void MiniRow(Transform tray, string a, string b, string c)
        {
            string[] cards = { a, b, c };
            for (int i = 0; i < 3; i++)
            {
                float x = 8.8f + 45.7f * i;
                NewImage("Ô", tray, S("Velvet/Game/GameCell_Empty"), x, 14, 40.5f, 40.5f);
                if (cards[i] != null) CardSlot(tray, cards[i], x, 14, 40.5f);
            }
        }
    }
}

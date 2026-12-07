using System;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Popups;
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
    /// Bước E6 (02/12): popup giới thiệu vật cản (Figma 41–45) trên scene Game — khung 430 × 526.8, đỉnh y 274 (như Figma 41);
    /// khay TRƯỚC → SAU để trống, BlockerGuidePopup vẽ bàn mini lúc chạy. Nối GameBootstrap.blockerGuidePopup.
    /// Chạy SAU K1 (K1 dọn scene Game); "Dựng lại tất cả" đã gồm bước này. Chạy lại = dựng lại.
    /// </summary>
    public static class BlockerIntroBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";
        private const string PopupName = "BlockerGuidePopup (Velvet)";
        private const float Height = 526.8f;

        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);
        private static readonly Color TagGold = new Color32(0x6A, 0x35, 0x00, 0xFF);

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Dựng scene/Giới thiệu vật cản (Game)", priority = 25)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet E6", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet E6] Giới thiệu vật cản:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không thấy GameBootstrap / Canvas trong scene Game.");
                var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(UiThemePath);
                if (theme == null) throw new Exception("Không thấy " + UiThemePath);

                BlockerGuidePopup popup = Build((RectTransform)canvas.transform, theme);
                SetRef(bootstrap, "blockerGuidePopup", popup);
                _log.AppendLine("  · Nối GameBootstrap.blockerGuidePopup");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet E6", "Đã dựng popup giới thiệu vật cản (Figma 41–45).\nThử: Play → Vật cản (thử) › Xem lại giới thiệu, rồi mở L16 / L21 / L26 / L31 / L41.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet E6", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static BlockerGuidePopup Build(RectTransform canvas, UiTheme theme)
        {
            var root = Root(canvas, PopupName);
            var panel = Panel(root, Height, 274f + Height / 2f, Mood.Neutral, null, "ĐÁ");
            var title = ShopBuilder.AutoTitle(panel);

            // Docs 104 (04/12): bỏ dòng "Xuất hiện từ màn xx" → khối minh hoạ dời lên; nội dung vào khung nổi bật
            var art = NewUI(BoosterUnlockBuilder.ArtBlockName, panel);
            art.anchorMin = Vector2.zero;
            art.anchorMax = Vector2.one;
            art.offsetMin = art.offsetMax = Vector2.zero;
            art.anchoredPosition = new Vector2(0f, BoosterUnlockBuilder.ArtLift);
            NewImage("Vùng minh hoạ", art, S("Velvet/Popup/PopupReviveArea"), 48, 124, 334, 165.8f, sliced: true);
            Line(art, "TRƯỚC", "TRƯỚC", 58, 128, 146, 24, 15, TextLilac, "revive.before");
            Line(art, "SAU", "SAU", 226, 128, 146, 24, 15, TextLilac, "revive.after");
            var before = NewImage("Bàn mini TRƯỚC", art, S("Velvet/Popup/PopupReviveTray"), 58, 156, 146, 103.8f, sliced: true).rectTransform;
            var after = NewImage("Bàn mini SAU", art, S("Velvet/Popup/PopupReviveTray"), 226, 156, 146, 103.8f, sliced: true).rectTransform;
            NewImage("Mũi tên", art, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 205.2f, 16, 5.33f);
            var tag = NewImage("Nhãn", art, null, 244, 259, 110, 26); // Figma 41: nhãn vàng dưới khay SAU
            tag.color = new Color32(0xF6, 0xC9, 0x4A, 0xFF);
            var tagText = Line(tag.transform, "Chữ", "ĐÁ −1 MÁU", 0, 1, 110, 24, 15, TagGold);
            tagText.fontStyle = FontStyles.Bold;
            tagText.enableAutoSizing = true;
            tagText.fontSizeMin = 10f;
            tagText.fontSizeMax = 15f;

            (TextMeshProUGUI desc, TextMeshProUGUI note) = BoosterUnlockBuilder.ContentBox(panel, 38, 263, 354, 108,
                "Ghép ra lá mới ngay cạnh đá → đá mất 1 máu", "Nhóm Bích làm đá mất 2 máu. Búa phá ngay.");

            var lower = NewUI("Khối nút", panel);
            lower.anchorMin = lower.anchorMax = new Vector2(0f, 1f);
            lower.pivot = new Vector2(0f, 1f);
            lower.sizeDelta = new Vector2(430f, Height);
            lower.anchoredPosition = Vector2.zero;
            Divider(lower, 378.8f);
            var ok = Btn(lower, ButtonKind.Primary, 53, 412.8f, 324, 64, "btn.got_it", "ĐÃ HIỂU");

            var popup = root.gameObject.AddComponent<BlockerGuidePopup>();
            SetRef(popup, "theme", theme);
            SetRef(popup, "titleText", title);
            SetRef(popup, "levelText", null);
            SetRef(popup, "descText", desc);
            SetRef(popup, "noteText", note);
            SetRef(popup, "tagText", tagText);
            SetRef(popup, "beforeTray", before);
            SetRef(popup, "afterTray", after);
            SetRef(popup, "lowerBlock", null); // Docs 104: khung nội dung cố định, chữ tự co — không nới khung theo ghi chú
            SetFloat(popup, "baseHeight", Height);
            SetRef(popup, "cellFallback", S("Velvet/Game/GameCell_Empty"));
            SetRef(popup, "placedGlow", S("Velvet/FX/FXCellTarget"));
            SetRef(popup, "mergeGlow", S("Velvet/Tutorial/TutorialMergeBurst"));
            SetRef(popup, "handSprite", TutorialBuilder.HandArt().sprite); // Docs 104: bỏ tay V2 vẽ sai
            SetRef(popup, "okButton", ok);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + " + PopupName + " (Figma 41–45: khung 430×526.8 đỉnh y 274, bàn mini 3×2 vẽ lúc chạy, nhãn vàng, ĐÃ HIỂU)");
            return popup;
        }

        private static TextMeshProUGUI Line(Transform parent, string name, string vi, float x, float y, float w, float h, float size, Color color,
            string key = null)
        {
            var t = NewText(name, parent, vi, x, y, w, h, size, color);
            t.alignment = TextAlignmentOptions.Center;
            Localize(t, key);
            return t;
        }
    }
}

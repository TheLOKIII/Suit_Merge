using System;
using System.Text;
using SuitMerge.App;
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
    /// Bước E6 (02/12): popup giới thiệu vật cản (Figma 41–45) trên scene Game — khung 430 × 526.8, đỉnh y 274 (như Figma 41);
    /// khay TRƯỚC → SAU để trống, BlockerGuidePopup vẽ bàn mini lúc chạy. Nối GameBootstrap.blockerGuidePopup.
    /// Chạy SAU K1 (K1 dọn scene Game); "Dựng lại tất cả" đã gồm bước này. Chạy lại = dựng lại.
    /// </summary>
    public static class VelvetE6Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/ArtV4/Data/Velvet/UI.asset";
        private const string PopupName = "BlockerGuidePopup (Velvet)";
        private const float Height = 526.8f;

        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);
        private static readonly Color TagGold = new Color32(0x6A, 0x35, 0x00, 0xFF);

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/E6 · Giới thiệu vật cản (scene Game)", priority = 50)]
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
            var title = VelvetK2Builder.AutoTitle(panel);

            var level = Line(panel, "Xuất hiện từ màn", "Xuất hiện từ màn 16", 48, 90, 334, 29, 18, TextGold);
            NewImage("Vùng minh hoạ", panel, S("Velvet/Popup/PopupReviveArea"), 48, 124, 334, 165.8f, sliced: true);
            Line(panel, "TRƯỚC", "TRƯỚC", 58, 128, 146, 24, 15, TextLilac, "revive.before");
            Line(panel, "SAU", "SAU", 226, 128, 146, 24, 15, TextLilac, "revive.after");
            var before = NewImage("Bàn mini TRƯỚC", panel, S("Velvet/Popup/PopupReviveTray"), 58, 156, 146, 103.8f, sliced: true).rectTransform;
            var after = NewImage("Bàn mini SAU", panel, S("Velvet/Popup/PopupReviveTray"), 226, 156, 146, 103.8f, sliced: true).rectTransform;
            NewImage("Mũi tên", panel, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 205.2f, 16, 5.33f);
            var tag = NewImage("Nhãn", panel, null, 244, 259, 110, 26); // Figma 41: nhãn vàng dưới khay SAU
            tag.color = new Color32(0xF6, 0xC9, 0x4A, 0xFF);
            var tagText = Line(tag.transform, "Chữ", "ĐÁ −1 MÁU", 0, 1, 110, 24, 15, TagGold);
            tagText.fontStyle = FontStyles.Bold;
            tagText.enableAutoSizing = true;
            tagText.fontSizeMin = 10f;
            tagText.fontSizeMax = 15f;

            var desc = Line(panel, "Mô tả", "Ghép ra lá mới ngay cạnh đá → đá mất 1 máu", 48, 303.8f, 334, 32, 20, Color.white);
            desc.enableAutoSizing = true;
            desc.fontSizeMin = 15f;
            desc.fontSizeMax = 20f;
            var note = Wrap(Line(panel, "Ghi chú", "Nhóm Bích làm đá mất 2 máu. Búa phá ngay.", 48, 339.8f, 334, 27, 17, TextLilac));
            note.alignment = TextAlignmentOptions.Top;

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
            SetRef(popup, "levelText", level);
            SetRef(popup, "descText", desc);
            SetRef(popup, "noteText", note);
            SetRef(popup, "tagText", tagText);
            SetRef(popup, "beforeTray", before);
            SetRef(popup, "afterTray", after);
            SetRef(popup, "lowerBlock", lower);
            SetFloat(popup, "baseHeight", Height);
            SetRef(popup, "cellFallback", S("Velvet/Game/GameCell_Empty"));
            SetRef(popup, "placedGlow", S("Velvet/FX/FXCellTarget"));
            SetRef(popup, "mergeGlow", S("Velvet/Tutorial/TutorialMergeBurst"));
            Sprite hand = S("Common/UI/CommonUIHandPointerV2");
            SetRef(popup, "handSprite", hand != null ? hand : S("UI/hand-pointer"));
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

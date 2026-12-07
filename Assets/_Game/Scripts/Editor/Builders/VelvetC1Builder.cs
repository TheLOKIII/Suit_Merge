using System;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static SuitMerge.EditorTools.VelvetPopupKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước C1 (30/11): popup HỒI SINH trên scene Game — Figma 72 Hết bài · 73 Bàn đầy · 74 Khối đôi hết chỗ (1 popup chung,
    /// ô minh hoạ vẽ lá thật lúc chạy). Chạy lại = dựng lại; nối vào GameBootstrap.revivePopup.
    /// Chạy SAU K1 (K1 dọn scene Game); "Dựng lại tất cả" đã gồm bước này.
    /// </summary>
    public static class VelvetC1Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";
        private const string PopupName = "RevivePopup (Velvet)";

        /// <summary>Figma 72–74: khung 430×599, đỉnh y 330.</summary>
        private const float Height = 599f;
        private const float Top = 330f;

        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);    // dòng lý do
        private static readonly Color TextLilac = new Color32(0xD9, 0xC2, 0xEA, 0xFF);   // TRƯỚC / SAU / chú thích khay

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/C1 · Hồi sinh (scene Game)", priority = 44)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet C1", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet C1] Hồi sinh:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");

                RevivePopup popup = Build((RectTransform)canvas.transform);
                SetRef(bootstrap, "revivePopup", popup);
                popup.gameObject.SetActive(false);
                _log.AppendLine("  · Nối GameBootstrap.revivePopup: thua → HỒI SINH (1 lần mỗi level / ván Endless) → XEM QUẢNG CÁO / BỎ QUA");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet C1", "Đã dựng popup Hồi sinh (Figma 72 / 73 / 74).\nThử nhanh: Play → menu Suit Merge › Hồi sinh (thử). Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet C1", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static RevivePopup Build(RectTransform canvas)
        {
            var root = Root(canvas, PopupName);
            var panel = Panel(root, Height, Top + Height / 2f, Mood.Neutral, "revive.title", "HỒI SINH");
            // Hình trái tim: Figma (155, 175) trên khung 500 → (120, −155) trong khung popup
            var hero = NewImage("Hình minh hoạ", panel, S("Velvet/Hero/HeroRevive"), 120, -155, 190, 190);
            hero.transform.SetAsFirstSibling();

            var reason = NewText("Lý do", panel, "Bạn đã dùng hết lá trong bộ bài", 48, 90, 334, 29, 18, TextGold);

            NewImage("Vùng minh hoạ", panel, S("Velvet/Popup/PopupReviveArea"), 48, 124, 334, 135.47f, sliced: true);
            Localize(NewText("TRƯỚC", panel, "TRƯỚC", 58, 128, 146, 24, 15, TextLilac), "revive.before");
            Localize(NewText("SAU", panel, "SAU", 226, 128, 146, 24, 15, TextLilac), "revive.after");
            var (before, beforeCaption) = Tray(panel, "Trước", 58, "Còn 0 lá");
            var (after, afterCaption) = Tray(panel, "Sau", 226, "+5 lá");
            NewImage("Mũi tên", panel, S("Velvet/Tutorial/TutorialArrowStraight"), 207, 199.07f, 16, 5.33f);

            var fix = NewText("Cách cứu", panel, "+5 lá vào bộ bài", 48, 273.47f, 334, 32, 20, Color.white);
            var note = Wrap(NewText("Ghi chú", panel, "Xem quảng cáo để chơi tiếp. Mỗi màn chỉ hồi sinh 1 lần.", 48, 309.47f, 334, 54, 17, TextBody));

            Divider(panel, 375.47f);
            var watch = Btn(panel, ButtonKind.Primary, 53, 409.47f, 324, 64, "btn.watch_ad", "XEM QUẢNG CÁO");
            // Figma: icon ▶ 40 ở x 87 / y 421 của khung (= 34 / 12 trong nút); chữ lệch phải 18 nhường chỗ icon
            NewImage("Icon quảng cáo", watch.transform, S("Common/Icon/CommonIconPlay"), 34, 12, 40, 40);
            var watchLabel = (RectTransform)watch.transform.Find("Chữ");
            watchLabel.offsetMin += new Vector2(18f, 0f);
            watchLabel.offsetMax += new Vector2(18f, 0f);
            var skip = Btn(panel, ButtonKind.Secondary, 53, 485.47f, 324, 56, "btn.skip", "BỎ QUA");
            skip.transform.Find("Chữ").GetComponent<TextMeshProUGUI>().fontSize = 21f;

            var popup = root.gameObject.AddComponent<RevivePopup>();
            SetRef(popup, "theme", Load<UiTheme>(UiThemePath));
            SetRef(popup, "reasonText", reason);
            SetRef(popup, "fixText", fix);
            SetRef(popup, "noteText", note);
            SetRef(popup, "beforeCaption", beforeCaption);
            SetRef(popup, "afterCaption", afterCaption);
            SetRef(popup, "beforeRoot", before);
            SetRef(popup, "afterRoot", after);
            SetRef(popup, "deckSprite", S("Velvet/Game/GameDeckStack"));
            SetRef(popup, "cellSprite", S("Velvet/Game/GameCell_Empty"));
            SetRef(popup, "sparkleSprite", S("Velvet/FX/FXSpawnSparkle"));
            SetRef(popup, "watchButton", watch);
            SetRef(popup, "skipButton", skip);
            _log.AppendLine("  + " + PopupName + " (khung 430×599, đỉnh y 330; ô TRƯỚC → SAU vẽ lá thật; không nút X)");
            return popup;
        }

        /// <summary>Khay 146×91 (Figma "Khay" #24093d viền #9b5de5) + chú thích 12,3 ở y 66 — chú thích là con CUỐI của khay.</summary>
        private static (RectTransform tray, TextMeshProUGUI caption) Tray(RectTransform panel, string name, float x, string captionVi)
        {
            var tray = NewImage(name, panel, S("Velvet/Popup/PopupReviveTray"), x, 156, 146, 91.47f, sliced: true);
            var caption = NewText("Chú thích", tray.transform, captionVi, 0, 66, 146, 20, 12.3f, TextLilac);
            return (tray.rectTransform, caption);
        }
    }
}

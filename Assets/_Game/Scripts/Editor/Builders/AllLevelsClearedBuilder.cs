using System;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static SuitMerge.EditorTools.UiBuildKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước F4 (02/12): popup "HOÀN THÀNH 50 MÀN!" trên scene Game. Khung Velvet ruy băng vàng + cúp (như HOÀN THÀNH của B3),
    /// dòng chúc mừng, CHƠI VÔ TẬN / VỀ HOME. Nối GameBootstrap.finishPopup. Chạy SAU K1; "Dựng lại tất cả" đã gồm bước này.
    /// </summary>
    public static class AllLevelsClearedBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string PopupName = "FinishPopup (Velvet)";
        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);

        [MenuItem("Suit Merge/Dựng scene/Hoàn thành 50 màn (Game)", priority = 26)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet F4", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            var log = new StringBuilder("[Velvet F4] Hoàn thành 50 màn:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không thấy GameBootstrap / Canvas trong scene Game.");
                FinishPopup popup = Build((RectTransform)canvas.transform);
                SetRef(bootstrap, "finishPopup", popup);
                log.AppendLine("  + " + PopupName + " (ruy băng vàng, cúp, CHƠI VÔ TẬN / VỀ HOME) · nối GameBootstrap.finishPopup");
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet F4", "Đã dựng popup HOÀN THÀNH 50 MÀN.\nThử: Play một level → menu Suit Merge › Hoàn thành (thử) › Hiện popup.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet F4", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static FinishPopup Build(RectTransform canvas)
        {
            const float h = 500f;
            var root = Root(canvas, PopupName);
            var panel = Panel(root, h, 400f + h / 2f, Mood.Win, "finish.title", "HOÀN THÀNH 50 MÀN!");
            TitleShadow(panel, TitleShadowWin, "Title Win");
            ResultScreenBuilder.HeroWithFx(panel, "Velvet/Hero/HeroTrophy", new Rect(115, -163, 200, 200), -253f, -253f);

            var body = NewText("Lời chúc", panel, "Bạn đã vượt qua cả 50 màn!", 31, 92, 368, 40, 24, TextGold);
            body.alignment = TextAlignmentOptions.Center;
            body.enableAutoSizing = true;
            body.fontSizeMin = 18f;
            body.fontSizeMax = 24f;
            var sub = Wrap(NewText("Gợi ý", panel, "Thử chế độ Vô tận để lập kỷ lục mới.", 31, 140, 368, 64, 19, TextBody));
            sub.alignment = TextAlignmentOptions.Top;
            Localize(sub, "finish.sub");

            Divider(panel, 236);
            var endless = Btn(panel, ButtonKind.Primary, 53, 272, 324, 64, "finish.endless", "CHƠI VÔ TẬN");
            var home = Btn(panel, ButtonKind.Secondary, 53, 348, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<FinishPopup>();
            SetRef(popup, "bodyText", body);
            SetRef(popup, "endlessButton", endless);
            SetRef(popup, "homeButton", home);
            root.gameObject.SetActive(false);
            return popup;
        }
    }
}

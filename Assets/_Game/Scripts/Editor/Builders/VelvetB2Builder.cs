using System;
using System.Collections.Generic;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Animation;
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
    /// Bước B2 (29/11): popup trong trận kiểu Velvet trên scene Game — Figma 19 Tạm dừng (Level), 48 Tạm dừng (Endless),
    /// 20 RỜI VÁN?, 17 CƠ CHẾ MỚI. Dựng popup mới (chạy lại = dựng lại), nối vào GameBootstrap; popup cũ giữ nguyên, ẩn.
    /// Khối đôi hết chỗ: bỏ popup HẾT CHỖ! (Figma 24 đã bỏ) → vào thẳng màn thua.
    /// Chạy lại sau mỗi lần "Cập nhật scene Game" (menu đó gán lại popup cũ).
    /// </summary>
    public static class VelvetB2Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string PauseName = "PausePopup (Velvet)";
        private const string LeaveName = "LeavePopup (Velvet)";
        private const string UnlockName = "UnlockPopup (Velvet)";

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/B2 · Popup trong trận (scene Game)", priority = 41)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet B2", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet B2] Popup trong trận:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");
                var canvasRt = (RectTransform)canvas.transform;

                PausePopup pause = BuildPause(canvasRt);
                LeaveConfirmPopup leave = BuildLeave(canvasRt);
                UnlockPopup unlock = BuildUnlock(canvasRt);

                SetRef(bootstrap, "pausePopup", pause);
                SetRef(bootstrap, "leavePopup", leave);
                SetRef(bootstrap, "unlockPopup", unlock);
                SetRef(bootstrap, "pairNoSpacePopup", null);
                _log.AppendLine("  · Nối GameBootstrap: Tạm dừng, RỜI VÁN?, CƠ CHẾ MỚI (Velvet)");
                _log.AppendLine("  · Khối đôi hết chỗ: bỏ popup HẾT CHỖ! → vào thẳng màn thua (Level) / Game over (Endless)");

                pause.gameObject.SetActive(false);
                leave.gameObject.SetActive(false);
                unlock.gameObject.SetActive(false);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B2", "Đã dựng popup Tạm dừng / RỜI VÁN? / CƠ CHẾ MỚI kiểu Velvet.\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B2", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        /// <summary>Figma 19 (Level, khung 503) / 48 (Endless, khung 575) — tâm khung y 617,5.</summary>
        private static PausePopup BuildPause(RectTransform canvas)
        {
            var root = Root(canvas, PauseName);
            var panel = Panel(root, 503f, 617.5f, Mood.Neutral, "pause.title", "TẠM DỪNG");
            Hero(panel, "Velvet/Hero/HeroPause");

            // Level: "Bàn chơi được giữ nguyên."
            var levelGroup = Place(NewUI("Kiểu Level", panel), 0, 0, 430, 503);
            Inset(levelGroup, 31, 104, 368, 78);
            Localize(Wrap(NewText("Nội dung", levelGroup, "Bàn chơi được giữ nguyên.", 53, 104, 324, 78, 21, TextBody)), "pause.kept");

            // Endless: "Vô tận" + Điểm hiện tại / Kỷ lục
            var endlessGroup = Place(NewUI("Kiểu Endless", panel), 0, 0, 430, 575);
            Localize(NewText("Phụ đề", endlessGroup, "Vô tận", 40, 104, 350, 32, 20, TextSub), "pause.endless");
            Inset(endlessGroup, 31, 138, 368, 116);
            var l1 = NewText("Nhãn điểm", endlessGroup, "Điểm hiện tại", 55, 154, 180, 34, 21, TextLabel);
            l1.alignment = TextAlignmentOptions.Left;
            Localize(l1, "pause.score_now");
            var score = NewText("Điểm hiện tại", endlessGroup, "0", 215, 154, 160, 37, 23, TextValue);
            score.alignment = TextAlignmentOptions.Right;
            var l2 = NewText("Nhãn kỷ lục", endlessGroup, "Kỷ lục", 55, 198, 180, 34, 21, TextLabel);
            l2.alignment = TextAlignmentOptions.Left;
            Localize(l2, "pause.best");
            var best = NewText("Kỷ lục", endlessGroup, "0", 215, 198, 160, 37, 23, TextValue);
            best.alignment = TextAlignmentOptions.Right;

            // Khối dưới: dải ngăn + 3 nút (Endless dời xuống 72)
            var lower = Place(NewUI("Khối nút", panel), 0, 0, 430, 503);
            Divider(lower, 200);
            var resume = Btn(lower, ButtonKind.Primary, 53, 237, 324, 64, "btn.resume", "TIẾP TỤC");
            var restart = Btn(lower, ButtonKind.Secondary, 53, 319, 324, 64, "btn.restart", "CHƠI LẠI");
            var home = Btn(lower, ButtonKind.Danger, 53, 395, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<PausePopup>();
            SetRef(popup, "scoreText", score);
            SetRef(popup, "bestText", best);
            SetRef(popup, "resumeButton", resume);
            SetRef(popup, "restartButton", restart);
            SetRef(popup, "settingsButton", null); // bản sửa B3: bỏ nút bánh răng — Cài đặt mở từ màn Home (bước G)
            SetRef(popup, "homeButton", home);
            SetArray(popup, "levelOnly", new List<GameObject> { levelGroup.gameObject });
            SetArray(popup, "endlessOnly", new List<GameObject> { endlessGroup.gameObject });
            SetRef(popup, "lowerBlock", lower);
            SetFloat(popup, "levelHeight", 503f);
            SetFloat(popup, "endlessHeight", 575f);
            SetFloat(popup, "endlessShift", 72f);
            _log.AppendLine("  + " + PauseName + " (Figma 19 / 48, không có nút Cài đặt)");
            return popup;
        }

        /// <summary>Figma 20 RỜI VÁN? — khung 435, tâm y 601,5.</summary>
        private static LeaveConfirmPopup BuildLeave(RectTransform canvas)
        {
            var root = Root(canvas, LeaveName);
            var panel = Panel(root, 435f, 601.5f, Mood.Neutral, "leave.title", "RỜI VÁN?");
            Hero(panel, "Velvet/Hero/HeroLeave");
            Inset(panel, 31, 104, 368, 78);
            var body = Wrap(NewText("Nội dung", panel, "Tiến độ của ván đang chơi sẽ mất.", 45, 104, 340, 78, 21, TextBody));
            Divider(panel, 200);
            var stay = Btn(panel, ButtonKind.Primary, 53, 237, 324, 64, "btn.stay", "Ở LẠI");
            var leave = Btn(panel, ButtonKind.Danger, 53, 319, 324, 64, "btn.leave", "RỜI VÁN");

            var popup = root.gameObject.AddComponent<LeaveConfirmPopup>();
            SetRef(popup, "bodyText", body);
            SetRef(popup, "stayButton", stay);
            SetRef(popup, "leaveButton", leave);
            _log.AppendLine("  + " + LeaveName + " (Figma 20; Ở LẠI → về Tạm dừng)");
            return popup;
        }

        /// <summary>
        /// Figma 17 CƠ CHẾ MỚI — nút XEM HƯỚNG DẪN ẩn tới bước G nên ĐỂ SAU lên chỗ nút đầu, khung thấp lại 76 (đỉnh khung giữ y 405).
        /// </summary>
        private static UnlockPopup BuildUnlock(RectTransform canvas)
        {
            const float height = 359f; // 427 − 76, Docs 106: nút chính ĐÃ HIỂU cao 64 (+8)
            var root = Root(canvas, UnlockName);
            var panel = Panel(root, height, 405f + height / 2f, Mood.Neutral, "unlock.new", "CƠ CHẾ MỚI");
            var hero = Hero(panel, "Velvet/Hero/HeroUnlock");
            CenterPivot(hero.rectTransform); // nảy quanh tâm, tia sáng xoay sau ổ khoá

            // Docs 104 (04/12): bỏ "Màn xx ·" — tên cơ chế thành dòng chính to đậm có viền / bóng; nội dung nằm trong khung
            var sub = NewText("Phụ đề", panel, "Hiệu ứng Rô", 40, 96, 350, 34, 26, TextSub);
            sub.fontStyle = FontStyles.Bold;
            TextShadow(sub, "Popup Headline", TitleShadowNeutral);
            var badge = NewImage("Icon chất", sub.transform, null, 0, 0, 30, 30);
            Inset(panel, 36, 134, 358, 68);
            var desc = Wrap(NewText("Nội dung", panel, "Ghép 3 lá CÙNG CHẤT RÔ\n→ điểm merge ×3", 46, 138, 338, 60, 20, TextBody));
            desc.enableAutoSizing = true;
            desc.fontSizeMin = 14f;
            desc.fontSizeMax = 20f;
            Divider(panel, 208);
            var later = Btn(panel, ButtonKind.Primary, 53, 243, 324, 64, "btn.got_it", "ĐÃ HIỂU"); // Docs 106: bỏ ĐỂ SAU — chỉ 1 nút ĐÃ HIỂU

            var popup = root.gameObject.AddComponent<UnlockPopup>();
            SetRef(popup, "theme", Load<UiTheme>("Assets/_Game/Data/Themes/Velvet/UI.asset"));
            SetRef(popup, "icon", hero);
            SetRef(popup, "nameText", null);
            SetRef(popup, "descText", desc);
            SetRef(popup, "okButton", later);
            SetRef(popup, "fxTheme", Load<FxTheme>("Assets/_Game/Data/Themes/FxTheme.asset"));
            SetRef(popup, "subtitleText", sub);
            SetRef(popup, "suitBadge", badge);
            SetRef(popup, "pairBadge", S("Velvet/UI/UIPairBadge")); // bước C3: MỞ KHÓA Khối đôi (L13)
            _log.AppendLine("  + " + UnlockName + " (Figma 17: ổ khoá + icon chất cạnh phụ đề; Docs 106: nút ĐÃ HIỂU)");
            return popup;
        }
    }
}

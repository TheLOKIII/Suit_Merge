using System;
using System.Collections.Generic;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Hud;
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
    /// Bước B3 (29/11): màn kết quả kiểu Velvet trên scene Game — Figma 30 HOÀN THÀNH!, 21 HẾT BÀI, 25 HẾT CHỖ,
    /// 22 KẾT THÚC (Endless), 23 KỶ LỤC MỚI!. Dựng popup mới (chạy lại = dựng lại), nối vào GameBootstrap; popup cũ giữ nguyên, ẩn.
    /// Bạn đã chốt: luôn 3 sao · coin thưởng chỉ hiển thị · bỏ dòng mẹo ở 21 · nút xanh ở 23 ghi CHƠI LẠI.
    /// Chạy lại sau mỗi lần "Cập nhật scene Game" (menu đó gán lại popup cũ).
    /// </summary>
    public static class VelvetB3Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";
        private const string CompleteName = "LevelCompletePopup (Velvet)";
        private const string FailName = "LevelFailPopup (Velvet)";
        private const string NoSpaceName = "LevelNoSpacePopup (Velvet)";
        private const string BombName = "LevelBombPopup (Velvet)";
        private const string GameOverName = "GameOverPopup (Velvet)";
        private const string NewBestName = "NewBestPopup (Velvet)";

        // Figma tokens riêng của màn kết quả
        private static readonly Color TextGold = new Color32(0xFF, 0xC8, 0x3D, 0xFF);   // "Màn 09", "+20"
        private static readonly Color TextFailSub = new Color32(0xD9, 0xC2, 0xEA, 0xFF); // "Màn 09 · Chưa hoàn thành"

        /// <summary>21 HẾT BÀI khi có 1 mục tiêu (Figma 2 mục tiêu + dòng mẹo cao 560; bỏ mẹo → 529; bớt 1 hàng 56 → 473).</summary>
        private const float FailBaseHeight = 473f;

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/B3 · Màn kết quả (scene Game)", priority = 42)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet B3", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet B3] Màn kết quả:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");
                var canvasRt = (RectTransform)canvas.transform;

                var theme = Load<UiTheme>(UiThemePath);
                SetRef(theme, "goalRowDone", S("Velvet/Tutorial/TutorialCheckMark"));
                SetRef(theme, "goalRowMissed", S("Velvet/Tutorial/TutorialCrossMark"));
                EditorUtility.SetDirty(theme);
                _log.AppendLine("  · UI Velvet: dấu ✓ / ✗ cuối hàng mục tiêu (TutorialCheckMark / TutorialCrossMark)");

                LevelCompletePopup complete = BuildComplete(canvasRt);
                LevelFailPopup fail = BuildFailCards(canvasRt, theme);
                LevelFailPopup noSpace = BuildFailSpace(canvasRt, theme);
                LevelFailPopup bomb = BuildFailBomb(canvasRt, theme);
                GameOverPopup gameOver = BuildEndless(canvasRt, newBest: false);
                GameOverPopup newBest = BuildEndless(canvasRt, newBest: true);

                SetRef(bootstrap, "levelCompletePopup", complete);
                SetRef(bootstrap, "levelFailPopup", fail);
                SetRef(bootstrap, "levelNoSpacePopup", noSpace);
                SetRef(bootstrap, "levelBombPopup", bomb);
                SetRef(bootstrap, "gameOverPopup", gameOver);
                SetRef(bootstrap, "newBestPopup", newBest);
                _log.AppendLine("  · Nối GameBootstrap: thắng → 30 · hết lá → 21 · bàn đầy / khối đôi hết chỗ → 25 · Endless → 22 / 23 (phá kỷ lục)");

                foreach (var p in new Component[] { complete, fail, noSpace, bomb, gameOver, newBest }) p.gameObject.SetActive(false);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B3", "Đã dựng 5 màn kết quả kiểu Velvet (30 / 21 / 25 / 22 / 23).\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B3", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        /// <summary>Figma 30 HOÀN THÀNH! — khung 574 (đỉnh y 371), ruy băng vàng, cúp 200 + tia sáng + confetti, 3 sao.</summary>
        private static LevelCompletePopup BuildComplete(RectTransform canvas)
        {
            const float h = 574f;
            var root = Root(canvas, CompleteName);
            var panel = Panel(root, h, 371f + h / 2f, Mood.Win, "complete.done", "HOÀN THÀNH!");
            TitleShadow(panel, TitleShadowWin, "Title Win");
            var (rays, confetti, hero) = HeroWithFx(panel, "Velvet/Hero/HeroTrophy", new Rect(115, -163, 200, 200), -253f, -253f); // bản sửa 2: cúp + hiệu ứng hạ 32 cho sát ruy băng

            var level = NewText("Màn", panel, "Màn 09", 31, 86, 368, 34, 24, TextGold); // bản sửa 2: chữ 19 → 24
            var stars = new List<Object>();
            foreach (var r in new[] { new Rect(101, 136, 68, 68), new Rect(173, 120, 84, 84), new Rect(261, 136, 68, 68) } /* bản sửa 2: tâm cụm sao = tâm khung 215 */)
            {
                var star = NewImage("Sao", panel, S("Velvet/Result/ResultStar_On"), r.x, r.y, r.width, r.height);
                CenterPivot(star.rectTransform);
                stars.Add(star.rectTransform);
            }

            Inset(panel, 31, 226, 368, 112);
            Row(panel, "Nhãn điểm", "result.score", 236, 20, TextBody);
            var score = NewText("Điểm", panel, "0", 215, 236, 160, 36, 24, Color.white);
            score.alignment = TextAlignmentOptions.MidlineRight;
            Row(panel, "Nhãn thưởng", "result.reward", 282, 20, TextBody);

            // Coin + "+20" canh phải (dài ra bên trái khi số lớn, vd L10 có rương); cả hàng nảy khi đếm xong
            var rewardRow = Place(NewUI("Hàng thưởng", panel), 225, 282, 150, 36);
            CenterPivot(rewardRow);
            var hl = rewardRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleRight;
            hl.spacing = 4f;
            hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = hl.childForceExpandHeight = false;
            var coin = NewImage("Coin", rewardRow, S("Velvet/Currency/CurrencyCoin"), 0, 0, 36, 36);
            var le = coin.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = le.preferredHeight = 36f;
            var reward = NewText("Thưởng", rewardRow, "+20", 0, 0, 40, 36, 24, TextGold);
            reward.alignment = TextAlignmentOptions.MidlineRight;

            Divider(panel, 354);
            var next = Btn(panel, ButtonKind.Primary, 53, 390, 324, 64, "btn.next_level", "MÀN TIẾP THEO");
            var home = Btn(panel, ButtonKind.Secondary, 53, 466, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<LevelCompletePopup>();
            SetRef(popup, "titleText", panel.Find("Tiêu đề").GetComponent<TextMeshProUGUI>());
            SetRef(popup, "scoreText", score);
            SetRef(popup, "rewardText", reward);
            SetRef(popup, "continueButton", next);
            SetRef(popup, "levelText", level);
            SetRefs(popup, "stars", stars);
            SetRef(popup, "homeButton", home);
            SetBool(popup, "inviteOnButton", false);
            AddFx(root, rays, confetti, hero);
            _log.AppendLine("  + " + CompleteName + " (Figma 30: 3 sao bật lần lượt, coin thưởng chỉ hiển thị, VỀ HOME → bảng chọn level)");
            return popup;
        }

        /// <summary>
        /// Figma 21 HẾT BÀI (bỏ dòng mẹo) — khung xám; 1 mục tiêu: cao 473, đỉnh y 418; mỗi mục tiêu thêm cao 56 quanh tâm
        /// (2 mục tiêu: đỉnh 390 như Figma).
        /// </summary>
        private static LevelFailPopup BuildFailCards(RectTransform canvas, UiTheme theme)
        {
            var root = Root(canvas, FailName);
            var panel = Panel(root, FailBaseHeight, 390f + (FailBaseHeight + GoalItemView.RowHeight) / 2f, Mood.Lose, "fail.title_cards", "HẾT BÀI");
            TitleShadow(panel, TitleShadowLose, "Title Lose");
            Hero(panel, "Velvet/Hero/HeroLose");

            var sub = NewText("Phụ đề", panel, "Màn 09 · Chưa hoàn thành", 31, 90, 368, 28, 19, TextFailSub);
            Localize(NewText("Nội dung", panel, "Bạn đã dùng hết lá trong deck", 31, 124, 368, 26, 18, TextBody), "fail.body_cards");
            var inset = Inset(panel, 31, 162, 368, 72);
            var goals = Place(NewUI("Mục tiêu", panel), 31, 168, GoalItemView.RowWidth, GoalItemView.RowHeight * 2);

            var lower = Place(NewUI("Khối nút", panel), 0, 0, 430, FailBaseHeight);
            Divider(lower, 252);
            var retry = Btn(lower, ButtonKind.Primary, 53, 289, 324, 64, "btn.restart", "CHƠI LẠI");
            var home = Btn(lower, ButtonKind.Secondary, 53, 365, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<LevelFailPopup>();
            SetRef(popup, "theme", theme);
            SetRef(popup, "titleText", null);
            SetRef(popup, "goalsRoot", goals);
            SetRef(popup, "retryButton", retry);
            SetRef(popup, "giveUpButton", home);
            SetEnum(popup, "goalStyle", (int)GoalItemView.Style.Row);
            SetRef(popup, "subtitleText", sub);
            SetRef(popup, "goalsInset", inset.rectTransform);
            SetRef(popup, "lowerBlock", lower);
            SetFloat(popup, "baseHeight", FailBaseHeight);
            _log.AppendLine("  + " + FailName + " (Figma 21: hàng mục tiêu ✗ / ✓, khung co theo số mục tiêu, bỏ dòng mẹo)");
            return popup;
        }

        /// <summary>Figma 25 HẾT CHỖ — khung xám 489, đỉnh y 373; 2 dòng chữ trong ô lõm.</summary>
        private static LevelFailPopup BuildFailSpace(RectTransform canvas, UiTheme theme)
        {
            const float h = 489f;
            var root = Root(canvas, NoSpaceName);
            var panel = Panel(root, h, 373f + h / 2f, Mood.Lose, "fail.title_space", "HẾT CHỖ");
            Hero(panel, "Velvet/Hero/HeroBoardFull");

            Inset(panel, 31, 104, 368, 146);
            var sub = NewText("Phụ đề", panel, "Màn 09 · Chưa hoàn thành", 31, 126, 368, 31, 21, TextBody);
            Localize(NewText("Nội dung", panel, "Bàn đã hết chỗ cho lá trên tay.", 31, 157, 368, 31, 21, TextBody), "fail.body_space");
            Divider(panel, 268);
            var retry = Btn(panel, ButtonKind.Primary, 53, 305, 324, 64, "btn.restart", "CHƠI LẠI");
            var home = Btn(panel, ButtonKind.Secondary, 53, 381, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<LevelFailPopup>();
            SetRef(popup, "theme", theme);
            SetRef(popup, "titleText", null);
            SetRef(popup, "goalsRoot", null);
            SetRef(popup, "retryButton", retry);
            SetRef(popup, "giveUpButton", home);
            SetRef(popup, "subtitleText", sub);
            _log.AppendLine("  + " + NoSpaceName + " (Figma 25: Level thua vì bàn đầy / khối đôi hết chỗ)");
            return popup;
        }

        /// <summary>Bước E5 — Figma 76 BOM NỔ: như 25 HẾT CHỖ (khung xám 489, đỉnh 373), hình bom vỡ, "Bom đã đếm về 0."</summary>
        private static LevelFailPopup BuildFailBomb(RectTransform canvas, UiTheme theme)
        {
            const float h = 489f;
            var root = Root(canvas, BombName);
            var panel = Panel(root, h, 373f + h / 2f, Mood.Lose, "fail.title_bomb", "BOM NỔ");
            Hero(panel, "Velvet/Hero/HeroBombLose");

            Inset(panel, 31, 104, 368, 146);
            var sub = NewText("Phụ đề", panel, "Màn 41 · Chưa hoàn thành", 31, 126, 368, 31, 21, TextBody);
            Localize(NewText("Nội dung", panel, "Bom đã đếm về 0.", 31, 157, 368, 31, 21, TextBody), "fail.body_bomb");
            Divider(panel, 268);
            var retry = Btn(panel, ButtonKind.Primary, 53, 305, 324, 64, "btn.restart", "CHƠI LẠI");
            var home = Btn(panel, ButtonKind.Secondary, 53, 381, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<LevelFailPopup>();
            SetRef(popup, "theme", theme);
            SetRef(popup, "titleText", null);
            SetRef(popup, "goalsRoot", null);
            SetRef(popup, "retryButton", retry);
            SetRef(popup, "giveUpButton", home);
            SetRef(popup, "subtitleText", sub);
            _log.AppendLine("  + " + BombName + " (Figma 76: Level thua vì bom đếm về 0)");
            return popup;
        }

        /// <summary>
        /// Figma 22 KẾT THÚC (khung vàng, ruy băng hồng) / 23 KỶ LỤC MỚI! (ruy băng vàng, vương miện + tia sáng + confetti,
        /// "Kỷ lục cũ") — khung 493, đỉnh y 371.
        /// </summary>
        private static GameOverPopup BuildEndless(RectTransform canvas, bool newBest)
        {
            const float h = 493f;
            string name = newBest ? NewBestName : GameOverName;
            var root = Root(canvas, name);
            var panel = newBest
                ? Panel(root, h, 371f + h / 2f, Mood.Win, "newbest.title", "KỶ LỤC MỚI!")
                : Panel(root, h, 371f + h / 2f, Mood.Neutral, "gameover.end", "KẾT THÚC");
            RectTransform rays = null, confetti = null, hero = null;
            if (newBest)
            {
                TitleShadow(panel, TitleShadowWin, "Title Win");
                (rays, confetti, hero) = HeroWithFx(panel, "Velvet/Hero/HeroRecord", new Rect(120, -150, 190, 190), -245f, -240f);
            }
            else
            {
                Hero(panel, "Velvet/Hero/HeroBoardFull");
            }

            Localize(NewText("Phụ đề", panel, newBest ? "Bạn vừa vượt thành tích trước" : "Không còn ô để đặt bài", 40, 104, 350, 32, 20, TextSub),
                newBest ? "newbest.sub" : "gameover.sub");
            Inset(panel, 31, 138, 368, 116);
            Row(panel, "Nhãn điểm", "result.score", 154, 21, TextLabel, 180, 34);
            var score = NewText("Điểm", panel, "0", 215, 154, 160, 37, 23, TextValue);
            score.alignment = TextAlignmentOptions.Right;
            Row(panel, "Nhãn kỷ lục", newBest ? "label.old_best" : "pause.best", 198, 21, TextLabel, 180, 34);
            var best = NewText("Kỷ lục", panel, "0", 215, 198, 160, 37, 23, TextValue);
            best.alignment = TextAlignmentOptions.Right;

            Divider(panel, 272);
            var again = Btn(panel, ButtonKind.Primary, 53, 309, 324, 64, "btn.restart", "CHƠI LẠI");
            var home = Btn(panel, ButtonKind.Secondary, 53, 385, 324, 56, "btn.home_v", "VỀ HOME");

            var popup = root.gameObject.AddComponent<GameOverPopup>();
            SetRef(popup, "scoreText", score);
            SetRef(popup, "scoreShadowText", null);
            SetRef(popup, "bestText", best);
            SetRef(popup, "newBestLabel", null);
            SetRef(popup, "playAgainButton", again);
            SetRef(popup, "homeButton", home);
            SetBool(popup, "showPreviousBest", newBest);
            SetBool(popup, "celebrate", newBest);
            if (newBest) AddFx(root, rays, confetti, hero);
            _log.AppendLine("  + " + name + (newBest
                ? " (Figma 23: Điểm / Kỷ lục cũ, nút CHƠI LẠI như bạn chốt)"
                : " (Figma 22: Endless hết chỗ, Điểm / Kỷ lục)"));
            return popup;
        }

        // ------------------------------------------------------------------ phần dùng chung

        /// <summary>Nhãn dòng canh trái trong ô lõm (x 55).</summary>
        private static void Row(RectTransform panel, string name, string key, float y, float size, Color color, float w = 160f, float h = 36f)
        {
            var t = NewText(name, panel, ViText(key), 55, y, w, h, size, color);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            Localize(t, key);
        }

        /// <summary>Chữ tiếng Việt lúc dựng (LocalizedLabel thay theo ngôn ngữ khi chạy).</summary>
        private static string ViText(string key)
        {
            switch (key)
            {
                case "result.score": return "Điểm";
                case "result.reward": return "Thưởng";
                case "label.old_best": return "Kỷ lục cũ";
                case "pause.best": return "Kỷ lục";
                default: return key;
            }
        }

        /// <summary>
        /// Hình minh hoạ + tia sáng 380 (tâm xoay ở giữa) + confetti 500×300 — đều nằm SAU khung, thứ tự Figma:
        /// tia sáng → confetti → hình minh hoạ. <paramref name="raysY"/> / <paramref name="confettiY"/> tính từ đỉnh khung.
        /// </summary>
        internal static (RectTransform rays, RectTransform confetti, RectTransform hero) HeroWithFx(RectTransform panel, string hero, Rect heroRect, float raysY, float confettiY)
        {
            var heroImg = NewImage("Hình minh hoạ", panel, S(hero), heroRect.x, heroRect.y, heroRect.width, heroRect.height);
            CenterPivot(heroImg.rectTransform); // phập phồng quanh tâm
            heroImg.transform.SetAsFirstSibling();
            var confetti = NewImage("Confetti", panel, S("Velvet/FX/FXConfetti"), -35, confettiY, 500, 300);
            confetti.transform.SetAsFirstSibling();
            var rays = NewImage("Tia sáng", panel, S("Velvet/FX/FXWinRays"), 25, raysY, 380, 380);
            CenterPivot(rays.rectTransform);
            rays.transform.SetAsFirstSibling();
            return (rays.rectTransform, confetti.rectTransform, heroImg.rectTransform);
        }

        private static void AddFx(RectTransform root, RectTransform rays, RectTransform confetti, RectTransform hero)
        {
            var fx = root.gameObject.AddComponent<PopupFx>();
            SetRef(fx, "rays", rays);
            SetRef(fx, "confetti", confetti);
            SetRef(fx, "hero", hero);
        }
    }
}

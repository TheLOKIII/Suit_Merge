using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Animation;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Hand;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước B1 (29/11): đổi giao diện MÀN CHƠI của scene Game sang Velvet theo Figma "46 · Gameplay" / "47 · Endless"
    /// (page Full Asset Velvet, khung 500×1080, toạ độ trên-trái). Luật chơi không đổi.
    /// - Dữ liệu: Velvet Cards.asset bật bố cục lá v4; UI.asset có font số hạng; scene dùng CardTheme / UiTheme Velvet
    ///   (FxTheme và SfxTheme giữ nguyên — âm thanh v2 gắn ở B4).
    /// - Dựng mới mọi thứ trong 1 gốc "Velvet · Giao diện" (chạy lại = xoá gốc rồi dựng lại); object cũ chỉ đổi chỗ / ẩn.
    /// - Scene Sandbox không bị đụng tới.
    /// Chạy lại sau mỗi lần "Cập nhật scene Game" (menu đó có thể đặt lại chỗ vài object cũ).
    /// </summary>
    public static class VelvetB1Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string Img = "Assets/_Game/Art/Images/";
        private const string VData = "Assets/_Game/Data/Themes/Velvet/";
        private const string PrefabDir = "Assets/_Game/Prefabs/Velvet";
        private const string CellPrefabPath = PrefabDir + "/Cell_Velvet.prefab";
        private const string FontPath = "Assets/_Game/Fonts/Baloo2-Bold SDF.asset";
        private const string MatDir = "Assets/_Game/Fonts/Velvet";
        private const string ShadowMatPath = MatDir + "/Baloo2 Velvet Shadow.mat";
        private const string RootName = "Velvet · Giao diện";

        // Figma tokens (Velvet)
        private static readonly Color Cream = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
        private static readonly Color NextLabelEdge = new Color32(0x3B, 0x0F, 0x5C, 0xF2); // Docs 128
        private static readonly Color Lilac = new Color32(0xE9, 0xD5, 0xFF, 0xFF);
        private static readonly Color Plum = new Color32(0x3B, 0x0F, 0x5C, 0xE6);
        private static readonly Color LockedIcon = new Color(0.62f, 0.6f, 0.66f, 0.8f);

        // Bàn 468 (Figma 46): ô 75, khe 6 → lề (468 − 5·75 − 4·6) / 2
        private const float BoardPadding = 34.5f;
        private const float BoardGap = 6f;
        private const float BoardCell = 75f;
        /// <summary>Lá 63 nằm giữa ô 75 (Figma: lá ở ô + 6).</summary>
        private const float CardInsetInCell = 6f / 75f;

        private static StringBuilder _log;
        private static TMP_FontAsset _font;
        private static Material _shadowMat;

        [MenuItem("Suit Merge/Velvet/B1 · Áp giao diện màn chơi (scene Game)", priority = 40)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet B1", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet B1] Áp giao diện màn chơi:\n");
            try
            {
                Directory.CreateDirectory(PrefabDir);
                Directory.CreateDirectory(MatDir);
                AssetDatabase.Refresh();

                _font = Load<TMP_FontAsset>(FontPath);
                var cards = Load<CardTheme>(VData + "Cards.asset");
                var ui = Load<UiTheme>(VData + "UI.asset");
                _shadowMat = ShadowMaterial();

                PrepareThemeData(cards, ui);
                CellView velvetCell = BuildCellPrefab(cards);
                SwapThemes(cards, ui);

                Transform frame = Find(null, "Canvas/DesignFrame");
                Transform hud = Find(frame, "Hud");
                var hudView = hud.GetComponent<HudView>();
                var levelHud = Object.FindAnyObjectByType<LevelHudView>(FindObjectsInactive.Include);
                if (hudView == null || levelHud == null) throw new Exception("Không tìm thấy HudView / LevelHudView trong scene.");

                Transform old = frame.Find(RootName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                RectTransform root = NewUI(RootName, frame);
                root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
                root.offsetMin = root.offsetMax = Vector2.zero;
                // Nằm sau bàn, tay, HUD gốc; trên lớp hạt nền (Animation phần 4) để hạt không trôi đè tấm HUD
                Transform ambient = frame.Find("Ambient");
                root.SetSiblingIndex(ambient != null ? ambient.GetSiblingIndex() + 1 : 0);

                SkinBackground();
                SkinBoard(frame, velvetCell);
                SkinHand(frame, root);
                var hudParts = BuildHud(root, hud, hudView, levelHud);
                SkinNext(root, hud, hudView);
                // Giữ Hand nằm ngay sau Hud (chứa ô KẾ TIẾP) để lá đang kéo không bị vẽ dưới lá kế tiếp,
                // đồng thời vẫn nằm dưới lớp Hướng dẫn / Fx / Popup.
                Transform handNode = frame.Find("Hand");
                if (handNode != null && hud != null && handNode.GetSiblingIndex() < hud.GetSiblingIndex())
                    handNode.SetSiblingIndex(hud.GetSiblingIndex());
                BuildDeck(root, levelHud, hudParts);
                BuildBoosters(root);
                HideOld(frame, hud, levelHud);
                BuildBombAlarm(frame); // Docs 132: báo bom sắp nổ (dưới màn vào màn khó)
                BuildHardBanner(frame); // Docs 124

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B1", "Đã áp giao diện Velvet cho màn chơi.\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B1", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ dữ liệu theme

        private static void PrepareThemeData(CardTheme cards, UiTheme ui)
        {
            if (!cards.v4Layout)
            {
                cards.v4Layout = true;
                EditorUtility.SetDirty(cards);
                _log.AppendLine("  + Velvet Cards.asset: bật bố cục lá v4");
            }
            if (ui.rankFont != cards.font)
            {
                ui.rankFont = cards.font;
                EditorUtility.SetDirty(ui);
                _log.AppendLine("  + Velvet UI.asset: font số hạng = " + (cards.font != null ? cards.font.name : "(trống)"));
            }
        }

        /// <summary>Prefab ô Velvet: cập nhật trực tiếp Cell_Velvet.prefab (giữ nguyên GUID), ô lõm / ô trống hẳn, lá 63 giữa ô 75.</summary>
        private static CellView BuildCellPrefab(CardTheme cards)
        {
            // Docs 136: mở và lưu đè trực tiếp trên Cell_Velvet.prefab (giữ nguyên GUID).
            if (!File.Exists(CellPrefabPath)) throw new Exception("Thiếu " + CellPrefabPath);
            var root = PrefabUtility.LoadPrefabContents(CellPrefabPath);
            try
            {
                var cell = root.GetComponent<CellView>();
                var so = new SerializedObject(cell);
                so.FindProperty("emptySprite").objectReferenceValue = S("Velvet/Game/GameCell_Empty");
                so.FindProperty("lockedSprite").objectReferenceValue = S("Velvet/Game/GameCell_Void");
                so.ApplyModifiedPropertiesWithoutUndo();
                var bg = so.FindProperty("background").objectReferenceValue as Image;
                if (bg != null)
                {
                    bg.sprite = S("Velvet/Game/GameCell_Empty");
                    bg.type = Image.Type.Simple;
                    bg.color = Color.white;
                }
                var card = so.FindProperty("cardView").objectReferenceValue as CardView;
                if (card != null)
                {
                    var rt = (RectTransform)card.transform;
                    rt.anchorMin = new Vector2(CardInsetInCell, CardInsetInCell);
                    rt.anchorMax = new Vector2(1f - CardInsetInCell, 1f - CardInsetInCell);
                    rt.offsetMin = rt.offsetMax = Vector2.zero;
                }
                foreach (var cv in root.GetComponentsInChildren<CardView>(true)) SetRef(cv, "theme", cards);
                PrefabUtility.SaveAsPrefabAsset(root, CellPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            _log.AppendLine("  + Prefab ô: " + CellPrefabPath);
            return Load<GameObject>(CellPrefabPath).GetComponent<CellView>();
        }

        /// <summary>Mọi tham chiếu CardTheme gốc trong scene → bản Velvet.</summary>
        private static void SwapThemes(CardTheme cards, UiTheme ui)
        {
            var map = new Dictionary<Object, Object>();
            var oldCards = AssetDatabase.LoadAssetAtPath<CardTheme>("Assets/_Game/Data/Themes/CardTheme.asset");
            if (oldCards != null) map[oldCards] = cards;

            int n = 0;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                var so = new SerializedObject(mb);
                var it = so.GetIterator();
                bool changed = false;
                while (it.Next(true))
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue != null
                        && map.TryGetValue(it.objectReferenceValue, out var rep))
                    {
                        it.objectReferenceValue = rep;
                        changed = true;
                        n++;
                    }
                if (changed) so.ApplyModifiedPropertiesWithoutUndo();
            }
            _log.AppendLine("  · Đổi " + n + " tham chiếu CardTheme / UiTheme sang Velvet");
        }

        // ------------------------------------------------------------------ bố cục (Figma 46)

        private static void SkinBackground()
        {
            var bgT = Find(null, "Canvas/Background");
            var bg = bgT.GetComponent<Image>();
            bg.sprite = S("Velvet/Game/GameBackground");
            bg.color = Color.white;
            bg.type = Image.Type.Simple;
            bg.preserveAspect = false;
            var fit = bgT.GetComponent<AspectRatioFitter>();
            if (fit == null) fit = bgT.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 1080f / 2340f;
            _log.AppendLine("  · Nền màn chơi (phủ kín màn hình, giữ tỉ lệ)");
        }

        private static void SkinBoard(Transform frame, CellView velvetCell)
        {
            var board = Find(frame, "Board");
            Place(board, 16, 200, 468, 468);
            var img = board.GetComponent<Image>();
            img.sprite = S("Velvet/Game/GameBoardPanel");
            img.color = Color.white;
            Sliced(img);

            var view = board.GetComponent<BoardView>();
            var so = new SerializedObject(view);
            so.FindProperty("padding").floatValue = BoardPadding;
            so.FindProperty("gap").floatValue = BoardGap;
            so.FindProperty("cellSize").floatValue = BoardCell;
            so.FindProperty("cellPrefab").objectReferenceValue = velvetCell;
            so.ApplyModifiedPropertiesWithoutUndo();

            // 25 ô cũ → ô Velvet
            var cellRoot = so.FindProperty("cellRoot").objectReferenceValue as RectTransform;
            if (cellRoot == null) cellRoot = (RectTransform)board;
            foreach (var c in cellRoot.GetComponentsInChildren<CellView>(true)) Object.DestroyImmediate(c.gameObject);
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                {
                    var cell = (GameObject)PrefabUtility.InstantiatePrefab(velvetCell.gameObject, cellRoot);
                    cell.name = $"Cell {r},{c}";
                    view.PlaceCell((RectTransform)cell.transform, r, c);
                }
            _log.AppendLine("  · Bàn 468×468, ô 75, khe 6, 25 ô Velvet (bàn nhỏ hơn tự căn giữa; ô không đặt được không vẽ)");
        }

        private static void SkinHand(Transform frame, Transform root)
        {
            var stationImg = NewImage("Khay tay", root, S("Velvet/Game/GameHandStation"), 22, 709, 332, 137, sliced: true);
            CenterPivot(stationImg.rectTransform); // khay co giãn quanh tâm theo khối đôi (phương án A)
            var hand = Find(frame, "Hand");
            Place(hand, 145, 732, 86, 86);
            var f = hand.Find("Frame");
            if (f != null)
            {
                var fi = f.GetComponent<Image>();
                if (fi != null) fi.enabled = false;
            }
            var view = hand.GetComponent<HandView>();
            var so = new SerializedObject(view);
            var card = so.FindProperty("cardView").objectReferenceValue as CardView;
            if (card != null)
            {
                var rt = (RectTransform)card.transform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                rt.localScale = Vector3.one;
            }
            so.FindProperty("pairScale").floatValue = 0.7f;
            so.FindProperty("hidePairFrame").boolValue = true;
            so.FindProperty("verticalShift").floatValue = 0f;
            so.FindProperty("rotateArrowOverride").objectReferenceValue = S("Velvet/FX/FXRotateArc");
            so.FindProperty("station").objectReferenceValue = stationImg.rectTransform;
            so.FindProperty("stationSingle").vector2Value = new Vector2(332f, 137f);
            so.FindProperty("stationPairH").vector2Value = new Vector2(332f, 176f);
            so.FindProperty("stationPairV").vector2Value = new Vector2(220f, 190f);
            so.ApplyModifiedPropertiesWithoutUndo();
            Hide(frame.Find("Hint")); // Figma không có dòng "Kéo thả vào ô trống"
            _log.AppendLine("  · Khay tay 332×137, lá 86; khối đôi thu 0,7 — khay co giãn (ngang 332×176, dọc 220×190), mũi tên vòng vàng trong khay; ẩn dòng chữ dưới khay");
        }

        private struct HudParts
        {
            public List<GameObject> LevelOnly;
            public List<GameObject> EndlessOnly;
            public ScoreBarView Bar;
        }

        private static HudParts BuildHud(Transform root, Transform hud, HudView hudView, LevelHudView levelHud)
        {
            var parts = new HudParts { LevelOnly = new List<GameObject>(), EndlessOnly = new List<GameObject>() };
            NewImage("Tấm HUD", root, S("Velvet/Game/GameHudPanel"), 16, 30, 468, 94, sliced: true);

            // Ô 1: MÀN 09 · (Endless) CHẾ ĐỘ ∞
            var chip1 = Chip(root, "Ô MÀN", 29);
            parts.LevelOnly.Add(Label(chip1, "Nhãn MÀN", "hud.chip_level", "MÀN").gameObject);
            parts.EndlessOnly.Add(Label(chip1, "Nhãn CHẾ ĐỘ", "hud.chip_mode", "CHẾ ĐỘ").gameObject);
            var levelNumber = Value(chip1, "Số màn", "01");
            parts.LevelOnly.Add(levelNumber.gameObject);
            HardSkulls(chip1, levelHud); // Docs 124
            parts.EndlessOnly.Add(Value(chip1, "Vô tận", "∞").gameObject);

            // Ô 2: ĐIỂM (cả 2 chế độ)
            var chip2 = Chip(root, "Ô ĐIỂM", 180);
            Label(chip2, "Nhãn ĐIỂM", "hud.chip_score", "ĐIỂM");
            var score = Value(chip2, "Điểm", "0");

            // Ô 3: MỤC TIÊU (icon + 0 / 1) · (Endless) KỶ LỤC
            var chip3 = Chip(root, "Ô MỤC TIÊU", 331);
            parts.LevelOnly.Add(Label(chip3, "Nhãn MỤC TIÊU", "hud.chip_goal", "MỤC TIÊU").gameObject);
            parts.EndlessOnly.Add(Label(chip3, "Nhãn KỶ LỤC", "hud.chip_best", "KỶ LỤC").gameObject);
            var best = Value(chip3, "Kỷ lục", "0");
            var goals = Place(NewUI("Mục tiêu", chip3), 0, 18, 140, 40);
            var row = goals.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 6f;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            parts.LevelOnly.Add(goals.gameObject);

            // Thanh điểm + ngôi sao mốc
            var barRoot = Place(NewUI("Thanh điểm", root), 26, 132, 384, 46);
            NewImage("Nền", barRoot, S("Velvet/Game/GameGoalBar_Track"), 0, 8, 360, 30, sliced: true);
            var fill = NewImage("Phần đầy", barRoot, S("Velvet/Game/GameGoalBar_Fill"), 0, 8, 160, 30, sliced: true);
            var barText = NewText("Điểm / mức", barRoot, "0 / 0", 0, 9, 340, 26, 16, Color.white);
            barText.fontSharedMaterial = _shadowMat;
            var star = NewImage("Ngôi sao", barRoot, S("Velvet/Game/GameGoalStar"), 338, 0, 46, 46);
            CenterPivot(star.rectTransform);
            var bar = barRoot.gameObject.AddComponent<ScoreBarView>();
            SetRef(bar, "fill", fill.rectTransform);
            SetFloat(bar, "fullWidth", 360f);
            SetFloat(bar, "minWidth", 32f);
            SetRef(bar, "label", barText);
            SetRef(bar, "star", star.rectTransform);
            parts.Bar = bar;

            // Nút tạm dừng: dùng lại nút MENU cũ (giữ nguyên chức năng + hiệu ứng nhún)
            var menu = Find(hud, "MenuButton");
            Place(menu, 418, 124, 64, 64);
            var mi = menu.GetComponent<Image>();
            mi.sprite = S("Velvet/Game/GamePauseButton_Normal");
            mi.type = Image.Type.Simple;
            mi.preserveAspect = true;
            mi.color = Color.white;
            var btn = menu.GetComponent<Button>();
            if (btn != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                var st = btn.spriteState;
                st.pressedSprite = S("Velvet/Game/GamePauseButton_Pressed");
                btn.spriteState = st;
            }
            var lbl = menu.Find("Label");
            if (lbl != null) lbl.gameObject.SetActive(false);

            // Nối HudView
            SetRef(hudView, "scoreText", score);
            SetRef(hudView, "scoreShadowText", null);
            SetRef(hudView, "bestText", best);
            SetRef(hudView, "coinText", null);
            SetRef(hudView, "scoreBar", bar);
            SetBool(hudView, "scoreInLevel", true);
            SetBool(hudView, "bestNumberOnly", true);
            SetBool(hudView, "groupDigits", true);
            SetArray(hudView, "endlessOnly", parts.EndlessOnly);
            SetFloat(hudView, "pairNextScale", 0.55f);

            // Nối LevelHudView
            SetRef(levelHud, "levelText", null);
            SetRef(levelHud, "levelNumberText", levelNumber);
            SetRef(levelHud, "goalsRoot", goals);
            SetRef(levelHud, "scoreBar", bar);
            SetEnum(levelHud, "goalStyle", (int)GoalItemView.Style.Chip);

            _log.AppendLine("  · HUD 3 ô (MÀN / ĐIỂM / MỤC TIÊU — Endless: CHẾ ĐỘ ∞ / ĐIỂM / KỶ LỤC), thanh điểm + ngôi sao, nút tạm dừng tròn");
            return parts;
        }

        private static void SkinNext(Transform root, Transform hud, HudView hudView)
        {
            NewImage("Khung kế tiếp", root, S("Velvet/Game/GameNextSlot"), 384, 749, 84, 84);
            var up = Find(hud, "UpNext");
            Place(up, 384, 749, 84, 84);
            foreach (Transform c in up)
            {
                if (c.GetComponent<MiniCardView>() != null)
                {
                    var rt = (RectTransform)c;
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = new Vector2(62, 62);
                    rt.localScale = Vector3.one;
                }
                else if (c.name == "Label")
                {
                    Place(c, -6, -36, 96, 22);
                    var t = c.GetComponent<TextMeshProUGUI>();
                    if (t != null)
                    {
                        // Docs 128 (bạn chốt): chữ kem 16 viền + bóng tím đậm (theme đổi màu viền qua AppSkin) — trước tím nhạt 14 chìm vào nền bàn
                        Style(t, 16, Cream);
                        t.fontSharedMaterial = VelvetPopupKit.OutlineMat("Next Label", NextLabelEdge, 0.2f, NextLabelEdge);
                    }
                    var loc = c.GetComponent<LocalizedLabel>();
                    if (loc == null) loc = c.gameObject.AddComponent<LocalizedLabel>();
                    SetString(loc, "key", "hud.next");
                    if (t != null) t.text = "KẾ TIẾP";
                }
            }
            _log.AppendLine("  · Ô KẾ TIẾP 84×84, lá 62 (khối đôi thu 0,55 cho vừa khung)");
        }

        private static void BuildDeck(Transform root, LevelHudView levelHud, HudParts parts)
        {
            var icon = NewImage("Bộ bài · icon", root, S("Velvet/Game/GameDeckStack"), 386, 836, 36, 36);
            var number = NewText("Bộ bài · số", root, "0", 424, 836, 48, 36, 22, Color.white);
            number.alignment = TextAlignmentOptions.Left;
            number.fontSharedMaterial = _shadowMat;
            parts.LevelOnly.Add(icon.gameObject);
            parts.LevelOnly.Add(number.gameObject);
            SetRef(levelHud, "deckText", number);
            SetArray(levelHud, "levelOnly", parts.LevelOnly);
            _log.AppendLine("  · Ô BỘ BÀI dưới KẾ TIẾP (chồng lá + số; còn ≤ 3 lá thì số đỏ, đập nhịp)");
        }

        /// <summary>Hàng 4 booster: chưa có luật (bước D) → cả 4 ô đều khoá, ghi màn mở.</summary>
        private static void BuildBoosters(Transform root)
        {
            var bar = Place(NewUI("Thanh booster (khoá)", root), 0, 0, 500, 1080);
            string[] icon = { "Undo", "Swap", "Hammer", "Joker" };
            string[] unlock = { "L4", "L12", "L18", "L23" };
            for (int i = 0; i < 4; i++)
            {
                float x = 31 + 112 * i;
                NewImage("Ô " + icon[i], bar, S("Velvet/Game/GameBoosterTile_Disabled"), x, 874, 102, 102);
                // Figma: icon booster đang khoá mờ và ngả xám
                NewImage("Icon " + icon[i], bar, S("Velvet/Booster/BoosterIcon_" + icon[i]), x + 19, 891, 64, 64).color = LockedIcon;
                NewImage("Khoá " + icon[i], bar, S("Velvet/Game/GameBadgeLock"), x + 75, 876, 28, 28);
                var t = NewText("Mở ở " + unlock[i], bar, unlock[i], x, 944, 102, 30, 20, Color.white);
                t.fontSharedMaterial = _shadowMat;
            }
            _log.AppendLine("  · Thanh 4 booster: cả 4 ô khoá (L4 / L12 / L18 / L23) — bật ở bước D");
        }

        /// <summary>Ẩn phần HUD cũ không còn dùng (không xoá — vẫn ở trong scene).</summary>
        private static void HideOld(Transform frame, Transform hud, LevelHudView levelHud)
        {
            foreach (string n in new[] { "Score", "Best", "Coins" })
            {
                var t = hud.Find(n);
                if (t != null) t.gameObject.SetActive(false);
            }
            foreach (string n in new[] { "LevelTitle", "Objective", "Deck" })
            {
                var t = levelHud.transform.Find(n);
                if (t != null) t.gameObject.SetActive(false);
            }
            _log.AppendLine("  · Ẩn HUD cũ: điểm, kỷ lục, coin, LEVEL N, khung MỤC TIÊU, BỘ BÀI (không xoá)");
        }

        // ------------------------------------------------------------------ dựng UI

        private static RectTransform Chip(Transform root, string name, float x)
        {
            var c = Place(NewUI(name, root), x, 50, 140, 56);
            var img = c.gameObject.AddComponent<Image>();
            img.sprite = S("Velvet/Game/GameHudChip");
            img.raycastTarget = false;
            Sliced(img);
            return c;
        }

        /// <summary>Nhãn 15 kem ở đỉnh ô (Figma y 53 → trong ô 3), hộp rộng 144 căn giữa.</summary>
        private static TextMeshProUGUI Label(Transform chip, string name, string key, string vi)
        {
            var t = NewText(name, chip, vi, -2, 3, 144, 24, 15, Cream);
            var loc = t.gameObject.AddComponent<LocalizedLabel>();
            SetString(loc, "key", key);
            return t;
        }

        /// <summary>Số 25 kem (Figma y 70 → trong ô 20), hộp 144×40.</summary>
        private static TextMeshProUGUI Value(Transform chip, string name, string text) =>
            NewText(name, chip, text, -2, 20, 144, 40, 25, Cream);

        private static T Load<T>(string path) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) throw new Exception("Thiếu " + path);
            return a;
        }

        private static Sprite S(string rel) => Load<Sprite>(Img + rel + ".png");

        private static Transform Find(Transform root, string path)
        {
            Transform t = null;
            if (root == null)
            {
                string first = path.Split('/')[0];
                foreach (var go in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                    if (go.name == first)
                    {
                        t = path.Length > first.Length ? go.transform.Find(path.Substring(first.Length + 1)) : go.transform;
                        break;
                    }
            }
            else t = root.Find(path);
            if (t == null) throw new Exception("Không tìm thấy " + path);
            return t;
        }

        /// <summary>Đặt rect theo toạ độ Figma (trên-trái) trong cha phủ kín khung 500×1080 (hoặc trong ô chứa).</summary>
        // ------------------------------------------------------------------ Docs 124: màn KHÓ / RẤT KHÓ

        /// <summary>3 đầu lâu 26 trên đỉnh ô MÀN (con của ô → bay theo màn vào level); LevelHudView bật 1 (KHÓ) / 3 (RẤT KHÓ) và tô màu ô.</summary>
        private static void HardSkulls(RectTransform chip, LevelHudView levelHud)
        {
            var skulls = new List<Object>();
            float[] xs = { 26, 55, 88 }; // cái giữa 30 căn giữa ô 140, 2 bên 26
            for (int i = 0; i < 3; i++)
            {
                float size = i == 1 ? 30 : 26;
                var sk = NewImage("Đầu lâu " + (i + 1), chip, S("Velvet/UI/UIIconSkull"), xs[i], i == 1 ? -24 : -18, size, size);
                sk.gameObject.SetActive(false);
                skulls.Add(sk.gameObject);
            }
            VelvetPopupKit.SetRefs(levelHud, "hardSkulls", skulls);
            SetRef(levelHud, "levelChip", chip.GetComponent<Image>());
        }

        /// <summary>
        /// Docs 126: màn vào màn KHÓ / RẤT KHÓ (thay băng chữ Docs 124) — tối màn + viền màn hình, dải sọc 2 nửa full ngang,
        /// vòm + đầu lâu to (mắt đảo) + 2 đầu lâu nhỏ, chữ KHÓ! to, nháy đỏ. Trên bàn / tay / HUD, dưới popup; ẩn sẵn.
        /// </summary>
        private static void BuildHardBanner(Transform frame)
        {
            foreach (string n in new[] { BannerName, OldBannerName })
            {
                Transform old = frame.Find(n);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            var holder = Stretch(NewUI(BannerName, frame));
            holder.SetAsLastSibling();
            var root = Stretch(NewUI("Lớp hiệu ứng", holder));

            var dim = Stretch(NewUI("Tối màn", root)).gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0f);
            dim.raycastTarget = true; // chặn chạm trong lúc chạy
            var vignette = Stretch(NewUI("Viền màn", root)).gameObject.AddComponent<Image>();
            vignette.sprite = S("Velvet/UI/HardVignette");
            vignette.color = new Color(1f, 0.16f, 0.2f, 0f);
            vignette.raycastTarget = false;

            // sân khấu: tâm dải ở giữa khung (y 500 từ trên)
            var stage = Centered(NewUI("Sân khấu", root), 0f, 540f - 500f, 500f, 420f);
            var dome = Centered(NewUI("Vòm", stage), 0f, 82f - 28f + 153f / 2f, 270f, 153f).gameObject.AddComponent<Image>();
            dome.sprite = S("Velvet/UI/HardDomeRed");
            dome.raycastTarget = false;
            var pupils = new List<Object>();
            var sides = new List<Object>();
            for (int i = 0; i < 2; i++)
            {
                var side = SkullWithPupils(i == 0 ? "Đầu lâu trái" : "Đầu lâu phải", stage, i == 0 ? -168f : 168f, 82f + 26f, 96f, pupils);
                side.localRotation = Quaternion.Euler(0f, 0f, i == 0 ? 12f : -12f);
                sides.Add(side);
            }
            var big = SkullWithPupils("Đầu lâu to", stage, 0f, 82f + 62f, 170f, pupils);

            var stripes = new List<Object>();
            RectTransform left = BandHalf("Nửa trái", stage, true, stripes);
            RectTransform right = BandHalf("Nửa phải", stage, false, stripes);

            Material red = VelvetPopupKit.NamedShadow("Button Danger", VelvetPopupKit.ShadowDanger);
            Material purple = VelvetPopupKit.NamedShadow("Button VeryHard", VelvetPopupKit.ShadowVeryHard);
            var title = NewText("Chữ KHÓ", stage, "KHÓ!", 0, 0, 500, 84, 60, Color.white);
            Centered(title.rectTransform, 0f, 14f, 500f, 84f);
            title.fontSharedMaterial = red;
            var bonus = NewText("Thưởng", stage, "Thưởng coin ×2", 0, 0, 500, 36, 24, Cream);
            Centered(bonus.rectTransform, 0f, -46f, 500f, 36f);
            bonus.fontSharedMaterial = red;

            var flash = Stretch(NewUI("Nháy đỏ", root)).gameObject.AddComponent<Image>();
            flash.color = new Color(1f, 0.1f, 0.12f, 0f);
            flash.raycastTarget = false;

            var view = holder.gameObject.AddComponent<HardLevelBanner>();
            SetRef(view, "root", root);
            SetRef(view, "dim", dim);
            SetRef(view, "vignette", vignette);
            SetRef(view, "flash", flash);
            SetRef(view, "stage", stage);
            SetRef(view, "leftHalf", left);
            SetRef(view, "rightHalf", right);
            VelvetPopupKit.SetRefs(view, "stripes", stripes);
            VelvetPopupKit.SetRefs(view, "stripeSprites", new List<Object> { null, S("Velvet/UI/HardBandStripeRed"), S("Velvet/UI/HardBandStripePurple") });
            SetRef(view, "dome", dome);
            VelvetPopupKit.SetRefs(view, "domeSprites", new List<Object> { null, S("Velvet/UI/HardDomeRed"), S("Velvet/UI/HardDomePurple") });
            SetRef(view, "bigSkull", big);
            VelvetPopupKit.SetRefs(view, "sideSkulls", sides);
            VelvetPopupKit.SetRefs(view, "pupils", pupils);
            SetRef(view, "title", title);
            SetRef(view, "bonus", bonus);
            VelvetPopupKit.SetRefs(view, "textMats", new List<Object> { null, red, purple });
            root.gameObject.SetActive(false);
            var boot = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
            if (boot == null) throw new Exception("Không tìm thấy GameBootstrap trong scene.");
            SetRef(boot, "hardLevelBanner", view);
            _log.AppendLine("  · Docs 126: màn vào màn KHÓ / RẤT KHÓ (dải sọc, vòm, đầu lâu to) + 3 đầu lâu trên ô MÀN");
        }

        /// <summary>
        /// Docs 132: báo bom sắp nổ — viền màn hình đỏ (ảnh HardVignette, ẩn sẵn) + BombAlarm (tích tắc liên tục khi bom ≤ 2,
        /// bom còn 1: viền nhấp nháy + lá rung). Trên bàn / tay / HUD, dưới màn vào màn khó và popup.
        /// </summary>
        private static void BuildBombAlarm(Transform frame)
        {
            Transform old = frame.Find(BombAlarmName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var holder = Stretch(NewUI(BombAlarmName, frame));
            holder.SetAsLastSibling();
            var vignette = Stretch(NewUI("Viền đỏ", holder)).gameObject.AddComponent<Image>();
            vignette.sprite = S("Velvet/UI/HardVignette");
            vignette.color = new Color(1f, 0.13f, 0.12f, 0f);
            vignette.raycastTarget = false;
            vignette.enabled = false;
            var alarm = holder.gameObject.AddComponent<BombAlarm>();
            var board = Object.FindAnyObjectByType<BoardView>(FindObjectsInactive.Include);
            if (board == null) throw new Exception("Không tìm thấy BoardView trong scene.");
            SetRef(alarm, "boardView", board);
            SetRef(alarm, "eventPlayer", Object.FindAnyObjectByType<EventPlayer>(FindObjectsInactive.Include));
            SetRef(alarm, "vignette", vignette);
            _log.AppendLine("  · Docs 132: báo bom sắp nổ (tích tắc liên tục, viền đỏ, lá rung)");
        }

        private const string BombAlarmName = "Báo bom sắp nổ (Docs 132)";

        /// <summary>Nửa dải sọc 640×164 (cắt bằng RectMask2D): sọc Tiled rộng thêm 1 chu kỳ để chạy chéo + viền trên / dưới.</summary>
        private static RectTransform BandHalf(string name, RectTransform stage, bool left, List<Object> stripes)
        {
            var half = NewUI(name, stage);
            half.anchorMin = half.anchorMax = new Vector2(0.5f, 0.5f);
            half.pivot = new Vector2(left ? 1f : 0f, 0.5f);
            half.anchoredPosition = Vector2.zero;
            half.sizeDelta = new Vector2(BandHalfWidth, BandHeight);
            half.gameObject.AddComponent<RectMask2D>();
            var stripe = NewUI("Sọc", half).gameObject.AddComponent<Image>();
            var srt = stripe.rectTransform;
            srt.anchorMin = srt.anchorMax = new Vector2(0f, 0.5f);
            srt.pivot = new Vector2(0f, 0.5f);
            srt.anchoredPosition = new Vector2(-BandPeriod, 0f);
            srt.sizeDelta = new Vector2(BandHalfWidth + BandPeriod * 2f, BandHeight - 14f);
            stripe.sprite = S("Velvet/UI/HardBandStripeRed");
            stripe.type = Image.Type.Tiled;
            stripe.raycastTarget = false;
            stripes.Add(stripe);
            for (int i = 0; i < 2; i++)
            {
                var e = NewUI(i == 0 ? "Viền trên" : "Viền dưới", half).gameObject.AddComponent<Image>();
                var ert = e.rectTransform;
                ert.anchorMin = new Vector2(0f, i == 0 ? 1f : 0f);
                ert.anchorMax = new Vector2(1f, i == 0 ? 1f : 0f);
                ert.pivot = new Vector2(0.5f, i == 0 ? 1f : 0f);
                ert.anchoredPosition = Vector2.zero;
                ert.sizeDelta = new Vector2(0f, 14f);
                e.sprite = S("Velvet/UI/HardBandEdge");
                e.raycastTarget = false;
            }
            return half;
        }

        /// <summary>Đầu lâu to (hốc mắt trống) + 2 con ngươi đảo; trả RectTransform đầu lâu.</summary>
        private static RectTransform SkullWithPupils(string name, RectTransform parent, float x, float y, float size, List<Object> pupils)
        {
            var img = NewUI(name, parent).gameObject.AddComponent<Image>();
            img.sprite = S("Velvet/UI/HardSkullBig");
            img.raycastTarget = false;
            img.preserveAspect = true;
            var rt = Centered(img.rectTransform, x, y, size, size);
            float k = size / 96f; // lưới vẽ 96: hốc mắt tâm (33, 44) / (63, 44), tâm sọ (48, 48)
            for (int i = 0; i < 2; i++)
            {
                var p = NewUI(i == 0 ? "Con ngươi trái" : "Con ngươi phải", rt).gameObject.AddComponent<Image>();
                p.sprite = S("Velvet/UI/HardSkullPupil");
                p.raycastTarget = false;
                Centered(p.rectTransform, (i == 0 ? -15f : 15f) * k, 4f * k, 13f * k, 13f * k);
                pupils.Add(p.rectTransform);
            }
            return rt;
        }

        private static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>Neo giữa cha, tâm xoay giữa; (x, y) = lệch từ tâm cha (y lên trên).</summary>
        private static RectTransform Centered(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            rt.localScale = Vector3.one;
            return rt;
        }

        private const float BandHalfWidth = 640f, BandHeight = 164f, BandPeriod = 128f;
        private const string BannerName = "Màn vào màn khó (Docs 126)";
        private const string OldBannerName = "Băng màn khó (Docs 124)";

        private static RectTransform Place(Transform t, float x, float y, float w, float h)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
            return rt;
        }

        /// <summary>Đổi tâm xoay về giữa mà không xê dịch hình (để nảy quanh tâm).</summary>
        private static void CenterPivot(RectTransform rt)
        {
            Vector2 size = rt.sizeDelta;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition += new Vector2(size.x / 2f, -size.y / 2f);
        }

        private static RectTransform NewUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static Image NewImage(string name, Transform parent, Sprite sprite, float x, float y, float w, float h, bool sliced = false)
        {
            var rt = Place(NewUI(name, parent), x, y, w, h);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            img.type = Image.Type.Simple;
            img.preserveAspect = !sliced;
            return sliced ? Sliced(img) : img;
        }

        /// <summary>Ảnh xuất @2x (PPU 200) → viền 9-slice hiện đúng 1/2 số px trên canvas 100 px/unit.</summary>
        private static Image Sliced(Image img)
        {
            img.type = Image.Type.Sliced;
            img.preserveAspect = false;
            if (img.sprite != null) img.pixelsPerUnitMultiplier = VelvetPopupKit.SliceMultiplier(img.sprite, img.rectTransform.sizeDelta);
            return img;
        }

        private static TextMeshProUGUI NewText(string name, Transform parent, string text, float x, float y, float w, float h, float size, Color color)
        {
            var rt = Place(NewUI(name, parent), x, y, w, h);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            Style(t, size, color);
            t.text = text;
            return t;
        }

        private static void Style(TextMeshProUGUI t, float size, Color color)
        {
            t.font = _font;
            t.fontSize = size;
            t.enableAutoSizing = false;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
        }

        /// <summary>Chữ trắng có bóng tím đậm phía dưới (Figma: text-shadow 0 2px #3B0F5C 90%).</summary>
        private static Material ShadowMaterial()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(ShadowMatPath);
            if (m == null)
            {
                m = new Material(_font.material) { name = "Baloo2 Velvet Shadow" };
                AssetDatabase.CreateAsset(m, ShadowMatPath);
                _log.AppendLine("  + " + ShadowMatPath);
            }
            m.EnableKeyword("UNDERLAY_ON");
            m.SetColor("_UnderlayColor", Plum);
            m.SetFloat("_UnderlayOffsetX", 0f);
            m.SetFloat("_UnderlayOffsetY", -0.6f);
            m.SetFloat("_UnderlayDilate", 0.1f);
            m.SetFloat("_UnderlaySoftness", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void Hide(Transform t)
        {
            if (t == null) return;
            var cg = t.GetComponent<CanvasGroup>();
            if (cg == null) cg = t.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            cg.interactable = false;
        }

        private static SerializedProperty Prop(SerializedObject so, string name)
        {
            var p = so.FindProperty(name);
            if (p == null) throw new Exception($"Không có trường \"{name}\" trong {so.targetObject.GetType().Name}");
            return p;
        }

        private static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEnum(Object target, string field, int value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).enumValueIndex = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string field, string value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, List<GameObject> items)
        {
            var so = new SerializedObject(target);
            var p = Prop(so, field);
            p.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SuitMerge.View.Localization;
using SuitMerge.App;
using SuitMerge.View.Animation;
using SuitMerge.View.Home;
using SuitMerge.View.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static SuitMerge.EditorTools.VelvetPopupKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K1 (30/11): khung tổng thể 3 scene Loading → Home → Game.
    /// 1. Scene Game: xoá 8 popup cũ ẩn (đã có bản Velvet), bảng chọn level, Cài đặt (chuyển sang Home), công cụ MockupPreview.
    /// 2. Dựng scene Loading (Figma 01) và Home (Figma 02 + 04 Trước màn + 70 Hồ sơ + 05/71 Cài đặt + công cụ chọn level thử).
    /// 3. Build Settings: Loading → Home → Game.
    /// Chạy lại = dựng lại 2 scene mới từ đầu (scene Game chỉ xoá phần thừa, không đụng phần khác).
    /// </summary>
    public static class VelvetK1Builder
    {
        private const string ScenesDir = "Assets/_Game/Scenes/";
        private const string GamePath = ScenesDir + "Game.unity";
        private const string LoadingPath = ScenesDir + "Loading.unity";
        private const string HomePath = ScenesDir + "Home.unity";
        private const string LevelsDir = "Assets/_Game/Data/Levels";
        private const string UiThemePath = "Assets/_Game/Data/Themes/Velvet/UI.asset";

        private static readonly Color CameraColor = new Color32(0x2A, 0x0E, 0x45, 0xFF);
        private static readonly Color ShadowPurple = new Color32(0x3B, 0x0F, 0x5C, 0xE6);
        private static readonly Color ShadowGreen = new Color32(0x0C, 0x45, 0x18, 0xE6);
        private static readonly Color ShadowBrown = new Color32(0x6A, 0x35, 0x00, 0xE6);
        private static readonly Color GuestText = new Color32(0xE9, 0xD5, 0xFF, 0xFF);
        private static readonly Color PlaySubText = new Color32(0xEF, 0xFF, 0xE6, 0xFF);
        private static readonly Color VersionText = new Color32(0xB7, 0x9B, 0xC2, 0xFF);
        private static readonly Color GoalSubText = new Color32(0xE3, 0xCC, 0xF2, 0xFF);
        private static readonly Color CountText = new Color32(0xFF, 0xC8, 0x3D, 0xFF);

        /// <summary>Popup cũ ẩn trong scene Game (đã có bản Velvet) + phần đã chuyển sang Home.</summary>
        private static readonly string[] GameLeftovers =
        {
            "GameOverPopup (cũ – không dùng)", "PausePopup (cũ – không dùng)", "GameOverPopup (Figma)", "PausePopup (Figma)",
            "LevelCompletePopup", "LevelFailPopup", "SettingsPopup", "UnlockPopup",
            "LevelSelectPopup", VelvetB4Builder.SettingsName, VelvetB4Builder.LanguageName, "MockupPreview"
        };

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Khung/K1 · Loading + Home (+ dọn scene Game)", priority = 30)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Khung K1", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            _log = new StringBuilder("[Khung K1] Loading + Home:\n");
            try
            {
                CleanGameScene();
                BuildLoading();
                BuildHome();
                SetBuildScenes();
                AssetDatabase.SaveAssets();
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch)
                    EditorUtility.DisplayDialog("Khung K1",
                        "Đã dựng scene Loading + Home và dọn scene Game.\nMở scene Loading rồi bấm Play để đi hết luồng. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Khung K1", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ 1. Scene Game

        private static void CleanGameScene()
        {
            var scene = EditorSceneManager.OpenScene(GamePath, OpenSceneMode.Single);
            var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
            if (bootstrap == null) throw new Exception("Scene Game thiếu GameBootstrap.");

            // Bước C3: màn chơi nạp đủ mọi file level (L11–L13 mới) — trước chỉ menu "Cập nhật scene Game" gán danh sách này
            List<Object> levels = LevelFiles();
            SetRefs(bootstrap, "levelFiles", levels);
            _log.AppendLine($"  · Scene Game: GameBootstrap.levelFiles = {levels.Count} file level");

            // GameBootstrap phải trỏ bản Velvet trước khi xoá bản cũ
            Rewire(bootstrap, "pausePopup", "PausePopup (Velvet)");
            Rewire(bootstrap, "gameOverPopup", "GameOverPopup (Velvet)");
            Rewire(bootstrap, "levelCompletePopup", "LevelCompletePopup (Velvet)");
            Rewire(bootstrap, "levelFailPopup", "LevelFailPopup (Velvet)");
            Rewire(bootstrap, "unlockPopup", "UnlockPopup (Velvet)");
            SetRef(bootstrap, "settingsPopup", null);

            var all = Resources.FindObjectsOfTypeAll<Transform>()
                .Where(t => t.gameObject.scene == scene && GameLeftovers.Contains(t.name))
                .Select(t => t.gameObject).Distinct().ToList();
            foreach (GameObject go in all)
            {
                if (go == null) continue;
                _log.AppendLine("  − Scene Game: xoá " + go.name);
                Object.DestroyImmediate(go);
            }
            if (all.Count == 0) _log.AppendLine("  = Scene Game: không còn gì thừa");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            _log.AppendLine("  = Đã lưu " + GamePath);
        }

        /// <summary>Ô <paramref name="field"/> của GameBootstrap trỏ popup sắp bị xoá → đổi sang bản Velvet cùng loại.</summary>
        private static void Rewire(GameBootstrap bootstrap, string field, string velvetName)
        {
            var so = new SerializedObject(bootstrap);
            var p = so.FindProperty(field);
            if (p == null) return;
            var current = p.objectReferenceValue as Component;
            if (current != null && !GameLeftovers.Contains(current.name)) return;
            var velvet = Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(t => t.name == velvetName && t.gameObject.scene.IsValid());
            if (velvet == null) throw new Exception($"Thiếu {velvetName} — chạy B2 / B3 trước K1.");
            var comp = velvet.GetComponent(current != null ? current.GetType() : typeof(PopupView));
            p.objectReferenceValue = comp;
            so.ApplyModifiedPropertiesWithoutUndo();
            _log.AppendLine($"  · GameBootstrap.{field} → {velvetName}");
        }

        // ------------------------------------------------------------------ 2a. Loading (Figma 01)

        private static void BuildLoading()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            (RectTransform canvas, RectTransform frame) = BaseScene("Velvet/Home/HomeBackground");

            NewImage("Logo", frame, S("Velvet/Brand/BrandLogo_A_Large"), 50, 260, 400, 228.6f);
            NewImage("Rãnh", frame, S("Velvet/Loading/LoadingTrack"), 50, 800, 400, 40, sliced: true);
            var fill = NewImage("Thanh", frame, S("Velvet/Loading/LoadingFill"), 50, 800, 280, 40, sliced: true);
            var percent = NewText("Phần trăm", frame, "0%", 50, 760, 400, 32, 24, Color.white);
            var status = NewText("Trạng thái", frame, "Đang tải dữ liệu trò chơi…", 50, 852, 400, 28, 20, TextSub);
            Localize(status, "loading.data");
            var version = NewText("Phiên bản", frame, "Phiên bản 1.0.0", 50, 1030, 400, 20, 14, VersionText);

            var view = frame.gameObject.AddComponent<LoadingView>();
            SetRef(view, "fill", fill.rectTransform);
            SetRef(view, "percentText", percent);
            SetRef(view, "statusText", status);
            SetRef(view, "versionText", version);
            var controller = new GameObject("LoadingController").AddComponent<LoadingController>();
            SetRef(controller, "view", view);

            EditorSceneManager.SaveScene(scene, LoadingPath);
            _log.AppendLine("  + " + LoadingPath + " (Figma 01: logo, thanh tiến độ, phiên bản)");
        }

        // ------------------------------------------------------------------ 2b. Home (Figma 02 + popup)

        private static void BuildHome()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            (RectTransform canvas, RectTransform frame) = BaseScene("Velvet/Home/HomeBackground");
            var view = frame.gameObject.AddComponent<HomeView>();

            // Trang (dưới thanh trên + thanh điều hướng)
            var homePage = Place(NewUI("Trang chủ", frame), 0, 0, 500, 1080);
            var shopPage = ComingSoonPage(frame, "Cửa hàng", "nav.shop", "CỬA HÀNG");
            var collectionPage = ComingSoonPage(frame, "Bộ sưu tập", "nav.collection", "BỘ SƯU TẬP");

            NewImage("Logo", homePage, S("Velvet/Brand/BrandLogo_A_Large"), 95, 108, 310, 177.1f);
            var hero = NewImage("Bàn Home", homePage, S("Velvet/Home/HomeHero"), -10, 360, 520, 346.3f);
            CenterPivot(hero.rectTransform);
            hero.gameObject.AddComponent<IdleFloat>(); // bản sửa UI 01/12: bàn trôi lên xuống nhẹ, không tĩnh
            (Button play, TextMeshProUGUI playLevel, TextMeshProUGUI playText, GameObject badge, TextMeshProUGUI badgeText) = PlayButton(homePage);
            Button endless = ImageButton(homePage, "Nút VÔ TẬN", "Velvet/Home/HomeEndlessButton_Normal", "Velvet/Home/HomeEndlessButton_Pressed", 372, 742, 100, 100);
            var endlessLabel = NewText("VÔ TẬN", homePage, "VÔ TẬN", 372, 846, 100, 22, 16, Color.white);
            Localize(endlessLabel, "home.endless");
            TextShadow(endlessLabel, "Shadow Purple", ShadowPurple);
            // Docs 116: Vô tận khoá tới khi xong L10 → ổ khoá góc dưới phải nút (ẩn sẵn, HomeView bật), nhãn tự co cho "SAU MÀN 10"
            endlessLabel.enableAutoSizing = true;
            endlessLabel.fontSizeMin = 11f;
            endlessLabel.fontSizeMax = 16f;
            var endlessLock = NewImage("Ổ khoá", endless.transform, S("Common/UI/CommonUILock"), 64, 62, 36, 36);
            endlessLock.raycastTarget = false;
            endlessLock.gameObject.SetActive(false);

            // Thanh trên: thẻ người chơi · ví coin · bánh răng
            var card = NewImage("Thẻ người chơi", frame, S("Velvet/Home/HomeProfileCardV2"), 14, 30, 226, 68, sliced: true); // U5: thẻ sạch Đợt 30
            card.raycastTarget = true;
            var profileBtn = card.gameObject.AddComponent<Button>();
            profileBtn.targetGraphic = card;
            profileBtn.transition = Selectable.Transition.None;
            card.gameObject.AddComponent<ButtonPress>();
            // Bản sửa 02/12 (Docs 87): avatar, khung, tên, "Khách" là CON của thẻ (toạ độ trừ góc thẻ 14, 30) → nhấn chỗ nào
            // trên thẻ (kể cả ảnh avatar) cả thẻ cùng nhún; trước đây chỉ tấm nền co lại, avatar / chữ đứng yên.
            // Con không nhận chạm (raycastTarget = false) nên chạm luôn rơi vào nút thẻ.
            var avatar = NewImage("Avatar", card.transform, S("Common/Avatar/CommonAvatar2"), 12, 8, 52, 52);
            NewImage("Khung avatar", card.transform, S("Velvet/Avatar/AvatarFrame_Default"), 6, 2, 64, 64);
            var nameText = NewText("Tên", card.transform, "Người chơi", 78, 6, 140, 28, 19, Color.white);
            nameText.alignment = TextAlignmentOptions.MidlineLeft;
            TextShadow(nameText, "Shadow Purple", ShadowPurple);
            var guest = NewText("Khách", card.transform, "Khách", 78, 34, 140, 20, 14, GuestText);
            CenterPivot(card.rectTransform); // nhún quanh tâm thẻ (con vẫn neo góc trên-trái của thẻ)
            guest.alignment = TextAlignmentOptions.MidlineLeft;
            Localize(guest, "home.guest");

            NewImage("Ví", frame, S("Velvet/Currency/CurrencyPillV2"), 262, 42, 150, 44, sliced: true);
            NewImage("Coin", frame, S("Velvet/Currency/CurrencyCoin"), 248, 38, 52, 52);
            var coinText = NewText("Số coin", frame, "0", 300, 45, 84, 34, 24, Color.white);
            TextShadow(coinText, "Shadow Purple", ShadowPurple);
            Button coinBtn = ImageButton(frame, "Nút +", "Velvet/Currency/CurrencyPlus", null, 382, 44, 40, 40);
            Button settingsBtn = ImageButton(frame, "Nút cài đặt", "Velvet/UI/UISettingsButton_Normal", "Velvet/UI/UISettingsButton_Pressed", 422, 32, 62, 62);

            NavBar nav = BuildNav(frame);

            SetRef(view, "profileButton", profileBtn);
            SetRef(view, "avatarImage", avatar);
            SetRef(view, "nameText", nameText);
            SetRef(view, "coinText", coinText);
            SetRef(view, "coinButton", coinBtn);
            SetRef(view, "settingsButton", settingsBtn);
            SetRef(view, "playButton", play);
            SetRef(view, "playLevelText", playLevel);
            // Docs 124: nút CHƠI đổi màu theo màn KHÓ (đỏ) / RẤT KHÓ (tím) + huy hiệu ×2 / ×3
            SetRefs(view, "playNormal", new List<Object> { S("Velvet/Button/ButtonPrimary_Normal"), S("Velvet/Button/ButtonDanger_Normal"), S("Velvet/Button/ButtonVeryHard_Normal") });
            SetRefs(view, "playPressed", new List<Object> { S("Velvet/Button/ButtonPrimary_Pressed"), S("Velvet/Button/ButtonDanger_Pressed"), S("Velvet/Button/ButtonVeryHard_Pressed") });
            SetRefs(view, "playTextMats", new List<Object> { NamedShadow("Button Primary", ShadowGreen), NamedShadow("Button Danger", ShadowDanger), NamedShadow("Button VeryHard", ShadowVeryHard) });
            SetRef(view, "playText", playText);
            SetRef(view, "playBadge", badge);
            SetRef(view, "playBadgeText", badgeText);
            SetRef(view, "endlessButton", endless);
            SetRef(view, "endlessLockIcon", endlessLock);
            SetRef(view, "endlessLabel", endlessLabel.GetComponent<LocalizedLabel>());
            SetRef(view, "navBar", nav);
            SetArray(view, "pages", new[] { shopPage.gameObject, homePage.gameObject, collectionPage.gameObject });
            shopPage.gameObject.SetActive(false);
            collectionPage.gameObject.SetActive(false);

            // Bước Cheat (02/12, Docs 88): bỏ nút "CHỌN LEVEL (THỬ)" (bạn chốt) — thay bằng nút ActiveCheat ẩn + popup cheat
            var cheat = VelvetCheatBuilder.BuildInto(frame, canvas, _log);

            // Popup (trên mọi thứ)
            PreLevelPopup pre = BuildPreLevel(canvas);
            ProfilePopup profile = BuildProfile(canvas);
            SettingsPopup settings = VelvetB4Builder.BuildInto(canvas, _log);

            var controller = new GameObject("HomeController").AddComponent<HomeController>();
            SetRefs(controller, "levelFiles", LevelFiles());
            SetRef(controller, "sfxTheme", Load<SfxTheme>(VelvetAudioBuilder.AudioThemePath));
            SetRefs(controller, "avatars", Enumerable.Range(1, 6).Select(i => (Object)S("Common/Avatar/CommonAvatar" + i)).ToList());
            SetRef(controller, "home", view);
            SetRef(controller, "preLevelPopup", pre);
            SetRef(controller, "profilePopup", profile);
            SetRef(controller, "settingsPopup", settings);
            SetRef(controller, "devLevelPicker", null);
            SetRef(controller, "cheatButton", cheat.button);
            SetRef(controller, "cheatButtonRoot", cheat.buttonRoot);
            SetRef(controller, "cheatCodePopup", cheat.code);
            SetRef(controller, "cheatPopup", cheat.cheat);

            EditorSceneManager.SaveScene(scene, HomePath);
            _log.AppendLine("  + " + HomePath + " (Figma 02 Home + 04 Trước màn + 70 Hồ sơ + 05/71 Cài đặt + chọn level thử)");
        }

        /// <summary>Nút CHƠI 330×100 (xanh Primary) với 2 dòng chữ: "CHƠI" 36 + "MÀN 09" 18.</summary>
        private static (Button, TextMeshProUGUI, TextMeshProUGUI, GameObject, TextMeshProUGUI) PlayButton(RectTransform parent)
        {
            var img = NewImage("Nút CHƠI", parent, S("Velvet/Button/ButtonPrimary_Normal"), 26, 742, 330, 100, sliced: true);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S("Velvet/Button/ButtonPrimary_Pressed");
            btn.spriteState = st;
            img.gameObject.AddComponent<ButtonPress>();
            var play = NewText("CHƠI", img.transform, "CHƠI", 0, 8, 330, 46, 36, Color.white);
            Localize(play, "home.play");
            TextShadow(play, "Button Primary", ShadowGreen);
            var level = NewText("Màn", img.transform, "MÀN 01", 0, 54, 330, 26, 18, PlaySubText);
            TextShadow(level, "Button Primary", ShadowGreen);
            // Docs 126: huy hiệu ×2 / ×3 cùng bộ nút VÔ TẬN (ô bo góc viền vàng, ruột tím — HomeHardBadge = nút VÔ TẬN bỏ ∞),
            // 86×86 ở góc trên-phải nút CHƠI, nghiêng −8°; trong ô: coin + "×3" vàng (ruột ô 224 px: x 38..172, tâm x 105) — ẩn ở màn thường
            var badge = NewImage("Huy hiệu ×coin", img.transform, S("Velvet/Home/HomeHardBadge"), 330 - 34 - 43, -6 - 43, 86, 86);
            badge.raycastTarget = false;
            var coin = NewImage("Coin", badge.transform, S("Velvet/Currency/CurrencyCoin"), 40 - 15, 13, 30, 30);
            coin.raycastTarget = false;
            var badgeText = NewText("Chữ", badge.transform, "×2", 40 - 32, 40, 64, 30, 26, CountText);
            TextShadow(badgeText, "Shadow Purple", ShadowPurple);
            CenterPivot(badge.rectTransform);
            badge.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            badge.gameObject.AddComponent<BadgeBounce>();
            badge.gameObject.SetActive(false);
            CenterPivot(img.rectTransform);
            return (btn, level, play, badge.gameObject, badgeText);
        }

        /// <summary>Nút ảnh (Normal / Pressed) nhún khi bấm.</summary>
        private static Button ImageButton(RectTransform parent, string name, string normal, string pressed, float x, float y, float w, float h)
        {
            var img = NewImage(name, parent, S(normal), x, y, w, h);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            if (pressed != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                var st = btn.spriteState;
                st.pressedSprite = S(pressed);
                btn.spriteState = st;
            }
            else btn.transition = Selectable.Transition.None;
            img.gameObject.AddComponent<ButtonPress>();
            CenterPivot(img.rectTransform);
            return btn;
        }

        /// <summary>Trang tạm cho tab chưa có nội dung (bước K2 / K3 làm tiếp): tiêu đề + ô lõm "Sắp có…".</summary>
        private static RectTransform ComingSoonPage(RectTransform frame, string name, string titleKey, string titleVi)
        {
            var page = Place(NewUI(name, frame), 0, 0, 500, 1080);
            var title = NewText("Tiêu đề", page, titleVi, 0, 150, 500, 50, 34, Color.white);
            Localize(title, titleKey);
            TextShadow(title, "Shadow Purple", ShadowPurple);
            Inset(page, 40, 220, 420, 640);
            Localize(Wrap(NewText("Sắp có", page, "Sắp có trong bản cập nhật tới", 70, 480, 360, 80, 22, TextBody)), "page.coming");
            return page;
        }

        /// <summary>
        /// Bản sửa UI U5 (Figma "Điều hướng · tràn viền", y 952): thanh tràn hết chiều ngang sát đáy (NavBarFull 500×106),
        /// 2 vạch ngăn chia 3 cột đều, tab đang chọn nổi 132×104 (icon 64 + nhãn 17), tab chìm chỉ icon 64.
        /// </summary>
        private static NavBar BuildNav(RectTransform frame)
        {
            const float top = 952f;
            // Thân thanh kéo dài thêm 300 xuống dưới khung thiết kế: màn cao hơn 1080 vẫn kín tới mép đáy, không hở nền.
            NewImage("Thanh điều hướng", frame, S("Velvet/Nav/NavBarFull"), 0, top + 22, 500, 106 + 300, sliced: true);
            NewImage("Vạch ngăn 1", frame, S("Velvet/Nav/NavDivider"), 165.5f, top + 44, 4, 70);
            NewImage("Vạch ngăn 2", frame, S("Velvet/Nav/NavDivider"), 331.5f, top + 44, 4, 70);
            var tabs = new List<Object>();
            var active = new List<GameObject>();
            var idle = new List<GameObject>();
            (string name, string icon, string key, string vi, float center)[] defs =
            {
                ("Cửa hàng", "Velvet/Nav/NavIconShop", "nav.shop", "CỬA HÀNG", 84f),
                ("Trang chủ", "Velvet/Nav/NavIconHome", "nav.home", "TRANG CHỦ", 250f),
                ("Bộ sưu tập", "Velvet/Nav/NavIconCollection", "nav.collection", "BỘ SƯU TẬP", 416f),
            };
            foreach (var d in defs)
            {
                var tab = Place(NewUI("Tab " + d.name, frame), d.center - 83, top, 166, 128);
                var hit = tab.gameObject.AddComponent<Image>();
                hit.color = new Color(1f, 1f, 1f, 0f); // vùng bấm trong suốt
                var btn = tab.gameObject.AddComponent<Button>();
                btn.targetGraphic = hit;
                btn.transition = Selectable.Transition.None;
                tab.gameObject.AddComponent<ButtonPress>();

                var off = Place(NewUI("Chìm", tab), 0, 0, 166, 128);
                var offIcon = NewImage("Icon", off, S(d.icon), 51, 46, 64, 64);
                offIcon.color = new Color(1f, 1f, 1f, 0.85f);

                var on = Place(NewUI("Nổi", tab), 0, 0, 166, 128);
                NewImage("Đế", on, S("Velvet/Nav/NavTabActiveV2"), 17, 12, 132, 104);
                NewImage("Icon", on, S(d.icon), 51, 16, 64, 64);
                var label = NewText("Nhãn", on, d.vi, 17, 82, 132, 26, 17, Color.white);
                Localize(label, d.key);
                TextShadow(label, "Shadow Brown", ShadowBrown);

                tabs.Add(btn);
                active.Add(on.gameObject);
                idle.Add(off.gameObject);
            }
            var nav = frame.Find("Thanh điều hướng").gameObject.AddComponent<NavBar>();
            SetRefs(nav, "tabs", tabs);
            SetArray(nav, "activeLooks", active);
            SetArray(nav, "idleLooks", idle);
            return nav;
        }

        // ------------------------------------------------------------------ Popup Trước màn (Figma 04)

        private static PreLevelPopup BuildPreLevel(RectTransform canvas)
        {
            var root = Root(canvas, "PreLevelPopup (Velvet)");
            var panel = Panel(root, 670f, 215f + 335f, Mood.Neutral, null, "MÀN 01");
            VelvetB4Builder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = VelvetB4Builder.CloseButton(panel, 386, -10);
            var title = panel.Find("Tiêu đề").GetComponent<TextMeshProUGUI>();

            Localize(NewText("MỤC TIÊU", panel, "MỤC TIÊU", 40, 96, 350, 35, 22, TextSub), "prelevel.goals");
            var rows = new List<Object> { GoalRow(panel, 134), GoalRow(panel, 242) };
            Divider(panel, 350);
            Localize(NewText("BOOSTER", panel, "BOOSTER", 40, 380, 350, 27, 17, TextLabel), "prelevel.boosters");

            string[] icons = { "Undo", "Swap", "Hammer", "Joker" };
            float[] xs = { 48, 137, 226, 315 };
            var tiles = new List<Object>();
            var iconImgs = new List<Object>();
            var locks = new List<GameObject>();
            var levelTexts = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                var slot = Place(NewUI("Booster " + icons[i], panel), xs[i], 416, 67, 67);
                tiles.Add(NewImage("Ô", slot, S("Velvet/Game/GameBoosterTile_Normal"), 0, 0, 67, 67));
                iconImgs.Add(NewImage("Icon", slot, S("Velvet/Booster/BoosterIcon_" + icons[i]), 12, 9, 43, 43));
                locks.Add(NewImage("Khoá", slot, S("Velvet/Game/GameBadgeLock"), 49, -8, 24, 24).gameObject);
                levelTexts.Add(NewText("Level mở", slot, "L" + (i == 0 ? 4 : i == 1 ? 12 : i == 2 ? 18 : 23), 0, 47, 67, 21, 13, Color.white));
            }
            Divider(panel, 512);
            var start = Btn(panel, ButtonKind.Primary, 53, 546, 324, 80, "btn.start", "BẮT ĐẦU");
            start.GetComponentInChildren<TextMeshProUGUI>().fontSize = 28f;

            var popup = root.gameObject.AddComponent<PreLevelPopup>();
            SetRef(popup, "theme", Load<UiTheme>(UiThemePath));
            SetRef(popup, "titleText", title);
            SetRefs(popup, "goalRows", rows);
            SetRefs(popup, "boosterTiles", tiles);
            SetRefs(popup, "boosterIcons", iconImgs);
            SetArray(popup, "boosterLocks", locks);
            SetRefs(popup, "boosterLevelTexts", levelTexts);
            SetRef(popup, "tileNormal", S("Velvet/Game/GameBoosterTile_Normal"));
            SetRef(popup, "tileDisabled", S("Velvet/Game/GameBoosterTile_Disabled"));
            SetRef(popup, "startButton", start);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + PreLevelPopup (Velvet) (Figma 04: mục tiêu, 4 booster, BẮT ĐẦU)");
            return popup;
        }

        /// <summary>1 hàng mục tiêu 334×96 ở y <paramref name="y"/> của khung: kiểu icon + kiểu thanh điểm (bật 1 trong 2 lúc chạy).</summary>
        private static PreLevelGoalRow GoalRow(RectTransform panel, float y)
        {
            var row = Place(NewUI("Mục tiêu y" + y, panel), 48, y, 334, 96);
            NewImage("Ô nội dung", row, S("Velvet/Game/GameGoalRowClean"), 0, 0, 334, 96, sliced: true); // U5: hàng mục tiêu sạch Đợt 30

            var iconGroup = Place(NewUI("Kiểu icon", row), 0, 0, 334, 96);
            NewImage("Ô vật phẩm", iconGroup, S("Velvet/Shop/ShopItemSlot"), 14, 12, 72, 72);
            var holder = Place(NewUI("Icon", iconGroup), 22, 20, 56, 56);
            var title = NewText("Tên", iconGroup, "Tạo lá 9", 100, 16, 180, 34, 22, Color.white);
            title.alignment = TextAlignmentOptions.MidlineLeft;
            var sub = NewText("Dòng phụ", iconGroup, "Ghép lên đến hạng 9", 100, 52, 190, 24, 15, GoalSubText);
            sub.alignment = TextAlignmentOptions.MidlineLeft;
            var count = NewText("Số lượng", iconGroup, "×1", 250, 26, 70, 44, 28, CountText);
            count.alignment = TextAlignmentOptions.MidlineRight;

            var scoreGroup = Place(NewUI("Kiểu điểm", row), 0, 0, 334, 96);
            var scoreTitle = NewText("Tên", scoreGroup, "Đạt 2.800 điểm", 18, 12, 240, 34, 22, Color.white);
            scoreTitle.alignment = TextAlignmentOptions.MidlineLeft;
            // Bản sửa UI (01/12): sao 52 → 34, nằm gọn trong chiều cao thanh (28) ở đầu phải, không tràn khung
            NewImage("Thanh", scoreGroup, S("Velvet/Game/GameGoalBar_Track"), 18, 54, 270, 28, sliced: true);
            NewImage("Thanh · đầy", scoreGroup, S("Velvet/Game/GameGoalBar_Fill"), 18, 54, 40, 28, sliced: true);
            NewImage("Mốc điểm", scoreGroup, S("Velvet/Game/GameGoalStar"), 268, 51, 34, 34);
            var barText = NewText("Số điểm", scoreGroup, "0 / 2.800", 18, 57, 250, 22, 14, Color.white);

            var view = row.gameObject.AddComponent<PreLevelGoalRow>();
            SetRef(view, "iconGroup", iconGroup.gameObject);
            SetRef(view, "iconHolder", holder);
            SetRef(view, "titleText", title);
            SetRef(view, "subText", sub);
            SetRef(view, "countText", count);
            SetRef(view, "scoreGroup", scoreGroup.gameObject);
            SetRef(view, "scoreTitleText", scoreTitle);
            SetRef(view, "scoreBarText", barText);
            return view;
        }

        // ------------------------------------------------------------------ Popup Hồ sơ (Figma 70)

        private static ProfilePopup BuildProfile(RectTransform canvas)
        {
            var root = Root(canvas, "ProfilePopup (Velvet)");
            var panel = Panel(root, 610f, 225f + 305f, Mood.Neutral, "profile.title", "HỒ SƠ");
            VelvetB4Builder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = VelvetB4Builder.CloseButton(panel, 386, -10);
            Localize(NewText("Chọn ảnh", panel, "Chọn ảnh đại diện", 0, 76, 430, 32, 20, TextSub), "profile.choose");

            var buttons = new List<Object>();
            var frames = new List<Object>();
            float[] xs = { 48, 163, 278 };
            float[] ys = { 118, 240 };
            int n = 0;
            foreach (float y in ys)
                foreach (float x in xs)
                {
                    n++;
                    var cell = Place(NewUI("Ô avatar " + n, panel), x, y, 104, 104);
                    NewImage("Avatar", cell, S("Common/Avatar/CommonAvatar" + n), 10.5f, 10.5f, 83, 83);
                    var frame = NewImage("Khung", cell, S("Velvet/Avatar/AvatarFrame_Default"), 0, 0, 104, 104);
                    frame.raycastTarget = true;
                    var btn = frame.gameObject.AddComponent<Button>();
                    btn.targetGraphic = frame;
                    btn.transition = Selectable.Transition.None;
                    cell.gameObject.AddComponent<ButtonPress>();
                    CenterPivot(cell);
                    buttons.Add(btn);
                    frames.Add(frame);
                }
            var mark = NewImage("Đang chọn", panel, S("Velvet/Goal/GoalIcon_Check"), 233, 188, 36, 36);
            CenterPivot(mark.rectTransform);

            Inset(panel, 48, 396, 334, 64).name = "Hàng tên";
            var label = NewText("Tên:", panel, "Tên:", 64, 412, 52, 32, 20, TextBody);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            Localize(label, "profile.name");
            TMP_InputField input = NameInput(panel);
            var edit = Btn(panel, ButtonKind.Secondary, 290, 406, 84, 44, "btn.change", "ĐỔI");
            SmallButtonLabel(edit.GetComponentInChildren<TextMeshProUGUI>(), 18f);
            var save = Btn(panel, ButtonKind.Primary, 53, 494, 324, 64, "btn.save", "LƯU");

            var popup = root.gameObject.AddComponent<ProfilePopup>();
            SetRefs(popup, "avatarButtons", buttons);
            SetRefs(popup, "avatarFrames", frames);
            SetRef(popup, "frameDefault", S("Velvet/Avatar/AvatarFrame_Default"));
            SetRef(popup, "frameSelected", S("Velvet/Avatar/AvatarFrame_Selected"));
            SetRef(popup, "selectedMark", mark.rectTransform);
            SetRef(popup, "nameInput", input);
            SetRef(popup, "editButton", edit);
            SetRef(popup, "saveButton", save);
            SetRef(popup, "closeButton", close);
            root.gameObject.SetActive(false);
            _log.AppendLine("  + ProfilePopup (Velvet) (Figma 70: 6 avatar, tên + ĐỔI, LƯU)");
            return popup;
        }

        /// <summary>Ô nhập tên trong suốt (chữ 20) nằm trong hàng "Tên:"; chỉ sửa được sau khi bấm ĐỔI.</summary>
        private static TMP_InputField NameInput(RectTransform panel)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = "Ô nhập tên";
            go.layer = panel.gameObject.layer;
            go.transform.SetParent(panel, false);
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = panel.gameObject.layer;
            Place(go.transform, 116, 408, 170, 40);
            var bg = go.GetComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0f);
            var input = go.GetComponent<TMP_InputField>();
            input.fontAsset = VelvetPopupKit.Font;
            input.pointSize = 20f;
            input.caretColor = Color.white;
            input.customCaretColor = true;
            input.selectionColor = new Color32(0xB0, 0x7C, 0xE6, 0x80);
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.interactable = false;
            if (input.textComponent is TextMeshProUGUI txt)
            {
                txt.color = TextBody;
                txt.alignment = TextAlignmentOptions.MidlineLeft;
            }
            if (input.placeholder is TextMeshProUGUI ph) ph.text = "";
            return input;
        }

        // ------------------------------------------------------------------ Phần chung

        /// <summary>Camera + EventSystem + Canvas 500×1080 (Expand, như scene Game) + nền phủ kín + khung thiết kế giữa.</summary>
        private static (RectTransform canvas, RectTransform frame) BaseScene(string background)
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = CameraColor;
            camGo.AddComponent<AudioListener>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var canvasGo = new GameObject("Canvas", typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(500f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;
            canvasGo.AddComponent<GraphicRaycaster>();
            var canvasRt = (RectTransform)canvasGo.transform;

            // Nền phủ kín màn hình (giữ tỉ lệ, cắt phần thừa)
            var bg = NewUI("Nền", canvasRt);
            bg.anchorMin = bg.anchorMax = bg.pivot = new Vector2(0.5f, 0.5f);
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.sprite = S(background);
            bgImg.raycastTarget = false;
            var fitter = bg.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = bgImg.sprite.rect.width / bgImg.sprite.rect.height;

            var frame = NewUI("DesignFrame", canvasRt);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
            frame.sizeDelta = new Vector2(500f, 1080f);
            frame.anchoredPosition = Vector2.zero;
            return (canvasRt, frame);
        }

        private static List<Object> LevelFiles() =>
            AssetDatabase.FindAssets("level_ t:TextAsset", new[] { LevelsDir })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".json"))
                // bước F1: chỉ file nằm thẳng trong Data/Levels — FindAssets tìm cả thư mục con (VatCan = level giới thiệu chưa vào tiến trình)
                .Where(p => System.IO.Path.GetDirectoryName(p).Replace('\\', '/') == LevelsDir)
                .OrderBy(p => p, StringComparer.Ordinal)
                .Select(p => (Object)AssetDatabase.LoadAssetAtPath<TextAsset>(p))
                .ToList();

        /// <summary>Build Settings: Loading → Home → Game (scene khác trong danh sách bị gỡ; file vẫn giữ).</summary>
        private static void SetBuildScenes()
        {
            string[] removed = EditorBuildSettings.scenes.Select(s => s.path).Where(p => p != LoadingPath && p != HomePath && p != GamePath).ToArray();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(LoadingPath, true),
                new EditorBuildSettingsScene(HomePath, true),
                new EditorBuildSettingsScene(GamePath, true),
            };
            _log.AppendLine("  · Build Settings: Loading → Home → Game" + (removed.Length > 0 ? " (gỡ khỏi danh sách: " + string.Join(", ", removed) + ")" : ""));
        }
    }
}

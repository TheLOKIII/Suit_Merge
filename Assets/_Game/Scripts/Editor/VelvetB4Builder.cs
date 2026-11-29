using System;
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
    /// Bước B4 (29/11): Cài đặt kiểu Velvet trên scene Game — Figma 05 CÀI ĐẶT (5 hàng: Âm thanh · Nhạc nền · Rung · Hiệu ứng ·
    /// Ngôn ngữ, công tắc gạt) + 71 NGÔN NGỮ. Nút bánh răng trên bảng chọn level (tạm làm Home tới bước G) mở Cài đặt.
    /// Dựng popup mới (chạy lại = dựng lại), nối vào GameBootstrap; popup Cài đặt cũ giữ nguyên, ẩn.
    /// Chạy lại sau mỗi lần "Cập nhật scene Game".
    /// </summary>
    public static class VelvetB4Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string SettingsName = "SettingsPopup (Velvet)";
        private const string LanguageName = "LanguagePopup (Velvet)";
        private const string GearName = "Nút cài đặt (B4)";

        private static readonly Color RowText = new Color32(0xFF, 0xF2, 0xDE, 0xFF);   // tên hàng / dòng điều khoản
        private static readonly Color VersionText = new Color32(0xE8, 0xCF, 0xEF, 0xFF);
        private static readonly Color LangText = new Color32(0xF2, 0xE6, 0xF7, 0xFF);

        /// <summary>Khoảng cách 2 hàng Cài đặt (Figma: hàng 92 + khe 14).</summary>
        private const float RowStep = 106f;
        /// <summary>Figma 05 có 4 hàng, khung 600; thêm hàng Hiệu ứng → 706 (tâm giữ y 540).</summary>
        private const float SettingsHeight = 600f + RowStep;

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/B4 · Cài đặt (scene Game)", priority = 43)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet B4", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet B4] Cài đặt:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                var select = Object.FindAnyObjectByType<LevelSelectPopup>(FindObjectsInactive.Include);
                if (bootstrap == null || canvas == null) throw new Exception("Không tìm thấy GameBootstrap / Canvas trong scene.");
                if (select == null) throw new Exception("Không tìm thấy LevelSelectPopup (bảng chọn level) trong scene.");
                var canvasRt = (RectTransform)canvas.transform;

                LanguagePopup language = BuildLanguage(canvasRt);
                SettingsPopup settings = BuildSettings(canvasRt, language);
                AddGear(select);

                SetRef(bootstrap, "settingsPopup", settings);
                _log.AppendLine("  · Nối GameBootstrap: Cài đặt (Velvet); bánh răng bảng chọn level → Cài đặt");

                settings.gameObject.SetActive(false);
                language.gameObject.SetActive(false);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                EditorUtility.DisplayDialog("Velvet B4", "Đã dựng Cài đặt + Ngôn ngữ kiểu Velvet và nút bánh răng ở bảng chọn level.\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                EditorUtility.DisplayDialog("Velvet B4", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        /// <summary>Figma 05 CÀI ĐẶT — khung 452, ruy băng hẹp 410, nút ✕ góc phải; 5 hàng 412×92 cách nhau 106.</summary>
        private static SettingsPopup BuildSettings(RectTransform canvas, LanguagePopup language)
        {
            var root = Root(canvas, SettingsName);
            var panel = Panel(root, SettingsHeight, 540f, Mood.Neutral, "settings.title", "CÀI ĐẶT");
            Widen(panel, 452f, new Rect(8, -14, 410, 97), new Rect(58, -4, 310, 51));
            var close = CloseButton(panel, 406, -10);

            var sfx = Toggle(Row(panel, 0, "Common/Icon/CommonIconSound", "settings.sound", "Âm thanh"));
            var music = Toggle(Row(panel, 1, "Common/Icon/CommonIconMusic", "settings.music_bg", "Nhạc nền"));
            var vibrate = Toggle(Row(panel, 2, "Common/Icon/CommonIconVibrate", "settings.vibrate", "Rung"));
            var fx = Toggle(Row(panel, 3, "Velvet/FX/FXSpawnSparkle", "settings.effects", "Hiệu ứng"));
            var langRow = Row(panel, 4, "Common/Icon/CommonIconLanguage", "settings.language", "Ngôn ngữ");
            var langBtn = Btn(langRow, ButtonKind.Secondary, 249, 23, 150, 46, null, "TIẾNG VIỆT ›");
            var langLabel = langBtn.GetComponentInChildren<TextMeshProUGUI>();
            langLabel.fontSize = 17f;
            langLabel.characterSpacing = 1f;

            float foot = 81f + RowStep * 4 + 92f; // đáy hàng cuối (Figma: tâm dòng điều khoản +29,5, tâm dòng phiên bản +63)
            Localize(NewText("Điều khoản", panel, "Điều khoản · Quyền riêng tư · Hỗ trợ", 12, foot + 15, 428, 29, 18, RowText), "settings.terms");
            var version = NewText("Phiên bản", panel, "Phiên bản 1.0.0 · ID 8F2K-19", 12, foot + 51, 428, 24, 15, VersionText);

            var popup = root.gameObject.AddComponent<SettingsPopup>();
            SetRef(popup, "theme", null);
            SetRef(popup, "vietnameseButton", null);
            SetRef(popup, "englishButton", null);
            SetRef(popup, "closeButton", close);
            SetRef(popup, "fxFullButton", null);
            SetRef(popup, "fxReducedButton", null);
            SetRef(popup, "sfxOnButton", null);
            SetRef(popup, "sfxOffButton", null);
            SetRef(popup, "musicOnButton", null);
            SetRef(popup, "musicOffButton", null);
            SetRef(popup, "sfxToggle", sfx);
            SetRef(popup, "musicToggle", music);
            SetRef(popup, "vibrateToggle", vibrate);
            SetRef(popup, "fxToggle", fx);
            SetRef(popup, "languageButton", langBtn);
            SetRef(popup, "languageLabel", langLabel);
            SetRef(popup, "languagePopup", language);
            SetRef(popup, "versionText", version);
            _log.AppendLine("  + " + SettingsName + " (Figma 05 + hàng Hiệu ứng: Âm thanh / Nhạc nền / Rung / Hiệu ứng / Ngôn ngữ)");
            return popup;
        }

        /// <summary>Figma 71 NGÔN NGỮ — khung 430×430, tâm y 530; 2 hàng 360×76, dấu ✓ ở hàng đang chọn; XONG.</summary>
        private static LanguagePopup BuildLanguage(RectTransform canvas)
        {
            var root = Root(canvas, LanguageName);
            var panel = Panel(root, 430f, 315f + 215f, Mood.Neutral, "lang.title", "NGÔN NGỮ");
            Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = CloseButton(panel, 386, -10);

            (Button vi, GameObject viCheck) = LangRow(panel, 94, "Tiếng Việt");
            (Button en, GameObject enCheck) = LangRow(panel, 186, "English");
            var done = Btn(panel, ButtonKind.Primary, 53, 314, 324, 64, "btn.done", "XONG");

            var popup = root.gameObject.AddComponent<LanguagePopup>();
            SetRef(popup, "vietnameseRow", vi);
            SetRef(popup, "englishRow", en);
            SetRef(popup, "vietnameseCheck", viCheck);
            SetRef(popup, "englishCheck", enCheck);
            SetRef(popup, "doneButton", done);
            SetRef(popup, "closeButton", close);
            _log.AppendLine("  + " + LanguageName + " (Figma 71: Tiếng Việt / English, dấu ✓, XONG)");
            return popup;
        }

        /// <summary>Bánh răng góc trên-phải bảng chọn level (không theo layout của khung). Chạy lại = thay nút cũ.</summary>
        private static void AddGear(LevelSelectPopup select)
        {
            var panel = select.transform.Find("Panel") as RectTransform;
            if (panel == null) throw new Exception("LevelSelectPopup thiếu Panel.");
            var old = panel.Find(GearName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var rt = NewUI(GearName, panel);
            rt.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(64f, 64f);
            rt.anchoredPosition = new Vector2(-10f, -10f); // tâm nút đè nhẹ góc khung, như nút ✕ của popup Velvet
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = S("Velvet/UI/UISettingsButton_Normal");
            img.preserveAspect = true;
            img.raycastTarget = true;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S("Velvet/UI/UISettingsButton_Pressed");
            btn.spriteState = st;
            rt.gameObject.AddComponent<ButtonPress>();
            rt.SetAsLastSibling();
            SetRef(select, "settingsButton", btn);
            _log.AppendLine("  + Bánh răng trên bảng chọn level (tạm, tới bước G chuyển sang Home)");
        }

        // ------------------------------------------------------------------ phần dùng chung

        /// <summary>Đổi bề rộng khung và đặt lại ruy băng / tiêu đề (Figma 05 / 71 có ruy băng hẹp hơn khung).</summary>
        private static void Widen(RectTransform panel, float width, Rect banner, Rect title)
        {
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            Place(panel.Find("Ruy băng"), banner.x, banner.y, banner.width, banner.height);
            Place(panel.Find("Tiêu đề"), title.x, title.y, title.width, title.height);
        }

        private static Button CloseButton(RectTransform panel, float x, float y)
        {
            var img = NewImage("Nút đóng", panel, S("Velvet/Popup/PopupCloseButton_Normal"), x, y, 58, 58);
            img.raycastTarget = true;
            CenterPivot(img.rectTransform);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S("Velvet/Popup/PopupCloseButton_Pressed");
            btn.spriteState = st;
            img.gameObject.AddComponent<ButtonPress>();
            return btn;
        }

        /// <summary>Hàng Cài đặt 412×92 thứ <paramref name="index"/>: ô lõm · huy hiệu tròn + icon 52 · tên 22.</summary>
        private static RectTransform Row(RectTransform panel, int index, string icon, string key, string vi)
        {
            var row = Place(NewUI("Hàng " + vi, panel), 20, 81 + RowStep * index, 412, 92);
            Inset(row, 0, 0, 412, 92);
            NewImage("Huy hiệu", row, S("Velvet/UI/UIIconBadge"), 10, 8, 76, 76);
            NewImage("Icon", row, S(icon), 22, 20, 52, 52);
            var label = NewText("Tên", row, vi, 100, 0, 164, 92, 22, RowText);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            Localize(label, key);
            return row;
        }

        /// <summary>Công tắc gạt 116×56 ở cuối hàng: rãnh Bật / Tắt + núm 52 (x 59 Bật · x 5 Tắt).</summary>
        private static ToggleSwitch Toggle(RectTransform row)
        {
            var track = NewImage("Công tắc", row, S("Velvet/UI/UIToggleTrack_On"), 279, 18, 116, 56);
            track.preserveAspect = false;
            track.raycastTarget = true;
            var knob = NewImage("Núm", track.transform, S("Velvet/UI/UIToggleKnob"), 59, 2, 52, 52);
            CenterPivot(track.rectTransform); // nhún quanh tâm khi bấm (núm vẫn neo góc trên-trái của rãnh)
            var sw = track.gameObject.AddComponent<ToggleSwitch>(); // tự thêm Button
            var btn = track.GetComponent<Button>();
            btn.targetGraphic = track;
            btn.transition = Selectable.Transition.None;
            track.gameObject.AddComponent<ButtonPress>();
            SetRef(sw, "track", track);
            SetRef(sw, "trackOn", S("Velvet/UI/UIToggleTrack_On"));
            SetRef(sw, "trackOff", S("Velvet/UI/UIToggleTrack_Off"));
            SetRef(sw, "knob", knob.rectTransform);
            SetFloat(sw, "knobOnX", 59f);
            SetFloat(sw, "knobOffX", 5f);
            return sw;
        }

        /// <summary>Hàng ngôn ngữ 360×76 (bấm cả hàng), chữ 24, dấu ✓ 44.</summary>
        private static (Button, GameObject) LangRow(RectTransform panel, float y, string name)
        {
            var inset = Inset(panel, 35, y, 360, 76);
            inset.name = "Hàng " + name;
            inset.raycastTarget = true;
            var btn = inset.gameObject.AddComponent<Button>();
            btn.targetGraphic = inset;
            btn.transition = Selectable.Transition.None;
            inset.gameObject.AddComponent<ButtonPress>();
            var label = NewText("Tên", inset.transform, name, 29, 0, 220, 76, 24, LangText);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            var check = NewImage("Dấu chọn", inset.transform, S("Velvet/Goal/GoalIcon_Check"), 285, 16, 44, 44);
            CenterPivot(inset.rectTransform); // nhún quanh tâm hàng
            return (btn, check.gameObject);
        }
    }
}

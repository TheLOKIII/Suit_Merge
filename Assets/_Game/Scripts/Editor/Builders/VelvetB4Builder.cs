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
    /// Bước B4 (29/11): Cài đặt kiểu Velvet — Figma 05 CÀI ĐẶT (4 hàng: Âm thanh · Nhạc nền · Rung · Ngôn ngữ,
    /// công tắc gạt; bản sửa 1 bỏ hàng Hiệu ứng theo yêu cầu) + 71 NGÔN NGỮ.
    /// Bước K1 (30/11): Cài đặt nằm ở scene HOME (mở bằng bánh răng trên thanh trên cùng), không còn ở scene Game.
    /// Dựng popup mới (chạy lại = dựng lại), nối vào HomeController. Menu K1 cũng gọi <see cref="BuildInto"/>.
    /// </summary>
    public static class VelvetB4Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Home.unity";
        internal const string SettingsName = "SettingsPopup (Velvet)";
        internal const string LanguageName = "LanguagePopup (Velvet)";

        private static readonly Color RowText = new Color32(0xFF, 0xF2, 0xDE, 0xFF);   // tên hàng / dòng điều khoản
        private static readonly Color VersionText = new Color32(0xE8, 0xCF, 0xEF, 0xFF);
        private static readonly Color LangText = new Color32(0xF2, 0xE6, 0xF7, 0xFF);

        /// <summary>Khoảng cách 2 hàng Cài đặt (Figma: hàng 92 + khe 14).</summary>
        private const float RowStep = 106f;
        /// <summary>Figma 05: 4 hàng, khung 600, tâm y 540.</summary>
        private const float SettingsHeight = 600f;

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/B4 · Cài đặt (scene Home)", priority = 43)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet B4", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                EditorUtility.DisplayDialog("Velvet B4", "Chưa có scene Home — chạy menu Suit Merge › Khung › K1 trước.", "OK");
                VelvetPopupKit.LastFailed = true;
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
                var home = Object.FindAnyObjectByType<HomeController>(FindObjectsInactive.Include);
                var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
                if (home == null || canvas == null) throw new Exception("Không tìm thấy HomeController / Canvas trong scene Home.");
                SettingsPopup settings = BuildInto((RectTransform)canvas.transform, _log);
                SetRef(home, "settingsPopup", settings);
                _log.AppendLine("  · Nối HomeController: bánh răng → Cài đặt (Velvet)");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B4", "Đã dựng Cài đặt + Ngôn ngữ kiểu Velvet trong scene Home.\nBấm Play để thử. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog("Velvet B4", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        /// <summary>Bước K1: dựng Cài đặt + Ngôn ngữ vào <paramref name="canvas"/> (ẩn sẵn). Chạy lại = dựng lại.</summary>
        internal static SettingsPopup BuildInto(RectTransform canvas, StringBuilder log)
        {
            _log = log;
            LanguagePopup language = BuildLanguage(canvas);
            SettingsPopup settings = BuildSettings(canvas, language);
            settings.gameObject.SetActive(false);
            language.gameObject.SetActive(false);
            return settings;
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
            var langRow = Row(panel, 3, "Common/Icon/CommonIconLanguage", "settings.language", "Ngôn ngữ");
            var langBtn = Btn(langRow, ButtonKind.Secondary, RowW - 138 - 12, 23, 138, 46, null, "TIẾNG VIỆT ›");
            var langLabel = langBtn.GetComponentInChildren<TextMeshProUGUI>();
            SmallButtonLabel(langLabel, 19f);

            float foot = 81f + RowStep * 3 + 92f; // đáy hàng cuối (Figma: tâm dòng điều khoản +29,5, tâm dòng phiên bản +63)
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
            SetRef(popup, "fxToggle", null); // bản sửa 1: không có hàng Hiệu ứng
            SetRef(popup, "languageButton", langBtn);
            SetRef(popup, "languageLabel", langLabel);
            SetRef(popup, "languagePopup", language);
            SetRef(popup, "versionText", version);
            _log.AppendLine("  + " + SettingsName + " (Figma 05: Âm thanh / Nhạc nền / Rung / Ngôn ngữ)");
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

        // ------------------------------------------------------------------ phần dùng chung

        /// <summary>Đổi bề rộng khung và đặt lại ruy băng / tiêu đề (Figma 05 / 71 có ruy băng hẹp hơn khung).</summary>
        internal static void Widen(RectTransform panel, float width, Rect banner, Rect title)
        {
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            Place(panel.Find("Ruy băng"), banner.x, banner.y, banner.width, banner.height);
            Place(panel.Find("Tiêu đề"), title.x, title.y, title.width, title.height);
        }

        internal static Button CloseButton(RectTransform panel, float x, float y)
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

        /// <summary>
        /// Bản sửa 02/12 (Docs 82): hàng rộng 412 ở x 20 đè lên viền khung (viền dày ~36 + bóng trong ~16 ở khung 452)
        /// → hàng nằm hẳn trong lòng khung: x 44, rộng 364 (lề 44 mỗi bên).
        /// </summary>
        internal const float RowX = 44f, RowW = 364f;

        /// <summary>Hàng Cài đặt 364×92 thứ <paramref name="index"/>: ô lõm · huy hiệu tròn + icon 52 · tên 22.</summary>
        private static RectTransform Row(RectTransform panel, int index, string icon, string key, string vi)
        {
            var row = Place(NewUI("Hàng " + vi, panel), RowX, 81 + RowStep * index, RowW, 92);
            Inset(row, 0, 0, RowW, 92);
            NewImage("Huy hiệu", row, S("Velvet/UI/UIIconBadge"), 10, 8, 76, 76);
            NewImage("Icon", row, S(icon), 22, 20, 52, 52);
            var label = NewText("Tên", row, vi, 100, 0, RowW - 116 - 16 - 106, 92, 22, RowText);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            Localize(label, key);
            return row;
        }

        /// <summary>Công tắc gạt 116×56 ở cuối hàng: rãnh Bật / Tắt + núm 52 (x 59 Bật · x 5 Tắt).</summary>
        private static ToggleSwitch Toggle(RectTransform row)
        {
            var track = NewImage("Công tắc", row, S("Velvet/UI/UIToggleTrack_On"), RowW - 116 - 16, 18, 116, 56);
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

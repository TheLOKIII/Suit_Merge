using System;
using SuitMerge.Core.Localization;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Cài đặt TẠM (bước 4.5, M7 làm Cài đặt thật): chỉ chọn ngôn ngữ Tiếng Việt / English.
    /// Nút đang chọn màu teal, nút còn lại màu tím. Ngôn ngữ được lưu khi tắt game.
    /// Animation phần 1: thêm hàng HIỆU ỨNG — ĐẦY ĐỦ / GIẢM BỚT (<see cref="FxSettings"/>), cùng kiểu 2 nút. Bỏ trống = không có hàng này.
    /// Animation phần 5: thêm hàng ÂM THANH và NHẠC — BẬT / TẮT (<see cref="AudioService"/>). Bỏ trống = không có hàng.
    /// Bước B4 (Velvet, Figma 05): công tắc gạt Âm thanh / Nhạc nền / Rung / Hiệu ứng (Bật = đầy đủ) · nút "TIẾNG VIỆT ›" mở
    /// popup NGÔN NGỮ (Figma 71) · dòng cuối "Phiên bản … · ID …". Các ô kiểu cũ (cặp nút) để trống thì bỏ qua.
    /// </summary>
    public class SettingsPopup : PopupView
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private Button vietnameseButton;
        [SerializeField] private Button englishButton;
        [SerializeField] private Button closeButton;
        [Header("Animation phần 1")]
        [SerializeField] private Button fxFullButton;
        [SerializeField] private Button fxReducedButton;
        [Header("Animation phần 5")]
        [SerializeField] private Button sfxOnButton;
        [SerializeField] private Button sfxOffButton;
        [SerializeField] private Button musicOnButton;
        [SerializeField] private Button musicOffButton;

        [Header("Velvet (bước B4, Figma 05) — để trống = kiểu cũ")]
        [SerializeField] private ToggleSwitch sfxToggle;
        [SerializeField] private ToggleSwitch musicToggle;
        [SerializeField] private ToggleSwitch vibrateToggle;
        [Tooltip("Bật = HIỆU ỨNG đầy đủ, Tắt = giảm bớt.")]
        [SerializeField] private ToggleSwitch fxToggle;
        [SerializeField] private Button languageButton;
        [SerializeField] private TMPro.TextMeshProUGUI languageLabel;
        [SerializeField] private LanguagePopup languagePopup;
        [Tooltip("\"Phiên bản 1.0.0 · ID 8F2K-19\".")]
        [SerializeField] private TMPro.TextMeshProUGUI versionText;

        public event Action Closed;

        /// <summary>Bước Cheat (Docs 88): vừa làm đúng thao tác ẩn — 3 vòng Âm thanh → Nhạc nền → Rung trong 15 giây.</summary>
        public event Action CheatGestureDone;

        private readonly Core.Rules.CheatGesture _cheat = new Core.Rules.CheatGesture();

        private void Awake()
        {
            if (vietnameseButton != null) vietnameseButton.onClick.AddListener(() => Pick(StringTable.Vietnamese));
            if (englishButton != null) englishButton.onClick.AddListener(() => Pick(StringTable.English));
            if (sfxToggle != null) sfxToggle.Toggled += on => { AudioService.SetSfxOn(on); CheatTap(Core.Rules.CheatSwitch.Sound); };
            if (musicToggle != null) musicToggle.Toggled += on => { AudioService.SetMusicOn(on); CheatTap(Core.Rules.CheatSwitch.Music); };
            if (vibrateToggle != null) vibrateToggle.Toggled += on =>
            {
                Haptics.SetOn(on);
                if (on) Haptics.Pulse(); // rung thử 1 lần khi bật
                CheatTap(Core.Rules.CheatSwitch.Vibrate);
            };
            if (fxToggle != null) fxToggle.Toggled += on => FxSettings.SetReduced(!on);
            // Bản sửa B4: Cài đặt không có hàng Hiệu ứng → luôn đầy đủ (máy đã lưu "giảm bớt" từ trước cũng trả về)
            if (fxToggle == null && fxFullButton == null && fxReducedButton == null) FxSettings.SetReduced(false);
            if (languageButton != null) languageButton.onClick.AddListener(() => { if (languagePopup != null) languagePopup.Show(); });
            if (fxFullButton != null) fxFullButton.onClick.AddListener(() => PickFx(false));
            if (fxReducedButton != null) fxReducedButton.onClick.AddListener(() => PickFx(true));
            if (sfxOnButton != null) sfxOnButton.onClick.AddListener(() => AudioService.SetSfxOn(true));
            if (sfxOffButton != null) sfxOffButton.onClick.AddListener(() => AudioService.SetSfxOn(false));
            if (musicOnButton != null) musicOnButton.onClick.AddListener(() => AudioService.SetMusicOn(true));
            if (musicOffButton != null) musicOffButton.onClick.AddListener(() => AudioService.SetMusicOn(false));
            closeButton.onClick.AddListener(() =>
            {
                Hide();
                Closed?.Invoke();
            });
            AudioService.Changed += Refresh;
            Loc.Changed += Refresh;
        }

        private void OnDestroy()
        {
            AudioService.Changed -= Refresh;
            Loc.Changed -= Refresh;
        }

        /// <summary>Đóng Cài đặt (kể cả tắt ngay khi chơi lại / đổi màn) → đóng luôn popup NGÔN NGỮ nếu đang mở.</summary>
        private void OnDisable()
        {
            if (languagePopup != null && languagePopup.gameObject.activeSelf) languagePopup.HideImmediate();
        }

        public void Show()
        {
            _cheat.Reset();
            Refresh();
            Open();
        }

        private void CheatTap(Core.Rules.CheatSwitch which)
        {
            if (_cheat.Press(which, Time.unscaledTimeAsDouble)) CheatGestureDone?.Invoke();
        }

        private void Pick(string language)
        {
            Loc.SetLanguage(language);
            Refresh();
        }

        private void PickFx(bool reduced)
        {
            FxSettings.SetReduced(reduced);
            Refresh();
        }

        private void Refresh()
        {
            // Velvet: công tắc nhảy ngay về đúng trạng thái đã lưu (không trượt)
            if (sfxToggle != null) sfxToggle.SetOn(AudioService.SfxOn);
            if (musicToggle != null) musicToggle.SetOn(AudioService.MusicOn);
            if (vibrateToggle != null) vibrateToggle.SetOn(Haptics.On);
            if (fxToggle != null) fxToggle.SetOn(!FxSettings.Reduced);
            if (languageLabel != null)
                languageLabel.text = Loc.Format("lang.button", Loc.Get(Loc.IsEnglish ? "lang.en" : "lang.vi").ToUpperInvariant());
            if (versionText != null) versionText.text = Loc.Format("settings.version", Application.version, PlayerId);

            if (theme == null || vietnameseButton == null || englishButton == null) return;
            bool en = Loc.IsEnglish;
            vietnameseButton.image.sprite = en ? theme.buttonPurple : theme.buttonTeal;
            englishButton.image.sprite = en ? theme.buttonTeal : theme.buttonPurple;
            bool reduced = FxSettings.Reduced;
            if (fxFullButton != null) fxFullButton.image.sprite = reduced ? theme.buttonPurple : theme.buttonTeal;
            if (fxReducedButton != null) fxReducedButton.image.sprite = reduced ? theme.buttonTeal : theme.buttonPurple;
            Pair(sfxOnButton, sfxOffButton, AudioService.SfxOn);
            Pair(musicOnButton, musicOffButton, AudioService.MusicOn);
        }

        /// <summary>
        /// Bước B4: mã người chơi ngắn kiểu "8F2K-19" (4 chữ / số + 2 số), tạo ngẫu nhiên 1 lần rồi lưu trong máy.
        /// Chỉ để hiển thị (hỗ trợ / báo lỗi), chưa gắn tài khoản.
        /// </summary>
        public static string PlayerId
        {
            get
            {
                const string key = "player_id";
                string id = PlayerPrefs.GetString(key, "");
                if (id.Length > 0) return id;
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // bỏ I, O, 0, 1 dễ nhầm
                var rng = new System.Random();
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < 4; i++) sb.Append(chars[rng.Next(chars.Length)]);
                sb.Append('-').Append(rng.Next(10, 100));
                id = sb.ToString();
                PlayerPrefs.SetString(key, id);
                PlayerPrefs.Save();
                return id;
            }
        }

        /// <summary>Cặp nút BẬT / TẮT: nút đang chọn màu teal, nút còn lại màu tím.</summary>
        private void Pair(Button on, Button off, bool isOn)
        {
            if (on != null) on.image.sprite = isOn ? theme.buttonTeal : theme.buttonPurple;
            if (off != null) off.image.sprite = isOn ? theme.buttonPurple : theme.buttonTeal;
        }
    }
}

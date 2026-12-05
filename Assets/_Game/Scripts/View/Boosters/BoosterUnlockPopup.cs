using System;
using SuitMerge.Core.Level;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D3 (Figma 28 "MỞ KHÓA ĐỔI LÁ"): booster mới mở — ổ khoá vàng, "Màn 12 · Booster mới", minh hoạ (lá thật),
    /// mô tả + ghi chú, "Quà mở khóa: [icon] ×N". Docs 106: chỉ 1 nút ĐÃ HIỂU (bỏ DÙNG THỬ NGAY, ✕). Mỗi booster 1 khối minh hoạ riêng.
    /// </summary>
    public class BoosterUnlockPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI noteText;
        [SerializeField] private Image giftIcon;
        [SerializeField] private TextMeshProUGUI giftText;
        [Tooltip("Icon booster theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [Tooltip("Khối minh hoạ theo thứ tự Undo, Swap, Hammer, Joker (trống = không có).")]
        [SerializeField] private GameObject[] illustrations = Array.Empty<GameObject>();
        [SerializeField] private Button tryButton;
        [Tooltip("Docs 104: chữ trên nút — Hoàn tác ghi ĐÃ HIỂU (đầu màn chưa có gì để hoàn tác thử; L4 dựng sẵn lá đặt nhầm).")]
        [SerializeField] private TextMeshProUGUI tryLabel;
        [SerializeField] private Button closeButton;

        /// <summary>Đóng popup; true = bấm ĐÃ HIỂU (nút chính) → bàn tay hướng dẫn chạm ô booster.</summary>
        public event Action<BoosterType, bool> Closed;

        private BoosterType _type;
        private int _levelId;
        private int _gift;

        private void Awake()
        {
            tryButton.onClick.AddListener(() => Close(true));
            if (closeButton != null) closeButton.onClick.AddListener(() => Close(false)); // Docs 106: bộ dựng mới bỏ ✕
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        private void Close(bool tryNow)
        {
            Hide();
            Closed?.Invoke(_type, tryNow);
        }

        public void Show(BoosterType type, int levelId, int gift)
        {
            _type = type;
            _levelId = levelId;
            _gift = gift;
            for (int i = 0; i < illustrations.Length; i++)
                if (illustrations[i] != null) illustrations[i].SetActive(i == (int)type);
            if ((int)type < icons.Length && icons[(int)type] != null) giftIcon.sprite = icons[(int)type];
            Refresh();
            Open();
        }

        private void Refresh()
        {
            titleText.text = Loc.Format("booster.unlock_title", BoosterText.Upper(_type));
            if (subText != null) subText.text = Loc.Format("booster.unlock_sub", _levelId); // Docs 104: bộ dựng mới bỏ dòng này
            descText.text = Loc.Get("booster.short." + BoosterText.Key(_type));
            noteText.text = TextAccent.Apply(Loc.Get("booster.note." + BoosterText.Key(_type)), descText.color);
            if (tryLabel != null)
            {
                var label = tryLabel.GetComponent<LocalizedLabel>();
                const string key = "btn.got_it"; // Docs 106: popup giới thiệu chỉ còn ĐÃ HIỂU (cả 4 booster)
                if (label != null) label.Key = key;
                else tryLabel.text = Loc.Get(key);
            }
            giftText.text = "×" + _gift;
        }
    }
}

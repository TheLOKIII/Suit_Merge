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
    /// Bước D3 (Figma 37 Hoàn tác · 38 Đổi lá): hướng dẫn booster lần đầu bấm ô — tên, "Mở ở màn 4", ô TRƯỚC → SAU
    /// (lá thật), mô tả + ghi chú, ĐÃ HIỂU (App dùng booster luôn sau khi đóng).
    /// </summary>
    public class BoosterGuidePopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI noteText;
        [Tooltip("Khối minh hoạ TRƯỚC → SAU theo thứ tự Undo, Swap, Hammer, Joker (trống = không có).")]
        [SerializeField] private GameObject[] illustrations = Array.Empty<GameObject>();
        [SerializeField] private Button okButton;

        public event Action<BoosterType> Closed;

        private BoosterType _type;
        private int _unlockLevel;

        private void Awake()
        {
            okButton.onClick.AddListener(() =>
            {
                Hide();
                Closed?.Invoke(_type);
            });
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        public void Show(BoosterType type, int unlockLevel)
        {
            _type = type;
            _unlockLevel = unlockLevel;
            for (int i = 0; i < illustrations.Length; i++)
                if (illustrations[i] != null) illustrations[i].SetActive(i == (int)type);
            Refresh();
            Open();
        }

        private void Refresh()
        {
            titleText.text = BoosterText.Upper(_type);
            if (levelText != null) levelText.text = Loc.Format("booster.guide_level", _unlockLevel); // Docs 106: bộ dựng mới bỏ dòng này
            descText.text = Loc.Get("booster.short." + BoosterText.Key(_type));
            noteText.text = TextAccent.Apply(Loc.Get("booster.note." + BoosterText.Key(_type)), descText.color);
        }
    }
}

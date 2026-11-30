using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1: công cụ thử — chọn level bất kỳ (thay bảng chọn level cũ). CHỈ hiện trong Unity Editor;
    /// bản build tự ẩn cả nút lẫn bảng. Nút level sinh lúc chạy từ <see cref="template"/>.
    /// </summary>
    public class DevLevelPicker : MonoBehaviour
    {
        [SerializeField] private Button openButton;
        [Tooltip("Bảng chọn (phủ màn hình, có nền tối).")]
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform grid;
        [Tooltip("Nút mẫu (ẩn) — mỗi level nhân bản 1 cái, chữ = số level.")]
        [SerializeField] private Button template;
        [SerializeField] private Button closeButton;

        public event Action<int> LevelChosen;

        private readonly List<GameObject> _spawned = new List<GameObject>();

        private void Awake()
        {
            if (!Application.isEditor)
            {
                if (openButton != null) openButton.gameObject.SetActive(false);
                if (panel != null) panel.SetActive(false);
                return;
            }
            openButton.onClick.AddListener(() => panel.SetActive(true));
            closeButton.onClick.AddListener(() => panel.SetActive(false));
            template.gameObject.SetActive(false);
            panel.SetActive(false);
        }

        /// <summary>Dựng lại nút theo danh sách id level.</summary>
        public void SetLevels(IReadOnlyList<int> ids)
        {
            if (!Application.isEditor) return;
            foreach (GameObject go in _spawned) Destroy(go);
            _spawned.Clear();
            foreach (int id in ids)
            {
                Button b = Instantiate(template, grid);
                b.gameObject.SetActive(true);
                b.name = "Level " + id;
                var label = b.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null) label.text = id.ToString();
                int chosen = id;
                b.onClick.AddListener(() =>
                {
                    panel.SetActive(false);
                    LevelChosen?.Invoke(chosen);
                });
                _spawned.Add(b.gameObject);
            }
        }
    }
}

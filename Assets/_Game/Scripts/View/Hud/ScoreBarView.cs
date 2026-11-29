using System.Collections;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// Bước B1 (Velvet, Figma 46): thanh điểm dưới HUD — nền 360×30, phần đầy co giãn từ trái, chữ "1.240 / 2.800", ngôi sao mốc.
    /// Level: chỉ hiện khi có mục tiêu ĐIỂM (mức = mục tiêu). Endless: luôn hiện, mức = kỷ lục.
    /// Chỉ hiển thị — HudView đưa điểm, LevelHudView / HudView đưa mức.
    /// </summary>
    public class ScoreBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform fill;
        [Tooltip("Bề rộng phần đầy khi đạt mức (= bề rộng nền).")]
        [SerializeField] private float fullWidth = 360f;
        [Tooltip("Bề rộng nhỏ nhất của phần đầy (2 mép bo góc 9-slice).")]
        [SerializeField] private float minWidth = 32f;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private RectTransform star;

        private int _score;
        private int _target;
        private bool _isGoal;
        private Coroutine _stamp;

        /// <summary>Thanh đang hiện.</summary>
        public bool Visible => gameObject.activeInHierarchy;

        /// <summary>Tâm ngôi sao — đích bay của chữ điểm ♦ / bản sao mục tiêu ĐIỂM.</summary>
        public Vector3 StarWorld => star != null ? star.TransformPoint(star.rect.center) : transform.position;

        /// <summary>
        /// Mức cần đạt. <paramref name="target"/> ≤ 0: ẩn thanh, trừ khi <paramref name="alwaysVisible"/>
        /// (Endless chưa có kỷ lục → chỉ ghi điểm, thanh rỗng).
        /// </summary>
        /// <param name="isGoal">Bản sửa B3: thanh là MỤC TIÊU ĐIỂM của level → chữ "MỤC TIÊU ĐIỂM  1.240 / 2.800".</param>
        public void SetTarget(int target, bool alwaysVisible = false, bool isGoal = false)
        {
            _target = Mathf.Max(0, target);
            _isGoal = isGoal;
            bool on = _target > 0 || alwaysVisible;
            if (gameObject.activeSelf != on) gameObject.SetActive(on);
            Redraw();
        }

        public void SetScore(int score)
        {
            _score = Mathf.Max(0, score);
            Redraw();
        }

        /// <summary>Viết lại số theo ngôn ngữ (dấu phân cách nghìn).</summary>
        public void RefreshLanguage() => Redraw();

        /// <summary>Mục tiêu ĐIỂM vừa đạt: ngôi sao nảy 0 → 1,4 → 1.</summary>
        public void Stamp()
        {
            if (!isActiveAndEnabled || star == null) return;
            if (_stamp != null) StopCoroutine(_stamp);
            _stamp = StartCoroutine(StampRoutine());
        }

        private IEnumerator StampRoutine()
        {
            yield return Tween.Run(0.35f, k =>
            {
                float s = k < 0.45f ? Mathf.Lerp(1f, 1.4f, Ease.OutCubic(k / 0.45f)) : Mathf.Lerp(1.4f, 1f, Ease.OutBack((k - 0.45f) / 0.55f));
                star.localScale = Vector3.one * s;
            });
            star.localScale = Vector3.one;
            _stamp = null;
        }

        private void OnDisable()
        {
            _stamp = null;
            if (star != null) star.localScale = Vector3.one;
        }

        private void Redraw()
        {
            float k = _target > 0 ? Mathf.Clamp01(_score / (float)_target) : 0f;
            if (fill != null)
            {
                bool show = k > 0f;
                if (fill.gameObject.activeSelf != show) fill.gameObject.SetActive(show);
                fill.sizeDelta = new Vector2(Mathf.Lerp(minWidth, fullWidth, k), fill.sizeDelta.y);
            }
            if (label == null) return;
            string value = _target > 0 ? Loc.Number(_score) + " / " + Loc.Number(_target) : Loc.Number(_score);
            label.text = _isGoal && _target > 0 ? Loc.Format("hud.bar_goal", value) : value;
        }
    }
}

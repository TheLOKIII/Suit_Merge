using System.Collections;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2: số coin trong ví (Home, Cửa hàng) — khi tăng / giảm thì đếm dần tới số mới (0,5 giây, giờ thực).
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class CoinCounter : MonoBehaviour
    {
        private const float Duration = 0.5f;

        private TMP_Text _text;
        private long _shown = -1;
        private long _target;
        private Coroutine _run;

        private TMP_Text Text => _text != null ? _text : (_text = GetComponent<TMP_Text>());

        /// <summary>Đặt số coin; <paramref name="animate"/> = đếm dần từ số đang hiện.</summary>
        public void Set(long value, bool animate)
        {
            _target = value;
            if (_run != null)
            {
                StopCoroutine(_run);
                _run = null;
            }
            if (!animate || _shown < 0 || _shown == value || !isActiveAndEnabled)
            {
                Show(value);
                return;
            }
            _run = StartCoroutine(CountTo(_shown, value));
        }

        private void OnDisable()
        {
            if (_run == null) return;
            _run = null;
            Show(_target);
        }

        private IEnumerator CountTo(long from, long to)
        {
            float t = 0f;
            while (t < Duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(Mathf.Clamp01(t / Duration));
                Show((long)Mathf.Round(Mathf.Lerp(from, to, k)));
                yield return null;
            }
            Show(to);
            _run = null;
        }

        private void Show(long value)
        {
            _shown = value;
            Text.text = Loc.Number(value);
        }
    }
}

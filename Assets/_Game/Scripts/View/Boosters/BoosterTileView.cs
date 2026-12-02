using System;
using System.Collections;
using SuitMerge.Core.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D2 (Figma 46): 1 ô booster 102×102 — icon 64, huy hiệu số lượt (góc trên phải), ổ khoá + nhãn "L12" khi chưa mở.
    /// Trạng thái: Khoá · Thường · Mờ (chưa dùng được, vẫn bấm được) · Đang chọn (D4) · Nhấn (ảnh Pressed khi giữ tay).
    /// </summary>
    public class BoosterTileView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private Image tile;
        [SerializeField] private Image icon;
        [SerializeField] private GameObject countBadge;
        [SerializeField] private Image countBadgeImage;
        [SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private GameObject lockBadge;
        [SerializeField] private Image lockBadgeImage;
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Ảnh (bộ dựng gán Velvet; theme đổi qua SetSprites)")]
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite pressedSprite;
        [SerializeField] private Sprite selectedSprite;
        [SerializeField] private Sprite disabledSprite;

        [SerializeField] private Color lockedIconColor = new Color(0.62f, 0.6f, 0.66f, 0.8f);
        [SerializeField] private Color dimIconColor = new Color(1f, 1f, 1f, 0.45f);

        public event Action Clicked;

        private BoosterTileState _state = BoosterTileState.Locked;
        private bool _selected;
        private bool _pressed;
        private Coroutine _shake;
        private Vector2 _home;
        private bool _homeSaved;

        public RectTransform Rect => (RectTransform)transform;
        /// <summary>Chữ "L12" dưới ô khoá.</summary>
        public TextMeshProUGUI LevelLabel => levelText;

        /// <summary>Bước G2: icon booster theo theme (null = giữ ảnh đang dùng).</summary>
        public void SetIcon(Sprite sprite)
        {
            if (icon != null && sprite != null) icon.sprite = sprite;
        }

        public void SetSprites(Sprite normal, Sprite pressed, Sprite selected, Sprite disabled, Sprite badgeCount, Sprite badgeLock)
        {
            if (normal != null) normalSprite = normal;
            if (pressed != null) pressedSprite = pressed;
            if (selected != null) selectedSprite = selected;
            if (disabled != null) disabledSprite = disabled;
            if (badgeCount != null && countBadgeImage != null) countBadgeImage.sprite = badgeCount;
            if (badgeLock != null && lockBadgeImage != null) lockBadgeImage.sprite = badgeLock;
            Refresh();
        }

        public void SetLabelStyle(Color color, Material material)
        {
            if (levelText == null) return;
            levelText.color = color;
            if (material != null) levelText.fontSharedMaterial = material;
        }

        /// <param name="unlockLabel">Chữ dưới ô khi khoá ("L12"); null = không có chữ.</param>
        public void Show(BoosterTileState state, int count, string unlockLabel)
        {
            _state = state;
            bool locked = state == BoosterTileState.Locked;
            if (countBadge != null) countBadge.SetActive(!locked);
            if (countText != null) countText.text = Mathf.Max(0, count).ToString();
            if (lockBadge != null) lockBadge.SetActive(locked);
            if (levelText != null)
            {
                levelText.gameObject.SetActive(locked && !string.IsNullOrEmpty(unlockLabel));
                levelText.text = unlockLabel ?? string.Empty;
            }
            Refresh();
        }

        /// <summary>Viền sáng "đang chọn" (Búa / Joker chờ chọn ô — bước D4).</summary>
        public void SetSelected(bool selected)
        {
            _selected = selected;
            Refresh();
        }

        private Coroutine _pulse;

        /// <summary>Bước D3: nhịp phóng to / thu nhỏ + viền sáng mời bấm (sau DÙNG THỬ NGAY, gợi ý L4).</summary>
        public void SetPulse(bool on)
        {
            if (_pulse != null) StopCoroutine(_pulse);
            _pulse = null;
            transform.localScale = Vector3.one;
            if (on && isActiveAndEnabled) _pulse = StartCoroutine(PulseRoutine());
            else SetSelected(false);
        }

        private IEnumerator PulseRoutine()
        {
            for (float t = 0f; ; t += Time.unscaledDeltaTime)
            {
                float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 0.9f); // 0 → 1 → 0 mỗi 0,9 giây
                transform.localScale = Vector3.one * (1f + 0.08f * k);
                SetSelected(k > 0.5f);
                yield return null;
            }
        }

        /// <summary>Lắc ngang ngắn khi bấm ô khoá / không dùng được.</summary>
        public void Shake()
        {
            if (!isActiveAndEnabled) return;
            if (!_homeSaved)
            {
                _home = Rect.anchoredPosition;
                _homeSaved = true;
            }
            if (_shake != null) StopCoroutine(_shake);
            _shake = StartCoroutine(ShakeRoutine());
        }

        private IEnumerator ShakeRoutine()
        {
            const float duration = 0.32f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = 1f - t / duration;
                Rect.anchoredPosition = _home + new Vector2(Mathf.Sin(t * 60f) * 7f * k, 0f);
                yield return null;
            }
            Rect.anchoredPosition = _home;
            _shake = null;
        }

        private void OnDisable()
        {
            if (_pulse != null) StopCoroutine(_pulse);
            _pulse = null;
            transform.localScale = Vector3.one;
            if (_shake != null && _homeSaved) Rect.anchoredPosition = _home;
            _shake = null;
            _pressed = false;
        }

        private void Refresh()
        {
            if (tile != null)
            {
                Sprite s = _state == BoosterTileState.Normal ? normalSprite : disabledSprite;
                if (_selected && selectedSprite != null) s = selectedSprite;
                else if (_pressed && _state != BoosterTileState.Locked && pressedSprite != null) s = pressedSprite;
                if (s != null) tile.sprite = s;
            }
            if (icon != null)
                icon.color = _state == BoosterTileState.Locked ? lockedIconColor
                    : _state == BoosterTileState.Dim && !_selected ? dimIconColor : Color.white;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressed = true;
            Refresh();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_pressed) return;
            _pressed = false;
            Refresh();
        }

        public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
    }
}

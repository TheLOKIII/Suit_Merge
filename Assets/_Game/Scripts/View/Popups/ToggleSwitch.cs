using System;
using System.Collections;
using SuitMerge.View.Animation;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước B4 (Velvet, Figma 05): công tắc gạt — rãnh đổi ảnh Bật (xanh) / Tắt (xám), núm tròn trượt phải / trái.
    /// Bấm vào cả công tắc để đổi. Chỉ hiển thị + báo <see cref="Toggled"/>; ai dùng thì tự lưu giá trị.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ToggleSwitch : MonoBehaviour
    {
        [SerializeField] private Image track;
        [SerializeField] private Sprite trackOn;
        [SerializeField] private Sprite trackOff;
        [SerializeField] private RectTransform knob;
        [Tooltip("Vị trí x (anchoredPosition) của núm khi Bật / Tắt.")]
        [SerializeField] private float knobOnX = 59f;
        [SerializeField] private float knobOffX = 5f;
        [SerializeField] private float slideDuration = 0.15f;

        /// <summary>Người chơi gạt công tắc (giá trị mới).</summary>
        public event Action<bool> Toggled;

        public bool IsOn { get; private set; }

        private Coroutine _slide;
        private bool _ready;

        private void Awake()
        {
            // Bước Âm thanh: công tắc có âm riêng theo hướng gạt, thay âm nút chung
            var press = GetComponent<ButtonPress>();
            if (press != null) press.MuteClick = true;
            GetComponent<Button>().onClick.AddListener(() =>
            {
                SetOn(!IsOn, animate: true);
                SfxId id = IsOn ? SfxId.ToggleOn : SfxId.ToggleOff;
                AudioService.Play(AudioService.Has(id) ? id : SfxId.Button, vary: false); // bảng âm thiếu ô → âm nút
                Toggled?.Invoke(IsOn);
            });
        }

        /// <summary>Đặt trạng thái. <paramref name="animate"/> = núm trượt (khi người chơi bấm), không thì nhảy ngay.</summary>
        public void SetOn(bool on, bool animate = false)
        {
            // Đã đúng trạng thái (vd Cài đặt làm mới ngay sau khi người chơi gạt) → không cắt ngang núm đang trượt
            if (_ready && on == IsOn) return;
            _ready = true;
            IsOn = on;
            if (track != null) track.sprite = on ? trackOn : trackOff;
            if (knob == null) return;
            if (_slide != null) StopCoroutine(_slide);
            _slide = null;
            float to = on ? knobOnX : knobOffX;
            if (animate && isActiveAndEnabled) _slide = StartCoroutine(Slide(to));
            else knob.anchoredPosition = new Vector2(to, knob.anchoredPosition.y);
        }

        private IEnumerator Slide(float to)
        {
            float from = knob.anchoredPosition.x;
            yield return Tween.Run(slideDuration, k => knob.anchoredPosition = new Vector2(Mathf.LerpUnclamped(from, to, k), knob.anchoredPosition.y),
                Ease.OutCubic, unscaled: true);
            knob.anchoredPosition = new Vector2(to, knob.anchoredPosition.y);
            _slide = null;
        }

        private void OnDisable()
        {
            _slide = null;
            if (knob != null) knob.anchoredPosition = new Vector2(IsOn ? knobOnX : knobOffX, knob.anchoredPosition.y);
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SuitMerge.View.Boosters
{
    /// <summary>Bước D4: báo chạm (toạ độ màn hình) của 1 Image nhận chạm — lớp tối / vùng bàn khi chọn mục tiêu booster.</summary>
    public class UiClickRelay : MonoBehaviour, IPointerClickHandler
    {
        public event Action<Vector2> Clicked;

        public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke(eventData.position);
    }
}

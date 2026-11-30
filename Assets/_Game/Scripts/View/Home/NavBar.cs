using System;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 02, Nav/Velvet/Navigation): thanh điều hướng 3 tab Cửa hàng · Trang chủ · Bộ sưu tập.
    /// Tab đang chọn nổi trên đế vàng kèm nhãn (<see cref="activeLooks"/>), tab còn lại chìm (<see cref="idleLooks"/>).
    /// </summary>
    public class NavBar : MonoBehaviour
    {
        public const int Shop = 0;
        public const int Home = 1;
        public const int Collection = 2;

        [Tooltip("Theo thứ tự: Cửa hàng, Trang chủ, Bộ sưu tập.")]
        [SerializeField] private Button[] tabs;
        [SerializeField] private GameObject[] activeLooks;
        [SerializeField] private GameObject[] idleLooks;

        /// <summary>Người chơi bấm sang tab khác.</summary>
        public event Action<int> TabChanged;

        public int Current { get; private set; } = Home;

        private void Awake()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                if (tabs[i] != null) tabs[i].onClick.AddListener(() => Select(index, notify: true));
            }
            Select(Current, notify: false);
        }

        public void Select(int tab, bool notify = false)
        {
            bool changed = tab != Current;
            Current = tab;
            for (int i = 0; i < tabs.Length; i++)
            {
                if (i < activeLooks.Length && activeLooks[i] != null) activeLooks[i].SetActive(i == tab);
                if (i < idleLooks.Length && idleLooks[i] != null) idleLooks[i].SetActive(i != tab);
            }
            if (notify && changed) TabChanged?.Invoke(tab);
        }
    }
}

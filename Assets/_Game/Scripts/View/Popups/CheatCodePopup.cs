using System;
using System.Collections;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước Cheat (02/12, Docs 88): popup "NHẬP MẬT MÃ" — 1 ô nhập (ẩn ký tự) + XÁC NHẬN / ✕.
    /// Kiểm mật mã do nơi gọi làm (<see cref="Submitted"/>); sai thì gọi <see cref="ShowWrong"/> (rung ô + chữ đỏ).
    /// </summary>
    public class CheatCodePopup : PopupView
    {
        [SerializeField] private TMP_InputField input;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button closeButton;
        [Tooltip("Dòng báo \"Sai mật mã\" (ẩn lúc đầu).")]
        [SerializeField] private TextMeshProUGUI errorText;

        public event Action<string> Submitted;

        private Coroutine _shake;

        private void Awake()
        {
            confirmButton.onClick.AddListener(Submit);
            closeButton.onClick.AddListener(Hide);
            if (input != null) input.onSubmit.AddListener(_ => Submit());
        }

        public void Show()
        {
            if (input != null) input.text = "";
            if (errorText != null) errorText.gameObject.SetActive(false);
            Open();
            if (input != null) input.ActivateInputField();
        }

        private void Submit() => Submitted?.Invoke(input != null ? input.text : "");

        public void ShowWrong()
        {
            if (errorText != null)
            {
                errorText.text = Loc.Get("cheat.code.wrong");
                errorText.gameObject.SetActive(true);
            }
            if (input == null) return;
            input.text = "";
            if (_shake != null) StopCoroutine(_shake);
            _shake = StartCoroutine(Shake((RectTransform)input.transform));
        }

        private static IEnumerator Shake(RectTransform rt)
        {
            Vector2 home = rt.anchoredPosition;
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                rt.anchoredPosition = home + new Vector2(Mathf.Sin(t * 60f) * 10f * (1f - t / 0.35f), 0f);
                yield return null;
            }
            rt.anchoredPosition = home;
        }
    }
}

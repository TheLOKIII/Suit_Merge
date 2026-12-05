using System.Text.RegularExpressions;
using UnityEngine;

namespace SuitMerge.View.Localization
{
    /// <summary>
    /// Docs 104 (04/12): từ khoá trong chuỗi mô tả cơ chế bọc *…* → tô màu nhấn (màu dòng chính của popup, đã theo theme) + đậm.
    /// Chỗ không cần nhấn thì <see cref="Strip"/> bỏ dấu *.
    /// </summary>
    public static class TextAccent
    {
        private static readonly Regex Marked = new Regex(@"\*([^*\n]+)\*");

        public static string Apply(string text, Color accent)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('*') < 0) return text;
            string hex = ColorUtility.ToHtmlStringRGB(accent);
            return Marked.Replace(text, m => $"<b><color=#{hex}>{m.Groups[1].Value}</color></b>");
        }

        public static string Strip(string text) =>
            string.IsNullOrEmpty(text) || text.IndexOf('*') < 0 ? text : Marked.Replace(text, m => m.Groups[1].Value);
    }
}

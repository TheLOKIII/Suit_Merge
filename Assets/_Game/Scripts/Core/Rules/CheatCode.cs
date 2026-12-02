using System;
using System.Security.Cryptography;
using System.Text;

namespace SuitMerge.Core.Rules
{
    /// <summary>
    /// Bước Cheat (02/12 — Docs 88): mật mã bật cheat. Code chỉ giữ mã băm SHA-256 (không ghi mật mã thẳng trong bản build).
    /// So khớp phân biệt hoa thường, bỏ khoảng trắng 2 đầu.
    /// </summary>
    public static class CheatCode
    {
        private const string Hash = "0faaa0488269397e270e9c8bb8322319716a47275250f5dd2b2a19a420695416";

        public static bool Check(string input) => Matches(input, Hash);

        /// <summary>So <paramref name="input"/> (bỏ khoảng trắng 2 đầu) với mã băm <paramref name="hash"/> — test dùng mật mã giả.</summary>
        public static bool Matches(string input, string hash) =>
            !string.IsNullOrEmpty(input) && string.Equals(Sha256(input.Trim()), hash, StringComparison.Ordinal);

        /// <summary>Mã băm của mật mã thật (test quét code: không có chữ nào trong code băm ra mã này).</summary>
        public static bool IsSecret(string word) => Matches(word, Hash);

        public static string Sha256(string text)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}

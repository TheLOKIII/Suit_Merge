using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước H (02/12, Docs 80 / 81): ảnh toàn app của Thủy Mặc / Neon theo chuẩn Velvet.
    /// Mỗi ảnh Velvet/&lt;Nhóm&gt;/&lt;Tên&gt;.png (nhóm ngoài màn chơi) phải có bản &lt;Theme&gt;/&lt;Nhóm&gt;/&lt;Tên&gt;.png
    /// cùng kích thước + cùng 9-slice (để khung / nút không méo khi đổi theme), guid riêng.
    /// Đọc thẳng file PNG / .meta (không cần Unity).
    /// </summary>
    public class AppSkinTests
    {
        private static readonly string[] Groups =
            { "Avatar", "Brand", "Button", "Currency", "Hero", "Home", "Loading", "Nav", "Popup", "Result", "Shop", "Tutorial", "UI" };

        /// <summary>Ảnh minh hoạ dùng chung mọi theme (bạn chốt 02/12: hình minh hoạ thiếu dùng ảnh Velvet).</summary>
        private static readonly HashSet<string> Shared = new HashSet<string> { "UI/UIPairBadge.png" };

        private static string _root;

        private static string Images
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game/ArtV4/Images/Velvet")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game/ArtV4/Images/Velvet.");
                return _root = Path.Combine(r, "Assets/_Game/ArtV4/Images/").Replace('\\', '/');
            }
        }

        private static IEnumerable<string> VelvetApp() =>
            Groups.Where(g => Directory.Exists(Images + "Velvet/" + g))
                .SelectMany(g => Directory.GetFiles(Images + "Velvet/" + g, "*.png").Select(f => g + "/" + Path.GetFileName(f)))
                .OrderBy(x => x, StringComparer.Ordinal);

        /// <summary>Kích thước PNG từ khối IHDR.</summary>
        private static (int w, int h) Size(string png)
        {
            using (var s = File.OpenRead(png))
            {
                var b = new byte[24];
                Assert.AreEqual(24, s.Read(b, 0, 24), png);
                int Be(int o) => (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
                return (Be(16), Be(20));
            }
        }

        private static string Border(string png)
        {
            Match m = Regex.Match(File.ReadAllText(png + ".meta"), @"spriteBorder: \{[^}]*\}");
            return m.Success ? m.Value : "";
        }

        private static string Guid(string png) => Regex.Match(File.ReadAllText(png + ".meta"), @"^guid: (\w+)", RegexOptions.Multiline).Groups[1].Value;

        [Test]
        public void InkNeon_HaveEveryVelvetAppSprite_SameSizeAndSlice()
        {
            var fails = new List<string>();
            int n = 0;
            foreach (string rel in VelvetApp())
            {
                if (Shared.Contains(rel)) continue;
                string v = Images + "Velvet/" + rel;
                foreach (string t in new[] { "Ink", "Neon" })
                {
                    string p = Images + t + "/" + rel;
                    if (!File.Exists(p)) { fails.Add(t + " thiếu " + rel); continue; }
                    if (!File.Exists(p + ".meta")) { fails.Add(t + " thiếu .meta " + rel); continue; }
                    if (Size(p) != Size(v)) fails.Add($"{t} {rel}: {Size(p)} ≠ Velvet {Size(v)}");
                    if (Border(p) != Border(v)) fails.Add($"{t} {rel}: 9-slice khác Velvet");
                    n++;
                }
            }
            Assert.IsEmpty(fails, string.Join("\n", fails));
            Assert.Greater(n, 200, "số ảnh theme quá ít (≈ 113 ảnh Velvet × 2 theme)");
        }

        [Test]
        public void ThemeSprites_HaveUniqueGuids()
        {
            var seen = new Dictionary<string, string>();
            foreach (string t in new[] { "Velvet", "Ink", "Neon" })
                foreach (string rel in VelvetApp())
                {
                    string p = Images + t + "/" + rel;
                    if (!File.Exists(p + ".meta")) continue;
                    string g = Guid(p);
                    Assert.IsFalse(seen.ContainsKey(g), $"guid trùng: {t}/{rel} và {(seen.TryGetValue(g, out string o) ? o : "")}");
                    seen[g] = t + "/" + rel;
                }
        }

        [Test]
        public void Builder_MapsAllAppGroups()
        {
            string src = File.ReadAllText(Path.Combine(Images, "../../Scripts/Editor/Builders/VelvetK3bBuilder.cs"));
            foreach (string g in Groups) StringAssert.Contains("\"" + g + "\"", src, "bộ dựng AppSkin thiếu nhóm " + g);
        }

        /// <summary>Bản sửa 02/12 (Docs 82): Thủy Mặc dùng ô bàn / ô HUD phẳng (tô màu từ dáng Velvet), không còn kiểu bong bóng mờ.</summary>
        [Test]
        public void Ink_FlatGameSprites_V2_SameSizeAsVelvet()
        {
            foreach (string n in new[] { "GameCell_Empty", "GameHudChip", "GameHudPanel" })
            {
                string v2 = Images + "Ink/Game/" + n + "V2.png";
                Assert.IsTrue(File.Exists(v2) && File.Exists(v2 + ".meta"), "thiếu " + v2);
                Assert.AreEqual(Size(Images + "Velvet/Game/" + n + ".png"), Size(v2), n);
                Assert.AreEqual(Border(Images + "Velvet/Game/" + n + ".png"), Border(v2), n + ": 9-slice khác Velvet");
            }
        }
    }
}

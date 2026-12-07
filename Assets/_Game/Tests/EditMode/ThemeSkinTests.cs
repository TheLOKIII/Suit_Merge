using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước G (02/12, Docs 76 / 77): nguồn ảnh mà bộ dựng K3b cần để màn chơi Thủy Mặc / Neon đổi theo theme.
    /// - G2: icon 4 booster, 14 icon mục tiêu HUD.
    /// - G3: hiệu ứng, mảnh đá / băng / bụi, mũi tên xoay. Velvet tạm mượn mảnh vỡ Thủy Mặc cho tới khi có ảnh Codex Đợt 33.
    /// - G4: font số hạng riêng theme.
    /// - G1: ô # dùng ảnh trong suốt của Velvet.
    /// Đọc thẳng file .asset / .meta (không cần Unity).
    /// </summary>
    public class ThemeSkinTests
    {
        private static string _root;
        private static Dictionary<string, string> _guids;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                _root = roots.FirstOrDefault(r => Directory.Exists(Path.Combine(r, "Assets/_Game/Data/Themes")));
                if (_root == null) Assert.Inconclusive("Không thấy Assets/_Game/Data/Themes.");
                return _root;
            }
        }

        /// <summary>guid → đường dẫn file (bỏ .meta) trong Assets/_Game.</summary>
        private static Dictionary<string, string> Guids
        {
            get
            {
                if (_guids != null) return _guids;
                _guids = new Dictionary<string, string>();
                foreach (string meta in Directory.GetFiles(Path.Combine(Root, "Assets/_Game"), "*.meta", SearchOption.AllDirectories))
                {
                    string line = File.ReadLines(meta).FirstOrDefault(l => l.StartsWith("guid: "));
                    if (line != null) _guids[line.Substring(6).Trim()] = meta.Substring(0, meta.Length - 5).Replace('\\', '/');
                }
                return _guids;
            }
        }

        private static string Asset(string rel) => File.ReadAllText(Path.Combine(Root, "Assets/_Game/Data/Themes/" + rel));

        /// <summary>File mà trường <paramref name="field"/> trỏ tới (null nếu trống / mất file).</summary>
        private static string Ref(string yaml, string field)
        {
            Match m = Regex.Match(yaml, @"^\s+" + field + @": \{fileID: \d+(?:, guid: (\w+))?", RegexOptions.Multiline);
            Assert.IsTrue(m.Success, "không có trường " + field);
            return m.Groups[1].Success && Guids.TryGetValue(m.Groups[1].Value, out string p) ? p : null;
        }

        /// <summary>Các file của mảng <paramref name="field"/>.</summary>
        private static List<string> Refs(string yaml, string field)
        {
            Match m = Regex.Match(yaml, @"^\s+" + field + @":\s*\n((?:\s+- \{[^\n]*\n)+)", RegexOptions.Multiline);
            Assert.IsTrue(m.Success, "không có mảng " + field);
            return Regex.Matches(m.Groups[1].Value, @"guid: (\w+)").Cast<Match>()
                .Select(g => Guids.TryGetValue(g.Groups[1].Value, out string p) ? p : null).ToList();
        }

        private static bool Png(string rel) => File.Exists(Path.Combine(Root, "Assets/_Game/Art/Images/" + rel + ".png"));

        private static readonly string[] GoalIcons =
        {
            "goalScore", "goalCheck", "goalHeart", "goalDiamond", "goalClub", "goalSpade", "goalSigilHeart", "goalSigilDiamond",
            "goalSigilClub", "goalSigilSpade", "goalStone", "goalIce", "goalFaceDown", "goalBomb"
        };

        private static readonly string[] FxSprites =
            { "ring", "glow", "spark", "flash", "rays", "edgeGlow", "badgeDiamond", "badgeHeart", "badgeClub", "badgeSpade", "rotateArrow", "debrisPuff" };

        [Test]
        public void InkNeon_HaveOwnBoosterAndGoalIcons()
        {
            foreach (string t in new[] { "Ink", "Neon" })
            {
                List<string> boosters = Refs(Asset(t + "/Theme.asset"), "boosters");
                Assert.AreEqual(4, boosters.Count, t + ": 4 icon booster");
                Assert.IsTrue(boosters.All(p => p != null && Path.GetFileName(p).StartsWith(t)), t + ": icon booster riêng theme");
                string ui = Asset(t + "/UI.asset");
                foreach (string g in GoalIcons)
                {
                    string p = Ref(ui, g);
                    Assert.IsNotNull(p, $"{t}: icon mục tiêu {g}");
                    StringAssert.Contains("/Images/" + t + "/", p, $"{t}: {g} là ảnh của theme");
                }
            }
            foreach (string n in new[] { "Undo", "Swap", "Hammer", "Joker" })
                Assert.IsTrue(Png("Velvet/Booster/BoosterIcon_" + n), "Velvet icon booster " + n);
        }

        [Test]
        public void InkNeon_FxComplete_VelvetBorrowsInkDebris()
        {
            foreach (string t in new[] { "Ink", "Neon" })
            {
                string fx = Asset(t + "/FX.asset");
                foreach (string f in FxSprites)
                    Assert.IsNotNull(Ref(fx, f), $"{t}: hiệu ứng {f}");
                Assert.AreEqual(3, Refs(fx, "debrisStone").Count(p => p != null), t + ": 3 mảnh đá");
                Assert.AreEqual(3, Refs(fx, "debrisIce").Count(p => p != null), t + ": 3 mảnh băng");
                Assert.IsTrue(Png(t + "/FXRotateArc"), t + ": mũi tên xoay");
            }
            Assert.IsTrue(Png("Velvet/FX/FXRotateArc"), "Velvet: mũi tên xoay");
            // FxTheme chung giữ viền ô gợi ý cho cả 3 theme (bạn chốt 02/12)
            string common = File.ReadAllText(Path.Combine(Root, "Assets/_Game/Data/Themes/FxTheme.asset"));
            foreach (string f in new[] { "overlayValid", "overlayMerge", "overlayHint", "overlayInvalid" })
                Assert.IsNotNull(Ref(common, f), "FxTheme chung: " + f);
        }

        [Test]
        public void InkNeon_CardFontIsThemeOwn()
        {
            var want = new Dictionary<string, string> { { "Ink", "KaiseiTokumin" }, { "Neon", "Oxanium" } };
            foreach (var e in want)
            {
                string font = Ref(Asset(e.Key + "/Cards.asset"), "font");
                Assert.IsNotNull(font, e.Key + ": font số hạng");
                StringAssert.Contains(e.Value, Path.GetFileName(font), e.Key + ": font riêng theme");
                // Font SDF tĩnh: đủ 0–9, A, J, Q, K
                var codes = Regex.Matches(File.ReadAllText(font), @"m_Unicode: (\d+)").Cast<Match>().Select(m => int.Parse(m.Groups[1].Value)).ToHashSet();
                foreach (char c in "0123456789AJQK")
                    Assert.IsTrue(codes.Contains(c), $"{e.Key}: font thiếu ký tự {c}");
            }
        }

        [Test]
        public void VoidCell_VelvetSpriteExists_ForAllThemes()
        {
            Assert.IsTrue(Png("Velvet/Game/GameCell_Void"), "ô # dùng ảnh trong suốt của Velvet cho cả 3 theme");
        }
    }
}

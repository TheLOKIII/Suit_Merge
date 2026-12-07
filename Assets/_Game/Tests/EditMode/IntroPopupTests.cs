using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 106 (04/12): popup giới thiệu cái mới chỉ còn 1 nút ĐÃ HIỂU (không ĐỂ SAU / DÙNG THỬ NGAY / ✕, không popup thứ 2,
    /// không dòng "Mở ở màn N") · chữ khung nội dung không tràn · huỷ Búa = bấm lại ô Búa · icon mục tiêu ô ấn chất bất kỳ · tay V3.
    /// </summary>
    public class IntroPopupTests
    {
        private static string _root;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        private static string Src(string rel) => File.ReadAllText(Root + "Assets/_Game/" + rel);

        /// <summary>Thân 1 hàm (từ chữ ký tới hàm kế) — đủ để soi bộ dựng.</summary>
        private static string Body(string code, string signature)
        {
            int i = code.IndexOf(signature, StringComparison.Ordinal);
            Assert.GreaterOrEqual(i, 0, "không thấy " + signature);
            int j = code.IndexOf("\n        private static ", i + signature.Length, StringComparison.Ordinal);
            int k = code.IndexOf("\n        public static ", i + signature.Length, StringComparison.Ordinal);
            int end = new[] { j, k, code.Length }.Where(x => x > 0).Min();
            return code.Substring(i, end - i);
        }

        [Test]
        public void IntroPopups_OnlyGotItButton()
        {
            string d3 = Src("Scripts/Editor/Builders/BoosterUnlockBuilder.cs");
            string unlock = Body(d3, "private static BoosterUnlockPopup BuildUnlock(");
            StringAssert.DoesNotContain("\"btn.try_now\"", unlock, "MỞ KHÓA booster: bỏ DÙNG THỬ NGAY");
            StringAssert.DoesNotContain("CloseButton(", unlock, "MỞ KHÓA booster: bỏ ✕");
            StringAssert.Contains("\"btn.got_it\"", unlock);

            string guide = Body(d3, "private static BoosterGuidePopup BuildGuide(");
            StringAssert.DoesNotContain("Mở ở màn 4", guide, "popup hướng dẫn booster: bỏ dòng Mở ở màn N");

            string b2 = Body(Src("Scripts/Editor/Builders/InGamePopupBuilder.cs"), "private static UnlockPopup BuildUnlock(");
            StringAssert.DoesNotContain("\"btn.later\"", b2, "CƠ CHẾ MỚI: bỏ ĐỂ SAU");
            StringAssert.Contains("\"btn.got_it\"", b2);

            string popup = Src("Scripts/View/Boosters/BoosterUnlockPopup.cs");
            StringAssert.DoesNotContain("\"btn.try_now\"", popup);
        }

        [Test]
        public void UnlockClosed_MarksGuideSeen_ForEveryBooster()
        {
            string c = Src("Scripts/App/BoosterController.cs");
            Match m = Regex.Match(c, @"private void OnUnlockClosed\(BoosterType type, bool tryNow\)\s*\{\s*SaveData\.SetBoosterGuideSeen\(type, true\);");
            Assert.IsTrue(m.Success, "đóng MỞ KHÓA = đã xem hướng dẫn (không popup thứ 2 khi bấm ô) cho cả 4 booster");
        }

        [Test]
        public void Hammer_CancelOnlyByTile()
        {
            string overlay = Src("Scripts/View/Boosters/BoosterTargetOverlay.cs");
            StringAssert.DoesNotContain("c.Clicked += _ => Cancelled", overlay, "chạm vùng tối không huỷ");
            string boot = Src("Scripts/App/GameBootstrap.BoostersAndRevive.cs");
            string tap = Body(boot.Replace("        private void OnHammerTap", "        private static OnHammerTap_"), "private static OnHammerTap_");
            int invalid = tap.IndexOf("BoosterDenyReason.None)", StringComparison.Ordinal);
            int firstReturn = tap.IndexOf("return;", invalid, StringComparison.Ordinal);
            StringAssert.DoesNotContain("CancelHammer", tap.Substring(invalid, firstReturn - invalid), "chạm ô không đập được: không huỷ");
            StringAssert.Contains("RaiseAboveOverlay(BoosterType.Hammer)", boot, "ô Búa nổi trên lớp tối để bấm lại");
            StringAssert.Contains("RaiseAboveOverlay(null)", boot);
            string c = Src("Scripts/App/BoosterController.cs");
            StringAssert.Contains("if (type == BoosterType.Hammer && game.InHammerMode)", c, "bấm lại ô Búa = huỷ");
            string d4 = Body(Src("Scripts/Editor/Builders/HammerJokerBuilder.cs"), "private static BoosterTargetOverlay BuildOverlay(");
            StringAssert.DoesNotContain("CloseButton(", d4, "bỏ ✕ trên băng");
            string strings = Src("Data/Localization/Resources/strings.json");
            StringAssert.Contains("Bấm lại Búa để huỷ", strings);
            StringAssert.Contains("Tap Hammer again to cancel", strings);
        }

        /// <summary>Dòng chính ≤ 2 dòng (~64 ký tự ở cỡ 16 trong khung 334), dòng phụ ≤ 3 dòng ở cỡ 13 (~130 ký tự).</summary>
        [Test]
        public void ContentBox_StringsFit()
        {
            string json = Src("Data/Localization/Resources/strings.json");
            int n = 0;
            foreach (Match m in Regex.Matches(json,
                         "\"((?:blocker\\.\\w+\\.(?:desc|note))|(?:booster\\.(?:short|note)\\.\\w+))\":\\s*\\{\\s*\"vi\":\\s*\"((?:[^\"\\\\]|\\\\.)*)\",\\s*\"en\":\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
            {
                bool head = m.Groups[1].Value.EndsWith(".desc") || m.Groups[1].Value.Contains(".short.");
                foreach (string raw in new[] { m.Groups[2].Value, m.Groups[3].Value })
                {
                    string t = Regex.Replace(raw, "<[^>]+>|\\*", "");
                    Assert.LessOrEqual(t.Length, head ? 64 : 130, m.Groups[1].Value + ": " + t);
                    n++;
                }
            }
            Assert.GreaterOrEqual(n, 30, "5 vật cản × 2 + 4 booster × 2, mỗi khoá 2 ngôn ngữ");
            string d3 = Src("Scripts/Editor/Builders/BoosterUnlockBuilder.cs");
            StringAssert.Contains("AddComponent<ContentBoxLayout>()", d3, "dòng phụ nằm ngay dưới dòng chính");
            StringAssert.Contains("head.fontSizeMin = 16f;", d3);
            StringAssert.Contains("Wrap(Line(panel, \"Mô tả\"", d3, "dòng chính được xuống dòng");
        }

        [TestCase("Velvet", "Velvet/Goal/GoalIcon_SigilAny.png")]
        [TestCase("Ink", "Ink/GoalSigilAny.png")]
        [TestCase("Neon", "Neon/GoalSigilAny.png")]
        public void SigilAnyGoalIcon_OneBigIcon(string theme, string file)
        {
            string png = Root + "Assets/_Game/Art/Images/" + file;
            Assert.IsTrue(File.Exists(png), file);
            string meta = File.ReadAllText(png + ".meta");
            string guid = Regex.Match(meta, "^guid: ([0-9a-f]{32})", RegexOptions.Multiline).Groups[1].Value;
            string ui = Src("Data/Themes/" + theme + "/UI.asset");
            StringAssert.Contains("goalSigilAny: {fileID: 21300000, guid: " + guid, ui, theme + " gán icon ô ấn chung");

            IceGoalArtTests.Png p = IceGoalArtTests.Png.Load(png);
            int minX = p.Width, minY = p.Height, maxX = -1, maxY = -1;
            for (int y = 0; y < p.Height; y++)
                for (int x = 0; x < p.Width; x++)
                    if (p.Alpha(x, y) > 40)
                    {
                        minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                        minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                    }
            Assert.GreaterOrEqual((maxX - minX + 1) / (double)p.Width, 0.75, "icon to gần hết ảnh (không phải 4 icon tí hon)");
            Assert.Greater(minX, 0, "không chạm mép ảnh → nằm trọn trong ô");
            Assert.Less(maxY, p.Height - 1);

            string goal = Src("Scripts/View/Hud/GoalItemView.cs");
            StringAssert.Contains("theme.goalSigilAny).rectTransform, size)", goal);
        }

        [Test]
        public void BlockerPopupHand_TiltedV3()
        {
            string s = Src("Scripts/View/Popups/BlockerGuidePopup.cs");
            StringAssert.Contains("HandTilt = 20f", s);
            StringAssert.Contains("240f / 480f, 1f - 36f / 596f", s, "đầu ngón V3 làm tâm xoay");
            Assert.IsTrue(File.Exists(Root + "Assets/_Game/Art/Images/Common/UI/CommonUIHandPointerV3.png"), "Codex Đợt 35 đã giao tay V3");
        }
    }
}

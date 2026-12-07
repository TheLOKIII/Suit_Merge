using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 104 (04/12): rà mọi màn có hướng dẫn / lá gợi ý / booster mới — bàn tay chỉ phải đúng.
    /// B7 ô gợi ý còn trống và đặt được · B4 Đổi ở L12 · gợi ý ô cho Búa / Joker · dấu *từ khoá* trong chuỗi.
    /// </summary>
    public class TutorialHintTests
    {
        private static string Root
        {
            get
            {
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        private static LevelData Load(int id)
        {
            string path = Root + $"Assets/_Game/Data/Levels/level_{id:000}.json";
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), $"level_{id:000}");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static GameSession Start(int id)
        {
            var s = new GameSession();
            s.StartLevel(Load(id));
            return s;
        }

        /// <summary>Mọi màn có lá gợi ý / bước hướng dẫn: chơi lần lượt theo gợi ý — ô phải trống, đặt được, bước hướng dẫn trỏ ô trống.</summary>
        [Test]
        public void AllHints_PointAtFreeCells_AndAreAccepted()
        {
            int checkedLevels = 0, hints = 0;
            foreach (string path in Directory.GetFiles(Root + "Assets/_Game/Data/Levels", "level_*.json").OrderBy(f => f))
            {
                LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
                if (!r.Ok) continue;
                LevelData level = r.Level;
                bool scripted = level.Deck.Script.Any(e => e.Hint.Count > 0) || level.Tutorial.Count > 0;
                if (!scripted) continue;
                checkedLevels++;
                var s = new GameSession();
                s.StartLevel(level);
                for (int guard = 0; guard < 40 && s.Status == GameStatus.Playing; guard++)
                {
                    string at = $"L{level.Id} lượt {s.Turn + 1}";
                    foreach (TutorialStep step in level.Tutorial.Where(t => t.Turn == s.Turn + 1 && t.HandPointer.HasValue))
                        Assert.IsTrue(s.CurrentPiece.HasHint || s.Board.IsPlaceable(step.HandPointer.Value),
                            $"{at}: bước hướng dẫn chỉ ô {step.HandPointer} không trống");
                    // Docs 108 (L12): lá cần ở KẾ TIẾP → bàn tay chạm Đổi trước
                    if (!s.CurrentPiece.HasHint && s.NextPiece != null && s.NextPiece.HasHint &&
                        s.CanUse(BoosterType.Swap) == BoosterDenyReason.None) s.UseSwap();
                    if (!s.CurrentPiece.HasHint) break;
                    // Docs 108 (L13): khối đôi tới khác hướng ô gợi ý → bàn tay chạm xoay tới đúng hướng
                    for (int turn = 0; turn < 4 && s.CurrentPiece.Orientation != s.CurrentPiece.HintOrientation; turn++)
                        s.RotateCurrentPiece();
                    Piece p = s.CurrentPiece;
                    foreach (CellPos c in p.Hint) Assert.IsTrue(s.Board.IsPlaceable(c), $"{at}: ô gợi ý {c} không trống");
                    TurnResult res = s.PlacePiece(p.Hint[0], p.Hint.Count > 1 ? p.Hint[1] : (CellPos?)null);
                    Assert.IsTrue(res.Accepted, $"{at}: đặt theo gợi ý bị từ chối ({res.RejectReason})");
                    hints++;
                }
            }
            Assert.GreaterOrEqual(checkedLevels, 6, "L1, 2, 3, 4, 6, 8, 11, 12… có gợi ý");
            Assert.GreaterOrEqual(hints, 12, "9 lá gợi ý (04/12) + L26 / L31 / L41 (Docs 108)");
        }

        [Test]
        public void L12_SwapTryNow_WorksAfterHintedFirstCard()
        {
            // Docs 108 (05/12): kịch bản mới — lá trên tay không gợi ý, lá cần ở KẾ TIẾP → Đổi dùng được ngay (chi tiết: IntroScriptTests)
            GameSession s = Start(12);
            Assert.IsFalse(s.CurrentPiece.HasHint, "L12 lượt 1: lá trên tay không phải lá cần → tay chạm ô Đổi");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Swap));
            Assert.IsNotNull(s.UseSwap());
            Assert.IsTrue(s.CurrentPiece.HasHint, "sau Đổi: lá gợi ý lên tay → tay kéo vào ô ghép");
        }

        [Test]
        public void L18_HammerGuide_PointsAtStone()
        {
            GameSession s = Start(18);
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer));
            CellPos? t = s.SuggestHammerTarget();
            Assert.IsTrue(t.HasValue);
            Assert.IsTrue(s.Board[t.Value].HasStone, "Búa dùng thử: bàn tay chạm vào ĐÁ");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, t.Value));
        }

        [Test]
        public void SuggestPlacement_PrefersMerge()
        {
            GameSession s = Start(4);
            s.UseUndo(); // 4♠ về tay, cạnh 2 lá 4 có ô ghép
            CellPos? c = s.SuggestPlacement();
            Assert.IsTrue(c.HasValue);
            Assert.IsTrue(s.PreviewPlacement(c.Value).WillMerge, "Joker / gợi ý chọn ô ghép được");
        }

        [Test]
        public void AccentMarks_Balanced_InStrings()
        {
            string json = File.ReadAllText(Root + "Assets/_Game/Data/Localization/Resources/strings.json");
            int marked = 0;
            foreach (Match m in Regex.Matches(json, "\"(vi|en)\":\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
            {
                string v = m.Groups[2].Value;
                int stars = v.Count(ch => ch == '*');
                Assert.AreEqual(0, stars % 2, "dấu * lẻ: " + v);
                if (stars > 0) marked++;
            }
            Assert.GreaterOrEqual(marked, 28, "14 khoá × 2 ngôn ngữ có từ khoá nhấn");
            string popups = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Boosters/BoosterUnlockPopup.cs") +
                            File.ReadAllText(Root + "Assets/_Game/Scripts/View/Popups/BlockerGuidePopup.cs") +
                            File.ReadAllText(Root + "Assets/_Game/Scripts/View/Popups/UnlockPopup.cs");
            Assert.GreaterOrEqual(Regex.Matches(popups, "TextAccent.Apply").Count, 4, "popup tô từ khoá thay vì hiện dấu *");
        }

        [Test]
        public void Builders_DropLevelLine_AndBadHand()
        {
            string d3 = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/BoosterUnlockBuilder.cs");
            string e6 = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/BlockerIntroBuilder.cs");
            StringAssert.DoesNotContain("\"Màn · Booster mới\"", d3, "bỏ dòng Màn xx · Booster mới");
            StringAssert.DoesNotContain("\"Xuất hiện từ màn\"", e6, "bỏ dòng Xuất hiện từ màn xx");
            StringAssert.DoesNotContain("CommonUIHandPointerV2", e6, "bỏ tay V2 vẽ sai");
            string c2 = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/TutorialBuilder.cs");
            StringAssert.DoesNotContain("LoadAssetAtPath<Sprite>(Img + \"Common/UI/CommonUIHandPointerV2", c2);
        }
    }
}

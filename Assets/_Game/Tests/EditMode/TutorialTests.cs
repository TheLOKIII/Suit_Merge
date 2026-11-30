using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước C2 — hướng dẫn lần đầu L1 (Figma 65–67): dữ liệu bước (vùng sáng, khay tay, ô MỤC TIÊU, nét đứt,
    /// chạm để tiếp), cờ "chỉ lần đầu", và chơi lại tự do (bỏ ô gợi ý, dãy lá giữ nguyên).
    /// </summary>
    public class TutorialTests
    {
        private static string J(string s) => s.Replace('\'', '"');

        private static LevelLoadResult Load(string extra) =>
            LevelLoader.Load(J("{'id':1,'goals':[{'type':'SCORE','score':100}],'board':[['.','.'],['.','2H']]," +
                               "'deck':{'size':3,'script':['2S'],'random':{'rankRange':['2','3'],'seed':1}}" + extra + "}"));

        private static LevelData L1()
        {
            const string relative = "Assets/_Game/Data/Levels/level_001.json";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive("Không tìm thấy level_001.json (chạy từ thư mục project Unity).");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), "level_001");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.AreEqual(0, r.Warnings.Count, string.Join("\n", r.Warnings));
            return r.Level;
        }

        // ------------------------------------------------------------------ Đọc file

        [Test]
        public void Loader_ReadsSpotlightFields()
        {
            LevelLoadResult r = Load(",'tutorialOnce':true,'tutorial':[{'turn':1,'text':{'vi':'A','en':'B'},'handPointer':[0,0]," +
                                     "'focus':[[0,0],[1,0]],'focusHand':true,'focusGoal':true,'path':true,'tapToContinue':true}]");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsTrue(r.Level.TutorialOnce);
            TutorialStep s = r.Level.Tutorial[0];
            Assert.AreEqual(new CellPos(0, 0), s.FocusFrom);
            Assert.AreEqual(new CellPos(1, 0), s.FocusTo);
            Assert.IsTrue(s.FocusHand && s.FocusGoal && s.Path && s.TapToContinue && s.HasSpotlight);
        }

        [Test]
        public void Loader_PlainStep_NoSpotlight_DefaultsFalse()
        {
            LevelLoadResult r = Load(",'tutorial':[{'turn':1,'text':{'vi':'A','en':'B'},'handPointer':[1,1]}]");
            Assert.IsTrue(r.Ok);
            TutorialStep s = r.Level.Tutorial[0];
            Assert.IsFalse(s.HasSpotlight, "Chỉ có chữ + bàn tay (kiểu L3) → không phủ lớp tối");
            Assert.IsFalse(s.Path || s.TapToContinue || r.Level.TutorialOnce);
            Assert.IsNull(s.FocusFrom);
        }

        [Test]
        public void Loader_Errors_BadFocus_PathWithoutPointer_BadBool()
        {
            LevelLoadResult badFocus = Load(",'tutorial':[{'turn':1,'text':{'vi':'A','en':'B'},'focus':[[0,0]]}]");
            Assert.IsFalse(badFocus.Ok);
            Assert.IsTrue(badFocus.Errors.Any(e => e.Contains("focus")), string.Join("\n", badFocus.Errors));

            LevelLoadResult outside = Load(",'tutorial':[{'turn':1,'text':{'vi':'A','en':'B'},'focus':[[0,0],[5,5]]}]");
            Assert.IsFalse(outside.Ok, "Ô góc ngoài bàn");

            LevelLoadResult path = Load(",'tutorial':[{'turn':1,'text':{'vi':'A','en':'B'},'path':true}]");
            Assert.IsTrue(path.Errors.Any(e => e.Contains("handPointer")), string.Join("\n", path.Errors));

            LevelLoadResult flag = Load(",'tutorialOnce':'yes'");
            Assert.IsTrue(flag.Errors.Any(e => e.Contains("tutorialOnce")), string.Join("\n", flag.Errors));
        }

        // ------------------------------------------------------------------ L1 thật

        [Test]
        public void L1_ThreeStepsMatchFigma()
        {
            LevelData l = L1();
            Assert.IsTrue(l.TutorialOnce);
            Assert.AreEqual(3, l.Tutorial.Count);

            TutorialStep s1 = l.Tutorial[0], s2 = l.Tutorial[1], s3 = l.Tutorial[2];
            Assert.AreEqual(1, s1.Turn);
            Assert.AreEqual(new CellPos(0, 2), s1.HandPointer);
            Assert.AreEqual(new CellPos(0, 0), s1.FocusFrom);
            Assert.AreEqual(new CellPos(0, 2), s1.FocusTo);
            Assert.IsTrue(s1.FocusHand && s1.Path && !s1.TapToContinue);
            StringAssert.StartsWith("Ghép 3 lá giống nhau!", s1.Text.Get("vi"));

            Assert.AreEqual(2, s2.Turn);
            Assert.AreEqual(new CellPos(1, 2), s2.HandPointer);
            Assert.AreEqual(new CellPos(0, 2), s2.FocusFrom);
            Assert.AreEqual(new CellPos(2, 2), s2.FocusTo);
            Assert.IsTrue(s2.FocusHand && !s2.Path);

            Assert.AreEqual(3, s3.Turn);
            Assert.IsNull(s3.HandPointer);
            Assert.IsTrue(s3.FocusGoal && s3.TapToContinue && !s3.FocusHand);
            Assert.AreEqual(new CellPos(1, 2), s3.FocusFrom);
        }

        [Test]
        public void L1_TwoTutorialTurns_Make4AtFocusOfStep3()
        {
            LevelData l = L1();
            var s = new GameSession();
            s.StartLevel(l);
            Assert.AreEqual("2S", s.CurrentPiece.ToString());
            Assert.IsTrue(s.PlacePiece(new CellPos(0, 2)).Accepted);
            Assert.AreEqual("3S", s.Board.GetCard(new CellPos(0, 2))?.ToString(), "Figma 66: lá 3♠ ở (0,2)");
            Assert.AreEqual("3H", s.CurrentPiece.ToString());
            Assert.IsTrue(s.PlacePiece(new CellPos(1, 2)).Accepted);
            Assert.AreEqual("4H", s.Board.GetCard(new CellPos(1, 2))?.ToString(), "Figma 67: lá 4♥ ở (1,2) = vùng sáng bước 3");
            Assert.AreEqual(1, s.Goals[0].Current, "MỤC TIÊU 1 / 2");
            Assert.AreEqual(2, s.Turn, "Bước 3 hiện ở lượt 3");
        }

        // ------------------------------------------------------------------ Chơi lại tự do

        [Test]
        public void Replay_NoHints_DropAnywhere()
        {
            LevelData l = L1();
            var locked = new GameSession();
            locked.StartLevel(l);
            Assert.IsTrue(locked.CurrentPiece.HasHint);
            Assert.AreEqual(PlaceRejectReason.NotHintCell, locked.PlacePiece(new CellPos(3, 3)).RejectReason, "Lần đầu: khoá ô gợi ý");

            var free = new GameSession();
            free.StartLevel(l, hints: false);
            Assert.IsFalse(free.CurrentPiece.HasHint);
            Assert.IsFalse(free.NextPiece.HasHint);
            Assert.IsTrue(free.PlacePiece(new CellPos(3, 3)).Accepted, "Chơi lại: thả ô nào cũng được");
        }

        [Test]
        public void Replay_NoHints_SameCardSequence()
        {
            LevelData l = L1();
            var a = new LevelDeck(l.Deck);
            var b = new LevelDeck(l.Deck, hints: false);
            Piece pa, pb;
            int n = 0;
            while ((pa = a.Draw(null)) != null)
            {
                pb = b.Draw(null);
                Assert.AreEqual(pa.ToString(), pb.ToString(), $"Lá thứ {n}");
                Assert.IsFalse(pb.HasHint);
                n++;
            }
            Assert.IsNull(b.Draw(null));
            Assert.AreEqual(12, n);
        }
    }
}

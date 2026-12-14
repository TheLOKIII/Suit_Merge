using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// 14/12 (bạn chốt): dạy Búa ở L18 — đá nằm GIỮA một cụm lá (như L2). Búa dùng thử chỉ vào viên đá đó;
    /// đập xong, lá đầu tiên trên tay đặt vào ô vừa trống ghép chuỗi 9 → 10 → J.
    /// </summary>
    public class HammerGuideTests
    {
        private static readonly CellPos Centre = new CellPos(1, 1);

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

        private static GameSession StartL18()
        {
            string path = Root + "Assets/_Game/Data/Levels/level_018.json";
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), "level_018");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            var s = new GameSession();
            s.StartLevel(r.Level);
            return s;
        }

        [Test]
        public void L18_StoneSitsInTheMiddleOfACluster()
        {
            GameSession s = StartL18();
            Assert.IsTrue(s.Board[Centre].HasStone, "L18: đá ở ô giữa cụm (1,1)");
            int cards = Centre.Neighbors4().Count(n => s.Board.InBounds(n) && s.Board[n].Card != null);
            Assert.AreEqual(4, cards, "4 lá bao quanh viên đá");
        }

        [Test]
        public void L18_HammerTryNow_PointsAtCentreStone()
        {
            GameSession s = StartL18();
            Assert.AreEqual(Centre, s.SuggestHammerTarget(), "Búa dùng thử chỉ vào viên đá giữa cụm, không phải đá lẻ");
        }

        [Test]
        public void L18_AfterHammer_FirstCardMergesTheWholeCluster()
        {
            GameSession s = StartL18();
            Assert.IsNotNull(s.UseHammer(Centre));
            Assert.IsTrue(s.Board.IsPlaceable(Centre), "đá vỡ → ô giữa trống");
            Assert.AreEqual(Centre, s.SuggestPlacement(), "gợi ý tiếp theo: đặt lá trên tay vào ô vừa trống");

            TurnResult t = s.PlacePiece(Centre);
            Assert.IsTrue(t.Accepted);
            Assert.AreEqual(Rank.Jack, s.Board[Centre].Card?.Rank, "chuỗi 9 → 10 → J ngay ở ô giữa");
            Assert.AreEqual(1, s.Goals[0].Current, "xong 1 / 2 lá J");
        }
    }
}

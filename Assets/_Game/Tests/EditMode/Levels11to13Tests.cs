using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;
using SuitMerge.Core.Simulation;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước C3 — L11 (mở ♥, Heart Leap), L12 (Suit Funnel ♥), L13 (mở Khối đôi) + bot mô phỏng biết hồi sinh.
    /// </summary>
    public class Levels11to13Tests
    {
        private static LevelData Load(int id)
        {
            string relative = $"Assets/_Game/Data/Levels/level_{id:000}.json";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive($"Không tìm thấy level_{id:000}.json (chạy từ thư mục project Unity).");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.AreEqual(0, r.Warnings.Count, $"L{id}: " + string.Join("\n", r.Warnings));
            return r.Level;
        }

        private static string At(GameSession s, int r, int c) => s.Board.GetCard(new CellPos(r, c))?.ToString() ?? ".";

        [Test]
        public void L11_HeartLeapTutorial_5HeartsMake8()
        {
            LevelData l = Load(11);
            CollectionAssert.Contains(l.EnabledSuitEffects, Suit.Heart, "L11 mở ♥");
            Assert.AreEqual(1, l.Tutorial.Count);
            Assert.AreEqual(new CellPos(1, 2), l.Tutorial[0].HandPointer);
            Assert.IsFalse(l.Tutorial[0].HasSpotlight, "Bong bóng kiểu L3, không lớp tối");
            var s = new GameSession();
            s.StartLevel(l);
            Assert.AreEqual("5H", s.CurrentPiece.ToString());
            Assert.IsTrue(s.PlacePiece(new CellPos(1, 2)).Accepted);
            Assert.AreEqual("8H", At(s, 1, 2), "5♥ ×3 → nhảy 3 hạng (spec 4.5)");
            Assert.AreEqual(".", At(s, 1, 1));
        }

        [Test]
        public void L12_IndependentHeartPractice_Makes10OnTurnOne()
        {
            LevelData l = Load(12);
            var s = new GameSession();
            s.StartLevel(l);
            CollectionAssert.DoesNotContain(l.UnlockedBoosters, BoosterType.Swap);
            Assert.IsFalse(s.CurrentPiece.HasHint);
            Assert.IsFalse(s.NextPiece.HasHint);
            Assert.AreEqual("6H", s.CurrentPiece.ToString());
            Assert.IsTrue(s.PlacePiece(new CellPos(2, 2)).Accepted);
            Assert.AreEqual("10H", At(s, 2, 2), "6♥ ×3 → 9♥, ghép tiếp 9♣ 9♠ → 10");
            Assert.AreEqual(1, s.Goals[0].Current, "MỤC TIÊU 1 / 2");
        }

        [Test]
        public void L13_OnlyLevelWithPairs_FirstPieceIsPair()
        {
            for (int id = 1; id <= 12; id++) Assert.IsFalse(Load(id).HasPairs, $"L{id} chưa có Khối đôi (spec 4.9)");
            LevelData l = Load(13);
            Assert.IsTrue(l.HasPairs);
            var s = new GameSession();
            s.StartLevel(l);
            Assert.IsTrue(s.CurrentPiece.IsPair, "Lượt 1 cố định là khối đôi (bong bóng + MỞ KHÓA)");
            Assert.AreEqual(1, l.Tutorial[0].Turn);
        }

        [Test]
        public void Simulator_Revive_CountsSeparately()
        {
            LevelData challenge = Load(25);
            // Tạo tình huống chắc chắn thua để kiểm tra hồi sinh độc lập với cân bằng màn.
            challenge.Goals[0].Count = 100;
            LevelSimulationResult off = LevelSimulator.Run(challenge, BotKind.Greedy, 10, GameConfig.Default);
            LevelSimulationResult on = LevelSimulator.Run(challenge, BotKind.Greedy, 10, GameConfig.Default, revive: true);
            Assert.AreEqual(off.WinRate, on.WinRate, 1e-9, "Thắng không hồi sinh giống nhau (trước lần thua đầu, 2 ván y hệt)");
            Assert.AreEqual(0, off.ReviveRate);
            Assert.Greater(on.ReviveRate, 0, "Mục tiêu vượt số lượt → bot phải hồi sinh");
            Assert.GreaterOrEqual(on.WinRateWithRevive, on.WinRate);
        }
    }
}

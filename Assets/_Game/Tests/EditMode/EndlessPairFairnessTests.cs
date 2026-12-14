using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>
    /// 14/12 — Endless: khối đôi biết nhìn bàn (bạn chốt). Thua phải do đặt sai, không do lá sinh ra.
    /// </summary>
    public class EndlessPairFairnessTests
    {
        private const double Ratio = 0.3;

        /// <summary>Nguồn lá cố định (luôn ra cùng 1 lá) để kiểm tra luật "phải ghép được".</summary>
        private sealed class FixedSource : ICardSource
        {
            private readonly string _token;
            public FixedSource(string token) { _token = token; }
            public Card Draw(Board board) => Card.Parse(_token);
        }

        /// <summary>Bàn 5×5 còn đúng 6 ô trống (sắp bí); ô (3,4) là 5♦.</summary>
        private static Board DangerBoard() => Board.FromText(@"
            KS QD JC 10H 9S
            QH JS 10D 9C KD
            JD 10S 9H KC QS
            .  .  .  .   5D
            .  .  KH QC  JH");

        /// <summary>Bàn 5×5 lấp <paramref name="filled"/> ô đầu (theo hàng) — chỉ dùng để đếm ô trống.</summary>
        private static Board Filled(int filled)
        {
            var b = new Board(5, 5);
            int i = 0;
            foreach (CellPos p in b.AllPositions())
            {
                if (i++ >= filled) break;
                b[p].Card = Card.Parse("KS");
            }
            return b;
        }

        [Test]
        public void EmptyBoard_FullRatio()
        {
            Assert.AreEqual(Ratio, EndlessPieceSource.PairChance(new Board(5, 5), Ratio), 1e-9);
            Assert.AreEqual(Ratio, EndlessPieceSource.PairChance(Filled(25 - EndlessPieceSource.FullRatioEmpty), Ratio), 1e-9);
        }

        [Test]
        public void FullerBoard_RatioDropsSmoothly()
        {
            double prev = double.MaxValue;
            for (int filled = 25 - EndlessPieceSource.FullRatioEmpty; filled <= 25 - EndlessPieceSource.DangerEmpty; filled++)
            {
                double c = EndlessPieceSource.PairChance(Filled(filled), Ratio);
                Assert.LessOrEqual(c, prev + 1e-12, $"Tỉ lệ tăng khi lấp {filled} ô");
                prev = c;
            }
            Assert.AreEqual(Ratio * EndlessPieceSource.DangerRatioFactor,
                EndlessPieceSource.PairChance(Filled(25 - EndlessPieceSource.DangerEmpty), Ratio), 1e-9);
        }

        [Test]
        public void LessThanTwoPairSlots_NoPair()
        {
            // Chỉ còn 1 cặp ô trống kề nhau (0,0)-(0,1).
            Board b = Board.FromText(@"
                .  .  KS
                QD JC 10H
                9S KD QH");
            Assert.AreEqual(1, b.FindPairSlots().Count);
            Assert.AreEqual(0, EndlessPieceSource.PairChance(b, Ratio));
            var src = new EndlessPieceSource(new FixedSource("2H"), 1.0, 7);
            for (int i = 0; i < 200; i++) Assert.IsFalse(src.Draw(b).IsPair);
        }

        [Test]
        public void EmptyBoard_PairRateNearThirtyPercent()
        {
            var src = new EndlessPieceSource(new EndlessCardGenerator(11, GameConfig.Default), Ratio, 11);
            Board b = new Board(5, 5);
            int pairs = 0;
            for (int i = 0; i < 4000; i++) if (src.Draw(b).IsPair) pairs++;
            Assert.That(pairs / 4000.0, Is.InRange(0.27, 0.33));
        }

        [Test]
        public void DangerBoard_UnmergeablePair_BecomesSingle()
        {
            Board b = DangerBoard();
            Assert.IsFalse(EndlessPieceSource.PairCanMerge(b, Card.Parse("2H"), Card.Parse("2H")));
            var src = new EndlessPieceSource(new FixedSource("2H"), 1.0, 3);
            for (int i = 0; i < 300; i++) Assert.IsFalse(src.Draw(b).IsPair);
        }

        [Test]
        public void DangerBoard_MergeablePair_StillOffered()
        {
            Board b = DangerBoard();
            Assert.IsTrue(EndlessPieceSource.PairCanMerge(b, Card.Parse("5H"), Card.Parse("5C")));
            var src = new EndlessPieceSource(new FixedSource("5H"), 1.0, 3);
            int pairs = 0;
            for (int i = 0; i < 300; i++) if (src.Draw(b).IsPair) pairs++;
            Assert.Greater(pairs, 0);
        }

        [Test]
        public void DangerBoard_EveryPairOffered_CanMerge()
        {
            Board b = DangerBoard();
            for (uint seed = 1; seed <= 20; seed++)
            {
                var src = new EndlessPieceSource(new EndlessCardGenerator(seed, GameConfig.Default), 1.0, seed);
                for (int i = 0; i < 100; i++)
                {
                    Piece p = src.Draw(b);
                    if (p.IsPair) Assert.IsTrue(EndlessPieceSource.PairCanMerge(b, p.Cards[0], p.Cards[1]), $"seed {seed} lượt {i}: {p.Cards[0]} {p.Cards[1]}");
                }
            }
        }

        [Test]
        public void SameSeed_SameSequence_WithBoardRules()
        {
            Board b = DangerBoard();
            var x = new EndlessPieceSource(new EndlessCardGenerator(5, GameConfig.Default), Ratio, 5);
            var y = new EndlessPieceSource(new EndlessCardGenerator(5, GameConfig.Default), Ratio, 5);
            for (int i = 0; i < 200; i++)
            {
                Piece a = x.Draw(b), c = y.Draw(b);
                Assert.AreEqual(a.Count, c.Count);
                for (int k = 0; k < a.Count; k++) Assert.AreEqual(a.Cards[k].ToString(), c.Cards[k].ToString());
            }
        }
    }
}

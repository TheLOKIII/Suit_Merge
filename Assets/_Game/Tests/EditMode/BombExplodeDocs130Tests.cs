using System;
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
    /// Docs 130 (bạn chốt 06/12): bom nổ → lá bom bị phá thật (ô trống, không cộng điểm); hồi sinh không trả lại lá, các bom khác
    /// vẫn gỡ thành lá thường; bom đã nổ vẫn tính "Gỡ Bom" khi hồi sinh (L41 / L44 vẫn thắng được). Màn hình: lá vỡ tung thành mảnh.
    /// </summary>
    public class BombExplodeDocs130Tests
    {
        private static GameSession Level(string board, GoalData goal, params string[] cards)
        {
            var script = cards.Select(c => new DeckScriptEntry { Cards = new[] { Card.Parse(c) } }).ToArray();
            var level = new LevelData
            {
                Id = 942,
                Goals = new[] { goal },
                EnabledSuitEffects = new[] { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade },
                BoardTokens = board.Trim().Split('\n')
                    .Select(l => (System.Collections.Generic.IReadOnlyList<string>)l.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    .ToArray(),
                Deck = new DeckData { Size = script.Length, Script = script }
            };
            var session = new GameSession();
            session.StartLevel(level);
            return session;
        }

        private static GoalData Bombs(int n) => new GoalData { Type = GoalType.ClearBlocker, Blocker = BlockerType.Bomb, Count = n };

        [Test]
        public void Explosion_DestroysCard_NoScore()
        {
            GameSession s = Level("BOMB1:9H . .\n. . .\n. . .", Bombs(1), "5S", "6S", "7S");
            int before = s.Score;
            s.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(LoseReason.BombExploded, s.LoseReason);
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)));
            Assert.AreEqual(before, s.Score, "lá bị phá không cộng điểm");
            Assert.AreEqual(0, s.Goals[0].Current, "chưa hồi sinh thì chưa tính Gỡ Bom");
        }

        [Test]
        public void Revive_AlwaysPossible_AfterExplosion_EvenWithFreeBoard()
        {
            GameSession s = Level("BOMB1:9H . .\n. . .\n. . .", Bombs(2), "5S", "6S", "7S");
            s.PlaceCard(new CellPos(2, 2));
            RevivePlan plan = s.PlanRevive();
            Assert.IsNotNull(plan, "bàn còn ô trống, không bom khác — vẫn hồi sinh được");
            Assert.AreEqual(1, plan.ExplodedCards.Count);
            Assert.AreEqual("9H", plan.ExplodedCards[0].ToString());
            ReviveEvent e = s.Revive();
            Assert.IsNotNull(e);
            Assert.AreEqual(GameStatus.Playing, s.Status);
            Assert.AreEqual(1, s.Goals[0].Current, "bom nổ tính Gỡ Bom khi hồi sinh");
            Assert.AreEqual(0, e.DefusedBombs.Count, "ô đã trống — màn hình không gỡ bom ở đó");
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)), "hồi sinh không trả lại lá");
            Assert.IsNull(s.PlanRevive(), "chỉ 1 lần hồi sinh");
        }

        [Test]
        public void GameStateClone_KeepsExplodedBombs()
        {
            var st = new GameState(Board.FromText(". .\n. ."));
            st.ExplodedBombs.Add((new CellPos(0, 1), Card.Parse("9H")));
            GameState c = st.Clone();
            Assert.AreEqual(1, c.ExplodedBombs.Count);
            Assert.AreNotSame(st.ExplodedBombs[0].Card, c.ExplodedBombs[0].Card);
        }

        [Test]
        public void View_ShattersCardAndPopupShowsEmptyCell()
        {
            string dir = Directory.Exists("Assets/_Game") ? "Assets/_Game/"
                : (Environment.GetEnvironmentVariable("SUITMERGE_PROJECT") ?? "").TrimEnd('/', '\\') + "/Assets/_Game/";
            if (!Directory.Exists(dir)) Assert.Inconclusive("Không thấy Assets/_Game.");
            string ep = File.ReadAllText(dir + "Scripts/View/Animation/EventPlayer.Blockers.cs");
            int at = ep.IndexOf("private IEnumerator PlayBombExploded", StringComparison.Ordinal);
            string body = ep.Substring(at, ep.IndexOf("// ------------------------------------------------------------------ Bước E3", at, StringComparison.Ordinal) - at);
            StringAssert.Contains("Theme.cardFace", body, "mảnh vỡ = mặt lá");
            StringAssert.Contains("c.ShowCard(null);", body, "ô trống sau khi nổ");
            string popup = File.ReadAllText(dir + "Scripts/View/Popups/RevivePopup.cs");
            StringAssert.Contains("plan.ExplodedCards", popup);
            StringAssert.Contains("\"revive.empty_cell\"", popup);
            StringAssert.Contains("\"revive.empty_cell\"", File.ReadAllText(dir + "Data/Localization/Resources/strings.json"));
        }
    }
}

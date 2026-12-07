using System;
using System.IO;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Progress;
using SuitMerge.Core.Rules;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 116 (05/12, bạn chốt): người chơi mới học đủ 4 chất (♥ đổi chỗ về L10) rồi mới được tự do —
    /// lần đầu mở game vào thẳng L1; trước khi xong L10 popup thắng / thua không có VỀ HOME, Vô tận khoá;
    /// khối đôi trong Vô tận chỉ sau khi bấm ĐÃ HIỂU popup KHỐI ĐÔI (L13); lớp hướng dẫn chờ màn vào level xong mới đo.
    /// </summary>
    public class NewPlayerDocs116Tests
    {
        private static string Dir
        {
            get
            {
                if (Directory.Exists("Assets/_Game")) return "Assets/_Game/";
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (string.IsNullOrEmpty(env)) Assert.Inconclusive("Không thấy Assets/_Game.");
                return env.TrimEnd('/', '\\') + "/Assets/_Game/";
            }
        }

        private static string Src(string rel) => File.ReadAllText(Dir + rel);

        private static LevelData Load(int id)
        {
            LevelLoadResult r = LevelLoader.Load(Src($"Data/Levels/level_{id:000}.json"), $"level_{id:000}");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        [Test]
        public void Milestone_IsLevel10()
        {
            Assert.AreEqual(10, ProgressRules.TutorialLevel);
            Assert.IsFalse(ProgressRules.TutorialDone(0));
            Assert.IsFalse(ProgressRules.TutorialDone(9), "L1–L9: chỉ MÀN TIẾP THEO / CHƠI LẠI, Vô tận khoá");
            Assert.IsTrue(ProgressRules.TutorialDone(10), "xong L10 → VỀ HOME + Vô tận");
            Assert.IsTrue(ProgressRules.TutorialDone(37));
        }

        [Test]
        public void Launch_OnlyBrandNewPlayer_GoesStraightToLevel()
        {
            Assert.IsTrue(ProgressRules.LaunchIntoLevel(false, 0), "lần đầu mở game → L1");
            Assert.IsFalse(ProgressRules.LaunchIntoLevel(true, 0), "bạn chốt: chỉ lần đầu, lần sau vào Home");
            Assert.IsFalse(ProgressRules.LaunchIntoLevel(false, 5), "người chơi cũ (bản trước chưa có cờ) → Home");
        }

        [Test]
        public void HeartMovedToL10_ChestPeakToL11()
        {
            LevelData l10 = Load(10), l11 = Load(11), l9 = Load(9);
            CollectionAssert.DoesNotContain(l9.EnabledSuitEffects, Suit.Heart);
            CollectionAssert.Contains(l10.EnabledSuitEffects, Suit.Heart, "♥ mở ở L10 (màn mốc)");
            Assert.AreEqual("5H", new GameSession().Also(s => s.StartLevel(l10)).CurrentPiece.ToString(), "L10 dạy ♥: 5♥ gợi ý");
            CollectionAssert.Contains(l11.EnabledSuitEffects, Suit.Heart, "L11 đã học ♥ → bật");
            Assert.IsTrue(l11.Reward.Chest, "Rương theo màn Đỉnh sang L11");
            Assert.AreEqual(Rank.Jack, l11.Goals[0].Rank);
            Assert.AreEqual(10, CheatShortcuts.Heart);
            Assert.AreEqual(11, CheatShortcuts.Chest);
        }

        [Test]
        public void EndlessPairs_OnlyAfterPairIntro()
        {
            Assert.IsFalse(ProgressRules.EndlessPairs(false, 12, LevelLoader.PairUnlockLevel));
            Assert.IsTrue(ProgressRules.EndlessPairs(true, 12, LevelLoader.PairUnlockLevel), "bấm ĐÃ HIỂU popup KHỐI ĐÔI");
            Assert.IsTrue(ProgressRules.EndlessPairs(false, 13, LevelLoader.PairUnlockLevel), "người chơi cũ đã qua L13");

            for (uint seed = 1; seed <= 20; seed++)
            {
                var s = new GameSession(Cfg);
                s.StartEndless(seed, pairs: false);
                for (int turn = 0; turn < 15 && s.Status == GameStatus.Playing; turn++)
                {
                    Assert.IsFalse(s.CurrentPiece.IsPair || (s.NextPiece != null && s.NextPiece.IsPair), $"seed {seed}: chưa học khối đôi");
                    if (!PlaceAnywhere(s)) break;
                }
            }

            bool sawPair = false;
            for (uint seed = 1; seed <= 20 && !sawPair; seed++)
            {
                var s = new GameSession(Cfg);
                s.StartEndless(seed, pairs: true);
                for (int turn = 0; turn < 15 && s.Status == GameStatus.Playing && !sawPair; turn++)
                {
                    sawPair = s.CurrentPiece.IsPair || (s.NextPiece != null && s.NextPiece.IsPair);
                    if (!PlaceAnywhere(s)) break;
                }
            }
            Assert.IsTrue(sawPair, "đã học khối đôi → Vô tận có khối đôi như cũ");
        }

        /// <summary>Như game_config.json (Vô tận 30 % khối đôi).</summary>
        private static GameConfig Cfg => new GameConfig { endlessPairRatio = 0.3f };

        private static bool PlaceAnywhere(GameSession s)
        {
            for (int r = 0; r < s.Board.Rows; r++)
                for (int c = 0; c < s.Board.Cols; c++)
                {
                    var cell = new CellPos(r, c);
                    if (s.Board.GetCard(cell) != null) continue;
                    Piece p = s.CurrentPiece;
                    CellPos? second = p.IsPair ? p.SecondCell(cell) : (CellPos?)null;
                    if (s.PlacePiece(cell, second).Accepted) return true;
                }
            return false;
        }

        [Test]
        public void Wiring_Launch_Popups_Home_Pair_Tutorial()
        {
            string loading = Src("Scripts/App/LoadingController.cs");
            StringAssert.Contains("ProgressRules.LaunchIntoLevel(SaveData.LaunchedBefore", loading);
            StringAssert.Contains("SceneFlow.GameScene : SceneFlow.HomeScene", loading);

            string boot = Src("Scripts/App/GameBootstrap.cs") + Src("Scripts/App/GameBootstrap.Level.cs")
                + Src("Scripts/App/GameBootstrap.Input.cs") + Src("Scripts/App/GameBootstrap.BoostersAndRevive.cs");
            StringAssert.Contains("levelCompletePopup.Show(level.Id, _session.Score, coins, HomeAllowed)", boot);
            StringAssert.Contains("CurrentLevel?.Id ?? 0, HomeAllowed)", boot, "popup thua trước L10 chỉ CHƠI LẠI");
            StringAssert.Contains("SaveData.PairIntroSeen = true", boot);
            StringAssert.Contains("_session.StartEndless(seed, pairs)", boot);
            StringAssert.Contains("!_introPending", boot, "lớp hướng dẫn chờ màn vào level xong");
            StringAssert.Contains("Canvas.ForceUpdateCanvases()", boot);

            string home = Src("Scripts/App/HomeController.cs");
            StringAssert.Contains("home.SetEndlessLocked(!ProgressRules.TutorialDone(", home);
            StringAssert.Contains("SetRef(view, \"endlessLockIcon\"", Src("Scripts/Editor/Builders/VelvetK1Builder.cs"));
            StringAssert.Contains("\"home.endless_locked\"", Src("Data/Localization/Resources/strings.json"));
        }
    }

    internal static class TestObjectExtensions
    {
        public static T Also<T>(this T value, Action<T> action)
        {
            action(value);
            return value;
        }
    }
}

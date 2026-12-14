using System;
using NUnit.Framework;
using SuitMerge.Core.Model;
using SuitMerge.Core.Simulation;

namespace SuitMerge.Tests
{
    public class PlaytestLogTests
    {
        [Test]
        public void ReviveContinuesSameAttemptAndExcludesPopupTime()
        {
            var log = new PlaytestLog();
            log.Begin(10, false, new DateTime(2026, 12, 13));
            log.Tick(8.25, true, LoseReason.None);
            log.Tick(12, false, LoseReason.None);
            log.Tick(15, false, LoseReason.OutOfCards);
            log.Tick(3, true, LoseReason.None);
            Assert.IsTrue(log.Finish(GameStatus.Won, LoseReason.None, 9, 150, 1, ""));
            Assert.IsFalse(log.Finish(GameStatus.Won, LoseReason.None, 9, 150, 1, ""));
            StringAssert.Contains("10,1,0,11.25,Thắng,,Hết bài,1,9,150", log.AttemptsCsv());
            StringAssert.Contains("10,1,0,1,0,0,11.25,11.25,11.25,1,0,0,0,0", log.SummaryCsv());
        }

        [Test]
        public void RestartExcludesIncompleteFromAverageAndGroupsByLevel()
        {
            var log = new PlaytestLog();
            log.Begin(2, false, DateTime.Now);
            log.Tick(4, true, LoseReason.None);
            log.Finish(GameStatus.Playing, LoseReason.None, 1, 0, 0, "Chơi lại");
            log.Begin(2, true, DateTime.Now);
            log.Tick(10, true, LoseReason.None);
            log.Tick(0, false, LoseReason.BoardFull);
            log.Finish(GameStatus.Lost, LoseReason.BombExploded, 3, 0, 1, "");
            log.Begin(2, true, DateTime.Now);
            log.Tick(20, true, LoseReason.None);
            log.Finish(GameStatus.Won, LoseReason.None, 5, 0, 0, "");
            log.Begin(3, false, DateTime.Now);
            log.Finish(GameStatus.Playing, LoseReason.None, 0, 0, 0, "Dừng Play");
            StringAssert.Contains("2,2,1,10.00,Thua,Bom nổ,Đầy bàn", log.AttemptsCsv());
            StringAssert.Contains("2,3,2,1,1,1,15.00,20.00,34.00,1,0,0,0,1", log.SummaryCsv());
            StringAssert.Contains("3,1,0,0,0,1,,,0.00,0,0,0,0,0", log.SummaryCsv());
        }
    }
}

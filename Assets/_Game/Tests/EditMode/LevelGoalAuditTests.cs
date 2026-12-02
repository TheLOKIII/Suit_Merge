using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước V1 (01/12): rà soát MỌI file level — mỗi level phải có mục tiêu rõ ràng, chơi được, đạt được về lý thuyết.
    /// (Lỗi L4 "không biết mục tiêu" nằm ở hoạt ảnh vào màn; test này chặn thêm lỗi phía dữ liệu.)
    /// </summary>
    public class LevelGoalAuditTests
    {
        private static readonly GoalType[] Playable = { GoalType.CreateRank, GoalType.Score, GoalType.Ace, GoalType.SuitTrigger,
            GoalType.SigilTrigger, GoalType.ClearBlocker }; // bước E7: mục tiêu vật cản đã chơi được

        private static string LevelDir()
        {
            const string relative = "Assets/_Game/Data/Levels";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            return roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(Directory.Exists);
        }

        private static IEnumerable<(string name, LevelLoadResult result)> AllLevels()
        {
            string dir = LevelDir();
            if (dir == null) Assert.Inconclusive("Không tìm thấy Data/Levels (chạy từ thư mục project Unity).");
            // bước E7: quét cả level giới thiệu vật cản (Data/Levels/VatCan)
            foreach (string path in Directory.GetFiles(dir, "level_*.json", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.Ordinal))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                yield return (name, LevelLoader.Load(File.ReadAllText(path), name));
            }
        }

        [Test]
        public void EveryLevel_HasClearPlayableGoals()
        {
            var problems = new List<string>();
            int count = 0;
            foreach ((string name, LevelLoadResult r) in AllLevels())
            {
                count++;
                if (!r.Ok) { problems.Add($"{name}: lỗi đọc file — {string.Join("; ", r.Errors)}"); continue; }
                LevelData level = r.Level;
                if (level.Goals.Count == 0) problems.Add($"{name}: không có mục tiêu");
                foreach (GoalData g in level.Goals)
                {
                    if (!Playable.Contains(g.Type)) problems.Add($"{name}: mục tiêu {g.Type} chưa chơi được");
                    if (g.Target <= 0) problems.Add($"{name}: mục tiêu {g.Type} có đích {g.Target}");
                    if (g.Type == GoalType.SuitTrigger && !level.EnabledSuitEffects.Contains(g.Suit))
                        problems.Add($"{name}: mục tiêu kích hoạt {g.Suit} nhưng chất này chưa mở → không bao giờ đạt");
                    if (g.Type == GoalType.CreateRank && g.Rank <= Rank.Two)
                        problems.Add($"{name}: mục tiêu tạo lá {g.Rank} không cần ghép");
                    int onBoard = BlockersFor(level, g);
                    if (onBoard >= 0 && g.Count > onBoard)
                        problems.Add($"{name}: mục tiêu {g.Type} {g.Blocker} cần {g.Count} nhưng bàn chỉ có {onBoard} → không bao giờ đạt");
                    if (g.Type == GoalType.ClearBlocker && g.Blocker == BlockerType.None)
                        problems.Add($"{name}: mục tiêu phá vật cản chưa ghi loại");
                }
                if (string.IsNullOrWhiteSpace(LevelLoader.Summary(level))) problems.Add($"{name}: dòng tóm tắt mục tiêu rỗng");
            }
            Assert.Greater(count, 0, "Không có file level nào");
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        /// <summary>Bước E7: số vật cản / ô ấn trên bàn đầu ván cho mục tiêu vật cản (−1 = mục tiêu khác loại).</summary>
        private static int BlockersFor(LevelData level, GoalData g)
        {
            if (g.Type != GoalType.ClearBlocker && g.Type != GoalType.SigilTrigger) return -1;
            Board b = level.CreateBoard();
            int n = 0;
            foreach (CellPos p in b.AllPositions())
            {
                Cell cell = b[p];
                Card card = cell.Card;
                if (g.Type == GoalType.SigilTrigger)
                {
                    if (cell.Sigil != Suit.None && (g.Suit == Suit.None || g.Suit == cell.Sigil)) n++;
                    continue;
                }
                switch (g.Blocker)
                {
                    case BlockerType.Stone: if (cell.HasStone) n++; break;
                    case BlockerType.FaceDown: if (card != null && card.FaceDown) n++; break;
                    case BlockerType.Ice: if (card != null && card.IceLayers > 0) n++; break;
                    case BlockerType.Bomb: if (card != null && card.BombCountdown.HasValue) n++; break;
                }
            }
            return n;
        }

        [Test]
        public void EveryLevel_StartsWithAllGoalsAtZero()
        {
            foreach ((string name, LevelLoadResult r) in AllLevels())
            {
                Assert.IsTrue(r.Ok, name);
                var s = new GameSession();
                s.StartLevel(r.Level);
                Assert.AreEqual(r.Level.Goals.Count, s.Goals.Count, $"{name}: số mục tiêu trong ván khác file level");
                foreach (GoalProgress g in s.Goals)
                {
                    Assert.AreEqual(0, g.Current, $"{name}: mục tiêu {g.Goal.Type} không bắt đầu từ 0");
                    Assert.IsFalse(g.IsDone, $"{name}: mục tiêu {g.Goal.Type} đã xong ngay khi vào màn");
                }
                Assert.AreEqual(GameStatus.Playing, s.Status, $"{name}: ván không ở trạng thái đang chơi");
            }
        }
    }
}

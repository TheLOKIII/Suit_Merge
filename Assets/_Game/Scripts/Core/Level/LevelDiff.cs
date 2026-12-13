using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Level
{
    /// <summary>
    /// Level Editor (13/12): so sánh sâu 2 <see cref="LevelData"/> — trả danh sách chỗ khác nhau (rỗng = giống hệt).
    /// Dùng để kiểm đọc → ghi → đọc lại không mất dữ liệu, và để cửa sổ biết màn có thay đổi chưa lưu.
    /// </summary>
    public static class LevelDiff
    {
        public static List<string> Compare(LevelData a, LevelData b)
        {
            var d = new List<string>();
            if (a == null || b == null)
            {
                if (a != b) d.Add(a == null ? "màn A rỗng" : "màn B rỗng");
                return d;
            }
            Same(d, "id", a.Id, b.Id);
            Same(d, "phase", a.Phase, b.Phase);
            Same(d, "type", a.Type ?? "", b.Type ?? "");
            Same(d, "difficulty", a.Difficulty, b.Difficulty);

            Same(d, "goals.count", a.Goals.Count, b.Goals.Count);
            for (int i = 0; i < System.Math.Min(a.Goals.Count, b.Goals.Count); i++)
            {
                GoalData x = a.Goals[i], y = b.Goals[i];
                string p = $"goals[{i}]";
                Same(d, p + ".type", x.Type, y.Type);
                Same(d, p + ".rank", x.Rank, y.Rank);
                Same(d, p + ".suit", x.Suit, y.Suit);
                Same(d, p + ".blocker", x.Blocker, y.Blocker);
                Same(d, p + ".count", x.Count, y.Count);
                Same(d, p + ".score", x.Score, y.Score);
            }

            SameList(d, "enabledSuitEffects", a.EnabledSuitEffects, b.EnabledSuitEffects);
            SameList(d, "unlockedBoosters", a.UnlockedBoosters, b.UnlockedBoosters);

            Same(d, "board.rows", a.BoardTokens.Count, b.BoardTokens.Count);
            for (int r = 0; r < System.Math.Min(a.BoardTokens.Count, b.BoardTokens.Count); r++)
                SameList(d, $"board[{r}]", a.BoardTokens[r], b.BoardTokens[r]);

            CompareDeck(d, a.Deck ?? new DeckData(), b.Deck ?? new DeckData());

            Same(d, "tutorial.count", a.Tutorial.Count, b.Tutorial.Count);
            for (int i = 0; i < System.Math.Min(a.Tutorial.Count, b.Tutorial.Count); i++)
            {
                TutorialStep x = a.Tutorial[i], y = b.Tutorial[i];
                string p = $"tutorial[{i}]";
                Same(d, p + ".turn", x.Turn, y.Turn);
                Same(d, p + ".text.vi", x.Text?.Vi ?? "", y.Text?.Vi ?? "");
                Same(d, p + ".text.en", x.Text?.En, y.Text?.En);
                Same(d, p + ".handPointer", x.HandPointer, y.HandPointer);
                Same(d, p + ".focusFrom", x.FocusFrom, y.FocusFrom);
                Same(d, p + ".focusTo", x.FocusTo, y.FocusTo);
                Same(d, p + ".focusHand", x.FocusHand, y.FocusHand);
                Same(d, p + ".focusGoal", x.FocusGoal, y.FocusGoal);
                Same(d, p + ".path", x.Path, y.Path);
                Same(d, p + ".tapToContinue", x.TapToContinue, y.TapToContinue);
            }
            Same(d, "tutorialOnce", a.TutorialOnce, b.TutorialOnce);
            Same(d, "opening", a.Opening, b.Opening);

            RewardData ra = a.Reward ?? new RewardData(), rb = b.Reward ?? new RewardData();
            Same(d, "reward.coins", ra.Coins, rb.Coins);
            Same(d, "reward.chest", ra.Chest, rb.Chest);
            Same(d, "reward.bigChest", ra.BigChest, rb.BigChest);
            return d;
        }

        private static void CompareDeck(List<string> d, DeckData a, DeckData b)
        {
            Same(d, "deck.size", a.Size, b.Size);
            Same(d, "deck.script.count", a.Script.Count, b.Script.Count);
            for (int i = 0; i < System.Math.Min(a.Script.Count, b.Script.Count); i++)
            {
                DeckScriptEntry x = a.Script[i], y = b.Script[i];
                string p = $"deck.script[{i}]";
                SameList(d, p + ".cards", x.Cards.Select(c => c.ToString()).ToList(), y.Cards.Select(c => c.ToString()).ToList());
                Same(d, p + ".orientation", x.Orientation, y.Orientation);
                SameList(d, p + ".hint", x.Hint, y.Hint);
                Same(d, p + ".hintOrientation", x.HintOrientation, y.HintOrientation);
            }

            if (a.Random == null || b.Random == null)
            {
                if ((a.Random == null) != (b.Random == null)) d.Add($"deck.random: {(a.Random == null ? "không có" : "có")} ≠ {(b.Random == null ? "không có" : "có")}");
                return;
            }
            RandomDeckData ra = a.Random, rb = b.Random;
            Same(d, "deck.random.minRank", ra.MinRank, rb.MinRank);
            Same(d, "deck.random.maxRank", ra.MaxRank, rb.MaxRank);
            SameMap(d, "deck.random.rankWeights", ra.RankWeights, rb.RankWeights);
            SameMap(d, "deck.random.suitWeights", ra.SuitWeights, rb.SuitWeights);
            Same(d, "deck.random.pairRatio", ra.PairRatio, rb.PairRatio);
            Same(d, "deck.random.seed", ra.Seed, rb.Seed);
        }

        private static void Same<T>(List<string> d, string path, T x, T y)
        {
            if (!EqualityComparer<T>.Default.Equals(x, y)) d.Add($"{path}: {Show(x)} ≠ {Show(y)}");
        }

        private static void SameList<T>(List<string> d, string path, IReadOnlyList<T> x, IReadOnlyList<T> y)
        {
            if (x.Count != y.Count || x.Where((v, i) => !EqualityComparer<T>.Default.Equals(v, y[i])).Any())
                d.Add($"{path}: [{string.Join(", ", x.Select(Show))}] ≠ [{string.Join(", ", y.Select(Show))}]");
        }

        private static void SameMap<TKey>(List<string> d, string path, IReadOnlyDictionary<TKey, double> x, IReadOnlyDictionary<TKey, double> y)
        {
            bool same = x.Count == y.Count && x.All(kv => y.TryGetValue(kv.Key, out double v) && v.Equals(kv.Value));
            if (!same) d.Add($"{path}: {{{string.Join(", ", x.Select(kv => kv.Key + ":" + Show(kv.Value)))}}} ≠ {{{string.Join(", ", y.Select(kv => kv.Key + ":" + Show(kv.Value)))}}}");
        }

        private static string Show<T>(T v)
        {
            if (v == null) return "null";
            if (v is double dbl) return dbl.ToString("R", CultureInfo.InvariantCulture);
            return v.ToString();
        }
    }
}

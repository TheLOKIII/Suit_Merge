using System;
using System.Collections.Generic;
using System.Linq;

namespace SuitMerge.Core.Level
{
    /// <summary>
    /// Level Editor Đợt 3 (13/12): dựng dữ liệu cho màn mới / màn nhân bản. Luôn trả bản sao sâu — không dính dữ liệu màn gốc.
    /// </summary>
    public static class LevelTemplates
    {
        public const int NewBoardSize = 5;

        /// <summary>Số màn kế tiếp (lớn nhất + 1; danh sách rỗng → 1).</summary>
        public static int NextId(IEnumerable<int> existingIds)
        {
            int max = 0;
            foreach (int id in existingIds) max = Math.Max(max, id);
            return max + 1;
        }

        /// <summary>
        /// Màn mới (kế hoạch đã chốt): chép thông tin màn <paramref name="basis"/> (loại, độ khó, chặng, chất, booster,
        /// thưởng, thiết lập rút ngẫu nhiên) với bàn trống 5×5, 1 mục tiêu điểm, không lá sắp sẵn, không hướng dẫn.
        /// <paramref name="basis"/> null → màn mặc định.
        /// </summary>
        public static LevelData NewLevel(int id, LevelData basis)
        {
            LevelData copy = basis != null ? Clone(basis) : null;
            var random = copy?.Deck.Random ?? new RandomDeckData { MinRank = Model.Rank.Two, MaxRank = Model.Rank.Seven };
            random.Seed = (uint)(id * 1000 + 1);
            return new LevelData
            {
                Id = id,
                Phase = copy?.Phase ?? 1,
                Type = copy?.Type ?? "Buildup",
                Difficulty = copy?.Difficulty ?? 2,
                Goals = new List<GoalData> { new GoalData { Type = GoalType.Score, Score = 1000 } },
                EnabledSuitEffects = copy?.EnabledSuitEffects.ToList() ?? new List<Model.Suit>(),
                UnlockedBoosters = copy?.UnlockedBoosters.ToList() ?? new List<BoosterType>(),
                BoardTokens = LevelBoardOps.CreateEmpty(NewBoardSize, NewBoardSize),
                Deck = new DeckData { Size = Math.Max(20, copy?.Deck.Size ?? 30), Random = random },
                Reward = new RewardData { Coins = copy?.Reward.Coins ?? 20 }
            };
        }

        /// <summary>
        /// Nhân bản: giữ nguyên bàn, mục tiêu, bộ bài (cả lá sắp sẵn + ô gợi ý), ô đặt sẵn, thưởng; đổi số màn.
        /// Bỏ phần hướng dẫn (chữ hướng dẫn viết riêng cho màn gốc) và rương lớn (chỉ màn cuối).
        /// </summary>
        public static LevelData Duplicate(LevelData source, int id)
        {
            LevelData copy = Clone(source);
            copy.Id = id;
            copy.Tutorial = Array.Empty<TutorialStep>();
            copy.TutorialOnce = false;
            copy.Reward.BigChest = false;
            return copy;
        }

        /// <summary>Bản sao sâu qua JSON (đúng định dạng file — đã kiểm đọc-ghi-đọc cả 50 màn).</summary>
        public static LevelData Clone(LevelData level)
        {
            LevelLoadResult r = LevelLoader.Load(LevelWriter.Write(level), "clone");
            if (!r.Ok) throw new InvalidOperationException("Không sao chép được màn: " + string.Join("; ", r.Errors));
            return r.Level;
        }
    }
}

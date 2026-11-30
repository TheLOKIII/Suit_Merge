using System.Collections.Generic;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Rules
{
    /// <summary>
    /// Tìm nhóm lá cùng rank kề cạnh 4 hướng chứa ô neo (spec 3.2).
    /// Lá úp / còn băng không tham gia.
    /// Joker (bước D1, spec 3.2):
    /// <list type="bullet">
    /// <item>Joker KHÔNG phải ô neo → khớp mọi rank (nằm trong nhóm rank của lá neo).</item>
    /// <item>Joker là ô neo → thử rank của từng lá kề (kể cả lá kề qua Joker khác), chọn rank cho nhóm LỚN NHẤT;
    /// bằng nhau → rank CAO hơn.</item>
    /// <item>Nhóm phải có ít nhất 1 lá không-Joker.</item>
    /// </list>
    /// Bàn không có Joker → kết quả y hệt trước D1.
    /// </summary>
    public static class GroupFinder
    {
        /// <summary>
        /// Trả về các ô trong nhóm (gồm cả anchor), sắp xếp row-major.
        /// Danh sách rỗng nếu anchor không có lá hợp lệ.
        /// <paramref name="excluded"/>: các ô coi như không khớp (vd lá ♣ vừa sinh khi cờ clubSpawnJoinsChain = false).
        /// </summary>
        public static List<CellPos> FindGroup(Board board, CellPos anchor, ICollection<CellPos> excluded = null) =>
            FindGroup(board, anchor, excluded, out _);

        /// <summary>
        /// Như trên, kèm <paramref name="rank"/> = rank của nhóm (với Joker neo: rank đã chọn; nhóm rỗng: rank lá neo).
        /// </summary>
        public static List<CellPos> FindGroup(Board board, CellPos anchor, ICollection<CellPos> excluded, out Rank rank)
        {
            Card anchorCard = board.GetCard(anchor);
            rank = anchorCard?.Rank ?? Rank.Two;
            if (!CanMatch(anchorCard)) return new List<CellPos>();
            if (!anchorCard.IsJoker) return Flood(board, anchor, anchorCard.Rank, excluded);

            List<CellPos> best = new List<CellPos>();
            Rank bestRank = rank;
            foreach (Rank candidate in JokerCandidateRanks(board, anchor, excluded))
            {
                List<CellPos> group = Flood(board, anchor, candidate, excluded);
                if (group.Count > best.Count || (group.Count == best.Count && group.Count > 0 && candidate > bestRank))
                {
                    best = group;
                    bestRank = candidate;
                }
            }
            if (best.Count > 0) rank = bestRank;
            return best;
        }

        /// <summary>Flood-fill từ <paramref name="anchor"/> qua lá rank <paramref name="rank"/> hoặc Joker.</summary>
        private static List<CellPos> Flood(Board board, CellPos anchor, Rank rank, ICollection<CellPos> excluded)
        {
            var result = new List<CellPos>();
            var visited = new HashSet<CellPos> { anchor };
            var frontier = new Queue<CellPos>();
            frontier.Enqueue(anchor);

            while (frontier.Count > 0)
            {
                CellPos p = frontier.Dequeue();
                result.Add(p);
                foreach (CellPos n in p.Neighbors4())
                {
                    if (visited.Contains(n)) continue;
                    if (excluded != null && excluded.Contains(n)) continue;
                    Card card = board.GetCard(n);
                    if (!CanMatch(card) || (!card.IsJoker && card.Rank != rank)) continue;
                    visited.Add(n);
                    frontier.Enqueue(n);
                }
            }

            result.Sort();
            return result;
        }

        /// <summary>Rank của các lá không-Joker kề vùng Joker liền nhau chứa <paramref name="anchor"/> (không trùng).</summary>
        private static List<Rank> JokerCandidateRanks(Board board, CellPos anchor, ICollection<CellPos> excluded)
        {
            var ranks = new List<Rank>();
            var visited = new HashSet<CellPos> { anchor };
            var jokers = new Queue<CellPos>();
            jokers.Enqueue(anchor);
            while (jokers.Count > 0)
            {
                CellPos p = jokers.Dequeue();
                foreach (CellPos n in p.Neighbors4())
                {
                    if (!visited.Add(n)) continue;
                    if (excluded != null && excluded.Contains(n)) continue;
                    Card card = board.GetCard(n);
                    if (!CanMatch(card)) continue;
                    if (card.IsJoker) jokers.Enqueue(n);
                    else if (!ranks.Contains(card.Rank)) ranks.Add(card.Rank);
                }
            }
            return ranks;
        }

        private static bool CanMatch(Card card) => card != null && card.CanJoinGroup;
    }
}

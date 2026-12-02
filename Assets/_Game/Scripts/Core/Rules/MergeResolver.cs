using System.Collections.Generic;
using SuitMerge.Core.Config;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Core.Rules
{
    /// <summary>
    /// Bước RESOLVE của một lượt (spec 3.1 bước 4 + 3.3).
    /// Có: merge, chain, điểm, Ace, hiệu ứng 4 chất (1.4), Joker (D1: rank nhóm do GroupFinder chọn, chất trung tính).
    /// Bước E1: tác động lên Đá (spec 3.3 bước 7, 8.1) — merge kề cạnh −1 HP, ♠ −2 HP, mỗi viên tối đa 1 lần mỗi merge.
    /// Bước E2: Lá úp kề cạnh nhóm được lật (spec 8.2) → vào CUỐI hàng đợi theo row-major (spec 3.1) → lật xong có nhóm ≥ 3
    /// thì merge (1 bước chain). ♠ xoá lá úp, cộng điểm theo rank ẩn.
    /// Bước E3: Băng kề cạnh nhóm −1 lớp (1 lần / lá / merge); hết băng → vào cuối hàng đợi như lá vừa lật (spec 8.3).
    /// ♠ xoá cả lá băng.
    /// Bước E4: Ô ấn (spec 4.8, 3.3 bước 2): nhóm đồng chất (chất đã mở) → hiệu ứng nhóm, ấn giữ; ngược lại neo trên ấn →
    /// hiệu ứng chất của ấn, ấn tiêu hao. Merge ra Át: bỏ qua hiệu ứng, ấn giữ (bạn chốt 02/12).
    /// Bước E5: bom trong nhóm merge / bị ♠ dọn → gỡ (BombDefusedEvent). Đếm ngược do GameSession làm cuối lượt.
    /// </summary>
    public sealed class MergeResolver
    {
        private readonly GameConfig _config;

        public MergeResolver(GameConfig config)
        {
            _config = config;
        }

        public sealed class Result
        {
            private readonly int[] _suitActivations = new int[5]; // chỉ số = (int)Suit

            public int MergeCount { get; internal set; }
            public int ScoreGained { get; internal set; }
            public int AcesCreated { get; internal set; }

            /// <summary>Số lần hiệu ứng chất <paramref name="suit"/> được kích hoạt trong lượt.</summary>
            public int SuitActivations(Suit suit) => _suitActivations[(int)suit];

            internal void AddSuitActivation(Suit suit) => _suitActivations[(int)suit]++;

            internal int[] CopySuitActivations() => (int[])_suitActivations.Clone();
        }

        /// <summary>Xử lý toàn bộ merge/chain bắt đầu từ ô vừa đặt. Ghi event vào <paramref name="events"/>.</summary>
        public Result Resolve(GameState state, CellPos placed, List<GameEvent> events)
        {
            var result = new Result();
            // Lá ♣ sinh trong lượt — chỉ bị loại khỏi nhóm khi cờ clubSpawnJoinsChain = false (spec 4.3)
            HashSet<CellPos> excluded = _config.clubSpawnJoinsChain ? null : new HashSet<CellPos>();
            int chainStep = 0;
            RunQueue(state, placed, ref chainStep, result, excluded, null, events);
            return result;
        }

        /// <summary>
        /// Khối đôi (spec 3.1 bước 4, 4.9 — thứ tự ① trước ②): resolve hết lá ① (gồm chain) rồi mới tới lá ②.
        /// Trong lúc ① resolve, ô ② "chờ" — ♠ bỏ qua ô đó. Lá ② bị merge của ① lấy mất (ô trống / đã thành lá mới)
        /// thì bỏ qua. chainStep đếm chung cả lượt.
        /// </summary>
        /// <param name="secondCard">Đúng object lá ② đã đặt xuống bàn (để nhận ra lá gốc còn hay không).</param>
        public Result ResolvePair(GameState state, CellPos first, CellPos second, Card secondCard, List<GameEvent> events)
        {
            var result = new Result();
            HashSet<CellPos> excluded = _config.clubSpawnJoinsChain ? null : new HashSet<CellPos>();
            var pending = new HashSet<CellPos> { second };
            int chainStep = 0;
            RunQueue(state, first, ref chainStep, result, excluded, pending, events);

            pending.Clear();
            if (!ReferenceEquals(state.Board.GetCard(second), secondCard)) return result;
            events.Add(new PairSecondResolveEvent(second));
            RunQueue(state, second, ref chainStep, result, excluded, null, events);
            return result;
        }

        /// <summary>
        /// Hàng đợi ô neo bắt đầu từ <paramref name="start"/>. Chain tại anchor được đẩy lên ĐẦU hàng đợi (spec 3.1).
        /// <paramref name="pending"/> = ô lá cùng khối chưa tới lượt resolve (♠ không xóa).
        /// </summary>
        private void RunQueue(GameState state, CellPos start, ref int chainStep, Result result,
            HashSet<CellPos> excluded, HashSet<CellPos> pending, List<GameEvent> events)
        {
            Board board = state.Board;
            var queue = new LinkedList<CellPos>();
            queue.AddLast(start);

            while (queue.Count > 0)
            {
                CellPos anchor = queue.First.Value;
                queue.RemoveFirst();

                List<CellPos> group = GroupFinder.FindGroup(board, anchor, excluded, out Rank groupRank);
                if (group.Count < 3) continue;

                chainStep++;
                Card anchorCard = board.GetCard(anchor);
                // Quyết định #2: chất lá kết quả = chất lá neo. Joker neo (spec 3.3 bước 4): nhóm đồng chất X → X,
                // ngược lại chất lá không-Joker đầu tiên theo row-major.
                Suit anchorSuit = anchorCard.IsJoker ? SuitEffects.JokerResultSuit(board, group) : anchorCard.Suit;

                // Merge ra Ace bỏ qua mọi hiệu ứng chất (spec 3.3 bước 3, 4.6)
                Suit effect = groupRank == Rank.King
                    ? Suit.None
                    : SuitEffects.DetermineEffectSuit(board, group, state.EnabledSuitEffects);
                Suit sigil = board[anchor].Sigil;
                bool useSigil = groupRank != Rank.King && effect == Suit.None && sigil != Suit.None; // bước E4

                events.Add(new MergeStartedEvent(group, anchor, chainStep));
                if (chainStep >= 2) events.Add(new ChainStepEvent(chainStep));
                if (useSigil)
                {
                    effect = sigil;
                    board[anchor].Sigil = Suit.None;
                    events.Add(new SigilConsumedEvent(anchor, sigil));
                }
                foreach (CellPos p in group) // bước E5: bom vào nhóm merge = gỡ
                    if (board.GetCard(p)?.BombCountdown is int cd)
                        events.Add(new BombDefusedEvent(p, cd, BombDefuseCause.Merge));

                foreach (CellPos p in group)
                    board[p].Card = null;
                var hitBySpade = new HashSet<CellPos>(); // ♠ đã trúng → merge này không trừ kề cạnh nữa (spec 8)

                int gained;
                int bonus = 0;
                if (groupRank == Rank.King)
                {
                    // Ace: biến mất ngay, ô trống, không chain tiếp (spec 4.6)
                    gained = ScoreCalculator.AceScore(_config);
                    result.AcesCreated++;
                    events.Add(new AceCreatedEvent(anchor, gained));
                }
                else
                {
                    int overflowRanks = 0;
                    Rank newRank = effect == Suit.Heart
                        ? SuitEffects.HeartRank(groupRank, group.Count, out overflowRanks)
                        : groupRank.Next();
                    int suitMultiplier = effect == Suit.Diamond ? _config.diamondMultiplier : 1;

                    var newCard = new Card(newRank, anchorSuit);
                    board[anchor].Card = newCard;
                    gained = ScoreCalculator.MergeScore(newRank, group.Count, suitMultiplier, chainStep, _config);
                    events.Add(new CardCreatedEvent(anchor, newCard.Clone(), gained));

                    bonus = ApplyEffect(effect, board, anchor, groupRank, newRank, overflowRanks, gained, excluded, pending, events, hitBySpade);
                    if (effect != Suit.None) result.AddSuitActivation(effect);

                    queue.AddFirst(anchor);
                }

                // Bước E8 (02/12, bạn chốt): chỉ Ô RA LÁ MỚI (neo) kề vật cản mới tính — kể cả khi ra Át (ô neo vẫn tính)
                bonus += HitAdjacentStones(board, anchor, hitBySpade, events); // spec 3.3 bước 7
                ReleaseAdjacent(board, anchor, queue, events);                  // bước E2 lật lá úp, E3 nứt / tan băng

                int oldScore = state.Score;
                state.Score += gained + bonus;
                result.ScoreGained += gained + bonus;
                result.MergeCount++;
                events.Add(new ScoreChangedEvent(oldScore, state.Score));
            }
        }

        /// <summary>
        /// Áp hiệu ứng chất sau khi lá kết quả đã nằm ở anchor (spec 3.3 bước 6). Trả về điểm cộng thêm
        /// ngoài điểm merge (♥ vượt K, ♣ bàn đầy, ♠ dọn 3×3). ♦ đã nằm trong điểm merge.
        /// </summary>
        private int ApplyEffect(Suit effect, Board board, CellPos anchor, Rank groupRank, Rank newRank,
            int overflowRanks, int mergeScore, HashSet<CellPos> excluded, HashSet<CellPos> pending, List<GameEvent> events,
            HashSet<CellPos> hitBySpade)
        {
            switch (effect)
            {
                case Suit.Diamond:
                    events.Add(new DiamondBonusEvent(anchor, _config.diamondMultiplier));
                    return 0;

                case Suit.Heart:
                {
                    int bonus = overflowRanks * _config.heartOverflowPerRank; // cộng thẳng, không nhân
                    events.Add(new HeartLeapEvent(anchor, groupRank, newRank, overflowRanks, bonus));
                    return bonus;
                }

                case Suit.Club:
                {
                    CellPos? spawn = SpawnCellFinder.Find(board, anchor);
                    if (spawn == null)
                    {
                        // Bàn đầy: nhận thêm 1 lần điểm merge (spec 4.1)
                        events.Add(new ClubSpawnEvent(anchor, null, null, mergeScore));
                        return mergeScore;
                    }
                    var spawned = new Card(newRank, Suit.Club);
                    board[spawn.Value].Card = spawned;
                    excluded?.Add(spawn.Value);
                    events.Add(new ClubSpawnEvent(anchor, spawn.Value, spawned.Clone(), 0));
                    return 0;
                }

                case Suit.Spade:
                {
                    List<CellPos> area = SuitEffects.SpadeArea(board, anchor);
                    if (pending != null) area.RemoveAll(pending.Contains); // lá cùng khối chưa resolve: miễn ♠ (spec 4.9)
                    var clearedCells = new List<CellPos>();
                    var clearedCards = new List<Card>();
                    int bonus = 0;
                    foreach (CellPos p in area)
                    {
                        if (board[p].HasStone)
                        {
                            hitBySpade.Add(p);
                            bonus += DamageStone(board, p, _config.spadeStoneDamage, true, events);
                            continue;
                        }
                        Card card = board[p].Card;
                        if (card == null) continue;
                        bonus += SuitEffects.SpadeClearScore(card, _config.spadeClearPerRankValue);
                        clearedCells.Add(p);
                        clearedCards.Add(card.Clone());
                        board[p].Card = null;
                        excluded?.Remove(p);
                    }
                    events.Add(new SpadeClearEvent(anchor, area, clearedCells, clearedCards, bonus));
                    for (int i = 0; i < clearedCards.Count; i++) // bước E5: ♠ dọn bom = gỡ
                        if (clearedCards[i].BombCountdown is int cd)
                            events.Add(new BombDefusedEvent(clearedCells[i], cd, BombDefuseCause.Spade));
                    return bonus;
                }

                default:
                    return 0;
            }
        }

        /// <summary>
        /// "Merge kề cạnh" (bước E8, 02/12 — thay luật cũ "bất kỳ ô nào của nhóm"): đá kề 4 hướng với Ô RA LÁ MỚI (neo)
        /// −1 HP; mỗi viên 1 lần mỗi bước merge, bỏ qua viên ♠ vừa trúng. Thứ tự row-major. Trả điểm đá vỡ.
        /// </summary>
        private int HitAdjacentStones(Board board, CellPos anchor, HashSet<CellPos> hitBySpade, List<GameEvent> events)
        {
            var stones = new SortedSet<CellPos>();
            foreach (CellPos n in anchor.Neighbors4())
                if (board.InBounds(n) && board[n].HasStone && !hitBySpade.Contains(n)) stones.Add(n);
            int bonus = 0;
            foreach (CellPos s in stones) bonus += DamageStone(board, s, 1, false, events);
            return bonus;
        }

        /// <summary>
        /// Lá kề 4 hướng với Ô RA LÁ MỚI (neo — bước E8, 02/12), mỗi lá 1 lần / bước merge, xét theo row-major (spec 3.1):
        /// E2 Lá úp → lật; E3 Băng → −1 lớp, hết băng thì tan. Ô vừa lật / tan vào cuối hàng đợi.
        /// </summary>
        private static void ReleaseAdjacent(Board board, CellPos anchor, LinkedList<CellPos> queue, List<GameEvent> events)
        {
            var cells = new SortedSet<CellPos>();
            foreach (CellPos n in anchor.Neighbors4())
                if (board.InBounds(n) && board.GetCard(n) is Card c && (c.FaceDown || c.IceLayers > 0)) cells.Add(n);
            foreach (CellPos f in cells)
            {
                Card card = board.GetCard(f);
                if (card.FaceDown)
                {
                    card.FaceDown = false;
                    events.Add(new CardFlippedEvent(f, card.Clone(), false));
                    if (card.IceLayers == 0) queue.AddLast(f);
                    continue;
                }
                int before = card.IceLayers;
                card.IceLayers = before - 1;
                if (card.IceLayers > 0)
                {
                    events.Add(new IceCrackedEvent(f, before, card.IceLayers));
                    continue;
                }
                events.Add(new IceThawedEvent(f, card.Clone(), before, false));
                queue.AddLast(f);
            }
        }

        /// <summary>Trừ <paramref name="damage"/> HP đá ở <paramref name="p"/>; vỡ → ô trống + điểm (spec 8.1). Trả điểm.</summary>
        private int DamageStone(Board board, CellPos p, int damage, bool bySpade, List<GameEvent> events)
        {
            Cell cell = board[p];
            int before = cell.StoneHp;
            int after = before - damage;
            if (after > 0)
            {
                cell.StoneHp = after;
                events.Add(new StoneHitEvent(p, before, after, bySpade));
                return 0;
            }
            int initial = cell.StoneInitialHp > 0 ? cell.StoneInitialHp : before;
            int score = _config.stoneBreakPerHp * initial;
            cell.ClearStone();
            events.Add(new StoneBrokenEvent(p, initial, before, score, bySpade));
            return score;
        }
    }
}

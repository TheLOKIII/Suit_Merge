using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Session
{
    /// <summary>
    /// Sự kiện Logic Core gửi cho View để phát animation theo đúng thứ tự (spec 10.3).
    /// Card trong event là bản sao — View đọc thoải mái, không ảnh hưởng state.
    /// </summary>
    public abstract class GameEvent
    {
    }

    /// <summary>Lá được thả vào ô.</summary>
    public sealed class CardPlacedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public Card Card { get; }

        public CardPlacedEvent(CellPos cell, Card card)
        {
            Cell = cell;
            Card = card;
        }

        public override string ToString() => $"CardPlaced {Card} @ {Cell}";
    }

    /// <summary>
    /// Khối đôi: lá ① đã resolve xong, bắt đầu resolve lá ② tại <see cref="Cell"/> (spec 4.9). Không có event này nếu
    /// lá ② đã bị merge của lá ① lấy mất.
    /// </summary>
    public sealed class PairSecondResolveEvent : GameEvent
    {
        public CellPos Cell { get; }

        public PairSecondResolveEvent(CellPos cell)
        {
            Cell = cell;
        }

        public override string ToString() => $"PairSecondResolve @ {Cell}";
    }

    /// <summary>Khối đôi trên tay xoay 90° (spec 10.3 <c>PieceRotated</c>) — không phải 1 lượt.</summary>
    public sealed class PieceRotatedEvent : GameEvent
    {
        /// <summary>Piece sau khi xoay (bản sao).</summary>
        public Piece Piece { get; }

        public PieceRotatedEvent(Piece piece)
        {
            Piece = piece;
        }

        public override string ToString() => $"PieceRotated {Piece} ({Piece.Orientation})";
    }

    /// <summary>Một nhóm bắt đầu merge — các lá bay về anchor.</summary>
    public sealed class MergeStartedEvent : GameEvent
    {
        public IReadOnlyList<CellPos> Group { get; }
        public CellPos Anchor { get; }
        public int ChainStep { get; }

        public MergeStartedEvent(IReadOnlyList<CellPos> group, CellPos anchor, int chainStep)
        {
            Group = group;
            Anchor = anchor;
            ChainStep = chainStep;
        }

        public override string ToString() => $"MergeStarted N={Group.Count} @ {Anchor} k={ChainStep}";
    }

    /// <summary>Bước chain thứ k (k ≥ 2) — popup "Combo ×k".</summary>
    public sealed class ChainStepEvent : GameEvent
    {
        public int Step { get; }

        public ChainStepEvent(int step)
        {
            Step = step;
        }

        public override string ToString() => $"ChainStep {Step}";
    }

    /// <summary>Lá kết quả merge xuất hiện tại ô, kèm điểm của merge đó.</summary>
    public sealed class CardCreatedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public Card Card { get; }
        public int ScoreGained { get; }

        public CardCreatedEvent(CellPos cell, Card card, int scoreGained)
        {
            Cell = cell;
            Card = card;
            ScoreGained = scoreGained;
        }

        public override string ToString() => $"CardCreated {Card} @ {Cell} +{ScoreGained}";
    }

    /// <summary>Merge K ra Ace: lá biến mất, ô trống, cộng điểm Ace.</summary>
    public sealed class AceCreatedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public int ScoreGained { get; }

        public AceCreatedEvent(CellPos cell, int scoreGained)
        {
            Cell = cell;
            ScoreGained = scoreGained;
        }

        public override string ToString() => $"AceCreated @ {Cell} +{ScoreGained}";
    }

    /// <summary>Tổng điểm thay đổi.</summary>
    public sealed class ScoreChangedEvent : GameEvent
    {
        public int OldScore { get; }
        public int NewScore { get; }

        public ScoreChangedEvent(int oldScore, int newScore)
        {
            OldScore = oldScore;
            NewScore = newScore;
        }

        public override string ToString() => $"ScoreChanged {OldScore} -> {NewScore}";
    }

    /// <summary>Sau lượt đặt: Piece Next thành Piece hiện tại, rút Piece Next mới (null = hết lá).</summary>
    public sealed class CardsDrawnEvent : GameEvent
    {
        public Piece CurrentPiece { get; }
        public Piece NextPiece { get; }
        /// <summary>Lối tắt: lá ① của Piece hiện tại.</summary>
        public Card Current => CurrentPiece?.First;
        /// <summary>Lối tắt: lá ① của Piece Next.</summary>
        public Card Next => NextPiece?.First;

        public CardsDrawnEvent(Piece currentPiece, Piece nextPiece)
        {
            CurrentPiece = currentPiece;
            NextPiece = nextPiece;
        }

        public override string ToString() =>
            $"CardsDrawn current={CurrentPiece?.ToString() ?? "-"} next={NextPiece?.ToString() ?? "-"}";
    }

    /// <summary>Ván kết thúc do thua.</summary>
    public sealed class GameOverEvent : GameEvent
    {
        public LoseReason Reason { get; }
        public int FinalScore { get; }

        public GameOverEvent(LoseReason reason, int finalScore)
        {
            Reason = reason;
            FinalScore = finalScore;
        }

        public override string ToString() => $"GameOver {Reason} score={FinalScore}";
    }

    /// <summary>Level: tiến độ mục tiêu thứ <see cref="Index"/> đổi sau lượt (phát sau CardsDrawn).</summary>
    public sealed class GoalProgressEvent : GameEvent
    {
        public int Index { get; }
        public int OldValue { get; }
        public int NewValue { get; }
        public int Target { get; }
        /// <summary>Mục tiêu vừa hoàn thành ở lượt này.</summary>
        public bool JustCompleted { get; }

        public GoalProgressEvent(int index, int oldValue, int newValue, int target, bool justCompleted)
        {
            Index = index;
            OldValue = oldValue;
            NewValue = newValue;
            Target = target;
            JustCompleted = justCompleted;
        }

        public override string ToString() =>
            $"GoalProgress #{Index} {OldValue} -> {NewValue}/{Target}{(JustCompleted ? " DONE" : "")}";
    }

    /// <summary>Level: mọi mục tiêu đã xong → THẮNG (phát cuối lượt, thay cho GameOver).</summary>
    public sealed class LevelWonEvent : GameEvent
    {
        public int FinalScore { get; }

        public LevelWonEvent(int finalScore)
        {
            FinalScore = finalScore;
        }

        public override string ToString() => $"LevelWon score={FinalScore}";
    }

    // ---------- Hiệu ứng chất (bước 1.4) — phát ngay sau CardCreated của merge đó ----------

    /// <summary>♦: điểm merge vừa rồi đã được nhân <see cref="Multiplier"/> (badge "×3").</summary>
    public sealed class DiamondBonusEvent : GameEvent
    {
        public CellPos Cell { get; }
        public int Multiplier { get; }

        public DiamondBonusEvent(CellPos cell, int multiplier)
        {
            Cell = cell;
            Multiplier = multiplier;
        }

        public override string ToString() => $"DiamondBonus x{Multiplier} @ {Cell}";
    }

    /// <summary>♥: lá kết quả nhảy từ <see cref="FromRank"/> lên <see cref="ToRank"/> (badge "+N"); vượt K → điểm bù.</summary>
    public sealed class HeartLeapEvent : GameEvent
    {
        public CellPos Cell { get; }
        /// <summary>Rank của nhóm trước khi merge.</summary>
        public Rank FromRank { get; }
        public Rank ToRank { get; }
        /// <summary>Số rank nhảy lên (ToRank − FromRank).</summary>
        public int Leap => ToRank.Value() - FromRank.Value();
        public int OverflowRanks { get; }
        public int OverflowBonus { get; }

        public HeartLeapEvent(CellPos cell, Rank fromRank, Rank toRank, int overflowRanks, int overflowBonus)
        {
            Cell = cell;
            FromRank = fromRank;
            ToRank = toRank;
            OverflowRanks = overflowRanks;
            OverflowBonus = overflowBonus;
        }

        public override string ToString() =>
            $"HeartLeap {FromRank.ToLabel()}->{ToRank.ToLabel()} @ {Cell}" + (OverflowBonus > 0 ? $" +{OverflowBonus}" : "");
    }

    /// <summary>
    /// ♣: sinh thêm lá <see cref="Card"/> tại <see cref="SpawnCell"/> (bay từ <see cref="Origin"/>).
    /// Bàn đầy → SpawnCell = null, Card = null, cộng <see cref="FallbackBonus"/>.
    /// </summary>
    public sealed class ClubSpawnEvent : GameEvent
    {
        public CellPos Origin { get; }
        public CellPos? SpawnCell { get; }
        public Card Card { get; }
        public int FallbackBonus { get; }

        public ClubSpawnEvent(CellPos origin, CellPos? spawnCell, Card card, int fallbackBonus)
        {
            Origin = origin;
            SpawnCell = spawnCell;
            Card = card;
            FallbackBonus = fallbackBonus;
        }

        public override string ToString() => SpawnCell.HasValue
            ? $"ClubSpawn {Card} @ {SpawnCell.Value} from {Origin}"
            : $"ClubSpawn board full @ {Origin} +{FallbackBonus}";
    }

    /// <summary>♠: dọn vùng 3×3 quanh <see cref="Center"/> (trừ lá kết quả). Mỗi lá bị xóa được RankValue × 10.</summary>
    public sealed class SpadeClearEvent : GameEvent
    {
        public CellPos Center { get; }
        /// <summary>Mọi ô tồn tại trong vùng 3×3 (trừ tâm) — vùng quét.</summary>
        public IReadOnlyList<CellPos> Area { get; }
        /// <summary>Các ô có lá bị xóa (cùng thứ tự với <see cref="ClearedCards"/>).</summary>
        public IReadOnlyList<CellPos> ClearedCells { get; }
        public IReadOnlyList<Card> ClearedCards { get; }
        public int Bonus { get; }

        public SpadeClearEvent(CellPos center, IReadOnlyList<CellPos> area, IReadOnlyList<CellPos> clearedCells,
            IReadOnlyList<Card> clearedCards, int bonus)
        {
            Center = center;
            Area = area;
            ClearedCells = clearedCells;
            ClearedCards = clearedCards;
            Bonus = bonus;
        }

        public override string ToString() => $"SpadeClear @ {Center} cleared={ClearedCells.Count} +{Bonus}";
    }

    /// <summary>
    /// Bước E1 — Đá bị trúng nhưng CHƯA vỡ (spec 8.1, event <c>BlockerHit</c>): HP <see cref="HpBefore"/> → <see cref="HpAfter"/>.
    /// <see cref="BySpade"/> = do ♠ (−2), ngược lại do merge kề cạnh (−1).
    /// </summary>
    public sealed class StoneHitEvent : GameEvent
    {
        public CellPos Cell { get; }
        public int HpBefore { get; }
        public int HpAfter { get; }
        public bool BySpade { get; }

        public StoneHitEvent(CellPos cell, int hpBefore, int hpAfter, bool bySpade)
        {
            Cell = cell;
            HpBefore = hpBefore;
            HpAfter = hpAfter;
            BySpade = bySpade;
        }

        public override string ToString() => $"StoneHit @ {Cell} {HpBefore}→{HpAfter}{(BySpade ? " (♠)" : "")}";
    }

    /// <summary>Bước E5: cách một quả Bom được gỡ.</summary>
    public enum BombDefuseCause
    {
        /// <summary>Bom nằm trong nhóm merge.</summary>
        Merge,
        /// <summary>Bị ♠ dọn 3×3.</summary>
        Spade,
        /// <summary>Hồi sinh "Bom nổ" (bạn chốt 02/12: gỡ mọi bom, vẫn tính mục tiêu).</summary>
        Revive
    }

    /// <summary>Bước E5 — Bom được gỡ (spec 8.4). Mục tiêu "Gỡ Bom" +1.</summary>
    public sealed class BombDefusedEvent : GameEvent
    {
        public CellPos Cell { get; }
        /// <summary>CD lúc được gỡ.</summary>
        public int Countdown { get; }
        public BombDefuseCause Cause { get; }

        public BombDefusedEvent(CellPos cell, int countdown, BombDefuseCause cause)
        {
            Cell = cell;
            Countdown = countdown;
            Cause = cause;
        }

        public override string ToString() => $"BombDefused @ {Cell} (CD {Countdown}, {Cause})";
    }

    /// <summary>Bước E5 — cuối lượt đặt lá: mọi bom còn trên bàn CD −1 (spec 3.1 bước 5). CD mới của từng quả.</summary>
    public sealed class BombTickEvent : GameEvent
    {
        public IReadOnlyList<(CellPos Cell, int Countdown)> Bombs { get; }

        public BombTickEvent(IReadOnlyList<(CellPos, int)> bombs)
        {
            Bombs = bombs;
        }

        public override string ToString() => "BombTick " + string.Join(" ", System.Linq.Enumerable.Select(Bombs, b => $"{b.Cell}={b.Countdown}"));
    }

    /// <summary>Bước E5 — bom về 0 → THUA (luật 29/11). Phát ngay trước <see cref="GameOverEvent"/>.</summary>
    public sealed class BombExplodedEvent : GameEvent
    {
        public IReadOnlyList<CellPos> Cells { get; }

        public BombExplodedEvent(IReadOnlyList<CellPos> cells)
        {
            Cells = cells;
        }

        public override string ToString() => "BombExploded " + string.Join(" ", Cells);
    }

    /// <summary>
    /// Bước E4 — Ô ấn bị tiêu hao (spec 4.8, event <c>SigilConsumed</c>): merge LẪN CHẤT có neo nằm trên ấn
    /// <see cref="Suit"/> → merge nhận hiệu ứng chất của ấn, ấn mất. Phát ngay sau <see cref="MergeStartedEvent"/>.
    /// Mục tiêu "Kích hoạt Ô Ấn" +1.
    /// </summary>
    public sealed class SigilConsumedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public Suit Suit { get; }

        public SigilConsumedEvent(CellPos cell, Suit suit)
        {
            Cell = cell;
            Suit = suit;
        }

        public override string ToString() => $"SigilConsumed @ {Cell} ({Suit})";
    }

    /// <summary>
    /// Bước E3 — Băng nứt nhưng CHƯA tan (spec 8.3): lớp <see cref="LayersBefore"/> → <see cref="LayersAfter"/> (≥ 1).
    /// </summary>
    public sealed class IceCrackedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public int LayersBefore { get; }
        public int LayersAfter { get; }

        public IceCrackedEvent(CellPos cell, int layersBefore, int layersAfter)
        {
            Cell = cell;
            LayersBefore = layersBefore;
            LayersAfter = layersAfter;
        }

        public override string ToString() => $"IceCracked @ {Cell} {LayersBefore}→{LayersAfter}";
    }

    /// <summary>
    /// Bước E3 — Băng tan hẳn (spec 8.3): lá thành lá thường (<see cref="Card"/> = lá sau khi tan), vào cuối hàng đợi.
    /// Do merge kề cạnh hoặc Búa (<see cref="ByHammer"/>: phá hết mọi lớp). Mục tiêu "Phá Băng" +1.
    /// </summary>
    public sealed class IceThawedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public Card Card { get; }
        public int LayersBefore { get; }
        public bool ByHammer { get; }

        public IceThawedEvent(CellPos cell, Card card, int layersBefore, bool byHammer)
        {
            Cell = cell;
            Card = card;
            LayersBefore = layersBefore;
            ByHammer = byHammer;
        }

        public override string ToString() => $"IceThawed @ {Cell} ({LayersBefore} lớp) → {Card}{(ByHammer ? " (Búa)" : "")}";
    }

    /// <summary>
    /// Bước E2 — Lá úp được lật (spec 8.2, event <c>CardFlipped</c>): do merge kề cạnh hoặc Búa (<see cref="ByHammer"/>).
    /// <see cref="Card"/> = lá sau khi lật (đã ngửa). Mục tiêu "Lật Lá úp" +1.
    /// </summary>
    public sealed class CardFlippedEvent : GameEvent
    {
        public CellPos Cell { get; }
        public Card Card { get; }
        public bool ByHammer { get; }

        public CardFlippedEvent(CellPos cell, Card card, bool byHammer)
        {
            Cell = cell;
            Card = card;
            ByHammer = byHammer;
        }

        public override string ToString() => $"CardFlipped @ {Cell} → {Card}{(ByHammer ? " (Búa)" : "")}";
    }

    /// <summary>
    /// Bước E1 — Đá vỡ (spec 8.1, event <c>BlockerBroken</c>): ô thành trống, +stoneBreakPerHp × HP ban đầu
    /// (Búa: 0 điểm). Mục tiêu "Phá Đá" +1.
    /// </summary>
    public sealed class StoneBrokenEvent : GameEvent
    {
        public CellPos Cell { get; }
        public int InitialHp { get; }
        public int HpBefore { get; }
        public int Score { get; }
        public bool BySpade { get; }

        public StoneBrokenEvent(CellPos cell, int initialHp, int hpBefore, int score, bool bySpade)
        {
            Cell = cell;
            InitialHp = initialHp;
            HpBefore = hpBefore;
            Score = score;
            BySpade = bySpade;
        }

        public override string ToString() => $"StoneBroken @ {Cell} (HP {InitialHp}) +{Score}{(BySpade ? " (♠)" : "")}";
    }

    /// <summary>
    /// Bước C1: hồi sinh sau khi xem quảng cáo (1 lần mỗi level / ván Endless). Một lần hồi sinh chữa MỌI chỗ đang kẹt:
    /// bàn đầy → bỏ lá hạng thấp nhất; hết bài → thêm lá đơn vào deck rồi rút; khối đôi hết chỗ → giữ lá ①.
    /// Không cộng điểm, không tính mục tiêu.
    /// </summary>
    public sealed class ReviveEvent : GameEvent
    {
        /// <summary>Lý do thua chính (popup hiện theo lý do này).</summary>
        public LoseReason Reason { get; }
        /// <summary>Ô có lá bị bỏ (cùng thứ tự với <see cref="RemovedCards"/>); rỗng nếu bàn không đầy.</summary>
        public IReadOnlyList<CellPos> RemovedCells { get; }
        public IReadOnlyList<Card> RemovedCards { get; }
        /// <summary>Số lá đơn thêm vào deck (0 nếu không hết bài).</summary>
        public int AddedCards { get; }
        /// <summary>Lá ② bị bỏ khi khối đôi thành lá ①; null nếu không tách khối đôi.</summary>
        public Card DroppedCard { get; }
        public bool SplitPair => DroppedCard != null;
        /// <summary>Piece trên tay + UP NEXT sau khi hồi sinh.</summary>
        public Piece CurrentPiece { get; }
        public Piece NextPiece { get; }
        /// <summary>Bước E5: ô bom được gỡ (bom thành lá thường).</summary>
        public IReadOnlyList<CellPos> DefusedBombs { get; }
        /// <summary>Bước E5: mục tiêu đổi do gỡ bom (Gỡ Bom vẫn tính).</summary>
        public IReadOnlyList<GoalProgressEvent> GoalChanges { get; }
        /// <summary>Bước E5: gỡ bom xong đủ mục tiêu → thắng ngay.</summary>
        public bool Won { get; }

        public ReviveEvent(LoseReason reason, IReadOnlyList<CellPos> removedCells, IReadOnlyList<Card> removedCards,
            int addedCards, Card droppedCard, Piece currentPiece, Piece nextPiece,
            IReadOnlyList<CellPos> defusedBombs = null, IReadOnlyList<GoalProgressEvent> goalChanges = null, bool won = false)
        {
            DefusedBombs = defusedBombs ?? System.Array.Empty<CellPos>();
            GoalChanges = goalChanges ?? System.Array.Empty<GoalProgressEvent>();
            Won = won;
            Reason = reason;
            RemovedCells = removedCells;
            RemovedCards = removedCards;
            AddedCards = addedCards;
            DroppedCard = droppedCard;
            CurrentPiece = currentPiece;
            NextPiece = nextPiece;
        }

        public override string ToString() =>
            $"Revive {Reason} removed={RemovedCells.Count} added={AddedCards} split={SplitPair} current={CurrentPiece?.ToString() ?? "-"}";
    }

    /// <summary>Bước D1: đã dùng 1 booster (spec 9) — không phải 1 lượt. Lá / Piece trong event là bản sao.</summary>
    public abstract class BoosterUsedEvent : GameEvent
    {
        public abstract BoosterType Booster { get; }
    }

    /// <summary>
    /// Hoàn tác: ván quay về ngay trước lần đặt lá gần nhất (bàn, điểm, mục tiêu, lượt, lá trên tay, vị trí rút).
    /// View dựng lại bàn / HUD từ GameSession.
    /// </summary>
    public sealed class UndoEvent : BoosterUsedEvent
    {
        public override BoosterType Booster => BoosterType.Undo;
        /// <summary>Lượt trước / sau khi hoàn tác.</summary>
        public int TurnBefore { get; }
        public int TurnAfter { get; }
        public int ScoreBefore { get; }
        public int ScoreAfter { get; }
        public Piece CurrentPiece { get; }
        public Piece NextPiece { get; }
        /// <summary>Số lần còn lùi được tiếp.</summary>
        public int StepsLeft { get; }
        /// <summary>Bước D3: ô lá ① (và lá ② của khối đôi) đã đặt ở lượt vừa lùi — lá bay ngược từ đây về tay.</summary>
        public IReadOnlyList<CellPos> PlacedCells { get; }

        public UndoEvent(int turnBefore, int turnAfter, int scoreBefore, int scoreAfter, Piece currentPiece, Piece nextPiece,
            int stepsLeft, IReadOnlyList<CellPos> placedCells = null)
        {
            PlacedCells = placedCells ?? System.Array.Empty<CellPos>();
            TurnBefore = turnBefore;
            TurnAfter = turnAfter;
            ScoreBefore = scoreBefore;
            ScoreAfter = scoreAfter;
            CurrentPiece = currentPiece;
            NextPiece = nextPiece;
            StepsLeft = stepsLeft;
        }

        public override string ToString() => $"Undo turn {TurnBefore}→{TurnAfter} score {ScoreBefore}→{ScoreAfter} left={StepsLeft}";
    }

    /// <summary>Đổi lá: Piece trên tay ↔ UP NEXT (đơn ↔ đôi được, giữ hướng xoay).</summary>
    public sealed class SwapEvent : BoosterUsedEvent
    {
        public override BoosterType Booster => BoosterType.Swap;
        /// <summary>Piece trên tay + UP NEXT SAU khi đổi.</summary>
        public Piece CurrentPiece { get; }
        public Piece NextPiece { get; }

        public SwapEvent(Piece currentPiece, Piece nextPiece)
        {
            CurrentPiece = currentPiece;
            NextPiece = nextPiece;
        }

        public override string ToString() => $"Swap current={CurrentPiece} next={NextPiece}";
    }

    /// <summary>Búa: xóa 1 lá trên bàn — không điểm, không tính mục tiêu (blocker: bước E).</summary>
    public sealed class HammerEvent : BoosterUsedEvent
    {
        public override BoosterType Booster => BoosterType.Hammer;
        public CellPos Cell { get; }
        /// <summary>Lá bị đập (null nếu đập đá).</summary>
        public Card Card { get; }
        /// <summary>Bước E1: HP của viên đá bị phá (0 = đập lá).</summary>
        public int StoneHp { get; }
        /// <summary>Bước E1: mục tiêu đổi tiến độ (Búa phá đá tính mục tiêu, không cộng điểm — bạn chốt 01/12).</summary>
        public IReadOnlyList<GoalProgressEvent> GoalChanges { get; }
        /// <summary>Búa hoàn thành mục tiêu cuối → thắng ngay.</summary>
        public bool Won { get; }
        /// <summary>Bước E2: Búa lật Lá úp (lá giữ nguyên trên bàn).</summary>
        public bool Flipped { get; }
        /// <summary>Bước E3: Búa phá hết băng (lá giữ nguyên trên bàn).</summary>
        public bool Thawed { get; }
        /// <summary>
        /// Bước E2: chuỗi event sau cú đập khi lật Lá úp — <see cref="CardFlippedEvent"/>, merge nối tiếp (nếu lá vừa lật
        /// tạo nhóm ≥ 3: tính điểm như thường), tiến độ mục tiêu, <see cref="LevelWonEvent"/>. View phát như 1 lượt.
        /// </summary>
        public IReadOnlyList<GameEvent> FollowUp { get; }

        public HammerEvent(CellPos cell, Card card, int stoneHp = 0, IReadOnlyList<GoalProgressEvent> goalChanges = null, bool won = false,
            bool flipped = false, IReadOnlyList<GameEvent> followUp = null, bool thawed = false)
        {
            Cell = cell;
            Card = card;
            StoneHp = stoneHp;
            GoalChanges = goalChanges ?? System.Array.Empty<GoalProgressEvent>();
            Won = won;
            Flipped = flipped;
            Thawed = thawed;
            FollowUp = followUp ?? System.Array.Empty<GameEvent>();
        }

        public override string ToString() =>
            StoneHp > 0 ? $"Hammer stone(HP {StoneHp}) @ {Cell}{(Won ? " → THẮNG" : "")}"
            : Thawed ? $"Hammer phá băng @ {Cell} (+{FollowUp.Count} event){(Won ? " → THẮNG" : "")}"
            : Flipped ? $"Hammer lật lá @ {Cell} (+{FollowUp.Count} event){(Won ? " → THẮNG" : "")}"
            : $"Hammer {Card} @ {Cell}";
    }

    /// <summary>Joker: lá đơn trên tay thành Joker (khớp mọi rank, chất trung tính).</summary>
    public sealed class JokerEvent : BoosterUsedEvent
    {
        public override BoosterType Booster => BoosterType.Joker;
        /// <summary>Lá trên tay trước khi thành Joker.</summary>
        public Card Replaced { get; }
        public Piece CurrentPiece { get; }

        public JokerEvent(Card replaced, Piece currentPiece)
        {
            Replaced = replaced;
            CurrentPiece = currentPiece;
        }

        public override string ToString() => $"Joker {Replaced}→{CurrentPiece}";
    }
}

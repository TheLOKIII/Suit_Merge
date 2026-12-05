using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Rules;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước D1 — luật 4 booster (spec 9): Hoàn tác (lùi liên tiếp, hồi sinh xóa lịch sử), Đổi lá, Búa, Joker
    /// (spec 3.2 / 3.3). Booster không phải 1 lượt; chỉ dùng khi ván đang chơi.
    /// </summary>
    public class BoosterTests
    {
        private static readonly Suit[] All = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };

        /// <summary>Nguồn Piece cho trước, chụp / khôi phục được (để có lịch sử Hoàn tác).</summary>
        private sealed class ListPieceSource : IRestorablePieceSource
        {
            private readonly List<Piece> _pieces;
            private int _index;
            public ListPieceSource(params Piece[] pieces) => _pieces = new List<Piece>(pieces);
            public Piece Draw(Board board) => _index < _pieces.Count ? _pieces[_index++].Clone() : null;
            public object CaptureState() => _index;
            public void RestoreState(object state) => _index = (int)state;
        }

        private static Piece Single(string card) => Piece.Single(Card.Parse(card));
        private static Piece Pair(string a, string b) => Piece.Pair(Card.Parse(a), Card.Parse(b));

        private static GameSession Cards(string board, Suit[] suits, params string[] cards)
        {
            var s = new GameSession();
            s.Start(Board.FromText(board), new ScriptedCardSource(cards), GameMode.Level, suits);
            return s;
        }

        private static GameSession Pieces(string board, Suit[] suits, params Piece[] pieces)
        {
            var s = new GameSession();
            s.Start(Board.FromText(board), new ListPieceSource(pieces), GameMode.Level, suits);
            return s;
        }

        private static LevelData Load(string json)
        {
            LevelLoadResult r = LevelLoader.Load(json.Replace('\'', '"'));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static string At(GameSession s, int r, int c) => s.Board.GetCard(new CellPos(r, c))?.ToString() ?? ".";

        /// <summary>Toàn bộ trạng thái nhìn thấy được của ván (so sánh trước / sau Hoàn tác).</summary>
        private static string Sig(GameSession s) =>
            $"{s.Board.ToText()}|score={s.Score}|turn={s.Turn}|cur={s.CurrentPiece}|next={s.NextPiece}|" +
            $"left={s.CardsLeftInDeck}|status={s.Status}|goals={string.Join(",", s.Goals.Select(g => g.Current))}";

        // ================================================================== Hoàn tác

        [Test]
        public void Undo_RestoresStateBeforeLastTurn_AndRedrawsSameCards()
        {
            GameSession s = Cards("5H 5D . \n . . .", null, "5S", "2C", "3D", "4H");
            string start = Sig(s);
            Assert.AreEqual(BoosterDenyReason.NothingToUndo, s.CanUse(BoosterType.Undo));

            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual("6S", At(s, 0, 2));
            string afterTurn = Sig(s);
            Assert.AreEqual(1, s.UndoSteps);

            UndoEvent e = s.UseUndo();
            Assert.IsNotNull(e);
            Assert.AreEqual(start, Sig(s), "Bàn, điểm, lượt, lá trên tay giống hệt lúc trước lượt");
            Assert.AreEqual(1, e.TurnBefore);
            Assert.AreEqual(0, e.TurnAfter);
            Assert.AreEqual("5S", e.CurrentPiece.ToString());
            Assert.AreEqual(0, e.StepsLeft);

            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(afterTurn, Sig(s), "Đặt lại → rút lại đúng lá cũ");
        }

        [Test]
        public void Undo_StepsBackRepeatedly_ThenNothingLeft()
        {
            GameSession s = Cards(". . .\n. . .", null, "2H", "3D", "4C", "5S", "6H");
            string s0 = Sig(s);
            s.PlaceCard(new CellPos(0, 0));
            string s1 = Sig(s);
            s.PlaceCard(new CellPos(1, 1));
            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(3, s.UndoSteps);

            s.UseUndo();
            s.UseUndo();
            Assert.AreEqual(s1, Sig(s));
            s.UseUndo();
            Assert.AreEqual(s0, Sig(s));
            Assert.IsNull(s.UseUndo(), "Hết lịch sử → không làm gì");
            Assert.AreEqual(BoosterDenyReason.NothingToUndo, s.CanUse(BoosterType.Undo));
        }

        [Test]
        public void Undo_AfterChainClubSpawnAndSpadeClear_IdenticalState()
        {
            // Spec 13.3: khối đôi [4♣ 6♠] — ① ghép 4♣ (♣ sinh lá), ② ghép 6♠ (♠ dọn 3×3), chainStep 2
            GameSession s = Pieces(
                "4C 4C . . 6S\n" +
                ".  .  . . 6S\n" +
                ".  .  . . . ", All, Pair("4C", "6S"), Single("2H"), Single("3D"));
            string before = Sig(s);

            TurnResult r = s.PlacePiece(new CellPos(0, 2));
            Assert.IsTrue(r.Accepted);
            Assert.IsTrue(r.Events.OfType<ClubSpawnEvent>().Any(), "♣ sinh lá");
            Assert.IsTrue(r.Events.OfType<SpadeClearEvent>().Any(), "♠ dọn 3×3");
            Assert.IsTrue(r.Events.OfType<ChainStepEvent>().Any(), "chuỗi");
            Assert.AreNotEqual(before, Sig(s));

            s.UseUndo();
            Assert.AreEqual(before, Sig(s));
        }

        [Test]
        public void Undo_LevelDeck_RestoresDeckCountAndRandomDraws()
        {
            LevelData level = Load("{'id':31,'goals':[{'type':'SCORE','score':999999}],'board':[['.','.','.'],['.','.','.'],['.','.','.']]," +
                                   "'deck':{'size':8,'script':['2H'],'random':{'rankRange':['2','5'],'seed':77}}}");
            var s = new GameSession();
            s.StartLevel(level);
            s.PlacePiece(new CellPos(0, 0));
            string before = Sig(s);
            s.PlacePiece(new CellPos(2, 2));
            string after = Sig(s);

            s.UseUndo();
            Assert.AreEqual(before, Sig(s), "Số lá BỘ BÀI + lá trên tay trở lại");
            s.PlacePiece(new CellPos(2, 2));
            Assert.AreEqual(after, Sig(s), "Phần random rút lại đúng lá");
        }

        [Test]
        public void Undo_Endless_RedrawsSameCards()
        {
            var s = new GameSession();
            s.StartEndless(4242);
            s.PlacePiece(new CellPos(0, 0));
            s.PlacePiece(new CellPos(4, 4));
            string after = Sig(s);

            s.UseUndo();
            s.PlacePiece(new CellPos(4, 4));
            Assert.AreEqual(after, Sig(s));
        }

        [Test]
        public void Undo_EndlessWithPairs_RestoresPairRandom()
        {
            var config = new GameConfig { endlessPairRatio = 0.5f };
            var s = new GameSession(config);
            s.StartEndless(99);
            var after = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                Assert.IsTrue(s.PlacePiece(new CellPos(i, 0)).Accepted);
                after.Add(Sig(s));
            }
            s.UseUndo();
            s.UseUndo();
            s.PlacePiece(new CellPos(2, 0));
            s.PlacePiece(new CellPos(3, 0));
            Assert.AreEqual(after[3], Sig(s), "Dãy \"ra khối đôi?\" cũng được khôi phục");
        }

        [Test]
        public void Undo_SourceNotRestorable_NoHistory()
        {
            var s = new GameSession();
            s.Start(Board.FromText(". . ."), new FixedCardSource(Card.Parse("2H")), GameMode.Level);
            s.PlaceCard(new CellPos(0, 0));
            Assert.AreEqual(0, s.UndoSteps, "Sandbox: nguồn lá cố định không chụp được → không ghi lịch sử");
        }

        [Test]
        public void Undo_RejectedPlacement_NotRecorded()
        {
            GameSession s = Cards("5H . .", null, "2C", "3D");
            Assert.IsFalse(s.PlaceCard(new CellPos(0, 0)).Accepted);
            Assert.AreEqual(0, s.UndoSteps);
        }

        [Test]
        public void Undo_ReviveClearsHistory_AndLostDeniesBoosters()
        {
            LevelData level = Load("{'id':30,'goals':[{'type':'SCORE','score':999999}],'board':[['.','.','.'],['.','.','.']]," +
                                   "'deck':{'size':2,'script':['2H','7S'],'random':{'rankRange':['2','5'],'seed':5}}}");
            var s = new GameSession();
            s.StartLevel(level);
            s.PlacePiece(new CellPos(0, 0));
            s.PlacePiece(new CellPos(1, 2));
            Assert.AreEqual(GameStatus.Lost, s.Status);
            Assert.AreEqual(2, s.UndoSteps);
            foreach (BoosterType t in new[] { BoosterType.Undo, BoosterType.Swap, BoosterType.Hammer, BoosterType.Joker })
                Assert.AreEqual(BoosterDenyReason.NotPlaying, s.CanUse(t), $"{t}: lúc thua chỉ có popup Hồi sinh");
            Assert.IsNull(s.UseUndo());

            Assert.IsNotNull(s.Revive());
            Assert.AreEqual(0, s.UndoSteps, "Hồi sinh xóa lịch sử");
            Assert.AreEqual(BoosterDenyReason.NothingToUndo, s.CanUse(BoosterType.Undo));
            s.PlacePiece(new CellPos(0, 1));
            Assert.AreEqual(1, s.UndoSteps);
            s.UseUndo();
            Assert.AreEqual(1, s.RevivesUsed, "Không lùi qua mốc hồi sinh → lượt hồi sinh vẫn đã dùng");
        }

        [Test]
        public void Undo_WonLevel_Denied()
        {
            LevelData level = Load("{'id':32,'goals':[{'type':'SCORE','score':1}],'board':[['5H','5D','.']]," +
                                   "'deck':{'size':3,'script':['5S','2C','3D']}}");
            var s = new GameSession();
            s.StartLevel(level);
            s.PlacePiece(new CellPos(0, 2));
            Assert.AreEqual(GameStatus.Won, s.Status);
            Assert.AreEqual(BoosterDenyReason.NotPlaying, s.CanUse(BoosterType.Undo));
        }

        [Test]
        public void Undo_AfterJokerPlaced_JokerBackOnHand()
        {
            GameSession s = Cards(". . .\n. . .", null, "2H", "3D", "4C");
            s.UseJoker();
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual("JK", At(s, 1, 1));
            s.UseUndo();
            Assert.IsTrue(s.CurrentCard.IsJoker, "Ảnh chụp lấy SAU booster của lượt → không mất Joker đã dùng");
            Assert.AreEqual(".", At(s, 1, 1));
        }

        [Test]
        public void Boosters_DoNotCountAsTurn()
        {
            GameSession s = Cards("5H 7S . .\n. . . .", null, "2C", "3D", "4H", "6S");
            s.PlaceCard(new CellPos(1, 0));
            Assert.AreEqual(1, s.Turn);
            int score = s.Score;
            s.UseSwap();
            s.UseHammer(new CellPos(0, 1));
            s.UseJoker();
            Assert.AreEqual(1, s.Turn);
            Assert.AreEqual(score, s.Score);
            Assert.AreEqual(1, s.UndoSteps, "Booster không ghi thêm lịch sử");
        }

        [Test]
        public void Undo_ReportsPlacedCells_SingleAndPair()
        {
            GameSession s = Pieces(". . .\n. . .", null, Single("2H"), Pair("3C", "4D"), Single("5S"));
            s.PlacePiece(new CellPos(1, 2));
            s.RotateCurrentPiece(); // khối đôi dọc
            s.PlacePiece(new CellPos(0, 0));
            UndoEvent pair = s.UseUndo();
            CollectionAssert.AreEqual(new[] { new CellPos(0, 0), new CellPos(1, 0) }, pair.PlacedCells, "Bước D3: ô lá ① + lá ② về tay");
            UndoEvent single = s.UseUndo();
            CollectionAssert.AreEqual(new[] { new CellPos(1, 2) }, single.PlacedCells);
        }

        // ================================================================== Đổi lá

        [Test]
        public void Swap_SingleAndPair_PairBackUpright()
        {
            GameSession s = Pieces(". . .\n. . .", null, Single("2H"), Pair("3C", "4D"), Single("5S"));
            SwapEvent e = s.UseSwap();
            Assert.IsNotNull(e);
            Assert.IsTrue(s.CurrentPiece.IsPair);
            Assert.AreEqual("2H", s.NextPiece.ToString());
            Assert.AreEqual("[3C 4D]", e.CurrentPiece.ToString());

            s.RotateCurrentPiece();
            s.UseSwap();
            Assert.AreEqual("2H", s.CurrentPiece.ToString());
            Assert.AreEqual(PieceOrientation.H_AB, s.NextPiece.Orientation, "Docs 114 (bạn chốt): khối đã xoay dọc về KẾ TIẾP nằm ngang gốc");

            s.PlacePiece(new CellPos(0, 0));
            Assert.AreEqual("[3C 4D]", s.CurrentPiece.ToString(), "Khối đôi lên tay sau lượt (ngang), rồi mới rút lá mới");
            Assert.AreEqual("5S", s.NextPiece.ToString());
        }

        [Test]
        public void Swap_RotatedPair_ToNextUpright_SwapBackStaysUpright_UndoOk()
        {
            GameSession s = Pieces(". . .\n. . .", null, Pair("3C", "4D"), Single("2H"), Single("5S"));
            s.RotateCurrentPiece();
            s.RotateCurrentPiece(); // [4D 3C] ngang đảo
            s.RotateCurrentPiece(); // [4D/3C] dọc đảo
            Assert.AreEqual(PieceOrientation.V_BA, s.CurrentPiece.Orientation);
            SwapEvent e = s.UseSwap();
            Assert.AreEqual("[3C 4D]", e.NextPiece.ToString(), "về ngang gốc: lá ① trái, lá ② phải như lúc chia");
            Assert.AreEqual("[3C 4D]", s.NextPiece.ToString());

            s.UseSwap();
            Assert.AreEqual(PieceOrientation.H_AB, s.CurrentPiece.Orientation, "Đổi lại lên tay vẫn ngang");
            Assert.AreEqual("2H", s.NextPiece.ToString());

            s.PlacePiece(new CellPos(0, 0));
            Assert.AreEqual("3C", At(s, 0, 0), "đặt ngang: lá ① bên trái");
            Assert.AreEqual("4D", At(s, 0, 1), "đặt ngang: lá ② bên phải");
            s.UseUndo();
            Assert.AreEqual(".", At(s, 0, 0));
            Assert.AreEqual(PieceOrientation.H_AB, s.CurrentPiece.Orientation, "Hoàn tác trả khối ngang về tay");
        }

        [Test]
        public void Swap_Denied_NoNextPiece()
        {
            GameSession s = Cards(". . .", null, "2H");
            Assert.AreEqual(BoosterDenyReason.NoNextPiece, s.CanUse(BoosterType.Swap));
            Assert.IsNull(s.UseSwap());
        }

        [Test]
        public void Swap_Denied_TutorialPiece()
        {
            // Docs 108: UP NEXT là lá hướng dẫn → Đổi ĐƯỢC (L12 dạy Đổi), lá gợi ý lên tay giữ ô gợi ý
            GameSession next = Pieces(". . .", null, Single("2H"), Piece.Single(Card.Parse("3D"), new CellPos(0, 1)));
            Assert.AreEqual(BoosterDenyReason.None, next.CanUse(BoosterType.Swap), "UP NEXT là lá hướng dẫn → vẫn Đổi được (Docs 108)");
            Assert.IsNotNull(next.UseSwap());
            Assert.IsTrue(next.CurrentPiece.HasHint, "lá gợi ý lên tay vẫn mang ô gợi ý");

            GameSession current = Pieces(". . .", null, Piece.Single(Card.Parse("3D"), new CellPos(0, 1)), Single("2H"));
            Assert.AreEqual(BoosterDenyReason.TutorialPiece, current.CanUse(BoosterType.Swap), "Lá trên tay là lá hướng dẫn");
        }

        [Test]
        public void Swap_Denied_WhenPairWouldHaveNoSpace_HammerFreesIt()
        {
            GameSession s = Pieces("2H . 3S\n4D 5C .", null, Single("9H"), Pair("6C", "7D"));
            Assert.AreEqual(BoosterDenyReason.PairNoSpace, s.CanUse(BoosterType.Swap), "Đổi xong là thua ngay → không cho");

            s.UseHammer(new CellPos(0, 2));
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Swap), "Búa mở ra 2 ô kề nhau");
            s.UseSwap();
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        // ================================================================== Búa

        [Test]
        public void Hammer_RemovesCard_NoScoreNoGoal()
        {
            LevelData level = Load("{'id':33,'goals':[{'type':'CREATE_RANK','rank':'8','count':1}],'board':[['5H','7S','.']]," +
                                   "'deck':{'size':2,'script':['2C','3D']}}");
            var s = new GameSession();
            s.StartLevel(level);
            HammerEvent e = s.UseHammer(new CellPos(0, 1));
            Assert.IsNotNull(e);
            Assert.AreEqual("7S", e.Card.ToString());
            Assert.AreEqual(".", At(s, 0, 1));
            Assert.AreEqual(0, s.Score);
            Assert.AreEqual(0, s.Goals[0].Current);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void Hammer_Denied_EmptyLockedOutsideBomb()
        {
            GameSession s = Cards("5H . #", null, "2C");
            Assert.AreEqual(BoosterDenyReason.EmptyCell, s.CanUse(BoosterType.Hammer, new CellPos(0, 1)));
            Assert.AreEqual(BoosterDenyReason.InvalidCell, s.CanUse(BoosterType.Hammer, new CellPos(0, 2)));
            Assert.AreEqual(BoosterDenyReason.InvalidCell, s.CanUse(BoosterType.Hammer, new CellPos(3, 3)));
            Assert.IsNull(s.UseHammer(new CellPos(0, 1)));

            s.SetCell(new CellPos(0, 0), new Card(Rank.Five, Suit.Heart) { BombCountdown = 3 });
            Assert.AreEqual(BoosterDenyReason.Bomb, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)), "Không dùng lên Bom");
            Assert.AreEqual(BoosterDenyReason.NoCardOnBoard, s.CanUse(BoosterType.Hammer), "Không còn lá nào đập được");
        }

        [Test]
        public void Hammer_CanHitJokerOnBoard()
        {
            GameSession s = Cards(". . .", null, "2C", "3D");
            s.UseJoker();
            s.PlaceCard(new CellPos(0, 0));
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer));
            Assert.AreEqual("JK", s.UseHammer(new CellPos(0, 0)).Card.ToString());
        }

        // ================================================================== Joker

        [Test]
        public void Joker_Denied_PairAlreadyJokerTutorial()
        {
            Assert.AreEqual(BoosterDenyReason.PairPiece,
                Pieces(". . .", null, Pair("2H", "3D")).CanUse(BoosterType.Joker), "Khối đôi → nút mờ (spec 9)");
            Assert.AreEqual(BoosterDenyReason.TutorialPiece,
                Pieces(". . .", null, Piece.Single(Card.Parse("2H"), new CellPos(0, 0))).CanUse(BoosterType.Joker));

            GameSession s = Cards(". . .", null, "2H");
            JokerEvent e = s.UseJoker();
            Assert.AreEqual("2H", e.Replaced.ToString());
            Assert.AreEqual("JK", s.CurrentPiece.ToString());
            Assert.AreEqual(BoosterDenyReason.AlreadyJoker, s.CanUse(BoosterType.Joker));
        }

        [Test]
        public void Joker_Anchor_ChoosesLargestGroup()
        {
            GameSession s = Cards(
                "5H 5D . 7S\n" +
                ".  .  . 7C\n" +
                ".  .  . 7D", null, "2C", "3H");
            s.UseJoker();
            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual("8S", At(s, 0, 2), "Nhóm 7 (4 lá) lớn hơn nhóm 5 (3 lá); chất = lá không-Joker đầu tiên row-major");
            Assert.AreEqual("5H", At(s, 0, 0));
            Assert.AreEqual(".", At(s, 1, 3));
        }

        [Test]
        public void Joker_Anchor_TieChoosesHigherRank()
        {
            GameSession s = Cards("5H 5D . 7S 7C", null, "2C", "3H");
            s.UseJoker();
            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual("8S", At(s, 0, 2), "Bằng nhau (3 lá) → rank cao hơn (spec 3.2)");
            Assert.AreEqual("5H", At(s, 0, 0));
            Assert.AreEqual("5D", At(s, 0, 1));
        }

        [Test]
        public void Joker_NoGroup_StaysOnBoard_ThenMatchesAnyRank()
        {
            GameSession s = Cards("4D . .", null, "2C", "4S", "9H");
            s.UseJoker();
            s.PlaceCard(new CellPos(0, 1));
            Assert.AreEqual("JK", At(s, 0, 1), "Nhóm 2 lá → Joker nằm lại trên bàn");

            s.PlaceCard(new CellPos(0, 2)); // lá 4♠
            Assert.AreEqual(".", At(s, 0, 0));
            Assert.AreEqual(".", At(s, 0, 1));
            Assert.AreEqual("5S", At(s, 0, 2), "4♠ neo + Joker (khớp mọi rank) + 4♦ → 5♠");
        }

        [Test]
        public void Joker_SameSuitGroup_TriggersHeart_NCountsJoker()
        {
            GameSession s = Cards("5H 5H .", All, "2C", "3D");
            s.UseJoker();
            TurnResult r = s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual("8H", At(s, 0, 2), "♥: 5 + N(3, gồm Joker) = 8; chất kết quả = chất chung ♥");
            Assert.AreEqual(1, r.SuitActivations(Suit.Heart));
        }

        [Test]
        public void Joker_OnBoardInSameSuitGroup_KeepsSuitEffect()
        {
            GameSession s = Cards("6D . .", All, "2C", "6D", "3H");
            s.UseJoker();
            s.PlaceCard(new CellPos(0, 1));
            TurnResult r = s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual("7D", At(s, 0, 2));
            Assert.AreEqual(1, r.SuitActivations(Suit.Diamond), "Joker trung tính không phá đồng chất ♦");
        }

        [Test]
        public void Joker_KingGroup_MakesAce()
        {
            GameSession s = Cards("KH KD .", null, "2C", "3D");
            s.UseJoker();
            TurnResult r = s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(1, r.AcesCreated);
            Assert.AreEqual(".", At(s, 0, 2));
        }

        [Test]
        public void Joker_Preview_MatchesPlacement()
        {
            GameSession s = Cards("5H 5D . 7S 7C", null, "2C", "3H");
            s.UseJoker();
            string board = s.Board.ToText();
            PlacementPreview p = s.PreviewPlacement(new CellPos(0, 2));
            Assert.IsTrue(p.Valid);
            CollectionAssert.AreEquivalent(new[] { new CellPos(0, 3), new CellPos(0, 4) }, p.FirstGroupCells);
            Assert.AreEqual(board, s.Board.ToText(), "Xem trước không đổi bàn");
            TurnResult r = s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(p.ScoreGain, r.ScoreGained);
        }

        [Test]
        public void Joker_NoRealNeighbour_NoGroupEvenWithOtherJokers()
        {
            var board = Board.FromText(". . .");
            board[new CellPos(0, 0)].Card = Card.CreateJoker();
            board[new CellPos(0, 1)].Card = Card.CreateJoker();
            board[new CellPos(0, 2)].Card = Card.CreateJoker();
            Assert.IsEmpty(GroupFinder.FindGroup(board, new CellPos(0, 1)), "Nhóm toàn Joker không ghép");
        }

        [Test]
        public void Joker_ScoresZeroWhenSpadeClears()
        {
            Assert.AreEqual(0, SuitEffects.SpadeClearScore(Card.CreateJoker(), 10));
        }
    }
}

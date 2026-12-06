using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 108 (05/12): kịch bản hướng dẫn mới — chơi đúng theo bàn tay thì ra đúng kết quả cần dạy.
    /// L12 Đổi → 6♥ lên tay (lá thiếu giữa 2 lá 6♥) → 6♥ ×3 nhảy 9♥ → ghép 9♣ 9♠ ra 10 · L13 xoay khối đôi rồi đặt → lá mới ở ô ① rồi chain · L26 3 băng tan ·
    /// L31 kích ô ấn Rô · L41 gỡ bom.
    /// </summary>
    public class IntroScriptDocs108Tests
    {
        private static string _root;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        private static GameSession Start(int id)
        {
            string path = Root + $"Assets/_Game/Data/Levels/level_{id:000}.json";
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), $"level_{id:000}");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            var s = new GameSession();
            s.StartLevel(r.Level);
            return s;
        }

        private static TurnResult PlaceHint(GameSession s)
        {
            Piece p = s.CurrentPiece;
            Assert.IsTrue(p.HasHint, "lá trên tay phải có ô gợi ý");
            TurnResult res = s.PlacePiece(p.Hint[0], p.Hint.Count > 1 ? p.Hint[1] : (CellPos?)null);
            Assert.IsTrue(res.Accepted, "đặt theo gợi ý bị từ chối: " + res.RejectReason);
            return res;
        }

        [Test]
        public void L12_SwapBringsNeededSix_ThenFunnelsToTen()
        {
            GameSession s = Start(12);
            Assert.IsFalse(s.CurrentPiece.HasHint, "lá trên tay (5♦) không phải lá cần");
            Assert.AreEqual("5D", s.CurrentCard.ToString());
            Assert.IsTrue(s.NextPiece.HasHint, "KẾ TIẾP là 6♥ có ô gợi ý");
            Assert.AreEqual("6H", s.NextCard.ToString());
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Swap), "Đổi được khi KẾ TIẾP là lá hướng dẫn");

            Assert.IsNotNull(s.UseSwap());
            Assert.AreEqual("6H", s.CurrentCard.ToString());
            CollectionAssert.AreEqual(new[] { new CellPos(2, 2) }, s.CurrentPiece.Hint.ToArray());
            Assert.AreEqual(BoosterDenyReason.TutorialPiece, s.CanUse(BoosterType.Swap), "lá gợi ý đã lên tay → không đổi đi nữa");

            TurnResult r = PlaceHint(s);
            Assert.GreaterOrEqual(r.Events.OfType<MergeStartedEvent>().Count(), 2, "6♥ ×3 → 9♥, ghép tiếp 9♣ 9♠");
            Assert.AreEqual(Rank.Ten, s.Board.GetCard(new CellPos(2, 2))?.Rank, "ra lá 10 ở ô vừa đặt");
            Assert.AreEqual(1, s.Goals[0].Current, "mục tiêu Tạo 10: 1/2");
        }

        [Test]
        public void L13_RotateThenPlace_NewCardAtFirstCell_ThenChains()
        {
            GameSession s = Start(13);
            Piece p = s.CurrentPiece;
            Assert.IsTrue(p.IsPair && p.HasHint);
            Assert.IsTrue(p.IsVertical, "khối tới dọc");
            Assert.AreNotEqual(p.HintOrientation, p.Orientation, "ô gợi ý viết cho hướng ngang → phải xoay");
            Assert.IsFalse(s.PlacePiece(p.Hint[0], p.Hint[1]).Accepted, "chưa xoay thì không thả được");

            Assert.IsNotNull(s.RotateCurrentPiece());
            Assert.AreEqual(s.CurrentPiece.HintOrientation, s.CurrentPiece.Orientation, "chạm 1 lần là đúng hướng");
            Assert.AreEqual("5H", s.CurrentPiece.First.ToString(), "lá ① 5♥ bên trái");

            TurnResult r = PlaceHint(s);
            Assert.GreaterOrEqual(r.Events.OfType<MergeStartedEvent>().Count(), 2, "5 ghép ra 6, rồi 6 chain với 6♠ 6♣");
            Card made = s.Board.GetCard(new CellPos(2, 2));
            Assert.IsNotNull(made, "lá mới nằm ở ô lá ① (2,2)");
            Assert.AreEqual(Rank.Seven, made.Rank, "chain ra 7 ngay ô ①");
            Assert.IsNull(s.Board.GetCard(new CellPos(2, 3)), "lá ② bị gom vào chain");
            Assert.IsNull(s.Board.GetCard(new CellPos(2, 4)));
        }

        [Test]
        public void L26_HintCard_ThawsThreeIce()
        {
            GameSession s = Start(26);
            TurnResult r = PlaceHint(s);
            Assert.AreEqual(3, r.Events.OfType<IceThawedEvent>().Count(), "ghép ra 8 ngay cạnh 3 lá băng → cả 3 tan");
            Assert.AreEqual(3, s.Goals[0].Current, "mục tiêu Phá băng 3/5");
        }

        [Test]
        public void L31_HintCard_TriggersDiamondSigil()
        {
            GameSession s = Start(31);
            Assert.AreEqual(Suit.Diamond, s.Board[new CellPos(1, 3)].Sigil);
            TurnResult r = PlaceHint(s);
            Assert.IsTrue(r.Events.OfType<MergeStartedEvent>().Any());
            Assert.IsTrue(r.Events.OfType<DiamondBonusEvent>().Any(), "nhóm khác chất neo trên ấn Rô → hiệu ứng Rô");
            Assert.AreEqual(1, s.Goals[0].Current, "mục tiêu Kích ô ấn 1/3");
        }

        [Test]
        public void L41_HintCard_DefusesBomb()
        {
            GameSession s = Start(41);
            Assert.IsTrue(s.Board.GetCard(new CellPos(2, 1)).BombCountdown.HasValue, "6♥ mang bom");
            TurnResult r = PlaceHint(s);
            Assert.AreEqual(1, r.Events.OfType<BombDefusedEvent>().Count(), "ghép chính lá bom → gỡ");
            Assert.AreEqual(1, s.Goals[0].Current, "mục tiêu Gỡ bom 1/2");
        }

        /// <summary>Tay V4 (ảnh Codex chỉ ngang, xoay lên nghiêng 20°): sprite NGUYÊN ẢNH (V3 bị cắt sprite con → pivot lệch), bộ dựng ưu tiên V4.</summary>
        [Test]
        public void HandV4_SingleSprite_PreferredByBuilder()
        {
            string png = Root + "Assets/_Game/ArtV4/Images/Common/UI/CommonUIHandPointerV4.png";
            Assert.IsTrue(File.Exists(png));
            string meta = File.ReadAllText(png + ".meta");
            StringAssert.Contains("spriteMode: 1", meta, "sprite đơn = cả ảnh → pivot đầu ngón tính trên ảnh 520×600 đúng");
            IceGoalArtTests.Png p = IceGoalArtTests.Png.Load(png);
            Assert.AreEqual(520, p.Width);
            Assert.AreEqual(600, p.Height);
            Assert.Greater(p.Alpha(100, 40), 200, "ngay dưới điểm chạm (100, 31) là ngón trỏ");
            string c2 = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/VelvetC2Builder.cs");
            Assert.Less(c2.IndexOf("LoadAssetAtPath<Sprite>(HandV4Path)", StringComparison.Ordinal),
                c2.IndexOf("LoadAssetAtPath<Sprite>(HandV3Path)", StringComparison.Ordinal), "ưu tiên V4");
        }

        [Test]
        public void Loader_HintOrientation_Validation()
        {
            string l13 = File.ReadAllText(Root + "Assets/_Game/Data/Levels/level_013.json");
            StringAssert.Contains("\"hintOrientation\": \"H_AB\"", l13);
            Assert.IsFalse(LevelLoader.Load(l13.Replace("\"hintOrientation\": \"H_AB\"", "\"hintOrientation\": \"V_AB\""), "level_013").Ok,
                "ô gợi ý ngang mà ghi hướng dọc → lỗi");
            Assert.IsFalse(LevelLoader.Load(l13.Replace("\"hintOrientation\": \"H_AB\"", "\"hintOrientation\": \"XX\""), "level_013").Ok);
        }
    }
}

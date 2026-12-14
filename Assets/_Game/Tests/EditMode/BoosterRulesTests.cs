using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Session;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước D2 — luật thanh booster trong màn: mở theo màn (Level) / cả 4 (Vô tận) / không (chơi thử theme), bấm ô thì làm gì,
    /// trừ lượt, mua 1 lượt bằng coin (popup 26), còn thiếu bao nhiêu coin (popup 29).
    /// </summary>
    public class BoosterRulesTests
    {
        [Test]
        public void Unlock_LevelByLevelId_EndlessAll_TrialNone()
        {
            Assert.IsFalse(BoosterRules.IsUnlocked(BoosterType.Undo, BoosterContext.Level, 3));
            Assert.IsTrue(BoosterRules.IsUnlocked(BoosterType.Undo, BoosterContext.Level, 4));
            Assert.IsFalse(BoosterRules.IsUnlocked(BoosterType.Swap, BoosterContext.Level, 22));
            Assert.IsTrue(BoosterRules.IsUnlocked(BoosterType.Swap, BoosterContext.Level, 23));
            Assert.IsFalse(BoosterRules.IsUnlocked(BoosterType.Hammer, BoosterContext.Level, 13));
            Assert.IsFalse(BoosterRules.IsUnlocked(BoosterType.Joker, BoosterContext.Level, 27));
            Assert.IsTrue(BoosterRules.IsUnlocked(BoosterType.Joker, BoosterContext.Level, 28));
            foreach (BoosterType t in new[] { BoosterType.Undo, BoosterType.Swap, BoosterType.Hammer, BoosterType.Joker })
            {
                Assert.IsTrue(BoosterRules.IsUnlocked(t, BoosterContext.Endless, 0), $"{t}: Vô tận mở cả 4");
                Assert.IsFalse(BoosterRules.IsUnlocked(t, BoosterContext.Trial, 99), $"{t}: chơi thử theme không dùng booster");
            }
        }

        [Test]
        public void OnTap_Order_LockedThenDeniedThenUseThenBuy()
        {
            Assert.AreEqual(BoosterTapAction.Locked, BoosterRules.OnTap(false, BoosterDenyReason.None, 3));
            Assert.AreEqual(BoosterTapAction.Denied, BoosterRules.OnTap(true, BoosterDenyReason.PairPiece, 3));
            Assert.AreEqual(BoosterTapAction.Denied, BoosterRules.OnTap(true, BoosterDenyReason.NothingToUndo, 0),
                "Hết lượt mà luật đang chặn → giải thích trước, không mời mua");
            Assert.AreEqual(BoosterTapAction.Use, BoosterRules.OnTap(true, BoosterDenyReason.None, 1));
            Assert.AreEqual(BoosterTapAction.OfferBuy, BoosterRules.OnTap(true, BoosterDenyReason.None, 0));
        }

        [Test]
        public void TileState_LockedNormalDim()
        {
            Assert.AreEqual(BoosterTileState.Locked, BoosterRules.TileState(false, BoosterDenyReason.None));
            Assert.AreEqual(BoosterTileState.Normal, BoosterRules.TileState(true, BoosterDenyReason.None));
            Assert.AreEqual(BoosterTileState.Dim, BoosterRules.TileState(true, BoosterDenyReason.TutorialPiece));
        }

        [Test]
        public void Consume_OnlyWhenHaveOne()
        {
            var w = new Wallet();
            Assert.IsFalse(BoosterRules.TryConsume(w, BoosterType.Undo));
            w.SetBooster(BoosterType.Undo, 2);
            Assert.IsTrue(BoosterRules.TryConsume(w, BoosterType.Undo));
            Assert.AreEqual(1, w.Booster(BoosterType.Undo));
        }

        [Test]
        public void BuyOne_SpendsPriceAddsOne_OrChangesNothing()
        {
            var w = new Wallet { Coins = 100 };
            Assert.IsTrue(BoosterRules.TryBuyOne(w, BoosterType.Undo));
            Assert.AreEqual(40, w.Coins, "Hoàn tác 60 coin");
            Assert.AreEqual(1, w.Booster(BoosterType.Undo));

            Assert.IsFalse(BoosterRules.TryBuyOne(w, BoosterType.Swap), "Đổi lá 80 > 40");
            Assert.AreEqual(40, w.Coins);
            Assert.AreEqual(0, w.Booster(BoosterType.Swap));
        }

        [Test]
        public void Shortfall_AndPrices()
        {
            Assert.AreEqual(40, BoosterRules.Shortfall(80, BoosterType.Hammer), "Figma 29: Búa 120, có 80 → thiếu 40");
            Assert.AreEqual(0, BoosterRules.Shortfall(500, BoosterType.Joker));
            Assert.AreEqual(150, ShopCatalog.BoosterPrice(BoosterType.Joker), "Joker 150 (spec 9)");
        }

        [Test]
        public void Unlock_GiftAndOfferOnce()
        {
            Assert.AreEqual(3, BoosterRules.UnlockGift(BoosterType.Undo), "Spec: L4 tặng Hoàn tác ×3");
            Assert.AreEqual(1, BoosterRules.UnlockGift(BoosterType.Swap), "Figma 28: Đổi lá ×1");
            Assert.IsFalse(BoosterRules.ShouldOfferUnlock(BoosterType.Undo, 3, false));
            Assert.IsTrue(BoosterRules.ShouldOfferUnlock(BoosterType.Undo, 4, false));
            Assert.IsTrue(BoosterRules.ShouldOfferUnlock(BoosterType.Undo, 9, false), "Đã qua L4 trước bản này → vẫn nhận 1 lần");
            Assert.IsFalse(BoosterRules.ShouldOfferUnlock(BoosterType.Undo, 4, true), "Chỉ 1 lần");
            Assert.IsFalse(BoosterRules.ShouldOfferUnlock(BoosterType.Swap, 22, false));
            Assert.IsTrue(BoosterRules.ShouldOfferUnlock(BoosterType.Swap, 23, false));
        }
    }
}

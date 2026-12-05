using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Shop;

namespace SuitMerge.Core.Rules
{
    /// <summary>
    /// Bước Cheat (Docs 88): nút chọn nhanh "màn có cái mới" trong popup cheat — khoá chữ (strings.json) + level xuất hiện.
    /// Booster lấy từ <see cref="ShopCatalog.BoosterUnlockLevel"/>, vật cản từ <see cref="LevelBlockers.IntroLevel"/>
    /// (đổi level mở khoá ở đó thì danh sách tự theo).
    /// </summary>
    public static class CheatShortcuts
    {
        public readonly struct Entry
        {
            public readonly string Key;
            public readonly int Level;
            public Entry(string key, int level) { Key = key; Level = level; }
        }

        /// <summary>Level đầu có hiệu ứng chất (theo file level hiện tại: ♦ L3, ♣ L6, ♠ L8, ♥ L10 — Docs 116 đổi chỗ L10 ↔ L11).</summary>
        public const int Diamond = 3, Club = 6, Spade = 8, Heart = 10, Chest = 11, LastLevel = 50;

        public static IReadOnlyList<Entry> All()
        {
            var list = new List<Entry>
            {
                new Entry("unlock.D.name", Diamond),
                new Entry("booster.undo", ShopCatalog.BoosterUnlockLevel(BoosterType.Undo)),
                new Entry("unlock.C.name", Club),
                new Entry("unlock.S.name", Spade),
                new Entry("cheat.q.chest", Chest),
                new Entry("unlock.H.name", Heart),
                new Entry("booster.swap", ShopCatalog.BoosterUnlockLevel(BoosterType.Swap)),
                new Entry("unlock.pair.name", LevelLoader.PairUnlockLevel),
                new Entry("blocker.stone.name", LevelBlockers.IntroLevel(BlockerKind.Stone)),
                new Entry("booster.hammer", ShopCatalog.BoosterUnlockLevel(BoosterType.Hammer)),
                new Entry("blocker.facedown.name", LevelBlockers.IntroLevel(BlockerKind.FaceDown)),
                new Entry("booster.joker", ShopCatalog.BoosterUnlockLevel(BoosterType.Joker)),
                new Entry("blocker.ice.name", LevelBlockers.IntroLevel(BlockerKind.Ice)),
                new Entry("blocker.sigil.name", LevelBlockers.IntroLevel(BlockerKind.Sigil)),
                new Entry("blocker.bomb.name", LevelBlockers.IntroLevel(BlockerKind.Bomb)),
                new Entry("cheat.q.last", LastLevel)
            };
            list.Sort((a, b) => a.Level.CompareTo(b.Level));
            return list;
        }

        /// <summary>Đặt tiến trình tới <paramref name="level"/>: cái gì mở TRƯỚC level đó coi như đã xem, từ level đó trở đi chưa xem.</summary>
        public static bool SeenBefore(int introLevel, int targetLevel) => introLevel < targetLevel;
    }
}

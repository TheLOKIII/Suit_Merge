namespace SuitMerge.Core.Model
{
    /// <summary>
    /// Một ô bàn chơi (spec 2.4). Bước E1: Đá (spec 8.1) chiếm ô, không có lá.
    /// </summary>
    public sealed class Cell
    {
        /// <summary>false = ô ngoài bàn / ô khóa (token "#").</summary>
        public bool Exists { get; set; } = true;
        public Card Card { get; set; }
        /// <summary>Ô ấn (M6). Suit.None = không có ấn.</summary>
        public Suit Sigil { get; set; } = Suit.None;

        /// <summary>Bước E1 — Đá: HP còn lại (0 = không có đá). Ô có đá không có lá, không đặt / sinh lá lên được.</summary>
        public int StoneHp { get; set; }
        /// <summary>HP ban đầu của viên đá (điểm khi vỡ = stoneBreakPerHp × HP ban đầu).</summary>
        public int StoneInitialHp { get; set; }
        public bool HasStone => StoneHp > 0;

        /// <summary>Ô trống đặt lá được. Ô có ấn nhưng chưa có lá vẫn là ô trống; ô có đá thì không.</summary>
        public bool IsPlaceable => Exists && Card == null && StoneHp <= 0;

        /// <summary>Gỡ đá khỏi ô (vỡ / Búa).</summary>
        public void ClearStone()
        {
            StoneHp = 0;
            StoneInitialHp = 0;
        }

        public Cell Clone()
        {
            return new Cell
            {
                Exists = Exists,
                Card = Card?.Clone(),
                Sigil = Sigil,
                StoneHp = StoneHp,
                StoneInitialHp = StoneInitialHp
            };
        }
    }
}

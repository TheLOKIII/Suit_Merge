using SuitMerge.Core.Model;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Cards
{
    /// <summary>
    /// Giao diện lá bài: ảnh mặt lá, bóng, 4 icon chất, font, màu chữ rank.
    /// Đổi giao diện lá (skin) chỉ cần sửa / thay asset này.
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/Card Theme", fileName = "CardTheme")]
    public class CardTheme : ScriptableObject
    {
        /// <summary>
        /// Bước K3b: bộ lá của theme đang chơi (do <c>GameSkinApplier</c> gán khi vào màn chơi, gỡ khi rời màn).
        /// Có giá trị thì mọi CardView / MiniCardView vẽ theo bộ này thay cho theme gán sẵn trong prefab.
        /// </summary>
        public static CardTheme Active { get; set; }

        [Header("Ảnh")]
        public Sprite cardFace;
        public Sprite cardShadow;
        public Sprite heart;
        public Sprite diamond;
        public Sprite club;
        public Sprite spade;

        [Header("Bậc lá (Figma Card/Playing): T1 = cardFace cho 2–5")]
        [Tooltip("Mặt lá 6–10 (khung bạc), 9-slice 28. Trống = dùng cardFace.")]
        public Sprite faceT2;
        [Tooltip("Mặt lá J/Q/K (khung vàng), 9-slice 28. Trống = dùng cardFace.")]
        public Sprite faceT3;
        [Tooltip("Mặt lá Ace (bậc cao nhất), 9-slice 28. Trống = dùng faceT3.")]
        public Sprite faceAce;
        [Tooltip("(Bỏ từ 25/11) Ký hiệu bậc góc trên-phải. Để trống — bậc đọc bằng viền mặt lá + hình chìm.")]
        public Sprite ornT2, ornJ, ornQ, ornK, ornA;
        [Tooltip("Hình chìm lá J/Q/K (chữ hạng lớn) và Ace (chất lớn): màu viền T3 của theme, alpha thấp.")]
        public Color tierWatermark = new Color(.65f, .48f, .18f, .16f);

        [Header("Joker (bước D4)")]
        [Tooltip("Mặt lá Joker (cả lá, không chất / hạng). D4: cả 3 theme tạm dùng icon Joker Velvet.")]
        public Sprite jokerFace;

        [Header("Lá úp (bước E2)")]
        [Tooltip("Lưng lá úp chất đỏ (♥ ♦) — ảnh Theme.asset backWarm.")]
        public Sprite backWarm;
        [Tooltip("Lưng lá úp chất đen (♣ ♠) — ảnh Theme.asset backCool.")]
        public Sprite backCool;

        /// <summary>Bước E2: lưng lá úp theo màu chất (spec 8.2: đỏ = ♥ ♦, đen = ♣ ♠).</summary>
        public Sprite GetBack(Suit suit) => suit == Suit.Heart || suit == Suit.Diamond ? backWarm : backCool;

        [Header("Băng (bước E3)")]
        [Tooltip("Lớp băng 1 lớp phủ trên lá — ảnh Theme.asset ice[1].")]
        public Sprite ice1;
        [Tooltip("Lớp băng 2 lớp — ảnh Theme.asset ice[0].")]
        public Sprite ice2;

        /// <summary>Bước E3: ảnh lớp băng theo số lớp (1 / 2); null nếu không băng hoặc thiếu ảnh.</summary>
        public Sprite GetIce(int layers) => layers <= 0 ? null : layers == 1 ? ice1 : (ice2 != null ? ice2 : ice1);

        [Header("Bom (bước E5)")]
        [Tooltip("Huy hiệu bom thường (CD > 3).")]
        public Sprite bombNormal;
        [Tooltip("Huy hiệu bom nguy hiểm (CD ≤ 3).")]
        public Sprite bombDanger;
        [Tooltip("Khung ảnh bom trong lá (chuẩn hoá 0–1, gốc dưới-trái): x min, y min, x max, y max.")]
        public Vector4 bombRect = new Vector4(0.575f, 0.53f, 0.9875f, 0.9875f);
        [Tooltip("Ô chữ số CD trong lá (chuẩn hoá, gốc dưới-trái).")]
        public Vector4 bombTextBox = new Vector4(0.64f, 0.56f, 0.94f, 0.86f);
        public Color bombTextColor = new Color32(0xFF, 0xF7, 0xE8, 0xFF);

        /// <summary>Bước E5: CD ≤ 3 là nguy hiểm (spec 8.4).</summary>
        public const int BombDangerAt = 3;

        public Sprite GetBomb(int countdown) =>
            countdown <= BombDangerAt && bombDanger != null ? bombDanger : (bombNormal != null ? bombNormal : bombDanger);

        [Header("Bố cục Velvet (bước B1)")]
        [Tooltip("Bật = lá vẽ theo Figma Card/Velvet: mặt lá theo bậc, số hạng font riêng (CardLayoutV4). Tắt = bố cục cũ.")]
        public bool v4Layout;

        [Header("Chữ")]
        public TMP_FontAsset font;
        public Color redRankColor = new Color32(0xC6, 0x2E, 0x27, 0xFF);
        public Color blackRankColor = new Color32(0x2A, 0x2A, 0x2A, 0xFF);

        public Sprite GetSuitSprite(Suit suit)
        {
            switch (suit)
            {
                case Suit.Heart: return heart;
                case Suit.Diamond: return diamond;
                case Suit.Club: return club;
                case Suit.Spade: return spade;
                default: return null;
            }
        }

        /// <summary>Mặt lá theo bậc: 2–5 T1, 6–10 T2, J/Q/K T3, Ace riêng; thiếu ảnh thì lùi về bậc thấp hơn.</summary>
        public Sprite GetFace(Rank rank)
        {
            if (rank == Rank.Ace && faceAce != null) return faceAce;
            if (rank >= Rank.Jack && faceT3 != null) return faceT3;
            if (rank >= Rank.Six && rank <= Rank.Ten && faceT2 != null) return faceT2;
            return cardFace;
        }

        public Sprite GetOrnament(Rank rank)
        {
            switch (rank)
            {
                case Rank.Jack: return ornJ;
                case Rank.Queen: return ornQ;
                case Rank.King: return ornK;
                case Rank.Ace: return ornA;
                default: return rank >= Rank.Six ? ornT2 : null;
            }
        }

        public Color GetRankColor(Suit suit) => suit.IsRed() ? redRankColor : blackRankColor;
    }
}

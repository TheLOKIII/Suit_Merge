using UnityEngine;

namespace SuitMerge.View.Animation
{
    /// <summary>
    /// Tên các âm thanh của game (Animation phần 5). Bước Âm thanh (29/11): thêm âm 4 chất (trước nằm trong FxTheme), TierUp
    /// và 14 âm cho booster / đá / coin / shop / công tắc. Chỉ thêm vào CUỐI để giữ số thứ tự cũ.
    /// </summary>
    public enum SfxId
    {
        Pick, Place, Invalid, Rotate, Button,
        Merge, Create, Combo, Draw,
        Ace, GoalStep, GoalDone,
        PopupOpen, Win, Lose, Unlock,
        // Bước Âm thanh
        Stamp, Diamond, HeartStep, Club, Spade,
        TierUp,
        BoosterUndo, BoosterSwap, BoosterHammerReady, BoosterHammerHit, BoosterJoker, BoosterDenied,
        StoneHit, StoneBreak,
        CoinGain, Purchase, ThemeEquip, ChestOpen,
        ToggleOn, ToggleOff
    }

    /// <summary>
    /// Bảng âm thanh (Animation phần 5): mỗi ô 1 file, ô trống = im lặng. Đổi âm chỉ cần thả file mới vào ô, không cần sửa code.
    /// Bộ đang dùng: <c>ArtV4/Data/Velvet/Audio.asset</c> (âm v2 tạo bằng <c>Tools/audio</c>); Thủy Mặc / Neon có bảng riêng cùng dạng.
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/Sfx Theme", fileName = "SfxTheme")]
    public class SfxTheme : ScriptableObject
    {
        [Header("Thao tác")]
        public AudioClip pick;
        public AudioClip place;
        [Tooltip("Thả không thành — lá bay về tay lắc 'không'.")]
        public AudioClip invalid;
        public AudioClip rotate;
        public AudioClip button;
        [Tooltip("Công tắc gạt trong Cài đặt: sang Bật / sang Tắt.")]
        public AudioClip toggleOn;
        public AudioClip toggleOff;

        [Header("Lượt chơi")]
        public AudioClip merge;
        public AudioClip create;
        [Tooltip("COMBO ×k — phát cao dần theo k.")]
        public AudioClip combo;
        [Tooltip("Lá UP NEXT bay xuống tay.")]
        public AudioClip draw;
        [Tooltip("Lá kết quả lên bậc mới (5 → 6, 10 → J). Phát cùng âm tạo lá.")]
        public AudioClip tierUp;

        [Header("Hiệu ứng chất")]
        [Tooltip("Lúc icon chất to đóng dấu (mọi chất).")]
        public AudioClip stamp;
        public AudioClip diamond;
        [Tooltip("Mỗi nấc nhảy rank của ♥ (cao dần theo nấc).")]
        public AudioClip heartStep;
        public AudioClip club;
        public AudioClip spade;

        [Header("Khoảnh khắc lớn")]
        public AudioClip ace;
        [Tooltip("Bản sao bay tới ô mục tiêu, số tăng.")]
        public AudioClip goalStep;
        public AudioClip goalDone;

        [Header("Popup / kết quả")]
        public AudioClip popupOpen;
        public AudioClip win;
        public AudioClip lose;
        public AudioClip unlock;

        [Header("Booster (bước D)")]
        public AudioClip boosterUndo;
        public AudioClip boosterSwap;
        [Tooltip("Chọn Búa, chờ chọn mục tiêu.")]
        public AudioClip boosterHammerReady;
        public AudioClip boosterHammerHit;
        public AudioClip boosterJoker;
        [Tooltip("Bấm booster khi hết lượt / đang khoá.")]
        public AudioClip boosterDenied;

        [Header("Blocker (bước E)")]
        [Tooltip("Đá mất 1 máu.")]
        public AudioClip stoneHit;
        public AudioClip stoneBreak;

        [Header("Coin / Shop / Theme (bước G–H)")]
        public AudioClip coinGain;
        public AudioClip purchase;
        public AudioClip themeEquip;
        public AudioClip chestOpen;

        [Header("Nhạc nền (lặp lại)")]
        public AudioClip music;

        [Header("Âm lượng")]
        [Range(0f, 1f)] public float sfxVolume = 0.45f; // 01/12: 0,8 → 0,45 (≈ −5 dB, SFX to quá)
        [Range(0f, 1f)] public float musicVolume = 0.36f; // 01/12: 0,28 → 0,36 (≈ +2 dB)
        [Tooltip("Lúc phát âm Thắng / Thua / tạo lá Át: nhạc nền nhỏ đi bấy nhiêu dB rồi lên lại.")]
        [Range(-30f, 0f)] public float duckDb = -10f;

        public AudioClip Get(SfxId id)
        {
            switch (id)
            {
                case SfxId.Pick: return pick;
                case SfxId.Place: return place;
                case SfxId.Invalid: return invalid;
                case SfxId.Rotate: return rotate;
                case SfxId.Button: return button;
                case SfxId.Merge: return merge;
                case SfxId.Create: return create;
                case SfxId.Combo: return combo;
                case SfxId.Draw: return draw;
                case SfxId.Ace: return ace;
                case SfxId.GoalStep: return goalStep;
                case SfxId.GoalDone: return goalDone;
                case SfxId.PopupOpen: return popupOpen;
                case SfxId.Win: return win;
                case SfxId.Lose: return lose;
                case SfxId.Unlock: return unlock;
                case SfxId.Stamp: return stamp;
                case SfxId.Diamond: return diamond;
                case SfxId.HeartStep: return heartStep;
                case SfxId.Club: return club;
                case SfxId.Spade: return spade;
                case SfxId.TierUp: return tierUp;
                case SfxId.BoosterUndo: return boosterUndo;
                case SfxId.BoosterSwap: return boosterSwap;
                case SfxId.BoosterHammerReady: return boosterHammerReady;
                case SfxId.BoosterHammerHit: return boosterHammerHit;
                case SfxId.BoosterJoker: return boosterJoker;
                case SfxId.BoosterDenied: return boosterDenied;
                case SfxId.StoneHit: return stoneHit;
                case SfxId.StoneBreak: return stoneBreak;
                case SfxId.CoinGain: return coinGain;
                case SfxId.Purchase: return purchase;
                case SfxId.ThemeEquip: return themeEquip;
                case SfxId.ChestOpen: return chestOpen;
                case SfxId.ToggleOn: return toggleOn;
                case SfxId.ToggleOff: return toggleOff;
                default: return null;
            }
        }

        /// <summary>Âm "lớn" làm nhạc nền nhỏ lại trong lúc phát.</summary>
        public static bool Ducks(SfxId id) => id == SfxId.Win || id == SfxId.Lose || id == SfxId.Ace;
    }
}

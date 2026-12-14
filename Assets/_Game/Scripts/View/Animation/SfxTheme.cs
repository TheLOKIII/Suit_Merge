using System;
using System.Collections.Generic;
using SuitMerge.Core.Config;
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
        ToggleOn, ToggleOff,
        // Bước E7 (02/12): âm riêng cho vật cản — ô trống thì EventPlayer phát âm tạm cũ (thêm CUỐI để giữ số thứ tự đã lưu)
        CardFlip, IceCrack, IceBreak, BombTick, BombDefuse, BombExplode, SigilTrigger,
        // Docs 126 (06/12): trống + kèn trầm lúc vào màn KHÓ / RẤT KHÓ (HardLevelBanner)
        HardLevel, VeryHardLevel
    }

    /// <summary>
    /// Bảng âm thanh (Animation phần 5): mỗi ô 1 file, ô trống = im lặng. Đổi âm chỉ cần thả file mới vào ô, không cần sửa code.
    /// Bộ đang dùng: <c>Data/Themes/Velvet/Audio.asset</c> (âm v2 tạo bằng <c>Tools/audio</c>); Thủy Mặc / Neon có bảng riêng cùng dạng.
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
        [Tooltip("Bước E7: lá úp được lật.")]
        public AudioClip cardFlip;
        [Tooltip("Bước E7: băng mất 1 lớp.")]
        public AudioClip iceCrack;
        [Tooltip("Bước E7: băng tan hẳn.")]
        public AudioClip iceBreak;
        [Tooltip("Bước E7: bom đếm lùi (game nâng cao độ khi CD ≤ 3).")]
        public AudioClip bombTick;
        public AudioClip bombDefuse;
        public AudioClip bombExplode;
        [Tooltip("Bước E7: ô ấn kích hoạt.")]
        public AudioClip sigilTrigger;

        [Header("Màn khó (Docs 126)")]
        [Tooltip("Vào màn KHÓ: trống dẫn + trống lớn và kèn trầm lúc dải sọc đập vào.")]
        public AudioClip hardLevel;
        [Tooltip("Vào màn RẤT KHÓ: dài hơn, trầm hơn, có nhịp tim.")]
        public AudioClip veryHardLevel;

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

        [Header("Cân độ to từng âm (bước A)")]
        [Tooltip("Độ lợi riêng từng âm (dB, 0 = giữ nguyên). Menu Suit Merge › Âm thanh › Cân độ to tự động điền bảng này theo nhóm âm; chỉnh tay được khi đang Play.")]
        public List<SfxGain> gains = new List<SfxGain>();

        [Serializable]
        public struct SfxGain
        {
            public SfxId id;
            [Range(AudioMix.MinGainDb, AudioMix.MaxGainDb)] public float gainDb;
        }

        private Dictionary<SfxId, float> _gainCache;

        /// <summary>Độ lợi (dB) của âm <paramref name="id"/>; chưa có trong bảng = 0.</summary>
        public float GainDb(SfxId id)
        {
            if (_gainCache == null)
            {
                _gainCache = new Dictionary<SfxId, float>();
                foreach (SfxGain g in gains) _gainCache[g.id] = g.gainDb;
            }
            return _gainCache.TryGetValue(id, out float db) ? db : 0f;
        }

        /// <summary>Ghi độ lợi (menu cân độ to).</summary>
        public void SetGainDb(SfxId id, float db)
        {
            int i = gains.FindIndex(g => g.id == id);
            var entry = new SfxGain { id = id, gainDb = db };
            if (i >= 0) gains[i] = entry; else gains.Add(entry);
            _gainCache = null;
        }

        /// <summary>Xoá bảng độ lợi (mọi âm về 0 dB).</summary>
        public void ClearGains()
        {
            gains.Clear();
            _gainCache = null;
        }

        [Header("Biến thể (bước S6)")]
        [Tooltip("Âm lặp nhiều (nhấc / đặt / rút lá…) có thêm bản khác: mỗi lần phát chọn ngẫu nhiên 1 bản (ô chính + các bản ở đây), " +
                 "không trùng bản vừa phát. Builder Âm thanh v2 tự điền từ file <Tên>_2.ogg, <Tên>_3.ogg…")]
        public List<SfxVariants> variants = new List<SfxVariants>();

        [Serializable]
        public struct SfxVariants
        {
            public SfxId id;
            public AudioClip[] clips;
        }

        [NonSerialized] private Dictionary<SfxId, AudioClip[]> _variantCache;
        [NonSerialized] private readonly Dictionary<SfxId, int> _lastVariant = new Dictionary<SfxId, int>();

        /// <summary>Mọi bản của âm <paramref name="id"/>: ô chính trước, rồi các biến thể (bỏ ô trống).</summary>
        public AudioClip[] Clips(SfxId id)
        {
            if (_variantCache == null)
            {
                _variantCache = new Dictionary<SfxId, AudioClip[]>();
                foreach (SfxVariants v in variants)
                {
                    var list = new List<AudioClip>();
                    if (Get(v.id) != null) list.Add(Get(v.id));
                    if (v.clips != null)
                        foreach (AudioClip c in v.clips)
                            if (c != null && !list.Contains(c)) list.Add(c);
                    _variantCache[v.id] = list.ToArray();
                }
            }
            if (_variantCache.TryGetValue(id, out AudioClip[] all)) return all;
            AudioClip main = Get(id);
            return main != null ? new[] { main } : Array.Empty<AudioClip>();
        }

        /// <summary>Bản sẽ phát lần này: ngẫu nhiên trong các biến thể, không trùng bản vừa phát (âm không có biến thể = ô chính).</summary>
        public AudioClip PickClip(SfxId id)
        {
            AudioClip[] all = Clips(id);
            if (all.Length <= 1) return all.Length == 1 ? all[0] : null;
            int last = _lastVariant.TryGetValue(id, out int l) ? l : -1;
            int i = AudioMix.PickVariant(all.Length, last, UnityEngine.Random.value);
            _lastVariant[id] = i;
            return all[i];
        }

        /// <summary>Ghi biến thể cho âm <paramref name="id"/> (builder); mảng rỗng = xoá.</summary>
        public void SetVariants(SfxId id, AudioClip[] clips)
        {
            int i = variants.FindIndex(v => v.id == id);
            if (clips == null || clips.Length == 0) { if (i >= 0) variants.RemoveAt(i); }
            else
            {
                var entry = new SfxVariants { id = id, clips = clips };
                if (i >= 0) variants[i] = entry; else variants.Add(entry);
            }
            _variantCache = null;
        }

        private void OnValidate()
        {
            _gainCache = null;
            _variantCache = null;
        }

        /// <summary>Nhóm độ to của mỗi âm (khớp prompt Codex Đợt 29).</summary>
        public static SfxGroup GroupOf(SfxId id)
        {
            switch (id)
            {
                case SfxId.Button: case SfxId.ToggleOn: case SfxId.ToggleOff: case SfxId.PopupOpen:
                    return SfxGroup.Ui;
                case SfxId.Pick: case SfxId.Place: case SfxId.Rotate: case SfxId.Draw: case SfxId.Invalid: case SfxId.BoosterDenied:
                case SfxId.CardFlip: case SfxId.BombTick: // bước E7
                    return SfxGroup.Action;
                case SfxId.Win: case SfxId.Lose: case SfxId.Ace: case SfxId.Unlock: case SfxId.GoalDone:
                case SfxId.ChestOpen: case SfxId.Purchase: case SfxId.ThemeEquip:
                case SfxId.Spade: // bước S9b (02/12): ♠ phá 3×3 là khoảnh khắc lớn
                case SfxId.BombExplode: // bước E7: bom nổ = thua
                case SfxId.HardLevel: case SfxId.VeryHardLevel: // Docs 126
                    return SfxGroup.Big;
                default:
                    return SfxGroup.Main;
            }
        }

        /// <summary>
        /// Bước S6: lệch mức độ to so với nhóm (dB) — nhấc / rút lá lặp mỗi lượt nên nhỏ hơn đặt lá 4 dB.
        /// 14/12 (bạn chốt "Bom vàng rực"): tiếng nổ Át to hơn nhóm Big 3 dB (vẫn không vượt trần đỉnh −1 dBFS).
        /// </summary>
        public static float TargetOffsetDb(SfxId id) =>
            id == SfxId.Pick || id == SfxId.Draw ? -4f : id == SfxId.Ace ? 3f : 0f;

        /// <summary>Âm quan trọng: không bị âm khác cắt ngang khi hết kênh phát.</summary>
        public static bool IsPriority(SfxId id) => id == SfxId.Win || id == SfxId.Lose || id == SfxId.Ace || id == SfxId.Unlock;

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
                case SfxId.CardFlip: return cardFlip;
                case SfxId.IceCrack: return iceCrack;
                case SfxId.IceBreak: return iceBreak;
                case SfxId.BombTick: return bombTick;
                case SfxId.BombDefuse: return bombDefuse;
                case SfxId.BombExplode: return bombExplode;
                case SfxId.SigilTrigger: return sigilTrigger;
                case SfxId.HardLevel: return hardLevel;
                case SfxId.VeryHardLevel: return veryHardLevel;
                default: return null;
            }
        }

        /// <summary>Âm "lớn" làm nhạc nền nhỏ lại trong lúc phát.</summary>
        public static bool Ducks(SfxId id) => DuckLevel(id) != 0;

        /// <summary>Mức nhạc nền nhỏ lại: 2 = mạnh (Thắng / Thua / Át, dùng <see cref="duckDb"/>), 1 = vừa (Mở khoá, Xong mục tiêu, Rương, Mua, Đổi theme), 0 = không.</summary>
        public static int DuckLevel(SfxId id)
        {
            switch (id)
            {
                case SfxId.Win: case SfxId.Lose: case SfxId.Ace: return 2;
                case SfxId.Unlock: case SfxId.GoalDone: case SfxId.ChestOpen: case SfxId.Purchase: case SfxId.ThemeEquip: return 1;
                case SfxId.BombExplode: return 1; // bước E7: nhạc nhỏ đi vừa lúc bom nổ
                case SfxId.HardLevel: case SfxId.VeryHardLevel: return 1; // Docs 126: nhạc nhỏ đi vừa lúc vào màn khó
                case SfxId.Spade: return 1; // bước S9b: nhạc nhỏ đi vừa (−5 dB) lúc ♠ nổ cho tiếng nổ có lực
                default: return 0;
            }
        }

        /// <summary>Số dB nhạc nền nhỏ lại khi phát âm <paramref name="id"/> (0 = không).</summary>
        public float DuckDbFor(SfxId id)
        {
            int level = DuckLevel(id);
            return level == 2 ? duckDb : level == 1 ? Mathf.Max(duckDb, AudioMix.DuckMediumDb) : 0f;
        }
    }
}

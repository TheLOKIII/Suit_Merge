using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Hand;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Animation
{
    /// <summary>
    /// Phát lần lượt danh sách sự kiện Core của 1 lượt (spec 10.3). Core đã tính xong kết quả;
    /// EventPlayer chỉ "diễn lại" — xong thì GameBootstrap vẽ lại toàn bộ từ Core để chắc khớp.
    /// Lá đang bay và chữ nổi được vẽ trên lớp Fx (nằm trên bàn + tay, dưới popup).
    /// Thời lượng ở Tốc độ = 1; Tốc độ 0.25 = chậm 4 lần (để soi), 2 = nhanh gấp đôi.
    /// </summary>
    public partial class EventPlayer : MonoBehaviour
    {
        private static readonly Color ScoreTextColor = Color.white;
        private static readonly Color GoldColor = new Color32(0xF6, 0xD4, 0x77, 0xFF);
        private static readonly Color TextShadowColor = new Color32(0x3D, 0x12, 0x56, 0xFF);
        private static readonly Color SpadeTextColor = new Color32(0xFF, 0x9E, 0x94, 0xFF); // đỏ nhạt — điểm ♠
        // Bước 4.5 — token Figma fx-badge 177:716
        private static readonly Color BadgeShadowColor = new Color32(0x29, 0x0F, 0x38, 0xFF);
        private static readonly Color ComboColor = new Color32(0x37, 0xD9, 0xBF, 0xFF);

        [Header("Tham chiếu")]
        [SerializeField] private RectTransform fxLayer;
        [SerializeField] private BoardView boardView;
        [SerializeField] private HandView handView;
        [SerializeField] private HudView hudView;
        [SerializeField] private CardView flyingCardPrefab;
        [SerializeField] private TMP_FontAsset font;
        [Tooltip("HUD Level (bước 4.5): tiến độ mục tiêu + BỘ BÀI. Bỏ trống ở Sandbox.")]
        [SerializeField] private LevelHudView levelHud;

        [Header("Tốc độ (1 = mặc định)")]
        [SerializeField, Range(0.1f, 3f)] private float speed = 1f;

        [Header("Tua nhanh (Animation phần 1)")]
        [Tooltip("Lớp trong suốt phủ màn chơi: chạm khi đang phát → tua nhanh. Bỏ trống = không tua được (vd Sandbox).")]
        [SerializeField] private FastForwardCatcher fastForwardCatcher;
        [Tooltip("Tua nhanh = Time.timeScale bằng số này cho tới hết lượt.")]
        [SerializeField, Range(1f, 6f)] private float fastForwardScale = 3f;

        [Header("Thời lượng (giây, ở Tốc độ = 1)")]
        [Tooltip("Nhịp nảy của lá ② khối đôi trước khi merge (mỗi nửa nhịp).")]
        [SerializeField] private float placeDuration = 0.12f;
        [Tooltip("Animation phần 2: lá trượt từ chỗ ngón tay thả vào giữa ô.")]
        [SerializeField] private float placeSlideDuration = 0.08f;
        [Tooltip("Animation phần 2: chạm bàn ép dẹt → bật giãn → về cỡ thường.")]
        [SerializeField] private float placeSquashDuration = 0.18f;
        [SerializeField] private float mergeFlyDuration = 0.18f;
        [SerializeField] private float createPopDuration = 0.18f;
        [SerializeField] private float chainPause = 0.08f;
        [SerializeField] private float scoreTextDuration = 0.7f;
        [SerializeField] private float comboDuration = 0.8f;
        [SerializeField] private float aceDuration = 0.5f;
        [SerializeField] private float scoreCountDuration = 0.3f;
        [SerializeField] private float drawDuration = 0.2f;
        [SerializeField] private float gameOverDelay = 0.35f;
        [Tooltip("Bước D3: lá bay khi Hoàn tác / Đổi lá.")]
        [SerializeField] private float boosterFlyDuration = 0.3f;
        [Tooltip("Bước D4: ảnh búa giáng xuống ô (icon Búa Velvet).")]
        [SerializeField] private Sprite hammerSprite;

        [Header("Lượt chơi (Animation phần 3)")]
        [Tooltip("Độ cong đường bay của lá khi merge (0 = thẳng).")]
        [SerializeField] private float mergeCurve = 0.3f;
        [Tooltip("Lá merge thu nhỏ còn bao nhiêu khi tới ô neo.")]
        [SerializeField] private float mergeEndScale = 0.85f;
        [SerializeField] private float mergeFlashDuration = 0.15f;
        [Tooltip("Vòng sáng toả ra khi lá mới bật ra.")]
        [SerializeField] private float createRingDuration = 0.3f;
        [Tooltip("Ace: lá K bay lên + tia sáng (trước khi nổ).")]
        [SerializeField] private float aceRiseDuration = 0.45f;
        [Tooltip("Ace (13/12): lá K lật thành lá Át ở trên cao (tổng thời gian lật).")]
        [SerializeField] private float aceFlipDuration = 0.26f;
        [Tooltip("Ace (13/12): dừng cho thấy rõ lá Át trước khi nổ.")]
        [SerializeField] private float aceHoldDuration = 0.45f;
        [Tooltip("Ace: khựng hình lúc nổ.")]
        [SerializeField] private float aceHitStop = 0.12f;
        [Tooltip("Ace: sau khi nổ — nền sáng lại, pháo giấy rơi.")]
        [SerializeField] private float aceAfterDuration = 0.6f;
        [SerializeField] private float aceRiseHeight = 40f;
        [SerializeField, Range(0f, 1f)] private float aceDimAlpha = 0.55f;
        [SerializeField] private int confettiCount = 40;
        [Tooltip("Bản sao bay từ bàn vào ô mục tiêu.")]
        [SerializeField] private float goalFlyDuration = 0.4f;

        [Header("Đầu / cuối level (Animation phần 4)")]
        [Tooltip("Màn vào level (làn sóng ô → lá rơi → LEVEL N + MỤC TIÊU bay lên HUD → lá vào tay). Endless ngắn hơn (không có LEVEL N).")]
        [SerializeField] private float introDuration = 1.2f;
        [SerializeField] private float introEndlessDuration = 0.85f;
        [Tooltip("Màn thắng: HOÀN THÀNH! đóng dấu + tia sáng + pháo giấy, trước popup.")]
        [SerializeField] private float winDuration = 0.9f;
        [SerializeField] private float winTextSize = 64f;
        [Tooltip("Màn thua: các lá rung nhẹ rồi bàn tối dần, trước popup.")]
        [SerializeField] private float loseShakeDuration = 0.3f;
        [SerializeField] private float loseDimDuration = 0.4f;
        [SerializeField, Range(0f, 1f)] private float loseDimAlpha = 0.5f;

        [Header("Âm thanh (Animation phần 5)")]
        [Tooltip("Bảng âm thanh (Data/Theme/SfxTheme.asset). Bỏ trống = chỉ có âm 4 chất của FxTheme (vd scene Sandbox).")]
        [SerializeField] private SfxTheme sfxTheme;

        [Header("FX chất — chung (bước 1.4b)")]
        [Tooltip("Ảnh FX, màu từng chất, âm thanh (Data/Theme/FxTheme.asset). Bỏ trống = không có hạt / vòng sóng.")]
        [SerializeField] private FxTheme fxTheme;
        [Tooltip("Khựng hình một nhịp khi hiệu ứng chất kích hoạt.")]
        [SerializeField] private bool hitStop = true;
        [SerializeField] private float hitStopDuration = 0.06f;
        [Tooltip("Rung màn hình (tắt nếu thấy chóng mặt).")]
        [SerializeField] private bool screenShake = true;
        [Tooltip("Biên độ rung nhẹ (♦ ♥ ♣), đơn vị UI.")]
        [SerializeField] private float shakeLight = 6f;
        [Tooltip("Biên độ rung mạnh (♠ nổ).")]
        [SerializeField] private float shakeStrong = 16f;
        [SerializeField] private float shakeDuration = 0.28f;
        [Tooltip("Hệ số số lượng hạt (1 = mặc định, 0 = tắt hạt).")]
        [SerializeField, Range(0f, 2f)] private float particleAmount = 1f;
        [Tooltip("Cỡ icon chất to đóng dấu phía trên lá kết quả.")]
        [SerializeField] private float stampSize = 120f;
        [SerializeField] private float stampDuration = 0.6f;
        [SerializeField, Range(0f, 1f)] private float boardFlashAlpha = 0.4f;
        [SerializeField] private float boardFlashDuration = 0.3f;
        [SerializeField] private float ringDuration = 0.4f;

        [Header("FX ♦ Mưa kim cương")]
        [SerializeField] private float diamondCountDuration = 0.28f;
        [SerializeField] private float diamondFlyDuration = 0.32f;
        [SerializeField] private float diamondTextSize = 48f;

        [Header("FX ♥ Nhảy rank")]
        [Tooltip("Thời gian 1 cú nhảy (1 nấc rank).")]
        [SerializeField] private float heartJumpDuration = 0.14f;
        [SerializeField] private float heartJumpHeight = 22f;
        [SerializeField] private float leapTextSize = 44f;

        [Header("FX ♣ Nhân bản")]
        [SerializeField] private float clubWobbleDuration = 0.14f;
        [SerializeField] private float clubFlyDuration = 0.24f;

        [Header("FX ♠ Nổ quét")]
        [SerializeField] private float spadeChargeDuration = 0.16f;
        /// <summary>Bước S9: đoạn gom lực trong file âm ♠ (tiếng BÙM ở giây này) — khớp sfx_cc0.py SPADE_BOOM.</summary>
        private const float SpadeSfxLead = 0.16f;

        /// <summary>14/12: đoạn "hút lên" ở đầu file âm Át trước tiếng BOOM (khớp Tools/audio/sfx_ace.py LEAD).</summary>
        private const float AceSfxLead = 0.12f;
        [Tooltip("Bước S9b: phát âm ♠ sớm hơn bấy nhiêu giây (bù độ trễ phát âm của máy) để tiếng BÙM trùng lúc nổ. Còn trễ thì tăng, sớm thì giảm.")]
        [SerializeField, Range(0f, 0.12f)] private float spadeSfxEarly = 0.05f;
        [SerializeField] private float spadeBlastDuration = 0.36f;
        [Tooltip("Quãng đường các lá bị dọn văng ra.")]
        [SerializeField] private float spadeFlyDistance = 150f;

        [Header("Badge Figma (bước 4.5)")]
        [Tooltip("Chữ trên badge +3 RANK / +1 LÁ / DỌN 3×3 (Figma 28).")]
        [SerializeField] private float badgeTextSize = 28f;
        [Tooltip("Chữ trên badge ×3 (Figma 34).")]
        [SerializeField] private float diamondBadgeTextSize = 34f;
        [Tooltip("COMBO ×k! (Figma 56).")]
        [SerializeField] private float comboBadgeSize = 56f;
        [Tooltip("ACE! (Figma 80) — dòng điểm bên dưới 48.")]
        [SerializeField] private float aceBadgeSize = 80f;
        [SerializeField] private float aceScoreSize = 48f;
        [SerializeField] private float badgeDuration = 0.9f;

        [Header("Chữ nổi")]
        [SerializeField] private float scoreTextSize = 32f;  // bản sửa 1 (2.5): 24 → 32
        [SerializeField] private float comboTextSize = 34f;  // 26 → 34
        [SerializeField] private float aceTextSize = 42f;    // 34 → 42
        [SerializeField] private float floatDistance = 44f;

        private readonly List<GameObject> _spawned = new List<GameObject>();
        private readonly List<CellView> _zoned = new List<CellView>();
        // Lá trên bàn bị dịch / xoay tạm (♥ nhảy, ♣ lắc, ♠ rung) → trả lại vị trí gốc khi xong / khi huỷ
        private readonly Dictionary<RectTransform, (Vector2 pos, Quaternion rot, Vector3 scale)> _moved =
            new Dictionary<RectTransform, (Vector2, Quaternion, Vector3)>();
        private UiParticles _fx;
        private ScreenShake _shake;
        private SfxPlayer _sfx;
        private bool _hitStopActive;
        private float _timeScaleBeforeHitStop = 1f;
        private bool _fastForward;

        private static readonly Color DustColor = new Color32(0xFF, 0xEE, 0xB8, 0xFF);
        private static readonly Color DimColor = new Color32(0x0A, 0x00, 0x14, 0xFF);
        private static readonly Color GoalDoneColor = new Color32(0x37, 0xD9, 0xBF, 0xFF);
        private static readonly Color[] ConfettiColors =
        {
            new Color32(0xF6, 0xD4, 0x77, 0xFF), new Color32(0xFF, 0x6B, 0x9A, 0xFF), new Color32(0x4F, 0xA3, 0xF7, 0xFF),
            new Color32(0x37, 0xD9, 0xBF, 0xFF), Color.white, new Color32(0xD8, 0x48, 0x3F, 0xFF)
        };

        // Animation phần 3 — "nguồn" của tiến độ mục tiêu trong lượt đang phát (ô tạo lá, ô kích hoạt chất, ô Ace)
        private readonly List<(CellPos cell, Card card)> _turnCreated = new List<(CellPos, Card)>();
        private readonly List<(Suit suit, CellPos cell)> _turnSuits = new List<(Suit, CellPos)>();
        private readonly List<CellPos> _turnAces = new List<CellPos>();
        private bool _turnDiamond;
        private Card _lastMergeCard;
        private int _goalFlights;
        /// <summary>Bước E1: ô đá vỡ trong lượt (nguồn bay về mục tiêu Phá Đá).</summary>
        private readonly List<CellPos> _turnStones = new List<CellPos>();
        /// <summary>Bước E2: lá úp được lật trong lượt (nguồn bay về mục tiêu Lật Lá úp).</summary>
        private readonly List<(CellPos cell, Card card)> _turnFlips = new List<(CellPos, Card)>();
        /// <summary>Bước E3: lá tan băng trong lượt (nguồn mảnh băng bay về mục tiêu Phá Băng).</summary>
        private readonly List<CellPos> _turnThaws = new List<CellPos>();
        /// <summary>Bước E4: ô ấn bị tiêu hao trong lượt (icon ấn bay về mục tiêu Kích hoạt Ô Ấn).</summary>
        private readonly List<(CellPos cell, Suit suit)> _turnSigils = new List<(CellPos, Suit)>();
        /// <summary>Bước E5: ô bom được gỡ trong lượt (icon bom bay về mục tiêu Gỡ Bom).</summary>
        private readonly List<CellPos> _turnBombs = new List<CellPos>();

        // Animation phần 4 — màn vào level: mọi thứ tính theo 1 mốc thời gian t → bỏ qua = nhảy thẳng tới cuối
        private bool _introRunning, _skipIntro;
        private System.Action<float> _introApply;
        private float _introTotal;

        private UiParticles Fx => _fx ??= new UiParticles(this, fxLayer);
        private ScreenShake Shaker => _shake ??= new ScreenShake(this, fxLayer != null ? fxLayer.parent as RectTransform : null);
        private SfxPlayer Sfx => _sfx ??= new SfxPlayer(gameObject);

        public bool IsPlaying { get; private set; }

        /// <summary>Bước G3: hiệu ứng theo theme đang dùng (bàn + tay đổi theo). Gọi lúc vào màn chơi.</summary>
        public void SetFxTheme(FxTheme theme)
        {
            if (theme == null) return;
            fxTheme = theme;
            if (boardView != null) boardView.SetFxTheme(theme);
            if (handView != null) handView.SetFxTheme(theme);
        }

        private void Awake()
        {
            // Bước 4.5: overlay Figma cho các ô bàn lấy từ FxTheme (dùng chung scene Game / Sandbox)
            if (boardView != null) boardView.SetFxTheme(fxTheme);
            // M4.5: khung + mũi tên xoay của khối đôi trên tay
            if (handView != null) handView.SetFxTheme(fxTheme);
            // Animation phần 5: bảng âm thanh dùng chung cho tay, nút, popup
            if (sfxTheme != null) AudioService.Theme = sfxTheme;
            if (fastForwardCatcher != null)
            {
                fastForwardCatcher.Tapped += OnCatcherTapped;
                fastForwardCatcher.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (fastForwardCatcher != null) fastForwardCatcher.Tapped -= OnCatcherTapped;
        }

        /// <summary>
        /// Tua nhanh phần còn lại của lượt đang phát (Animation phần 1): Time.timeScale = <see cref="fastForwardScale"/>
        /// tới hết lượt. Mọi đường thoát (hết lượt, huỷ, tắt) đều trả về 1.
        /// </summary>
        public void FastForward()
        {
            if (!IsPlaying || _fastForward) return;
            _fastForward = true;
            // Đang khựng hình (timeScale 0) → khựng xong sẽ trả về tốc độ tua nhanh
            if (_hitStopActive) _timeScaleBeforeHitStop = fastForwardScale;
            else Time.timeScale = fastForwardScale;
        }

        /// <summary>Chạm khi đang phát: màn vào level → bỏ qua; lượt chơi không tua nhanh hoạt ảnh.</summary>
        private void OnCatcherTapped()
        {
            if (_introRunning) _skipIntro = true;
        }

        private void EndFastForward()
        {
            if (!_fastForward) return;
            _fastForward = false;
            if (_hitStopActive) _timeScaleBeforeHitStop = 1f;
            else Time.timeScale = 1f;
        }

        /// <summary>Hệ số tốc độ animation (1 = mặc định). Scene Sandbox đổi lúc chạy để soi chậm.</summary>
        public float Speed
        {
            get => speed;
            set => speed = Mathf.Clamp(value, 0.1f, 3f);
        }

        /// <summary>Thời gian chờ trước khi hiện popup Game Over (đã tính Tốc độ).</summary>
        public float GameOverDelay => Scaled(gameOverDelay);

        private float Scaled(float seconds) => seconds / Mathf.Max(0.01f, speed);

        /// <summary>Phát toàn bộ sự kiện của 1 lượt. <paramref name="savedBest"/> = kỷ lục đã lưu trước lượt (cho dòng BEST).</summary>
        public IEnumerator Play(IReadOnlyList<GameEvent> events, int savedBest)
        {
            IsPlaying = true;
            if (fastForwardCatcher != null) fastForwardCatcher.SetActive(true);
            CellPos lastAnchor = default;
            int lastCreatedScore = 0;
            _turnCreated.Clear();
            _turnSuits.Clear();
            _turnAces.Clear();
            _turnStones.Clear();
            _turnFlips.Clear();
            _turnThaws.Clear();
            _turnSigils.Clear();
            _turnBombs.Clear();
            _turnDiamond = false;
            _blockerAnims = 0;
            _spadeStones.Clear();
            bool won = false;

            for (int i = 0; i < events.Count; i++)
            {
                GameEvent e = events[i];
                switch (e)
                {
                    case CardPlacedEvent placed:
                        // Khối đôi: 2 lá hạ xuống CÙNG LÚC (spec 3.1 bước 3) → lá ① không chờ
                        if (i + 1 < events.Count && events[i + 1] is CardPlacedEvent) StartCoroutine(PlayPlaced(placed));
                        else yield return PlayPlaced(placed);
                        break;

                    case PairSecondResolveEvent second:
                        yield return PlaySecondResolve(second);
                        break;

                    case MergeStartedEvent merge:
                        lastAnchor = merge.Anchor;
                        yield return PlayMerge(merge);
                        break;

                    case ChainStepEvent chain:
                        PlayCombo(chain.Step, lastAnchor);
                        break;

                    case CardCreatedEvent created:
                    {
                        // ♥: lá bật ra ở rank thường (R+1) trước, HeartLeap sẽ cho nó nhảy tiếp
                        // ♦: chữ điểm do màn "Mưa kim cương" lo (đếm 150 → 450 rồi bay vào HUD)
                        GameEvent next = i + 1 < events.Count ? events[i + 1] : null;
                        lastCreatedScore = created.ScoreGained;
                        _turnCreated.Add((created.Cell, created.Card));
                        yield return PlayCreated(created, next as HeartLeapEvent, showScore: !(next is DiamondBonusEvent));
                        break;
                    }

                    case DiamondBonusEvent diamond:
                        _turnSuits.Add((Suit.Diamond, diamond.Cell));
                        _turnDiamond = true;
                        yield return PlayDiamond(diamond, lastCreatedScore);
                        break;

                    case HeartLeapEvent heart:
                        _turnSuits.Add((Suit.Heart, heart.Cell));
                        yield return PlayHeartLeap(heart);
                        break;

                    case ClubSpawnEvent club:
                        _turnSuits.Add((Suit.Club, club.Origin));
                        if (club.SpawnCell.HasValue && club.Card != null) _turnCreated.Add((club.SpawnCell.Value, club.Card));
                        yield return PlayClubSpawn(club);
                        break;

                    case SpadeClearEvent spade:
                        _turnSuits.Add((Suit.Spade, spade.Center));
                        yield return PlaySpadeClear(spade); // đá bị ♠ đánh vỡ đúng lúc nổ (xem _spadeStones)
                        yield return WaitBlockers();
                        break;

                    case AceCreatedEvent ace:
                        _turnAces.Add(ace.Cell);
                        yield return PlayAce(ace);
                        break;

                    case CardFlippedEvent flipped: // bước E2: lá úp lật (lá kề cùng lúc lật song song)
                        _turnFlips.Add((flipped.Cell, flipped.Card));
                        StartBlocker(PlayFlip(flipped));
                        break;

                    case BombDefusedEvent defused: // bước E5: gỡ bom (merge / ♠)
                        _turnBombs.Add(defused.Cell);
                        PlayBombDefused(defused.Cell);
                        break;

                    case BombTickEvent tick: // bước E5: cuối lượt mọi bom −1
                        yield return PlayBombTick(tick);
                        break;

                    case BombExplodedEvent boom: // bước E5: bom về 0 → thua (popup do GameBootstrap mở)
                        yield return PlayBombExploded(boom);
                        break;

                    case SigilConsumedEvent sigil: // bước E4: ấn sáng bừng rồi tắt, hiệu ứng chất của ấn chạy ngay sau
                    {
                        _turnSigils.Add((sigil.Cell, sigil.Suit));
                        CellView sc = boardView.GetCell(sigil.Cell);
                        AudioService.PlayOr(SfxId.SigilTrigger, 1f, 1f, false, SfxId.Unlock, 1f, 0.6f); // bước E7
                        if (sc != null)
                        {
                            StartCoroutine(sc.PlaySigilConsume(Scaled(0.45f)));
                            if (fxTheme != null && fxTheme.ring != null)
                                StartCoroutine(Fx.Ring(fxTheme.ring, sc.CenterWorld, CellView.SigilColor(sigil.Suit),
                                    boardView.CellSize * 0.5f, boardView.CellSize * 1.8f, Scaled(0.4f)));
                        }
                        yield return Tween.Delay(Scaled(0.2f));
                        break;
                    }

                    case IceCrackedEvent crack: // bước E3: băng nứt 1 lớp (còn băng)
                        StartBlocker(PlayIceCrack(crack));
                        break;

                    case IceThawedEvent thaw: // bước E3: tan hẳn → có thể merge nối tiếp ngay sau
                        _turnThaws.Add(thaw.Cell);
                        StartBlocker(PlayIceThaw(thaw));
                        break;

                    case StoneHitEvent stoneHit: // bước E1
                        if (stoneHit.BySpade) _spadeStones.Add(PlayStoneHit(stoneHit)); // chờ ♠ nổ mới vỡ
                        else StartBlocker(PlayStoneHit(stoneHit));
                        break;

                    case StoneBrokenEvent stoneBroken: // bước E1
                        _turnStones.Add(stoneBroken.Cell);
                        if (stoneBroken.BySpade) _spadeStones.Add(PlayStoneBroken(stoneBroken));
                        else StartBlocker(PlayStoneBroken(stoneBroken));
                        break;

                    case ScoreChangedEvent score:
                        hudView.AnimateScore(score.OldScore, score.NewScore, Scaled(scoreCountDuration), savedBest);
                        break;

                    case CardsDrawnEvent drawn:
                        yield return PlayDrawn(drawn);
                        if (levelHud != null) levelHud.TakeFromDeck(drawn.NextPiece?.Count ?? 0);
                        break;

                    case GoalProgressEvent goal:
                        if (levelHud != null) StartCoroutine(PlayGoal(goal, lastAnchor)); // song song, không bắt lượt chờ
                        break;

                    case LevelWonEvent _:
                        won = true;
                        break;

                    // GameOverEvent: GameBootstrap xử lý (chờ GameOverDelay rồi hiện popup)
                }

                // 13/12 (bạn chốt "chất trước, vật cản sau"): đá / băng / lá úp quanh lá mới phản ứng CÙNG LÚC,
                // và chờ cả đợt xong rồi mới sang sự kiện kế (điểm, bước ghép nối tiếp) — không còn chồng lên nhau.
                if (IsBlockerReaction(e) && !(i + 1 < events.Count && IsBlockerReaction(events[i + 1])))
                    yield return WaitBlockers();
            }

            FlushSpadeStones(); // phòng hờ: đá ♠ chưa được phát (không có SpadeClearEvent theo sau)
            yield return WaitBlockers();

            // Lượt thắng: chờ bản sao bay tới ô mục tiêu + dấu ✓ đóng xong rồi mới hiện popup Hoàn thành
            if (won && _goalFlights > 0)
            {
                while (_goalFlights > 0) yield return null;
                yield return Tween.Delay(Scaled(0.3f));
            }
            EndPlaying();
        }

        /// <summary>Hết lượt: tắt lớp bắt chạm, về tốc độ thường.</summary>
        private void EndPlaying()
        {
            if (fastForwardCatcher != null && !_introRunning) fastForwardCatcher.SetActive(false);
            EndFastForward();
            IsPlaying = false;
        }

        /// <summary>Huỷ mọi animation đang chạy + dọn lá bay / chữ nổi (vd khi PLAY AGAIN).</summary>
        public void StopAll()
        {
            FinishIntro();
            StopAllCoroutines();
            _blockerAnims = 0;
            _spadeStones.Clear();
            foreach (GameObject go in _spawned)
                if (go != null) Destroy(go);
            _spawned.Clear();
            foreach (CellView c in _zoned)
                if (c != null) c.SetZone(CellZone.None);
            _zoned.Clear();
            _fx?.Clear();
            _shake?.Stop();
            _goalFlights = 0;
            if (levelHud != null) levelHud.ReleaseGoals(); // lần Sync sau vẽ đúng số từ Core
            EndHitStop();
            RestoreMoved();
            EndPlaying();
        }

        private void OnDisable()
        {
            FinishIntro(); // bước V1: tắt giữa màn vào level → khung HUD vẫn về đúng chỗ
            // Không bao giờ để game kẹt ở Time.timeScale = 0 (khựng hình) / 3 (tua nhanh) hay khung bị lệch (rung)
            EndHitStop();
            EndFastForward();
            _shake?.Stop();
        }

    }
}

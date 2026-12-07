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
    public partial class EventPlayer
    {
        // ------------------------------------------------------------------ Đầu / cuối level (Animation phần 4)

        /// <summary>
        /// Màn vào level (≈1,2s; Endless ≈0,85s, không có LEVEL N). Gọi SAU khi bàn / tay / HUD đã vẽ đúng trạng thái đầu ván.
        /// Ô bàn hiện theo làn sóng chéo → lá có sẵn rơi xuống ô → khung LEVEL N + MỤC TIÊU hiện giữa màn rồi bay lên chỗ cũ
        /// → lá trên tay + UP NEXT bật ra. Chạm màn hình = bỏ qua (nhảy tới trạng thái cuối).
        /// </summary>
        public IEnumerator PlayIntro(bool level)
        {
            FinishIntro();
            var cells = new List<(RectTransform cell, RectTransform card, Vector2 cardHome, int diag)>();
            foreach (CellView c in boardView.Cells)
            {
                if (c == null) continue;
                RectTransform card = c.CardView.Card != null ? (RectTransform)c.CardView.transform : null;
                cells.Add((c.RectTransform, card, card != null ? card.anchoredPosition : Vector2.zero, c.Pos.Row + c.Pos.Col));
            }

            // Bước V1 (01/12): khung LEVEL N + MỤC TIÊU tính theo toạ độ TRONG KHUNG CHA, điểm giữa màn tính lại mỗi frame
            // → canvas / khung an toàn (SafeAreaFrame) co giãn ở frame đầu scene không còn làm 2 khung đáp sai chỗ.
            Canvas.ForceUpdateCanvases();
            var panels = new List<IntroPanel>();
            if (level && levelHud != null && fxLayer != null)
            {
                AddIntroPanel(panels, levelHud.TitlePanel, new Vector3(0f, 60f, 0f), 1.6f);
                AddIntroPanel(panels, levelHud.ObjectivePanel, new Vector3(0f, -30f, 0f), 1.3f);
            }

            float handStart = level ? 0.9f : 0.55f;
            void Apply(float t)
            {
                foreach ((RectTransform cell, RectTransform card, Vector2 cardHome, int diag) in cells)
                {
                    float k = Mathf.Clamp01((t - 0.04f * diag) / 0.2f);
                    if (cell != null) cell.localScale = Vector3.one * (k <= 0f ? 0f : Ease.OutBack(k));
                    if (card == null) continue;
                    float kc = Mathf.Clamp01((t - 0.3f - 0.03f * diag) / 0.2f);
                    card.localScale = Vector3.one * (kc <= 0f ? 0f : Mathf.Lerp(1.15f, 1f, kc));
                    card.anchoredPosition = cardHome + new Vector2(0f, 60f * (1f - Ease.OutCubic(kc)));
                }
                foreach (IntroPanel p in panels)
                {
                    float a = Mathf.Clamp01((t - 0.1f) / 0.2f);
                    float fly = Ease.OutCubic(Mathf.Clamp01((t - 0.65f) / 0.3f));
                    p.Apply(fxLayer, a, fly);
                }
                float kh = Mathf.Clamp01((t - handStart) / 0.25f);
                handView.SetAppear(kh <= 0f ? 0f : Ease.OutBack(kh));
                float kn = Mathf.Clamp01((t - handStart - 0.05f) / 0.25f);
                hudView.SetNextAppear(kn <= 0f ? 0f : Ease.OutBack(kn));
            }

            _introApply = Apply;
            _introTotal = level ? introDuration : introEndlessDuration;
            _introRunning = true;
            _skipIntro = false;
            if (fastForwardCatcher != null) fastForwardCatcher.SetActive(true);

            float time = 0f;
            Apply(0f);
            while (time < _introTotal && !_skipIntro)
            {
                yield return null;
                time += Time.deltaTime * Mathf.Max(0.01f, speed);
                Apply(Mathf.Min(time, _introTotal));
            }
            FinishIntro();
        }

        /// <summary>Khung HUD bay từ giữa màn (lệch <paramref name="offset"/> so với tâm lớp FX, phóng <paramref name="scale"/>) về chỗ cũ.</summary>
        private static void AddIntroPanel(List<IntroPanel> panels, RectTransform rt, Vector3 offset, float scale)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt); // khung co theo chữ (ContentSizeFitter) → đúng cỡ trước khi tính tâm
            CanvasGroup group = rt.GetComponent<CanvasGroup>();
            if (group == null) group = rt.gameObject.AddComponent<CanvasGroup>();
            panels.Add(new IntroPanel(rt, group, offset, scale));
        }

        /// <summary>
        /// Bước V1: 1 khung HUD trong màn vào level. "Chỗ cũ" lưu bằng anchoredPosition (không phụ thuộc cỡ màn / tỉ lệ canvas);
        /// mỗi frame đặt lại chỗ cũ, đọc vị trí hiện tại trong khung cha, rồi mới nội suy từ giữa màn → chỗ cũ.
        /// fly = 1 → trả nguyên anchoredPosition, cỡ, độ trong suốt = 1.
        /// </summary>
        private sealed class IntroPanel
        {
            private readonly RectTransform _rt;
            private readonly CanvasGroup _group;
            private readonly Vector2 _homeAnchored;
            private readonly Vector3 _homeScale;
            private readonly Vector3 _offset;
            private readonly float _scale;

            public IntroPanel(RectTransform rt, CanvasGroup group, Vector3 offset, float scale)
            {
                _rt = rt;
                _group = group;
                _homeAnchored = rt.anchoredPosition;
                _homeScale = rt.localScale;
                _offset = offset;
                _scale = scale;
            }

            public void Apply(RectTransform fxLayer, float alpha, float fly)
            {
                if (_rt == null) return;
                if (_group != null) _group.alpha = alpha;
                float pop = alpha < 1f ? Mathf.LerpUnclamped(0.7f, 1f, Ease.OutBack(alpha)) : 1f;
                _rt.anchoredPosition = _homeAnchored;
                if (fly >= 1f || fxLayer == null || !(_rt.parent is RectTransform parent))
                {
                    _rt.localScale = _homeScale * pop;
                    return;
                }
                Vector3 home = _rt.localPosition;
                Vector3 target = parent.InverseTransformPoint(fxLayer.TransformPoint((Vector3)fxLayer.rect.center + _offset));
                float k = Mathf.Lerp(_scale, 1f, fly);
                // tâm khung (khung neo góc trên-trái) nằm đúng điểm giữa màn lúc phóng _scale
                Vector3 start = target - Vector3.Scale((Vector3)_rt.rect.center, _homeScale) * _scale;
                _rt.localScale = _homeScale * (k * pop);
                _rt.localPosition = Vector3.Lerp(start, home, fly);
            }
        }

        /// <summary>Kết thúc màn vào level ngay (bỏ qua / huỷ): mọi thứ về đúng trạng thái cuối.</summary>
        private void FinishIntro()
        {
            if (!_introRunning) return;
            _introRunning = false;
            _introApply?.Invoke(_introTotal);
            _introApply = null;
            if (fastForwardCatcher != null && !IsPlaying) fastForwardCatcher.SetActive(false);
        }

        /// <summary>
        /// Màn thắng (trước popup Hoàn thành): chữ HOÀN THÀNH! đóng dấu giữa bàn, tia sáng xanh ngọc xoay phía sau,
        /// pháo giấy rơi từ mép trên xuống (GIẢM BỚT: một nửa).
        /// </summary>
        public IEnumerator PlayWin()
        {
            var board = (RectTransform)boardView.transform;
            Vector3 center = board.TransformPoint(board.rect.center);
            Image rays = fxTheme != null && fxTheme.rays != null ? Fx.Spawn(fxTheme.rays, center, 420f, GoalDoneColor, "WinRays") : null;
            RectTransform text = MakeShadowText(Loc.Get("complete.done"), center, winTextSize, GoalDoneColor);
            var group = text.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            AudioService.Play(SfxId.Win, vary: false);
            Haptics.Pulse(); // bước B4: rung khi thắng

            if (fxTheme != null && fxTheme.flash != null && fxLayer != null)
            {
                Rect r = fxLayer.rect;
                foreach (float x in new[] { 0.2f, 0.5f, 0.8f })
                {
                    Vector3 from = fxLayer.TransformPoint(new Vector3(Mathf.Lerp(r.xMin, r.xMax, x), r.yMax - 30f, 0f));
                    UiParticles.BurstSettings c = Spray(Mathf.Max(1, confettiCount / 2), 8f, 12f, 60f, 240f, 260f, 1.8f, 270f, 80f, 540f);
                    c.Aspect = 1.6f;
                    c.Palette = ConfettiColors;
                    Fx.Burst(fxTheme.flash, from, Color.white, c);
                }
            }

            yield return Tween.Run(Scaled(winDuration), k =>
            {
                if (text != null)
                {
                    float sc = k < 0.25f ? Mathf.Lerp(0f, 1.4f, Ease.OutCubic(k / 0.25f))
                             : k < 0.4f ? Mathf.Lerp(1.4f, 1f, (k - 0.25f) / 0.15f) : 1f;
                    text.localScale = Vector3.one * sc;
                    group.alpha = k < 0.8f ? 1f : 1f - (k - 0.8f) / 0.2f;
                }
                if (rays != null)
                {
                    SetAlpha(rays, 0.6f * (k < 0.2f ? k / 0.2f : k > 0.8f ? (1f - k) / 0.2f : 1f));
                    rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -40f * k);
                }
            });
            if (text != null) Despawn(text.gameObject);
            if (rays != null) Fx.Despawn(rays.gameObject);
        }

        /// <summary>
        /// Màn thua (trước popup thua): các lá trên bàn rung nhẹ (GIẢM BỚT: bỏ), rồi bàn tối dần. Lớp tối ở lại tới khi
        /// chơi lại / đổi màn (StopAll dọn).
        /// </summary>
        public IEnumerator PlayLose()
        {
            AudioService.Play(SfxId.Lose, vary: false);
            Haptics.Pulse(); // bước B4: rung khi thua
            if (!FxSettings.Reduced)
            {
                var cards = new List<RectTransform>();
                foreach (CellView c in boardView.Cells)
                {
                    if (c == null || c.CardView.Card == null) continue;
                    var rt = (RectTransform)c.CardView.transform;
                    Remember(rt);
                    cards.Add(rt);
                }
                yield return Tween.Run(Scaled(loseShakeDuration), k =>
                {
                    foreach (RectTransform rt in cards)
                        if (rt != null && _moved.TryGetValue(rt, out var home))
                            rt.anchoredPosition = home.pos + Random.insideUnitCircle * (4f * (1f - k));
                });
                RestoreMoved();
            }

            if (fxTheme == null || fxTheme.flash == null || fxLayer == null) yield break;
            var board = (RectTransform)boardView.transform;
            Image dim = Fx.Spawn(fxTheme.flash, board.TransformPoint(board.rect.center), 0f, DimColor, "LoseDim");
            dim.type = Image.Type.Sliced;
            float toFx = fxLayer.lossyScale.x > 0f ? board.lossyScale.x / fxLayer.lossyScale.x : 1f;
            dim.rectTransform.sizeDelta = board.rect.size * toFx;
            yield return Tween.Run(Scaled(loseDimDuration), k => SetAlpha(dim, loseDimAlpha * k));
        }

        /// <summary>
        /// Bước C1: hồi sinh sau khi xem quảng cáo (Core đã đổi state; GameBootstrap vẽ lại sau khi xong).
        /// Bàn đầy → các lá bị bỏ vỡ tan (tia vàng + bay đi như ♠, không có điểm) · khối đôi hết chỗ → lá ② mờ dần bay lên,
        /// lá ① ở lại · hết bài → BỘ BÀI nảy +5, rồi rút lá như thường. Âm: MỞ KHÓA (hồi sinh) + ♠ (lá vỡ) + rút lá.
        /// </summary>
        /// <param name="before">Piece trên tay lúc thua (để biết chỗ lá ② trong khối đôi).</param>
        public IEnumerator PlayRevive(ReviveEvent revive, Piece before)
        {
            AudioService.Play(SfxId.Unlock, vary: false);
            Haptics.Pulse();

            if (revive.DefusedBombs.Count > 0) // bước E5: bom tắt, thành lá thường
            {
                _turnBombs.Clear();
                foreach (CellPos p in revive.DefusedBombs)
                {
                    CellView cell = boardView.GetCell(p);
                    if (cell == null || cell.CardView == null) continue;
                    _turnBombs.Add(p);
                    RectTransform rt = cell.CardView.BombRect;
                    PlayBombDefused(p);
                    if (rt != null)
                    {
                        CardView view = cell.CardView;
                        StartCoroutine(Tween.Run(Scaled(0.3f), k =>
                        {
                            if (rt != null) rt.localScale = Vector3.one * Mathf.Lerp(1f, 1.6f, k);
                        }, null));
                        StartCoroutine(HideBombAfter(view, Scaled(0.3f)));
                    }
                }
                yield return Tween.Delay(Scaled(0.4f));
                foreach (GoalProgressEvent g in revive.GoalChanges)
                    if (levelHud != null) StartCoroutine(PlayGoal(g, revive.DefusedBombs[0]));
                if (revive.Won)
                {
                    while (_goalFlights > 0) yield return null;
                    yield return Tween.Delay(Scaled(0.3f));
                }
            }

            if (revive.RemovedCells.Count > 0)
            {
                PlaySuitSfx(SfxId.Spade, null, startAt: SpadeSfxLead); // hồi sinh: lá bay đi ngay → bỏ đoạn gom lực
                float flyTime = Scaled(spadeBlastDuration);
                foreach (CellPos p in revive.RemovedCells)
                {
                    CellView cell = boardView.GetCell(p);
                    if (cell == null || cell.CardView.Card == null) continue;
                    CardView flyer = SpawnCard(cell.CardView.Card, cell.CenterWorld, cell.RectTransform.rect.width, false);
                    cell.ShowCard(null);
                    if (fxTheme != null && fxTheme.spark != null)
                        Fx.Burst(fxTheme.spark, cell.CenterWorld, GoldColor, Spray(8, 14f, 26f, 160f, 320f, 200f, 0.5f));
                    StartCoroutine(FlyAway(flyer, Quaternion.Euler(0f, 0f, Random.Range(-35f, 35f)) * Vector3.up, flyTime));
                }
                if (screenShake) Shaker.Shake(shakeLight, Scaled(shakeDuration));
                yield return Tween.Delay(flyTime);
            }

            if (revive.SplitPair && before != null && before.IsPair)
            {
                int index = ReferenceEquals(before.Second, before.Cards[0]) ? 0 : 1;
                Vector3 at = handView.HomeCardCenterWorld(before, index);
                CardView flyer = SpawnCard(revive.DroppedCard, at, handView.CardSizeFor(before), false);
                handView.SetCurrent(revive.CurrentPiece);
                if (fxTheme != null && fxTheme.spark != null)
                    Fx.Burst(fxTheme.spark, at, GoldColor, Spray(6, 12f, 22f, 120f, 260f, 150f, 0.45f));
                yield return FlyAway(flyer, Vector3.up, Scaled(spadeBlastDuration));
            }

            if (revive.AddedCards > 0 && revive.CurrentPiece != null)
            {
                if (levelHud != null)
                {
                    levelHud.SetDeck(levelHud.Deck + revive.AddedCards, animate: true);
                    yield return Tween.Delay(Scaled(0.3f));
                    hudView.SetNext(revive.CurrentPiece);
                    levelHud.TakeFromDeck(revive.CurrentPiece.Count);
                }
                yield return PlayDrawn(new CardsDrawnEvent(revive.CurrentPiece, revive.NextPiece));
                if (levelHud != null) levelHud.TakeFromDeck(revive.NextPiece?.Count ?? 0);
            }
        }

        private static IEnumerator HideBombAfter(CardView view, float delay)
        {
            yield return Tween.Delay(delay);
            if (view != null) view.ShowBomb(null);
        }

    }
}

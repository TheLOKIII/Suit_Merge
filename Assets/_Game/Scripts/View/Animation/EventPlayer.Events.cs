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
        // ------------------------------------------------------------------ Từng sự kiện

        /// <summary>
        /// Animation phần 2: lá trượt từ chỗ ngón tay thả vào giữa ô (thẳng lại, bóng hạ xuống) → chạm bàn ÉP dẹt 1,18×0,85
        /// kèm bụi sáng toả 2 bên → bật GIÃN 0,92×1,08 → về 1. Lá không đến từ tay (không có vị trí thả) thì bỏ bước trượt.
        /// </summary>
        private IEnumerator PlayPlaced(CardPlacedEvent placed)
        {
            bool fromHand = handView.TakeDropPose(placed.Card, out Vector3 dropWorld, out float dropWorldSize, out float dropRot);
            handView.HideCard();
            CellView cell = boardView.GetCell(placed.Cell);
            if (cell == null) yield break;

            if (fromHand && fxLayer != null && flyingCardPrefab != null && placeSlideDuration > 0f)
            {
                float cellSize = CellSize(placed.Cell);
                float fromSize = fxLayer.lossyScale.x > 0f ? dropWorldSize / fxLayer.lossyScale.x : cellSize;
                Vector3 target = cell.CenterWorld;
                CardView flyer = SpawnCard(placed.Card, dropWorld, fromSize, shadow: true);
                var rt = (RectTransform)flyer.transform;
                yield return Tween.Run(Scaled(placeSlideDuration), k =>
                {
                    if (flyer == null) return;
                    rt.position = Vector3.LerpUnclamped(dropWorld, target, k);
                    rt.sizeDelta = Vector2.one * Mathf.Lerp(fromSize, cellSize, k);
                    rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(dropRot, 0f, k));
                    flyer.ApplyLayout();
                    flyer.SetLift(1f - k);
                }, Ease.OutQuad);
                Despawn(flyer.gameObject);
            }

            cell.ShowCard(placed.Card);
            Transform card = cell.CardView.transform;
            PlaceDust(cell);
            AudioService.Play(SfxId.Place);
            var squash = new Vector2(1.18f, 0.85f);
            var stretch = new Vector2(0.92f, 1.08f);
            yield return Tween.Run(Scaled(placeSquashDuration), k =>
            {
                if (card == null) return;
                Vector2 v = k < 0.4f
                    ? Vector2.LerpUnclamped(squash, stretch, Ease.OutQuad(k / 0.4f))
                    : Vector2.LerpUnclamped(stretch, Vector2.one, Ease.OutBack((k - 0.4f) / 0.6f));
                card.localScale = new Vector3(v.x, v.y, 1f);
            });
            if (card != null) card.localScale = Vector3.one;
        }

        /// <summary>6 hạt bụi sáng toả lên 2 bên từ đáy ô rồi rơi (GIẢM BỚT: còn một nửa).</summary>
        private void PlaceDust(CellView cell)
        {
            if (fxTheme == null || fxTheme.spark == null || cell == null) return;
            RectTransform rt = cell.RectTransform;
            Vector3 bottom = rt.TransformPoint(rt.rect.center + new Vector2(0f, -rt.rect.height * 0.42f));
            Fx.Burst(fxTheme.spark, bottom, DustColor, Spray(6, 10f, 18f, 140f, 260f, 420f, 0.35f, 90f, 150f));
        }

        private IEnumerator PlayMerge(MergeStartedEvent merge)
        {
            CellView anchor = boardView.GetCell(merge.Anchor);
            if (anchor == null) yield break;
            Vector3 target = anchor.CenterWorld;

            // Ace (Animation phần 3): nhớ lá của nhóm (K) để màn Ace cho nó bay lên
            _lastMergeCard = anchor.CardView.Card;

            var flyers = new List<CardView>();
            foreach (CellPos p in merge.Group)
            {
                if (p == merge.Anchor) continue;
                CellView cell = boardView.GetCell(p);
                if (cell == null || cell.CardView.Card == null) continue;
                if (_lastMergeCard == null) _lastMergeCard = cell.CardView.Card;
                CardView flyer = SpawnCard(cell.CardView.Card, cell.CenterWorld, cell.RectTransform.rect.width, false);
                cell.ShowCard(null);
                flyers.Add(flyer);
                StartCoroutine(MergeFly(flyer, cell.CenterWorld, target, cell.RectTransform.rect.width));
            }

            yield return Tween.Delay(Scaled(mergeFlyDuration));
            foreach (CardView f in flyers)
                if (f != null) Despawn(f.gameObject);
            anchor.ShowCard(null); // lá neo cũng bị "nuốt" — lá mới sẽ bật ra ở đây
            MergeFlash(target, anchor.RectTransform.rect.width);
            AudioService.Play(SfxId.Merge);
        }

        /// <summary>
        /// Animation phần 3: lá bay CONG về ô neo (nhanh dần), thu nhỏ còn <see cref="mergeEndScale"/>, để lại 3 bóng mờ phía sau.
        /// Mọi lá cong cùng một chiều → trông như cuộn xoáy về ô neo.
        /// </summary>
        private IEnumerator MergeFly(CardView flyer, Vector3 from, Vector3 to, float size)
        {
            Vector3 d = to - from;
            Vector3 control = (from + to) * 0.5f + new Vector3(-d.y, d.x, 0f) * mergeCurve;
            var rt = (RectTransform)flyer.transform;
            float duration = Scaled(mergeFlyDuration);
            StartCoroutine(GhostTrail(flyer, size, duration));
            yield return Tween.Run(duration, k =>
            {
                if (rt == null) return;
                rt.position = Tween.Bezier(from, control, to, k);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, mergeEndScale, k);
            }, Ease.InCubic);
        }

        /// <summary>Bóng mờ của lá đang bay: cứ 1/4 quãng bay để lại 1 bản sao mờ, tắt dần trong 0,15s.</summary>
        private IEnumerator GhostTrail(CardView flyer, float size, float duration)
        {
            float interval = duration / 4f;
            for (int i = 0; i < 3; i++)
            {
                yield return Tween.Delay(interval);
                if (flyer == null || flyer.Card == null) yield break;
                CardView ghost = SpawnCard(flyer.Card, flyer.transform.position, size * flyer.transform.localScale.x, false);
                var group = ghost.gameObject.AddComponent<CanvasGroup>();
                group.blocksRaycasts = false;
                ghost.transform.SetSiblingIndex(flyer.transform.GetSiblingIndex()); // dưới lá thật
                StartCoroutine(FadeAndDespawn(group, 0.45f, Scaled(0.15f)));
            }
        }

        /// <summary>
        /// Bước Âm thanh: âm 4 chất lấy từ bảng âm (SfxTheme); bảng âm không có ô đó thì dùng ô cũ trong FxTheme.
        /// </summary>
        private void PlaySuitSfx(SfxId id, AudioClip fallback, float pitch = 1f, float startAt = 0f)
        {
            if (AudioService.Has(id)) AudioService.Play(id, pitch, vary: false, startAt: startAt);
            else if (fallback != null && fxTheme != null) Sfx.Play(fallback, fxTheme.volume, pitch);
        }

        /// <summary>Lá rank này là lá đầu của một bậc mặt bài mới (6 = bậc 2, J = bậc 3; khớp <c>CardTheme.GetFace</c>).</summary>
        private static bool EntersTier(Rank rank) => rank == Rank.Six || rank == Rank.Jack;

        private IEnumerator FadeAndDespawn(CanvasGroup group, float from, float duration)
        {
            yield return Tween.Fade(group, from, 0f, duration);
            if (group != null) Despawn(group.gameObject);
        }

        /// <summary>Lóe trắng ở ô neo lúc các lá gộp lại (GIẢM BỚT: nhạt bớt).</summary>
        private void MergeFlash(Vector3 center, float size)
        {
            if (fxTheme == null || fxTheme.glow == null) return;
            var c = new Color(1f, 1f, 1f, FxSettings.Reduced ? 0.5f : 0.95f);
            Image img = Fx.Spawn(fxTheme.glow, center, size * 2.2f, c, "MergeFlash");
            StartCoroutine(Fx.FlashImage(img, c, Scaled(mergeFlashDuration)));
        }

        private IEnumerator PlayCreated(CardCreatedEvent created, HeartLeapEvent leap, bool showScore)
        {
            CellView cell = boardView.GetCell(created.Cell);
            if (cell == null) yield break;
            Card shown = created.Card;
            if (leap != null && leap.Cell == created.Cell && leap.Leap > 1)
                shown = new Card(leap.FromRank.Next(), created.Card.Suit);
            cell.ShowCard(shown);
            CreatedRing(cell, created.Card);
            AudioService.Play(SfxId.Create);
            if (EntersTier(shown.Rank)) AudioService.Play(SfxId.TierUp, vary: false); // bước Âm thanh: lá lên bậc mới
            if (showScore)
                StartCoroutine(FloatText("+" + created.ScoreGained, cell.CenterWorld, scoreTextSize, ScoreTextColor,
                    Scaled(scoreTextDuration), popScale: 1f, startOffset: 0f));
            yield return Tween.Scale(cell.CardView.transform, Vector3.zero, Vector3.one, Scaled(createPopDuration), Ease.OutBack);
            yield return Tween.Delay(Scaled(chainPause));
        }

        /// <summary>Lá mới bật ra: vòng sáng trắng toả; rank ≥ J: vòng VÀNG to hơn + tia lấp lánh.</summary>
        private void CreatedRing(CellView cell, Card card)
        {
            if (fxTheme == null || fxTheme.ring == null || card == null) return;
            float size = cell.RectTransform.rect.width;
            bool high = card.Rank >= Rank.Jack;
            Color color = high ? GoldColor : new Color(1f, 1f, 1f, 0.8f);
            StartCoroutine(Fx.Ring(fxTheme.ring, cell.CenterWorld, color, size, size * (high ? 2.2f : 1.7f), Scaled(createRingDuration)));
            if (high && fxTheme.spark != null)
                Fx.Burst(fxTheme.spark, cell.CenterWorld, GoldColor, Spray(8, 14f, 26f, 160f, 320f, 200f, 0.5f));
        }

        /// <summary>
        /// COMBO ×k leo thang: k = 2 như cũ · k = 3 chữ to 1,2 + khung bàn chớp xanh ngọc + rung nhẹ ·
        /// k ≥ 4 chữ VÀNG to 1,5 (k ≥ 5: 1,65) + tia lấp lánh + chớp vàng + rung mạnh hơn.
        /// </summary>
        private void PlayCombo(int step, CellPos anchor)
        {
            Vector3 at = boardView.CellCenterWorld(anchor);
            int level = Mathf.Min(step, 5);
            AudioService.Play(SfxId.Combo, pitch: 1f + 0.12f * (Mathf.Min(step, 7) - 2), vary: false);
            if (step >= 3) Haptics.Pulse(); // bước B4: rung từ COMBO ×3
            float scale = level <= 2 ? 1f : level == 3 ? 1.2f : level == 4 ? 1.5f : 1.65f;
            Color color = level >= 4 ? GoldColor : ComboColor;
            // Bước 4.5: chữ Figma "COMBO ×k!" có bóng; FxTheme cũ → chữ cũ
            if (HasFigmaBadges)
                StartCoroutine(Float(MakeShadowText(Loc.Format("fx.combo", step), at, comboBadgeSize * scale, color),
                    Scaled(comboDuration), popScale: 1.4f, startOffset: 30f));
            else
                StartCoroutine(FloatText($"Combo ×{step}", at, comboTextSize * scale, GoldColor, Scaled(comboDuration),
                    popScale: 1.4f, startOffset: 30f));
            if (level < 3) return;
            BoardFlash(color);
            if (screenShake) Shaker.Shake(shakeLight * (level - 2), Scaled(shakeDuration));
            if (level >= 4 && fxTheme != null)
            {
                Vector3 text = at + fxLayer.TransformVector(new Vector3(0f, 40f, 0f));
                Fx.Burst(fxTheme.spark, text, GoldColor, Spray(10, 16f, 30f, 220f, 420f, 150f, 0.6f));
            }
        }

        /// <summary>
        /// Animation phần 3 — màn Ace (~1,2s): nền tối dần, lá K bay lên phóng 1,35 trước tia sáng vàng xoay →
        /// NỔ: khựng hình, vòng sóng vàng, hạt vàng, pháo giấy, chớp vàng, rung, chữ ACE! → nền sáng lại.
        /// Chưa có ảnh tia sáng (FxTheme.rays) → chữ ACE! như bước 4.5.
        /// </summary>
        private IEnumerator PlayAce(AceCreatedEvent ace)
        {
            if (fxTheme == null || fxTheme.rays == null)
            {
                yield return PlayAceSimple(ace);
                yield break;
            }

            CellView cell = boardView.GetCell(ace.Cell);
            if (cell != null) cell.ShowCard(null);
            Vector3 center = boardView.CellCenterWorld(ace.Cell);
            float size = CellSize(ace.Cell);
            Vector3 top = center + fxLayer.TransformVector(new Vector3(0f, aceRiseHeight, 0f));

            Image dim = Fx.Spawn(null, fxLayer.TransformPoint(fxLayer.rect.center), 0f, DimColor, "AceDim");
            dim.rectTransform.sizeDelta = fxLayer.rect.size;
            Image rays = Fx.Spawn(fxTheme.rays, top, size * 4.5f, GoldColor, "AceRays");
            Image glow = fxTheme.glow != null ? Fx.Spawn(fxTheme.glow, top, size * 2.6f, GoldColor, "AceGlow") : null;
            CardView king = SpawnCard(_lastMergeCard ?? new Card(Rank.King, Suit.Spade), center, size, shadow: true); // lá K bay lên, lật thành Át ở bước 1b
            var kingRt = (RectTransform)king.transform;
            float spin = 0f;

            void Backdrop(float k)
            {
                SetAlpha(dim, aceDimAlpha * k);
                SetAlpha(rays, 0.8f * k);
                if (glow != null) SetAlpha(glow, 0.9f * k);
                if (rays != null) rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -spin);
            }

            // 1. Bay lên + tụ lực (rung nhẹ ở cuối)
            float rise = Scaled(aceRiseDuration);
            yield return Tween.Run(rise, k =>
            {
                spin = 40f * k;
                Backdrop(k);
                if (kingRt == null) return;
                float jitter = k > 0.7f ? Mathf.Sin(k * 90f) * 3f * (k - 0.7f) / 0.3f : 0f;
                kingRt.position = Vector3.LerpUnclamped(center, top, Ease.OutCubic(k)) + fxLayer.TransformVector(new Vector3(jitter, 0f, 0f));
                kingRt.localScale = Vector3.one * Mathf.LerpUnclamped(1f, 1.35f, Ease.OutBack(k));
            });

            // 1b. (Bạn chốt 13/12) K lật thành lá Át rồi dừng lại cho thấy rõ — trước đây lá Át chưa hề hiện ra đã nổ.
            if (king != null && kingRt != null)
            {
                Card last = _lastMergeCard;
                Suit aceSuit = last != null && !last.IsJoker && last.Suit != Suit.None ? last.Suit : Suit.Spade;
                Vector3 big = kingRt.localScale;
                float half = Scaled(aceFlipDuration) * 0.5f;
                yield return Tween.Run(half, k =>
                {
                    if (kingRt != null) kingRt.localScale = new Vector3(big.x * (1f - Ease.InCubic(k)), big.y, big.z);
                });
                if (king != null) king.SetCard(Card.CreateAceForDisplay(aceSuit));
                AudioService.Play(SfxId.TierUp, vary: false);
                yield return Tween.Run(half, k =>
                {
                    if (kingRt != null) kingRt.localScale = new Vector3(big.x * Ease.OutBack(k), big.y, big.z);
                });
                yield return Tween.Run(Scaled(aceHoldDuration), k =>
                {
                    Backdrop(1f);
                    if (kingRt != null) kingRt.localScale = big * (1f + 0.08f * Mathf.Sin(k * Mathf.PI));
                });
            }

            // 2. NỔ — 14/12 (âm "Bom vàng rực"): file Át có AceSfxLead giây "hút lên" trước tiếng BOOM → phát ngay lúc
            // khựng hình để BOOM rơi đúng lúc nổ; không khựng hình (tắt / GIẢM BỚT) thì bỏ đoạn hút lên.
            // Bỏ tiếng Stamp trước đây phát trùng lúc nổ (làm đục tiếng BOOM).
            bool stops = hitStop && aceHitStop > 0f && !FxSettings.Reduced;
            AudioService.Play(SfxId.Ace, vary: false, startAt: stops ? Mathf.Max(0f, AceSfxLead - aceHitStop) : AceSfxLead);
            if (hitStop) yield return HitStop(aceHitStop);
            if (king != null) Despawn(king.gameObject);
            Haptics.Pulse(); // bước B4: rung khi tạo lá Át
            // 14/12 (bạn chốt mức "Vừa"): giữ cấu trúc cũ, nổ dày hơn — 2 vòng sóng nối nhau, hạt vàng gấp ~2,5 lần
            // (thêm 1 đợt hạt nhỏ bay xa), rung mạnh và lâu hơn.
            if (fxTheme.ring != null)
            {
                StartCoroutine(Fx.Ring(fxTheme.ring, top, GoldColor, size, size * 4.5f, Scaled(0.45f)));
                StartCoroutine(AceSecondRing(top, size));
            }
            if (fxTheme.spark != null)
            {
                Fx.Burst(fxTheme.spark, top, GoldColor, Spray(24, 18f, 38f, 320f, 640f, 250f, 0.75f));
                Fx.Burst(fxTheme.spark, top, GoldColor, Spray(16, 10f, 20f, 520f, 900f, 180f, 0.6f));
            }
            Confetti(top);
            BoardFlash(GoldColor);
            if (screenShake) Shaker.Shake(shakeStrong, Scaled(shakeDuration * 1.5f));
            if (HasFigmaBadges)
                StartCoroutine(Float(MakeAceBadge("+" + Loc.Number(ace.ScoreGained), top), Scaled(aceDuration) * 2f, popScale: 1.6f, startOffset: 0f));
            else
                StartCoroutine(FloatText("+" + ace.ScoreGained.ToString("N0", CultureInfo.InvariantCulture), top, aceTextSize, GoldColor,
                    Scaled(aceDuration) * 2f, popScale: 1.6f, startOffset: 0f));

            // 3. Nền sáng lại, tia sáng tắt dần (vẫn xoay)
            yield return Tween.Run(Scaled(aceAfterDuration), k =>
            {
                spin = 40f + 50f * k;
                Backdrop(1f - k);
            });
            Fx.Despawn(dim.gameObject);
            if (rays != null) Fx.Despawn(rays.gameObject);
            if (glow != null) Fx.Despawn(glow.gameObject);
        }

        /// <summary>14/12: vòng sóng thứ 2 của lúc nổ Át — chậm hơn vòng đầu một nhịp, loang rộng hơn.</summary>
        private IEnumerator AceSecondRing(Vector3 at, float size)
        {
            yield return new WaitForSeconds(Scaled(0.09f));
            if (fxTheme != null && fxTheme.ring != null)
                yield return Fx.Ring(fxTheme.ring, at, GoldColor, size * 1.2f, size * 6f, Scaled(0.55f));
        }

        private static void SetAlpha(Image img, float a)
        {
            if (img == null) return;
            Color c = img.color;
            c.a = a;
            img.color = c;
        }

        /// <summary>Pháo giấy: mảnh chữ nhật 6 màu bung mọi hướng, xoay, rơi chậm (GIẢM BỚT: một nửa).</summary>
        private void Confetti(Vector3 world)
        {
            if (fxTheme == null || fxTheme.flash == null) return;
            UiParticles.BurstSettings s = Spray(confettiCount, 8f, 12f, 300f, 620f, 380f, 1.4f, 90f, 360f, 540f);
            s.Aspect = 1.6f;
            s.Palette = ConfettiColors;
            Fx.Burst(fxTheme.flash, world, Color.white, s);
        }

        /// <summary>
        /// Animation phần 3 — tiến độ mục tiêu: bản sao nhỏ bay cong từ ô nguồn trên bàn vào ô mục tiêu (≤ 3 bản, cách nhau 0,06s).
        /// TẠO LÁ: lá nhỏ · KÍCH HOẠT CHẤT: icon chất · ACE: quầng vàng · ĐIỂM: tia sáng vàng (lượt ♦ thì chữ điểm ♦ đã bay rồi → bỏ).
        /// Tới nơi: số đổi + ô nảy + tia sáng; vừa hoàn thành: dấu ✓ đóng dấu + vòng sóng xanh ngọc. Không có nguồn → đổi số ngay như cũ.
        /// </summary>
        private IEnumerator PlayGoal(GoalProgressEvent e, CellPos lastAnchor)
        {
            GoalData goal = levelHud.GoalAt(e.Index);
            Vector3? targetOrNull = levelHud.GoalIconWorld(e.Index);
            var sources = new List<(Vector3 world, Card card, Sprite sprite, Color color, float size)>();
            if (goal != null && targetOrNull.HasValue && e.NewValue > e.OldValue) CollectGoalSources(goal, e, lastAnchor, sources);
            if (sources.Count == 0)
            {
                levelHud.SetGoalProgress(e.Index, e.NewValue, animate: true);
                if (!e.JustCompleted) AudioService.Play(SfxId.GoalStep);
                if (e.JustCompleted) GoalDone(e.Index, targetOrNull);
                yield break;
            }

            Vector3 target = targetOrNull.Value;
            _goalFlights++;
            levelHud.HoldGoal(e.Index);
            float duration = Scaled(goalFlyDuration);
            var flying = new List<(GameObject go, bool isCard)>();
            for (int i = 0; i < sources.Count; i++)
            {
                (Vector3 from, Card card, Sprite sprite, Color color, float size) = sources[i];
                RectTransform rt = card != null
                    ? (RectTransform)SpawnCard(card, from, size, false).transform
                    : Fx.Spawn(sprite, from, size, color, "GoalFlyer").rectTransform;
                flying.Add((rt.gameObject, card != null));
                StartCoroutine(GoalFly(rt, from, target, size, i * Scaled(0.06f), duration));
            }
            yield return Tween.Delay(duration + (sources.Count - 1) * Scaled(0.06f));

            foreach ((GameObject go, bool isCard) in flying)
            {
                if (go == null) continue;
                if (isCard) Despawn(go);
                else Fx.Despawn(go);
            }
            if (fxTheme != null && fxTheme.spark != null) Fx.Burst(fxTheme.spark, target, GoldColor, Spray(6, 12f, 20f, 100f, 200f, 0f, 0.35f));
            levelHud.SetGoalProgress(e.Index, e.NewValue, animate: true);
            if (!e.JustCompleted) AudioService.Play(SfxId.GoalStep);
            if (e.JustCompleted) GoalDone(e.Index, target);
            _goalFlights = Mathf.Max(0, _goalFlights - 1);
        }

        private IEnumerator GoalFly(RectTransform rt, Vector3 from, Vector3 to, float fromSize, float delay, float duration)
        {
            if (delay > 0f) yield return Tween.Delay(delay);
            Vector3 d = to - from;
            Vector3 control = (from + to) * 0.5f + new Vector3(d.y, -d.x, 0f) * 0.3f;
            const float endSize = 34f;
            yield return Tween.Run(duration, k =>
            {
                if (rt == null) return;
                rt.position = Tween.Bezier(from, control, to, k);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, endSize / Mathf.Max(1f, fromSize), Ease.InCubic(k));
            }, Ease.InOutSine);
        }

        private void GoalDone(int index, Vector3? target)
        {
            levelHud.StampGoal(index);
            AudioService.Play(SfxId.GoalDone, vary: false);
            if (!target.HasValue || fxTheme == null) return;
            if (fxTheme.ring != null) StartCoroutine(Fx.Ring(fxTheme.ring, target.Value, GoalDoneColor, 30f, 120f, Scaled(0.4f)));
            if (fxTheme.spark != null) Fx.Burst(fxTheme.spark, target.Value, GoalDoneColor, Spray(12, 14f, 24f, 140f, 260f, 0f, 0.45f));
        }

        /// <summary>Ô nguồn trên bàn cho mục tiêu <paramref name="goal"/> trong lượt vừa phát (tối đa 3, mới nhất trước).</summary>
        private void CollectGoalSources(GoalData goal, GoalProgressEvent e, CellPos lastAnchor,
            List<(Vector3 world, Card card, Sprite sprite, Color color, float size)> into)
        {
            int want = goal.Type == GoalType.Score ? 1 : Mathf.Clamp(e.NewValue - e.OldValue, 1, 3);
            float cell = boardView.CellSize;
            Sprite glow = fxTheme != null ? fxTheme.glow : null;
            Sprite spark = fxTheme != null ? fxTheme.spark : null;
            var cells = new List<(CellPos pos, Card card, Sprite sprite, Color color)>();
            switch (goal.Type)
            {
                case GoalType.CreateRank:
                    for (int i = _turnCreated.Count - 1; i >= 0; i--)
                        if (_turnCreated[i].card != null && _turnCreated[i].card.Rank >= goal.Rank)
                            cells.Add((_turnCreated[i].cell, _turnCreated[i].card, null, Color.white));
                    // Ace cũng tính cho TẠO LÁ (≥ X) → quầng vàng từ ô Ace
                    for (int i = _turnAces.Count - 1; i >= 0; i--) cells.Add((_turnAces[i], null, glow, GoldColor));
                    break;
                case GoalType.SuitTrigger:
                    for (int i = _turnSuits.Count - 1; i >= 0; i--)
                        if (_turnSuits[i].suit == goal.Suit) cells.Add((_turnSuits[i].cell, null, SuitSprite(goal.Suit), Color.white));
                    break;
                case GoalType.Ace:
                    for (int i = _turnAces.Count - 1; i >= 0; i--) cells.Add((_turnAces[i], null, glow, GoldColor));
                    break;
                case GoalType.Score:
                    if (!_turnDiamond && _turnCreated.Count > 0) cells.Add((lastAnchor, null, spark, GoldColor));
                    break;
                case GoalType.ClearBlocker when goal.Blocker == BlockerType.Stone: // bước E1: mảnh đá bay về ô mục tiêu
                    for (int i = _turnStones.Count - 1; i >= 0; i--) cells.Add((_turnStones[i], null, CellView.StoneSprite(1), Color.white));
                    break;
                case GoalType.ClearBlocker when goal.Blocker == BlockerType.Bomb: // bước E5: huy hiệu bom bay về
                {
                    Sprite bomb = CardTheme.Active != null ? CardTheme.Active.bombNormal : null;
                    for (int i = _turnBombs.Count - 1; i >= 0; i--) cells.Add((_turnBombs[i], null, bomb != null ? bomb : spark, Color.white));
                    break;
                }
                case GoalType.SigilTrigger: // bước E4: icon ấn (màu chất) bay về
                    for (int i = _turnSigils.Count - 1; i >= 0; i--)
                        if (goal.Suit == Suit.None || goal.Suit == _turnSigils[i].suit)
                            cells.Add((_turnSigils[i].cell, null, CellView.SigilGlyph(_turnSigils[i].suit), CellView.SigilColor(_turnSigils[i].suit)));
                    break;
                case GoalType.ClearBlocker when goal.Blocker == BlockerType.Ice: // bước E3: mảnh băng bay về
                {
                    Sprite shard = fxTheme != null && fxTheme.debrisIce != null && fxTheme.debrisIce.Length > 0 ? fxTheme.debrisIce[0] : spark;
                    for (int i = _turnThaws.Count - 1; i >= 0; i--) cells.Add((_turnThaws[i], null, shard, Color.white));
                    break;
                }
                case GoalType.ClearBlocker when goal.Blocker == BlockerType.FaceDown: // bước E2: lá vừa lật (bản nhỏ) bay về
                    for (int i = _turnFlips.Count - 1; i >= 0; i--) cells.Add((_turnFlips[i].cell, _turnFlips[i].card, null, Color.white));
                    break;
            }
            if (cells.Count == 0) return;
            for (int i = 0; i < want; i++)
            {
                (CellPos pos, Card card, Sprite sprite, Color color) = cells[Mathf.Min(i, cells.Count - 1)];
                if (card == null && sprite == null) continue;
                float size = card != null ? cell * 0.55f : cell * 0.6f;
                into.Add((boardView.CellCenterWorld(pos), card, sprite, color, size));
            }
        }

        private IEnumerator PlayAceSimple(AceCreatedEvent ace)
        {
            CellView cell = boardView.GetCell(ace.Cell);
            if (cell != null) cell.ShowCard(null);
            AudioService.Play(SfxId.Ace, vary: false, startAt: AceSfxLead); // 14/12: bản rút gọn cũng có tiếng nổ Át
            // Bước 4.5: Figma "ACE!" vàng + "+100,000" trắng, có bóng chữ; FxTheme cũ → chữ cũ
            if (HasFigmaBadges)
            {
                RectTransform badge = MakeAceBadge("+" + Loc.Number(ace.ScoreGained), boardView.CellCenterWorld(ace.Cell));
                StartCoroutine(Float(badge, Scaled(aceDuration) * 2f, popScale: 1.6f, startOffset: 0f));
            }
            else
            {
                string text = "+" + ace.ScoreGained.ToString("N0", CultureInfo.InvariantCulture);
                StartCoroutine(FloatText(text, boardView.CellCenterWorld(ace.Cell), aceTextSize, GoldColor,
                    Scaled(aceDuration) * 2f, popScale: 1.6f, startOffset: 0f));
            }
            yield return Tween.Delay(Scaled(aceDuration));
        }

        private IEnumerator PlayDrawn(CardsDrawnEvent drawn)
        {
            if (drawn.CurrentPiece != null) AudioService.Play(SfxId.Draw); // Animation phần 5
            if (drawn.CurrentPiece == null)
            {
                handView.SetCurrent(drawn.CurrentPiece);
                hudView.SetNext(drawn.NextPiece);
                yield break;
            }

            // Lá UP NEXT bay xuống khung tay và phóng to thành lá hiện tại
            RectTransform next = hudView.NextCardRect;
            Vector3 from = next.TransformPoint(next.rect.center);
            Vector3 to = handView.HomeCardCenterWorld(drawn.CurrentPiece, 0); // lá đơn: tâm khung (kể cả khi lượt trước là khối đôi)
            float handSize = handView.CardSize;
            float startScale = handSize > 0f ? next.rect.width / handSize : 0.4f;

            if (drawn.CurrentPiece.IsPair)
            {
                yield return FlyPairToHand(drawn.CurrentPiece);
                handView.SetCurrent(drawn.CurrentPiece);
                yield return hudView.PopNext(drawn.NextPiece, Scaled(drawDuration));
                yield break;
            }

            CardView flyer = SpawnCard(drawn.CurrentPiece.First, from, handSize, true);
            flyer.transform.localScale = Vector3.one * startScale;
            hudView.SetNext((Piece)null);

            float d = Scaled(drawDuration);
            StartCoroutine(Tween.Scale(flyer.transform, Vector3.one * startScale, Vector3.one, d, Ease.OutCubic));
            yield return Tween.Move(flyer.transform, from, to, d, Ease.OutCubic);

            Despawn(flyer.gameObject);
            handView.SetCurrent(drawn.CurrentPiece);
            yield return hudView.PopNext(drawn.NextPiece, Scaled(drawDuration));
        }

        /// <summary>
        /// M4.5: khối đôi UP NEXT bay xuống tay — 2 lá nhỏ bay cùng lúc tới đúng chỗ của chúng trong khung khối đôi.
        /// Lá ① (lá trái/trên ở UP NEXT) là lá A hay lá B tuỳ hướng khối.
        /// </summary>
        private IEnumerator FlyPairToHand(Piece piece)
        {
            float handSize = handView.CardSizeFor(piece);
            RectTransform next = hudView.NextCardRect;
            float startScale = handSize > 0f ? next.rect.width / handSize : 0.4f;
            float d = Scaled(drawDuration);
            var flyers = new List<CardView>();
            for (int slot = 0; slot < 2; slot++)
            {
                Card card = slot == 0 ? piece.First : piece.Second;
                int handIndex = ReferenceEquals(card, piece.Cards[0]) ? 0 : 1;
                Vector3 from = hudView.NextCardCenterWorld(slot);
                Vector3 to = handView.HomeCardCenterWorld(piece, handIndex);
                CardView flyer = SpawnCard(card, from, handSize, true);
                flyer.transform.localScale = Vector3.one * startScale;
                flyers.Add(flyer);
                StartCoroutine(Tween.Scale(flyer.transform, Vector3.one * startScale, Vector3.one, d, Ease.OutCubic));
                StartCoroutine(Tween.Move(flyer.transform, from, to, d, Ease.OutCubic));
            }
            hudView.SetNext((Piece)null);
            yield return Tween.Delay(d);
            foreach (CardView f in flyers) Despawn(f.gameObject);
        }

        /// <summary>M4.5: lá ① xử lý xong → lá ② nảy nhẹ báo "tới lượt lá ②" rồi mới merge.</summary>
        private IEnumerator PlaySecondResolve(PairSecondResolveEvent second)
        {
            CellView cell = boardView.GetCell(second.Cell);
            if (cell == null || cell.CardView.Card == null) yield break;
            Transform card = cell.CardView.transform;
            float half = Scaled(placeDuration);
            yield return Tween.Scale(card, Vector3.one, Vector3.one * 1.12f, half, Ease.OutCubic);
            yield return Tween.Scale(card, Vector3.one * 1.12f, Vector3.one, half, Ease.OutCubic);
        }

    }
}

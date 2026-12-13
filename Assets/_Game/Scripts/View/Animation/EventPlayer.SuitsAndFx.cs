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
        // ------------------------------------------------------------------ FX chất — khoảnh khắc chung (bước 1.4b)

        private Color SuitColor(Suit suit) => fxTheme != null ? fxTheme.GetColor(suit) : GoldColor;
        private Sprite SuitSprite(Suit suit) => flyingCardPrefab != null && flyingCardPrefab.Theme != null
            ? flyingCardPrefab.Theme.GetSuitSprite(suit) : null;
        /// <summary>Số hạt theo hệ số Inspector; GIẢM BỚT còn một nửa (ít nhất 1 hạt nếu vốn có hạt).</summary>
        private int Particles(int baseCount)
        {
            float amount = particleAmount * (FxSettings.Reduced ? FxSettings.ReducedParticles : 1f);
            int count = Mathf.RoundToInt(baseCount * amount);
            return count == 0 && FxSettings.Reduced && baseCount > 0 && particleAmount > 0f ? 1 : count;
        }
        private float CellSize(CellPos p)
        {
            CellView c = boardView.GetCell(p);
            return c != null ? c.RectTransform.rect.width : 84f;
        }

        /// <summary>
        /// Khoảnh khắc kích hoạt (mọi chất): âm "đóng dấu" → khựng hình → chớp màu khung bàn → vòng sóng
        /// → icon chất to đóng dấu phía trên lá → rung nhẹ. <paramref name="shakeAmount"/> = 0 để tự rung sau (♠).
        /// </summary>
        private IEnumerator PlayActivation(Suit suit, CellPos cell, float shakeAmount)
        {
            Color color = SuitColor(suit);
            Vector3 center = boardView.CellCenterWorld(cell);
            float size = CellSize(cell);
            PlaySuitSfx(SfxId.Stamp, fxTheme != null ? fxTheme.stamp : null);

            if (hitStop) yield return HitStop();

            BoardFlash(color);
            if (fxTheme != null)
                StartCoroutine(Fx.Ring(fxTheme.ring, center, color, size, size * 3.2f, Scaled(ringDuration)));
            StartCoroutine(Stamp(suit, center, size, color));
            if (screenShake && shakeAmount > 0f) Shaker.Shake(shakeAmount, Scaled(shakeDuration));
            yield return Tween.Delay(Scaled(0.12f));
        }

        private IEnumerator HitStop(float duration = -1f)
        {
            if (duration < 0f) duration = hitStopDuration;
            if (_hitStopActive || duration <= 0f || FxSettings.Reduced) yield break; // GIẢM BỚT: không khựng hình
            _hitStopActive = true;
            _timeScaleBeforeHitStop = Time.timeScale;
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(duration);
            EndHitStop();
        }

        private void EndHitStop()
        {
            if (!_hitStopActive) return;
            _hitStopActive = false;
            Time.timeScale = _timeScaleBeforeHitStop > 0f ? _timeScaleBeforeHitStop : 1f;
        }

        /// <summary>Lớp màu bo góc phủ đúng khung bàn, hiện rồi mờ dần.</summary>
        private void BoardFlash(Color color)
        {
            if (fxTheme == null || fxTheme.flash == null || boardFlashAlpha <= 0f) return;
            var board = (RectTransform)boardView.transform;
            Image img = Fx.Spawn(fxTheme.flash, board.TransformPoint(board.rect.center), 0f, color, "BoardFlash");
            img.type = Image.Type.Sliced;
            img.rectTransform.sizeDelta = board.rect.size;
            Color c = color;
            c.a = boardFlashAlpha * (FxSettings.Reduced ? FxSettings.ReducedFlash : 1f); // GIẢM BỚT: chớp 1/3
            StartCoroutine(Fx.FlashImage(img, c, Scaled(boardFlashDuration)));
        }

        /// <summary>Icon chất to (có quầng màu chất phía sau) bật 0 → 1.35 → 1 phía trên lá, rồi bay lên mờ dần.</summary>
        private IEnumerator Stamp(Suit suit, Vector3 center, float cellSize, Color color)
        {
            Sprite icon = SuitSprite(suit);
            if (icon == null) yield break;
            var offset = new Vector2(0f, StampOffsetY(cellSize)); // nằm hẳn phía trên lá, không che lá kết quả

            Image glow = null;
            if (fxTheme != null && fxTheme.glow != null)
            {
                glow = Fx.Spawn(fxTheme.glow, center, stampSize * 1.9f, color, "StampGlow");
                glow.rectTransform.anchoredPosition += offset;
            }
            Image img = Fx.Spawn(icon, center, stampSize, Color.white, "Stamp");
            img.rectTransform.anchoredPosition += offset;
            Vector2 start = img.rectTransform.anchoredPosition;

            yield return Tween.Run(Scaled(stampDuration), k =>
            {
                if (img == null) return;
                float scale = k < 0.25f ? Mathf.Lerp(0f, 1.35f, Ease.OutCubic(k / 0.25f))
                            : k < 0.4f ? Mathf.Lerp(1.35f, 1f, (k - 0.25f) / 0.15f)
                            : 1f;
                float rise = k < 0.5f ? 0f : Ease.OutCubic((k - 0.5f) / 0.5f) * 40f;
                float alpha = k < 0.55f ? 1f : 1f - (k - 0.55f) / 0.45f;
                img.rectTransform.localScale = Vector3.one * scale;
                img.rectTransform.anchoredPosition = start + new Vector2(0f, rise);
                img.color = new Color(1f, 1f, 1f, alpha);
                if (glow != null)
                {
                    glow.rectTransform.localScale = Vector3.one * scale;
                    glow.rectTransform.anchoredPosition = start + new Vector2(0f, rise);
                    Color g = color;
                    g.a = alpha * 0.85f;
                    glow.color = g;
                }
            });
            if (glow != null) Fx.Despawn(glow.gameObject);
            if (img != null) Fx.Despawn(img.gameObject);
        }

        /// <summary>Tâm icon đóng dấu cách tâm lá: nửa lá + nửa icon + 6.</summary>
        private float StampOffsetY(float cellSize) => cellSize * 0.5f + stampSize * 0.5f + 6f;

        private UiParticles.BurstSettings Spray(int count, float sizeMin, float sizeMax, float speedMin, float speedMax,
            float gravity, float lifetime, float direction = 90f, float spread = 360f, float spin = 360f) =>
            new UiParticles.BurstSettings
            {
                Count = Particles(count), SizeMin = sizeMin, SizeMax = sizeMax, SpeedMin = speedMin, SpeedMax = speedMax,
                Gravity = gravity, Lifetime = Scaled(lifetime), Direction = direction, Spread = spread, Spin = spin
            };

        private void Remember(RectTransform rt)
        {
            if (rt != null && !_moved.ContainsKey(rt)) _moved[rt] = (rt.anchoredPosition, rt.localRotation, rt.localScale);
        }

        private void RestoreMoved()
        {
            foreach (var pair in _moved)
            {
                if (pair.Key == null) continue;
                pair.Key.anchoredPosition = pair.Value.pos;
                pair.Key.localRotation = pair.Value.rot;
                pair.Key.localScale = pair.Value.scale;
            }
            _moved.Clear();
        }

        // ------------------------------------------------------------------ ♦ Mưa kim cương

        /// <summary>
        /// Hạt ♦ + tia lấp lánh bung ra; chữ điểm vàng to đếm từ điểm thường lên điểm ×3,
        /// rồi bay cong vào ô điểm HUD (ô điểm nảy lên).
        /// </summary>
        private IEnumerator PlayDiamond(DiamondBonusEvent e, int score)
        {
            Color color = SuitColor(Suit.Diamond);
            Vector3 center = boardView.CellCenterWorld(e.Cell);
            yield return PlayActivation(Suit.Diamond, e.Cell, shakeLight);
            SuitBadge(fxTheme != null ? fxTheme.badgeDiamond : null, Loc.Format("fx.diamond", e.Multiplier), e.Cell, diamondBadgeTextSize);
            PlaySuitSfx(SfxId.Diamond, fxTheme != null ? fxTheme.diamond : null);

            Fx.Burst(SuitSprite(Suit.Diamond), center, Color.white, Spray(14, 18f, 30f, 260f, 480f, 700f, 0.75f));
            if (fxTheme != null) Fx.Burst(fxTheme.spark, center, color, Spray(10, 16f, 32f, 180f, 380f, 150f, 0.6f));

            int baseScore = Mathf.RoundToInt(score / (float)Mathf.Max(1, e.Multiplier));
            (RectTransform rt, TextMeshProUGUI tmp) = MakeText("+" + baseScore, center, diamondTextSize, GoldColor);

            // Đếm điểm thường → điểm ×3, kèm nảy
            yield return Tween.Run(Scaled(diamondCountDuration), k =>
            {
                if (tmp == null) return;
                tmp.text = "+" + Mathf.RoundToInt(Mathf.Lerp(baseScore, score, k));
                rt.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, Ease.OutCubic(k));
            });
            if (tmp != null) tmp.text = "+" + score;
            yield return Tween.Delay(Scaled(0.08f));

            // Bay cong vào ô điểm (Endless) / mục tiêu điểm (Level); không có chỗ nào → mờ dần tại chỗ
            Vector3 from = rt != null ? rt.position : center;
            Vector3? target = hudView.ScoreVisible ? hudView.ScoreWorldCenter : levelHud != null ? levelHud.ScoreGoalWorld : null;
            if (target == null)
            {
                if (rt != null) yield return Float(rt, Scaled(0.35f), popScale: 1f, startOffset: 0f);
                yield break;
            }
            Vector3 to = target.Value;
            Vector3 side = Vector3.Cross(to - from, Vector3.forward).normalized * Vector3.Distance(from, to) * 0.25f;
            yield return Tween.Run(Scaled(diamondFlyDuration), k =>
            {
                if (rt == null) return;
                float arc = Mathf.Sin(k * Mathf.PI);
                rt.position = Vector3.Lerp(from, to, k) + side * arc;
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k);
            }, Ease.InCubic);
            if (rt != null) Despawn(rt.gameObject);

            if (hudView.ScoreVisible) hudView.BumpScore(1.3f, Scaled(0.35f));
            if (fxTheme != null) Fx.Burst(fxTheme.spark, to, color, Spray(6, 14f, 24f, 120f, 240f, 0f, 0.4f));
        }

        // ------------------------------------------------------------------ ♥ Nhảy rank

        /// <summary>
        /// Lá bật nhảy theo đường cong ở mỗi nấc rank (số đổi ở đỉnh cú nhảy) + hạt ♥ trôi lên;
        /// cú cuối phóng to kèm quầng hồng; chữ "+N" vàng to cạnh icon; vượt K → "+500" + hạt vàng.
        /// </summary>
        private IEnumerator PlayHeartLeap(HeartLeapEvent heart)
        {
            Color color = SuitColor(Suit.Heart);
            Vector3 center = boardView.CellCenterWorld(heart.Cell);
            float size = CellSize(heart.Cell);
            yield return PlayActivation(Suit.Heart, heart.Cell, shakeLight);
            if (fxTheme != null && fxTheme.badgeHeart != null)
                SuitBadge(fxTheme.badgeHeart, Loc.Format("fx.heart", heart.Leap), heart.Cell, badgeTextSize);
            else
                StartCoroutine(FloatText("+" + heart.Leap, center, leapTextSize, GoldColor, Scaled(stampDuration + 0.2f),
                    popScale: 1.6f, startOffset: StampOffsetY(size), startOffsetX: stampSize * 0.62f));

            CellView cell = boardView.GetCell(heart.Cell);
            if (cell != null && cell.CardView.Card != null)
            {
                var card = (RectTransform)cell.CardView.transform;
                Remember(card);
                Vector2 basePos = _moved[card].pos;
                Suit suit = cell.CardView.Card.Suit;
                Rank rank = cell.CardView.Card.Rank;
                int jumps = Mathf.Max(1, heart.ToRank.Value() - rank.Value()); // ít nhất 1 cú nhảy ăn mừng
                for (int j = 0; j < jumps; j++)
                {
                    bool changes = rank < heart.ToRank;
                    Rank nextRank = changes ? rank.Next() : rank;
                    float tilt = j % 2 == 0 ? 8f : -8f;
                    bool swapped = false;
                    PlaySuitSfx(SfxId.HeartStep, fxTheme != null ? fxTheme.heartStep : null, 1f + 0.12f * j);
                    if (changes && EntersTier(nextRank)) AudioService.Play(SfxId.TierUp, vary: false); // bước Âm thanh
                    Fx.Burst(SuitSprite(Suit.Heart), center, Color.white, Spray(3, 14f, 22f, 60f, 130f, -160f, 0.6f, 90f, 80f, 90f));
                    yield return Tween.Run(Scaled(heartJumpDuration), k =>
                    {
                        if (card == null) return;
                        float arc = Mathf.Sin(k * Mathf.PI);
                        card.anchoredPosition = basePos + new Vector2(0f, arc * heartJumpHeight);
                        card.localRotation = Quaternion.Euler(0f, 0f, arc * tilt);
                        if (!swapped && k >= 0.5f && changes)
                        {
                            swapped = true;
                            cell.CardView.SetCard(new Card(nextRank, suit)); // SetCard không đụng vị trí / cỡ
                        }
                    });
                    rank = nextRank;
                }
                card.anchoredPosition = basePos;
                card.localRotation = Quaternion.identity;

                // Cú cuối: phóng to + quầng hồng
                if (fxTheme != null && fxTheme.glow != null)
                {
                    Color g = color;
                    g.a = 0.6f;
                    StartCoroutine(Fx.FlashImage(Fx.Spawn(fxTheme.glow, center, size * 2.4f, g, "HeartGlow"), g, Scaled(0.35f)));
                }
                yield return Tween.Scale(card, Vector3.one * 1.3f, Vector3.one, Scaled(0.22f), Ease.OutBack);
                RestoreMoved();
            }

            if (heart.OverflowBonus > 0)
            {
                StartCoroutine(FloatText("+" + heart.OverflowBonus, center, scoreTextSize, GoldColor,
                    Scaled(scoreTextDuration), popScale: 1.4f, startOffset: -50f));
                if (fxTheme != null) Fx.Burst(fxTheme.spark, center, GoldColor, Spray(10, 16f, 28f, 200f, 380f, 300f, 0.6f));
            }
        }

        // ------------------------------------------------------------------ ♣ Nhân bản

        /// <summary>
        /// Lá kết quả rung lắc → tách đôi: bản sao trượt sang ô sinh lá kéo theo 3 bóng mờ + hạt ♣ rơi dọc đường;
        /// ô đích có vòng sóng xanh; cả 2 lá nảy cùng lúc. Bàn đầy → chữ điểm bù.
        /// </summary>
        private IEnumerator PlayClubSpawn(ClubSpawnEvent club)
        {
            Color color = SuitColor(Suit.Club);
            yield return PlayActivation(Suit.Club, club.Origin, shakeLight);
            PlaySuitSfx(SfxId.Club, fxTheme != null ? fxTheme.club : null);

            if (!club.SpawnCell.HasValue)
            {
                StartCoroutine(FloatText("+" + club.FallbackBonus, boardView.CellCenterWorld(club.Origin),
                    scoreTextSize, GoldColor, Scaled(scoreTextDuration), popScale: 1.4f, startOffset: -50f));
                yield break;
            }

            SuitBadge(fxTheme != null ? fxTheme.badgeClub : null, Loc.Get("fx.club"), club.Origin, badgeTextSize);
            CellView target = boardView.GetCell(club.SpawnCell.Value);
            CellView origin = boardView.GetCell(club.Origin);
            if (target == null || origin == null) yield break;
            SetZone(target, CellZone.Spawn);

            // Rung lắc lá gốc
            var originCard = (RectTransform)origin.CardView.transform;
            Remember(originCard);
            yield return Tween.Run(Scaled(clubWobbleDuration), k =>
            {
                if (originCard == null) return;
                originCard.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(k * Mathf.PI * 4f) * 10f * (1f - k));
                originCard.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(k * Mathf.PI));
            });
            RestoreMoved();

            // Bản sao + 3 bóng mờ (bóng sinh trước → nằm dưới bản sao)
            float size = origin.RectTransform.rect.width;
            Vector3 from = origin.CenterWorld, to = target.CenterWorld;
            var ghosts = new List<CanvasGroup>();
            float[] ghostAlpha = { 0.45f, 0.28f, 0.14f };
            for (int g = ghostAlpha.Length - 1; g >= 0; g--)
            {
                CardView ghost = SpawnCard(club.Card, from, size, false);
                var group = ghost.gameObject.AddComponent<CanvasGroup>();
                group.alpha = ghostAlpha[g];
                ghosts.Insert(0, group);
            }
            CardView flyer = SpawnCard(club.Card, from, size, false);

            Sprite clubIcon = SuitSprite(Suit.Club);
            float dropTimer = 0f;
            yield return Tween.Run(Scaled(clubFlyDuration), k =>
            {
                float e = Ease.OutCubic(k);
                if (flyer != null) flyer.transform.position = Vector3.LerpUnclamped(from, to, e);
                for (int g = 0; g < ghosts.Count; g++)
                    if (ghosts[g] != null)
                        ghosts[g].transform.position = Vector3.LerpUnclamped(from, to, Ease.OutCubic(Mathf.Max(0f, k - 0.12f * (g + 1))));
                dropTimer += Time.deltaTime;
                if (dropTimer >= 0.04f && flyer != null)
                {
                    dropTimer = 0f;
                    Fx.Burst(clubIcon, flyer.transform.position, Color.white, Spray(1, 12f, 18f, 30f, 80f, 500f, 0.5f, 270f, 120f));
                }
            });
            Despawn(flyer.gameObject);
            foreach (CanvasGroup g in ghosts)
                if (g != null) Despawn(g.gameObject);

            target.ShowCard(club.Card);
            ClearZone(target);
            if (fxTheme != null)
                StartCoroutine(Fx.Ring(fxTheme.ring, to, color, size, size * 2.4f, Scaled(ringDuration * 0.8f)));
            Fx.Burst(clubIcon, to, Color.white, Spray(8, 14f, 24f, 160f, 320f, 500f, 0.6f));

            // Cả 2 lá nảy cùng lúc
            StartCoroutine(Tween.Scale(origin.CardView.transform, Vector3.one * 1.25f, Vector3.one, Scaled(createPopDuration), Ease.OutBack));
            yield return Tween.Scale(target.CardView.transform, Vector3.one * 0.6f, Vector3.one, Scaled(createPopDuration), Ease.OutBack);
        }

        // ------------------------------------------------------------------ ♠ Nổ quét

        /// <summary>
        /// Lá kết quả tụ lực (rung + quầng đỏ lớn dần) → vòng sóng đỏ lan khắp 3×3 + rung mạnh →
        /// các lá bị dọn văng ra xa tâm, vừa xoay vừa mờ; mỗi lá bật điểm nhỏ; chữ tổng đỏ to.
        /// </summary>
        private IEnumerator PlaySpadeClear(SpadeClearEvent spade)
        {
            Color color = SuitColor(Suit.Spade);
            Vector3 center = boardView.CellCenterWorld(spade.Center);
            float size = CellSize(spade.Center);
            yield return PlayActivation(Suit.Spade, spade.Center, 0f); // rung mạnh lúc nổ
            SuitBadge(fxTheme != null ? fxTheme.badgeSpade : null, Loc.Get("fx.spade"), spade.Center, badgeTextSize);

            var area = new List<CellView>();
            foreach (CellPos p in spade.Area)
            {
                CellView c = boardView.GetCell(p);
                if (c == null) continue;
                SetZone(c, CellZone.Danger);
                area.Add(c);
            }

            // Tụ lực
            CellView centerCell = boardView.GetCell(spade.Center);
            RectTransform centerCard = centerCell != null && centerCell.CardView.Card != null
                ? (RectTransform)centerCell.CardView.transform : null;
            Remember(centerCard);
            Vector2 basePos = centerCard != null ? _moved[centerCard].pos : Vector2.zero;
            Image charge = fxTheme != null && fxTheme.glow != null ? Fx.Spawn(fxTheme.glow, center, size, color, "SpadeCharge") : null;
            // Bước S9: âm ♠ "Nổ phép" có đoạn gom lực SpadeSfxLead giây trước tiếng BÙM → chạy đúng tốc độ thì phát ngay lúc tụ lực;
            // đang tua nhanh thì phát lúc nổ, bỏ qua đoạn gom lực (BÙM không trễ)
            float spadeSkip = AudioMix.LeadSkip(SpadeSfxLead, Mathf.Max(0.01f, speed) * Time.timeScale);
            if (spadeSkip <= 0f) PlaySuitSfx(SfxId.Spade, fxTheme != null ? fxTheme.spade : null, startAt: spadeSfxEarly);
            yield return Tween.Run(Scaled(spadeChargeDuration), k =>
            {
                if (centerCard != null) centerCard.anchoredPosition = basePos + Random.insideUnitCircle * 3f * k;
                if (charge != null)
                {
                    float s = Mathf.Lerp(size * 1.2f, size * 2.4f, k);
                    charge.rectTransform.sizeDelta = new Vector2(s, s);
                    Color c = color;
                    c.a = Mathf.Lerp(0.3f, 0.75f, k);
                    charge.color = c;
                }
            });
            RestoreMoved();

            // Nổ
            if (spadeSkip > 0f) PlaySuitSfx(SfxId.Spade, fxTheme != null ? fxTheme.spade : null, startAt: spadeSkip);
            if (fxTheme != null)
            {
                StartCoroutine(Fx.Ring(fxTheme.ring, center, color, size, size * 4.4f, Scaled(spadeBlastDuration * 0.8f)));
                Fx.Burst(fxTheme.spark, center, color, Spray(12, 16f, 30f, 300f, 520f, 200f, 0.6f));
            }
            if (charge != null)
            {
                Color c = color;
                c.a = 0.75f;
                StartCoroutine(Fx.FlashImage(charge, c, Scaled(0.25f)));
            }
            Fx.Burst(SuitSprite(Suit.Spade), center, Color.white, Spray(10, 16f, 26f, 300f, 520f, 600f, 0.65f));
            if (screenShake) Shaker.Shake(shakeStrong, Scaled(shakeDuration * 1.2f));
            FlushSpadeStones(); // 13/12: đá trong vùng ♠ vỡ đúng lúc nổ (trước đây vỡ trước khi ♠ kịp tụ lực)

            float flyTime = Scaled(spadeBlastDuration);
            Vector3 centerLocal = fxLayer.InverseTransformPoint(center);
            foreach (CellPos p in spade.ClearedCells)
            {
                CellView cell = boardView.GetCell(p);
                if (cell == null || cell.CardView.Card == null) continue;
                Card card = cell.CardView.Card;
                CardView flyer = SpawnCard(card, cell.CenterWorld, cell.RectTransform.rect.width, false);
                cell.ShowCard(null);
                Vector3 dir = fxLayer.InverseTransformPoint(cell.CenterWorld) - centerLocal;
                StartCoroutine(FlyAway(flyer, dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.up, flyTime));
                StartCoroutine(FloatText("+" + SpadePoints(card), cell.CenterWorld, scoreTextSize * 0.75f, SpadeTextColor,
                    Scaled(scoreTextDuration * 0.8f), popScale: 1.3f, startOffset: 0f));
            }

            yield return Tween.Delay(Scaled(0.12f));
            if (spade.Bonus > 0)
                StartCoroutine(FloatText("+" + spade.Bonus, center, scoreTextSize * 1.25f, SpadeTextColor,
                    Scaled(scoreTextDuration), popScale: 1.5f, startOffset: -50f));

            yield return Tween.Run(Mathf.Max(0f, flyTime - Scaled(0.12f)), k =>
            {
                foreach (CellView c in area) c.SetZoneAlpha(1f - k);
            });
            foreach (CellView c in area) ClearZone(c);
        }

        /// <summary>Điểm ♠ của 1 lá chỉ để hiển thị (Core đã cộng đúng tổng): rank × 10.</summary>
        private static int SpadePoints(Card card) => card.IsJoker ? 0 : card.Rank.Value() * 10;

        private IEnumerator FlyAway(CardView flyer, Vector3 dir, float duration)
        {
            var rt = (RectTransform)flyer.transform;
            var group = flyer.gameObject.AddComponent<CanvasGroup>();
            Vector3 start = rt.localPosition;
            Vector3 end = start + dir * spadeFlyDistance;
            float spin = Random.Range(120f, 220f) * (Random.value < 0.5f ? -1f : 1f);
            yield return Tween.Run(duration, k =>
            {
                if (rt == null) return;
                rt.localPosition = Vector3.LerpUnclamped(start, end, Ease.OutCubic(k));
                rt.localRotation = Quaternion.Euler(0f, 0f, spin * k);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, k);
                group.alpha = k < 0.3f ? 1f : 1f - (k - 0.3f) / 0.7f;
            });
            Despawn(flyer.gameObject);
        }

        private void SetZone(CellView cell, CellZone zone)
        {
            cell.SetZone(zone, pulse: false);
            if (!_zoned.Contains(cell)) _zoned.Add(cell);
        }

        private void ClearZone(CellView cell)
        {
            cell.SetZone(CellZone.None);
            _zoned.Remove(cell);
        }

        // ------------------------------------------------------------------ Lá bay & chữ nổi

        private CardView SpawnCard(Card card, Vector3 worldCenter, float size, bool shadow)
        {
            CardView view = Instantiate(flyingCardPrefab, fxLayer);
            var rt = (RectTransform)view.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.position = worldCenter;
            view.SetShadowVisible(shadow);
            view.SetRaycastTarget(false);
            view.SetCard(card);
            _spawned.Add(view.gameObject);
            return view;
        }

        private IEnumerator FloatText(string text, Vector3 worldCenter, float size, Color color, float duration,
            float popScale, float startOffset, float startOffsetX = 0f)
        {
            (RectTransform rt, TextMeshProUGUI _) = MakeText(text, worldCenter, size, color);
            yield return Float(rt, duration, popScale, startOffset, startOffsetX);
        }

        /// <summary>Nảy (popScale → 1) rồi bay lên mờ dần, xong thì huỷ. Dùng cho chữ nổi và badge.</summary>
        private IEnumerator Float(RectTransform rt, float duration, float popScale, float startOffset, float startOffsetX = 0f)
        {
            if (rt == null) yield break;
            rt.anchoredPosition += new Vector2(startOffsetX, startOffset);
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            Vector2 start = rt.anchoredPosition;
            Vector2 end = start + new Vector2(0f, floatDistance);
            yield return Tween.Run(duration, k =>
            {
                if (rt == null) return;
                rt.anchoredPosition = Vector2.LerpUnclamped(start, end, Ease.OutCubic(k));
                float pop = popScale > 1f && k < 0.25f ? Mathf.Lerp(popScale, 1f, Ease.OutCubic(k / 0.25f)) : 1f;
                rt.localScale = Vector3.one * pop;
                group.alpha = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
            });
            if (rt != null) Despawn(rt.gameObject);
        }

        /// <summary>Chữ nổi (font Baloo 2, viền tím đậm) trên lớp Fx, tâm tại <paramref name="worldCenter"/>.</summary>
        private (RectTransform, TextMeshProUGUI) MakeText(string text, Vector3 worldCenter, float size, Color color)
        {
            var go = new GameObject("FloatText", typeof(RectTransform));
            go.layer = fxLayer.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(fxLayer, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(300f, size * 1.6f);
            rt.position = worldCenter;
            _spawned.Add(go);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            tmp.outlineWidth = 0.18f;
            tmp.outlineColor = TextShadowColor;
            return (rt, tmp);
        }

        // ------------------------------------------------------------------ Badge Figma (bước 4.5)

        /// <summary>FxTheme đã có ảnh badge Figma (menu Cập nhật scene Game đã chạy).</summary>
        private bool HasFigmaBadges => fxTheme != null && fxTheme.badgeHeart != null;

        /// <summary>
        /// Badge chất (nền pill Figma + chữ trắng) nằm ngang hàng icon đóng dấu, bên phải icon; nảy rồi bay lên mờ dần.
        /// Chưa có ảnh nền (FxTheme cũ) → bỏ qua.
        /// </summary>
        private void SuitBadge(Sprite background, string text, CellPos cell, float textSize)
        {
            if (background == null) return;
            Vector3 center = boardView.CellCenterWorld(cell);
            RectTransform rt = MakeBadge(background, text, center, textSize);
            float offsetX = stampSize * 0.5f + rt.sizeDelta.x * 0.5f - 10f;
            rt.anchoredPosition += new Vector2(offsetX, StampOffsetY(CellSize(cell)));
            ClampToFrame(rt);
            StartCoroutine(Float(rt, Scaled(badgeDuration), popScale: 1.35f, startOffset: 0f));
        }

        /// <summary>Nền pill 9-slice (cao theo ảnh) + chữ trắng Baloo 2; rộng theo chữ.</summary>
        private RectTransform MakeBadge(Sprite background, string text, Vector3 worldCenter, float textSize)
        {
            var go = new GameObject("Badge", typeof(RectTransform));
            go.layer = fxLayer.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(fxLayer, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.position = worldCenter;
            _spawned.Add(go);

            var img = go.AddComponent<Image>();
            img.sprite = background;
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            img.SetNativeSize();
            float height = rt.sizeDelta.y;
            const float shadow = 6f; // bóng 5px + lề trong ảnh

            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.layer = go.layer;
            var trt = (RectTransform)textGo.transform;
            trt.SetParent(rt, false);
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(0f, shadow);
            trt.offsetMax = Vector2.zero;
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = textSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;

            // Figma: lề ngang 15.4 (18.7 với ×3) + viền 4
            float padding = textSize >= diamondBadgeTextSize ? 18.7f : 15.4f;
            float width = Mathf.Max(height, tmp.GetPreferredValues(text).x + 2f * (padding + 4f));
            rt.sizeDelta = new Vector2(width, height);
            return rt;
        }

        /// <summary>Chữ to có bóng đặc lệch xuống (Figma text-shadow 0 · 1/12 cỡ chữ · #290f38).</summary>
        private RectTransform MakeShadowText(string text, Vector3 worldCenter, float size, Color color)
        {
            (RectTransform shadowRt, TextMeshProUGUI shadow) = MakeText(text, worldCenter, size, BadgeShadowColor);
            shadow.outlineWidth = 0f;
            shadowRt.name = "ShadowText";
            (RectTransform mainRt, TextMeshProUGUI main) = MakeText(text, worldCenter, size, color);
            main.outlineWidth = 0f;
            _spawned.Remove(mainRt.gameObject);
            mainRt.SetParent(shadowRt, true);
            mainRt.anchoredPosition = new Vector2(0f, size / 12f); // chữ chính cao hơn bóng
            return shadowRt;
        }

        /// <summary>"ACE!" vàng to + dòng điểm trắng bên dưới, cả hai có bóng chữ.</summary>
        private RectTransform MakeAceBadge(string scoreText, Vector3 worldCenter)
        {
            RectTransform title = MakeShadowText(Loc.Get("fx.ace"), worldCenter, aceBadgeSize, GoldColor);
            RectTransform score = MakeShadowText(scoreText, worldCenter, aceScoreSize, Color.white);
            _spawned.Remove(score.gameObject);
            score.SetParent(title, true);
            score.anchoredPosition = new Vector2(0f, -(aceBadgeSize * 0.6f + aceScoreSize * 0.55f));
            return title;
        }

        /// <summary>Giữ badge nằm trong khung 500 (cell sát mép phải → badge dời vào).</summary>
        private void ClampToFrame(RectTransform rt)
        {
            float half = fxLayer.rect.width * 0.5f;
            float w = rt.sizeDelta.x * 0.5f + 8f;
            Vector2 p = rt.anchoredPosition;
            p.x = Mathf.Clamp(p.x, -half + w, half - w);
            rt.anchoredPosition = p;
        }

        private void Despawn(GameObject go)
        {
            _spawned.Remove(go);
            if (go != null) Destroy(go);
        }
    }
}

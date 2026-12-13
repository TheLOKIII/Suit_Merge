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
        // ------------------------------------------------------------------ Bước E2: Lá úp

        // ---------- 13/12: đợt phản ứng vật cản (chất trước, vật cản sau) ----------

        /// <summary>Số hiệu ứng vật cản đang chạy trong đợt hiện tại.</summary>
        private int _blockerAnims;
        /// <summary>Đá bị ♠ đánh: Core ghi trước SpadeClearEvent, nhưng phải vỡ đúng lúc ♠ nổ → giữ lại, PlaySpadeClear phát.</summary>
        private readonly List<IEnumerator> _spadeStones = new List<IEnumerator>();

        private static bool IsBlockerReaction(GameEvent e) =>
            e is StoneHitEvent || e is StoneBrokenEvent || e is CardFlippedEvent || e is IceCrackedEvent || e is IceThawedEvent;

        private void StartBlocker(IEnumerator routine) => StartCoroutine(TrackBlocker(routine));

        private IEnumerator TrackBlocker(IEnumerator routine)
        {
            _blockerAnims++;
            yield return routine;
            _blockerAnims = Mathf.Max(0, _blockerAnims - 1);
        }

        private IEnumerator WaitBlockers()
        {
            while (_blockerAnims > 0) yield return null;
        }

        /// <summary>Phát các đá bị ♠ đánh (gọi đúng lúc ♠ nổ).</summary>
        private void FlushSpadeStones()
        {
            foreach (IEnumerator r in _spadeStones) StartBlocker(r);
            _spadeStones.Clear();
        }

        /// <summary>
        /// Lật lá kiểu 3D: lá nhấc nhẹ + co ngang về 0 (thấy lưng) → đổi sang mặt thật → giãn ra, nảy 1.08 → về 1.
        /// Lấp lánh nhỏ lúc lộ mặt. Âm tạm (bước E7 làm âm lật riêng).
        /// </summary>
        private IEnumerator PlayFlip(CardFlippedEvent e)
        {
            CellView cell = boardView.GetCell(e.Cell);
            if (cell == null) yield break;
            CardView view = cell.CardView;
            if (view == null || !view.gameObject.activeInHierarchy)
            {
                cell.ShowCard(e.Card);
                yield break;
            }
            AudioService.PlayOr(SfxId.CardFlip, 1f, 1f, true, SfxId.Draw, 1f, 1f); // bước E7
            Transform t = view.transform;
            float half = Scaled(0.11f);
            yield return Tween.Run(half, k =>
            {
                if (t == null) return;
                t.localScale = new Vector3(Mathf.Lerp(1f, 0f, k), Mathf.Lerp(1f, 1.08f, k), 1f);
            }, Ease.InCubic);
            cell.ShowCard(e.Card);
            if (fxTheme != null && fxTheme.spark != null)
                Fx.Burst(fxTheme.spark, cell.CenterWorld, GoldColor, Spray(6, 10f, 18f, 90f, 200f, 160f, 0.4f));
            yield return Tween.Run(half * 1.3f, k =>
            {
                if (t == null) return;
                float sx = k < 0.7f ? Mathf.Lerp(0f, 1.08f, k / 0.7f) : Mathf.Lerp(1.08f, 1f, (k - 0.7f) / 0.3f);
                t.localScale = new Vector3(sx, Mathf.Lerp(1.08f, 1f, k), 1f);
            }, Ease.OutQuad);
            if (t != null) t.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ Bước E5: Bom

        private static readonly Color DefuseColor = new Color32(0x4F, 0xE0, 0xC8, 0xFF);
        private static readonly Color BombRed = new Color32(0xFF, 0x5A, 0x4A, 0xFF);

        /// <summary>Gỡ bom: vòng sáng xanh ngọc + chữ "GỠ!" nổi lên (không chặn lượt). Âm tạm (E7).</summary>
        private void PlayBombDefused(CellPos p)
        {
            CellView cell = boardView.GetCell(p);
            if (cell == null) return;
            AudioService.PlayOr(SfxId.BombDefuse, 1f, 1f, false, SfxId.ToggleOn, 1f, 0.7f); // bước E7
            float size = boardView.CellSize;
            if (fxTheme != null && fxTheme.ring != null)
                StartCoroutine(Fx.Ring(fxTheme.ring, cell.CenterWorld, DefuseColor, size * 0.5f, size * 1.7f, Scaled(0.4f)));
            if (fxTheme != null && fxTheme.spark != null)
                Fx.Burst(fxTheme.spark, cell.CenterWorld, DefuseColor, Spray(8, 10f, 20f, 120f, 260f, 160f, 0.45f));
            StartCoroutine(FloatText(Loc.Get("bomb.defused"), cell.CenterWorld, scoreTextSize * 0.7f, DefuseColor,
                Scaled(scoreTextDuration), 1.2f, 0.3f));
        }

        /// <summary>Mọi bom −1: số mới nảy lên (1,35 → 1), chuyển đỏ khi ≤ 3. Âm tích tắc tạm (E7).</summary>
        private IEnumerator PlayBombTick(BombTickEvent tick)
        {
            bool danger = false;
            foreach ((CellPos p, int cd) in tick.Bombs)
            {
                CellView cell = boardView.GetCell(p);
                if (cell == null || cell.CardView == null) continue;
                cell.CardView.ShowBomb(cd);
                danger |= cd <= CardTheme.BombDangerAt;
                RectTransform rt = cell.CardView.BombRect;
                if (rt != null) StartCoroutine(Pop(rt, 1.35f, Scaled(0.25f)));
            }
            // bước E7: tích tắc riêng; CD ≤ 3 cao hơn 12 % + to hơn (gấp)
            AudioService.PlayOr(SfxId.BombTick, danger ? 1.12f : 1f, danger ? 1f : 0.75f, false,
                SfxId.Button, danger ? 1.35f : 1.1f, danger ? 0.9f : 0.6f);
            yield return Tween.Delay(Scaled(0.15f));
        }

        private static IEnumerator Pop(RectTransform rt, float peak, float duration)
        {
            yield return Tween.Run(duration, k =>
            {
                if (rt == null) return;
                rt.localScale = Vector3.one * (k < 0.3f ? Mathf.Lerp(1f, peak, k / 0.3f) : Mathf.Lerp(peak, 1f, (k - 0.3f) / 0.7f));
            });
            if (rt != null) rt.localScale = Vector3.one;
        }

        /// <summary>Bom nổ: lá phồng + đỏ dần → loé trắng, vòng lửa, tia lửa, rung màn mạnh (thua — popup mở sau).</summary>
        private static readonly Color BombShardTint = new Color32(0xFF, 0x8A, 0x7A, 0xFF); // mảnh cháy đỏ (Docs 130)

        private IEnumerator PlayBombExploded(BombExplodedEvent boom)
        {
            var views = new List<CellView>();
            foreach (CellPos p in boom.Cells)
            {
                CellView c = boardView.GetCell(p);
                if (c != null && c.CardView != null) views.Add(c);
            }
            yield return Tween.Run(Scaled(0.45f), k =>
            {
                foreach (CellView c in views)
                {
                    if (c == null) continue;
                    float wob = Mathf.Sin(k * 60f) * 0.03f * k;
                    c.CardView.transform.localScale = new Vector3(1f + 0.22f * k + wob, 1f + 0.22f * k - wob, 1f);
                }
            }, Ease.InCubic);
            AudioService.PlayOr(SfxId.BombExplode, 1f, 1f, false, SfxId.StoneBreak, 0.7f, 1f); // bước E7
            Haptics.Pulse();
            foreach (CellView c in views)
            {
                if (c == null) continue;
                float size = boardView.CellSize;
                // Docs 130 (bạn chốt 06/12): lá bom bị phá thật → vỡ tung 6–8 mảnh mặt lá bay toé ra rồi rơi, ô trống
                Sprite shard = c.CardView.Theme != null ? c.CardView.Theme.cardFace : null;
                if (shard != null)
                {
                    Fx.Burst(shard, c.CenterWorld, Color.white, Spray(5, size * 0.2f, size * 0.34f, 260f, 560f, 1100f, 0.9f, 90f, 360f, 720f));
                    Fx.Burst(shard, c.CenterWorld, BombShardTint, Spray(3, size * 0.14f, size * 0.24f, 200f, 480f, 1100f, 0.85f, 90f, 360f, 900f));
                }
                c.ShowCard(null);
                if (fxTheme != null && fxTheme.ring != null)
                    StartCoroutine(Fx.Ring(fxTheme.ring, c.CenterWorld, BombRed, size * 0.6f, size * 3f, Scaled(0.5f)));
                if (fxTheme != null && fxTheme.spark != null)
                    Fx.Burst(fxTheme.spark, c.CenterWorld, BombRed, Spray(18, 14f, 30f, 260f, 620f, 300f, 0.7f));
                if (fxTheme != null && fxTheme.debrisPuff != null)
                    Fx.Burst(fxTheme.debrisPuff, c.CenterWorld, new Color(0.55f, 0.5f, 0.6f, 0.9f), Spray(6, 26f, 48f, 60f, 160f, -40f, 0.9f));
            }
            BoardFlash(Color.white);
            if (screenShake) Shaker.Shake(shakeStrong, Scaled(shakeDuration * 1.4f));
            yield return Tween.Delay(Scaled(0.35f));
        }

        // ------------------------------------------------------------------ Bước E3: Băng

        private static readonly Color IceFlashColor = new Color32(0xC8, 0xEE, 0xFF, 0xFF);

        /// <summary>Băng nứt (còn băng): lá rung ngang, đổi sang ảnh băng ít lớp hơn, vài mảnh băng rơi. Âm tạm (E7).</summary>
        private IEnumerator PlayIceCrack(IceCrackedEvent e)
        {
            CellView cell = boardView.GetCell(e.Cell);
            if (cell == null || cell.CardView == null) yield break;
            AudioService.PlayOr(SfxId.IceCrack, 1f, 1f, true, SfxId.StoneHit, 1.25f, 0.8f); // bước E7
            cell.CardView.ShowIce(e.LayersAfter);
            IceDebris(cell, 3, 0.7f);
            Transform t = cell.CardView.transform;
            float amp = boardView.CellSize * 0.05f;
            Vector3 home = t.localPosition;
            yield return Tween.Run(Scaled(0.2f), k =>
            {
                if (t == null) return;
                t.localPosition = home + new Vector3(Mathf.Sin(k * 40f) * amp * (1f - k), 0f, 0f);
            });
            if (t != null) t.localPosition = home;
        }

        /// <summary>Băng tan hẳn: băng vỡ toé mảnh + loé sáng trắng xanh, lá phồng nhẹ rồi về 1. Âm tạm (E7).</summary>
        private IEnumerator PlayIceThaw(IceThawedEvent e)
        {
            CellView cell = boardView.GetCell(e.Cell);
            if (cell == null || cell.CardView == null) { cell?.ShowCard(e.Card); yield break; }
            AudioService.PlayOr(SfxId.IceBreak, 1f, 1f, true, SfxId.StoneBreak, 1.3f, 0.85f); // bước E7
            cell.ShowCard(e.Card); // bỏ sương + ảnh băng
            IceDebris(cell, e.LayersBefore >= 2 ? 10 : 7, 1f);
            if (fxTheme != null && fxTheme.ring != null)
                StartCoroutine(Fx.Ring(fxTheme.ring, cell.CenterWorld, IceFlashColor, boardView.CellSize * 0.6f, boardView.CellSize * 1.6f, Scaled(0.3f)));
            Transform t = cell.CardView.transform;
            yield return Tween.Run(Scaled(0.22f), k =>
            {
                if (t == null) return;
                float s = k < 0.4f ? Mathf.Lerp(1f, 1.1f, k / 0.4f) : Mathf.Lerp(1.1f, 1f, (k - 0.4f) / 0.6f);
                t.localScale = Vector3.one * s;
            });
            if (t != null) t.localScale = Vector3.one;
        }

        /// <summary>Mảnh băng (FxTheme.debrisIce) toé ra từ ô.</summary>
        private void IceDebris(CellView cell, int count, float power)
        {
            if (fxTheme == null || fxTheme.debrisIce == null || fxTheme.debrisIce.Length == 0) return;
            float size = boardView.CellSize;
            int kinds = fxTheme.debrisIce.Length;
            for (int i = 0; i < kinds; i++)
            {
                Sprite s = fxTheme.debrisIce[i];
                if (s == null) continue;
                int n = Mathf.Max(1, count / kinds + (i < count % kinds ? 1 : 0));
                Fx.Burst(s, cell.CenterWorld, Color.white,
                    Spray(n, size * 0.1f, size * 0.2f, 120f * power, 300f * power, 520f, 0.5f, 90f, 160f, 540f));
            }
        }

        // ------------------------------------------------------------------ Bước E1: Đá

        private static readonly Color StoneTextColor = new Color32(0xE6, 0xDD, 0xF2, 0xFF);

        /// <summary>Đá bị trúng (chưa vỡ): rung ngang + nảy, đổi sang ảnh HP mới, vài mảnh vụn rơi, âm StoneHit.</summary>
        private IEnumerator PlayStoneHit(StoneHitEvent e)
        {
            CellView cell = boardView.GetCell(e.Cell);
            if (cell == null) yield break;
            AudioService.Play(SfxId.StoneHit);
            cell.ShowStone(e.HpAfter);
            StoneDebris(cell, e.BySpade ? 5 : 3, 0.7f);
            RectTransform rt = cell.StoneRect;
            if (rt == null) yield break;
            Vector2 home = rt.anchoredPosition;
            float amp = boardView.CellSize * 0.06f;
            yield return Tween.Run(Scaled(0.22f), k =>
            {
                if (rt == null) return;
                rt.anchoredPosition = home + new Vector2(Mathf.Sin(k * 40f) * amp * (1f - k), 0f);
                rt.localScale = Vector3.one * (k < 0.3f ? Mathf.Lerp(1f, 0.9f, k / 0.3f) : Mathf.Lerp(0.9f, 1f, (k - 0.3f) / 0.7f));
            });
            if (rt != null) { rt.anchoredPosition = home; rt.localScale = Vector3.one; }
        }

        /// <summary>Đá vỡ: phồng nhẹ rồi tan thành mảnh vụn bay toé, ô trống, âm StoneBreak, chữ +điểm (nếu có).</summary>
        private IEnumerator PlayStoneBroken(StoneBrokenEvent e)
        {
            CellView cell = boardView.GetCell(e.Cell);
            if (cell == null) yield break;
            AudioService.Play(SfxId.StoneBreak);
            RectTransform rt = cell.StoneRect;
            if (rt != null)
                yield return Tween.Run(Scaled(0.08f), k => { if (rt != null) rt.localScale = Vector3.one * Mathf.Lerp(1f, 1.12f, k); });
            cell.ShowStone(0);
            StoneDebris(cell, 9, 1f);
            if (screenShake) Shaker.Shake(shakeLight, Scaled(shakeDuration));
            if (e.Score > 0)
                StartCoroutine(FloatText("+" + e.Score, cell.CenterWorld, scoreTextSize * 0.8f, StoneTextColor,
                    Scaled(scoreTextDuration), 1.2f, 0f));
        }

        /// <summary>Mảnh đá vụn (ảnh FxTheme.debrisStone, xoay ngẫu nhiên) toé ra từ ô.</summary>
        private void StoneDebris(CellView cell, int count, float power)
        {
            if (fxTheme == null || fxTheme.debrisStone == null || fxTheme.debrisStone.Length == 0) return;
            float size = boardView.CellSize;
            for (int i = 0; i < fxTheme.debrisStone.Length; i++)
            {
                Sprite s = fxTheme.debrisStone[i];
                if (s == null) continue;
                int n = Mathf.Max(1, count / fxTheme.debrisStone.Length + (i < count % fxTheme.debrisStone.Length ? 1 : 0));
                Fx.Burst(s, cell.CenterWorld, Color.white,
                    Spray(n, size * 0.12f, size * 0.24f, 120f * power, 300f * power, 520f, 0.55f, 90f, 160f, 540f));
            }
        }

        /// <summary>Bước D4 — Joker: lá trên tay lật (thu hẹp) → mặt Joker lật ra + lấp lánh vàng.</summary>
        public IEnumerator PlayJoker(JokerEvent joker)
        {
            IsPlaying = true;
            AudioService.Play(SfxId.BoosterJoker, vary: false);
            Piece piece = joker.CurrentPiece;
            Vector3 at = handView.HomeCardCenterWorld(piece, 0);
            float size = handView.CardSizeFor(piece);
            CardView flyer = SpawnCard(joker.Replaced, at, size, true);
            handView.SetCurrent((Piece)null);
            Transform t = flyer.transform;
            float half = Scaled(0.14f);
            yield return Tween.Run(half, k => { if (t != null) t.localScale = new Vector3(1f - k, 1f + 0.08f * k, 1f); }, Ease.InCubic);
            if (flyer != null) flyer.SetCard(piece.First);
            if (fxTheme != null && fxTheme.spark != null)
                Fx.Burst(fxTheme.spark, at, GoldColor, Spray(14, 12f, 24f, 160f, 320f, 120f, 0.6f));
            yield return Tween.Run(half, k => { if (t != null) t.localScale = new Vector3(k, 1.08f - 0.08f * k, 1f); }, Ease.OutBack);
            if (flyer != null) Despawn(flyer.gameObject);
            handView.SetCurrent(piece);
            IsPlaying = false;
        }

        /// <summary>Bay theo đường cong (cong = tỉ lệ độ lệch so với quãng đường, dấu = phía cong) rồi tự huỷ.</summary>
        private IEnumerator FlyCard(CardView flyer, Vector3 from, Vector3 to, float fromScale, float toScale, float duration, float curve)
        {
            Transform t = flyer.transform;
            Vector3 mid = (from + to) * 0.5f;
            Vector3 dir = to - from;
            Vector3 control = mid + new Vector3(-dir.y, dir.x, 0f) * curve;
            yield return Tween.Run(duration, k =>
            {
                if (t == null) return;
                t.position = Tween.Bezier(from, control, to, k);
                t.localScale = Vector3.one * Mathf.LerpUnclamped(fromScale, toScale, k);
            }, Ease.OutCubic);
            if (flyer != null) Despawn(flyer.gameObject);
        }

        /// <summary>Mờ đi + co lại rồi tự huỷ.</summary>
        private IEnumerator FadeShrink(CardView flyer, float duration)
        {
            var group = flyer.gameObject.AddComponent<CanvasGroup>();
            Transform t = flyer.transform;
            yield return Tween.Run(duration, k =>
            {
                if (t == null) return;
                group.alpha = 1f - k;
                t.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k);
            }, Ease.OutQuad);
            if (flyer != null) Despawn(flyer.gameObject);
        }

        private static bool SameCard(Card a, Card b) =>
            a == null ? b == null : b != null && a.ToString() == b.ToString() && a.FaceDown == b.FaceDown && a.IceLayers == b.IceLayers;

    }
}

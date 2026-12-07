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
        // ------------------------------------------------------------------ Booster (bước D3)

        /// <summary>
        /// Bước D3 — Hoàn tác: lá trên tay (rút sau lượt đó) bay lại ô KẾ TIẾP; lá do lượt đó sinh ra mờ đi + co lại;
        /// lá vừa đặt bay ngược từ ô về tay; lá bị ghép / ♠ dọn mất hiện lại tại chỗ; điểm đếm lùi, BỘ BÀI về số cũ.
        /// Gọi SAU khi Core đã hoàn tác (<paramref name="after"/> = bàn mới), TRƯỚC khi vẽ lại. Chạm = tua nhanh.
        /// </summary>
        /// <param name="before">Bản sao bàn đang hiển thị (trước khi hoàn tác).</param>
        /// <param name="handBefore">Piece đang trên tay trước khi hoàn tác.</param>
        /// <param name="deckAfter">Số BỘ BÀI sau khi hoàn tác (Level); âm = không có.</param>
        public IEnumerator PlayUndo(UndoEvent undo, Core.Model.Board before, Core.Model.Board after, Piece handBefore, int deckAfter, int savedBest)
        {
            IsPlaying = true;
            if (fastForwardCatcher != null) fastForwardCatcher.SetActive(true);
            AudioService.Play(SfxId.BoosterUndo, vary: false);
            float d = Scaled(boosterFlyDuration);
            Piece piece = undo.CurrentPiece;

            // 1. Tay → KẾ TIẾP
            hudView.SetNext((Piece)null);
            if (handBefore != null)
            {
                float size = handView.CardSizeFor(handBefore);
                float endScale = size > 0f ? hudView.NextCardRect.rect.width / size : 0.5f;
                for (int i = 0; i < handBefore.Count; i++)
                {
                    Card card = handBefore.Cards[i];
                    int slot = ReferenceEquals(card, handBefore.First) ? 0 : 1;
                    Vector3 from = handView.HomeCardCenterWorld(handBefore, i);
                    StartCoroutine(FlyCard(SpawnCard(card, from, size, true), from, hudView.NextCardCenterWorld(slot), 1f, endScale, d, 0f));
                }
            }
            handView.SetCurrent((Piece)null);

            // 2. Ô khác nhau giữa trước / sau
            var placedCard = new Dictionary<CellPos, Card>();
            if (piece != null)
                for (int slot = 0; slot < piece.Count && slot < undo.PlacedCells.Count; slot++)
                    placedCard[undo.PlacedCells[slot]] = slot == 0 ? piece.First : piece.Second;
            var restored = new List<(CellView cell, Card card)>();
            foreach (CellPos p in after.AllPositions())
            {
                Card was = before.GetCard(p), now = after.GetCard(p);
                if (SameCard(was, now)) continue;
                CellView cell = boardView.GetCell(p);
                if (cell == null) continue;
                if (was != null)
                {
                    bool isPlacedCard = placedCard.TryGetValue(p, out Card pc) && SameCard(was, pc);
                    if (!isPlacedCard) StartCoroutine(FadeShrink(SpawnCard(was, cell.CenterWorld, CellSize(p), false), d));
                    cell.ShowCard(null);
                }
                if (now != null) restored.Add((cell, now));
            }

            // 3. Lá vừa đặt: ô → tay
            if (piece != null)
            {
                float toSize = handView.CardSizeFor(piece);
                for (int i = 0; i < piece.Count; i++)
                {
                    Card card = piece.Cards[i];
                    int slot = ReferenceEquals(card, piece.First) ? 0 : 1;
                    if (slot >= undo.PlacedCells.Count) continue;
                    CellPos at = undo.PlacedCells[slot];
                    CellView cell = boardView.GetCell(at);
                    Vector3 from = cell != null ? cell.CenterWorld : handView.HomeCenterWorld;
                    float fromScale = toSize > 0f ? CellSize(at) / toSize : 1f;
                    StartCoroutine(FlyCard(SpawnCard(card, from, toSize, true), from, handView.HomeCardCenterWorld(piece, i),
                        fromScale, 1f, d, 0.25f));
                }
            }

            hudView.AnimateScore(undo.ScoreBefore, undo.ScoreAfter, Scaled(scoreCountDuration), savedBest);
            if (levelHud != null && deckAfter >= 0) levelHud.SetDeck(deckAfter, animate: true);
            yield return Tween.Delay(d);

            // 4. Lá hiện lại + tay + KẾ TIẾP
            foreach ((CellView cell, Card card) in restored)
            {
                cell.ShowCard(card);
                Transform t = cell.CardView.transform;
                StartCoroutine(Tween.Scale(t, Vector3.one * 0.3f, Vector3.one, Scaled(createPopDuration), Ease.OutBack));
            }
            handView.SetCurrent(piece);
            yield return hudView.PopNext(undo.NextPiece, Scaled(drawDuration));
            foreach ((CellView cell, Card _) in restored)
                if (cell != null) cell.CardView.transform.localScale = Vector3.one;
            EndPlaying();
        }

        /// <summary>
        /// Bước D3 — Đổi lá: Piece trên tay bay vòng lên ô KẾ TIẾP, Piece KẾ TIẾP bay vòng xuống tay (2 đường cong ngược nhau).
        /// </summary>
        public IEnumerator PlaySwap(SwapEvent swap, Piece oldCurrent)
        {
            IsPlaying = true;
            if (fastForwardCatcher != null) fastForwardCatcher.SetActive(true);
            AudioService.Play(SfxId.BoosterSwap, vary: false);
            float d = Scaled(boosterFlyDuration * 1.2f);
            handView.SetCurrent((Piece)null);
            // Docs 114: khối về KẾ TIẾP nằm ngang gốc (Cards[0] = lá ① trái) → lấy ô đích theo bố cục KẾ TIẾP mới rồi mới ẩn
            Vector3[] nextSources = { hudView.NextCardCenterWorld(0), hudView.NextCardCenterWorld(1) }; // khối đang ở KẾ TIẾP
            hudView.SetNext(swap.NextPiece);
            Vector3[] nextTargets = { hudView.NextCardCenterWorld(0), hudView.NextCardCenterWorld(1) };
            hudView.SetNext((Piece)null);

            if (oldCurrent != null)
            {
                float size = handView.CardSizeFor(oldCurrent);
                float endScale = size > 0f ? hudView.NextCardRect.rect.width / size : 0.5f;
                for (int i = 0; i < oldCurrent.Count; i++)
                {
                    Card card = oldCurrent.Cards[i];
                    int slot = i == 0 ? 0 : 1;
                    Vector3 from = handView.HomeCardCenterWorld(oldCurrent, i);
                    StartCoroutine(FlyCard(SpawnCard(card, from, size, true), from, nextTargets[slot], 1f, endScale, d, 0.35f));
                }
            }
            Piece newCurrent = swap.CurrentPiece;
            if (newCurrent != null)
            {
                float size = handView.CardSizeFor(newCurrent);
                float startScale = size > 0f ? hudView.NextCardRect.rect.width / size : 0.5f;
                for (int i = 0; i < newCurrent.Count; i++)
                {
                    Card card = newCurrent.Cards[i];
                    int slot = ReferenceEquals(card, newCurrent.First) ? 0 : 1;
                    Vector3 from = nextSources[slot];
                    StartCoroutine(FlyCard(SpawnCard(card, from, size, true), from, handView.HomeCardCenterWorld(newCurrent, i),
                        startScale, 1f, d, -0.35f));
                }
            }
            yield return Tween.Delay(d);
            handView.SetCurrent(newCurrent);
            hudView.SetNext(swap.NextPiece);
            EndPlaying();
        }

        /// <summary>
        /// Bước D4 — Búa: búa vàng giáng xuống ô (xoay nhẹ) → lá vỡ văng ra như ♠ + tia lửa + rung nhẹ.
        /// Gọi SAU khi Core đã xoá lá, TRƯỚC khi vẽ lại.
        /// </summary>
        public IEnumerator PlayHammer(HammerEvent hammer)
        {
            IsPlaying = true;
            CellView cell = boardView.GetCell(hammer.Cell);
            if (cell != null && hammerSprite != null && fxLayer != null)
            {
                float size = CellSize(hammer.Cell) * 1.1f;
                var go = new GameObject("Búa", typeof(RectTransform)) { layer = fxLayer.gameObject.layer };
                var rt = (RectTransform)go.transform;
                rt.SetParent(fxLayer, false);
                rt.sizeDelta = Vector2.one * size;
                var img = go.AddComponent<Image>();
                img.sprite = hammerSprite;
                img.preserveAspect = true;
                img.raycastTarget = false;
                _spawned.Add(go);
                Vector3 target = cell.CenterWorld + cell.RectTransform.TransformVector(new Vector3(size * 0.35f, size * 0.35f, 0f));
                Vector3 from = target + cell.RectTransform.TransformVector(new Vector3(size * 0.6f, size * 0.9f, 0f));
                yield return Tween.Run(Scaled(0.22f), k =>
                {
                    if (rt == null) return;
                    rt.position = Vector3.LerpUnclamped(from, target, k);
                    rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-35f, 25f, k));
                }, Ease.InCubic);
                Despawn(go);
            }

            AudioService.Play(SfxId.BoosterHammerHit, vary: false);
            Haptics.Pulse();
            if (cell != null && hammer.StoneHp > 0) // bước E1: Búa phá đá (không điểm, tính mục tiêu)
            {
                _turnStones.Clear();
                _turnStones.Add(hammer.Cell);
                yield return PlayStoneBroken(new StoneBrokenEvent(hammer.Cell, hammer.StoneHp, hammer.StoneHp, 0, false));
                foreach (GoalProgressEvent g in hammer.GoalChanges)
                    if (levelHud != null) StartCoroutine(PlayGoal(g, hammer.Cell));
                if (hammer.Won)
                {
                    while (_goalFlights > 0) yield return null;
                    yield return Tween.Delay(Scaled(0.3f));
                }
                else yield return Tween.Delay(Scaled(0.2f));
            }
            if (cell != null && hammer.Card != null)
            {
                CardView flyer = SpawnCard(hammer.Card, cell.CenterWorld, CellSize(hammer.Cell), false);
                cell.ShowCard(null);
                if (fxTheme != null && fxTheme.spark != null)
                    Fx.Burst(fxTheme.spark, cell.CenterWorld, GoldColor, Spray(10, 14f, 26f, 180f, 340f, 220f, 0.5f));
                if (screenShake) Shaker.Shake(shakeLight, Scaled(shakeDuration));
                yield return FlyAway(flyer, Quaternion.Euler(0f, 0f, Random.Range(-35f, 35f)) * Vector3.up, Scaled(spadeBlastDuration));
            }
            IsPlaying = false;
        }

    }
}

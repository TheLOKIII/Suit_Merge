using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Progress;
using SuitMerge.Core.Session;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Board;
using SuitMerge.View.Boosters;
using SuitMerge.View.Hand;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using SuitMerge.View.Skins;
using SuitMerge.View.Tutorial;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.App
{
    public partial class GameBootstrap
    {
        // ------------------------------------------------------------------ Hướng dẫn (bước C2)

        /// <summary>
        /// Hiện / ẩn lớp hướng dẫn cho <paramref name="step"/> (null = ẩn). Vùng sáng trên bàn = khung bao các ô từ FocusFrom tới
        /// FocusTo, lề 8, bo 16 (1 ô: bo 22) như Figma 65–67; khay tay / ô MỤC TIÊU là vùng cố định do bộ dựng đặt.
        /// </summary>
        private void ShowTutorial(TutorialStep step)
        {
            if (tutorialOverlay == null) return;
            if (step == null)
            {
                _shownStep = null;
                if (tutorialOverlay.IsShown) tutorialOverlay.Hide();
                return;
            }
            if (step.TapToContinue) handView.Interactable = false; // "Chạm để chơi tiếp": chưa cho kéo lá
            if (ReferenceEquals(step, _shownStep) && tutorialOverlay.IsShown) return;
            _shownStep = step;
            Canvas.ForceUpdateCanvases(); // Docs 116: bố cục (co giãn theo màn, khay vừa vào chỗ) cập nhật xong rồi mới đo

            var holes = new List<TutorialOverlay.Hole>();
            if (step.FocusFrom.HasValue)
            {
                CellView a = boardView.GetCell(step.FocusFrom.Value);
                CellView b = boardView.GetCell(step.FocusTo ?? step.FocusFrom.Value);
                if (a != null && b != null) holes.Add(TutorialOverlay.Hole.Span(a.RectTransform, b.RectTransform, 8f, a == b ? 22f : 16f));
            }

            Vector3? from = null, to = null;
            CellView target = step.Path && step.HandPointer.HasValue ? boardView.GetCell(step.HandPointer.Value) : null;
            if (target != null)
            {
                // Figma 65: từ mép trên lá trên tay tới mép dưới ô đích
                var corners = new Vector3[4];
                target.RectTransform.GetWorldCorners(corners);
                to = (corners[0] + corners[3]) * 0.5f;
                Vector3 up = handView.transform.TransformVector(new Vector3(0f, handView.CardSize * 0.5f, 0f));
                from = handView.HomeCenterWorld + up;
            }

            int index = 0, count = 0;
            foreach (TutorialStep t in CurrentLevel.Tutorial)
            {
                if (!t.HasSpotlight) continue;
                count++;
                if (ReferenceEquals(t, step)) index = count;
            }
            string counter = step.HasSpotlight && count > 1 ? Loc.Format("tutorial.step", index, count) : null;
            tutorialOverlay.Show(step.Text.Get(Loc.Language), holes, step.FocusHand, step.FocusGoal, from, to, counter, step.TapToContinue);
        }

        /// <summary>"Chạm để chơi tiếp" → tắt bước, mở tay; xong bước cuối của hướng dẫn "chỉ lần đầu" → lưu đã xem.</summary>
        private void OnTutorialContinue()
        {
            if (!IsLevel || !_session.IsStarted) return;
            _tutorialDismissedTurn = _session.Turn;
            LevelData level = CurrentLevel;
            bool later = false;
            foreach (TutorialStep t in level.Tutorial)
                if (t.Turn > _session.Turn + 1) later = true;
            if (level.TutorialOnce && !later)
            {
                SaveData.SetTutorialSeen(level.Id, true);
                AnalyticsService.LogTutorialComplete(level.Id);
                Debug.Log($"[Suit Merge] Đã xem xong hướng dẫn L{level.Id} — lần sau chơi tự do");
            }
            ShowTutorial(null);
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        // ------------------------------------------------------------------ Kéo-thả

        private void OnCardDragged(Vector2 cardCenter)
        {
            if (hintPointer != null) hintPointer.Hide();

            CellView hover = null;
            PlacementPreview preview = null;
            if (_turnRoutine == null
                && _session.Status == GameStatus.Playing
                && boardView.TryGetCellAt(cardCenter, out CellView cell))
            {
                hover = cell;
                preview = GetPreview(cell.Pos);
            }

            if (hover == _hoverCell) return;
            _hoverCell = hover;
            bool valid = preview != null && preview.Valid;
            // M4.5: khối đôi → ô dưới lá ① + ô của lá ② (theo hướng khối) cùng sáng / cùng báo không thả được
            CellView second = SecondCellOf(hover);
            boardView.SetHighlight(valid ? hover : null, valid ? second : null);
            // Bước 4.5: ô không thả được (có lá / khóa / không phải ô gợi ý) → overlay Invalid
            boardView.SetInvalid(hover != null && !valid ? hover : null, hover != null && !valid ? second : null);
            // Xem trước: chỉ làm sáng NHÓM ĐẦU TIÊN sẽ merge với lá đang kéo (quyết định bước 2.5)
            if (!valid) preview = null;
            boardView.SetPreview(preview?.FirstGroupCells);
            // Bước 1.4 — hiệu ứng chất của bước merge đầu: icon chất sáng lên, ♠ tô đỏ 3×3, ♣ tô xanh ô sinh lá
            boardView.SetZones(DangerCells(preview), preview?.ClubSpawnCell);
            // Bước E4: hiệu ứng đến từ ô ấn → ô ấn sáng (icon chất trên tay không sáng vì không phải chất của lá)
            boardView.SetSigilPreview(preview?.SigilCell);
            handView.SetSuitHighlight(preview != null && preview.FirstEffectSuit != Suit.None && !preview.SigilCell.HasValue);
        }

        /// <summary>
        /// Vùng ♠ tô đỏ khi kéo: vùng 3×3 TRỪ các lá của nhóm merge (chúng bị merge chứ không bị ♠ xóa,
        /// giữ viền vàng cho rõ).
        /// </summary>
        private static List<CellPos> DangerCells(PlacementPreview preview)
        {
            if (preview == null || preview.SpadeArea.Count == 0) return null;
            var cells = new List<CellPos>(preview.SpadeArea);
            foreach (CellPos p in preview.FirstGroupCells) cells.Remove(p);
            return cells;
        }

        private PlacementPreview GetPreview(CellPos pos)
        {
            if (!_previewCache.TryGetValue(pos, out PlacementPreview preview))
            {
                preview = _session.PreviewPiece(pos);
                _previewCache[pos] = preview;
            }
            return preview;
        }

        private void OnCardDropped(Vector2 cardCenter)
        {
            ClearDragFeedback();
            if (_turnRoutine != null || _session.Status != GameStatus.Playing) return;
            if (!boardView.TryGetCellAt(cardCenter, out CellView cell)) // thả ngoài bàn → lá bay về tay + lắc (Animation phần 2)
            {
                UpdateHint();
                return;
            }

            if (SwapGuideLocked) // Docs 108 (L12): đang dạy Đổi — lá trên tay chưa được đặt, phải bấm Đổi trước
            {
                AudioService.Play(SfxId.BoosterDenied);
                UpdateHint();
                return;
            }
            TurnResult result = _session.PlacePiece(cell.Pos);
            if (!result.Accepted) // ô có lá / ô khóa / không phải ô gợi ý → lá bay về tay + lắc (Animation phần 2)
            {
                UpdateHint();
                return;
            }
            handView.ClaimDrop(); // Animation phần 2: lá đứng yên chỗ thả → EventPlayer cho trượt vào ô
            if (boosters != null) boosters.OnTurnPlayed(); // bước D3: gợi ý 1 lượt (L4) tắt khi đặt lá
            _hammerFollowCell = null; // 14/12: bước "đặt lá vào ô vừa đập" xong
            ShowTutorial(null);   // bước C2: đặt xong → tắt lớp hướng dẫn trong lúc diễn lượt

            if (eventPlayer != null) _turnRoutine = StartCoroutine(PlayTurn(result));
            else
            {
                RefreshAll();
                if (!TryOfferRevive()) AfterTurnEnded();
            }
        }

        /// <summary>Khoá tay → phát animation → vẽ lại từ Core → thắng / thua thì chờ rồi hiện popup, không thì mở khoá.</summary>
        private IEnumerator PlayTurn(TurnResult result)
        {
            handView.Interactable = false;
            boardView.SetHints(null);
            int savedBest = SaveData.EndlessBest;
            yield return eventPlayer.Play(result.Events, savedBest);
            _turnRoutine = null;
            RefreshAll();

            if (_session.Status != GameStatus.Playing)
            {
                yield return new WaitForSeconds(eventPlayer.GameOverDelay);
                if (TryOfferRevive()) yield break; // bước C1: hỏi hồi sinh trước, chưa diễn hiệu ứng thua
                // Animation phần 4: HOÀN THÀNH! + pháo giấy / các lá rung + bàn tối dần — rồi mới hiện popup
                if (_session.Status == GameStatus.Won) yield return eventPlayer.PlayWin();
                else yield return eventPlayer.PlayLose();
                AfterTurnEnded();
            }
            else
            {
                handView.Interactable = true;
                UpdateHint();
            }
        }

        /// <summary>Ván kết thúc sau lượt vừa rồi: Level → popup Hoàn thành / Hết lá; Endless → Game Over như cũ.</summary>
        private void AfterTurnEnded()
        {
            if (_session.Status == GameStatus.Playing) return;
#if UNITY_EDITOR
            EndMeasurement();
#endif
            handView.Interactable = false;
            // M4.5: hết chỗ cho khối đôi → popup HẾT CHỖ! trước (M5 thêm nút Swap / Hammer cứu); bỏ cuộc mới tới popup thua
            if (_session.Status == GameStatus.Lost && _session.LoseReason == LoseReason.NoSpaceForPair && pairNoSpacePopup != null)
            {
                Debug.Log($"[Suit Merge] Hết chỗ cho khối đôi {_session.CurrentPiece} — điểm {_session.Score}");
                pairNoSpacePopup.Show(_session.CurrentPiece);
                return;
            }
            if (!IsLevel)
            {
                AdService.RecordRoundFinished(IsDevLevel || IsTrial, 0);
                HandleGameOver();
                return;
            }

            LevelData level = CurrentLevel;
            AdService.RecordRoundFinished(IsDevLevel || IsTrial, level.Id);
            if (_session.Status == GameStatus.Won)
            {
                // Bước K1: lưu tiến độ (mở level kế) + cộng coin thưởng. Bước E: màn thử vật cản thì không.
                int coins = IsDevLevel ? 0 : ProgressRules.RewardCoins(level.Reward, HardnessRules.Of(level)); // Docs 124: KHÓ ×2, RẤT KHÓ ×3
                if (!IsDevLevel)
                {
                    SaveData.HighestLevelCleared = ProgressRules.AfterWin(SaveData.HighestLevelCleared, level.Id);
                    SaveData.AddCoins(coins);
                }
                hudView.SetCoins(SaveData.Coins);
                if (!IsDevLevel && !IsTrial)
                    AnalyticsService.LogLevelComplete(level.Id, HardnessRules.Of(level).ToString(), _session.Score, _session.Turn, _revivedThisRound);
                Debug.Log($"[Suit Merge] Level {level.Id} THẮNG — điểm {_session.Score}, lượt {_session.Turn}, +{coins} coin (tổng {SaveData.Coins})");
                _pendingFinish = !IsDevLevel && !_levels.HasNext(_levelIndex) && !SaveData.FinishSeen; // bước F4
                // Docs 116: người chơi mới chưa qua L10 → chỉ MÀN TIẾP THEO (vẫn về Home được qua Tạm dừng)
                levelCompletePopup.Show(level.Id, _session.Score, coins, HomeAllowed);
            }
            else
            {
                if (!IsDevLevel && !IsTrial)
                    AnalyticsService.LogLevelFail(level.Id, HardnessRules.Of(level).ToString(), _session.LoseReason.ToString(), _session.Score, _session.Turn, _revivedThisRound);
                Debug.Log($"[Suit Merge] Level {level.Id} THUA ({_session.LoseReason}) — điểm {_session.Score}");
                ShowLevelFail();
            }
        }

    }
}

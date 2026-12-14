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
        // ------------------------------------------------------------------ Booster (bước D2)

        /// <summary>Level / Vô tận / chơi thử theme (quyết định mở booster).</summary>
        public BoosterContext BoosterContext => IsTrial ? BoosterContext.Trial : IsLevel ? BoosterContext.Level : BoosterContext.Endless;

        /// <summary>Level đang chơi (0 = Vô tận).</summary>
        public int LevelId => CurrentLevel?.Id ?? 0;

        /// <summary>Đang chờ người chơi (không diễn lượt / màn vào / popup / kéo lá) → bấm ô booster được.</summary>
        public bool BoostersIdle =>
            _session.IsStarted && _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null
            && handView.Interactable && !handView.IsDragging && !_boosterModal && !_hammerMode
            && (screenFader == null || !screenFader.IsRunning);

        /// <summary>Popup booster mở / đóng: khoá / mở tay kéo lá.</summary>
        public void SetBoosterModal(bool open)
        {
            _boosterModal = open;
            if (open)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                if (hintPointer != null) hintPointer.Hide();
                return;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        public void RefreshCoins() => hudView.SetCoins(SaveData.Coins);

        /// <summary>
        /// Dùng booster qua Core (D2: Hoàn tác, Đổi lá) rồi vẽ lại bàn / tay / KẾ TIẾP / HUD / mục tiêu / bộ bài.
        /// Trả false nếu Core từ chối (không trừ lượt). Hiệu ứng riêng của từng booster: bước D3 / D4.
        /// </summary>
        public bool UseBooster(BoosterType type)
        {
            Core.Model.Board boardBefore = _session.Board.Clone();
            Piece handBefore = _session.CurrentPiece?.Clone();
            BoosterUsedEvent used = null;
            switch (type)
            {
                case BoosterType.Undo: used = _session.UseUndo(); break;
                case BoosterType.Swap: used = _session.UseSwap(); break;
                case BoosterType.Joker: used = _session.UseJoker(); break;
            }
            if (used == null) return false;
            AnalyticsService.LogBoosterUse(type.ToString(), LevelId);
            Debug.Log($"[Suit Merge] Booster — {used}");
            ClearDragFeedback();
            _previewCache.Clear();
            if (eventPlayer == null)
            {
                AudioService.Play(type == BoosterType.Undo ? SfxId.BoosterUndo : SfxId.BoosterSwap);
                RefreshAll();
                return true;
            }
            StopTurn();
            _turnRoutine = StartCoroutine(BoosterRoutine(used, boardBefore, handBefore));
            return true;
        }

        /// <summary>Bước D3: khoá tay → hiệu ứng Hoàn tác / Đổi lá → vẽ lại từ Core → mở tay.</summary>
        private IEnumerator BoosterRoutine(BoosterUsedEvent used, Core.Model.Board boardBefore, Piece handBefore)
        {
            handView.Interactable = false;
            if (hintPointer != null) hintPointer.Hide();
            boardView.SetHints(null);
            ShowTutorial(null);
            if (used is UndoEvent undo)
                yield return eventPlayer.PlayUndo(undo, boardBefore, _session.Board, handBefore,
                    _session.CardsLeftInDeck ?? -1, SaveData.EndlessBest);
            else if (used is SwapEvent swap)
                yield return eventPlayer.PlaySwap(swap, handBefore);
            else if (used is JokerEvent joker)
                yield return eventPlayer.PlayJoker(joker);
            else if (used is HammerEvent hammer)
            {
                yield return eventPlayer.PlayHammer(hammer);
                // Bước E2 / E3: Búa lật Lá úp / phá Băng → lật / tan + merge nối tiếp (nếu có) + mục tiêu, phát như 1 lượt
                if (hammer.FollowUp.Count > 0) yield return eventPlayer.Play(hammer.FollowUp, SaveData.EndlessBest);
            }
            _turnRoutine = null;
            if (used is JokerEvent) BeginJokerNag();
            RefreshAll();
            if (used is HammerEvent h && h.Won) // bước E1 / E2: Búa phá viên đá / lật lá úp cuối của mục tiêu → thắng
            {
                handView.Interactable = false;
                yield return new WaitForSeconds(eventPlayer.GameOverDelay);
                yield return eventPlayer.PlayWin();
                AfterTurnEnded();
                yield break;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && !_boosterModal;
            UpdateHint();
        }

        // ------------------------------------------------------------------ Bước D4: Búa chọn mục tiêu · Joker nhắc đặt

        public bool InHammerMode => _hammerMode;

        /// <summary>Vào chế độ chọn mục tiêu Búa (Figma 68). <paramref name="onHit"/> = trừ lượt khi đập trúng.</summary>
        public bool BeginHammer(System.Action onHit)
        {
            if (!BoostersIdle || _session.CanUse(BoosterType.Hammer) != BoosterDenyReason.None) return false;
            _hammerMode = true;
            _onHammerHit = onHit;
            _targetCells = new List<CellPos>();
            foreach (CellPos p in _session.Board.AllPositions())
                if (_session.CanUse(BoosterType.Hammer, p) == BoosterDenyReason.None) _targetCells.Add(p);
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            ShowTutorial(null);
            if (targetOverlay != null) targetOverlay.Show(BoosterType.Hammer, Loc.Get("booster.target_hammer"), choose: true);
            if (boosters != null)
            {
                boosters.SetSelected(BoosterType.Hammer);
                boosters.RaiseAboveOverlay(BoosterType.Hammer); // Docs 106: bấm lại ô Búa (nổi trên lớp tối) = huỷ
            }
            AudioService.Play(SfxId.BoosterHammerReady, vary: false);
            boardView.SetHints(_targetCells);
            UpdateHint(); // Docs 104: đang hướng dẫn Búa → bàn tay chạm ô cần đập
            return true;
        }

        /// <summary>Bấm lại ô Búa → thoát, không trừ lượt. Docs 106: chạm vùng tối / ô không đập được không huỷ nữa.</summary>
        public void CancelHammer()
        {
            if (!_hammerMode) return;
            EndHammer();
            if (boosters != null && boosters.Guiding == BoosterType.Hammer) boosters.PointAt(BoosterType.Hammer, untilUsed: true); // tay quay lại ô Búa
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null && !_boosterModal;
            UpdateHint();
        }

        private void EndHammer()
        {
            if (!_hammerMode && (targetOverlay == null || !targetOverlay.IsShown || _jokerNag)) return;
            _hammerMode = false;
            _onHammerHit = null;
            if (!_jokerNag) _targetCells = null;
            if (targetOverlay != null && !_jokerNag) targetOverlay.Hide();
            if (boosters != null)
            {
                boosters.SetSelected(null);
                boosters.RaiseAboveOverlay(null);
            }
            boardView.SetHints(null);
        }

        /// <summary>
        /// 14/12 (dạy Búa L18): ô vừa đập trong lần "dùng thử" Búa. Còn giá trị (và đặt lá trên tay vào đó ghép được) →
        /// lớp hướng dẫn soi ô này + bàn tay kéo từ lá trên tay tới; đặt lá xong / vào màn mới thì xoá.
        /// </summary>
        private CellPos? _hammerFollowCell;

        /// <summary>Bước hướng dẫn tạm (không nằm trong file level) cho <see cref="_hammerFollowCell"/>; null = không hiện.</summary>
        private TutorialStep _hammerFollowStep;

        private TutorialStep HammerFollowStep()
        {
            if (!(_hammerFollowCell is CellPos cell)) return _hammerFollowStep = null;
            if (!_session.Board.IsPlaceable(cell) || _session.CurrentPiece == null || _session.SuggestPlacement() != cell)
            {
                _hammerFollowCell = null; // lá trên tay không ghép được ở đó → thôi chỉ
                return _hammerFollowStep = null;
            }
            // giữ nguyên 1 đối tượng: lớp hướng dẫn chỉ dựng lại khi bước đổi (không chớp mỗi lần UpdateHint)
            if (_hammerFollowStep != null && _hammerFollowStep.HandPointer == cell) return _hammerFollowStep;
            string text = Loc.Get("tutorial.hammer_follow");
            return _hammerFollowStep = new TutorialStep
            {
                Turn = _session.Turn + 1,
                Text = new LocalizedText { Vi = text, En = text },
                HandPointer = cell,
                FocusFrom = cell,
                FocusTo = cell,
                FocusHand = true,
                Path = true,
            };
        }

        private void OnHammerTap(Vector2 screenPoint)
        {
            if (!_hammerMode) return;
            if (!boardView.TryGetCellAt(screenPoint, out CellView cell) ||
                _session.CanUse(BoosterType.Hammer, cell.Pos) != BoosterDenyReason.None)
            {
                // Docs 106: chạm ô không đập được → báo nhẹ, vẫn ở chế độ chọn (huỷ = bấm lại ô Búa)
                AudioService.Play(SfxId.BoosterDenied);
                return;
            }
            System.Action onHit = _onHammerHit;
            bool guided = boosters != null && boosters.Guiding == BoosterType.Hammer;
            HammerEvent hit = _session.UseHammer(cell.Pos);
            // 14/12 (dạy Búa L18): đập thử xong → chỉ tiếp từ lá trên tay vào ô vừa trống (nếu đặt đó ghép được)
            _hammerFollowCell = guided && hit != null ? cell.Pos : (CellPos?)null;
            EndHammer();
            if (hit == null)
            {
                CancelHammer();
                return;
            }
            onHit?.Invoke();
            AnalyticsService.LogBoosterUse(BoosterType.Hammer.ToString(), LevelId);
            if (boosters != null) boosters.EndGuide(BoosterType.Hammer);
            Debug.Log($"[Suit Merge] Booster — {hit}");
            _previewCache.Clear();
            if (eventPlayer == null)
            {
                RefreshAll();
                handView.Interactable = _session.Status == GameStatus.Playing;
                return;
            }
            StopTurn();
            _turnRoutine = StartCoroutine(BoosterRoutine(hit, null, null));
        }

        private List<CellPos> EmptyCells()
        {
            var cells = new List<CellPos>();
            foreach (CellPos p in _session.Board.AllPositions())
                if (_session.Board.IsPlaceable(p)) cells.Add(p);
            return cells;
        }

        /// <summary>Figma 69: băng "Kéo Joker vào một ô trống" + ô trống sáng viền (không chặn chạm) tới khi đặt Joker.</summary>
        private void BeginJokerNag()
        {
            _jokerNag = true;
            _targetCells = EmptyCells();
            if (targetOverlay != null) targetOverlay.Show(BoosterType.Joker, Loc.Get("booster.target_joker"), choose: false);
        }

        private void EndJokerNag()
        {
            if (!_jokerNag) return;
            _jokerNag = false;
            if (boosters != null) boosters.EndGuide(BoosterType.Joker);
            if (!_hammerMode)
            {
                _targetCells = null;
                if (targetOverlay != null) targetOverlay.Hide();
            }
        }

        /// <summary>Popup 29 MUA COIN → hỏi "RỜI VÁN?" (câu hỏi Cửa hàng); không có popup hỏi thì đi luôn.</summary>
        public void AskLeaveForShop()
        {
            if (leavePopup == null)
            {
                LeaveForShop();
                return;
            }
            SetBoosterModal(true);
            leavePopup.Show(endless: !IsLevel, forShop: true);
        }

        /// <summary>Bỏ ván (không tính thua; Vô tận vẫn tính kỷ lục) → Home, Cửa hàng mục Coin.</summary>
        private void LeaveForShop()
        {
#if UNITY_EDITOR
            EndMeasurement("Về cửa hàng");
#endif
            if (!IsLevel) SubmitEndlessScore("Bỏ ván để mua coin");
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            SceneFlow.GoShopCoins();
        }

        // ------------------------------------------------------------------ Hồi sinh (bước C1)

        /// <summary>Ván vừa thua và còn hồi sinh được → mở popup HỒI SINH (trả true). Không thì false (vào màn thua).</summary>
        private bool TryOfferRevive()
        {
            if (revivePopup == null || _session.Status != GameStatus.Lost) return false;
            RevivePlan plan = _session.PlanRevive();
            if (plan == null) return false;
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            Debug.Log($"[Suit Merge] Mời hồi sinh — {plan}");
            revivePopup.Show(plan, endless: !IsLevel);
            return true;
        }

        /// <summary>XEM QUẢNG CÁO → quảng cáo thưởng Unity Ads → xem xong thì hồi sinh; lỗi / mất mạng báo ngay trên popup (Q3-A).</summary>
        private void OnReviveWatch()
        {
            AdService.ShowRewarded(watched =>
            {
                if (this == null) return;
                AnalyticsService.LogRewardedAd("revive", watched);
                if (!watched)
                {
                    if (revivePopup != null) revivePopup.ShowAdUnavailable(Loc.Get("ad.unavailable_body"));
                    return;
                }
                revivePopup.Hide();
                StopTurn();
                _turnRoutine = StartCoroutine(ReviveRoutine(_session.CurrentPiece?.Clone()));
            });
        }

        private IEnumerator ReviveRoutine(Piece before)
        {
            ReviveEvent revive = _session.Revive();
            if (revive == null) // không hồi sinh được nữa (không xảy ra nếu popup mở đúng lúc) → thua như thường
            {
                _turnRoutine = null;
                AfterTurnEnded();
                yield break;
            }
            _revivedThisRound = true;
            Debug.Log($"[Suit Merge] Hồi sinh — {revive}");
            _previewCache.Clear();
            if (eventPlayer != null) yield return eventPlayer.PlayRevive(revive, before);
            _turnRoutine = null;
            RefreshAll();
            if (revive.Won && eventPlayer != null) // bước E5: gỡ bom khi hồi sinh làm xong mục tiêu Gỡ Bom → thắng
            {
                yield return eventPlayer.PlayWin();
                AfterTurnEnded();
                yield break;
            }
            if (_session.Status != GameStatus.Playing) // phòng hờ: vẫn kẹt → thua (đã dùng lượt hồi sinh)
            {
                AfterTurnEnded();
                yield break;
            }
            handView.Interactable = true;
            UpdateHint();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Bước C1 — chỉ Editor (menu Suit Merge › Hồi sinh (thử)): ép thua ngay để thử popup HỒI SINH.
        /// Bàn đầy: lấp mọi ô trống bằng lá 2–5 · Hết bài (Level): bỏ lá trên tay + UP NEXT (deck còn lá thì +5 cộng thêm vào số còn lại) ·
        /// Khối đôi: lấp ô trống xen kẽ (không còn 2 ô kề nhau) + đưa khối đôi lên tay.
        /// </summary>
        public void DevForceLose(LoseReason reason)
        {
            if (!_session.IsStarted || _session.Status != GameStatus.Playing || _turnRoutine != null || _introRoutine != null)
            {
                Debug.LogWarning("[Suit Merge] Thử hồi sinh: chờ ván đang chơi (không có animation / popup) rồi bấm lại.");
                return;
            }
            var rng = new System.Random();
            Suit[] suits = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };
            Card Low() => new Card((Rank)rng.Next(2, 6), suits[rng.Next(suits.Length)]);
            Board board = _session.Board;
            switch (reason)
            {
                case LoseReason.BoardFull:
                    foreach (CellPos p in board.AllPositions())
                        if (board.IsPlaceable(p)) _session.SetCell(p, Low());
                    break;
                case LoseReason.OutOfCards:
                    if (!IsLevel)
                    {
                        Debug.LogWarning("[Suit Merge] Thử hồi sinh: Endless không bao giờ hết bài — hãy vào 1 level.");
                        return;
                    }
                    _session.SetHand((Piece)null, null);
                    break;
                default:
                    foreach (CellPos p in board.AllPositions())
                        if (board.IsPlaceable(p) && (p.Row + p.Col) % 2 == 1) _session.SetCell(p, Low());
                    _session.SetHand(Piece.Pair(Low(), Low()), _session.NextPiece);
                    break;
            }
            Debug.Log($"[Suit Merge] Thử hồi sinh: ép thua {_session.LoseReason}");
            RefreshAll();
            if (_session.Status == GameStatus.Playing) return;
            if (!TryOfferRevive()) AfterTurnEnded();
        }
#endif

        /// <summary>BỎ QUA → hiệu ứng thua (lá rung, bàn tối) → màn thua như trước bước C1.</summary>
        private void OnReviveSkip()
        {
            revivePopup.Hide();
            StopTurn();
            _turnRoutine = StartCoroutine(SkipReviveRoutine());
        }

        private IEnumerator SkipReviveRoutine()
        {
            if (eventPlayer != null) yield return eventPlayer.PlayLose();
            _turnRoutine = null;
            AfterTurnEnded();
        }

        /// <summary>Ô của lá ② khi lá ① nằm ở <paramref name="first"/> (lá đơn / ngoài bàn: null).</summary>
        private CellView SecondCellOf(CellView first)
        {
            Piece piece = _session.IsStarted ? _session.CurrentPiece : null;
            return first != null && piece != null && piece.IsPair ? boardView.GetCell(piece.SecondCell(first.Pos)) : null;
        }

        /// <summary>M4.5: chạm vào khối đôi trên tay → xoay 90° (không tốn lượt).</summary>
        private void OnHandTapped()
        {
            if (_turnRoutine != null || !handView.Interactable || !_session.IsStarted || _session.Status != GameStatus.Playing) return;
            PieceRotatedEvent rotated = _session.RotateCurrentPiece();
            if (rotated == null) return;
            ClearDragFeedback();
            _previewCache.Clear();
            handView.ShowRotation(rotated.Piece);
            UpdateHint();
        }

        /// <summary>Bỏ cuộc ở popup HẾT CHỖ! của khối đôi → popup thua như thường (Level: Hết lá · Endless: Game Over).</summary>
        private void OnPairGiveUp()
        {
            pairNoSpacePopup.Hide();
            if (IsLevel) ShowLevelFail();
            else HandleGameOver();
        }

        private void ClearDragFeedback()
        {
            _hoverCell = null;
            boardView.SetHighlight(null);
            boardView.SetInvalid(null);
            boardView.SetPreview(null);
            boardView.SetZones(null, null);
            boardView.SetSigilPreview(null);
            handView.SetSuitHighlight(false);
        }

        private void StopTurn()
        {
            if (_turnRoutine != null) StopCoroutine(_turnRoutine);
            _turnRoutine = null;
            if (_introRoutine != null) StopCoroutine(_introRoutine);
            _introRoutine = null;
            if (eventPlayer != null) eventPlayer.StopAll();
        }

        /// <summary>
        /// Popup thua Level. Bước B3: hết lá → 21 HẾT BÀI (levelFailPopup, có hàng mục tiêu);
        /// bàn đầy / khối đôi hết chỗ → 25 HẾT CHỖ (levelNoSpacePopup, nếu có).
        /// </summary>
        private void ShowLevelFail()
        {
            LoseReason reason = _session.LoseReason;
            LevelFailPopup popup = reason == LoseReason.BombExploded && levelBombPopup != null ? levelBombPopup // bước E5 (Figma 76)
                : reason != LoseReason.OutOfCards && levelNoSpacePopup != null ? levelNoSpacePopup : levelFailPopup;
            popup.Show(reason, _session.Goals, CurrentLevel?.Id ?? 0, HomeAllowed); // Docs 116: trước L10 chỉ CHƠI LẠI
        }

        /// <summary>Tắt NGAY mọi popup, không animation (chơi lại / đổi level — Animation phần 1).</summary>
        private void HideAllPopups()
        {
            gameOverPopup.HideImmediate();
            if (pausePopup != null) pausePopup.HideImmediate();
            if (finishPopup != null) finishPopup.HideImmediate();
            if (levelCompletePopup != null) levelCompletePopup.HideImmediate();
            if (levelFailPopup != null) levelFailPopup.HideImmediate();
            if (unlockPopup != null) unlockPopup.HideImmediate();
            if (blockerGuidePopup != null) blockerGuidePopup.HideImmediate();
            if (settingsPopup != null) settingsPopup.HideImmediate();
            if (pairNoSpacePopup != null) pairNoSpacePopup.HideImmediate();
            if (leavePopup != null) leavePopup.HideImmediate();
            if (levelNoSpacePopup != null) levelNoSpacePopup.HideImmediate();
            if (levelBombPopup != null) levelBombPopup.HideImmediate();
            if (newBestPopup != null) newBestPopup.HideImmediate();
            if (revivePopup != null) revivePopup.HideImmediate();
            if (boosters != null) boosters.HideAll();
            _boosterModal = false;
            EndHammer();
            EndJokerNag();
            ShowTutorial(null);
        }

        /// <summary>Bước K3b: hết ván chơi thử → về Cửa hàng + popup "THÍCH THEME NÀY?" (không kỷ lục, không màn KẾT THÚC).</summary>
        private void EndTrial()
        {
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            Debug.Log($"[Suit Merge] Hết ván chơi thử {SceneFlow.TrialTheme} — điểm {_session.Score} (không tính kỷ lục)");
            SceneFlow.EndTrial();
        }

        private void HandleGameOver()
        {
            if (IsTrial)
            {
                EndTrial();
                return;
            }
            handView.Interactable = false;
            int score = _session.Score;
            int previousBest = SaveData.EndlessBest; // bước B3: popup 23 hiện "Kỷ lục cũ"
            bool isNewBest = SaveData.SubmitEndlessScore(score);
            AnalyticsService.LogEndlessEnd(score, isNewBest);
            Debug.Log($"[Suit Merge] Hết chỗ — điểm {score}, kỷ lục {SaveData.EndlessBest}{(isNewBest ? " (mới!)" : "")}, seed {_session.Seed}");
            GameOverPopup popup = isNewBest && newBestPopup != null ? newBestPopup : gameOverPopup;
            popup.Show(score, SaveData.EndlessBest, isNewBest, previousBest);
        }

        private GameConfig LoadConfig()
        {
            var config = new GameConfig();
            if (configJson != null) JsonUtility.FromJsonOverwrite(configJson.text, config);
            else Debug.LogWarning("[Suit Merge] Chưa gán game_config.json cho GameBootstrap — dùng giá trị mặc định.");
            return config;
        }
    }
}

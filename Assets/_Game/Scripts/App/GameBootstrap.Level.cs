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
        // ------------------------------------------------------------------ Level (bước 4.5)

        /// <summary>Bắt đầu level thứ <paramref name="index"/>. <paramref name="retry"/> = chơi lại → không hiện lại MỞ KHÓA!.</summary>
        private bool _revivedThisRound;

        private void StartLevel(int index, bool retry)
        {
#if UNITY_EDITOR
            EndMeasurement(retry ? "Chơi lại" : "Chuyển màn");
#endif
            StopTurn();
            _introPending = true; // Docs 116
            _revivedThisRound = false;
            LevelData level = _levels[index];
            // Bước C2: hướng dẫn "chỉ lần đầu" đã xem → chơi tự do (bỏ cả ô gợi ý trong deck, dãy lá giữ nguyên)
            bool tutorialDone = level.TutorialOnce && SaveData.TutorialSeen(level.Id);
            _tutorialOn = level.Tutorial.Count > 0 && !tutorialDone;
            _tutorialDismissedTurn = -1;
            _hammerFollowCell = null; // 14/12: bước "đặt lá vào ô vừa đập" không mang sang màn khác
            try
            {
                // The second card has a forced cell only for the first, gifted Swap.
                bool swapReplay = level.Id == ShopCatalog.BoosterUnlockLevel(BoosterType.Swap)
                    && (boosters == null || SaveData.BoosterUnlockSeen(BoosterType.Swap));
                _session.StartLevel(level, hints: !tutorialDone && !swapReplay);
            }
            catch (System.NotSupportedException e)
            {
                Debug.LogError($"[Suit Merge] Level {level.Id} chưa chơi được: {e.Message}");
                GoHome();
                return;
            }
            _levelIndex = index;
#if UNITY_EDITOR
            BeginMeasurement(retry);
#endif
            SceneFlow.NoteLevel(level.Id);
            if (!IsDevLevel && !IsTrial)
            {
                AnalyticsService.SetContext("Game", level.Id, SaveData.EquippedTheme, SaveData.NoAds);
                AnalyticsService.LogLevelStart(level.Id, HardnessRules.Of(level).ToString(), retry);
            }
            Debug.Log($"[Suit Merge] Level {level.Id}{(retry ? " (chơi lại)" : "")} — {LevelLoader.Summary(level)}");

            HideAllPopups();
            SetLevelMode(true);
            levelHud.Show(level.Id, _session.Goals, _session.CardsLeftInDeck ?? 0);
            levelHud.SetHardness(HardnessRules.Of(level)); // Docs 124: đầu lâu + màu ô MÀN
            handView.Interactable = true;
            ClearDragFeedback();
            RefreshAll();

            _unlockQueue.Clear();
            _pairUnlockPending = !retry && _levels.NewPairs(index);
            _blockerGuides.Clear();
            foreach (BlockerKind k in LevelBlockers.KindsOn(_session.Board)) // bước E6: lần đầu gặp vật cản (cờ lưu)
                if (!SaveData.BlockerGuideSeen(k)) _blockerGuides.Enqueue(k);
            _boosterUnlocks.Clear();
            if (boosters != null) // bước D3: chỉ 1 lần duy nhất (cờ lưu) → không phụ thuộc chơi lại
                foreach (BoosterType b in boosters.PendingUnlocks(level.Id)) _boosterUnlocks.Enqueue(b);
            if (!retry)
                foreach (Suit s in _levels.NewSuits(index)) _unlockQueue.Enqueue(s);
            StartIntro(level: true); // Animation phần 4: MỞ KHÓA hiện SAU màn vào level
        }

        /// <summary>Docs 116: popup KHỐI ĐÔI đang hiện → đóng (ĐÃ HIỂU, nút duy nhất) = đã học khối đôi → Vô tận mới chia khối đôi.</summary>
        private bool _pairPopupOpen;

        private void ShowNextUnlock()
        {
            if (_pairPopupOpen)
            {
                _pairPopupOpen = false;
                if (!IsDevLevel) SaveData.PairIntroSeen = true;
            }
            int id = CurrentLevel != null ? CurrentLevel.Id : 0;
            if (unlockPopup != null && _unlockQueue.Count > 0)
            {
                unlockPopup.Show(_unlockQueue.Dequeue(), id);
                return;
            }
            if (unlockPopup != null && _pairUnlockPending)
            {
                _pairUnlockPending = false;
                _pairPopupOpen = true;
                unlockPopup.ShowPair(id);
                return;
            }
            if (blockerGuidePopup != null && _blockerGuides.Count > 0) // bước E6 (Figma 41–45)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                blockerGuidePopup.Show(_blockerGuides.Dequeue());
                return;
            }
            if (boosters != null && _boosterUnlocks.Count > 0) // bước D3 (Figma 28)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                boosters.ShowUnlock(_boosterUnlocks.Dequeue(), id);
                return;
            }
        }

        /// <summary>Bước E6: đóng popup giới thiệu vật cản → lưu cờ đã xem → popup kế (nếu còn) / mở tay.</summary>
        private void OnBlockerGuideClosed(BlockerKind kind)
        {
            SaveData.SetBlockerGuideSeen(kind, true);
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null;
            ShowNextUnlock();
        }

        /// <summary>Bước D3: đóng popup MỞ KHÓA booster → popup kế (nếu còn) / mở tay.</summary>
        private void OnBoosterUnlockClosed(BoosterType type, bool tryNow)
        {
            if (_boosterUnlocks.Count > 0)
            {
                ShowNextUnlock();
                return;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        private void RetryLevel()
        {
            if (IsLevel) AfterInterstitial(() => Transition(() => StartLevel(_levelIndex, retry: true)));
        }

        /// <summary>Bước K1: MÀN TIẾP vào thẳng level kế (hết level → về Home).</summary>
        private void NextLevel()
        {
            if (TryShowFinish()) return; // bước F4: qua màn cuối lần đầu → popup hoàn thành
            if (IsLevel && _levels.HasNext(_levelIndex)) AfterInterstitial(() => Transition(() => StartLevel(_levelIndex + 1, retry: false)));
            else AfterInterstitial(GoHome);
        }

        // ------------------------------------------------------------------ Bước F4: hoàn thành màn cuối

        private bool _pendingFinish;

        /// <summary>VỀ HOME ở popup thắng: qua màn cuối lần đầu thì hiện popup hoàn thành trước.</summary>
        private void OnCompleteHome()
        {
            if (TryShowFinish()) return;
            AfterInterstitial(GoHome);
        }

        private bool TryShowFinish()
        {
            if (!_pendingFinish || finishPopup == null) return false;
            _pendingFinish = false;
            SaveData.FinishSeen = true;
            levelCompletePopup.HideImmediate();
            finishPopup.Show(CurrentLevel?.Id ?? _levels.Count);
            return true;
        }

        private void OnFinishEndless()
        {
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            SceneFlow.PlayEndless();
        }

        /// <summary>Menu thử (Editor): hiện ngay popup hoàn thành.</summary>
        public void DevShowFinish()
        {
            if (finishPopup == null)
            {
                Debug.LogWarning("[Suit Merge] Chưa dựng popup hoàn thành — chạy Dựng scene › Hoàn thành 50 màn hoặc Dựng lại tất cả.");
                return;
            }
            finishPopup.Show(_levels != null ? _levels.Count : 50);
        }

        private void SetLevelMode(bool level)
        {
            hudView.SetEndlessElementsVisible(!level);
            if (levelHud != null) levelHud.SetVisible(level);
            if (!level)
            {
                boardView.SetHints(null);
                if (hintPointer != null)
                {
                    hintPointer.Hide();
                    hintPointer.SetCaption(null);
                }
            }
        }

        // ------------------------------------------------------------------ Tạm dừng (MENU)

        /// <summary>Mở popup tạm dừng. Bỏ qua khi đang phát animation một lượt hoặc ván đã kết thúc.</summary>
        private void OpenPause()
        {
            if (pausePopup == null || pausePopup.IsShown || !_session.IsStarted) return;
            if (_turnRoutine != null || _introRoutine != null || _session.Status != GameStatus.Playing) return;
            if (screenFader != null && screenFader.IsRunning) return;
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            ShowPausePopup();
        }

        /// <summary>Bước B2: kiểu Level (bàn giữ nguyên) hoặc Endless (điểm / kỷ lục).</summary>
        private void ShowPausePopup() =>
            pausePopup.Show(_session.Score, Mathf.Max(SaveData.EndlessBest, _session.Score), endless: !IsLevel);

        /// <summary>Bước B2: VỀ HOME trong Tạm dừng → hỏi "RỜI VÁN?" trước (không có popup hỏi thì về luôn).</summary>
        private void OnPauseHome()
        {
            if (leavePopup == null)
            {
                HomeFromPause();
                return;
            }
            pausePopup.Hide();
            if (settingsPopup != null) settingsPopup.Hide();
            leavePopup.Show(endless: !IsLevel);
        }

        /// <summary>Ở LẠI → quay về popup Tạm dừng.</summary>
        private void OnLeaveStay()
        {
            leavePopup.Hide();
            if (leavePopup.ForShop) // bước D2: không bỏ ván → chơi tiếp (không quay về Tạm dừng)
            {
                SetBoosterModal(false);
                return;
            }
            ShowPausePopup();
        }

        private void OnLeaveConfirmed()
        {
            leavePopup.Hide();
            if (leavePopup.ForShop)
            {
                LeaveForShop();
                return;
            }
            HomeFromPause();
        }

        private void ClosePause()
        {
            pausePopup.Hide();
            if (settingsPopup != null) settingsPopup.Hide();
            handView.Interactable = _session.Status == GameStatus.Playing;
            UpdateHint();
        }

        /// <summary>Chơi lại từ popup tạm dừng: điểm ván Endless đang chơi VẪN được tính vào kỷ lục (quyết định bước 2.6).</summary>
        private void RestartFromPause()
        {
            if (IsTrial) // bước K3b: chơi thử chỉ 1 ván → CHƠI LẠI cũng là hết lượt thử
            {
                EndTrial();
                return;
            }
            if (IsLevel)
            {
                Transition(() => StartLevel(_levelIndex, retry: true));
                return;
            }
            SubmitEndlessScore("Chơi lại từ MENU");
            Transition(StartNewGame);
        }

        /// <summary>Về Home. Endless: điểm ván đang chơi vẫn tính kỷ lục như Chơi lại.</summary>
        private void HomeFromPause()
        {
            if (IsTrial)
            {
                EndTrial();
                return;
            }
            if (!IsLevel) SubmitEndlessScore("Về màn chính từ MENU");
            GoHome();
        }

        private void OpenSettings()
        {
            if (settingsPopup != null) settingsPopup.Show();
        }

        private void SubmitEndlessScore(string reason)
        {
            int score = _session.Score;
            bool isNewBest = SaveData.SubmitEndlessScore(score);
            Debug.Log($"[Suit Merge] {reason} — điểm {score}, kỷ lục {SaveData.EndlessBest}{(isNewBest ? " (mới!)" : "")}, seed {_session.Seed}");
        }

        private void OnLanguageChanged()
        {
            _shownStep = null; // vẽ lại bong bóng bằng ngôn ngữ mới
            hudView.RefreshLanguage();
            if (!IsLevel || !_session.IsStarted) return;
            levelHud.RefreshLanguage();
            levelHud.Sync(_session.Goals, _session.CardsLeftInDeck ?? 0);
            UpdateHint();
        }

        private void RefreshAll()
        {
            _previewCache.Clear();
            boardView.Render(_session.Board);
            boardView.SetDangerFor(_session.Board, _session.Status == GameStatus.Playing); // Animation phần 3: bàn sắp đầy
            handView.DragTargetSize = boardView.CellSize; // lá kéo co đúng cỡ ô của bàn này
            hudView.SetScore(_session.Score);
            // Kỷ lục chỉ được LƯU khi hết ván; dòng BEST hiển thị số lớn hơn giữa kỷ lục đã lưu và điểm hiện tại
            hudView.SetBest(Mathf.Max(SaveData.EndlessBest, _session.Score));
            hudView.SetNext(_session.NextPiece);
            handView.SetCurrent(_session.CurrentPiece);
            if (IsLevel) levelHud.Sync(_session.Goals, _session.CardsLeftInDeck ?? 0);
            if (_jokerNag && !(_session.CurrentPiece?.First?.IsJoker ?? false)) EndJokerNag(); // bước D4: đã đặt / đổi đi
            else if (_jokerNag) _targetCells = EmptyCells();
            UpdateHint();
            if (boosters != null) boosters.Refresh();
        }

        /// <summary>
        /// Lượt tutorial (Level): viền vàng ô gợi ý + bàn tay chỉ từ lá trên tay tới ô đó + chữ tutorial của lượt.
        /// </summary>
        private void UpdateHint()
        {
            if (!IsLevel || !_session.IsStarted)
            {
                boardView.SetHints(null);
                ShowTutorial(null);
                return;
            }
            Piece piece = _session.CurrentPiece;
            bool playing = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null && !_introPending;
            boardView.SetHints(_targetCells != null ? _targetCells : playing && piece != null && piece.HasHint ? piece.Hint : null);

            TutorialStep step = null;
            if (_tutorialOn)
                foreach (TutorialStep t in CurrentLevel.Tutorial)
                    if (t.Turn == _session.Turn + 1) step = t;
            if (step != null && step.TapToContinue && _tutorialDismissedTurn == _session.Turn) step = null;
            // 14/12 (dạy Búa L18): vừa đập thử → soi ô vừa trống, bàn tay kéo lá trên tay vào đó (thay bước của level nếu có)
            TutorialStep hammerFollow = playing ? HammerFollowStep() : null;
            if (hammerFollow != null)
            {
                step = hammerFollow;
                boardView.SetHints(new[] { hammerFollow.HandPointer.Value });
            }
            ShowTutorial(playing ? step : null);
            if (hintPointer == null) return;
            // Bước C2: chữ hướng dẫn nằm trong bong bóng; chưa dựng lớp hướng dẫn thì vẫn hiện ở dòng dưới khay như trước
            hintPointer.SetCaption(playing && step != null && tutorialOverlay == null ? step.Text.Get(Loc.Language) : null);

            CellPos? target = piece != null && piece.HasHint ? piece.Hint[0] : step?.HandPointer;
            bool pointing = playing && target.HasValue && handView.Interactable && !handView.IsDragging;
            // Bước D3: không có gợi ý ô bàn → bàn tay chỉ ô booster (DÙNG THỬ NGAY / gợi ý L4)
            BoosterType? booster = boosters != null ? boosters.Pointing : null;
            bool boosterPointing = !pointing && booster.HasValue && playing && handView.Interactable && !handView.IsDragging
                                   && !_boosterModal;
            BoosterType? guiding = boosters != null ? boosters.Guiding : null;
            // Docs 108 (L13): khối đôi tới khác hướng ô gợi ý → bàn tay CHẠM khối trên tay (xoay) trước, đúng hướng mới kéo
            if (pointing && piece != null && piece.IsPair && piece.HasHint && piece.Orientation != piece.HintOrientation)
                hintPointer.ShowTap(handView.HomeCenterWorld);
            else if (pointing) hintPointer.Show(handView.HomeCenterWorld, PointerTargetWorld(piece, target.Value));
            // Docs 104: booster → bàn tay CHẠM ô (trước trượt từ khay lá xuống nên nhìn như kéo lá trên tay)
            else if (boosterPointing) hintPointer.ShowTap(boosters.TileCenterWorld(booster.Value));
            // Docs 104: Búa "dùng thử" → chạm vật cản nên đập (đá trước)
            else if (_hammerMode && guiding == BoosterType.Hammer && _session.SuggestHammerTarget() is CellPos hit)
                hintPointer.ShowTap(boardView.CellCenterWorld(hit));
            // Docs 104: Joker "dùng thử" vừa vào tay → kéo tới ô ghép tốt nhất
            else if (_jokerNag && guiding == BoosterType.Joker && playing && handView.Interactable && !handView.IsDragging && !_boosterModal
                     && _session.SuggestPlacement() is CellPos jokerCell)
                hintPointer.Show(handView.HomeCenterWorld, boardView.CellCenterWorld(jokerCell));
            else hintPointer.Hide();
        }

        /// <summary>
        /// Sau MỞ KHÓA ĐỔI LÁ, lá KẾ TIẾP là lá hướng dẫn (có ô gợi ý), lá trên tay thì không →
        /// khoá đặt lá trên tay tới khi bấm Đổi (tay chạm ô Đổi), để người chơi thử Đổi rồi kéo lá vừa lên tay vào ô ghép.
        /// </summary>
        private bool SwapGuideLocked =>
            boosters != null && boosters.Guiding == BoosterType.Swap && _session.CurrentPiece != null && !_session.CurrentPiece.HasHint
            && _session.NextPiece != null && _session.NextPiece.HasHint;

        /// <summary>Docs 104: khối đôi có 2 ô gợi ý → kéo tới GIỮA 2 ô (lá cầm ở giữa khối); lá đơn → tâm ô.</summary>
        private Vector3 PointerTargetWorld(Piece piece, CellPos target)
        {
            if (piece != null && piece.IsPair && piece.Hint.Count > 1 && piece.Hint[0] == target)
                return (boardView.CellCenterWorld(piece.Hint[0]) + boardView.CellCenterWorld(piece.Hint[1])) * 0.5f;
            return boardView.CellCenterWorld(target);
        }

    }
}

#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using SuitMerge.Core.Model;
using SuitMerge.Core.Simulation;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.App
{
    public partial class GameBootstrap
    {
        // Survives Home -> Game transitions, resets even with domain reload disabled.
        private static PlaytestLog _playtest;
        private static string _runFolder;
        private bool _recording;

        private static string ReportsRoot => Path.Combine(Application.dataPath, "..", "PlaytestReports");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlaytest()
        {
            _playtest = new PlaytestLog();
            _runFolder = null;
        }

        [MenuItem("Suit Merge/Playtest/Mở thư mục số liệu", priority = 45)]
        private static void OpenReports()
        {
            Directory.CreateDirectory(ReportsRoot);
            EditorUtility.RevealInFinder(_runFolder != null && Directory.Exists(_runFolder)
                ? _runFolder : Path.GetFullPath(ReportsRoot));
        }

        private void BeginMeasurement(bool retry)
        {
            if (IsTrial || IsDevLevel) return;
            _playtest ??= new PlaytestLog();
            _playtest.Begin(CurrentLevel.Id, retry, DateTime.Now);
            _recording = true;
        }

        private void LateUpdate()
        {
            if (!_recording) return;
            bool active = Application.isFocused && !EditorApplication.isPaused && !_introPending &&
                _introRoutine == null && !_boosterModal &&
                (screenFader == null || !screenFader.IsRunning) &&
                (pausePopup == null || !pausePopup.IsShown) &&
                (leavePopup == null || !leavePopup.IsShown) &&
                (unlockPopup == null || !unlockPopup.IsShown) &&
                (blockerGuidePopup == null || !blockerGuidePopup.IsShown);
            _playtest.Tick(Time.unscaledDeltaTime, active && _session.Status == GameStatus.Playing, _session.LoseReason);
            if (_session.Status == GameStatus.Won) EndMeasurement();
        }

        private void EndMeasurement(string exit = "Dừng Play")
        {
            if (!_recording) return;
            _recording = false;
            if (!_playtest.Finish(_session.Status, _session.LoseReason, _session.Turn,
                _session.Score, _session.RevivesUsed, exit)) return;
            try
            {
                _runFolder ??= Path.GetFullPath(Path.Combine(ReportsRoot,
                    DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N").Substring(0, 6)));
                Directory.CreateDirectory(_runFolder);
                SaveReport("TungVan", _playtest.AttemptsCsv());
                SaveReport("TongHop", _playtest.SummaryCsv());
                if (_playtest.Count == 1) Debug.Log("[Suit Merge] Số liệu chơi thử tại " + _runFolder);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[Suit Merge] Không lưu được số liệu chơi thử. " + error.Message);
            }
        }

        private static void SaveReport(string name, string csv)
        {
            string path = Path.Combine(_runFolder, name + ".csv");
            string temp = path + ".tmp";
            File.WriteAllText(temp, csv, new UTF8Encoding(true));
            if (!File.Exists(path)) File.Move(temp, path);
            else
            {
                try { File.Replace(temp, path, null); }
                catch (IOException)
                {
                    // Excel can keep a report locked. Preserve all attempts in a separate snapshot.
                    string snapshot = Path.Combine(_runFolder, name + "_" + _playtest.Count + ".csv");
                    File.Move(temp, snapshot);
                    Debug.LogWarning("[Suit Merge] Tệp CSV đang bận. Đã lưu bản mới tại " + snapshot);
                }
            }
        }
    }
}
#endif

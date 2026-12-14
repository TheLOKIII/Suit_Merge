using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Simulation
{
    /// <summary>One local play session. A revive continues the same attempt.</summary>
    public sealed class PlaytestLog
    {
        private sealed class Attempt
        {
            public int Level, Turns, Score, Revives;
            public bool Retry;
            public DateTime Start;
            public double Seconds;
            public LoseReason FirstLoss, FinalLoss;
            public string Result;
        }

        private readonly List<Attempt> _rows = new List<Attempt>();
        private Attempt _active;
        public bool Running => _active != null;
        public int Count => _rows.Count;

        public void Begin(int level, bool retry, DateTime start)
        {
            _active = new Attempt { Level = level, Retry = retry, Start = start };
        }

        public void Tick(double seconds, bool playing, LoseReason reason)
        {
            if (!Running) return;
            if (_active.FirstLoss == LoseReason.None) _active.FirstLoss = reason;
            if (playing && reason == LoseReason.None) _active.Seconds += seconds;
        }

        public bool Finish(GameStatus status, LoseReason reason, int turns, int score, int revives, string exit)
        {
            if (!Running) return false;
            Tick(0, false, reason);
            Attempt a = _active;
            _active = null;
            a.Turns = turns;
            a.Score = score;
            a.Revives = revives;
            a.Result = status == GameStatus.Won ? "Thắng" : status == GameStatus.Lost ? "Thua" : exit;
            a.FinalLoss = status == GameStatus.Lost ? reason : LoseReason.None;
            _rows.Add(a);
            return true;
        }

        private static string Reason(LoseReason reason)
        {
            switch (reason)
            {
                case LoseReason.None: return "";
                case LoseReason.BoardFull: return "Đầy bàn";
                case LoseReason.OutOfCards: return "Hết bài";
                case LoseReason.NoSpaceForPair: return "Kẹt khối đôi";
                case LoseReason.BombExploded: return "Bom nổ";
                default: return reason.ToString();
            }
        }

        private static string Seconds(double value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        public string AttemptsCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Bắt đầu,Màn,Ván thứ trong màn,Bấm chơi lại,Giây chơi,Kết quả,Lý do thua cuối,Lý do thua lần đầu,Hồi sinh,Lượt,Điểm");
            var counts = new Dictionary<int, int>();
            foreach (Attempt a in _rows)
            {
                counts.TryGetValue(a.Level, out int count);
                counts[a.Level] = count + 1;
                csv.AppendLine(string.Join(",", a.Start.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    a.Level, count + 1, a.Retry ? 1 : 0, Seconds(a.Seconds), a.Result, Reason(a.FinalLoss),
                    Reason(a.FirstLoss), a.Revives, a.Turns, a.Score));
            }
            return csv.ToString();
        }

        public string SummaryCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Màn,Tổng ván,Bấm chơi lại,Thắng,Thua,Dở dang,Giây TB ván kết thúc,Giây TB ván thắng,Tổng giây,Hồi sinh,Hết bài,Đầy bàn,Kẹt khối đôi,Bom nổ");
            foreach (var group in _rows.GroupBy(a => a.Level).OrderBy(g => g.Key))
            {
                var wins = group.Where(a => a.Result == "Thắng").ToList();
                var ended = group.Where(a => a.Result == "Thắng" || a.Result == "Thua").ToList();
                csv.AppendLine(string.Join(",", group.Key, group.Count(), group.Count(a => a.Retry),
                    wins.Count, ended.Count - wins.Count, group.Count() - ended.Count,
                    ended.Count == 0 ? "" : Seconds(ended.Average(a => a.Seconds)),
                    wins.Count == 0 ? "" : Seconds(wins.Average(a => a.Seconds)),
                    Seconds(group.Sum(a => a.Seconds)), group.Sum(a => a.Revives),
                    group.Count(a => a.FinalLoss == LoseReason.OutOfCards),
                    group.Count(a => a.FinalLoss == LoseReason.BoardFull),
                    group.Count(a => a.FinalLoss == LoseReason.NoSpaceForPair),
                    group.Count(a => a.FinalLoss == LoseReason.BombExploded)));
            }
            return csv.ToString();
        }
    }
}

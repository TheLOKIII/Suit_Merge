using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Level
{
    /// <summary>
    /// Level Editor (13/12): ghi <see cref="LevelData"/> ra JSON đúng định dạng <see cref="LevelLoader"/> đọc được —
    /// đủ mọi trường (cả "tutorial", "deck.script", "opening"). Đọc → ghi → đọc lại cho ra dữ liệu giống hệt
    /// (kiểm bằng <see cref="LevelDiff"/>, test trên cả 50 màn).
    /// Định dạng: mỗi mục tiêu 1 dòng, mỗi hàng bàn 1 dòng có cột căn thẳng, lá script 8 lá / dòng, deck.random 1 dòng.
    /// </summary>
    public static class LevelWriter
    {
        private const int ScriptCardsPerLine = 8;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string Write(LevelData level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append($"  \"id\": {level.Id},\n");
            sb.Append($"  \"phase\": {level.Phase},\n");
            sb.Append($"  \"type\": {Str(level.Type ?? "")},\n");
            sb.Append($"  \"difficulty\": {level.Difficulty},\n");
            WriteGoals(sb, level.Goals);
            sb.Append($"  \"enabledSuitEffects\": [{string.Join(", ", level.EnabledSuitEffects.Select(s => Str(s.ToCode().ToString())))}],\n");
            sb.Append($"  \"unlockedBoosters\": [{string.Join(", ", level.UnlockedBoosters.Select(b => Str(b.ToString().ToUpperInvariant())))}],\n");
            WriteBoard(sb, level.BoardTokens);
            WriteDeck(sb, level.Deck);
            WriteTutorial(sb, level.Tutorial);
            if (level.TutorialOnce) sb.Append("  \"tutorialOnce\": true,\n");
            if (level.Opening.HasValue) sb.Append($"  \"opening\": {Cell(level.Opening.Value)},\n");
            RewardData reward = level.Reward ?? new RewardData();
            string chest = reward.BigChest ? "\"big\"" : reward.Chest ? "true" : "false";
            sb.Append($"  \"reward\": {{ \"coins\": {reward.Coins}, \"chest\": {chest} }}\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>Tên file chuẩn của màn (vd 7 → "level_007.json").</summary>
        public static string FileName(int id) => $"level_{id:000}.json";

        // ------------------------------------------------------------------ Từng phần

        private static void WriteGoals(StringBuilder sb, IReadOnlyList<GoalData> goals)
        {
            if (goals.Count == 0)
            {
                sb.Append("  \"goals\": [],\n");
                return;
            }
            sb.Append("  \"goals\": [\n");
            for (int i = 0; i < goals.Count; i++)
                sb.Append("    ").Append(Goal(goals[i])).Append(i < goals.Count - 1 ? ",\n" : "\n");
            sb.Append("  ],\n");
        }

        private static string Goal(GoalData g)
        {
            switch (g.Type)
            {
                case GoalType.CreateRank: return $"{{ \"type\": \"CREATE_RANK\", \"rank\": {Str(g.Rank.ToLabel())}, \"count\": {g.Count} }}";
                case GoalType.Score: return $"{{ \"type\": \"SCORE\", \"score\": {g.Score} }}";
                case GoalType.Ace: return $"{{ \"type\": \"ACE\", \"count\": {g.Count} }}";
                case GoalType.SuitTrigger: return $"{{ \"type\": \"SUIT_TRIGGER\", \"suit\": {Str(g.Suit.ToCode().ToString())}, \"count\": {g.Count} }}";
                case GoalType.SigilTrigger:
                    return g.Suit == Suit.None
                        ? $"{{ \"type\": \"SIGIL_TRIGGER\", \"count\": {g.Count} }}"
                        : $"{{ \"type\": \"SIGIL_TRIGGER\", \"suit\": {Str(g.Suit.ToCode().ToString())}, \"count\": {g.Count} }}";
                case GoalType.ClearBlocker: return $"{{ \"type\": \"CLEAR_BLOCKER\", \"blocker\": {Str(BlockerCode(g.Blocker))}, \"count\": {g.Count} }}";
                default: throw new ArgumentOutOfRangeException(nameof(g), g.Type, "Loại mục tiêu chưa hỗ trợ ghi");
            }
        }

        public static string BlockerCode(BlockerType blocker)
        {
            switch (blocker)
            {
                case BlockerType.Stone: return "STONE";
                case BlockerType.FaceDown: return "FACE_DOWN";
                case BlockerType.Ice: return "ICE";
                case BlockerType.Bomb: return "BOMB";
                default: throw new ArgumentOutOfRangeException(nameof(blocker), blocker, "Mục tiêu phá vật cản cần loại vật cản");
            }
        }

        /// <summary>Mỗi hàng 1 dòng, các ô đệm cho bằng ô dài nhất: [".",   "ST1", "."  ].</summary>
        private static void WriteBoard(StringBuilder sb, IReadOnlyList<IReadOnlyList<string>> rows)
        {
            sb.Append("  \"board\": [\n");
            int width = rows.SelectMany(r => r).Select(t => Str(t).Length).DefaultIfEmpty(3).Max();
            for (int r = 0; r < rows.Count; r++)
            {
                sb.Append("    [");
                IReadOnlyList<string> row = rows[r];
                for (int c = 0; c < row.Count; c++)
                {
                    string q = Str(row[c]);
                    if (c < row.Count - 1) sb.Append((q + ",").PadRight(width + 2));
                    else sb.Append(q.PadRight(width));
                }
                sb.Append(r < rows.Count - 1 ? "],\n" : "]\n");
            }
            sb.Append("  ],\n");
        }

        private static void WriteDeck(StringBuilder sb, DeckData deck)
        {
            deck = deck ?? new DeckData();
            var parts = new List<string> { $"    \"size\": {deck.Size}" };
            if (deck.Script.Count > 0) parts.Add(Script(deck.Script));
            if (deck.Random != null) parts.Add("    \"random\": " + Random(deck.Random));
            sb.Append("  \"deck\": {\n");
            sb.Append(string.Join(",\n", parts)).Append('\n');
            sb.Append("  },\n");
        }

        /// <summary>Lá đơn không gợi ý viết gọn 8 lá / dòng; mục có gợi ý / khối đôi mỗi mục 1 dòng.</summary>
        private static string Script(IReadOnlyList<DeckScriptEntry> script)
        {
            var lines = new List<string>();
            var run = new List<string>();
            void Flush()
            {
                for (int i = 0; i < run.Count; i += ScriptCardsPerLine)
                    lines.Add(string.Join(", ", run.Skip(i).Take(ScriptCardsPerLine)));
                run.Clear();
            }
            foreach (DeckScriptEntry e in script)
            {
                if (!e.IsPair && e.Hint.Count == 0)
                {
                    run.Add(Str(e.Cards[0].ToString()));
                    continue;
                }
                Flush();
                lines.Add(Entry(e));
            }
            Flush();
            var sb = new StringBuilder("    \"script\": [\n");
            for (int i = 0; i < lines.Count; i++)
                sb.Append("      ").Append(lines[i]).Append(i < lines.Count - 1 ? ",\n" : "\n");
            sb.Append("    ]");
            return sb.ToString();
        }

        private static string Entry(DeckScriptEntry e)
        {
            if (!e.IsPair) return $"{{\"card\": {Str(e.Cards[0].ToString())}, \"hint\": {Cell(e.Hint[0])}}}";
            var sb = new StringBuilder();
            sb.Append($"{{\"pair\": [{Str(e.Cards[0].ToString())}, {Str(e.Cards[1].ToString())}], \"orientation\": {Str(e.Orientation.ToString())}");
            if (e.Hint.Count == 2) sb.Append($", \"hint\": [{Cell(e.Hint[0])}, {Cell(e.Hint[1])}]");
            if (e.HintOrientation.HasValue) sb.Append($", \"hintOrientation\": {Str(e.HintOrientation.Value.ToString())}");
            sb.Append('}');
            return sb.ToString();
        }

        private static string Random(RandomDeckData r)
        {
            string rankWeights = r.RankWeights.Count == 0 ? "null"
                : "{ " + string.Join(", ", r.RankWeights.OrderBy(kv => (int)kv.Key).Select(kv => $"{Str(kv.Key.ToLabel())}: {Num(kv.Value)}")) + " }";
            string suitWeights = r.SuitWeights.Count == 0 ? "null"
                : "{ " + string.Join(", ", RandomDeckData.AllSuits.Where(r.SuitWeights.ContainsKey)
                    .Select(s => $"{Str(s.ToCode().ToString())}: {Num(r.SuitWeights[s])}")) + " }";
            return $"{{ \"rankRange\": [{Str(r.MinRank.ToLabel())}, {Str(r.MaxRank.ToLabel())}], \"rankWeights\": {rankWeights}, " +
                   $"\"suitWeights\": {suitWeights}, \"pairRatio\": {Num(r.PairRatio)}, \"seed\": {r.Seed.ToString(Inv)} }}";
        }

        private static void WriteTutorial(StringBuilder sb, IReadOnlyList<TutorialStep> steps)
        {
            if (steps.Count == 0)
            {
                sb.Append("  \"tutorial\": [],\n");
                return;
            }
            sb.Append("  \"tutorial\": [\n");
            for (int i = 0; i < steps.Count; i++)
            {
                TutorialStep s = steps[i];
                var fields = new List<string> { $"      \"turn\": {s.Turn}" };
                LocalizedText text = s.Text ?? new LocalizedText { Vi = "" };
                string t = $"      \"text\": {{\n        \"vi\": {Str(text.Vi ?? "")}";
                if (text.En != null) t += $",\n        \"en\": {Str(text.En)}";
                fields.Add(t + "\n      }");
                if (s.HandPointer.HasValue) fields.Add($"      \"handPointer\": {Cell(s.HandPointer.Value)}");
                if (s.FocusFrom.HasValue && s.FocusTo.HasValue) fields.Add($"      \"focus\": [{Cell(s.FocusFrom.Value)}, {Cell(s.FocusTo.Value)}]");
                if (s.FocusHand) fields.Add("      \"focusHand\": true");
                if (s.FocusGoal) fields.Add("      \"focusGoal\": true");
                if (s.Path) fields.Add("      \"path\": true");
                if (s.TapToContinue) fields.Add("      \"tapToContinue\": true");
                sb.Append("    {\n").Append(string.Join(",\n", fields)).Append("\n    }").Append(i < steps.Count - 1 ? ",\n" : "\n");
            }
            sb.Append("  ],\n");
        }

        // ------------------------------------------------------------------ Giá trị

        private static string Cell(CellPos p) => $"[{p.Row}, {p.Col}]";

        /// <summary>Số thực ngắn nhất đọc lại ra đúng giá trị (0.2 → "0.2", 1 → "1").</summary>
        private static string Num(double v) => v.ToString("R", Inv);

        /// <summary>Chuỗi JSON có thoát ký tự (giữ nguyên chữ Unicode tiếng Việt).</summary>
        public static string Str(string s)
        {
            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4", Inv));
                        else sb.Append(ch);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}

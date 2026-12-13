using System;
using System.Collections.Generic;
using System.Linq;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor (13/12): bảng thuộc tính bên phải — thông tin màn, mục tiêu, bộ bài, phần Nâng cao.
    /// Đợt 2b (bạn chốt): bỏ mục Booster (vẫn giữ nguyên trong file khi lưu), chữ tiếng Việt + rê chuột xem giải thích,
    /// nút chất có icon và thấy rõ bật / tắt, gom phase / khối đôi / seed / trọng số vào "Nâng cao".
    /// Phần hướng dẫn, lá kịch bản, ô gợi ý, ô đặt sẵn chỉ hiện, giữ nguyên khi lưu. Mọi thay đổi đi qua <c>apply</c> để hoàn tác được.
    /// </summary>
    public static class LevelPropertiesView
    {
        private static readonly Suit[] Suits = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };
        private static readonly string[] SuitNames = { "Cơ", "Rô", "Chuồn", "Bích" };
        private static readonly string[] SuitPowers =
        {
            "Cơ: nhóm toàn Cơ nhảy nhiều hạng một lúc (ghép N lá → tăng N hạng); vượt K thì thành điểm thưởng.",
            "Rô: nhóm toàn Rô nhân điểm của lần ghép.",
            "Chuồn: nhóm toàn Chuồn sinh thêm 1 lá Chuồn cùng hạng ở ô trống gần đó.",
            "Bích: nhóm toàn Bích dọn các lá trong vùng 3×3 quanh lá mới (và đánh đá)."
        };
        private static readonly GoalType[] GoalTypes = { GoalType.CreateRank, GoalType.Score, GoalType.Ace, GoalType.SuitTrigger, GoalType.SigilTrigger, GoalType.ClearBlocker };
        private static readonly string[] GoalNames = { "Tạo lá đạt hạng", "Đạt số điểm", "Tạo lá Át", "Kích hoạt chất", "Kích hoạt ô ấn", "Phá vật cản" };
        private static readonly string[] GoalHelp =
        {
            "Tạo đủ số lá có hạng từ mức này trở lên.",
            "Đạt tổng điểm trước khi hết bài.",
            "Ghép nhóm K thành Át đủ số lần.",
            "Kích hoạt hiệu ứng của 1 chất đủ số lần.",
            "Ghép lá lên ô ấn để kích hoạt đủ số lần.",
            "Phá đủ số vật cản của 1 loại."
        };
        private static readonly BlockerType[] Blockers = { BlockerType.Stone, BlockerType.FaceDown, BlockerType.Ice, BlockerType.Bomb };
        private static readonly string[] BlockerNames = { "Đá", "Lá úp", "Băng", "Bom" };
        private static readonly Rank[] GoalRanks = { Rank.Three, Rank.Four, Rank.Five, Rank.Six, Rank.Seven, Rank.Eight, Rank.Nine, Rank.Ten, Rank.Jack, Rank.Queen, Rank.King };
        private static readonly Rank[] DeckRanks = { Rank.Two, Rank.Three, Rank.Four, Rank.Five, Rank.Six, Rank.Seven, Rank.Eight, Rank.Nine, Rank.Ten, Rank.Jack, Rank.Queen, Rank.King };
        private static readonly string[] ChestNames = { "Không", "Rương thường", "Rương lớn" };
        private static readonly string[] TypeNames = { "Dạy chơi (Onboarding)", "Màn nghỉ – dễ (Relief)", "Tăng dần (Buildup)", "Đỉnh khó (Peak)" };

        private static bool _advancedOpen, _rankWeightsOpen, _suitWeightsOpen;

        public static void Draw(LevelData level, Action<string, Action<LevelData>> apply)
        {
            DrawInfo(level, apply);
            Separator();
            DrawGoals(level, apply);
            Separator();
            DrawDeck(level, apply);
            Separator();
            DrawAdvanced(level, apply);
            Separator();
            DrawLocked(level);
        }

        private static GUIContent L(string text, string tip) => new GUIContent(text, tip);

        private static void Separator() => EditorGUILayout.Space(10);

        // ---------- Thông tin màn ----------

        private static void DrawInfo(LevelData level, Action<string, Action<LevelData>> apply)
        {
            EditorGUILayout.LabelField($"Màn {level.Id}", EditorStyles.largeLabel);

            // Loại lạ (không thuộc 4 loại chuẩn) vẫn hiện để giữ nguyên, nhưng chỉ chọn được 4 loại chuẩn.
            string[] types = LevelLint.KnownTypes;
            string[] options = types.Contains(level.Type) || string.IsNullOrEmpty(level.Type)
                ? TypeNames
                : TypeNames.Concat(new[] { level.Type }).ToArray();
            int ti = Array.IndexOf(types, level.Type);
            if (ti < 0 && !string.IsNullOrEmpty(level.Type)) ti = options.Length - 1;
            int picked = EditorGUILayout.Popup(L("Loại màn", "Vai trò của màn trong nhịp game; quyết định dải tỉ lệ thắng mục tiêu khi mô phỏng."), Mathf.Max(0, ti), options.Select(o => new GUIContent(o)).ToArray());
            if (picked != ti && picked < types.Length) apply("Đổi loại màn", l => l.Type = types[picked]);

            int diff = EditorGUILayout.IntSlider(L("Độ khó (1–5)", "5 = màn Rất khó: nút CHƠI tím, coin ×3."), level.Difficulty, LevelLint.MinDifficulty, LevelLint.MaxDifficulty);
            if (diff != level.Difficulty) apply("Đổi độ khó", l => l.Difficulty = diff);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField(L("Chất có sức mạnh", "Chất được bật thì khi ghép sẽ kích hoạt hiệu ứng riêng. Rê chuột lên từng chất để xem."), EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int i = 0; i < Suits.Length; i++)
                {
                    Suit s = Suits[i];
                    bool on = level.EnabledSuitEffects.Contains(s);
                    if (SuitToggle(s, SuitNames[i], SuitPowers[i], on))
                        apply(on ? "Tắt chất" : "Bật chất", l => l.EnabledSuitEffects = Toggle(l.EnabledSuitEffects, s, !on));
                }
            }

            EditorGUILayout.Space(4);
            int coins = EditorGUILayout.IntField(L("Thưởng coin", "Số coin nhận khi thắng màn."), level.Reward.Coins);
            if (coins != level.Reward.Coins) apply("Đổi coin", l => l.Reward.Coins = Mathf.Max(0, coins));
            int chest = level.Reward.BigChest ? 2 : level.Reward.Chest ? 1 : 0;
            int newChest = EditorGUILayout.Popup(L("Thưởng rương", "Rương thường +100 coin, rương lớn +300 coin."), chest, ChestNames.Select(c => new GUIContent(c)).ToArray());
            if (newChest != chest)
                apply("Đổi rương", l =>
                {
                    l.Reward.Chest = newChest > 0;
                    l.Reward.BigChest = newChest == 2;
                });
        }

        /// <summary>Nút chất có icon; bật = nền vàng + icon sáng + "✓", tắt = nền tối + icon mờ. Trả true khi bấm.</summary>
        private static bool SuitToggle(Suit suit, string name, string tip, bool on)
        {
            Rect r = GUILayoutUtility.GetRect(70, 44, GUILayout.ExpandWidth(true), GUILayout.Height(44));
            EditorGUI.DrawRect(r, on ? new Color(0.95f, 0.75f, 0.2f, 0.95f) : new Color(0f, 0f, 0f, 0.28f));
            Sprite icon = LevelEditorArt.SuitIcon(suit);
            var iconRect = new Rect(r.center.x - 13, r.y + 3, 26, 22);
            if (icon != null) LevelEditorArt.DrawSprite(iconRect, icon, on ? Color.white : new Color(1, 1, 1, 0.35f), true);
            var style = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = on ? new Color(0.15f, 0.1f, 0.05f) : new Color(0.65f, 0.65f, 0.65f);
            GUI.Label(new Rect(r.x, r.yMax - 17, r.width, 16), (on ? "✓ " : "") + name, style);
            return GUI.Button(r, new GUIContent("", tip + (on ? "\n(Đang bật — bấm để tắt)" : "\n(Đang tắt — bấm để bật)")), GUIStyle.none);
        }

        /// <summary>Bật / tắt 1 phần tử, giữ thứ tự cũ (thêm mới vào cuối).</summary>
        private static IReadOnlyList<T> Toggle<T>(IReadOnlyList<T> list, T item, bool on)
        {
            var result = list.Where(x => !EqualityComparer<T>.Default.Equals(x, item)).ToList();
            if (on) result.Add(item);
            return result;
        }

        // ---------- Mục tiêu ----------

        private static void DrawGoals(LevelData level, Action<string, Action<LevelData>> apply)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(L($"Mục tiêu để thắng ({level.Goals.Count}/{LevelLint.MaxGoals})", "Người chơi phải hoàn thành TẤT CẢ mục tiêu trước khi hết bài."), EditorStyles.boldLabel);
                using (new EditorGUI.DisabledScope(level.Goals.Count >= LevelLint.MaxGoals))
                {
                    if (GUILayout.Button(L("+ Thêm", "Thêm mục tiêu (tối đa 2)."), GUILayout.Width(70)))
                        apply("Thêm mục tiêu", l => l.Goals = l.Goals.Concat(new[] { new GoalData { Type = GoalType.Score, Score = 1000 } }).ToList());
                }
            }
            if (level.Goals.Count == 0) EditorGUILayout.HelpBox("Màn chưa có mục tiêu — sẽ không lưu được.", MessageType.Warning);

            for (int i = 0; i < level.Goals.Count; i++)
            {
                int index = i;
                GoalData g = level.Goals[i];
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        int gi = Array.IndexOf(GoalTypes, g.Type);
                        GUIContent[] names = GoalNames.Select((n, k) => new GUIContent(n, GoalHelp[k])).ToArray();
                        int ngi = EditorGUILayout.Popup(gi, names);
                        if (ngi != gi) apply("Đổi loại mục tiêu", l => ReplaceGoal(l, index, NewGoal(GoalTypes[ngi])));
                        if (GUILayout.Button(L("✕", "Xoá mục tiêu này."), GUILayout.Width(24)))
                        {
                            apply("Xoá mục tiêu", l => l.Goals = l.Goals.Where((_, k) => k != index).ToList());
                            GUIUtility.ExitGUI();
                        }
                    }

                    switch (g.Type)
                    {
                        case GoalType.CreateRank:
                        {
                            int ri = Mathf.Max(0, Array.IndexOf(GoalRanks, g.Rank));
                            int nri = EditorGUILayout.Popup(L("Hạng tối thiểu", "Lá tạo ra có hạng từ mức này trở lên đều được tính."), ri, GoalRanks.Select(r => new GUIContent(r.ToLabel())).ToArray());
                            if (nri != ri) apply("Đổi hạng mục tiêu", l => l.Goals[index].Rank = GoalRanks[nri]);
                            CountField(g, index, apply, "Số lá cần tạo");
                            break;
                        }
                        case GoalType.Score:
                        {
                            int score = EditorGUILayout.IntField(L("Điểm cần đạt", "Tổng điểm của cả màn."), g.Score);
                            if (score != g.Score) apply("Đổi điểm mục tiêu", l => l.Goals[index].Score = Mathf.Max(1, score));
                            break;
                        }
                        case GoalType.Ace:
                            CountField(g, index, apply, "Số lá Át");
                            break;
                        case GoalType.SuitTrigger:
                        {
                            Suit picked = LevelGridView.SuitButtons(g.Suit, Suits);
                            if (picked != g.Suit) apply("Đổi chất mục tiêu", l => l.Goals[index].Suit = picked);
                            if (!level.EnabledSuitEffects.Contains(g.Suit))
                                EditorGUILayout.HelpBox("Chất này chưa bật ở \"Chất có sức mạnh\" — mục tiêu không hoàn thành được.", MessageType.Error);
                            CountField(g, index, apply, "Số lần kích hoạt");
                            break;
                        }
                        case GoalType.SigilTrigger:
                        {
                            bool any = g.Suit == Suit.None;
                            bool nowAny = EditorGUILayout.ToggleLeft(L("Ấn chất nào cũng được", "Bỏ chọn để chỉ đếm ấn của 1 chất."), any);
                            if (nowAny != any) apply("Đổi chất ấn", l => l.Goals[index].Suit = nowAny ? Suit.None : Suit.Heart);
                            if (!nowAny)
                            {
                                Suit picked = LevelGridView.SuitButtons(g.Suit, Suits);
                                if (picked != g.Suit) apply("Đổi chất ấn", l => l.Goals[index].Suit = picked);
                            }
                            CountField(g, index, apply, "Số lần kích hoạt");
                            break;
                        }
                        case GoalType.ClearBlocker:
                        {
                            int bi = Mathf.Max(0, Array.IndexOf(Blockers, g.Blocker));
                            int nbi = EditorGUILayout.Popup(L("Loại vật cản", "Vật cản cần phá; bàn phải có đủ số lượng."), bi, BlockerNames.Select(b => new GUIContent(b)).ToArray());
                            if (nbi != bi || g.Blocker == BlockerType.None) apply("Đổi vật cản", l => l.Goals[index].Blocker = Blockers[nbi]);
                            CountField(g, index, apply, "Số lượng cần phá");
                            break;
                        }
                    }
                }
            }
        }

        private static void CountField(GoalData g, int index, Action<string, Action<LevelData>> apply, string label)
        {
            int count = EditorGUILayout.IntField(label, g.Count);
            if (count != g.Count) apply("Đổi số lần", l => l.Goals[index].Count = Mathf.Max(1, count));
        }

        private static void ReplaceGoal(LevelData level, int index, GoalData goal)
        {
            var list = level.Goals.ToList();
            list[index] = goal;
            level.Goals = list;
        }

        private static GoalData NewGoal(GoalType type)
        {
            switch (type)
            {
                case GoalType.CreateRank: return new GoalData { Type = type, Rank = Rank.Ten, Count = 1 };
                case GoalType.Score: return new GoalData { Type = type, Score = 1000 };
                case GoalType.SuitTrigger: return new GoalData { Type = type, Suit = Suit.Diamond, Count = 2 };
                case GoalType.ClearBlocker: return new GoalData { Type = type, Blocker = BlockerType.Stone, Count = 3 };
                default: return new GoalData { Type = type, Count = 1 };
            }
        }

        // ---------- Bộ bài ----------

        private static void DrawDeck(LevelData level, Action<string, Action<LevelData>> apply)
        {
            EditorGUILayout.LabelField(L("Bộ bài", "Những lá người chơi sẽ lần lượt rút trong màn."), EditorStyles.boldLabel);
            DeckData deck = level.Deck;

            int size = EditorGUILayout.IntField(L("Số lá người chơi có", "Tổng số lá được rút trong màn. Hết lá mà chưa xong mục tiêu là thua."), deck.Size);
            if (size != deck.Size) apply("Đổi số lá", l => l.Deck.Size = Mathf.Max(1, size));

            string scripted = deck.ScriptCardCount == 0 ? "không có" : $"{deck.ScriptCardCount} lá đầu";
            string random = deck.Random == null ? "không có" : $"{deck.RandomCardCount} lá sau";
            EditorGUILayout.LabelField(L("Lá sắp sẵn", "Các lá đầu được xếp cố định theo kịch bản (thường để dạy chơi). Tool giữ nguyên, không sửa."), new GUIContent(scripted));
            EditorGUILayout.LabelField(L("Lá rút ngẫu nhiên", "Sau khi hết lá sắp sẵn, game rút ngẫu nhiên theo các thiết lập dưới đây."), new GUIContent(random));
            if (deck.Size < deck.ScriptCardCount)
                EditorGUILayout.HelpBox("Số lá ít hơn số lá sắp sẵn.", MessageType.Warning);

            bool hasRandom = deck.Random != null;
            bool wantRandom = EditorGUILayout.Toggle(L("Có rút ngẫu nhiên", "Tắt = bộ bài chỉ gồm lá sắp sẵn."), hasRandom);
            if (wantRandom != hasRandom)
                apply("Bật/tắt phần ngẫu nhiên", l => l.Deck.Random = wantRandom
                    ? new RandomDeckData { MinRank = Rank.Two, MaxRank = Rank.Seven, Seed = (uint)(l.Id * 1000 + 1) }
                    : null);
            if (deck.Random != null) DrawRandomRange(deck.Random, apply);
            DrawPreview(level, apply);
        }

        private const int PreviewPieces = 15;

        /// <summary>Đợt 3: 15 lượt rút đầu (đúng thứ tự game rút) + nút xúc xắc đổi dãy lá ngẫu nhiên.</summary>
        private static void DrawPreview(LevelData level, Action<string, Action<LevelData>> apply)
        {
            EditorGUILayout.Space(4);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(L($"{PreviewPieces} lượt rút đầu", "Đúng thứ tự người chơi sẽ rút. Viền xanh = lá sắp sẵn, không viền = lá ngẫu nhiên; 2 lá liền = khối đôi."), EditorStyles.miniBoldLabel);
                using (new EditorGUI.DisabledScope(level.Deck.Random == null))
                {
                    if (GUILayout.Button(L("🎲 Đổi dãy lá", "Đổi mã xáo bài (seed) ngẫu nhiên → dãy lá ngẫu nhiên khác. Ctrl+Z để quay lại dãy cũ."), GUILayout.Width(100)))
                    {
                        uint seed = (uint)UnityEngine.Random.Range(1, int.MaxValue);
                        apply("Đổi seed (xúc xắc)", l => l.Deck.Random.Seed = seed);
                    }
                }
            }

            IReadOnlyList<Piece> pieces;
            try { pieces = LevelDeck.Preview(level.Deck); }
            catch (Exception e)
            {
                EditorGUILayout.HelpBox("Không xem trước được bộ bài: " + e.Message, MessageType.Warning);
                return;
            }

            const float cardW = 30f, cardH = 38f, gap = 4f;
            const float width = 326f;
            float x = 0, y = 0;
            var places = new List<(Rect rect, Piece piece, bool scripted)>();
            for (int i = 0; i < Math.Min(PreviewPieces, pieces.Count); i++)
            {
                float w = pieces[i].Count * cardW + (pieces[i].Count - 1) * 2f;
                if (x + w > width) { x = 0; y += cardH + gap; }
                places.Add((new Rect(x, y, w, cardH), pieces[i], i < level.Deck.Script.Count));
                x += w + gap;
            }
            Rect area = GUILayoutUtility.GetRect(width, y + cardH + 2);
            foreach (var (rect, piece, scripted) in places)
            {
                var r = new Rect(area.x + rect.x, area.y + rect.y, rect.width, rect.height);
                if (scripted) EditorGUI.DrawRect(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), new Color(0.3f, 0.8f, 0.45f, 0.9f));
                for (int k = 0; k < piece.Count; k++)
                {
                    Card card = piece.Cards[k];
                    var cr = new Rect(r.x + k * (cardW + 2f), r.y, cardW, cardH);
                    LevelEditorArt.DrawCard(cr, card.Rank, card.Suit);
                }
            }
            if (pieces.Count > PreviewPieces)
                EditorGUILayout.LabelField($"… còn {pieces.Count - PreviewPieces} lượt nữa (tổng {pieces.Count} lượt rút).", EditorStyles.miniLabel);
        }

        private static void DrawRandomRange(RandomDeckData rnd, Action<string, Action<LevelData>> apply)
        {

            GUIContent[] rankNames = DeckRanks.Select(r => new GUIContent(r.ToLabel())).ToArray();
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel(L("Lá ngẫu nhiên từ", "Hạng thấp nhất → cao nhất của lá rút ngẫu nhiên."));
                int mi = Mathf.Max(0, Array.IndexOf(DeckRanks, rnd.MinRank));
                int nmi = EditorGUILayout.Popup(mi, rankNames);
                GUILayout.Label("đến", GUILayout.Width(26));
                int xi = Mathf.Max(0, Array.IndexOf(DeckRanks, rnd.MaxRank));
                int nxi = EditorGUILayout.Popup(xi, rankNames);
                if (nmi != mi) apply("Đổi hạng thấp nhất", l => { l.Deck.Random.MinRank = DeckRanks[nmi]; if (l.Deck.Random.MaxRank < DeckRanks[nmi]) l.Deck.Random.MaxRank = DeckRanks[nmi]; });
                if (nxi != xi) apply("Đổi hạng cao nhất", l => { l.Deck.Random.MaxRank = DeckRanks[nxi]; if (l.Deck.Random.MinRank > DeckRanks[nxi]) l.Deck.Random.MinRank = DeckRanks[nxi]; });
            }
        }

        // ---------- Nâng cao ----------

        private static void DrawAdvanced(LevelData level, Action<string, Action<LevelData>> apply)
        {
            _advancedOpen = EditorGUILayout.Foldout(_advancedOpen, L("Nâng cao", "Các thiết lập ít khi cần đổi."), true, EditorStyles.foldoutHeader);
            if (!_advancedOpen) return;
            EditorGUI.indentLevel++;

            int phase = EditorGUILayout.IntField(L("Chặng (phase)", "Số chặng để phân nhóm màn — không ảnh hưởng lối chơi."), level.Phase);
            if (phase != level.Phase) apply("Đổi phase", l => l.Phase = Mathf.Max(1, phase));

            RandomDeckData rnd = level.Deck.Random;
            if (rnd == null)
            {
                EditorGUILayout.LabelField("(Bộ bài không rút ngẫu nhiên — không có thiết lập khác.)", EditorStyles.miniLabel);
                EditorGUI.indentLevel--;
                return;
            }

            float pair = EditorGUILayout.Slider(L("Tỉ lệ khối đôi", "Bao nhiêu phần lượt rút ra 1 cặp 2 lá dính nhau (0 = không có, 0.3 = khoảng 3/10 lượt)."), (float)rnd.PairRatio, 0f, 1f);
            if (Math.Abs(pair - rnd.PairRatio) > 1e-6) apply("Đổi tỉ lệ khối đôi", l => l.Deck.Random.PairRatio = Math.Round(pair, 2));

            long seed = EditorGUILayout.LongField(L("Mã xáo bài (seed)", "Quyết định thứ tự lá ngẫu nhiên. Cùng mã → lần nào chơi cũng ra cùng dãy lá. Đổi mã = đổi dãy lá (độ khó có thể đổi theo)."), rnd.Seed);
            seed = Math.Max(0, Math.Min(uint.MaxValue, seed));
            if (seed != rnd.Seed) apply("Đổi seed", l => l.Deck.Random.Seed = (uint)seed);

            _rankWeightsOpen = EditorGUILayout.Foldout(_rankWeightsOpen, L("Tỉ lệ ra từng hạng", "Đánh dấu hạng muốn ép tỉ lệ; hạng không đánh dấu chia đều phần còn lại."), true);
            if (_rankWeightsOpen)
                WeightFields(rnd.Ranks().ToArray(), r => r.ToLabel(), rnd.RankWeights, rnd.RankProbability,
                    w => apply("Đổi tỉ lệ hạng", l => l.Deck.Random.RankWeights = w));

            _suitWeightsOpen = EditorGUILayout.Foldout(_suitWeightsOpen, L("Tỉ lệ ra từng chất", "Đánh dấu chất muốn ép tỉ lệ; chất không đánh dấu chia đều phần còn lại."), true);
            if (_suitWeightsOpen)
                WeightFields(Suits, s => SuitNames[Array.IndexOf(Suits, s)], rnd.SuitWeights, rnd.SuitProbability,
                    w => apply("Đổi tỉ lệ chất", l => l.Deck.Random.SuitWeights = w));

            EditorGUI.indentLevel--;
        }

        private static void WeightFields<T>(T[] keys, Func<T, string> name, IReadOnlyDictionary<T, double> weights,
            Func<T, double> probability, Action<Dictionary<T, double>> set)
        {
            EditorGUI.indentLevel++;
            foreach (T key in keys)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool listed = weights.TryGetValue(key, out double w);
                    bool nowListed = EditorGUILayout.ToggleLeft(name(key), listed, GUILayout.Width(100));
                    double nw = w;
                    if (nowListed)
                        nw = EditorGUILayout.DelayedDoubleField(listed ? w : Math.Round(probability(key), 3));
                    else
                        GUILayout.FlexibleSpace();
                    GUILayout.Label($"= {probability(key):P0}", GUILayout.Width(44));
                    if (nowListed != listed || (nowListed && Math.Abs(nw - w) > 1e-9))
                    {
                        var copy = weights.ToDictionary(p => p.Key, p => p.Value);
                        if (nowListed) copy[key] = Math.Max(0, nw);
                        else copy.Remove(key);
                        set(copy);
                    }
                }
            }
            double sum = weights.Values.Sum();
            if (sum > 1.0001) EditorGUILayout.HelpBox($"Tổng tỉ lệ đã đánh dấu là {sum:0.###} (lớn hơn 1).", MessageType.Warning);
            EditorGUI.indentLevel--;
        }

        // ---------- Phần giữ nguyên ----------

        private static void DrawLocked(LevelData level)
        {
            EditorGUILayout.LabelField(L("Chỉ xem (giữ nguyên khi lưu)", "Các phần này sửa trong file JSON; tool không đổi chúng."), EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.LabelField("Hướng dẫn", level.Tutorial.Count == 0 ? "Không có" : $"{level.Tutorial.Count} bước" + (level.TutorialOnce ? " · chỉ lần chơi đầu" : ""));
                EditorGUILayout.LabelField("Lá có bàn tay gợi ý", CountHints(level) == 0 ? "Không có" : $"{CountHints(level)} lá");
                EditorGUILayout.LabelField("Lá đặt sẵn lúc vào màn", level.Opening.HasValue ? "Có (ô viền xanh \"Mở đầu\")" : "Không có");
            }
            if (level.Tutorial.Count > 0 || level.Opening.HasValue || CountHints(level) > 0)
                EditorGUILayout.HelpBox("Hướng dẫn / bàn tay gợi ý chỉ vào ô cố định trên bàn. Nếu vẽ lại hoặc đổi cỡ bàn, nhớ kiểm tra chúng còn chỉ đúng chỗ.", MessageType.Info);
        }

        private static int CountHints(LevelData level) => level.Deck.Script.Count(e => e.Hint.Count > 0);
    }
}

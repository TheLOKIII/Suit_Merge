using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Localization;

namespace SuitMerge.Tests
{
    /// <summary>Bước 4.5 — bảng chữ 2 ngôn ngữ (Data/Localization/Resources/strings.json).</summary>
    public class StringTableTests
    {
        private static string ProjectFile(string relative)
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            return roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
        }

        private static StringTable LoadProjectTable()
        {
            string path = ProjectFile("Assets/_Game/Data/Localization/Resources/strings.json");
            if (path == null) Assert.Inconclusive("Không tìm thấy strings.json (chạy từ thư mục project Unity).");
            return StringTable.Parse(File.ReadAllText(path));
        }

        [Test]
        public void ProjectTable_EveryKeyHasBothLanguages_AndSamePlaceholders()
        {
            StringTable table = LoadProjectTable();
            Assert.Greater(table.Count, 30);
            List<string> errors = table.Validate();
            Assert.AreEqual(0, errors.Count, string.Join("\n", errors));
        }

        [Test]
        public void ProjectTable_HasKeysUsedByCode()
        {
            StringTable table = LoadProjectTable();
            string[] used =
            {
                "hud.menu", "hud.up_next", "hud.drag_hint", "hud.best", "hud.level", "hud.goals", "hud.deck", "goal.score", "goal.rank", "hud.pair_hint", "fail.no_space_pair",
                "pair.title", "pair.no_space", "btn.swap_next", "btn.hammer_one",
                "btn.resume", "btn.restart", "btn.settings", "btn.home", "btn.play_again", "btn.continue", "btn.give_up",
                "btn.got_it", "btn.endless", "pause.title", "gameover.title", "label.score", "label.best", "label.new_best",
                "complete.title", "complete.done", "complete.reward", "fail.out_of_cards", "fail.board_full", "fail.subtitle",
                "unlock.title", "unlock.D.name", "unlock.D.desc", "unlock.C.name", "unlock.C.desc", "unlock.S.name",
                "unlock.S.desc", "unlock.H.name", "unlock.H.desc", "select.title", "settings.title", "settings.language",
                "lang.vi", "lang.en", "settings.effects", "btn.fx_full", "btn.fx_reduced", "settings.sound", "settings.music", "btn.on", "btn.off", "fx.diamond", "fx.heart", "fx.club", "fx.spade", "fx.combo", "fx.ace",
                "hud.chip_level", "hud.chip_score", "hud.chip_goal", "hud.chip_mode", "hud.chip_best", "hud.next",
                "pause.kept", "pause.endless", "pause.score_now", "pause.best", "btn.home_v", "leave.title", "leave.body",
                "leave.body_endless", "btn.stay", "btn.leave", "unlock.new", "unlock.sub", "btn.later",
                "complete.level", "result.score", "result.reward", "btn.next_level", "fail.title_cards", "fail.title_space",
                "fail.sub", "fail.body_cards", "fail.body_space", "goal.row_rank", "goal.row_ace", "goal.row_score", "goal.row_other",
                "gameover.end", "gameover.sub", "newbest.title", "newbest.sub", "hud.near_best", "gameover.near_best", "label.old_best", "hud.bar_goal",
                "settings.music_bg", "settings.vibrate", "settings.terms", "settings.version", "lang.title", "lang.button", "btn.done",
                "loading.status", "app.version", "home.player", "home.guest", "home.play", "home.level", "home.endless", "nav.shop", "nav.home", "nav.collection", "page.coming", "prelevel.goals", "prelevel.boosters", "btn.start", "goal.sub_rank", "goal.sub_ace", "goal.sub_trigger", "profile.title", "profile.choose", "profile.name", "btn.change", "btn.save", "dev.levels",
                "shop.sec_offer", "shop.sec_noads", "shop.sec_combo", "shop.sec_booster", "shop.sec_coin", "shop.sec_free",
                "shop.starter", "shop.starter_sub", "shop.noads", "shop.noads_sub", "shop.combo_mini", "shop.combo_power",
                "shop.combo_super", "shop.combo_legend", "shop.tag_popular", "shop.tag_best", "booster.undo", "booster.swap",
                "booster.hammer", "booster.joker", "shop.unlock_at", "shop.daily", "shop.ad", "btn.claim", "shop.watch",
                "shop.restore", "shop.owned", "shop.buy_title", "shop.price_one", "shop.you_have", "shop.buy_coins",
                "shop.more_coins", "btn.cancel", "shop.starter_title", "shop.starter_welcome", "shop.time_left", "shop.pack_body",
                "shop.processing", "shop.processing_body", "shop.success", "shop.success_body", "btn.great", "shop.cancelled",
                "shop.cancelled_body", "shop.failed", "shop.failed_body", "shop.offline", "shop.offline_body", "btn.retry",
                "btn.back_shop", "btn.to_shop", "shop.ad_title", "shop.ad_body", "btn.watch_ad", "shop.coins_plus", "shop.ad_left",
                "shop.daily_body", "shop.noads_body", "shop.expired", "shop.expired_body", "btn.other_packs", "shop.restored",
                "shop.restored_body", "shop.restored_none", "shop.noads_name", "btn.later",
                "shop.sec_theme", "theme.velvet", "theme.ink", "theme.neon", "theme.velvet_desc", "theme.ink_desc", "theme.neon_desc",
                "theme.in_use", "theme.change_hint", "theme.coming", "theme.coming_hint", "theme.coming_tag", "theme.coming_body",
                "theme.owned_body", "theme.not_owned_body", "btn.use_theme", "btn.view_shop", "collection.owned", "collection.using", "btn.got_it",
                "revive.title", "revive.reason_cards", "revive.reason_board", "revive.reason_pair", "revive.before", "revive.after",
                "revive.cards_left", "revive.cards_plus", "revive.lowest", "revive.freed", "revive.pair", "revive.single",
                "revive.fix_cards", "revive.fix_board", "revive.fix_pair", "revive.note", "revive.note_endless", "btn.skip", "btn.watch_ad",
                "tutorial.step", "tutorial.tap_continue",
                "shop.theme_only", "shop.theme_gift", "btn.try", "shop.all_themes", "shop.all_themes_sub", "shop.retail", "shop.tag_save", "theme.ink_detail", "theme.neon_detail", "theme.price", "theme.short", "theme.buy_title", "theme.left_after", "btn.confirm_price", "theme.unlocked", "theme.unlocked_body", "btn.use_now", "theme.trial_title", "theme.trial_body", "btn.start_trial", "theme.like_title", "theme.like_body", "theme.bundle_title", "theme.bundle_body", "theme.all_body", "btn.buy_coins",
                "unlock.pair.name", "unlock.pair.desc"
            };
            foreach (string key in used) Assert.IsTrue(table.Contains(key), $"Thiếu key \"{key}\"");
            Assert.AreEqual("TẠM DỪNG", table.Get("pause.title", StringTable.Vietnamese), "Chữ Việt lấy đúng Figma");
            Assert.AreEqual("PAUSED", table.Get("pause.title", StringTable.English));
        }

        [Test]
        public void Get_FallsBackToVietnamese_AndUnknownKeyIsNull()
        {
            StringTable t = StringTable.Parse("{ \"a\": { \"vi\": \"Xin chào\" }, \"_note\": \"bỏ qua\" }");
            Assert.AreEqual("Xin chào", t.Get("a", StringTable.English), "Thiếu tiếng Anh → tiếng Việt");
            Assert.IsNull(t.Get("b", StringTable.Vietnamese));
            Assert.IsFalse(t.Contains("_note"));
            Assert.AreEqual(1, t.Validate().Count, "Báo thiếu \"en\"");
        }

        [Test]
        public void Validate_PlaceholderMismatch()
        {
            StringTable t = StringTable.Parse("{ \"a\": { \"vi\": \"LEVEL {0}\", \"en\": \"LEVEL\" } }");
            StringAssert.Contains("chỗ trống", t.Validate().Single());
        }

        [Test]
        public void FormatNumber_ByLanguage()
        {
            Assert.AreEqual("1.500", StringTable.FormatNumber(1500, StringTable.Vietnamese));
            Assert.AreEqual("1,500", StringTable.FormatNumber(1500, StringTable.English));
            Assert.AreEqual("100.000", StringTable.FormatNumber(100000, StringTable.Vietnamese));
            Assert.AreEqual("0", StringTable.FormatNumber(0, StringTable.English));
        }
    }
}

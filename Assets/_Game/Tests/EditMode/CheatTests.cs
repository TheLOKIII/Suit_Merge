using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Rules;

namespace SuitMerge.Tests
{
    /// <summary>Bước Cheat (02/12, Docs 88): thao tác ẩn 3 vòng Âm thanh → Nhạc nền → Rung trong 15 giây, mật mã băm, nút chọn nhanh.</summary>
    public class CheatTests
    {
        private static readonly CheatSwitch[] Round = { CheatSwitch.Sound, CheatSwitch.Music, CheatSwitch.Vibrate };

        private static bool Tap(CheatGesture g, int rounds, double start = 0, double step = 0.5)
        {
            bool done = false;
            double t = start;
            for (int r = 0; r < rounds; r++)
                foreach (CheatSwitch s in Round) { done = g.Press(s, t); t += step; }
            return done;
        }

        [Test]
        public void ThreeRounds_InOrder_Completes()
        {
            var g = new CheatGesture();
            Assert.IsFalse(Tap(g, 2), "2 vòng chưa đủ");
            Assert.IsTrue(Tap(g, 1, start: 3), "vòng 3 xong → mở ô mật mã");
            Assert.AreEqual(0, g.Progress, "xong thì đếm lại từ đầu");
        }

        [Test]
        public void WrongOrder_Resets()
        {
            var g = new CheatGesture();
            Tap(g, 1);
            Assert.IsFalse(g.Press(CheatSwitch.Vibrate, 2), "sai thứ tự");
            Assert.AreEqual(0, g.Progress);
            Assert.IsFalse(Tap(g, 2, start: 3), "phải làm lại đủ 3 vòng");
            Assert.IsTrue(Tap(g, 1, start: 7));
        }

        [Test]
        public void SoundAfterMistake_StartsNewRound()
        {
            var g = new CheatGesture();
            g.Press(CheatSwitch.Sound, 0);
            g.Press(CheatSwitch.Music, 0.5);
            g.Press(CheatSwitch.Sound, 1); // sai (cần Rung) nhưng là Âm thanh → vòng mới
            Assert.AreEqual(1, g.Progress);
        }

        [Test]
        public void TooSlow_Resets()
        {
            var g = new CheatGesture();
            Assert.IsFalse(Tap(g, 3, step: 2.0), "9 lần bấm mất 16 giây > 15 giây");
            var g2 = new CheatGesture();
            Assert.IsTrue(Tap(g2, 3, step: 1.6), "9 lần bấm trong 12,8 giây");
        }

        /// <summary>Repo công khai → test KHÔNG chứa mật mã thật; kiểm cách so bằng mật mã giả.</summary>
        [Test]
        public void Code_MatchesHash_CaseSensitive_Trimmed()
        {
            string hash = CheatCode.Sha256("Demo123");
            Assert.IsTrue(CheatCode.Matches("Demo123", hash));
            Assert.IsTrue(CheatCode.Matches("  Demo123 ", hash), "bỏ khoảng trắng 2 đầu");
            Assert.IsFalse(CheatCode.Matches("demo123", hash), "phân biệt hoa thường");
            Assert.IsFalse(CheatCode.Matches("Demo12", hash));
            Assert.IsFalse(CheatCode.Matches("", hash));
            Assert.IsFalse(CheatCode.Matches(null, hash));
            Assert.IsFalse(CheatCode.Check("Demo123"));
        }

        /// <summary>Không file .cs nào (code game + test) chứa từ băm ra đúng mật mã thật (kiểm bằng mã băm, không cần biết mật mã).</summary>
        [Test]
        public void Password_NotInPlainTextAnywhereInCode()
        {
            string root = new[] { Directory.GetCurrentDirectory(), Environment.GetEnvironmentVariable("SUITMERGE_PROJECT") ?? "" }
                .Select(r => Path.Combine(r, "Assets/_Game")).FirstOrDefault(d => Directory.Exists(Path.Combine(d, "Scripts")));
            if (root == null) Assert.Inconclusive("Không thấy Assets/_Game.");
            var word = new System.Text.RegularExpressions.Regex(@"[A-Za-z0-9]{4,24}");
            var hits = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(f => word.Matches(File.ReadAllText(f)).Cast<System.Text.RegularExpressions.Match>().Any(m => CheatCode.IsSecret(m.Value)))
                .ToList();
            Assert.IsEmpty(hits, "mật mã không được ghi thẳng trong code: " + string.Join(", ", hits));
        }

        [Test]
        public void Shortcuts_SortedAndInRange()
        {
            var all = CheatShortcuts.All();
            Assert.AreEqual(16, all.Count);
            CollectionAssert.AreEqual(all.Select(e => e.Level).OrderBy(x => x).ToList(), all.Select(e => e.Level).ToList());
            Assert.IsTrue(all.All(e => e.Level >= 1 && e.Level <= 50));
            CollectionAssert.IsSubsetOf(new[] { 3, 4, 6, 8, 10, 11, 12, 13, 16, 18, 21, 23, 26, 31, 41, 50 }, all.Select(e => e.Level).ToList());
            Assert.IsTrue(CheatShortcuts.SeenBefore(16, 20));
            Assert.IsFalse(CheatShortcuts.SeenBefore(16, 16), "vào đúng level mở → chưa xem, popup giới thiệu hiện");
        }
    }
}

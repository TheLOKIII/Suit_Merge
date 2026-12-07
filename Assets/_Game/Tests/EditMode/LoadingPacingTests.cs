using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>07/12 (Q20-A, Q21-A): kiểm tra nhịp thanh Loading 2,4s + giữ 100% 0,25s và 4 mốc chữ trạng thái.</summary>
    public class LoadingPacingTests
    {
        private static string _root;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        [Test]
        public void Evaluate_IsClamped_StrictlyMonotonic_AndHitsStagedMilestones()
        {
            Assert.AreEqual(0f, LoadingPacing.Evaluate(-0.5f));
            Assert.AreEqual(0f, LoadingPacing.Evaluate(0f));
            Assert.AreEqual(1f, LoadingPacing.Evaluate(1f));
            Assert.AreEqual(1f, LoadingPacing.Evaluate(1.5f));

            float prev = -1f;
            for (int i = 0; i <= 200; i++)
            {
                float t = i / 200f;
                float p = LoadingPacing.Evaluate(t);
                Assert.Greater(p, prev, $"t={t} phải tăng đơn điệu");
                Assert.GreaterOrEqual(p, 0f);
                Assert.LessOrEqual(p, 1f);
                prev = p;
            }

            Assert.AreEqual(0.35f, LoadingPacing.Evaluate(0.28f), 0.01f, "mốc 1 đạt ~35%");
            Assert.AreEqual(0.75f, LoadingPacing.Evaluate(0.72f), 0.01f, "mốc 2 đạt ~75%");
            Assert.AreEqual(2.4f, LoadingPacing.DefaultMinDuration, 0.001f);
            Assert.AreEqual(0.25f, LoadingPacing.HoldAtFullSeconds, 0.001f);
        }

        [Test]
        public void StatusKey_SwitchesAcrossAll4Stages_AndExistsInStringsJson()
        {
            Assert.AreEqual(LoadingPacing.KeyData, LoadingPacing.StatusKey(0f));
            Assert.AreEqual(LoadingPacing.KeyData, LoadingPacing.StatusKey(0.34f));
            Assert.AreEqual(LoadingPacing.KeyAssets, LoadingPacing.StatusKey(0.35f));
            Assert.AreEqual(LoadingPacing.KeyAssets, LoadingPacing.StatusKey(0.74f));
            Assert.AreEqual(LoadingPacing.KeyTable, LoadingPacing.StatusKey(0.75f));
            Assert.AreEqual(LoadingPacing.KeyTable, LoadingPacing.StatusKey(0.99f));
            Assert.AreEqual(LoadingPacing.KeyReady, LoadingPacing.StatusKey(1f));

            string strings = File.ReadAllText(Root + "Assets/_Game/Data/Localization/Resources/strings.json");
            foreach (string key in new[] { LoadingPacing.KeyData, LoadingPacing.KeyAssets, LoadingPacing.KeyTable, LoadingPacing.KeyReady })
                StringAssert.Contains($"\"{key}\"", strings);
        }

        [Test]
        public void LoadingController_AndView_UseLoadingPacingAndHoldAtFull()
        {
            string ctrl = File.ReadAllText(Root + "Assets/_Game/Scripts/App/LoadingController.cs");
            foreach (string s in new[] { "LoadingPacing.DefaultMinDuration", "LoadingPacing.MaxStepDelta", "LoadingPacing.Evaluate", "LoadingPacing.StatusKey", "LoadingPacing.HoldAtFullSeconds", "SetStatus" })
                StringAssert.Contains(s, ctrl);

            string view = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Home/LoadingView.cs");
            StringAssert.Contains("SetStatus", view);
            StringAssert.Contains("ResolveStatusText", view);
        }
    }
}

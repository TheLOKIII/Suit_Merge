using NUnit.Framework;
using SuitMerge.Core.Config;

namespace SuitMerge.Tests
{
    /// <summary>Bước R (01/12) — toán bố cục co giãn: vùng an toàn, xếp vùng dọc, đổi neo giữ nguyên hình.</summary>
    public class ScreenLayoutTests
    {
        // Canvas Expand 500×1080: màn hẹp hơn tỉ lệ 500/1080 → rộng 500, cao hơn 1080; màn rộng hơn → cao 1080, rộng hơn 500.
        private static (float w, float h) Canvas(float screenW, float screenH)
        {
            float k = System.Math.Min(screenW / 500f, screenH / 1080f);
            return (screenW / k, screenH / k);
        }

        [Test]
        public void SafeArea_NotchPhone_ShrinksFrameToFit()
        {
            // iPhone tai thỏ 1284×2778: chừa 177 px trên (tai thỏ), 102 px dưới (thanh vuốt)
            var (cw, ch) = Canvas(1284f, 2778f);
            var f = ScreenLayout.FitSafeArea(0f, 102f, 1284f, 2778f - 177f - 102f, 1284f, 2778f, cw, ch);
            Assert.Less(f.h, 1080f, "vùng an toàn thấp hơn khung thiết kế");
            Assert.AreEqual(f.h / 1080f, f.scale, 1e-4f, "thu đều theo chiều cao");
            Assert.GreaterOrEqual(f.w / f.scale, 500f - 1e-3f, "khung (đơn vị trong) vẫn rộng ≥ 500");
            Assert.AreEqual(1080f, f.h / f.scale, 1e-3f, "khung (đơn vị trong) cao đúng 1080 → không chồng lên nhau");
            Assert.Greater(f.y, 0f, "đáy khung nằm trên thanh vuốt");
            Assert.LessOrEqual(f.y + f.h, ch - 177f / 2778f * ch + 1e-3f, "đỉnh khung nằm dưới tai thỏ");
        }

        [Test]
        public void SafeArea_WideScreen_KeepsScaleAndWidens()
        {
            var (cw, ch) = Canvas(1080f, 1920f); // 9:16 rộng hơn thiết kế
            var f = ScreenLayout.FitSafeArea(0f, 0f, 1080f, 1920f, 1080f, 1920f, cw, ch);
            Assert.AreEqual(1f, f.scale, 1e-5f, "không phóng to / thu nhỏ — giữ cỡ chuẩn");
            Assert.AreEqual(1080f, f.h, 1e-3f);
            Assert.Greater(f.w, 500f, "khung rộng hơn 500 → thanh tràn ngang kéo hết màn");
        }

        [Test]
        public void SafeArea_TallScreen_KeepsScaleAndHeightens()
        {
            var (cw, ch) = Canvas(960f, 2658f); // máy gập (gập lại) rất dài
            var f = ScreenLayout.FitSafeArea(0f, 0f, 960f, 2658f, 960f, 2658f, cw, ch);
            Assert.AreEqual(1f, f.scale, 1e-5f);
            Assert.AreEqual(500f, f.w, 1e-3f);
            Assert.Greater(f.h, 1300f, "khung cao hơn → thanh trên ghim đỉnh, thanh dưới ghim đáy");
        }

        [Test]
        public void Vertical_ZonesMatchFigma()
        {
            // Màn chơi: HUD (đáy ≤ 200) trên · bàn giữa · khay tay / booster (đỉnh ≥ 690) dưới
            Assert.AreEqual(PinV.Top, ScreenLayout.Vertical(30f, 124f, 200f, 690f), "tấm HUD");
            Assert.AreEqual(PinV.Middle, ScreenLayout.Vertical(200f, 668f, 200f, 690f), "bàn chơi");
            Assert.AreEqual(PinV.Bottom, ScreenLayout.Vertical(709f, 846f, 200f, 690f), "khay tay");
            Assert.AreEqual(PinV.Bottom, ScreenLayout.Vertical(874f, 976f, 200f, 690f), "thanh booster");
            // Home: nút CHƠI ở giữa, thanh điều hướng (đỉnh ≥ 940) dưới
            Assert.AreEqual(PinV.Middle, ScreenLayout.Vertical(742f, 842f, 200f, 940f), "nút CHƠI");
            Assert.AreEqual(PinV.Bottom, ScreenLayout.Vertical(952f, 1080f, 200f, 940f), "tab điều hướng");
        }

        [TestCase(PinH.Left, PinV.Top)]
        [TestCase(PinH.Right, PinV.Top)]
        [TestCase(PinH.Center, PinV.Middle)]
        [TestCase(PinH.Stretch, PinV.Bottom)]
        [TestCase(PinH.Proportional, PinV.Bottom)]
        [TestCase(PinH.Stretch, PinV.Stretch)]
        public void Anchors_KeepRectAtDesignSize(PinH h, PinV v)
        {
            // Ô ví ở Home (262, 42, 150×44 theo Figma) → gốc dưới-trái
            float minX = 262f, maxX = 412f, maxY = 1080f - 42f, minY = maxY - 44f;
            var a = ScreenLayout.Anchors(h, v, (minX + maxX) / 2f / 500f);
            var o = ScreenLayout.Offsets(minX, minY, maxX, maxY, 500f, 1080f, a.minX, a.minY, a.maxX, a.maxY);
            var r = ScreenLayout.Resolve(a.minX, a.minY, a.maxX, a.maxY, o.offMinX, o.offMinY, o.offMaxX, o.offMaxY, 500f, 1080f);
            Assert.AreEqual(minX, r.minX, 1e-3f); Assert.AreEqual(maxX, r.maxX, 1e-3f);
            Assert.AreEqual(minY, r.minY, 1e-3f); Assert.AreEqual(maxY, r.maxY, 1e-3f);
        }

        [Test]
        public void Anchors_OnBiggerScreen_PinToEdges()
        {
            const float W = 600f, H = 1400f; // khung lớn hơn thiết kế 100 ngang, 320 dọc
            // Ví (góc phải, mép trên): giữ khoảng cách tới mép phải và mép trên
            float minX = 262f, maxX = 412f, maxY = 1080f - 42f, minY = maxY - 44f;
            var a = ScreenLayout.Anchors(PinH.Right, PinV.Top, 0f);
            var o = ScreenLayout.Offsets(minX, minY, maxX, maxY, 500f, 1080f, a.minX, a.minY, a.maxX, a.maxY);
            var r = ScreenLayout.Resolve(a.minX, a.minY, a.maxX, a.maxY, o.offMinX, o.offMinY, o.offMaxX, o.offMaxY, W, H);
            Assert.AreEqual(500f - maxX, W - r.maxX, 1e-3f, "cách mép phải như Figma");
            Assert.AreEqual(1080f - maxY, H - r.maxY, 1e-3f, "cách mép trên như Figma");
            Assert.AreEqual(150f, r.maxX - r.minX, 1e-3f, "giữ cỡ");

            // Thanh điều hướng (tràn ngang, mép dưới): rộng hết màn, sát đáy
            a = ScreenLayout.Anchors(PinH.Stretch, PinV.Bottom, 0.5f);
            o = ScreenLayout.Offsets(0f, -300f, 500f, 106f, 500f, 1080f, a.minX, a.minY, a.maxX, a.maxY);
            r = ScreenLayout.Resolve(a.minX, a.minY, a.maxX, a.maxY, o.offMinX, o.offMinY, o.offMaxX, o.offMaxY, W, H);
            Assert.AreEqual(0f, r.minX, 1e-3f); Assert.AreEqual(W, r.maxX, 1e-3f);
            Assert.AreEqual(106f, r.maxY, 1e-3f, "đỉnh thanh cách đáy 106 như Figma");

            // Tab Cửa hàng (tâm 84 / 500 theo tỉ lệ): tâm ở 1/6 màn mới, giữ cỡ 166
            float c = 84f / 500f;
            a = ScreenLayout.Anchors(PinH.Proportional, PinV.Bottom, c);
            o = ScreenLayout.Offsets(1f, 0f, 167f, 128f, 500f, 1080f, a.minX, a.minY, a.maxX, a.maxY);
            r = ScreenLayout.Resolve(a.minX, a.minY, a.maxX, a.maxY, o.offMinX, o.offMinY, o.offMaxX, o.offMaxY, W, H);
            Assert.AreEqual(c * W, (r.minX + r.maxX) / 2f, 1e-3f);
            Assert.AreEqual(166f, r.maxX - r.minX, 1e-3f);

            // Bàn chơi (giữa): khoảng trống dư chia đều trên / dưới
            a = ScreenLayout.Anchors(PinH.Center, PinV.Middle, 0.5f);
            o = ScreenLayout.Offsets(16f, 1080f - 668f, 484f, 1080f - 200f, 500f, 1080f, a.minX, a.minY, a.maxX, a.maxY);
            r = ScreenLayout.Resolve(a.minX, a.minY, a.maxX, a.maxY, o.offMinX, o.offMinY, o.offMaxX, o.offMaxY, W, H);
            Assert.AreEqual(200f + (H - 1080f) / 2f, H - r.maxY, 1e-3f);
            Assert.AreEqual(W / 2f, (r.minX + r.maxX) / 2f, 1e-3f, "căn giữa ngang, không kéo méo");
            Assert.AreEqual(468f, r.maxX - r.minX, 1e-3f);
        }
    }
}

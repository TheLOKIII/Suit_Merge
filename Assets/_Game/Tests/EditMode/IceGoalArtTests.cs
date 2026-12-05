using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 102 (03/12): lá băng phải nhìn ra là băng (tấm kính phủ cả lá, không chỉ viền mảnh);
    /// icon mục tiêu Băng / Đá ở Thủy Mặc / Neon là vật thể cùng dáng Velvet, không phải ô vuông phẳng.
    /// </summary>
    public class IceGoalArtTests
    {
        private const string Img = "Assets/_Game/ArtV4/Images/";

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

        [TestCase("Velvet/Blocker/BlockerIce1.png", 0.30)]
        [TestCase("Velvet/Blocker/BlockerIce2.png", 0.45)]
        [TestCase("InkIce1Readable.png", 0.30)]
        [TestCase("InkIce2Readable.png", 0.45)]
        [TestCase("NeonIce1Readable.png", 0.30)]
        [TestCase("NeonIce2Readable.png", 0.45)]
        public void IceOverlay_CoversWholeCard(string file, double minMeanAlpha)
        {
            Png png = Png.Load(Root + Img + file);
            Assert.AreEqual(336, png.Width, file);
            Assert.AreEqual(352, png.Height, "336 × 336 lá + 16 px phần tràn (CardView.BackBottomBleed 0,05)");
            double mean = 0;
            int n = 0;
            for (int y = 0; y < 336; y++)
                for (int x = 0; x < 336; x++)
                {
                    int a = png.Alpha(x, y);
                    if (a == 0) continue;
                    mean += a / 255.0;
                    n++;
                }
            Assert.Greater(n, 336 * 336 * 0.9, "mặt kính phủ gần hết lá");
            Assert.GreaterOrEqual(mean / n, minMeanAlpha, "không quay lại kiểu chỉ có viền mảnh");
            Assert.Less(png.Alpha(168, 200), 200, "giữa lá vẫn trong để đọc chất / hạng");
        }

        [TestCase("Ink/GoalIce.png")]
        [TestCase("Ink/GoalStone.png")]
        [TestCase("Neon/GoalIce.png")]
        [TestCase("Neon/GoalStone.png")]
        public void GoalIcon_IsObjectNotSquareTile(string file)
        {
            Png png = Png.Load(Root + Img + file);
            Assert.AreEqual(128, png.Width);
            // ô vuông cũ phủ kín từ (11,11); khối băng / hòn đá dáng Velvet để trống góc
            Assert.Less(png.Alpha(14, 14), 40, "góc trên trái trống");
            Assert.Less(png.Alpha(114, 116), 40, "góc dưới phải trống");
            Assert.Greater(png.Alpha(64, 64), 200, "giữa icon đặc");
        }

        [Test]
        public void CardView_NoFrostTint()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Cards/CardView.cs");
            StringAssert.DoesNotContain("FrostTint", src, "bỏ lớp sương tô mặt lá — ảnh băng tự có mặt kính");
            StringAssert.Contains("Theme.GetIce(layers)", src);
        }

        /// <summary>Đọc PNG 8 bit RGBA / RGB không xen kẽ (đủ cho ảnh do Tools/art/gen_ice_goal.py ghi).</summary>
        internal sealed class Png
        {
            public int Width, Height;
            private int _bpp;
            private byte[] _px;

            public int Alpha(int x, int y) => _bpp == 4 ? _px[(y * Width + x) * 4 + 3] : 255;

            public static Png Load(string path)
            {
                byte[] b = File.ReadAllBytes(path);
                var png = new Png();
                var idat = new MemoryStream();
                int colorType = 0;
                for (int i = 8; i < b.Length;)
                {
                    int len = (b[i] << 24) | (b[i + 1] << 16) | (b[i + 2] << 8) | b[i + 3];
                    string type = System.Text.Encoding.ASCII.GetString(b, i + 4, 4);
                    if (type == "IHDR")
                    {
                        png.Width = (b[i + 8] << 24) | (b[i + 9] << 16) | (b[i + 10] << 8) | b[i + 11];
                        png.Height = (b[i + 12] << 24) | (b[i + 13] << 16) | (b[i + 14] << 8) | b[i + 15];
                        Assert.AreEqual(8, b[i + 16], "8 bit");
                        colorType = b[i + 17];
                        Assert.AreEqual(0, b[i + 20], "không xen kẽ");
                    }
                    else if (type == "IDAT") idat.Write(b, i + 8, len);
                    i += 12 + len;
                }
                Assert.That(colorType, Is.EqualTo(6).Or.EqualTo(2), "RGBA hoặc RGB");
                png._bpp = colorType == 6 ? 4 : 3;
                int stride = png.Width * png._bpp;
                var raw = new MemoryStream();
                idat.Position = 2; // bỏ đầu zlib
                using (var z = new DeflateStream(idat, CompressionMode.Decompress)) z.CopyTo(raw);
                byte[] d = raw.ToArray();
                png._px = new byte[stride * png.Height];
                for (int y = 0; y < png.Height; y++)
                {
                    int f = d[y * (stride + 1)];
                    int src = y * (stride + 1) + 1, dst = y * stride;
                    for (int x = 0; x < stride; x++)
                    {
                        int a = x >= png._bpp ? png._px[dst + x - png._bpp] : 0;
                        int up = y > 0 ? png._px[dst - stride + x] : 0;
                        int c = y > 0 && x >= png._bpp ? png._px[dst - stride + x - png._bpp] : 0;
                        int v = d[src + x];
                        switch (f)
                        {
                            case 1: v += a; break;
                            case 2: v += up; break;
                            case 3: v += (a + up) / 2; break;
                            case 4:
                                int p = a + up - c, pa = Math.Abs(p - a), pb = Math.Abs(p - up), pc = Math.Abs(p - c);
                                v += pa <= pb && pa <= pc ? a : pb <= pc ? up : c;
                                break;
                        }
                        png._px[dst + x] = (byte)v;
                    }
                }
                return png;
            }
        }
    }
}

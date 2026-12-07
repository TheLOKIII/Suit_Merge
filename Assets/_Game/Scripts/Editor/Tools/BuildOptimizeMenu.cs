using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.Core.Config;
using TMPro;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Docs 99 / 101 (bạn chốt 03/12) — tối ưu dung lượng:
    ///   T1 · nén ảnh Art theo nền tảng (Android ASTC 4×4 UI / 6×6 nền-hero, Windows BC7). Editor giữ ảnh gốc không nén.
    ///   T3 · Sprite Atlas V2 cho ảnh UI nhỏ (≤ 256 px) theo từng thư mục theme.
    ///   T5 · SFX (nạp khi mở) chất lượng Vorbis 100 % → 50 %; nhạc nền (stream) và kênh stereo giữ nguyên (không lệch độ to bước A).
    /// Ảnh PNG mới thêm vào Art/Images tự nhận luật T1 (bộ xử lý nhập bên dưới).
    /// </summary>
    public static class BuildOptimizeMenu
    {
        private const string Menu = "Suit Merge/Build/Tối ưu/";
        public const string AtlasDir = "Assets/_Game/Art/Atlas/";
        private const string AudioDir = "Assets/_Game/Audio";
        private const string BalooFontPath = "Assets/_Game/Fonts/Baloo2-Bold SDF.asset";
        public const float SfxQuality = 0.5f;

        [MenuItem(Menu + "Chạy cả 3 (T1 nén ảnh, T3 atlas, T5 âm thanh)", priority = 40)]
        public static void All()
        {
            var log = new StringBuilder();
            log.AppendLine(CompressTextures());
            log.AppendLine(BuildAtlases());
            log.AppendLine(CompressSfx());
            log.AppendLine(ShrinkBalooFont());
            Debug.Log(log.ToString());
            EditorUtility.DisplayDialog("Tối ưu dung lượng", log.ToString(), "OK");
        }

        [MenuItem(Menu + "T1 · Nén ảnh theo nền tảng", priority = 41)]
        public static void CompressMenu() => Debug.Log(CompressTextures());

        [MenuItem(Menu + "T3 · Tạo Sprite Atlas theo theme", priority = 42)]
        public static void AtlasMenu() => Debug.Log(BuildAtlases());

        [MenuItem(Menu + "T5 · Nén nhẹ âm thanh SFX", priority = 43)]
        public static void SfxMenu() => Debug.Log(CompressSfx());

        [MenuItem(Menu + "T6 · Thu gọn Font Baloo 2", priority = 44)]
        public static void FontMenu()
        {
            string msg = ShrinkBalooFont();
            Debug.Log(msg);
            EditorUtility.DisplayDialog("Thu gọn Font Baloo 2", msg, "OK");
        }

        // ───────────── T1 ─────────────

        /// <summary>
        /// Ghi đè Android / Standalone theo <see cref="TextureBudget"/>. Trả true nếu có đổi.
        /// Ảnh thuộc Sprite Atlas: bỏ ghi đè (giữ gốc không nén) — atlas tự nén một lần (Đợt 3a, xem <see cref="TextureBudget.CompressSource"/>).
        /// </summary>
        public static bool ApplyCompression(TextureImporter imp, string path)
        {
            TextureBudget.Kind kind = TextureBudget.Classify(path);
            imp.GetSourceTextureWidthAndHeight(out int w, out int h);
            bool raw = !TextureBudget.CompressSource(path, w, h);
            bool changed = false;
            changed |= SetPlatform(imp, "Android", raw, kind == TextureBudget.Kind.Large ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4);
            changed |= SetPlatform(imp, "Standalone", raw, TextureImporterFormat.BC7);
            return changed;
        }

        private static bool SetPlatform(TextureImporter imp, string platform, bool raw, TextureImporterFormat format)
        {
            TextureImporterPlatformSettings s = imp.GetPlatformTextureSettings(platform);
            bool wantOverride = !raw;
            if (s.overridden == wantOverride && (!wantOverride || (s.format == format && s.maxTextureSize == imp.maxTextureSize))) return false;
            s.overridden = wantOverride;
            s.format = format;
            s.maxTextureSize = imp.maxTextureSize;
            s.compressionQuality = 50; // "Normal": ASTC 4×4 / BC7 vẫn giữ viền sắc; "Best" làm lần nhập đầu chậm gấp nhiều lần
            imp.SetPlatformTextureSettings(s);
            return true;
        }

        public static string CompressTextures()
        {
            int changed = 0, total = 0, inAtlas = 0;
            var count = new Dictionary<TextureBudget.Kind, int>();
            long before = 0, after = 0;
            AssetDatabase.StartAssetEditing();
            var dirty = new List<TextureImporter>();
            try
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TextureBudget.Root.TrimEnd('/') }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!TextureBudget.InScope(path) || !(AssetImporter.GetAtPath(path) is TextureImporter imp)) continue;
                    total++;
                    TextureBudget.Kind kind = TextureBudget.Classify(path);
                    count[kind] = count.TryGetValue(kind, out int c) ? c + 1 : 1;
                    imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                    float scale = Mathf.Min(1f, (float)imp.maxTextureSize / Mathf.Max(w, h));
                    int sw = Mathf.RoundToInt(w * scale), sh = Mathf.RoundToInt(h * scale);
                    before += TextureBudget.EstimateBytes(sw, sh, kind, imp.textureCompression != TextureImporterCompression.Uncompressed);
                    bool compress = TextureBudget.CompressSource(path, w, h);
                    if (!compress && kind != TextureBudget.Kind.Raw) inAtlas++;
                    else after += TextureBudget.EstimateBytes(sw, sh, kind, true); // ảnh trong atlas: tính ở trang atlas, không tính ảnh gốc
                    if (ApplyCompression(imp, path)) { dirty.Add(imp); changed++; }
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            foreach (TextureImporter imp in dirty) imp.SaveAndReimport();
            return $"T1 · nén ảnh: {total} ảnh (UI {Get(count, TextureBudget.Kind.Ui)} · nền/hero {Get(count, TextureBudget.Kind.Large)} · icon giữ gốc {Get(count, TextureBudget.Kind.Raw)}; {inAtlas} ảnh trong atlas giữ gốc, atlas tự nén), đổi {changed}. " +
                   $"Bộ nhớ ảnh ước: {before / 1048576f:0} MB → {after / 1048576f:0} MB (Android/Windows; Editor giữ gốc).";
        }

        private static int Get(Dictionary<TextureBudget.Kind, int> d, TextureBudget.Kind k) => d.TryGetValue(k, out int v) ? v : 0;

        /// <summary>Ảnh mới thêm vào Art/Images: tự nhận luật nén (ảnh cũ chạy menu T1).</summary>
        private class Importer : AssetPostprocessor
        {
            private void OnPreprocessTexture()
            {
                if (!TextureBudget.InScope(assetPath) || !(assetImporter is TextureImporter imp) || !imp.importSettingsMissing) return;
                ApplyCompression(imp, assetPath);
            }
        }

        // ───────────── T3 ─────────────

        public static string BuildAtlases()
        {
            var groups = new SortedDictionary<string, List<Texture2D>>();
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TextureBudget.Root.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter imp) || imp.textureType != TextureImporterType.Sprite) continue;
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                string g = TextureBudget.AtlasGroup(path, w, h);
                if (g == null) continue;
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (tex == null) continue;
                if (!groups.TryGetValue(g, out List<Texture2D> list)) groups[g] = list = new List<Texture2D>();
                list.Add(tex);
            }
            Directory.CreateDirectory(AtlasDir);
            var log = new StringBuilder("T3 · Sprite Atlas:");
            foreach (var e in groups)
            {
                string path = AtlasDir + "Atlas_" + e.Key + ".spriteatlasv2";
                var atlas = new SpriteAtlasAsset();
                atlas.Add(e.Value.Cast<Object>().ToArray());
                SpriteAtlasAsset.Save(atlas, path);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                if (AssetImporter.GetAtPath(path) is SpriteAtlasImporter si)
                {
                    si.includeInBuild = true;
                    si.packingSettings = new SpriteAtlasPackingSettings
                    {
                        blockOffset = 1, padding = 4, enableRotation = false, enableTightPacking = false, enableAlphaDilation = true,
                    };
                    si.textureSettings = new SpriteAtlasTextureSettings
                    {
                        readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Bilinear,
                    };
                    si.SetPlatformSettings(AtlasPlatform("DefaultTexturePlatform", TextureImporterFormat.Automatic, false));
                    si.SetPlatformSettings(AtlasPlatform("Android", TextureImporterFormat.ASTC_4x4, true));
                    si.SetPlatformSettings(AtlasPlatform("Standalone", TextureImporterFormat.BC7, true));
                    si.SaveAndReimport();
                }
                log.Append($" {e.Key} {e.Value.Count} ảnh ·");
            }
            return log.ToString().TrimEnd('·', ' ') + $" (ảnh UI ≤ {TextureBudget.AtlasMaxSide} px, trang {TextureBudget.AtlasPageSize}, ra {AtlasDir})";
        }

        private static TextureImporterPlatformSettings AtlasPlatform(string name, TextureImporterFormat format, bool overridden) => new TextureImporterPlatformSettings
        {
            name = name,
            overridden = overridden,
            maxTextureSize = TextureBudget.AtlasPageSize,
            format = format,
            textureCompression = TextureImporterCompression.Uncompressed,
            compressionQuality = 50,
        };

        // ───────────── T5 ─────────────

        public static string CompressSfx()
        {
            int sfx = 0, changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioDir }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is AudioImporter imp)) continue;
                AudioImporterSampleSettings s = imp.defaultSampleSettings;
                if (s.loadType == AudioClipLoadType.Streaming) continue; // nhạc nền giữ nguyên
                sfx++;
                if (s.compressionFormat == AudioCompressionFormat.Vorbis && Mathf.Approximately(s.quality, SfxQuality)) continue;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = SfxQuality;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
                changed++;
            }
            return $"T5 · âm thanh: {sfx} SFX → Vorbis {SfxQuality * 100:0} % (đổi {changed}); nhạc nền stream + kênh stereo giữ nguyên.";
        }

        // ───────────── T6 ─────────────

        /// <summary>Xoá dữ liệu atlas động dư trong Baloo2-Bold SDF (17+ MB → < 1 MB) và bật tự dọn khi build (giữ nguyên GUID).</summary>
        public static string ShrinkBalooFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BalooFontPath);
            if (font == null) return "T6 · không tìm thấy " + BalooFontPath;
            long before = File.Exists(BalooFontPath) ? new FileInfo(BalooFontPath).Length : 0;
            var so = new SerializedObject(font);
            SerializedProperty prop = so.FindProperty("m_ClearDynamicDataOnBuild");
            if (prop != null) { prop.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
            if (font.atlasPopulationMode == AtlasPopulationMode.Dynamic)
                font.ClearFontAssetData(setAtlasSizeToZero: true);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(BalooFontPath, ImportAssetOptions.ForceSynchronousImport);
            long after = File.Exists(BalooFontPath) ? new FileInfo(BalooFontPath).Length : 0;
            return $"T6 · Font Baloo 2: {before / 1048576f:0.00} MB → {after / 1048576f:0.00} MB (đã bật Clear Dynamic Data On Build).";
        }
    }
}

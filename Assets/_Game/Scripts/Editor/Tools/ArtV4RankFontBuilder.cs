using System.IO;
using SuitMerge.View.Cards;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Đợt 2 · Font hạng riêng từng theme (khớp màn chơi đã duyệt trên Figma):
    /// Velvet = Abril Fatface, Thủy Mặc = Kaisei Tokumin ExtraBold, Neon = Oxanium ExtraBold.
    /// Tạo TMP SDF tĩnh chỉ chứa ký tự rank, fallback Baloo2 (cho ★ Joker), rồi gán vào Cards.asset của theme.
    /// </summary>
    public static class ArtV4RankFontBuilder
    {
        private const string ThemesDir = "Assets/_Game/Data/Themes/";
        private const string RankFontDir = "Assets/_Game/Fonts/Rank/";
        private const string RankCharacters = "0123456789AJQK";
        private static readonly string[] Themes = { "Velvet", "Ink", "Neon" };
        private static readonly string[] Files = { "AbrilFatface-Regular", "KaiseiTokumin-ExtraBold", "Oxanium-ExtraBold" };

        [MenuItem("Suit Merge/Art v4/Build rank fonts")]
        public static void Build()
        {
            var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Game/Fonts/Baloo2-Bold SDF.asset");
            for (int i = 0; i < Themes.Length; i++)
            {
                string ttfPath = RankFontDir + Files[i] + ".ttf";
                var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
                if (font == null) throw new FileNotFoundException(ttfPath);
                string assetPath = RankFontDir + Files[i] + " SDF.asset";
                if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null) AssetDatabase.DeleteAsset(assetPath);

                var fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 512, 512, AtlasPopulationMode.Dynamic, false);
                fa.name = Files[i] + " SDF";
                if (!fa.TryAddCharacters(RankCharacters, out string missing) || !string.IsNullOrEmpty(missing))
                    Debug.LogWarning($"[RankFont] {Files[i]} thiếu ký tự: {missing}");
                fa.atlasPopulationMode = AtlasPopulationMode.Static;
                if (fallback != null) fa.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { fallback };

                AssetDatabase.CreateAsset(fa, assetPath);
                foreach (var tex in fa.atlasTextures) { tex.name = fa.name + " Atlas"; AssetDatabase.AddObjectToAsset(tex, fa); }
                fa.material.name = fa.name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
                EditorUtility.SetDirty(fa);

                var cards = AssetDatabase.LoadAssetAtPath<CardTheme>(ThemesDir + Themes[i] + "/Cards.asset");
                if (cards != null) { cards.font = fa; EditorUtility.SetDirty(cards); }
                Debug.Log($"[RankFont] {Themes[i]}: {assetPath} ({fa.characterTable.Count} ký tự)");
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("ART_V4_RANK_FONTS_OK");
        }
    }
}

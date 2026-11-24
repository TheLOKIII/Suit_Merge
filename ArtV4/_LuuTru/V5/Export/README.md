# Raster assets v5

- Icons256/: 25 transparent PNGs at256×256.
- Boosters512/: 12 transparent PNGs at512×512, four boosters for each of three themes.
- shop-boosters-atlas-1536.png: supplementary atlas; does not replace the three existing Figma atlas frames.
- atlas-manifest.json: sprite rectangles in both top-left and Unity bottom-left coordinates; names, pivots and source hashes.

Suggested Unity import: Sprite (2D and UI), Multiple for the atlas, max texture size2048, NPOT scale None, mipmaps disabled, alpha transparency enabled. The atlas has4px spacing between256px sprites.

These files were not imported or tested in the Unity runtime in this turn. UI vectors, fonts, full backgrounds and the main atlas re-export still require the final Figma/export pass. Source masters are outside Assets/ to avoid importing1254px originals as runtime icons.

Run ../export-raster-assets.ps1 to regenerate these PNGs from the source masters. See ../CHANGELOG_V5.md for known design issues and the Education MCP quota blocker.

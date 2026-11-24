Add-Type -AssemblyName System.Drawing
$assetRoot = $PSScriptRoot
$projectRoot = Split-Path (Split-Path $assetRoot -Parent) -Parent
$outputRoot = Join-Path $assetRoot 'Export'
$iconRoot = Join-Path $outputRoot 'Icons256'
$popupRoot = Join-Path $outputRoot 'Boosters512'
New-Item -ItemType Directory -Force -Path $iconRoot,$popupRoot | Out-Null
$sources = @(Get-ChildItem -LiteralPath (Join-Path $assetRoot 'Masters') -Filter '*.png' -File | ForEach-Object { [pscustomobject]@{name=$_.BaseName;path=$_.FullName} })
$velvet = @{
  VelvetUndo = 'ArtV4/casual-v8-undo.png'
  VelvetSwap = 'ArtV4/Production/Masters/swapPieces.png'
  VelvetHammer = 'ArtV4/Production/Masters/hammer.png'
  VelvetJoker = 'ArtV4/Production/Masters/joker.png'
}
foreach ($name in $velvet.Keys) { $sources += [pscustomobject]@{name=$name;path=(Join-Path $projectRoot $velvet[$name])} }
$sources = @($sources | Sort-Object name)
function Export-Square([string]$sourcePath,[string]$destination,[int]$size) {
  $source = [Drawing.Image]::FromFile($sourcePath)
  $bitmap = New-Object Drawing.Bitmap($size,$size,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $graphics = [Drawing.Graphics]::FromImage($bitmap)
  $graphics.Clear([Drawing.Color]::Transparent)
  $graphics.CompositingMode = [Drawing.Drawing2D.CompositingMode]::SourceCopy
  $graphics.CompositingQuality = [Drawing.Drawing2D.CompositingQuality]::HighQuality
  $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $graphics.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $scale = [Math]::Min($size/$source.Width,$size/$source.Height)
  $width = [single]($source.Width*$scale); $height = [single]($source.Height*$scale)
  $graphics.DrawImage($source,[Drawing.RectangleF]::new(($size-$width)/2,($size-$height)/2,$width,$height))
  $bitmap.Save($destination,[Drawing.Imaging.ImageFormat]::Png)
  $graphics.Dispose(); $bitmap.Dispose(); $source.Dispose()
}
$atlasSize = 1536
$atlas = New-Object Drawing.Bitmap($atlasSize,$atlasSize,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
$atlasGraphics = [Drawing.Graphics]::FromImage($atlas)
$atlasGraphics.Clear([Drawing.Color]::Transparent)
$atlasGraphics.CompositingMode = [Drawing.Drawing2D.CompositingMode]::SourceCopy
$manifest = @()
for ($index=0; $index -lt $sources.Count; $index++) {
  $item = $sources[$index]
  $iconPath = Join-Path $iconRoot ($item.name+'.png')
  Export-Square $item.path $iconPath 256
  if ($item.name -match '(Undo|Swap|Hammer|Joker)$') { Export-Square $item.path (Join-Path $popupRoot ($item.name+'.png')) 512 }
  $x=2+($index%5)*260; $y=2+[Math]::Floor($index/5)*260
  $tile=[Drawing.Image]::FromFile($iconPath)
  $atlasGraphics.DrawImageUnscaled($tile,$x,$y); $tile.Dispose()
  $manifest += [pscustomobject]@{name=$item.name;icon=('Icons256/'+$item.name+'.png');width=256;height=256;atlasRectTopLeft=@{x=$x;y=$y;width=256;height=256};unityRectBottomLeft=@{x=$x;y=($atlasSize-$y-256);width=256;height=256};pivot=@{x=0.5;y=0.5};pixelsPerUnit=100;sourceSHA256=(Get-FileHash -LiteralPath $item.path -Algorithm SHA256).Hash}
}
$atlas.Save((Join-Path $outputRoot 'shop-boosters-atlas-1536.png'),[Drawing.Imaging.ImageFormat]::Png)
$atlasGraphics.Dispose(); $atlas.Dispose()
[pscustomobject]@{atlas='shop-boosters-atlas-1536.png';size=1536;iconSize=256;gutterBetweenSprites=4;format='RGBA PNG';sprites=$manifest} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $outputRoot 'atlas-manifest.json') -Encoding utf8
[pscustomobject]@{icons=(Get-ChildItem -LiteralPath $iconRoot -Filter '*.png').Count;popupBoosters=(Get-ChildItem -LiteralPath $popupRoot -Filter '*.png').Count;atlasSize=$atlasSize}

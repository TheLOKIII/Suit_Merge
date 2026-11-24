Add-Type -AssemblyName System.Drawing
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$jobs = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'screens-manifest.json') | ConvertFrom-Json
$labelFont = New-Object Drawing.Font('Arial', 12, [Drawing.FontStyle]::Bold)
$brush = New-Object Drawing.SolidBrush([Drawing.Color]::FromArgb(40,35,50))
for ($start = 0; $start -lt $jobs.Count; $start += 6) {
  $bitmap = New-Object Drawing.Bitmap(1560, 605)
  $graphics = [Drawing.Graphics]::FromImage($bitmap)
  $graphics.Clear([Drawing.Color]::FromArgb(235,235,239))
  $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  for ($offset = 0; $offset -lt 6 -and ($start+$offset) -lt $jobs.Count; $offset++) {
    $item = $jobs[$start+$offset]
    $path = Join-Path (Split-Path $taskRoot -Parent | Split-Path -Parent) $item.destination
    if (Test-Path -LiteralPath $path) {
      $picture = [Drawing.Image]::FromFile($path)
      $graphics.DrawImage($picture, (10+$offset*260), 50, 250, 540)
      $graphics.DrawString(($item.id+' '+$item.name), $labelFont, $brush, [Drawing.RectangleF]::new((10+$offset*260),7,250,43))
      $picture.Dispose()
    }
  }
  $file = Join-Path $PSScriptRoot ('contact-{0:D2}.png' -f ([int]($start/6)+1))
  $bitmap.Save($file,[Drawing.Imaging.ImageFormat]::Png)
  $graphics.Dispose(); $bitmap.Dispose()
}
$brush.Dispose(); $labelFont.Dispose()

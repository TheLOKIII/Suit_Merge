$ErrorActionPreference = 'Stop'
$jobsPath = Join-Path $PSScriptRoot 'production-upload-jobs.json'
$items = Get-Content -LiteralPath $jobsPath -Raw | ConvertFrom-Json
$destDir = Join-Path $PSScriptRoot 'Production/Masters'
New-Item -ItemType Directory -Path $destDir -Force | Out-Null
$items | ForEach-Object -Parallel {
    Copy-Item -LiteralPath $_.path -Destination $_.dest
    $raw = & curl.exe --fail --show-error --silent --max-time 90 -X POST -H 'Content-Type: image/png' --data-binary ('@' + $_.dest) $_.url
    if ($LASTEXITCODE -ne 0) { throw ('Upload failed: ' + $_.key) }
    $result = $raw | ConvertFrom-Json
    if (-not $result.success) { throw ('Upload rejected: ' + $_.key) }
    [pscustomobject]@{key=$_.key; node=$result.placedOnNodeId; hash=$result.imageHash}
} -ThrottleLimit 3 | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'production-upload-results.json')
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'production-upload-results.json')

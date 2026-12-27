param([string]$Build, [string]$Destination)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (!$Build) { $Build = Join-Path $root 'Builds/Browser/Build' }
if (!$Destination) { $Destination = Join-Path $root 'dist' }
$bundle = @(
    (Join-Path $PSScriptRoot 'index.html')
    (Join-Path $root 'Assets/Vetrisko/Interface/Press/Waypoint.png')
)
foreach ($name in 'Browser.loader.js','Browser.data.unityweb','Browser.framework.js.unityweb','Browser.wasm.unityweb') {
    $bundle += Join-Path $Build $name
}
foreach ($src in $bundle) {
    $file = Get-Item -LiteralPath $src -ErrorAction Stop
    if ($file.Length -le 30 -or $file.Length -gt 25MB) { throw "Unexpected size for $src" }
}
[IO.Directory]::CreateDirectory($Destination) | Out-Null
foreach ($src in $bundle) {
    $target = Join-Path $Destination (Split-Path -Leaf $src)
    $hash = (Get-FileHash -LiteralPath $src).Hash
    if (!(Test-Path -LiteralPath $target) -or (Get-FileHash -LiteralPath $target).Hash -ne $hash) {
        Copy-Item -LiteralPath $src -Destination $target
    }
    if ((Get-FileHash -LiteralPath $target).Hash -ne $hash) { throw $target }
}
Write-Output 'Six checked player files ready for static hosting.'

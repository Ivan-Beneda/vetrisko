# PowerShell 7. Runtime-only allowlist for a Windows x64 Mono player.
param([string] $Archive, [string] $Player, [switch] $Smoke)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (!$Player) { $Player = Join-Path $root 'Builds/Windows' }
if (!$Archive) { $Archive = Join-Path $root 'Builds/Vetrisko-Windows-1.3.0.zip' }
$path = [IO.Path]::GetFullPath($Archive)
$sum = $path + '.sha256'
if ((Test-Path -LiteralPath $path) -or (Test-Path -LiteralPath $sum)) { throw 'Choose a new package name.' }
$Player = (Resolve-Path -LiteralPath $Player).Path
$runtime = @('D3D12','MonoBleedingEdge','Vetrisko_Data','Vetrisko.exe','UnityCrashHandler64.exe','UnityPlayer.dll',
    'dstorage.dll','dstoragecore.dll','concrt140.dll','msvcp140.dll','msvcp140_1.dll','msvcp140_2.dll',
    'msvcp140_atomic_wait.dll','msvcp140_codecvt_ids.dll','vcruntime140.dll','vcruntime140_1.dll','vcruntime140_threads.dll')
$source = [ordered]@{}
foreach ($part in $runtime) {
    $file = Get-Item -LiteralPath (Join-Path $Player $part)
    $files = if ($file.PSIsContainer) { Get-ChildItem -LiteralPath $file.FullName -Recurse -File } else { $file }
    foreach ($entry in $files) {
        $member = [IO.Path]::GetRelativePath($Player, $entry.FullName).Replace('\','/')
        if ($entry.LinkType -or $member -match '^\.\.|[.](pdb|mdb|log|bak|dmp)$|BackUpThisFolder') { throw $member }
        $source.Add('Vetrisko/' + $member, $entry.FullName)
    }
}
foreach ($part in 'PLAY.txt','CREDITS.md','Assets/Vetrisko/Interface/Fonts/alegreyasc-OFL.txt','Assets/Vetrisko/Interface/Fonts/alegreyasans-OFL.txt') {
    $item = Get-Item -LiteralPath (Join-Path $root $part)
    $source.Add(('Vetrisko/' + $item.Name), $item.FullName)
}
$assembly = $source['Vetrisko/Vetrisko_Data/Managed/Vetrisko.Runtime.dll']
$reader = [Reflection.PortableExecutable.PEReader]::new([IO.File]::OpenRead($assembly))
try {
    foreach ($record in $reader.ReadDebugDirectory()) {
        if ($record.Type -ne 'CodeView') { continue }
        $where = $reader.ReadCodeViewDebugDirectoryData($record).Path
        if ($where -match '(?i)^[a-z]:[\\/]|^[\\/]{2}|^/(home|Users)/') {
            throw 'The game assembly still has an absolute system path. Use the Windows release exporter.'
        }
    }
} finally { $reader.Dispose() }
$archiveFile = [IO.Compression.ZipFile]::Open($path,[IO.Compression.ZipArchiveMode]::Create)
$expected = @{}
try {
    foreach ($item in $source.GetEnumerator()) {
        $expected.Add($item.Key, (Get-FileHash -LiteralPath $item.Value).Hash)
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archiveFile,$item.Value,$item.Key,[IO.Compression.CompressionLevel]::Optimal)
    }
} finally { $archiveFile.Dispose() }
$testFile = [IO.Compression.ZipFile]::OpenRead($path)
try {
    if ($source.Count -ne $testFile.Entries.Count) { throw 'Unexpected member count' }
    foreach ($entry in $testFile.Entries) {
        $content = $entry.Open()
        try {
            if ((Get-FileHash -InputStream $content).Hash -ne $expected[$entry.FullName]) {
                throw "Mismatched content for $($entry.FullName)"
            }
        } finally { $content.Dispose() }
    }
} finally { $testFile.Dispose() }
& (Join-Path $PSScriptRoot 'Privacy.ps1') -Archive $path
$hash = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
$row = $hash + '  ' + [IO.Path]::GetFileName($path) + [char]10
[IO.File]::WriteAllText($sum, $row, [Text.UTF8Encoding]::new($false))
if ([IO.File]::ReadAllText($sum) -cne $row) { throw 'Digest verification failed.' }
Write-Host $expected.Count 'members' (Get-Item -LiteralPath $path).Length 'bytes' $hash
if (!$Smoke) { return }
$test = Join-Path (Split-Path -Parent $path) ('proof-' + [guid]::NewGuid().ToString('N'))
[IO.Compression.ZipFile]::ExtractToDirectory($path, $test)
$checks = @(
    @{ E = 'Hearth'; W = 1280; H = 720; Flags = @('-vetrisko-home','-vetrisko-short','-vetrisko-en','-vetrisko-miss') },
    @{ E = 'March'; W = 768; H = 1280; Flags = @('-vetrisko-short','-vetrisko-touch','-vetrisko-big','-vetrisko-lite') },
    @{ E = 'Free'; W = 1600; H = 900; Flags = @() }
)
foreach ($check in $checks) {
    $log = $check.E + '.log'
    $argv = @('-batchmode','-force-d3d11','-vetrisko-check','-screen-fullscreen','0','-screen-width',
        $check.W,'-screen-height',$check.H,'-logFile',$log) + $check.Flags
    $proc = Start-Process -FilePath (Join-Path $test 'Vetrisko/Vetrisko.exe') -ArgumentList $argv -WorkingDirectory $test -WindowStyle Hidden -PassThru
    if (!$proc.WaitForExit(480000)) { throw "Player is still running as PID $($proc.Id)" }
    $record = Join-Path $test $log
    if ($proc.ExitCode -ne 0 -or (Select-String -LiteralPath $record -Pattern 'Exception:|Assertion failed|VETRISKO PLAYER FAIL')) {
        throw "Failed to verify $($check.E). Inspect $log"
    }
    $match = Select-String -SimpleMatch -LiteralPath $record -Pattern ('VETRISKO PLAYER PASS ' + $check.E + ' ')
    if (!$match) { throw "No result for $($check.E)" }
    $air = Select-String -SimpleMatch -LiteralPath $record -Pattern ('VETRISKO AIR ' + $check.E + ' ')
    if (!$air -or $air.Line -notmatch 'knots=(\d+) stamps=\1 retries=(\d+) ticks=') { throw "Missing survey proof for $($check.E)" }
    if ($check.E -eq 'Hearth' -and $Matches[2] -ne '1') { throw "Expected one retried leg" }
    $glass = Select-String -SimpleMatch -LiteralPath $record -Pattern ('VETRISKO GLASS ' + $check.E + ' ')
    $lamp = if ($check.E -eq 'Hearth') { 'ferry' } else { 'road' }
    if (!$glass -or !$glass.Line.Contains("lamp=$lamp loaded=True")) { throw "Missing $lamp proof for $($check.E)" }
    Write-Output $glass.Line
    Write-Output $air.Line
    Write-Output $match.Line
}

param([string]$Feed = 'https://github.com/salmoriGG/Tomorrow-Releases/releases/latest/download/latest.json')
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$project = Split-Path $PSScriptRoot -Parent
$homeDir = Split-Path $project -Parent
$compiler = Join-Path $homeDir 'Tools\nsis-3.13\makensis.exe'
$build = Join-Path $project 'Build'
$env:TEMP = Join-Path $homeDir 'UnityData\Temp'
$env:TMP = $env:TEMP
$versionLine = Select-String -Path "$project\ProjectSettings\ProjectSettings.asset" -Pattern '^  bundleVersion: (\d{1,4}\.\d{1,4}\.\d{1,4})(-beta)?$'
if (!$versionLine) { throw 'Set bundleVersion to x.y.z or x.y.z-beta.' }
$base = $versionLine.Matches[0].Groups[1].Value
$beta = $versionLine.Matches[0].Groups[2].Success
$version = if ($beta) { "$base-beta" } else { $base }
$display = if ($beta) { "$base Beta" } else { $base }
$numeric = if ($beta) { "$base.0" } else { "$base.1" }
if (!(Test-Path $compiler)) { throw 'Extract the official NSIS 3.13 zip to Tools first.' }
if ($Feed -and ($Feed -notmatch '^https://[^\s?#@]+/latest\.json$' -or $Feed.Length -gt 790 -or ![uri]::IsWellFormedUriString($Feed,[UriKind]::Absolute))) { throw 'Use an HTTPS URL ending in /latest.json without credentials or query parameters.' }
if (!(Select-String -LiteralPath "$build\Editor.log" -SimpleMatch -Pattern 'Build Finished, Result: Success.' -Quiet)) { throw 'Build the player successfully first.' }
$binary = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes("$build\Tomorrow_Data\globalgamemanagers"))
if (!$binary.Contains($version)) { throw 'Player version does not match project settings. Rebuild before distribution.' }
$release = Join-Path $project "Releases\$version"
$stage = Join-Path $env:TEMP ('Package-' + [guid]::NewGuid().ToString('N'))
$payload = Join-Path $stage 'Game'
$clean = Join-Path $stage 'OwnedFiles.nsh'
$name = "Tomorrow-$version-win64.exe"
New-Item -ItemType Directory -Path $release,$payload -Force | Out-Null
try {
    $files = 'Tomorrow.exe','UnityPlayer.dll','UnityCrashHandler64.exe','concrt140.dll','dstorage.dll','dstoragecore.dll','msvcp140.dll','msvcp140_1.dll','msvcp140_2.dll','msvcp140_atomic_wait.dll','msvcp140_codecvt_ids.dll','vcruntime140.dll','vcruntime140_1.dll','vcruntime140_threads.dll'
    foreach ($item in $files) { Copy-Item -LiteralPath "$build\$item" -Destination $payload }
    foreach ($item in 'Tomorrow_Data','D3D12','MonoBleedingEdge') { Copy-Item -LiteralPath "$build\$item" -Destination $payload -Recurse }
    $assembly = "$payload\Tomorrow_Data\Managed\Assembly-CSharp.dll"
    $bytes = [IO.File]::ReadAllBytes($assembly)
    $pe = [Reflection.PortableExecutable.PEReader]::new([IO.MemoryStream]::new($bytes))
    try {
        foreach ($entry in $pe.ReadDebugDirectory()) {
            if ($entry.Type -ne [Reflection.PortableExecutable.DebugDirectoryEntryType]::CodeView) { continue }
            $info = $pe.ReadCodeViewDebugDirectoryData($entry)
            if ([IO.Path]::GetFileName($info.Path) -ne 'Assembly-CSharp.pdb') { throw 'Unexpected debug record.' }
            $offset = $entry.DataPointer + 24
            if ($entry.DataSize -lt 25 + [Text.Encoding]::UTF8.GetByteCount($info.Path)) { throw 'Invalid debug record size.' }
            [Array]::Clear($bytes,$offset,$entry.DataSize-24)
            [Text.Encoding]::UTF8.GetBytes('Assembly-CSharp.pdb').CopyTo($bytes,$offset)
        }
    } finally { $pe.Dispose() }
    [IO.File]::WriteAllBytes($assembly,$bytes)
    $pack = "$payload\LanguagePacks\zh-CN"
    New-Item -ItemType Directory -Path $pack | Out-Null
    foreach ($item in 'strings.txt','market.txt') { Copy-Item -LiteralPath "$build\LanguagePacks\zh-CN\$item" -Destination $pack }
    Set-Content -LiteralPath "$payload\Installed.txt" -Value '[Tomorrow]',"Version=$numeric","Release=$version" -Encoding ascii
    Set-Content -LiteralPath "$payload\DefaultFeed.txt" -Value $Feed -Encoding utf8NoBOM
    Copy-Item -LiteralPath "$PSScriptRoot\WorldData.txt" -Destination $payload
    $all = Get-ChildItem -LiteralPath $payload -File -Recurse -Force
    if ($all | Where-Object { $_.Name -match '(^hideout\.|\.(log|bak|pdb|cs|mdb|key|pem|pfx)$)' -or $_.FullName -match '\\(Saves|Updates)\\' }) { throw 'Private or development file in payload.' }
    $owned = foreach ($entry in $all) {
        $relative = $entry.FullName.Substring($payload.Length+1)
        if ($relative -match '[\$"\r\n]') { throw 'Unexpected file name.' }
        'Delete "$Root\'+$relative+'"'
    }
    $owned += foreach ($entry in Get-ChildItem -LiteralPath $payload -Directory -Recurse | Sort-Object { $_.FullName.Length } -Descending) {
        'RMDir "$Root\'+$entry.FullName.Substring($payload.Length+1)+'"'
    }
    $owned += 'RMDir "$Root"'
    Set-Content -LiteralPath $clean -Value $owned -Encoding utf8BOM
    $size = [math]::Ceiling(($all | Measure-Object Length -Sum).Sum / 1KB)
    & $compiler '/V2' '/WX' "/DDISPLAY=$display" "/DNUMERIC=$numeric" "/DOUTPUT=$stage\$name" "/DPAYLOAD=$payload" "/DCLEAN=$clean" "/DKIB=$size" "$PSScriptRoot\Setup.nsi"
    if ($LASTEXITCODE -ne 0) { throw 'NSIS compilation failed.' }
    $setup = Get-Item -LiteralPath "$stage\$name"
    $hash = (Get-FileHash -LiteralPath $setup.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    $manifest = [ordered]@{product='Tomorrow';version=$version;file=$name;bytes=$setup.Length;sha256=$hash}
    $manifest | ConvertTo-Json | Set-Content -LiteralPath "$stage\latest.json" -Encoding utf8NoBOM
    Copy-Item -LiteralPath $setup.FullName -Destination "$release\$name" -Force
    Copy-Item -LiteralPath "$stage\latest.json" -Destination "$release\latest.json" -Force
    Write-Output "Release: $release\$name"
    Write-Output "Manifest: $release\latest.json"
    Write-Output "SHA-256: $hash"
} finally {
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
}

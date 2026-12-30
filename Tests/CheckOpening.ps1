$ErrorActionPreference='Stop'
$env:TEMP=$env:TMP=(Resolve-Path UnityData/Temp).Path
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
function check($test,$name){if(!$test){throw $name};$script:checks++}
$scriptPath='Tomorrow/Assets/Resources/Opening/Reel.txt'
$text=[IO.File]::ReadAllText($scriptPath)
$reel=[Tomorrow.Prologue]::new($text)
check ($reel.Length -eq 261 -and $reel.Count -eq 38) 'length'
check ($reel.Index -eq 0 -and $reel.Current.page -eq 1 -and $reel.Move(-1) -and $reel.Index -eq 0) 'first'
$seen=[Collections.Generic.HashSet[int]]::new()
$reel.Paused=$true
for($j=0;$j -lt $reel.Count;$j++){
    $shot=$reel.Current
    $null=$seen.Add($shot.page)
    check ($reel.Index -eq $j -and $reel.Local -eq 0 -and $reel.Time -eq $shot.start) "seek $j"
    check ($reel.Step(1440) -and $reel.Local -eq 0) "pause $j"
    check (Test-Path ('Tomorrow/Assets/Resources/Opening/{0:d2}.png' -f $shot.page)) "image $j"
    check ($reel.Move(1) -eq ($j -lt $reel.Count-1)) "next $j"
}
check ($seen.Count -eq 32) 'drawing count'
for($j=36;$j -ge 0;$j--){check ($reel.Move(-1) -and $reel.Index -eq $j) "reverse $j"}
$reel.Paused=$false
for($k=1;$k -lt 261*8;$k++){
    check ($reel.Step(.125) -and $reel.Time -eq $k*.125 -and $reel.Local -ge 0 -and $reel.Local -lt $reel.Current.duration) "step $k"
}
check (!$reel.Step(.125) -and $reel.Index -eq 37) 'complete'
foreach($bad in @('', '0 301 1 1 100 100 0 0','1 1 -1 1 100 100 0 0','1 6 1 0 99 100 0 0','1 6 1 0 110 100 101 0','1 6 1 0 110')){
    $rejected=$false
    try{$null=[Tomorrow.Prologue]::new($bad)}catch{$rejected=$true}
    check $rejected "accepted $bad"
}
$reel=[Tomorrow.Prologue]::new($text.Replace("`n","`r`n"))
check ($reel.Step(260.75) -and $reel.Current.page -eq 30 -and !$reel.Step(.5)) 'long step'
check ((Get-FileHash Tomorrow/Build/Saves/hideout.v8.json).Hash -eq 'C59E701DFF412791722B7EB5C3989B9B924866F3CCB3D85D7D219C889D012620') 'production save changed'
foreach($version in @('0.1.13','1.0.0','12.123.1234')){check ([Tomorrow.Prologue]::ShortCut($version)) "stable $version"}
foreach($version in @('0.1.13-beta','1.0.0-beta','1.0.0-rc1','1.0','1.0.0.1','')){check (![Tomorrow.Prologue]::ShortCut($version)) "other $version"}
$long=[Tomorrow.Prologue]::new($text,$false)
$short=[Tomorrow.Prologue]::new($text,$true)
check ($long.Duration -eq 261 -and $short.Duration -eq 174) 'version durations'
for($i=0;$i -lt $short.Count;$i++){
    check ($long.Current.page -eq $short.Current.page -and [Math]::Abs($long.Elapsed-$short.Elapsed*1.5) -lt .0001) "seek mapping $i"
    check (Test-Path ('Tomorrow/ArtSource/Opening/Plates/{0:d2}.png' -f $short.Current.page)) "plate $i"
    $null=$long.Move(1);$null=$short.Move(1)
}
$short.Paused=$true
check ($short.Move(-1) -and $short.Step(45) -and $short.Index -eq 36 -and $short.Local -eq 0) 'paused reverse'
$long=[Tomorrow.Prologue]::new($text,$false);$short=[Tomorrow.Prologue]::new($text,$true)
for($i=0;$i -lt 1392;$i++){
    check ($long.Index -eq $short.Index -and $short.Time -eq $long.Time -and $short.Elapsed -eq $i*.125) "clock $i"
    check ($long.Step(.1875) -eq $short.Step(.125)) "advance $i"
}
check ($short.Elapsed -eq 174 -and $long.Elapsed -eq 261 -and $short.Index -eq 37) 'both end'
"PASS: $checks opening checks; $($seen.Count) unique pages, $($reel.Count) shots, $($short.Duration) and $($long.Duration) seconds"

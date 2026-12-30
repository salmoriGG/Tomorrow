$ErrorActionPreference='Stop'
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
[Tomorrow.Catalog]::Load([IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt'),'')
$options=[Text.Json.JsonSerializerOptions]::new(); $options.IncludeFields=$true; $options.IgnoreReadOnlyProperties=$true
function verify($result,$label){if(!$result){throw $label};$script:count++}
function at($x,$z,$d=0){[Tomorrow.Site]::new($x,$z,$d)}
function cell($x,$z){[Tomorrow.ServiceRun]::Cell($x,$z)}
function route($src,$kind,$path,$parent=0){
    $r=[Tomorrow.ServiceRun]::new();$r.type=$kind;$r.source=$src;$r.parent=$parent
    if(!$parent){$r.points.Add([Tomorrow.ServiceRun]::Origin($s,$src))}
    foreach($p in $path){$r.points.Add($p)}
    $answer=$w.Lay($r);verify ($answer -eq 'routePlaced') "lay $src $kind $answer"
}
function roundtrip {
    verify ($s.Valid()) 'invalid state before serialization'
    $raw=[Text.Json.JsonSerializer]::Serialize($s,[Tomorrow.State],$options)
    $script:s=[Text.Json.JsonSerializer]::Deserialize($raw,[Tomorrow.State],$options)
    verify ($s.Upgrade() -and $s.Valid()) 'reload'
    $script:w=[Tomorrow.World]::new($s);$script:u=$s.utilities
}
function fresh {$script:s=[Tomorrow.State]::new();$script:w=[Tomorrow.World]::new($s);$script:u=$s.utilities}
function moveSite($id,$p){verify ($w.Move($id,$p)) "move $id to $($p.x),$($p.z),$($p.turn)"}
$s=[Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText('Tomorrow/Build/Saves/hideout.v8.json'),[Tomorrow.State],$options)
verify ($s.Upgrade()) 'upgrade original'
roundtrip
foreach($r in $u.runs){$id=$r.source;$p=$s.sites[$id];moveSite $id (at 68 35 1);moveSite $id $p}
roundtrip
fresh
$null=$w.EngineSwitch()
route 37 Power @((cell 44 1),(cell 8 1))
route 37 Power @((cell 34 1),(cell 34 9)) 1
route 37 Power @((cell 34 5),(cell 39 5)) 2
$plan=[Text.Json.JsonSerializer]::Serialize($u.runs,$u.runs.GetType(),$options)
moveSite 37 (at 68 41 1)
moveSite 37 (at 68 41 2)
verify (!$w.Move(37,$s.sites[0])) 'overlap still blocked'
moveSite 29 (at 6 1 1)
verify ($s.Lit(29)) 'power on'
moveSite 29 (at 6 1 2)
verify ($s.Lit(29)) 'rotated lit'
moveSite 29 (at 6 49 1)
verify (!$s.Lit(29)) 'out of range'
moveSite 29 (at 6 1 3)
moveSite 39 (at 35 -1 0)
verify ($s.Lit(39)) 'moved sconce'
roundtrip
verify ($plan -eq [Text.Json.JsonSerializer]::Serialize($u.runs,$u.runs.GetType(),$options)) 'trunk or branch altered'
verify ($s.Lit(29) -and $s.Lit(39)) 'power after reload'
verify ($w.Lift(0) -eq 'branchFirst') 'preserve branch guard'
$r=[Tomorrow.ServiceRun]::new();$r.source=37;$r.points.Add(1);$r.points.Add(2)
verify ($w.Lay($r) -eq 'needRoute') 'new root must start at current source'
$u.runs[0].points[0]=-1
verify (!$s.Valid()) 'reject invalid anchor'
fresh
route 13 Water @([Tomorrow.ServiceRun]::Origin($s,58))
moveSite 13 (at 65 34 1)
moveSite 58 (at 18 4 1)
$w.Advance(1);verify ($u.water[58] -gt 0) 'water after move and rotation'
verify ($w.Stow(90,0,0,0,13) -eq 'stored') 'connected tank to storage'
$before=$u.water[13];$w.Advance(1);verify ($before -eq $u.water[13]) 'no supply from stored tank'
roundtrip
verify ($w.Retrieve(0) -eq 'retrieved') 'return tank'
$w.Advance(1);verify ($u.water[13] -lt $before) 'flow restored'
route 17 Gasoline @([Tomorrow.ServiceRun]::Origin($s,37))
moveSite 17 (at 65 40 3)
verify ($w.Supply(1,17) -eq 'installed') 'connected fuel source'
roundtrip
verify ($w.Supply(1,0) -eq 'removed') 'return fuel source'
route 2 Network @([Tomorrow.ServiceRun]::Origin($s,1))
moveSite 2 (at 62 24 1)
moveSite 1 (at 1 40 1)
roundtrip
fresh
moveSite 38 (at 17 4)
moveSite 21 (at 14 4)
$null=$w.EngineSwitch()
route 37 Power @([Tomorrow.ServiceRun]::Origin($s,38))
foreach($pair in @(@(21,38),@(38,58))){verify ($w.Wire([Tomorrow.Circuit]::new($pair[0],$pair[1],'Data')) -eq 'connected') 'create data link'}
verify ($u.MaterialFeed(58)) 'live data'
moveSite 38 (at 12 3)
verify (!$u.MaterialFeed(58) -and $u.lines.Count -eq 2) 'pause data'
roundtrip
moveSite 38 (at 17 4 1)
verify ($u.MaterialFeed(58)) 'restore data'
moveSite 21 (at 5 35 1)
verify (!$u.MaterialFeed(58)) 'moved rack'
moveSite 21 (at 14 4)
roundtrip
verify ($u.MaterialFeed(58)) 'restored after load'
"PASS: $script:count relocation checks"

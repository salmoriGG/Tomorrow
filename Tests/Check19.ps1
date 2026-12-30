$ErrorActionPreference='Stop'
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
[Tomorrow.Catalog]::Load([IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt'),'')
$s=[Tomorrow.State]::new();$w=[Tomorrow.World]::new($s);$u=$s.utilities
function ok($b,$m){if(!$b){throw $m};$script:n++}
function pt($x,$z){[Tomorrow.Site]::new($x,$z,0)}
function lay($a,$b,$t='Power'){
$r=[Tomorrow.ServiceRun]::new();$r.source=$a;$r.type=$t
foreach($i in $a,$b){$r.points.Add([Tomorrow.ServiceRun]::Origin($s,$i))}
ok ($w.Lay($r) -eq 'routePlaced') "route $a-$b $t"
}
$opt=[Text.Json.JsonSerializerOptions]::new();$opt.IncludeFields=$true;$opt.IgnoreReadOnlyProperties=$true
foreach($v in 1..7){
$f="Tomorrow/Build/Saves/hideout.v$v.json"
if(Test-Path $f){$d=[Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText($f),[Tomorrow.State],$opt)
"v$v upgrade $($d.Upgrade()) valid $($d.Valid()) items $($d.inventory.items.Count) minute $($d.minute)"}}
$a=[Tomorrow.HexWorld]::new([IO.File]::ReadAllBytes('Tomorrow/Assets/Resources/Earth.bytes'))
ok ($a.Count -eq 1492992 -and $a.Steps($a.Home) -eq 0) 'earth'
foreach($i in 0..59){ok ($s.CanPlace($i,$s.sites[$i])) "placement $i"}
foreach($i in 21,38,55,56,57,58,59){$v=$s.sites[$i];"site $i $($v.x),$($v.z)"}
ok ($w.WallStrip((pt 0 0),(pt 4 0),$false)) 'wall'
$id=$w.Buy(3003)
ok ($w.Install($id,(pt 1 0),'')) 'wide'
ok (!$w.WallStrip((pt 2 0),(pt 2 0),$true)) 'support'
ok ($w.Unmount($id) -eq 'storedDecor') 'unmount'
ok ($w.Move(39,(pt 0 0))) 'sconce'
ok (!$w.WallStrip((pt 0 0),(pt 1 0),$true)) 'sconce lock'
ok ($w.Install($w.Buy(3002),(pt 1 0),'')) 'wall lamp'
ok ($w.Install($w.Buy(3004),(pt 2 0),'')) 'neon'
ok ($w.Install($w.Buy(3005),(pt 4 0),[guid]::NewGuid().ToString('N'))) 'art'
ok ($w.Install($w.Buy(3001),(pt 0 1),'')) 'floor lamp'
ok ($s.Valid()) 'fixture validity'
$null=$w.EngineSwitch()
lay 37 39
ok ($s.mounts[0].Lit($s)) 'electric'
$lamp=$s.mounts[0].id
ok ($w.Install($lamp,[Tomorrow.Site]::new(1,0,2),'')) 'rotate wired lamp'
ok ($w.Unmount($lamp) -eq 'storedDecor') 'return wired lamp'
ok ($w.Install($lamp,(pt 1 0),'')) 'reconnect wired lamp'
lay 37 55
lay 37 56
lay 37 58
$null=$w.SwitchClimate(55);$null=$w.SwitchClimate(56)
$w.Advance(90)
ok ($s.roomTenths -eq 220 -and $s.chillTenths -eq 0 -and $s.freezeTenths -eq -380) 'climate'
foreach($k in 0..2){
$i=$w.Buy(3101);$h=$s.inventory.items[$i];$h.place=58;$h.layer=$k;$h.x=0;$h.y=0
ok ($w.Put($i,$h)) "stock $k"
ok ($w.Cook($k,$k) -eq 'livingStarted') "cook $k"
}
$w.Advance(31)
ok ($w.PackMeal(0) -eq 'livingPacked') 'pack'
ok ($w.EatMeal(1) -eq 'livingAte') 'eat'
ok ($w.Train(1) -eq 'livingTrained') 'gym'
ok ($w.Stow(90,0,25,35,13) -eq 'stored') 'tank'
lay 21 58 Water
$w.Advance(5)
ok ($u.water[58] -gt 0 -and $u.water[13] -lt 1840000) 'water'
ok ($s.Valid()) 'save'
$restored=[Text.Json.JsonSerializer]::Deserialize([Text.Json.JsonSerializer]::Serialize($s,[Tomorrow.State],$opt),[Tomorrow.State],$opt)
ok ($restored.Valid() -and $restored.mounts.Count -eq 4) 'reload'
$s=[Tomorrow.State]::new();$w=[Tomorrow.World]::new($s)
foreach($i in 0..1279){ok ($w.Buy(2282) -eq $i) "buy $i"}
ok ($w.Buy(2282) -eq -1 -and $s.Valid()) 'capacity'
"$script:n checks passed"

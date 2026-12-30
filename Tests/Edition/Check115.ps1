$ErrorActionPreference='Stop'
$env:TEMP=$env:TMP=(Resolve-Path UnityData/Temp).Path
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
function ok($test,$msg){if(!$test){throw $msg};$script:checks++}
[Tomorrow.Catalog]::Load([IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt'),[IO.File]::ReadAllText('Tomorrow/LanguagePacks/zh-CN/market.txt'))
$opt=[Text.Json.JsonSerializerOptions]::new();$opt.IncludeFields=$true;$opt.IgnoreReadOnlyProperties=$true
function encode($a){[Text.Json.JsonSerializer]::Serialize($a,[Tomorrow.State],$opt)}
function decode($str){[Text.Json.JsonSerializer]::Deserialize($str,[Tomorrow.State],$opt)}
function reload {
 ok ($s.Valid()) "invalid save chapter $($s.field.chapter) turn $($s.field.turn)"
 $script:s=decode (encode $s); $script:w=[Tomorrow.World]::new($s);$script:f=$s.field
 ok ($s.Upgrade() -and $s.Valid()) 'restore'
}
function fresh {$script:s=[Tomorrow.State]::new();$script:w=[Tomorrow.World]::new($s);$script:f=$s.field}
$map=[Tomorrow.HexWorld]::new([IO.File]::ReadAllBytes('Tomorrow/Assets/Resources/Earth.bytes'))
$targets=@{};$data=[IO.File]::ReadAllBytes('Tomorrow/Assets/Resources/Earth.bytes')
function target($k,$i){if($map.Steps($i) -gt 0 -and (!$targets.ContainsKey($k) -or $map.Steps($i) -lt $map.Steps($targets[$k]))){$targets[$k]=$i}}
for($j=6;$j -lt $data.Length;$j+=5){if($data[$j] -gt 1){target ([int]$data[$j]) (($j-6)/5)}}
foreach($l in [IO.File]::ReadAllLines('Tomorrow/Assets/Resources/Deposits.txt')){if($l.Contains('|')){target 6 ([int]($l.Split('|')[0]))}}
foreach($k in 2..6){ok ($targets.ContainsKey($k)) "unreachable $k";"Target $k = $($targets[$k]) / $($map.Steps($targets[$k])) steps"}
$sky=[Tomorrow.Weather+Reading]::new();$sky.Celsius=20
function ready {if($s.energy -lt 72 -or $f.health -lt 70){ok ($w.Use(7,8) -eq 'rested') 'bed'};while($s.hydration -lt 75){ok ($w.Drink() -eq 'opDrank') 'drink'}}
function route($from,$to,$type){$r=[Tomorrow.ServiceRun]::new();$r.source=$from;$r.type=$type;foreach($i in $from,$to){$r.points.Add([Tomorrow.ServiceRun]::Origin($s,$i))};ok ($w.Lay($r) -eq 'routePlaced') "lay $from $to"}
function gear($id,$x){$n=$w.Buy($id);$h=$s.inventory.items[$n];$h.place=57;$h.x=$x;$h.y=0;ok ($w.Put($n,$h)) "gear $id"}
function explore($site,$num,$mode){
 ready
 $n=$f.runs;$loot=$s.inventory.items.Count
 ok ($w.Deploy($map,$targets[$site],$site -eq 6,$sky,$false) -eq 'opLanded') "launch $site"
 ok ($w.Deploy($map,$targets[$site],$false,$sky,$false) -eq 'opNoPath') 'double start'
 while($f.searches -lt $num -or $f.patrol){
  if($f.patrol){ok ($w.Act('Extract',$map) -eq 'opContact') 'exit blocked';$null=$w.Act('Slip',$map)} else {$null=$w.Act('Search',$map)}
  ok ($f.active) 'unexpected loss';reload
 }
 $money=$f.credits;$bag=$f.bag.Count
 ok ($w.Act($mode,$map) -in 'opSold','opSafe') "extract $mode"
 if($mode -eq 'Trade'){ok ($s.inventory.items.Count -eq $loot -and $f.credits -gt $money) 'trade haul'}
 else {ok ($s.inventory.items.Count -ge $loot+$bag-1) 'keep haul'}
 ok (!$f.active -and $f.runs -eq $n+1 -and $w.Act('Extract',$map) -eq 'invalid') 'duplicate extract'; reload
}
function claim($choice=0){$c=$f.chapter;$xp=$f.xp;ok ($f.secured -and $w.Claim($false,$choice) -eq 'opClaimed') "claim $c";ok ($f.chapter -eq $c+1 -and $f.xp -eq $xp+125 -and $w.Claim($false,0) -eq 'invalid') 'duplicate';reload}
fresh
foreach($p in [Tomorrow.Catalog]::Sorted){
 foreach($t in 0..3){$h=[Tomorrow.Holding]::new();$h.product=$p.id;$h.turn=$t;$h.place=90;$h.x=32-$h.Width;$h.y=40-$h.Height;$s.inventory.items.Add($h);ok ($s.inventory.Valid($s.utilities)) "fits $($p.sku) $t";$h.x++;$s.inventory.items[0]=$h;ok (!$s.inventory.Valid($s.utilities)) 'edge';$s.inventory.items.Clear()}
}
foreach($k in 0,2,3,4,5,6){$f.site=$k;foreach($j in 1..100){ok ([Tomorrow.Catalog]::All.ContainsKey($f.Find($j%2 -eq 0))) 'loot id'}}
$s=decode ([IO.File]::ReadAllText('Tomorrow/Build/Saves/hideout.v8.json'));ok ($s.Upgrade() -and $s.Valid() -and $s.version -eq 9 -and $s.inventory.items.Count -eq 6 -and $s.minute -eq 4445) 'original upgrade';reload
ok ($w.Use(7,8) -eq 'rested' -and $w.Drink() -eq 'opDrank' -and $w.Deploy($map,$targets[2],$false,$sky,$false) -eq 'opLanded') 'legacy recovery into first raid'
reload
fresh
$s.version=8
foreach($i in 0..1279){$h=[Tomorrow.Holding]::new();$h.product=if($i -eq 0){2349}else{2282};$h.x=$i%32;$h.y=[math]::Floor($i/32);$h.place=90;$h.marketQuote=$i+1;$s.inventory.items.Add($h)}
$h.product=1219;$h.place=100;$h.x=5;$h.y=5;$s.inventory.items.Add($h)
ok ($s.Upgrade() -and $s.Valid() -and $s.inventory.items[1280].place -eq -1 -and $s.inventory.items[1280].marketQuote -eq 1280) 'overflow';reload
fresh
ok ($w.Deploy($map,$map.Home,$false,$sky,$false) -eq 'opNoPath' -and $w.Deploy($map,-1,$false,$sky,$false) -eq 'opNoPath') 'home and invalid'
ok ($w.Deploy($map,$targets[2],$false,$sky,$true) -eq 'opPoor') 'no free support'
$null=$w.Buy(2002);ok (!$f.secured -and $w.Claim($false,0) -eq 'invalid') 'market bypass'
explore 2 1 Extract;ok (!$f.secured) 'not enough searches'
explore 2 2 Trade;claim
explore 2 2 Extract;ok ($f.jobs -eq 2 -and $w.Claim($true,0) -eq 'opClaimed' -and $w.Claim($true,0) -eq 'invalid') 'weekly'
explore 4 2 Trade;claim
$null=$w.Buy(3102);ok (!$f.secured) 'bought meal'
$null=$w.EngineSwitch();route 37 58 Power
$i=$w.Buy(3101);$h=$s.inventory.items[$i];$h.place=58;$h.x=$h.y=0
ok ($w.Put($i,$h) -and $w.Cook(0,0) -eq 'livingStarted') 'cook'
$w.Advance(11);ok ($w.EatMeal(0) -eq 'livingAte') 'stove meal';claim
ready;ok ($w.Deploy($map,$targets[3],$false,$sky,$false) -eq 'opTune') 'tune gate'
$null=$w.Use(1,945);explore 3 3 Trade;claim
ready;ok ($w.Deploy($map,$targets[6],$true,$sky,$false) -eq 'opDrill') 'drill gate'
$null=$w.Use(0,0);gear 636 0;explore 6 3 Extract;claim
ready;ok ($w.Deploy($map,$targets[2],$false,$sky,$false) -eq 'opLens') 'camera gate';gear 1219 3;explore 2 3 Trade;claim
explore 5 3 Trade;ok ($w.Claim($false,0) -eq 'invalid') 'requires choice';$branch=encode $s
claim 1;explore 3 3 Extract;ok ($f.meds -eq 1) 'clinic benefit';claim
$s=decode $branch;reload;claim 2;ok ($f.Limit -eq 9) 'archive benefit';explore 3 3 Trade;claim
ok ($f.chapter -eq 8 -and $f.Level -gt 1) 'ending'
while($s.Day -lt 8){$w.Advance(1440)};ok ($f.week -eq 1 -and !$f.paid -and !$f.jobs -and $f.Weekly -eq 3) 'weekly rollover'
ready;gear 3674 6;gear 256 10;$s.fitness=100
$money=$f.credits;ok ($w.Deploy($map,$targets[3],$false,$sky,$true) -eq 'opLanded' -and $f.credits -eq $money-60 -and $f.capacity -ge 34) 'support'
$f.patrol=$true;$f.health=65;$ammo=$f.ammo;$null=$w.Act('Fight',$map);ok (!$f.patrol -and $f.ammo -eq $ammo-1) 'fight';$old=$f.health;$null=$w.Act('Treat',$map);ok ($f.health -gt $old) 'heal';reload
while($f.active){if($f.patrol){$null=$w.Act('Slip',$map)}else{$null=$w.Act('Search',$map)}}
ok ($f.report -eq 9 -and !$f.bag.Count -and !$f.proof) 'loss';reload
$s.field.health=22;route 13 10 Water;$w.Advance(5);ok ($w.Clinic() -eq 'opHealed' -and $f.health -eq 100) 'clinic'
$f.location=$map.Count;ok (!$s.Valid()) 'invalid location'
fresh;ready;$null=$w.Deploy($map,$targets[2],$false,$sky,$false);$null=$w.Act('Search',$map);reload
[IO.File]::WriteAllText('UnityData/Temp/Edition/Active115.json',(encode $s))
"PASS: $checks checks, complete campaign, both endings, weekly, gear, migration, extraction and combat"

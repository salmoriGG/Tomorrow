$ErrorActionPreference='Stop'
$env:TEMP=(Resolve-Path UnityData/Temp).Path;$env:TMP=$env:TEMP
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
function check($value,$msg){if(!$value){throw $msg};$script:checks++}
$en=[IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt');$zh=[IO.File]::ReadAllText('Tomorrow/LanguagePacks/zh-CN/market.txt')
[Tomorrow.Catalog]::Load($en,$zh)
$state=[Tomorrow.State]::new();$w=[Tomorrow.World]::new($state)
$items=[Tomorrow.Catalog]::Sorted;$all=[Tomorrow.Catalog]::All
$csv=Import-Csv (Get-Item 001*/*2400.csv).FullName
check ($csv.Count -eq 2400 -and $items.Count -eq 365) 'count'
$report=Import-Csv 'Tomorrow/ArtSource/Edition.tsv' -Delimiter "`t"
check (($report.Where({$_.Selection -eq 'Core'})).Count -eq 336 -and ($report.Where({$_.Selection -eq 'Special'})).Count -eq 29) 'edition'
$kept=@{}
foreach($row in $report){$kept[$row.SKU]=$row.Model}
check ($kept.Count -eq 365) 'unique SKUs'
$previous=@{}
foreach($r in [IO.File]::ReadAllLines('Tomorrow/ArtSource/RetiredMarket/English.tsv')){$v=$r.Split("`t");$previous[[int]$v[0]]=$v[1]+'x'+$v[2]}
foreach($r in $csv){
 $source=[int]$r.'Source ID';$target=if($source -in 3001,3003,3004,3005,3101){10000+$source}else{$source};$p=$all[$target]
 if(!$kept.ContainsKey($r.'Source ID')){
  $legacy=[Tomorrow.Holding]::new();$legacy.product=$target;$legacy.place=90
  check (!$p -and $w.Buy($target) -eq -1 -and $legacy.Type.model -eq 'Chest' -and !$legacy.Type.Chest) "retired $target"
  check ($previous[$source] -eq "$($legacy.Width)x$($legacy.Height)") "retired footprint $target"
  $state.inventory.items.Add($legacy)
  check ($state.inventory.Valid($state.utilities)) "retired storage $target"
  $state.inventory.items.Clear()
  continue
 }
 check ($p.sku -ceq $r.'Source ID' -and $p.title -ceq $r.'Name (EN)' -and $p.local -ceq $r.'Name (ZH)' -and $p.brand.Length -gt 0) "source $source"
 check ($p.w -in 1..8 -and $p.h -in 1..8) "footprint $source"
 check ($p.Matches($p.local) -and $p.Matches($p.brand) -and $p.Matches($p.sku)) "search $source"
}
$at=[Tomorrow.Exchange]::Tick
$models=[hashtable]::new([StringComparer]::Ordinal);$max=0L;$unchanged=@()
foreach($p in $items){
 $k=$p.id;$models[$p.model]=1
 check ($kept[$p.sku] -ceq $p.model) "incorrect mesh $k"
 check ($p.description -and $p.localDescription -and $p.localGroup -and $p.localFamily) "translation $k"
 $c=$p.Quote($at);$max=[math]::Max($max,$c)
 check ($c -gt 0 -and $c -eq $p.Quote($at)) "price $k"
 $changes=0;foreach($j in 1..60){$v=$p.Quote($at-$j);if($v -ne $c){$changes++};if($v -lt $p.reference*.59 -or $v -gt $p.reference*1.41){throw "bounds $k"}}
 if($changes -lt 1){$unchanged+=$k}
 check ($w.Order($k,$at) -eq 0) "order $k"
 $h=$state.inventory.items[0]
 check ($h.Type -eq $p -and $h.marketQuote -eq $c -and $h.Rack -and $state.inventory.Valid($state.utilities)) "delivery $k"
 $state.inventory.items.Clear()
}
check (!$unchanged.Count) "unchanged: $unchanged"
check ($models.Count -eq 365) 'shared geometry'
foreach($k in 3001,3003,3101){check ($all[$k].sku.StartsWith('H') -and $all[($k+10000)].sku -eq $k.ToString()) "reserved $k"}
$opt=[Text.Json.JsonSerializerOptions]::new();$opt.IncludeFields=$true;$opt.IgnoreReadOnlyProperties=$true
foreach($v in 1..8){$s=[Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText("Tomorrow/Build/Saves/hideout.v$v.json"),[Tomorrow.State],$opt); check ($s.Upgrade() -and $s.Valid() -and $s.effects -gt 0) "upgrade v$v"}
$state.effects=0;$id=$w.Order(13001,$at);$h=$state.inventory.items[$id];$h.turn=1;$h.y=4;$h.marketQuote=0
check ($w.Put($id,$h)) 'move'
$restored=[Text.Json.JsonSerializer]::Deserialize([Text.Json.JsonSerializer]::Serialize($state,[Tomorrow.State],$opt),[Tomorrow.State],$opt)
check ($restored.Upgrade() -and $restored.Valid() -and $restored.effects -eq 0 -and $restored.inventory.items[0].marketQuote -eq $all[13001].Quote($at)) 'quote or mute lost'
$keys=@{};$total=0
foreach($i in 0..34){
 $sound=[Tomorrow.Foley]::Render($i);$bytes=[byte[]]::new(4*$sound.Length);[Buffer]::BlockCopy($sound,0,$bytes,0,$bytes.Length)
 $key=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
 check (!$keys.ContainsKey($key) -and $sound.Length -gt 1000 -and $sound.Length -lt 88200) "audio $i"
 $keys.Add($key,$i);$total+=$sound.Length
 $high=0.0;$energy=0.0
 foreach($sample in $sound){$high=[math]::Max([math]::Abs([double]$sample),$high); $energy+=$sample*$sample}
 check ($high -gt .1 -and $high -lt .6 -and $energy -gt .05 -and [math]::Abs($sound[-1]) -lt .005) "wave $i"
}
"PASS: $checks checks. $($items.Count) orders, $($models.Count) forms, peak quote $([Tomorrow.Exchange]::Price($max)) GP, $($keys.Count) distinct sounds, $total samples"

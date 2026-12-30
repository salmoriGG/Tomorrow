$ErrorActionPreference='Stop'
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
$c=[Tomorrow.Layout]::Cell
$x=[Tomorrow.Layout]::HalfX
$z=[Tomorrow.Layout]::HalfZ
$columns=[Tomorrow.Layout]::Columns
$rows=[Tomorrow.Layout]::Rows
function check($ok,$note){if(!$ok){throw $note};$script:n++}
function near($a,$b){[math]::Abs($a-$b) -lt 0.00001}
check (near (2*$x) ($columns*$c)) 'width'
check (near (2*$z) ($rows*$c)) 'depth'
$sites=[Tomorrow.Layout]::Initial()
for($i=0;$i -lt $sites.Length;$i++){$sites[$i]=[Tomorrow.Site]::new(-100,-100,0)}
foreach($id in 0..59){
    if([Tomorrow.Layout]::Wall($id)){continue}
    foreach($turn in 0..3){
        foreach($a in -1,0,1){foreach($b in -1,0,1){
            if($a -eq 0 -and $b -eq 0){continue}
            $mx=if($a -eq 0){-10.0}else{$a*$x}; $mz=$b*$z
            $p=[Tomorrow.Layout]::Snap($id,$mx,$mz,$turn)
            $w=[Tomorrow.Layout]::W($id,$p);$d=[Tomorrow.Layout]::D($id,$p)
            $cx=[Tomorrow.Layout]::X($id,$p);$cz=[Tomorrow.Layout]::Z($id,$p)
            $label="id=$id rotation=$turn side=$a,$b"
            check ([Tomorrow.Layout]::Fits($sites,$id,$p)) "invalid placement $label"
            if($a){check (near ($cx+$a*$w*$c/2) ($a*$x)) "side gap $label"}
            if($b){check (near ($cz+$b*$d*$c/2) ($b*$z)) "end gap $label"}
            $q=[Tomorrow.Layout]::Snap($id,$cx,$cz,$turn)
            check ([Tomorrow.State]::Same($p,$q)) "unstable snap $label"
            $outside=[Tomorrow.Site]::new(($p.x+$a),($p.z+$b),$turn)
            check (![Tomorrow.Layout]::Fits($sites,$id,$outside)) "overflow $label"
        }}
    }
}
foreach($a in -1,1){
    $p=[Tomorrow.Layout]::Snap(39,($x*$a),0,0)
    check ($p.x -eq $(if($a -eq -1){-1}else{$columns})) 'east/west sconce'
    $p=[Tomorrow.Layout]::Snap(39,-8,($z*$a),0)
    check ($p.z -eq $(if($a -eq -1){-1}else{$rows})) 'north/south sconce'
}
check (![Tomorrow.Layout]::Fits($sites,29,[Tomorrow.Layout]::Snap(29,0,(-$z),0))) 'entrance blocked'
$s=[Tomorrow.State]::new(); $w=[Tomorrow.World]::new($s)
foreach($a in -1,1){foreach($b in -1,1){
    $p=[Tomorrow.Layout]::Snap(37,($a*$x),($b*$z),1)
    check ($w.Move(37,$p)) 'move generator into corner'
    check ($s.Valid()) 'corner game state'
}}
"PASS: $script:n checks; room=$([Math]::Round(2*$x,2)) x $([Math]::Round(2*$z,2)) m; 52 floor sites, 4 rotations, 8 edge targets"

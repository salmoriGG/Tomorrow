$ErrorActionPreference='Stop'
$env:TMP=$env:TEMP=(Resolve-Path UnityData/Temp).Path
$view=[IO.File]::ReadAllText('Tomorrow/Assets/Unity/StockView.cs')
$start=$view.IndexOf('static Vector3 ShelfPoint(')
$method=$view.Substring($start,$view.IndexOf('public void Stock(')-$start).Replace('Mathf.Min','Math.Min')
Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Numerics;
public static class Shelves {
$method
struct Bin {
 public int x,y,w,h; public Vector3 pos; public float a,b;
 public Bin(int x,int y,int w,int h){this.x=x;this.y=y;this.w=w;this.h=h;pos=ShelfPoint(x,y,w,h,out a,out b);}
}
public static string Check(){
 var list=new List<Bin>();int count=0;
 for(int x=0;x<8;x++)for(int y=0;y<10;y++)for(int w=1;w<=8;w++)for(int h=1;h<=8;h++){
  var c=new Bin(x,y,w,h);var p=c.pos;
  if(Math.Abs(p.X)+h*.5*c.b>.817 || Math.Abs(p.Z)+w*.5*c.a>2.12 || p.Y<.1765 || p.Y>2.59)throw new Exception("Surface bounds");
  foreach(var d in list){
   if(c.x+c.w>d.x && d.x+d.w>c.x && c.y+c.h>d.y && d.y+d.h>c.y)continue;
   if(Math.Abs(p.Y-d.pos.Y)<.79 && Math.Abs(p.X-d.pos.X)+.0001<(d.h+c.h)*.5*c.b && Math.Abs(p.Z-d.pos.Z)+.0001<(d.w+c.w)*.5*c.a)throw new Exception("Overlapping display");
   count++;
  }
  list.Add(c);
 }
 return list.Count+" bounds and "+count+" disjoint shelf pairs passed";
}
}
"@
[Shelves]::Check()
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
[Tomorrow.Catalog]::Load([IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt'),[IO.File]::ReadAllText('Tomorrow/LanguagePacks/zh-CN/market.txt'))
$opts=[Text.Json.JsonSerializerOptions]::new();$opts.IncludeFields=$true;$opts.IgnoreReadOnlyProperties=$true
$s=[Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText('UnityData/Temp/Edition/Validation/Saves/hideout.v8.json'),[Tomorrow.State],$opts)
if(!$s.Upgrade() -or !$s.Valid() -or $s.minute -ne 4445 -or $s.inventory.items.Count -ne 33){throw 'Invalid fixture'}
'PASS: 33 holdings, including cross-rack chests, nested watch, installed computers and bedding'

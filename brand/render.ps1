$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
Add-Type -AssemblyName PresentationCore
$green='#24594D'
$paper='#FAF9F6'
$parts=@(
 @($green,'M 46 2 A 44 44 0 1 1 45.99 2 Z M 71 80 L 80 71 L 96 87 Q 102 93 96 97 Q 92 101 87 96 Z'),
 @($paper,'M 13 28 H 36 V 30 Q 29 30 31 35 L 40 59 L 47 40 L 45 35 Q 43 30 39 30 V 28 H 60 V 30 Q 53 30 55 35 L 63 59 L 71 36 Q 73 30 65 30 V 28 H 81 V 30 Q 77 30 74 37 L 61 71 H 58 L 49 45 L 38 71 H 35 L 21 36 Q 19 30 13 30 Z')
)
$small=@($paper,'M 12 27 H 23 L 34 56 L 43 30 H 51 L 60 56 L 70 27 H 81 L 65 70 H 55 L 47 47 L 38 70 H 28 Z')
$svg='<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100">'
foreach($p in $parts){$svg+='<path fill="'+$p[0]+'" fill-rule="nonzero" d="'+$p[1]+'"/>'}
($svg+'</svg>') | Set-Content brand/wordlens.svg
function Draw-Mark($ctx,$x,$y,$size){
 $ctx.PushTransform([Windows.Media.TranslateTransform]::new($x,$y))
 $ctx.PushTransform([Windows.Media.ScaleTransform]::new(($size/100),($size/100)))
 foreach($p in $parts){
  if($size -le 24 -and $p[0] -eq $paper){$p=$small}
  $ctx.DrawGeometry([Windows.Media.Brush]$p[0],$null,[Windows.Media.Geometry]::Parse('F1 '+$p[1]))
 }
 $ctx.Pop();$ctx.Pop()
}
function Render-Png($v,$w,$h){
 $r=[Windows.Media.Imaging.RenderTargetBitmap]::new($w,$h,96,96,[Windows.Media.PixelFormats]::Pbgra32)
 $r.Render($v)
 $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
 $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($r))
 $m=[IO.MemoryStream]::new();$enc.Save($m)
 return ,$m.ToArray()
}
$sizes=16,20,24,32,40,48,64,128,256
$data=@{}
foreach($n in ($sizes+512)){
 $v=[Windows.Media.DrawingVisual]::new();$c=$v.RenderOpen()
 Draw-Mark $c 0 0 $n
 $c.Close()
 $data[$n]=Render-Png $v $n $n
}
[IO.File]::WriteAllBytes("$pwd/brand/wordlens.png",$data[512])
$b=[IO.BinaryWriter]::new([IO.File]::Create("$pwd/brand/wordlens.ico"))
try{
 $b.Write([int16]0);$b.Write([int16]1);$b.Write([int16]$sizes.Count)
 $offset=6+16*$sizes.Count
 foreach($n in $sizes){
  $b.Write([byte]($n%256));$b.Write([byte]($n%256));$b.Write([int16]0)
  $b.Write([int16]1);$b.Write([int16]32);$b.Write([int]$data[$n].Length);$b.Write([int]$offset)
  $offset+=$data[$n].Length
 }
 foreach($n in $sizes){$b.Write([byte[]]$data[$n])}
}finally{$b.Dispose()}
$fonts=[Windows.Media.Fonts]::GetFontFamilies([uri]"$pwd/ui/fonts/")
function Draw-Label($label,$face,$size,$y,$color){
 $font=$fonts | Where-Object Source -eq "./#$face"
 $typeface=[Windows.Media.Typeface]::new($font,[Windows.FontStyles]::Normal,[Windows.FontWeights]::Normal,[Windows.FontStretches]::Normal)
 $text=[Windows.Media.FormattedText]::new($label,[cultureinfo]'en-US',[Windows.FlowDirection]::LeftToRight,$typeface,$size,[Windows.Media.Brush]$color,1.0)
 $c.DrawText($text,[Windows.Point]::new((720-$text.Width/2),$y))
}
$v=[Windows.Media.DrawingVisual]::new();$c=$v.RenderOpen()
$c.DrawRectangle([Windows.Media.Brush]$paper,$null,[Windows.Rect]::new(0,0,1440,380))
Draw-Mark $c 662 44 116
Draw-Label 'WordLens' 'EB Garamond' 112 148 $green
Draw-Label 'Learn English while reading AI replies.' 'Inter' 29 292 '#46675E'
$c.Close()
[IO.File]::WriteAllBytes("$pwd/brand/banner.png",(Render-Png $v 1440 380))

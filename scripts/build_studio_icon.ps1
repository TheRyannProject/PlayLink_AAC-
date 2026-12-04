$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, PresentationFramework, WindowsBase
$assets = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../desktop/PlayLink.Studio/Assets'))
$output = Join-Path $assets 'Brand'
New-Item -ItemType Directory -Force $output | Out-Null
function Brush($hex) { return [Windows.Media.BrushConverter]::new().ConvertFromString($hex) }
$visual = [Windows.Media.DrawingVisual]::new()
$dc = $visual.RenderOpen()
# Original front-facing PlayLink screen illustration. No perspective or tiny text.
$dc.DrawRoundedRectangle((Brush '#F59A38'),$null,[Windows.Rect]::new(224,66,12,42),5,5)
$dc.DrawRoundedRectangle((Brush '#164B8C'),$null,[Windows.Rect]::new(24,8,204,240),28,28)
$dc.DrawRoundedRectangle((Brush '#15324F'),$null,[Windows.Rect]::new(35,20,182,216),20,20)
$positions = @(@(43,28),@(132,28),@(43,130),@(132,130))
$files = @('32.png','10.png','20.png','8.png')
for ($i=0; $i -lt 4; $i++) {
    $x=$positions[$i][0]; $y=$positions[$i][1]
    $dc.DrawRoundedRectangle([Windows.Media.Brushes]::White,$null,[Windows.Rect]::new($x,$y,77,94),10,10)
    $bitmap=[Windows.Media.Imaging.BitmapImage]::new([Uri](Join-Path $assets ('Symbols/'+$files[$i])))
    $dc.DrawImage($bitmap,[Windows.Rect]::new($x+4,$y+12,69,69))
}
$dc.Close()
$images=@()
foreach($size in @(16,24,32,48,64,128,256)) {
    $scaled=[Windows.Media.DrawingVisual]::new(); $context=$scaled.RenderOpen()
    $context.PushTransform([Windows.Media.ScaleTransform]::new($size/256.0,$size/256.0))
    $context.DrawDrawing($visual.Drawing); $context.Pop(); $context.Close()
    $render=[Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $render.Render($scaled)
    $encoder=[Windows.Media.Imaging.PngBitmapEncoder]::new(); $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($render))
    $memory=[IO.MemoryStream]::new(); $encoder.Save($memory); $bytes=$memory.ToArray(); $memory.Dispose()
    $images += [pscustomobject]@{Size=$size;Bytes=$bytes}
    if($size -eq 256) { [IO.File]::WriteAllBytes((Join-Path $output 'PlayLink-screen.png'),$bytes) }
}
$stream=[IO.File]::Create((Join-Path $output 'PlayLink-screen.ico')); $writer=[IO.BinaryWriter]::new($stream)
try {
    $writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$images.Count)
    $offset=6+16*$images.Count
    foreach($item in $images) {
        $dimension=if($item.Size -eq 256){0}else{$item.Size}
        $writer.Write([byte]$dimension); $writer.Write([byte]$dimension); $writer.Write([byte]0); $writer.Write([byte]0)
        $writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]$item.Bytes.Length); $writer.Write([uint32]$offset)
        $offset += $item.Bytes.Length
    }
    foreach($item in $images) { $writer.Write([byte[]]$item.Bytes) }
} finally { $writer.Dispose(); $stream.Dispose() }
Write-Output 'Generated PlayLink front-screen PNG and seven-resolution Windows icon.'

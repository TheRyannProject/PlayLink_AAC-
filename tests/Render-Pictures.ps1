param([string]$OutputPath = "$PSScriptRoot/../desktop/preview-pictures.png")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
. "$PSScriptRoot/../desktop/Pictures.ps1"
$grid = New-Object Windows.Controls.Primitives.UniformGrid
$grid.Rows = 4
$grid.Columns = 7
$grid.Width = 840
$grid.Height = 480
$grid.Background = '#F4F3EF'
for ($i=0; $i -lt 28; $i++) {
    $tile = New-Object Windows.Controls.Border
    $tile.Background = '#FFFCF6'; $tile.Margin = '4'; $tile.CornerRadius = '12'
    $panel = New-Object Windows.Controls.StackPanel
    $panel.VerticalAlignment = 'Center'
    $panel.Children.Add((New-Picture $i)) | Out-Null
    $caption = New-Object Windows.Controls.TextBlock
    $caption.Text = $script:pictureNames[$i]; $caption.TextAlignment = 'Center'; $caption.FontSize = 13
    $caption.Margin = '0,6,0,0'; $caption.Foreground = '#183D43'
    $panel.Children.Add($caption) | Out-Null; $tile.Child = $panel; $grid.Children.Add($tile) | Out-Null
}
$grid.Measure((New-Object Windows.Size 840,480))
$grid.Arrange((New-Object Windows.Rect 0,0,840,480))
$grid.UpdateLayout()
$bitmap = New-Object Windows.Media.Imaging.RenderTargetBitmap 840,480,96,96,([Windows.Media.PixelFormats]::Pbgra32)
$bitmap.Render($grid)
$encoder = New-Object Windows.Media.Imaging.PngBitmapEncoder
$encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
$stream = [IO.File]::Create([IO.Path]::GetFullPath($OutputPath))
try { $encoder.Save($stream) } finally { $stream.Dispose() }
Write-Output $OutputPath


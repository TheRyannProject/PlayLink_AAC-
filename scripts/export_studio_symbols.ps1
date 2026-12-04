param([string]$OutputPath = "$PSScriptRoot/../desktop/PlayLink.Studio/Assets/Symbols")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
. "$PSScriptRoot/../desktop/Pictures.ps1"
New-Item -ItemType Directory -Force -Path $OutputPath | Out-Null
$notices = @()
foreach ($i in 0..42) {
    $picture = if ($i -lt 32) { New-Picture $i } else { New-PersonPicture ($i - 32) }
    $view = New-Object Windows.Controls.Viewbox
    $view.Child = $picture; $view.Width = 256; $view.Height = 256
    $view.Measure((New-Object Windows.Size 256,256))
    $view.Arrange((New-Object Windows.Rect 0,0,256,256))
    $view.UpdateLayout()
    $bitmap = New-Object Windows.Media.Imaging.RenderTargetBitmap 256,256,96,96,([Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($view)
    $encoder = New-Object Windows.Media.Imaging.PngBitmapEncoder
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $file = Join-Path $OutputPath "$i.png"
    $stream = [IO.File]::Create([IO.Path]::GetFullPath($file))
    try { $encoder.Save($stream) } finally { $stream.Dispose() }
    $label = if ($i -lt 32) { $script:pictureNames[$i] } else { @('Mom','Dad','Grandma','Friend A','Grandpa','Younger child','GaGa','PaPa','Nenaw','Friend B','Friend C')[$i - 32] }
    $category = if ($i -lt 32) { 'Current communication pictures' } else { 'Current illustrated portraits' }
    $notices += @{ file="$i.png"; label=$label; category=$category; source='desktop/Pictures.ps1'; author='The Ryann Project contributors'; license='GPL-3.0'; attribution='Original PlayLink trial illustration; not a validated AAC symbol. Illustrated portraits are not photographs.'; sha256=(Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash }
}
$notices | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $OutputPath 'asset-notices.json') -Encoding UTF8
Write-Output 'Preserved all 43 current illustrations: 32 communication pictures and 11 illustrated portraits. No personal photographs.'

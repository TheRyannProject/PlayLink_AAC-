param(
    [Parameter(Mandatory=$true)][string]$FirmwareFolder,
    [string]$DotNet='dotnet',
    [string]$Python='python',
    [string]$OutputFolder="$PSScriptRoot/../dist/PlayLink-Studio-Personalize"
)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath("$PSScriptRoot/..")
$output=[IO.Path]::GetFullPath($OutputFolder)
$assets=Join-Path $repo 'desktop/PlayLink.Studio/Assets/Firmware'
$manifest=Get-Content "$assets/manifest.json" -Raw | ConvertFrom-Json
foreach($item in $manifest.files) {
    $target=Join-Path $assets $item.file
    if($item.kind -eq 'new-settings') {
        $bytes=New-Object byte[] $item.size
        for($i=0;$i -lt $bytes.Length;$i++){$bytes[$i]=255}
        [IO.File]::WriteAllBytes($target,$bytes)
    } else { Copy-Item -LiteralPath (Join-Path $FirmwareFolder $item.file) -Destination $target -Force }
    if((Get-FileHash -LiteralPath $target).Hash -ne $item.sha256){throw "Firmware release does not match the pinned manifest: $($item.file)"}
}
& $Python "$repo/desktop/PlayLink.Flasher/worker.py" check-bundle --bundle $assets
if($LASTEXITCODE){throw 'Firmware bundle check failed'}
& $DotNet restore "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --runtime win-x64 --configfile "$repo/desktop/NuGet.Config" -m:1 /p:SelfContained=true /p:RuntimeFrameworkVersion=10.0.15
if($LASTEXITCODE){throw 'Runtime restore failed'}
& $DotNet publish "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --no-restore -c Release -r win-x64 --self-contained true -o $output -m:1 /p:RuntimeFrameworkVersion=10.0.15 /p:UseSharedCompilation=false
if($LASTEXITCODE){throw 'Studio publish failed'}
$helperStage=Join-Path $repo ('.local/flasher-packages/'+[Guid]::NewGuid().ToString('N'))
& $Python -m PyInstaller --noconfirm --onedir --console --name PlayLink.Flasher --collect-all esptool --distpath $helperStage --workpath "$repo/.local/flasher-build" --specpath "$repo/.local/flasher-build" "$repo/desktop/PlayLink.Flasher/worker.py"
if($LASTEXITCODE){throw 'Flasher packaging failed'}
New-Item -ItemType Directory -Force -Path "$output/Tools" | Out-Null
Copy-Item -LiteralPath "$helperStage/PlayLink.Flasher" -Destination "$output/Tools" -Recurse -Force
& $Python "$repo/scripts/package_studio_notices.py" $output
if($LASTEXITCODE){throw 'Notice/source packaging failed'}
& "$output/Tools/PlayLink.Flasher/PlayLink.Flasher.exe" check-bundle --bundle "$output/Assets/Firmware"
if($LASTEXITCODE){throw 'Packaged flasher check failed'}
Write-Output "Portable app is ready in $output. Keep the complete folder together."

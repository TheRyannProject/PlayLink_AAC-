param(
    [Parameter(Mandatory=$true)][string]$FirmwareFolder,
    [string]$AmoledFirmwareFolder,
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
if($AmoledFirmwareFolder) {
    $amoled=Join-Path $repo 'desktop/PlayLink.Studio/Assets/Firmware-Amoled'
    $amoledManifest=Get-Content "$amoled/manifest.json" -Raw | ConvertFrom-Json
    foreach($item in $amoledManifest.files) {
        $target=Join-Path $amoled $item.file
        Copy-Item -LiteralPath (Join-Path $AmoledFirmwareFolder $item.file) -Destination $target -Force
        if((Get-FileHash -LiteralPath $target).Hash -ne $item.sha256){throw "AMOLED firmware does not match pinned manifest"}
    }
    & $Python "$repo/desktop/PlayLink.Flasher/worker.py" check-bundle --bundle $amoled
    if($LASTEXITCODE){throw 'AMOLED bundle check failed'}
}
if(Test-Path "$repo/desktop/PlayLink.Studio/Assets/Firmware-Amoled/manifest.json") {
    & $Python "$repo/desktop/PlayLink.Flasher/worker.py" check-bundle --bundle "$repo/desktop/PlayLink.Studio/Assets/Firmware-Amoled"
    if($LASTEXITCODE){throw 'Supply the matching -AmoledFirmwareFolder before packaging both models'}
}
& $DotNet restore "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --runtime win-x64 --configfile "$repo/desktop/NuGet.Config" -m:1 /p:SelfContained=true /p:RuntimeFrameworkVersion=10.0.15
if($LASTEXITCODE){throw 'Runtime restore failed'}
& $DotNet publish "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --no-restore -c Release -r win-x64 --self-contained true -o $output -m:1 /p:RuntimeFrameworkVersion=10.0.15 /p:UseSharedCompilation=false
if($LASTEXITCODE){throw 'Studio publish failed'}
# Incremental publishes can leave the platform-neutral System.Speech stub in
# the output. Ship the Windows runtime asset selected by NuGet, and verify it.
$resolved=Get-Content "$repo/desktop/PlayLink.Studio/obj/project.assets.json" -Raw | ConvertFrom-Json
$speechLibrary=$resolved.libraries.PSObject.Properties | Where-Object Name -Like 'System.Speech/*' | Select-Object -First 1
$runtimeTarget=$resolved.targets.PSObject.Properties | Where-Object Name -Like '*/win-x64' | Select-Object -First 1
$speechRuntime=$runtimeTarget.Value.PSObject.Properties[$speechLibrary.Name].Value.runtime.PSObject.Properties.Name | Where-Object { $_ -like 'runtimes/win/*/System.Speech.dll' } | Select-Object -First 1
if(!$speechRuntime){throw 'Windows speech runtime was not resolved'}
$speechSource=$null
foreach($folder in $resolved.packageFolders.PSObject.Properties.Name) {
    $candidate=Join-Path (Join-Path $folder $speechLibrary.Value.path) $speechRuntime
    if(Test-Path -LiteralPath $candidate){$speechSource=$candidate;break}
}
if(!$speechSource){throw 'Windows speech runtime is missing'}
Copy-Item -LiteralPath $speechSource -Destination "$output/System.Speech.dll" -Force
if((Get-FileHash -LiteralPath "$output/System.Speech.dll").Hash -ne (Get-FileHash -LiteralPath $speechSource).Hash){throw 'Windows speech runtime copy failed'}
$helperStage=Join-Path $repo ('.local/flasher-packages/'+[Guid]::NewGuid().ToString('N'))
& $Python -m PyInstaller --noconfirm --onedir --console --name PlayLink.Flasher --collect-all esptool --distpath $helperStage --workpath "$repo/.local/flasher-build" --specpath "$repo/.local/flasher-build" "$repo/desktop/PlayLink.Flasher/worker.py"
if($LASTEXITCODE){throw 'Flasher packaging failed'}
New-Item -ItemType Directory -Force -Path "$output/Tools" | Out-Null
Copy-Item -LiteralPath "$helperStage/PlayLink.Flasher" -Destination "$output/Tools" -Recurse -Force
& $Python "$repo/scripts/package_studio_notices.py" $output
if($LASTEXITCODE){throw 'Notice/source packaging failed'}
& "$output/Tools/PlayLink.Flasher/PlayLink.Flasher.exe" check-bundle --bundle "$output/Assets/Firmware"
if($LASTEXITCODE){throw 'Packaged flasher check failed'}
& "$output/Tools/PlayLink.Flasher/PlayLink.Flasher.exe" check-bundle --bundle "$output/Assets/Firmware-Amoled"
if($LASTEXITCODE){throw 'Packaged AMOLED flasher check failed'}
Write-Output "Portable app is ready in $output. Keep the complete folder together."

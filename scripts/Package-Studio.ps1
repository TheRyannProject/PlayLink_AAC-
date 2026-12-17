param(
    [string]$FirmwareFolder,
    [string]$AmoledFirmwareFolder,
    [hashtable]$AdditionalFirmwareFolders=@{},
    [string]$DotNet='dotnet',
    [string]$Python='python',
    [string]$OutputFolder="$PSScriptRoot/../dist/PlayLink-Studio-Personalize"
)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath("$PSScriptRoot/..")
$output=[IO.Path]::GetFullPath($OutputFolder)
$assets=Join-Path $repo 'desktop/PlayLink.Studio/Assets'
$catalog=Get-Content "$assets/firmware-catalog.json" -Raw | ConvertFrom-Json
$builds=@{}
if($FirmwareFolder){$builds['waveshare-esp32-s3-touch-lcd-1.83']=$FirmwareFolder}
if($AmoledFirmwareFolder){$builds['waveshare-esp32-s3-touch-amoled-2.06']=$AmoledFirmwareFolder}
foreach($key in $AdditionalFirmwareFolders.Keys){$builds[$key]=$AdditionalFirmwareFolders[$key]}
foreach($device in $catalog.devices) {
    $bundle=Join-Path $assets $device.directory
    if($builds.ContainsKey($device.boardId)) {
        $source=$builds[$device.boardId]
        $manifest=Get-Content (Join-Path $bundle 'manifest.json') -Raw | ConvertFrom-Json
        foreach($item in $manifest.files) {
            $target=Join-Path $bundle $item.file
            if($item.kind -eq 'new-settings') {
                $bytes=New-Object byte[] $item.size
                for($i=0;$i -lt $bytes.Length;$i++){$bytes[$i]=255}
                [IO.File]::WriteAllBytes($target,$bytes)
            } else { Copy-Item -LiteralPath (Join-Path $source $item.file) -Destination $target -Force }
            if((Get-FileHash -LiteralPath $target).Hash -ne $item.sha256){throw "Firmware for $($device.boardId) does not match its pinned manifest: $($item.file)"}
        }
    }
    & $Python "$repo/desktop/PlayLink.Flasher/worker.py" check-bundle --bundle $bundle
    if($LASTEXITCODE){throw "Firmware bundle check failed for $($device.boardId). Supply a matching build folder or pinned bundle."}
}
& $DotNet restore "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --runtime win-x64 --configfile "$repo/desktop/NuGet.Config" -m:1 /p:SelfContained=true /p:RuntimeFrameworkVersion=10.0.15
if($LASTEXITCODE){throw 'Runtime restore failed'}
& $DotNet publish "$repo/desktop/PlayLink.Studio/PlayLink.Studio.csproj" --no-restore -c Release -r win-x64 --self-contained true -o $output -m:1 /p:RuntimeFrameworkVersion=10.0.15 /p:UseSharedCompilation=false /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:DebugType=None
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
foreach($device in $catalog.devices) {
    & "$output/Tools/PlayLink.Flasher/PlayLink.Flasher.exe" check-bundle --bundle (Join-Path $output "Assets/$($device.directory)")
    if($LASTEXITCODE){throw "Packaged flasher check failed for $($device.boardId)"}
}
Write-Output "Portable app is ready in $output. Keep the complete folder together."

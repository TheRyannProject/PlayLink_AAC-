$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$python=Join-Path $workspace 'tools/idf-tools/python_env/idf5.5_py3.12_env/Scripts/python.exe'
$core=Join-Path $workspace 'firmware/components/playlink_core'
$json=Join-Path $workspace 'tools/esp-idf-5.5.5/components/json/cJSON'
$build=Join-Path $PSScriptRoot 'build'
New-Item -ItemType Directory -Force $build | Out-Null
$env:ZIG_GLOBAL_CACHE_DIR=Join-Path $build 'cache'
& $python -m ziglang cc -std=c11 -Wall -Wextra -Werror -O1 "-I$core/include" "-I$json" "$PSScriptRoot/test_core.c" "$core/wav.c" "$core/phrases.c" "$core/interaction.c" "$core/display.c" "$core/board_package.c" "$json/cJSON.c" -o "$build/test_core.exe"
if($LASTEXITCODE) { throw 'Host compilation failed' }
& "$build/test_core.exe"
if($LASTEXITCODE) { throw 'Core tests failed' }
$recordings=@(Get-ChildItem "$workspace/firmware/assets/demo_audio/*.wav" | ForEach-Object { $_.FullName })
if($recordings.Count) {
    & "$build/test_core.exe" @recordings
    if($LASTEXITCODE) { throw 'Generated recording validation failed' }
}

& $python -m ziglang cc -std=c11 -Wall -Wextra -Werror -O1 "-I$PSScriptRoot/settings_stubs" "-I$workspace/firmware/main" "-I$core/include" "$PSScriptRoot/test_settings.c" "$workspace/firmware/main/settings.c" -o "$build/test_settings.exe"
if($LASTEXITCODE) { throw 'Settings host compilation failed' }
& "$build/test_settings.exe"
if($LASTEXITCODE) { throw 'Settings tests failed' }

& $python -m ziglang cc -std=c11 -Wall -Wextra -Werror -O2 "-I$core/include" "$PSScriptRoot/test_speech.c" "$core/speech.c" -lm -o "$build/test_speech.exe"
if($LASTEXITCODE) { throw 'Speech test compilation failed' }
& "$build/test_speech.exe"
if($LASTEXITCODE) { throw 'Speech tests failed' }

& $python -m ziglang cc -std=c11 -Wall -Wextra -Werror -O2 "-I$core/include" "$PSScriptRoot/test_speech.c" "$core/speech.c" -o "$build/test_speech.exe"
if($LASTEXITCODE) { throw 'Speech test compilation failed' }
& "$build/test_speech.exe"
if($LASTEXITCODE) { throw 'Speech tests failed' }

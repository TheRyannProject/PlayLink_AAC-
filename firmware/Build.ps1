param([ValidateSet('build','reconfigure','flash','app-flash','monitor')][string]$Action='build', [string]$Port, [ValidateSet("lcd","amoled")][string]$Board="lcd")
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
# A short alias avoids MAX_PATH failures in the ESP toolchain. Never replace another mapping.
$mapping=& subst
if (Test-Path P:\) {
    if (-not ($mapping -match [regex]::Escape($workspace))) { throw 'P: is in use. Build from a short checkout using an ESP-IDF 5.5.5 terminal.' }
} else { & subst P: $workspace; if($LASTEXITCODE) { throw 'Could not map workspace to P:' } }
$env:IDF_PATH='P:\tools\esp-idf-5.5.5'
$env:IDF_TOOLS_PATH='P:\tools\idf-tools'
$env:IDF_PYTHON_ENV_PATH='P:\tools\idf-tools\python_env\idf5.5_py3.12_env'
$python=Join-Path $env:IDF_PYTHON_ENV_PATH 'Scripts\python.exe'
$env:PATH=(Split-Path $python)+';'+$env:PATH
$env:PYTHONIOENCODING='utf-8'
$export=& $python "$env:IDF_PATH\tools\idf_tools.py" export --format key-value
if($LASTEXITCODE) { throw 'ESP-IDF tool export failed' }
foreach($line in $export) {
    if($line -match '^([^=]+)=(.*)$') {
        $key=$matches[1]; $value=$matches[2].Replace('%PATH%',$env:PATH).Replace('$PATH',$env:PATH)
        [Environment]::SetEnvironmentVariable($key,$value,'Process')
    }
}
if($Board -eq "amoled") {
    & $python "$PSScriptRoot/Prepare-Amoled.py"
    if($LASTEXITCODE) { throw "AMOLED staging failed" }
    Push-Location P:\firmware\amoled-project
} else { Push-Location P:\firmware }
try {
    $argsList=@('-B','build')
    if($Action -in @('flash','app-flash','monitor')) { if(!$Port) { throw 'Specify -Port COMx after identifying and backing up the board.' }; $argsList+=@('-p',$Port) }
    $argsList+=$Action
    & $python "$env:IDF_PATH\tools\idf.py" @argsList
    if($LASTEXITCODE) { throw "idf.py $Action failed ($LASTEXITCODE)" }
} finally { Pop-Location }

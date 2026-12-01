param([ValidateSet('build','reconfigure','flash','app-flash','monitor')][string]$Action='build',[string]$Port)
$ErrorActionPreference='Stop'
if(!$env:IDF_PATH -or !(Test-Path "$env:IDF_PATH/tools/idf.py")) { throw 'Open an activated ESP-IDF 5.5.5 terminal first.' }
$argsList=@()
if($Action -in @('flash','app-flash','monitor')) {
    if(!$Port){throw 'Specify -Port COMx for your identified board.'}
    $argsList+=@('-p',$Port)
}
$argsList+=$Action
Push-Location $PSScriptRoot
try { & python "$env:IDF_PATH/tools/idf.py" @argsList; if($LASTEXITCODE){throw "idf.py failed: $LASTEXITCODE"} }
finally { Pop-Location }

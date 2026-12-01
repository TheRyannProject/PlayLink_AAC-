param([switch]$GenerateSpeech)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase,System.Speech
$workspace=Split-Path $PSScriptRoot -Parent
. "$workspace/desktop/Pictures.ps1"
. "$workspace/desktop/Navigation.ps1"
. "$workspace/desktop/Voice.ps1"
$tokens=$null; $parseErrors=$null
$ast=[Management.Automation.Language.Parser]::ParseFile("$workspace/desktop/PlayLink.ps1",[ref]$tokens,[ref]$parseErrors)
$draft=$ast.Find({param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Get-Draft'},$true)
. ([scriptblock]::Create($draft.Extent.Text))
$script:phrases=Get-Draft
$script:people=@('Mom','Dad','Grandma','Alex','Grandpa','Beau','GaGa','PaPa','Nenaw','Sam','Charlie')
$savedPath="$workspace/.local/touchscreen-phrases.json"
if(Test-Path $savedPath) {
    $saved=Get-Content $savedPath -Raw | ConvertFrom-Json
    if($saved.version -ne 6 -or $saved.phrases.Count -ne 32 -or $saved.people.Count -ne 11) { throw 'Update the desktop saved data to version 6 before exporting.' }
    $script:phrases=@($saved.phrases); $script:people=@($saved.people)
}
$pictures="$PSScriptRoot/assets/desktop-pictures"
$audio="$PSScriptRoot/assets/demo_audio"
New-Item -ItemType Directory -Force $pictures,$audio | Out-Null
function Export-Picture($visual,[string]$name) {
    $visual.Measure([Windows.Size]::new(64,64)); $visual.Arrange([Windows.Rect]::new(0,0,64,64)); $visual.UpdateLayout()
    $bitmap=[Windows.Media.Imaging.RenderTargetBitmap]::new(64,64,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder=[Windows.Media.Imaging.PngBitmapEncoder]::new(); $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $stream=[IO.File]::Create("$pictures/$name.png")
    try { $encoder.Save($stream) } finally { $stream.Dispose() }
}
for($i=0;$i -lt 32;$i++) { Export-Picture (New-Picture $i) "picture_$i" }
for($i=0;$i -lt 11;$i++) { Export-Picture (New-PersonPicture $i) "person_$i" }
$speech=[ordered]@{}
for($i=0;$i -lt 32;$i++) {
    $file=switch($i) { 0 {'yes.wav'} 1 {'no.wav'} 2 {'hello.wav'} 18 {'want_to_play.wav'} 30 {'my_name_is_ryann.wav'} default { 'phrase_{0:d2}.wav' -f $i } }
    $speech[$file]=$script:phrases[$i]
}
for($i=0;$i -lt 11;$i++) { $speech["person_$i.wav"]=$script:people[$i] }
$speech['feelings.wav']='Feelings'
$files=@($speech.Keys)[0..31]
$nodes=@('home','people','family','friends','needs','play','talk','feelings')+@(0..10 | ForEach-Object {"person:$_"})
$items=@()
foreach($node in $nodes) {
    $screen=Get-Screen $node; $i=0
    foreach($item in $screen.items) {
        $category=$node.Replace(':','_'); $target=''; $silent=$false; $file=''; $icon="picture_$($item.picture)"
        if($item.kind -eq 'menu') {
            $target=$item.target.Replace(':','_'); $silent=($node -eq 'home' -or $item.silent)
            if($item.ContainsKey('person')) { $icon="person_$($item.person)"; $file="person_$($item.person).wav" }
            elseif(!$silent) { $file='feelings.wav' }
        } else { $file=$files[$item.id] }
        $items+= [ordered]@{id="$category-$i";label=$item.label;file=$file;icon=$icon;color=$(if($item.kind -eq 'menu'){'#E3EFEB'}else{'#FFFCF6'});category=$category;page=[int][math]::Floor($i/4);position=$i%4;enabled=$true;target=$target;silent=[bool]$silent}
        $i++
    }
}
$utf8=[Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText("$PSScriptRoot/assets/sample_config/phrases.json",(@{version=2;phrases=$items} | ConvertTo-Json -Depth 6),$utf8)
$voice=@{name='Microsoft David Desktop';pitch=15}
if(Test-Path "$workspace/.local/voice-settings.json") { $voice=Get-Content "$workspace/.local/voice-settings.json" -Raw | ConvertFrom-Json }
[IO.File]::WriteAllText("$PSScriptRoot/assets/demo-speech-manifest.json",(@{source='Generated Windows desktop demo speech, not personal recordings';voice=$voice.name;pitch=$voice.pitch;files=$speech} | ConvertTo-Json -Depth 4),$utf8)
if($GenerateSpeech) {
    $synth=[System.Speech.Synthesis.SpeechSynthesizer]::new()
    try {
        $synth.SelectVoice($voice.name)
        $format=[System.Speech.AudioFormat.SpeechAudioFormatInfo]::new(16000,[System.Speech.AudioFormat.AudioBitsPerSample]::Sixteen,[System.Speech.AudioFormat.AudioChannel]::Mono)
        foreach($entry in $speech.GetEnumerator()) {
            $synth.SetOutputToWaveFile("$audio/$($entry.Key)",$format)
            $synth.SpeakSsml((New-VoiceMarkup $entry.Value $voice.pitch $synth.Voice.Culture.Name))
            $synth.SetOutputToNull()
        }
    } finally { $synth.Dispose() }
}
Write-Output "Exported 43 original pictures, $($items.Count) navigation entries, and $($speech.Count) speech mappings."

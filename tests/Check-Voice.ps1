param([switch]$InstalledVoices)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../desktop/Voice.ps1"
[xml]$markup = New-VoiceMarkup 'Hello & <play> "now"' -10
if ($markup.speak.prosody.InnerText -cne 'Hello & <play> "now"' -or $markup.speak.prosody.pitch -ne '-10%') { throw 'SSML escaping failed.' }
$testPath = Join-Path ([IO.Path]::GetTempPath()) ('playlink-voice-' + [guid]::NewGuid() + '.json')
try {
    Save-VoiceSettings $testPath 'Example voice' 15
    Save-VoiceSettings $testPath 'Second voice' -10
    $saved = Get-Content -LiteralPath $testPath -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($saved.name -ne 'Second voice' -or $saved.pitch -ne -10) { throw 'Settings roundtrip failed.' }
} finally { if (Test-Path -LiteralPath $testPath) { Remove-Item -LiteralPath $testPath } }
if ($InstalledVoices) {
    Add-Type -AssemblyName System.Speech
    $synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
    try {
        $voices = @($synth.GetInstalledVoices() | Where-Object { $_.Enabled })
        if (-not $voices.Count) { throw 'No installed voices.' }
        foreach ($voice in $voices) {
            $synth.SelectVoice($voice.VoiceInfo.Name)
            $hashes = @()
            foreach ($pitch in @(0,15)) {
                $stream = New-Object IO.MemoryStream
                try {
                    $synth.SetOutputToWaveStream($stream)
                    $synth.SpeakSsml((New-VoiceMarkup 'Hello. I want to play.' $pitch $voice.VoiceInfo.Culture.Name))
                    if ($stream.Length -lt 1000) { throw 'No speech audio generated.' }
                    $sha = [Security.Cryptography.SHA256]::Create()
                    try { $hashes += [Convert]::ToBase64String($sha.ComputeHash($stream.ToArray())) } finally { $sha.Dispose() }
                    $synth.SetOutputToNull()
                } finally { $stream.Dispose() }
            }
            if ($hashes[0] -eq $hashes[1]) { throw 'Pitch did not alter generated audio.' }
            Write-Output ('PASS: in-memory speech and pitch variation: ' + $voice.VoiceInfo.Name)
        }
    } finally { $synth.Dispose() }
}
Write-Output 'PASS: voice text escaping and save/replace settings. No audio played or retained; perceived gender is not tested.'

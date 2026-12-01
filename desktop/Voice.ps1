function Add-QueuedSpeech($Synth, $Pending, [string]$Text, [int]$Pitch) {
    for ($i=$Pending.Count-1; $i -ge 0; $i--) {
        if ($Pending[$i].IsCompleted) { $Pending.RemoveAt($i) }
    }
    if ($Pending.Count -ge 16) { throw 'Speech queue full. Wait for speech or press Stop, then try again.' }
    $prompt = $Synth.SpeakSsmlAsync((New-VoiceMarkup $Text $Pitch $Synth.Voice.Culture.Name))
    $Pending.Add($prompt) | Out-Null
}
function New-VoiceMarkup([string]$Text, [int]$Pitch, [string]$Language = 'en-US') {
    if ($Pitch -lt -30 -or $Pitch -gt 30) { throw 'Pitch is out of range.' }
    $escaped = [Security.SecurityElement]::Escape($Text)
    $lang = [Security.SecurityElement]::Escape($Language)
    $pitchText = if ($Pitch -ge 0) { '+' + $Pitch + '%' } else { [string]$Pitch + '%' }
    return '<speak version="1.0" xmlns="http://www.w3.org/2001/10/synthesis" xml:lang="' + $lang + '"><prosody pitch="' + $pitchText + '">' + $escaped + '</prosody></speak>'
}
function Save-VoiceSettings([string]$Path, [string]$Name, [int]$Pitch) {
    if ([string]::IsNullOrWhiteSpace($Name) -or $Pitch -lt -30 -or $Pitch -gt 30) { throw 'Invalid voice settings.' }
    $full = [IO.Path]::GetFullPath($Path)
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($full)) | Out-Null
    $temp = $full + '.' + [guid]::NewGuid().ToString('N') + '.tmp'
    try {
        @{version=1; name=$Name; pitch=$Pitch} | ConvertTo-Json | Set-Content -LiteralPath $temp -Encoding UTF8
        if ([IO.File]::Exists($full)) { [IO.File]::Replace($temp, $full, [NullString]::Value) }
        else { [IO.File]::Move($temp, $full) }
    } finally { if ([IO.File]::Exists($temp)) { [IO.File]::Delete($temp) } }
}

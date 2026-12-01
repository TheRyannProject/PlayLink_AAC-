$visited = @()
foreach ($nodeName in @('people','family','friends','needs','play','talk','feelings','person:0','person:1','person:2','person:3','person:4','person:5','person:6','person:7','person:8','person:9','person:10')) {
    $script:node = $nodeName
    $count = [int][math]::Ceiling((Get-Screen $nodeName).items.Count / 4.0)
    for ($sheetNumber=0; $sheetNumber -lt $count; $sheetNumber++) {
        $script:sheet = $sheetNumber; Show-Screen
        $items = @(Get-CurrentItems)
        for ($i=0; $i -lt $items.Count; $i++) {
            if ($items[$i].kind -eq 'phrase') {
                $expected = Get-ItemSpeech $items[$i]; $visited += $items[$i].id
                $script:keys[$i].RaiseEvent((New-Object Windows.RoutedEventArgs ([Windows.Controls.Button]::ClickEvent)))
                if ($ui.SpokenPhrase.Text -cne $expected) { throw 'Phrase mapping failed.' }
            }
        }
    }
}
if (@($visited | Select-Object -Unique).Count -ne 32) { throw 'Missing phrases.' }
Go-Home; Invoke-Tile 1; Invoke-Tile 3
if ($script:lastPhrase -cne $script:phrases[31] -or $script:node -ne 'needs') { throw 'Hungry should speak from the first Needs page.' }
Go-Home; Invoke-Tile 0; Invoke-Tile 2
if ($script:lastPhrase -cne $script:phrases[30] -or $script:node -ne 'people') { throw 'My name should speak within People.' }
foreach ($group in @('family','friends')) {
    Go-Home; Invoke-Tile 0
    $before = $script:lastPhrase
    Invoke-Tile $(if ($group -eq 'family') { 0 } else { 1 })
    if ($script:node -ne $group -or $script:lastPhrase -cne $before) { throw 'People subgroup must open silently.' }
    $groupItems = @((Get-Screen $group).items)
    for ($n=0; $n -lt $groupItems.Count; $n++) {
        $script:sheet = [int][math]::Floor($n / 4); Show-Screen
        $page = $script:sheet
        Invoke-Tile ($n % 4)
        if ($script:node -ne $groupItems[$n].target -or $script:lastPhrase -cne $groupItems[$n].label) { throw 'Person speech or destination failed.' }
        Invoke-Tile 0
        if ($script:lastPhrase -cne $script:phrases[27]) { throw 'Love repeated person name.' }
        Go-Back
        if ($script:node -ne $group -or $script:sheet -ne $page) { throw 'Back failed to restore subgroup page.' }
    }
    Go-Home
    if ($script:history.Count) { throw 'Home failed to clear subgroup history.' }
}
Go-Home; Invoke-Tile 0; Invoke-Tile 0; Invoke-Tile 0
Go-Back; Go-Back
if ($script:node -ne 'people') { throw 'Back to People failed.' }
Go-Back
if ($script:node -ne 'home' -or $ui.Back.IsEnabled) { throw 'Back to Home failed.' }
Invoke-Tile 3
$ui.Next.RaiseEvent((New-Object Windows.RoutedEventArgs ([Windows.Controls.Button]::ClickEvent)))
Go-Back
if ($script:sheet -ne 0 -or $script:node -ne 'talk') { throw 'Back did not restore previous page.' }
Invoke-Tile 3
if ($script:node -ne 'feelings') { throw 'Feelings screen failed.' }
Go-Home

# Exercise real dispatch with a fake speech engine: rapid selections must remain ordered.
$realSynth = $script:synth
$oldSpeechEnabled = $ui.SpeechEnabled.IsChecked
$fake = [pscustomobject]@{Voice=[pscustomobject]@{Culture=[pscustomobject]@{Name='en-US'}}; Volume=70; Spoken=(New-Object Collections.ArrayList); Cancelled=0}
$fake | Add-Member ScriptMethod SpeakSsmlAsync {
    param($xml)
    [xml]$doc = $xml
    $this.Spoken.Add($doc.speak.prosody.InnerText) | Out-Null
    return [pscustomobject]@{IsCompleted=$false}
}
$fake | Add-Member ScriptMethod SpeakAsyncCancelAll { $this.Cancelled++ }
try {
    $script:synth = $fake; $ui.SpeechEnabled.IsChecked = $true
    Go-Home; Invoke-Tile 0; Invoke-Tile 0; Invoke-Tile 0; Go-Back; Invoke-Tile 1; Invoke-Tile 0
    $expected = @($script:people[0],$script:people[1],$script:phrases[27]) -join '|'
    if (($fake.Spoken -join '|') -cne $expected -or $fake.Cancelled -ne 0) { throw 'Chaining cancelled speech or included Back.' }
    Go-Home
    if ($fake.Spoken.Count -ne 3) { throw 'Home spoke unexpectedly.' }
    foreach ($homeTile in 0..3) {
        Go-Home; Invoke-Tile $homeTile
        if ($fake.Spoken.Count -ne 3) { throw 'A home category spoke unexpectedly.' }
    }
    Invoke-Tile 3
    if ($fake.Spoken.Count -ne 4 -or $fake.Spoken[3] -cne 'Feelings') { throw 'Deeper category should still speak.' }
    $ui.Stop.RaiseEvent((New-Object Windows.RoutedEventArgs ([Windows.Controls.Button]::ClickEvent)))
    if ($fake.Cancelled -ne 1 -or $script:pendingSpeech.Count) { throw 'Stop did not clear speech.' }
    for ($n=0; $n -lt 16; $n++) { Speak-Phrase 'Yes' }
    Speak-Phrase 'Overflow'
    if ($script:pendingSpeech.Count -ne 16 -or $fake.Spoken.Count -ne 20 -or $ui.AudioStatus.Text -notlike '*queue full*') { throw 'Queue bound failed.' }
    $script:pendingSpeech[0].IsCompleted = $true
    Speak-Phrase 'After completion'
    if ($script:pendingSpeech.Count -ne 16 -or $fake.Spoken.Count -ne 21) { throw 'Completed speech was not pruned.' }
    $ui.SpeechEnabled.IsChecked = $false
    if ($script:pendingSpeech.Count -ne 0) { throw 'Mute did not clear speech.' }
} finally {
    Stop-Voice
    $script:synth = $realSynth; $ui.SpeechEnabled.IsChecked = $oldSpeechEnabled
}



param([switch]$Check, [string]$PreviewPath, [string]$DataPath, [string]$PreviewNode = "home")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase, System.Speech
if (-not $DataPath) { $DataPath = Join-Path $PSScriptRoot '../.local/touchscreen-phrases.json' }
. (Join-Path $PSScriptRoot 'Pictures.ps1')
. (Join-Path $PSScriptRoot 'Voice.ps1')
. (Join-Path $PSScriptRoot 'Navigation.ps1')
$script:people = @('Mom', 'Dad', 'Grandma', 'Alex', 'Grandpa', 'Beau', 'GaGa', 'PaPa', 'Nenaw', 'Sam', 'Charlie')
$voiceSettingsPath = Join-Path $PSScriptRoot '../.local/voice-settings.json'
function Get-Draft {
    return @(
        'Yes', 'No', 'Hello', 'Okay', 'Stop', 'Goodbye', 'I like that', "I don't like that", 'Thank you',
        'Help me', 'I want that', 'I need a break', "I don't understand", 'I want something else', 'I need a drink', 'Show me', 'More, please', 'I need the bathroom',
        'Want to play?', 'My turn', 'Look!', 'Can I join?', 'Your turn', "That's fun!", "Let's play something else", "Let's take turns", "Let's do it again!", 'I love you', 'Come here, please', 'Play with me', 'My name is Ryann', 'I am hungry'
    )
}
function Test-Phrases($values) {
    if (@($values).Count -ne 32) { return $false }
    foreach ($value in $values) {
        if ($value -isnot [string] -or [string]::IsNullOrWhiteSpace($value) -or $value.Length -gt 120) { return $false }
    }
    return $true
}
function Save-Phrases($values) {
    if (-not (Test-Phrases $values)) { throw 'All 32 phrases must contain 1 to 120 characters.' }
    $fullPath = [IO.Path]::GetFullPath($DataPath)
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($fullPath)) | Out-Null
    $tempPath = $fullPath + '.' + [guid]::NewGuid().ToString('N') + '.tmp'
    try {
        @{version=6; phrases=@($values); people=@($script:people)} | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath $tempPath -Encoding UTF8
        if ([IO.File]::Exists($fullPath)) { [IO.File]::Replace($tempPath, $fullPath, [NullString]::Value) }
        else { [IO.File]::Move($tempPath, $fullPath) }
    } finally { if ([IO.File]::Exists($tempPath)) { [IO.File]::Delete($tempPath) } }
}
$script:phrases = Get-Draft
$loadWarning = ''
if (Test-Path -LiteralPath $DataPath) {
    try {
        $stored = Get-Content -LiteralPath $DataPath -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($stored.version -eq 1 -and @($stored.phrases).Count -eq 27) {
            $stored.phrases = @($stored.phrases) + 'I love you'
            if ($stored.phrases[14] -ceq 'I need water') { $stored.phrases[14] = 'I need a drink' }
            $stored.version = 2
        }
        if ($stored.version -eq 2 -and @($stored.phrases).Count -eq 28) {
            $stored.phrases = @($stored.phrases) + @('Come here, please','Play with me')
            $stored.version = 3
        }
        if ($stored.version -eq 3 -and @($stored.phrases).Count -eq 30) {
            $stored.phrases = @($stored.phrases) + 'My name is Ryann'
            $stored.version = 4
        }
        if ($stored.version -eq 4 -and @($stored.phrases).Count -eq 31) {
            $stored.phrases = @($stored.phrases) + 'I am hungry'
            $stored.version = 5
        }
        if ($stored.version -notin @(5,6) -or -not (Test-Phrases $stored.phrases)) { throw 'Unrecognized phrase file.' }
        $script:phrases = @($stored.phrases)
        if (@($stored.people).Count -eq 4) { $stored.people = @($stored.people) + @('Grandpa','Beau') }
        if (@($stored.people).Count -eq 5) { $stored.people = @($stored.people) + 'Beau' }
        if ($stored.version -eq 5 -and @($stored.people).Count -eq 6) { $stored.people = @($stored.people) + @('GaGa','PaPa','Nenaw','Sam','Charlie') }
        if ($stored.version -eq 5 -and $stored.people[3] -ceq 'Friend') { $stored.people[3] = 'Alex' }
        if (@($stored.people).Count -eq 11 -and @($stored.people | Where-Object { $_ -isnot [string] -or [string]::IsNullOrWhiteSpace($_) -or $_.Length -gt 20 }).Count -eq 0) { $script:people = @($stored.people) }
    } catch { $loadWarning = 'Saved phrases could not be read. Draft loaded; existing file was not changed.' }
}
[xml]$xaml = Get-Content (Join-Path $PSScriptRoot 'MainWindow.xaml') -Raw -Encoding UTF8
$reader = New-Object Xml.XmlNodeReader $xaml
$script:window = [Windows.Markup.XamlReader]::Load($reader)
$script:ui = @{}
foreach ($name in @('PageTitle','Back','Next','Home','People0','People1','People2','People3','People4','People5','People6','People7','People8','People9','People10','SavePeople','Keypad','SpokenPhrase','PhraseSource','Repeat','Stop','SpeechEnabled','Volume','AudioStatus','VoiceSelect','Pitch','PitchLabel','PreviewVoice','SaveVoice','EditButton','PhraseText','Save','Reset','SaveStatus')) {
    $ui[$name] = $window.FindName($name)
    if (-not $ui[$name]) { throw "Missing control: $name" }
}
$script:node = 'home'; $script:sheet = 0; $script:history = New-Object Collections.ArrayList
$script:lastPhrase = ''
$script:synth = $null
$script:pendingSpeech = New-Object Collections.ArrayList
$script:keys = @()
$script:refreshing = $false
$script:colors = @('#D9EDE2', '#F6E5BC', '#DDE5FA')
function Stop-Voice {
    if ($script:synth) { $script:synth.SpeakAsyncCancelAll() }
    $script:pendingSpeech.Clear()
}
function Speak-Phrase([string]$phrase) {
    if (-not $ui.SpeechEnabled.IsChecked) { $ui.AudioStatus.Text = 'Sound is off. Phrase shown on screen.'; return }
    if (-not $script:synth) { $ui.AudioStatus.Text = 'Voice unavailable. Phrase shown on screen.'; return }
    try {
        $script:synth.Volume = [int]$ui.Volume.Value
        Add-QueuedSpeech $script:synth $script:pendingSpeech $phrase ([int]$ui.Pitch.Value)
        $ui.AudioStatus.Text = 'Offline: ' + $script:synth.Voice.Name
    } catch {
        if ($script:pendingSpeech.Count -ge 16) { $ui.AudioStatus.Text = 'Speech queue full. Wait or press Stop, then try again.' }
        else { $ui.AudioStatus.Text = 'Audio playback failed. Check Windows sound output.' }
    }
}
for ($i = 0; $i -lt 4; $i++) {
    $key = New-Object Windows.Controls.Button
    $key.Tag = $i
    $key.Padding = '4'
    $label = New-Object Windows.Controls.TextBlock
    $label.FontSize = 20
    $label.FontWeight = 'SemiBold'
    $label.TextWrapping = 'Wrap'
    $label.TextAlignment = 'Center'
    $key.Content = $label
    $key.Add_Click({ param($sender, $eventArgs) Invoke-Tile ([int]$sender.Tag) })
    $script:keys += $key
    $ui.Keypad.Children.Add($key) | Out-Null
}
Connect-Navigation
$ui.EditButton.Add_SelectionChanged({ if (-not $script:refreshing) { Update-Editor } })
$ui.Repeat.Add_Click({ if ($script:lastPhrase) { Speak-Phrase $script:lastPhrase } })
$ui.Stop.Add_Click({ Stop-Voice; $ui.AudioStatus.Text = 'Speech stopped.' })
$ui.SpeechEnabled.Add_Unchecked({ Stop-Voice; $ui.AudioStatus.Text = 'Sound is off.' })
$ui.SpeechEnabled.Add_Checked({ $ui.AudioStatus.Text = 'Windows offline voice' })
$ui.Volume.Add_ValueChanged({ if ($script:synth) { $script:synth.Volume = [int]$ui.Volume.Value } })
$ui.Pitch.Add_ValueChanged({
    Stop-Voice
    $ui.PitchLabel.Text = 'Pitch: {0:+0;-0;0}%' -f [int]$ui.Pitch.Value
})
$ui.VoiceSelect.Add_SelectionChanged({
    if ($script:synth -and $ui.VoiceSelect.SelectedItem) {
        try { Stop-Voice; $script:synth.SelectVoice([string]$ui.VoiceSelect.SelectedItem); $ui.AudioStatus.Text = 'Voice selected. Click Preview to listen.' }
        catch { $ui.AudioStatus.Text = 'Voice could not be selected.' }
    }
})
$ui.PreviewVoice.Add_Click({
    if (-not $ui.SpeechEnabled.IsChecked) { $ui.AudioStatus.Text = 'Turn on Speak aloud to preview.'; return }
    Speak-Phrase 'Hello. I want to play. Can you help me, please?'
})
$ui.SaveVoice.Add_Click({
    try {
        if (-not $script:synth) { throw 'No voice available.' }
        Save-VoiceSettings $voiceSettingsPath $script:synth.Voice.Name ([int]$ui.Pitch.Value)
        $ui.AudioStatus.Text = 'Voice and pitch saved on this PC.'
    } catch { $ui.AudioStatus.Text = 'Not saved: ' + $_.Exception.Message }
})
$ui.Save.Add_Click({
    try {
        $copy = @($script:phrases)
        $selected = $ui.EditButton.SelectedIndex
        $copy[[int]$ui.EditButton.SelectedItem.Tag] = $ui.PhraseText.Text.Trim()
        Save-Phrases $copy
        $script:phrases = $copy
        Show-Screen
        $ui.EditButton.SelectedIndex = $selected
        $ui.SaveStatus.Text = 'Saved on this PC.'
    } catch { $ui.SaveStatus.Text = 'Not saved: ' + $_.Exception.Message }
})
$ui.Reset.Add_Click({
    if ([Windows.MessageBox]::Show($window, 'Replace all 32 saved phrases with the original draft?', 'Restore draft', 'YesNo', 'Question') -eq 'Yes') {
        try {
            $draft = Get-Draft
            Save-Phrases $draft
            $script:phrases = $draft
            Show-Screen
            $ui.SaveStatus.Text = 'Draft phrases restored.'
        } catch { $ui.SaveStatus.Text = 'Not restored: ' + $_.Exception.Message }
    }
})
Go-Home
if ($loadWarning) { $ui.SaveStatus.Text = $loadWarning }
if ($Check) {
    $ui.SpeechEnabled.IsChecked = $false
    if (-not (Test-Phrases (Get-Draft))) { throw 'Invalid defaults.' }
    if (Test-Phrases @('short')) { throw 'Invalid file accepted.' }
    $invalid = Get-Draft; $invalid[0] = ''; if (Test-Phrases $invalid) { throw 'Empty phrase accepted.' }
    [xml]$voiceMarkup = New-VoiceMarkup 'A & B <hello>' 15
    if ($voiceMarkup.speak.prosody.InnerText -cne 'A & B <hello>') { throw 'Voice text escaping failed.' }
    $ui.Pitch.Value = -10
    if ($ui.PitchLabel.Text -ne 'Pitch: -10%') { throw 'Pitch control failed.' }
    $ui.Pitch.Value = 15
    . (Join-Path $PSScriptRoot "../tests/Navigation-Assertions.ps1")
    $originalPath = $DataPath
    $originalPeople = @($script:people)
    $DataPath = Join-Path ([IO.Path]::GetTempPath()) ('playlink-test-' + [guid]::NewGuid() + '.json')
    try {
        $copy = Get-Draft; $copy[0] = 'Custom phrase'
        Save-Phrases $copy
        $copy[1] = 'Replacement'; Save-Phrases $copy
        $roundtrip = Get-Content $DataPath -Raw | ConvertFrom-Json
        if ($roundtrip.phrases[0] -ne 'Custom phrase' -or $roundtrip.phrases[1] -ne 'Replacement') { throw 'Persistence failed.' }
        $ui.People0.Text = 'Nana'
        $ui.SavePeople.RaiseEvent((New-Object Windows.RoutedEventArgs ([Windows.Controls.Button]::ClickEvent)))
        $savedPeople = Get-Content $DataPath -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($savedPeople.people[0] -ne 'Nana' -or $savedPeople.version -ne 6) { throw 'People persistence failed.' }
        Open-Screen 'family'; Invoke-Tile 0
        if ($script:lastPhrase -cne 'Nana') { throw 'Renamed person speech failed.' }
        Invoke-Tile 0
        if ($script:lastPhrase -cne $script:phrases[27]) { throw 'Phrase incorrectly repeated the person.' }
    } finally {
        if (Test-Path $DataPath) { Remove-Item -LiteralPath $DataPath }
        $DataPath = $originalPath; $script:people = $originalPeople
        for ($p=0; $p -lt $script:people.Count; $p++) { $ui['People'+$p].Text = $script:people[$p] }
    }
    Go-Home
    $ui.SpokenPhrase.Text = 'Click a picture to speak.'
    $ui.PhraseSource.Text = 'Ready'
    $ui.SpeechEnabled.IsChecked = $true
    if ($PreviewPath) {
        if ($PreviewNode -match '^person:') { Open-Screen 'people'; Open-Screen $PreviewNode }
        elseif ($PreviewNode -eq 'feelings') { Open-Screen 'talk'; Open-Screen 'feelings' }
        elseif ($PreviewNode -ne 'home') { Open-Screen $PreviewNode }
        $window.Show()
        $window.UpdateLayout()
        $bitmap = New-Object Windows.Media.Imaging.RenderTargetBitmap ([int]$window.ActualWidth), ([int]$window.ActualHeight), 96, 96, ([Windows.Media.PixelFormats]::Pbgra32)
        $bitmap.Render($window)
        $encoder = New-Object Windows.Media.Imaging.PngBitmapEncoder
        $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
        $stream = [IO.File]::Create([IO.Path]::GetFullPath($PreviewPath))
        try { $encoder.Save($stream) } finally { $stream.Dispose() }
    }
    $window.Close()
    Write-Output 'PASS: 32 phrases, immediate person speech, silent navigation, ordered bounded speech queue, cancellation, renamed people and persistence. No audio or hardware exercised.'
    return
}
try {
    $script:synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
    $script:synth.SetOutputToDefaultAudioDevice()
    $available = @($script:synth.GetInstalledVoices() | Where-Object { $_.Enabled } | ForEach-Object { $_.VoiceInfo })
    foreach ($voice in $available) { $ui.VoiceSelect.Items.Add($voice.Name) | Out-Null }
    $preferred = @($available | Where-Object { $_.Gender -eq 'Neutral' } | Select-Object -First 1)
    if ($preferred.Count -eq 0) { $preferred = @($available | Where-Object { $_.Name -eq 'Microsoft David Desktop' } | Select-Object -First 1) }
    $ui.VoiceSelect.SelectedItem = if ($preferred.Count) { $preferred[0].Name } else { $script:synth.Voice.Name }
    $ui.AudioStatus.Text = 'Adjusted voice trial. Preview and tune to taste.'
    if (Test-Path -LiteralPath $voiceSettingsPath) {
        try {
            $settings = Get-Content -LiteralPath $voiceSettingsPath -Raw -Encoding UTF8 | ConvertFrom-Json
            if ($settings.version -ne 1 -or $settings.pitch -isnot [int] -or $settings.pitch -lt -30 -or $settings.pitch -gt 30 -or $settings.name -notin @($available.Name)) { throw 'Invalid saved voice.' }
            $ui.VoiceSelect.SelectedItem = $settings.name
            $ui.Pitch.Value = $settings.pitch
            $ui.AudioStatus.Text = 'Saved voice loaded.'
        } catch { $ui.AudioStatus.Text = 'Saved voice unavailable. Choose and preview a voice.' }
    }
} catch { $ui.AudioStatus.Text = 'No Windows voice available. Visual demo still works.' }
try { $window.ShowDialog() | Out-Null }
finally { if ($script:synth) { $script:synth.SpeakAsyncCancelAll(); $script:synth.Dispose() } }










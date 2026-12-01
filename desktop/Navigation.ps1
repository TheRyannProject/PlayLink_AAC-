# Home choices are silent; deeper content speaks. Back/Home/More stay silent.
function New-MenuItem($Label, $Picture, $Target) { return @{kind='menu'; label=$Label; picture=$Picture; target=$Target} }
function New-PhraseItem([int]$Id) { return @{kind='phrase'; id=$Id; label=$script:pictureNames[$Id]; picture=$Id} }
function Get-Screen([string]$Node) {
    switch ($Node) {
        'home' { return @{title='What do you want to say?'; items=@((New-MenuItem 'People' 21 'people'), (New-MenuItem 'I need...' 14 'needs'), (New-MenuItem "Let's play" 18 'play'), (New-MenuItem 'Talk' 2 'talk'))} }
        'people' { return @{title='People'; items=@(
            @{kind='menu'; label='Family'; picture=27; target='family'; silent=$true},
            @{kind='menu'; label='Friends'; picture=21; target='friends'; silent=$true},
            (New-PhraseItem 30))} }
        { $_ -in 'family','friends' } {
            $indices = if ($Node -eq 'family') { @(0,1,2,4,5,6,7,8) } else { @(3,9,10) }
            $items = @($indices | ForEach-Object { @{kind='menu'; label=$script:people[$_]; picture=9; target=('person:'+$_); person=$_} })
            return @{title=$(if ($Node -eq 'family') { 'Family' } else { 'Friends' }); items=$items}
        }
        'needs' { return @{title='I need...'; items=@(14,17,9,31,11,10,13,16,15 | ForEach-Object { New-PhraseItem $_ })} }
        'play' { return @{title="Let's play"; items=@(18,19,22,21,23,24,25,26,20 | ForEach-Object { New-PhraseItem $_ })} }
        'talk' { return @{title='Talk'; items=@((New-PhraseItem 0),(New-PhraseItem 1),(New-PhraseItem 2),(New-MenuItem 'Feelings' 6 'feelings'),(New-PhraseItem 3),(New-PhraseItem 4),(New-PhraseItem 5),(New-PhraseItem 8),(New-PhraseItem 12))} }
        'feelings' { return @{title='Feelings'; items=@(6,7,11,12 | ForEach-Object { New-PhraseItem $_ })} }
        default {
            if ($Node -match '^person:([0-9]|10)$') { return @{title=$script:people[[int]$Matches[1]]; items=@(27,9,28,29 | ForEach-Object { New-PhraseItem $_ }); person=[int]$Matches[1]} }
            throw 'Unknown screen.'
        }
    }
}
function Get-CurrentItems {
    $screen = Get-Screen $script:node
    return @($screen.items | Select-Object -Skip ($script:sheet * 4) -First 4)
}
function Get-ItemSpeech($Item) {
    if ($Item.kind -eq 'menu') { return $Item.label.TrimEnd('.') }
    return $script:phrases[$Item.id]
}
function Open-Screen([string]$Target) {
    if ($script:history.Count -ge 16) { $script:history.RemoveAt(0) }
    $script:history.Add(@{node=$script:node; sheet=$script:sheet}) | Out-Null
    $script:node = $Target; $script:sheet = 0
    Show-Screen
}
function Go-Back {
    if ($script:history.Count -eq 0) { return }
    $last = $script:history[$script:history.Count-1]
    $script:history.RemoveAt($script:history.Count-1)
    $script:node = $last.node; $script:sheet = $last.sheet
    Show-Screen
}
function Go-Home {
    $script:history.Clear(); $script:node = 'home'; $script:sheet = 0
    Show-Screen
}
function Update-Editor {
    $choice = $ui.EditButton.SelectedItem
    if ($choice) { $ui.PhraseText.Text = $script:phrases[[int]$choice.Tag] }
    else { $ui.PhraseText.Text = '' }
    $ui.PhraseText.IsEnabled = $null -ne $choice
    $ui.Save.IsEnabled = $null -ne $choice
}
function Show-Screen {
    $screen = Get-Screen $script:node
    $items = @(Get-CurrentItems)
    $script:refreshing = $true
    $ui.EditButton.Items.Clear()
    for ($i=0; $i -lt 4; $i++) {
        $key = $script:keys[$i]
        $key.Visibility = if ($i -lt $items.Count) { 'Visible' } else { 'Hidden' }
        $key.IsEnabled = $i -lt $items.Count
        if ($i -ge $items.Count) { continue }
        $item = $items[$i]
        $panel = New-Object Windows.Controls.StackPanel
        if ($item.ContainsKey('person')) { $panel.Children.Add((New-PersonPicture $item.person)) | Out-Null }
        else { $panel.Children.Add((New-Picture $item.picture)) | Out-Null }
        $label = New-Object Windows.Controls.TextBlock
        $label.Text = $item.label; $label.FontSize = 11; $label.FontWeight = 'SemiBold'
        $label.TextAlignment = 'Center'; $label.TextWrapping = 'Wrap'; $label.MaxWidth = 94; $label.Margin = '0,3,0,0'
        $panel.Children.Add($label) | Out-Null
        $key.Content = $panel
        $key.Background = if ($item.kind -eq 'menu') { '#E3EFEB' } else { '#FFFCF6' }
        $key.ToolTip = if ($script:node -eq 'home' -or $item.silent) { 'Open ' + $item.label } elseif ($item.kind -eq 'menu') { 'Say ' + (Get-ItemSpeech $item) + ' and open choices' } else { Get-ItemSpeech $item }
        [Windows.Automation.AutomationProperties]::SetName($key, $key.ToolTip)
        if ($item.kind -eq 'phrase') {
            $choice = New-Object Windows.Controls.ComboBoxItem
            $choice.Content = $script:phrases[$item.id]; $choice.Tag = $item.id
            $ui.EditButton.Items.Add($choice) | Out-Null
        }
    }
    $count = [int][math]::Ceiling($screen.items.Count / 4.0)
    $ui.PageTitle.Text = $screen.title + $(if ($count -gt 1) { '  ' + ($script:sheet+1) + '/' + $count } else { '' })
    $ui.Back.IsEnabled = $script:history.Count -gt 0
    $ui.Home.IsEnabled = $script:node -ne 'home'
    $ui.Next.IsEnabled = $count -gt 1
    $ui.Next.Visibility = if ($count -gt 1) { 'Visible' } else { 'Collapsed' }
    $ui.EditButton.SelectedIndex = if ($ui.EditButton.Items.Count) { 0 } else { -1 }
    $script:refreshing = $false
    Update-Editor
}
function Invoke-Tile([int]$index) {
    $items = @(Get-CurrentItems)
    if ($index -lt 0 -or $index -ge $items.Count) { throw 'Invalid tile.' }
    $item = $items[$index]
    if (($script:node -eq 'home' -or $item.silent) -and $item.kind -eq 'menu') {
        Open-Screen $item.target
        return
    }
    $script:lastPhrase = Get-ItemSpeech $item
    $ui.SpokenPhrase.Text = $script:lastPhrase
    $ui.PhraseSource.Text = (Get-Screen $script:node).title
    if ($item.kind -eq 'phrase') {
        foreach ($choice in $ui.EditButton.Items) { if ($choice.Tag -eq $item.id) { $ui.EditButton.SelectedItem = $choice; break } }
    }
    Speak-Phrase $script:lastPhrase
    if ($item.kind -eq 'menu') { Open-Screen $item.target }
}
function Connect-Navigation {
    $ui.Back.Add_Click({ Go-Back })
    $ui.Next.Add_Click({
        $count = [int][math]::Ceiling((Get-Screen $script:node).items.Count / 4.0)
        $script:history.Add(@{node=$script:node; sheet=$script:sheet}) | Out-Null
        if ($script:history.Count -gt 16) { $script:history.RemoveAt(0) }
        $script:sheet = ($script:sheet + 1) % $count
        Show-Screen
    })
    $ui.Home.Add_Click({ Go-Home })
    for ($p=0; $p -lt $script:people.Count; $p++) { $ui['People'+$p].Text = $script:people[$p] }
    $ui.SavePeople.Add_Click({
        $newNames = @(0..($script:people.Count-1) | ForEach-Object { $ui['People'+$_].Text.Trim() })
        if (@($newNames | Where-Object { [string]::IsNullOrWhiteSpace($_) -or $_.Length -gt 20 }).Count) { $ui.SaveStatus.Text = 'Each person needs a name of 1 to 20 characters.'; return }
        $oldNames = $script:people
        try { $script:people = $newNames; Save-Phrases $script:phrases; Show-Screen; $ui.SaveStatus.Text = 'People saved.' }
        catch { $script:people = $oldNames; $ui.SaveStatus.Text = 'People not saved.' }
    })
}




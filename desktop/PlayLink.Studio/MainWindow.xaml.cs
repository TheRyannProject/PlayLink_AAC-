using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Microsoft.Win32;
using PlayLink.Core;
using PlayLink.Devices;
using PlayLink.Profiles;
using PlayLink.Rendering;

namespace PlayLink.Studio;

public partial class MainWindow : Window
{
    public StudioViewModel VM { get; }
    private bool rendering;
    public sealed record NavigationItem(string Label, string Section);
    private static readonly NavigationItem[] MainSections = [new("Home", "Dashboard"), new("Edit board", "Communication Editor"), new("Try it", "Watch Preview"), new("Send to watch", "Device & Sync")];
    private static readonly NavigationItem[] OtherSections = [new("Saved boards", "Profiles"), new("Choose a picture", "Photos & Symbols"), new("Voice", "Phrases & Voice"), new("Backups", "Backup & Restore"), new("Display", "Settings"), new("Help", "Help & Safety")];
    private string pictureSearch = "";
    private string pictureCategory = "All categories";
    public MainWindow(StudioViewModel vm)
    {
        VM = vm; InitializeComponent(); DataContext = vm; ApplyDisplayTheme();
        Navigation.ItemsSource = MainSections; SecondaryNavigation.ItemsSource = OtherSections;
        vm.Changed += Render; Navigation.SelectedIndex = 0;
        Closing += OnClosing; Closed += (_, _) => vm.Dispose();
        SizeChanged += (_, _) => { if (VM.Section == "Communication Editor") Render(); else SizeWorkspace(); };
        var save = new System.Windows.Input.RoutedCommand();
        CommandBindings.Add(new(save, (_, _) => Run(VM.Save)));
        InputBindings.Add(new System.Windows.Input.KeyBinding(save, System.Windows.Input.Key.S, System.Windows.Input.ModifierKeys.Control));
    }
    private void OnClosing(object? sender, CancelEventArgs e) { if (!CanLeave()) e.Cancel = true; }
    private bool CanLeave()
    {
        KeyboardCommit();
        if (!VM.Dirty) return true;
        var answer = MessageBox.Show(this, "Save your profile changes before continuing?", "Unsaved changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (answer == MessageBoxResult.Cancel) return false;
        if (answer == MessageBoxResult.Yes) { try { VM.Save(); } catch (Exception ex) { ShowError(ex); return false; } }
        return true;
    }
    private static void KeyboardCommit() => System.Windows.Input.Keyboard.ClearFocus();
    public void Run(Action action)
    {
        try { KeyboardCommit(); action(); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or NotSupportedException or System.Runtime.InteropServices.COMException or System.FormatException or OverflowException)
        { ShowError(ex); }
    }
    private void ShowError(Exception ex) { VM.SetStatus("The action could not be completed. Your saved profile has been retained."); MessageBox.Show(this, ex.Message, "PlayLink Studio", MessageBoxButton.OK, MessageBoxImage.Warning); }
    private bool Confirm(string text) => MessageBox.Show(this, text, "Please confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    private void Navigate(object sender, SelectionChangedEventArgs e)
    {
        if (sender is not ListBox list || list.SelectedItem is not NavigationItem item) return;
        (list == Navigation ? SecondaryNavigation : Navigation).SelectedItem = null;
        if (list == Navigation) MoreNavigation.IsExpanded = false;
        VM.Section = item.Section;
        VM.CommunicationMode = item.Section == "Watch Preview";
        Render();
    }
    public void Go(string section)
    {
        var item = MainSections.Concat(OtherSections).Single(x => x.Section == section);
        if (MainSections.Contains(item)) Navigation.SelectedItem = item;
        else { MoreNavigation.IsExpanded = true; SecondaryNavigation.SelectedItem = item; }
    }
    private void Save(object sender, RoutedEventArgs e) => Run(VM.Save);
    private void OpenSettingsMenu(object sender,RoutedEventArgs e) { var b=(Button)sender; b.ContextMenu.PlacementTarget=b; b.ContextMenu.Placement=PlacementMode.Bottom; b.ContextMenu.IsOpen=true; }
    private void ChooseSettingsPage(object sender,RoutedEventArgs e) => Go((string)((MenuItem)sender).Tag);
    private void SetupWatch(object sender,RoutedEventArgs e) => Run(OpenFirmwareSetup);
    private void CopyWatchBoard(object sender,RoutedEventArgs e) => Run(OpenBoardImport);
    private Button Primary(string label,Action action,bool enabled=true) { var b=Button(label,action,enabled); b.Background=new SolidColorBrush(Color.FromRgb(0,102,204)); b.Foreground=Brushes.White; b.BorderBrush=b.Background; b.FontWeight=FontWeights.SemiBold; return b; }
    private static TextBlock Text(string text, double size = 15) => new() { Text = text, FontSize = size, Margin = new(0, 0, 0, 10) };
    private static StackPanel Stack(params UIElement[] children) { var p = new StackPanel(); foreach (var child in children) p.Children.Add(child); return p; }
    private static WrapPanel Row(params UIElement[] children) { var p = new WrapPanel(); foreach (var child in children) p.Children.Add(child); return p; }
    private Button Button(string label, Action action, bool enabled = true)
    { var b = new Button { Content = label, IsEnabled = enabled }; AutomationProperties.SetName(b, label); b.Click += (_, _) => Run(action); return b; }
    private static Border Card(UIElement child)
    {
        var card = new Border { BorderThickness = new(1), CornerRadius = new(8), Padding = new(18), Margin = new(0,0,12,16), Child = child };
        card.SetResourceReference(Border.BackgroundProperty,"SurfaceBrush"); card.SetResourceReference(Border.BorderBrushProperty,"LineBrush"); return card;
    }
    private TextBox Field(StackPanel panel, string label, string initial, Action<string> changed, int maxLength = 80)
    {
        var box = new TextBox { Text = initial, MaxLength = maxLength }; AutomationProperties.SetName(box, label);
        var caption = new Label { Content = label, Target = box, Padding = new(0, 0, 0, 2) };
        box.TextChanged += (_, _) => { if (!rendering) changed(box.Text); };
        panel.Children.Add(caption); panel.Children.Add(box); return box;
    }
    public void Render()
    {
        if (!IsInitialized || rendering) return;
        rendering = true;
        try
        {
            SizeWorkspace();
            PageTitle.Text = MainSections.Concat(OtherSections).Single(x => x.Section == VM.Section).Label;
            SaveButton.Visibility=VM.Document is null || (VM.Section=="Communication Editor" && VM.SelectedTile is not null)?Visibility.Collapsed:Visibility.Visible;
            PageIntro.Text = VM.Section switch { "Dashboard" => "A few familiar pictures. More ways to connect.", "Communication Editor" => "Choose a picture to edit it. Drag pictures onto each other to swap places.", "Watch Preview" => "Tap a picture to speak or open a folder.", "Photos & Symbols" => "Your original photographs stay on this computer. Cropping creates a separate preview.", "Device & Sync" => "Your board, ready to take along.", _ => "" };
            Workspace.Content = VM.Section switch
            {
                "Dashboard" => Dashboard(), "Profiles" => Profiles(), "Communication Editor" => EditorView(), "Photos & Symbols" => Photos(), "Phrases & Voice" => Voice(), "Watch Preview" => Watch(), "Device & Sync" => Devices(), "Backup & Restore" => Backups(), "Settings" => Settings(), _ => Help()
            };
        }
        finally { rendering = false; }
    }
    private void SizeWorkspace()
    {
        var width = Math.Min(1040, Math.Max(600, ActualWidth - 104));
        Workspace.Width = width;
        PageIntro.MaxWidth = width;
    }
    private UIElement NeedProfile() => Card(Stack(Text("Let's start with a board.",24),Text("A board is a set of pictures and words for your watch."),Primary("Create a board",CreateWizard),Button("Open a saved board",()=>Go("Profiles"))));
    private UIElement Dashboard()
    {
        var content=Stack();content.MaxWidth=680;content.HorizontalAlignment=HorizontalAlignment.Left;
        if(VM.Document is not null) {
            content.Children.Add(Card(Stack(Text(VM.Document.Profile.DisplayName,28),Text("Make the words and pictures feel familiar."),Primary("Edit this board",()=>Go("Communication Editor")),Button("Choose another board",()=>Go("Profiles")))));
        } else {
            content.Children.Add(Card(Stack(Text("Make a board for someone you love.",28),Text("Start with familiar choices. Change any picture or word."),Primary("Create a board",CreateWizard),Button("Use the board already on my watch",OpenBoardImport))));
            foreach(var entry in VM.Store.List().OrderByDescending(x=>x.Modified).Take(3))
                content.Children.Add(Button("Open "+entry.Name,()=>{if(CanLeave()){VM.Open(entry.Id);Go("Communication Editor");}}));
        }
        content.Children.Add(Text("Everything stays on this computer. No account needed.",13));
        return content;
    }
    private UIElement Profiles()
    {
        var p = Stack(Row(Button("Create a profile", CreateWizard), Button("Import .playlink", Import)));
        var profiles = VM.Store.List();
        foreach (var entry in profiles)
        {
            p.Children.Add(Card(Stack(Text(entry.Name, 22), Text($"Revision {entry.Revision} · saved {entry.Modified:g}{(entry.Recovered ? " · previous copy recovered" : "")}"),
                Row(Button("Open", () => { if (CanLeave()) VM.Open(entry.Id); }), Button("Delete", () => { if (Confirm("Delete this computer's profile? Backups are retained separately. This does not erase a physical device.")) { VM.Store.Delete(entry.Id); if (VM.Document?.Profile.Id == entry.Id) VM.CloseProfile(); Render(); } })))));
        }
        foreach (var warning in VM.Store.Warnings) p.Children.Add(Text(warning));
        if (profiles.Count == 0) p.Children.Add(Text("No saved profiles yet. Choose Create a profile to begin."));
        if (VM.Document is not null)
        {
            var edit = Stack(Text("Active profile", 20));
            Field(edit, "Display name", VM.Document.Profile.DisplayName, s => { VM.Document.Profile.DisplayName = s; VM.MarkDirty(); });
            Field(edit, "Preferred language", VM.Document.Profile.Language, s => { VM.Document.Profile.Language = s; VM.MarkDirty(); }, 35);
            edit.Children.Add(Row(Button("Duplicate profile", () => { VM.Duplicate(); Render(); }), Button("Export profile", Export), Button("Save changes", VM.Save)));
            p.Children.Add(Card(edit));
        }
        return p;
    }
    public void CreateWizard()
    {
        if (!CanLeave()) return;
        var wizard = new SetupWindow(this, VM.Target);
        if (wizard.ShowDialog() == true)
        {
            VM.Target = wizard.Target; VM.Create(wizard.ProfileName, wizard.PreferredLanguage, wizard.Empty);
            if (wizard.PicturePath is not null) { var asset = ImageService.Import(VM.Document!, wizard.PicturePath); VM.Document!.Profile.PictureAssetId = asset.Id; VM.MarkDirty(); VM.Save(); }
            Go("Communication Editor");
        }
    }
    private void Import()
    {
        if (!CanLeave()) return;
        var dialog = new OpenFileDialog { Filter = "PlayLink profiles (*.playlink)|*.playlink" };
        if (dialog.ShowDialog(this) != true) return;
        var imported = ProfileArchive.Read(dialog.FileName); ImageService.ValidateImages(imported);
        imported = imported.Duplicate(); imported.Profile.DisplayName = imported.Profile.DisplayName.Replace(" (copy)", " (imported)");
        VM.Store.Save(imported); VM.Adopt(imported); VM.SetStatus("Imported as an independent profile; existing profiles were preserved.");
    }
    private void Export()
    {
        if (VM.Document is null) return;
        var dialog = new SaveFileDialog { Filter = "PlayLink profiles (*.playlink)|*.playlink", FileName = "Communication-profile.playlink", DefaultExt = ".playlink" };
        if (dialog.ShowDialog(this) != true) return;
        ProfileStore.AtomicWrite(dialog.FileName, ProfileArchive.Write(VM.Document)); VM.SetStatus("Exported locally. This unencrypted archive may contain personal photographs and speech assets.");
    }
    private UIElement EditorView()
    {
        if (VM.Document is null) return NeedProfile();
        var grid = new Grid();
        var wide = false;
        if (wide) grid.ColumnDefinitions.Add(new() { Width = new(230) });
        grid.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) }); grid.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });
        var left = Stack(Text("Communication tree", 18));
        var tree = new TreeView { MinHeight = 240, MaxHeight = 290 };
        var expandedFolders = new HashSet<string>();
        TreeViewItem BuildFolder(Folder folder)
        {
            var item = new TreeViewItem { Header = folder.Name, Tag = folder.Id, IsExpanded = true, Padding = new(3) };
            item.Selected += (_, e) => { e.Handled = true; if (rendering) return; VM.Navigator!.Open(folder.Id); VM.SelectedTile = null; VM.Refresh(); };
            if (!expandedFolders.Add(folder.Id)) { item.Header = folder.Name + " (shared folder)"; return item; }
            foreach (var id in folder.Pages.SelectMany(pg => pg.Slots).OfType<string>())
            {
                var tile = VM.Document.Profile.Tiles.Single(t => t.Id == id);
                if (tile.Kind == TileKind.Folder) item.Items.Add(BuildFolder(VM.Document.Profile.Folders.Single(f => f.Id == tile.TargetFolderId)));
                else { var leaf = new TreeViewItem { Header = tile.Label }; leaf.Selected += (_, e) => { e.Handled = true; if (rendering) return; VM.SelectedTile = tile; VM.Navigator!.Open(folder.Id); VM.Refresh(); }; item.Items.Add(leaf); }
            }
            return item;
        }
        tree.Items.Add(BuildFolder(VM.Document.Profile.Folders.Single(f => f.Id == VM.Document.Profile.HomeFolderId)));
        left.Children.Add(tree);
        left.Children.Add(Button("Add phrase", VM.AddPhrase));
        left.Children.Add(Button("Create folder", () => { var name = Ask("New folder name", "New folder"); if (name is not null) VM.AddFolder(name); }));
        left.Children.Add(Button("Rename current folder", () => { var name = Ask("Folder name", VM.Navigator!.Folder.Name); if (name is not null) { VM.Navigator.Folder.Name = name; VM.MarkDirty(); VM.Refresh(); } }));
        left.Children.Add(Button("Add empty page", () => { VM.Navigator!.Folder.Pages.Add(new()); VM.MarkDirty(); VM.Refresh(); }));
        var target = new ComboBox { ItemsSource = PreviewTarget.All, SelectedItem = VM.Target, FontSize = 12 };
        AutomationProperties.SetName(target,"Preview hardware target");
        target.SelectionChanged += (_,_) => { if (!rendering && target.SelectedItem is PreviewTarget t) { VM.Target=t; VM.Refresh(); } };
        var center = Stack(Preview(), NavigationControls(), Button("Add a picture", VM.AddPhrase));

        if (wide) grid.Children.Add(Card(left));
        else center.Children.Add(new Expander { Header="Board options", Content=Stack(LayoutControls(),left,new Expander { Header="Preview settings",Content=Stack(target,VisionPanel()) }), Margin=new(0,16,0,0) });
        var previewCard=Card(center); Grid.SetColumn(previewCard,wide ? 1 : 0); grid.Children.Add(previewCard);
        var properties=Card(TileProperties()); Grid.SetColumn(properties,wide ? 2 : 1); grid.Children.Add(properties);
        return Stack(Card(BoardVoiceControls()), grid);
    }
    private UIElement PreviewControls()
    {
        var p = Stack();
        var target = new ComboBox { ItemsSource = PreviewTarget.All, SelectedItem = VM.Target }; AutomationProperties.SetName(target, "Preview hardware target");
        target.SelectionChanged += (_, _) => { if (!rendering && target.SelectedItem is PreviewTarget t) { VM.Target = t; VM.Refresh(); } }; p.Children.Add(target);
        var mode = new CheckBox { Content = "Communication mode (opens folders / speaks)", IsChecked = VM.CommunicationMode, Margin = new(0, 6, 0, 12) };
        mode.Click += (_, _) => { VM.CommunicationMode = mode.IsChecked == true; VM.Refresh(); }; p.Children.Add(mode);
        var size = new CheckBox { Content = "Enlarged preview", IsChecked = VM.Enlarged, Margin = new(0, 0, 0, 12) };
        size.Click += (_, _) => { VM.Enlarged = size.IsChecked == true; VM.Refresh(); }; p.Children.Add(size);
        return p;
    }
    public UIElement Preview()
    {
        if (VM.Navigator is null || VM.Document is null) return Text("Create a profile to preview.");
        VM.Navigator.SetLayout(VM.Display.TileCount);
        var target = VM.Target; var canvas = new Canvas { Width = target.Width, Height = target.Height, Background = VM.Display.HighContrast ? Brushes.Black : new SolidColorBrush(Color.FromRgb(41,52,65)) };
        var rects = PreviewLayout.Tiles(target,VM.Display.TileCount); var tiles = VM.Navigator.Tiles;
        for (var i = 0; i < VM.Display.TileCount; i++)
        {
            var r = rects[i]; var tile = tiles[i];
            if (tile is null)
            {
                if (VM.Section == "Communication Editor" && VM.Display.TileCount == 4)
                {
                    var empty = Button("Drop tile here", () => { });
                    empty.Width = r.Width; empty.Height = r.Height; empty.MinHeight = 0; empty.Margin = new(0);
                    empty.Background = Brushes.Transparent; empty.Foreground = Brushes.White; empty.FontSize = 12;
                    EnableTileDrag(empty, null, i);
                    Canvas.SetLeft(empty, r.X); Canvas.SetTop(empty, r.Y); canvas.Children.Add(empty);
                }
                continue;
            }
            var scale = target.Width / 240.0;
            var palette=TileColors(tile.Background,tile.Foreground);
            var contents = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            if (tile.ImageAssetId is not null && VM.Document.AssetBytes.TryGetValue(tile.ImageAssetId, out var bytes))
            {
                try {
                    var imageSize=(VM.Display.TileCount==1?150:VM.Display.TileCount==6?(VM.Display.LargeLabels?34:40):(VM.Display.LargeLabels ? 72 : 82))*scale;
                    var bitmap=AccessibleImages.Apply(ImageService.Optimized(bytes,tile.Crop,(int)imageSize),TileImages());
                    contents.Children.Add(new Border { Background=VM.Display.EffectiveTiles!=TileView.Original ? palette.Background : Brushes.Transparent,
                        Child=new Image { Source=bitmap, Width=imageSize, Height=imageSize, Stretch=Stretch.Uniform }, HorizontalAlignment=HorizontalAlignment.Center });
                }
                catch (Exception ex) when (ex is IOException or NotSupportedException or ArgumentException) { contents.Children.Add(Text("Image unavailable", 10 * scale)); }
            }
            else contents.Children.Add(new TextBlock { Text = tile.Kind == TileKind.Folder ? "▦" : "●", FontSize = 40 * scale, HorizontalAlignment = HorizontalAlignment.Center, Foreground = palette.Foreground });
            contents.Children.Add(new TextBlock { Text = tile.Label, FontSize = (VM.Display.TileCount==1?(VM.Display.LargeLabels?22:18):(VM.Display.LargeLabels ? 15 : 12)) * scale, FontWeight = VM.Display.LargeLabels ? FontWeights.Bold : FontWeights.SemiBold, TextAlignment = TextAlignment.Center, MaxHeight = (VM.Display.TileCount==6?(VM.Display.LargeLabels?36:28):(VM.Display.LargeLabels ? 44 : 34)) * scale, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.Wrap });
            var b = Button(tile.Label, () => VM.Select(tile)); b.Content = contents; b.Width = r.Width; b.Height = r.Height; b.MinHeight = 0; b.Padding = new(3); b.Margin = new(0); b.Background = palette.Background; b.Foreground = palette.Foreground;
            b.BorderBrush = VM.Display.HighContrast ? palette.Foreground : new SolidColorBrush(Color.FromRgb(57,120,167));
            b.BorderThickness = new(VM.SelectedTile?.Id == tile.Id ? 5 : VM.Display.HighContrast ? 2 : 0);
            if (VM.SelectedTile?.Id == tile.Id) b.ToolTip="Selected: "+tile.Label; b.ToolTip = tile.Kind == TileKind.Folder ? $"Open {tile.Label}" : tile.Phrase;
            EnableTileDrag(b, tile, i);
            Canvas.SetLeft(b, r.X); Canvas.SetTop(b, r.Y); canvas.Children.Add(b);
        }
        double displayWidth = VM.Enlarged ? 320 : target.Width;
        if (VM.Section == "Communication Editor") displayWidth = ActualWidth<1040?190:230;
        var face = new Border { Child = new Viewbox { Child = canvas, Width = displayWidth, Height = displayWidth * target.Height / target.Width, Stretch = Stretch.Uniform }, Background = new SolidColorBrush(Color.FromRgb(41,52,65)), Padding = new(10), CornerRadius = new(24), HorizontalAlignment = HorizontalAlignment.Center };
        Border Strap() => new() { Width=displayWidth*.38, Height=26, Background=new SolidColorBrush(Color.FromRgb(52,66,82)), CornerRadius=new(6), HorizontalAlignment=HorizontalAlignment.Center };
        if(VM.Section=="Communication Editor")return Stack(Text($"{VM.Navigator.Folder.Name} · page {VM.Navigator.PageIndex+1}/{VM.Navigator.PageCount}",15),face);
        return Stack(Text($"{VM.Navigator.Folder.Name} · page {VM.Navigator.PageIndex + 1}/{VM.Navigator.PageCount}", 15),
            Strap(), face, Strap());
    }
    private UIElement NavigationControls() => Row(Button("Back", () => { VM.Navigator!.Back(); VM.Refresh(); }, VM.Navigator?.CanBack == true), Button("Home", () => { VM.Navigator!.Home(); VM.Refresh(); }), Button("More", () => { VM.Navigator!.More(); VM.Refresh(); }, VM.Navigator?.CanMore == true));
    private UIElement TileProperties()
    {
        var p = Stack(Text("Make it familiar", 22)); p.Margin = new(12, 0, 0, 0);
        var tile = VM.SelectedTile;
        if (tile is null) { p.Children.Add(Text("Choose a picture on the left. Its words and picture will appear here.")); return p; }
        Field(p, "Name under the picture", tile.Label, s => { tile.Label = s; VM.MarkDirty(); });
        Field(p, "What the watch says", tile.Phrase, s => { tile.Phrase = s; tile.AudioAssetId = null; VM.MarkDirty(); }, 500);
        p.Children.Add(Row(Button("Choose a picture", () => Go("Photos & Symbols")), Button("Listen", () => VM.SpeakTile(tile))));
        p.Children.Add(Primary("Save changes",VM.Save));
        if (tile.Kind == TileKind.Folder) p.Children.Add(Button("Open this folder", () => { VM.Navigator!.Open(tile.TargetFolderId!); VM.SelectedTile = null; VM.Refresh(); }));
        var advanced = Stack();
        var swatches=Row();
        foreach (var hex in new[]{"#F8D6DF","#FBE5AA","#CEE0F7","#D3EDD2","#E9D9F6"})
        {
            var swatch=Button("Tile color "+hex,()=>{ tile.Background=hex; VM.MarkDirty(); VM.Refresh(); });
            swatch.Background=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); swatch.Content=""; swatch.Width=34; swatch.Height=32; swatch.MinHeight=32; swatch.Padding=new(0); swatch.ToolTip=hex; swatches.Children.Add(swatch);
        }
        advanced.Children.Add(Text("Tile color",13)); advanced.Children.Add(swatches);
        // Less-used appearance controls follow the everyday tile actions.
        var tileActions = Row();
        tileActions.Children.Add(Button(tile.Kind == TileKind.Folder ? "Turn into a speaking tile" : "Turn into a folder", () =>
        {
            if (tile.Kind == TileKind.Folder)
            {
                if (!Confirm("Change this folder tile to a spoken phrase? Choices only reachable through this tile will be removed. Shared folders and this tile's position will be preserved.")) return;
                Editor.ConvertToPhrase(VM.Document!.Profile,tile);
                if (!VM.Document.Profile.Folders.Any(f=>f.Id==VM.Navigator!.FolderId)) VM.Navigator=new(VM.Document.Profile);
            }
            else { var f = Editor.ConvertToFolder(VM.Document!.Profile, tile); VM.Navigator!.Open(f.Id); VM.SelectedTile = null; }
            VM.MarkDirty(); VM.Refresh();
        }));
        if (tile.Kind == TileKind.Folder)
        {
            var combo = new ComboBox { ItemsSource = VM.Document!.Profile.Folders, SelectedItem = VM.Document.Profile.Folders.Single(f => f.Id == tile.TargetFolderId) };
            AutomationProperties.SetName(combo, "Target folder"); advanced.Children.Add(Text("Target folder")); advanced.Children.Add(combo);
            combo.SelectionChanged += (_, _) => { if (rendering || combo.SelectedItem is not Folder f) return; Run(() => { var old = tile.TargetFolderId; tile.TargetFolderId = f.Id; var errors = ProfileValidator.Validate(VM.Document.Profile); if (errors.Count > 0) { tile.TargetFolderId = old; VM.Refresh(); throw new InvalidOperationException(string.Join("\n", errors)); } VM.MarkDirty(); VM.Refresh(); }); };
        }
        Field(advanced, "Background (#RRGGBB)", tile.Background, s => { if (ValidColor(s)) { tile.Background = s; VM.MarkDirty(); } }, 7);
        Field(advanced, "Text color (#RRGGBB)", tile.Foreground, s => { if (ValidColor(s)) { tile.Foreground = s; VM.MarkDirty(); } }, 7);
        advanced.Children.Add(Button("Move / reorder tile", () => MoveTile(tile)));
        advanced.Children.Add(Button("Duplicate tile", () => { var copy = ProfileJson.Clone(tile); copy.Id = ProfileJson.Id(); Editor.AddTile(VM.Document!.Profile, VM.Navigator!.Folder, copy); VM.SelectedTile = copy; VM.MarkDirty(); VM.Refresh(); }));
        tileActions.Children.Add(Button("Delete tile", () => { if (Confirm("Delete this tile and any folders only reachable through it? Other tile positions will stay in place.")) { Editor.DeleteTile(VM.Document!.Profile, tile.Id); if (!VM.Document.Profile.Folders.Any(f => f.Id == VM.Navigator!.FolderId)) VM.Navigator = ResetNavigator(); VM.SelectedTile = null; VM.MarkDirty(); VM.Refresh(); } }));
        p.Children.Add(tileActions);
        p.Children.Add(new Expander { Header = "More tile options", Content = advanced, Margin = new(0,18,0,12) });
        var warnings = new List<string>();
        if (PreviewLayout.LabelClips(tile.Label,VM.Target)) warnings.Add("Label exceeds the two-line preview area. Shorten it or check both display targets.");
        if (tile.ImageAssetId is null) warnings.Add("No photograph or symbol assigned.");
        if (PreviewLayout.Contrast(tile.Foreground, tile.Background) < 4.5) warnings.Add("Low text contrast (below 4.5:1). Choose darker text or a lighter background.");
        if (tile.AudioAssetId is not null) warnings.Add("The selected board voice speaks these words. With no board voice selected, the original watch recording is used. Check the words before sending.");
        if (tile.Kind == TileKind.Phrase && string.IsNullOrWhiteSpace(tile.Phrase)) warnings.Add("Spoken phrase is empty.");
        p.Children.Add(Text(string.Join("\n", warnings), 12)); return p;
    }
    private Navigator ResetNavigator() => new(VM.Document!.Profile);
    private static bool ValidColor(string s) => System.Text.RegularExpressions.Regex.IsMatch(s, "^#[0-9a-fA-F]{6}$");
    private void MoveTile(Tile tile)
    {
        var window = Dialog("Move a communication tile", 460, 390);
        var p = Stack(Text("Choose a destination. An occupied slot swaps with the source; no other choices move."));
        var folder = new ComboBox { ItemsSource = VM.Document!.Profile.Folders, SelectedItem = VM.Navigator!.Folder }; p.Children.Add(folder);
        var page = new TextBox { Text = "1" }; var slot = new TextBox { Text = "1" };
        p.Children.Add(Text("Page number")); p.Children.Add(page); p.Children.Add(Text("Slot (1–4, left-to-right then down)")); p.Children.Add(slot);
        p.Children.Add(Button("Move tile", () => { Editor.Move(VM.Document.Profile, tile.Id, (Folder)folder.SelectedItem, int.Parse(page.Text) - 1, int.Parse(slot.Text) - 1); VM.MarkDirty(); window.DialogResult = true; VM.Refresh(); }));
        window.Content = p; window.ShowDialog();
    }
    private UIElement Watch()
    {
        if (VM.Document is null) return NeedProfile();
        return Stack(Preview(),NavigationControls(),Button("Stop speech",VM.StopSpeech),Primary("Ready? Send to watch",()=>Go("Device & Sync")));
    }
    private UIElement Photos()
    {
        if (VM.Document is null) return NeedProfile();
        var p = Stack(Button("Done — back to my board",()=>Go("Communication Editor")),Text(VM.SelectedTile is null ? "Choose the picture you want to change." : $"Picture for: {VM.SelectedTile.Label}", 20));
        var tilePicker=new ComboBox { ItemsSource=VM.Document.Profile.Tiles, SelectedItem=VM.SelectedTile, DisplayMemberPath="Label", IsTextSearchEnabled=true };
        AutomationProperties.SetName(tilePicker,"Communication tile for this picture"); p.Children.Add(tilePicker);
        tilePicker.SelectionChanged += (_,_)=>{if(!rendering && tilePicker.SelectedItem is Tile chosen){VM.SelectedTile=chosen;VM.Refresh();}};
        p.Children.Add(Row(Button("Import photograph", () =>
        {
            var dialog = new OpenFileDialog { Filter = "Photographs|*.png;*.jpg;*.jpeg" };
            if (dialog.ShowDialog(this) == true) { var a = ImageService.Import(VM.Document, dialog.FileName); if (VM.SelectedTile is not null) { VM.SelectedTile.ImageAssetId = a.Id; VM.SelectedTile.Crop = new(); } VM.MarkDirty(); VM.Refresh(); }
        }), Button("Remove unused images", () =>
        {
            var used = VM.Document.Profile.Tiles.SelectMany(t => new[] { t.ImageAssetId, t.AudioAssetId }).Append(VM.Document.Profile.PictureAssetId).OfType<string>().ToHashSet();
            var unused = VM.Document.Profile.Assets.Where(a => !used.Contains(a.Id)).ToList();
            if (unused.Count > 0 && Confirm($"Remove {unused.Count} unused assets from this profile?")) { foreach (var a in unused) { VM.Document.Profile.Assets.Remove(a); VM.Document.AssetBytes.Remove(a.Id); } VM.MarkDirty(); VM.Refresh(); }
        })));
        var gallery = new WrapPanel();
        foreach (var asset in VM.Document.Profile.Assets.Where(a => a.MediaType.StartsWith("image/", StringComparison.Ordinal)))
        {
            var b = Button("Use image", () => { if (VM.SelectedTile is null) throw new InvalidOperationException("Select a communication tile first."); VM.SelectedTile.ImageAssetId = asset.Id; VM.SelectedTile.Crop = new(); VM.MarkDirty(); VM.Refresh(); });
            b.Content = new Image { Source = ImageService.Optimized(VM.Document.AssetBytes[asset.Id], new(), 96), Width = 96, Height = 96 }; b.ToolTip = $"{asset.Source}\n{asset.Author}\n{asset.License}"; gallery.Children.Add(b);
        }
        p.Children.Add(new Expander { Header=$"Pictures already in this profile ({gallery.Children.Count})", Content=gallery, Margin=new(0,8,0,16) });
        var catalog = SymbolLibrary.Catalog();
        var portraitCount=catalog.Count(s=>s.Category=="Current illustrated portraits");
        p.Children.Add(Text("Picture library", 20));
        var search = new TextBox { Text=pictureSearch, MaxLength = 80, ToolTip = "Search pictures by name" }; AutomationProperties.SetName(search,"Search picture library"); p.Children.Add(Text("Search pictures")); p.Children.Add(search);
        var categories = new ComboBox { ItemsSource = new[] { "All categories" }.Concat(catalog.Select(s=>s.Category).Distinct()), SelectedItem=pictureCategory }; AutomationProperties.SetName(categories,"Picture category"); p.Children.Add(categories);
        var matchCount=Text("",12); p.Children.Add(matchCount);
        var symbols = new WrapPanel();
        void PopulateSymbols()
        {
            symbols.Children.Clear();
            foreach (var symbol in catalog.Where(s => s.Label.Contains(search.Text,StringComparison.OrdinalIgnoreCase) && (categories.SelectedIndex == 0 || s.Category == categories.SelectedItem as string)))
            {
                var button = Button(symbol.Label, () => { if (VM.SelectedTile is null) throw new InvalidOperationException("Select a tile in Communication Editor first."); VM.SelectedTile.ImageAssetId = SymbolLibrary.Add(VM.Document, symbol).Id; VM.SelectedTile.Crop = new(); VM.MarkDirty(); VM.Refresh(); });
                button.Width=128; button.ToolTip=symbol.Attribution;
                button.Content = Stack(new Image { Source = SymbolLibrary.Thumbnail(symbol), Width = 72, Height = 72 }, Text(symbol.Label, 13)); symbols.Children.Add(button);
            }
            matchCount.Text=$"{symbols.Children.Count} pictures shown";
        }
        PopulateSymbols(); search.TextChanged += (_,_) => {pictureSearch=search.Text;PopulateSymbols();}; categories.SelectionChanged += (_,_) => {pictureCategory=categories.SelectedItem as string ?? "All categories";PopulateSymbols();};
        p.Children.Add(new ScrollViewer { Content=symbols, MaxHeight=360, VerticalScrollBarVisibility=ScrollBarVisibility.Auto, HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled });
        var tile = VM.SelectedTile;
        if (tile?.ImageAssetId is not null)
        {
            var details = Stack();
            p.Children.Add(new Expander { Header = "Adjust picture and image details", Content = details, Margin = new(0,16,0,12) });
            var bytes = VM.Document.AssetBytes[tile.ImageAssetId];
            var original = new Image { Source = ImageService.Decode(bytes), Width = 250, Height = 250, Stretch = Stretch.Uniform };
            var optimized = new Image { Source = ImageService.Optimized(bytes, tile.Crop, VM.Target.Width == 410 ? 140 : 82), Width = 180, Height = 180, Stretch = Stretch.Uniform };
            details.Children.Add(Row(Stack(Text("Original photograph"), original), Stack(Text("Device-sized crop (enlarged)"), optimized)));
            void UpdateCrop() { optimized.Source = ImageService.Optimized(bytes, tile.Crop, VM.Target.Width == 410 ? 140 : 82); VM.MarkDirty(); }
            Slider Slider(string title, double value, double min, double max, Action<double> change)
            { details.Children.Add(Text(title)); var slider = new Slider { Minimum = min, Maximum = max, Value = value, Width = 380, HorizontalAlignment = HorizontalAlignment.Left, TickFrequency = .05, SmallChange = .01, Margin = new(0, 0, 0, 16) }; AutomationProperties.SetName(slider, title); slider.ValueChanged += (_, _) => { if (!rendering) Run(() => { change(slider.Value); UpdateCrop(); }); }; details.Children.Add(slider); return slider; }
            Slider("Zoom (1 = full crop)", 1 / tile.Crop.Size, 1, 5, value => tile.Crop.Size = 1 / value);
            Slider("Horizontal position", tile.Crop.X, 0, 1, value => tile.Crop.X = value);
            Slider("Vertical position", tile.Crop.Y, 0, 1, value => tile.Crop.Y = value);
            details.Children.Add(Button("Remove image from tile", () => { tile.ImageAssetId = null; VM.MarkDirty(); VM.Refresh(); }));
            var metadata = VM.Document.Profile.Assets.Single(a => a.Id == tile.ImageAssetId);
            Field(details, "Source", metadata.Source, s => { metadata.Source = s; VM.MarkDirty(); }, 300);
            Field(details, "Author", metadata.Author, s => { metadata.Author = s; VM.MarkDirty(); }, 300);
            Field(details, "License / permission", metadata.License, s => { metadata.License = s; VM.MarkDirty(); }, 300);
            Field(details, "Attribution", metadata.Attribution, s => { metadata.Attribution = s; VM.MarkDirty(); }, 300);
        }
        p.Children.Add(Text("PNG/JPEG only, up to 20 MiB and 24 megapixels. Originals are preserved, including any original metadata; derived PNG previews omit it. No image uploads. Bundled illustrations are original PlayLink work under GPL-3.0, with source and attribution retained in exports; they are trial illustrations, not validated AAC symbols.")); return p;
    }
    private UIElement Voice()
    {
        if (VM.Document is null) return NeedProfile();
        var prefs = VM.Document.Profile.Voice; var p = Stack(BoardVoiceControls());
        void Slider(string title, int initial, int min, int max, Action<int> set) { p.Children.Add(Text(title)); var slider = new Slider { Minimum = min, Maximum = max, Value = initial, TickFrequency = 1, IsSnapToTickEnabled = true, Width = 350, HorizontalAlignment = HorizontalAlignment.Left, Margin = new(0, 0, 0, 15) }; AutomationProperties.SetName(slider, title); slider.ValueChanged += (_, _) => { if (!rendering) { set((int)slider.Value); VM.MarkDirty(); } }; p.Children.Add(slider); }
        Slider("Speaking rate", prefs.Rate, -10, 10, n => prefs.Rate = n); Slider("Preview volume", prefs.Volume, 0, 100, n => prefs.Volume = n);
        p.Children.Add(Button("Stop speech", VM.StopSpeech));
        p.Children.Add(Text("Preview speech is generated when played. Send board to PlayLink creates WAV recordings using this voice and speaking rate. Watch volume is adjusted on the watch. Pitch and microphone recording are not available. Choosing a new phrase stops the previous preview."));
        foreach (var tile in VM.Document.Profile.Tiles.Where(t => t.Kind == TileKind.Phrase))
        {
            var row = Stack(Text(tile.Label, 18)); Field(row, "Spoken phrase", tile.Phrase, s => { tile.Phrase = s; tile.AudioAssetId = null; VM.MarkDirty(); }, 500); row.Children.Add(Button("Preview phrase", () => VM.SpeakTile(tile))); p.Children.Add(Card(row));
        }
        return p;
    }
    private UIElement Backups()
    {
        var p = Stack(Text("Exports and backups may contain personal photographs and speech assets. They are not encrypted or uploaded."), Row(Button("Import / restore exported profile", Import), Button("Open local storage folder", OpenStorage)));
        if (VM.Document is null) { p.Children.Add(NeedProfile()); return p; }
        p.Children.Add(Row(Button("Export complete profile", Export), Button("Create backup", () => { VM.Save(); VM.Store.Backup(VM.Document); VM.SetStatus("Backup created locally."); Render(); }), Button("Duplicate before editing", VM.Duplicate)));
        foreach (var backup in VM.Store.Backups(VM.Document.Profile.Id))
            p.Children.Add(Card(Stack(Text(backup.ToString()), Row(Button("Restore revision", () => { if (Confirm("Restore this backup? A backup of the current in-memory profile will be created first.")) { VM.Adopt(VM.Store.Restore(backup, VM.Document)); VM.SetStatus("Backup restored as a new revision."); } }), Button("Delete backup", () => { if (Confirm("Permanently delete this local backup? This does not erase device data.")) { VM.Store.DeleteBackup(backup); Render(); } })))));
        return p;
    }
    private UIElement Devices()
    {
        if(VM.Document is null)return NeedProfile();
        return Card(Stack(Text(VM.Document.Profile.DisplayName,28),Text("1. Connect your watch with its USB cable.\n2. Send your board. We'll prepare the pictures and speech for you."),Primary("Send to watch",OpenBoardSync),Text("This replaces the board on the watch. Your saved board stays on this computer.",13),new Expander {Header="First time connecting this watch?",Margin=new(0,20,0,0),Content=Stack(Text("Install PlayLink on a new watch before sending a board."),Button("Set up my watch",OpenFirmwareSetup))}));
    }

    private void Simulate(bool fail)
    {
        if (VM.Document is null) return;
        var package = new SimulationCompiler().Compile(VM.Document, VM.Simulation.Capabilities);
        if (!Confirm($"SIMULATION ONLY: replace simulated revision {VM.Simulation.Active?.Revision.ToString() ?? "none"} with revision {package.Revision}? No physical hardware is involved.")) return;
        try { VM.Simulation.Synchronize(package, fail); VM.SetStatus($"SIMULATION ONLY: revision {package.Revision} activated in memory."); }
        catch (IOException ex) { VM.SetStatus(ex.Message); }
        Render();
    }
    private UIElement Settings()
    {
        var grid=new Grid();grid.ColumnDefinitions.Add(new(){Width=new(330)});grid.ColumnDefinitions.Add(new(){Width=new(1,GridUnitType.Star)});
        grid.Children.Add(Card(VisionControls()));
        var preview=Card(Stack(Text("Preview",20),VM.Document is null?Text("Open a board to preview its pictures."):Preview()));Grid.SetColumn(preview,1);grid.Children.Add(preview);
        return Stack(grid,new Expander {Header="Watch and advanced settings",Content=Stack(Card(DeviceDisplayControls()),Card(PreviewControls()),Button("Open local storage folder",OpenStorage))});
    }
    private void OpenBoardImport() => ImportBoardFromWatch(null);
    internal void ImportBoardFromWatch(string? testPort) {
        if(!CanLeave())return;
        var window=new BoardImportWindow(this,VM.Store.Root);
        if(testPort is not null)window.Loaded+=async(_,_)=>{try{await window.ImportForSmoke(testPort);}catch(Exception e){VM.SetStatus(e.Message);window.Close();}};
        if(window.ShowDialog()!=true || window.Imported is not { } imported)return;
        Run(()=>{VM.Store.Save(imported.Document);VM.Display.TileCount=imported.Layout;VM.Display.Save(VM.Store.Root);VM.Target=window.Model?.Contains("amoled")==true?PreviewTarget.Amoled:PreviewTarget.Lcd;VM.Adopt(imported.Document);Go("Communication Editor");VM.SetStatus("Imported into a new profile. The watch is unchanged until you send your edits.");});
    }
    private void OpenBoardSync() { if(VM.Document is null)return;VM.Save();new BoardSyncWindow(this,VM.Document,VM.Store.Root,VM.Display.TileCount,(int)VM.Display.EffectiveTiles).ShowDialog(); }
    private void OpenFirmwareSetup() => new FirmwareSetupWindow(this,VM.Store.Root).ShowDialog();

    private void OpenGuide()

    {

        var path=Path.Combine(AppContext.BaseDirectory,"Assets","Guide","PlayLink-Studio-Quick-Guide.pdf");

        if (!File.Exists(path)) throw new IOException("The guide was not found. Keep the complete published app folder together.");

        Process.Start(new ProcessStartInfo(path) { UseShellExecute=true });

    }

    private void OpenStorage() => Process.Start(new ProcessStartInfo("explorer.exe", VM.Store.Root) { UseShellExecute = true });

    private UIElement Help() => Stack(Button("How to use PlayLink (PDF)",OpenGuide),Card(Stack(Text("Built to Empower.", 26), Text("PlayLink helps you personalize a picture-based communication device for someone you care about."), Text("PlayLink is an experimental communication prototype currently under development. It is not a replacement for professional AAC evaluation or an established communication system. Prototype devices should only be used within their approved testing conditions."))),
        Card(Stack(Text("Your photographs and privacy", 20), Text($"Profiles and original images: {VM.Store.Root}\nBackups: the Backups folder inside local storage.\nGenerated audio: stored locally in GeneratedAudio. Prepared watch boards: DeviceBoards.\nExports: unencrypted ZIP-based .playlink files you choose to save.\nMicrophone recording: unavailable.\nDelete a profile from Profiles, and delete unwanted backups from Backup & Restore. This is ordinary file deletion, not secure erasure."))),
        Card(Stack(Text("Before reassigning a physical device", 20), Text("Deleting a computer profile does not wipe a watch. Device wipe and reassignment tools have not been implemented or verified. Follow a separately verified firmware recovery procedure before reassigning a personalized device."))),
        Card(Stack(Text("Hardware verification still required", 20), Text("Battery runtime, charging behavior, enclosure safety, strap retention, audio output and long-duration reliability require physical testing. AMOLED support is unqualified. Desktop preview does not establish child-wearable safety, clinical effectiveness or certification."))),
        Text("The Ryann Project Of Florida Inc. · GPL-3.0 · Studio 0.1.0\nCtrl+S saves the current profile. Tab moves through controls. Folder and phrase labels can differ from spoken text."));
    private Window Dialog(string title, int width, int height) => new() { Owner = this, Title = title, Width = width, Height = height, WindowStartupLocation = WindowStartupLocation.CenterOwner, Padding = new(22), ResizeMode = ResizeMode.CanResize };
    private string? Ask(string title, string initial)
    {
        var dialog = Dialog(title, 450, 220); var input = new TextBox { Text = initial, MaxLength = 80 }; AutomationProperties.SetName(input, title);
        dialog.Content = Stack(input, Button("Continue", () => { if (string.IsNullOrWhiteSpace(input.Text)) throw new InvalidOperationException("Enter a name."); dialog.DialogResult = true; }));
        return dialog.ShowDialog() == true ? input.Text.Trim() : null;
    }
}

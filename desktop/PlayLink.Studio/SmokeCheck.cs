using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Automation;
using PlayLink.Core;
using PlayLink.Profiles;
using PlayLink.Rendering;

namespace PlayLink.Studio;

internal static class SmokeCheck
{
    public static void Run(MainWindow window, StudioViewModel vm, string[] args)
    {
        var i = Array.IndexOf(args, "--smoke-output");
        var output = i >= 0 && i + 1 < args.Length ? args[i + 1] : Path.Combine(vm.Store.Root, "Smoke");
        Directory.CreateDirectory(output);
        try
        {
            window.UpdateLayout();
            void FamilyCapture(string name) {
                window.Dispatcher.Invoke(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);window.UpdateLayout();
                var frame=new RenderTargetBitmap((int)window.ActualWidth,(int)window.ActualHeight,96,96,PixelFormats.Pbgra32);
                frame.Render(window);File.WriteAllBytes(Path.Combine(output,name+".png"),ImageService.Png(frame));
            }
            FamilyCapture("Family-welcome");
            vm.Create("Fictional studio smoke profile", "en-US", false);
            window.Go("Communication Editor"); window.UpdateLayout();
            var voicePicker = Find<ComboBox>(window).Single(x => AutomationProperties.GetName(x) == "Voice for this board");
            var testVoice = vm.Speech!.Voices.Last();
            voicePicker.SelectedValue = testVoice;
            if (vm.Document!.Profile.Voice.Name != testVoice || !vm.Dirty) throw new InvalidOperationException("Board voice selection did not update the board.");
            vm.Save(); vm.Open(vm.Document.Profile.Id);
            if (vm.Document!.Profile.Voice.Name != testVoice) throw new InvalidOperationException("Board voice was not saved.");
            var doc=vm.Document!;
            var originalId=doc.Profile.Id;
            var folder=Editor.AddFolder(doc.Profile,doc.Profile.Folders[0],"Smoke nested folder");
            for(var n=0;n<6;n++) Editor.AddTile(doc.Profile,folder,new(){Label="Fictional choice "+n,Phrase="Test phrase "+n});
            var tile=doc.Profile.Tiles.Last();
            var symbol=SymbolLibrary.Catalog().First(s=>s.Category=="Fruit");
            tile.ImageAssetId=SymbolLibrary.Add(doc,symbol).Id; tile.Crop=new(){Size=.5,X=.8,Y=.2};
            Editor.Move(doc.Profile,tile.Id,folder,0,0);
            vm.MarkDirty(); vm.Save(); var backup=vm.Store.Backup(doc);
            doc.Profile.DisplayName="Changed smoke name"; vm.MarkDirty(); vm.Save();
            vm.Adopt(vm.Store.Restore(backup,doc)); vm.Open(originalId);
            var exported=Path.Combine(output,"fictional-smoke.playlink"); File.WriteAllBytes(exported,ProfileArchive.Write(vm.Document!));
            var imported=vm.Store.Import(exported); ImageService.ValidateImages(imported);
            if(imported.Profile.Id==originalId) throw new InvalidOperationException("Import overwrote the source ID.");
            vm.SelectedTile=vm.Document!.Profile.Tiles.Last();
            vm.Navigator!.Open(folder.Id);
            if(SymbolLibrary.Catalog().Count!=411) throw new InvalidOperationException("The complete 400-picture library and 11 portraits were not published.");
            window.Go("Photos & Symbols"); window.UpdateLayout();
            IEnumerable<T> Find<T>(DependencyObject parent) where T:DependencyObject
            {
                for(var index=0;index<VisualTreeHelper.GetChildrenCount(parent);index++)
                { var child=VisualTreeHelper.GetChild(parent,index); if(child is T match) yield return match; foreach(var nested in Find<T>(child)) yield return nested; }
            }
            Find<TextBox>(window).Single(x=>AutomationProperties.GetName(x)=="Search picture library").Text="Carrot";
            Find<ComboBox>(window).Single(x=>AutomationProperties.GetName(x)=="Picture category").SelectedItem="Vegetables";
            window.UpdateLayout();
            Find<Button>(window).Single(x=>AutomationProperties.GetName(x)=="Carrot").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.UpdateLayout();
            var retainedSearch=Find<TextBox>(window).Single(x=>AutomationProperties.GetName(x)=="Search picture library");
            if(retainedSearch.Text!="Carrot" || (string?)Find<ComboBox>(window).Single(x=>AutomationProperties.GetName(x)=="Picture category").SelectedItem!="Vegetables") throw new InvalidOperationException("Picture selection lost the search or category filter.");
            retainedSearch.Text=""; Find<ComboBox>(window).Single(x=>AutomationProperties.GetName(x)=="Picture category").SelectedItem="All categories"; vm.Save();
            foreach (var section in StudioViewModel.Sections)
            {
                window.Go(section); window.UpdateLayout();
                var bitmap = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(window); var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var stream = File.Create(Path.Combine(output, section.Replace(" & ", "-").Replace(' ', '-') + ".png")); encoder.Save(stream);
            }
            vm.Target=PreviewTarget.Amoled; vm.CommunicationMode=true; window.Go("Watch Preview"); window.UpdateLayout();
            var amoled=new RenderTargetBitmap((int)window.ActualWidth,(int)window.ActualHeight,96,96,PixelFormats.Pbgra32); amoled.Render(window); File.WriteAllBytes(Path.Combine(output,"AMOLED-preview.png"),ImageService.Png(amoled));
            var beforeDisplay=System.Text.Json.JsonSerializer.Serialize(vm.Document!.Profile,ProfileJson.Options);
            var originalAssets=vm.Document.AssetBytes.ToDictionary(x=>x.Key,x=>ProfileArchive.Hash(x.Value));
            void Capture(string name)
            {
                window.Dispatcher.Invoke(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle); window.UpdateLayout(); var frame=new RenderTargetBitmap((int)window.ActualWidth,(int)window.ActualHeight,96,96,PixelFormats.Pbgra32);
                frame.Render(window); File.WriteAllBytes(Path.Combine(output,name+".png"),ImageService.Png(frame));
            }
            vm.Target=PreviewTarget.Lcd;
            window.Go("Communication Editor");window.UpdateLayout();
            void OpenBoardOptions() { Find<Expander>(window).Single(x=>(string?)x.Header=="Board options").IsExpanded=true;window.UpdateLayout(); }
            foreach(var count in new[]{1,4,6}) {
                OpenBoardOptions();
                Find<Button>(window).Single(x=>AutomationProperties.GetName(x)==$"{count} tile{(count==1?"":"s")}").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Capture("Layout-"+count);
                vm.Display.LargeLabels=true;window.Render();Capture("Layout-large-"+count);
                vm.Display.LargeLabels=false;window.Render();window.UpdateLayout();
                if(vm.Navigator!.Tiles.Length!=count || DisplayPreferences.Load(vm.Store.Root).TileCount!=count)throw new InvalidOperationException("Layout selection did not persist.");
            }
            OpenBoardOptions();Find<Button>(window).Single(x=>AutomationProperties.GetName(x)=="4 tiles").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var retired=new DisplayPreferences { Tiles=(TileView)4,Images=ImageAppearance.Grayscale,HighContrast=true,LargeLabels=true };
            retired.Save(vm.Store.Root);
            var migrated=DisplayPreferences.Load(vm.Store.Root);
            if(migrated.Tiles!=TileView.Original || migrated.HighContrast || migrated.Images!=ImageAppearance.Original || !migrated.LargeLabels)
                throw new InvalidOperationException("Retired grayscale preference did not migrate safely.");
            vm.Display.Save(vm.Store.Root);
            window.Go("Settings"); window.UpdateLayout();
            Find<Button>(window).Single(x=>AutomationProperties.GetName(x)=="High contrast").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); window.UpdateLayout();
            var large=Find<CheckBox>(window).Single(x=>(string?)x.Content=="Larger, bold tile labels");
            large.IsChecked=true; large.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); window.UpdateLayout();
            var viewNames=new[]{"Original","High contrast","White on black","Yellow on black"};
            foreach(var mode in Enum.GetValues<TileView>())
            {
                window.Go("Settings");window.UpdateLayout();
                Find<Button>(window).Single(x=>AutomationProperties.GetName(x)==viewNames[(int)mode]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Capture("Display-"+mode);
                window.Go("Communication Editor"); Capture("Vision-"+mode);
                if(DisplayPreferences.Load(vm.Store.Root).Tiles!=mode)throw new InvalidOperationException("Tile preset did not persist.");
            }
            var savedDisplay=DisplayPreferences.Load(vm.Store.Root);
            if(!savedDisplay.HighContrast || !savedDisplay.LargeLabels || savedDisplay.Images!=ImageAppearance.YellowOnBlack) throw new InvalidOperationException("Display preferences did not persist.");
            if(beforeDisplay!=System.Text.Json.JsonSerializer.Serialize(vm.Document!.Profile,ProfileJson.Options) || originalAssets.Any(x=>ProfileArchive.Hash(vm.Document.AssetBytes[x.Key])!=x.Value) || vm.Dirty) throw new InvalidOperationException("Vision options changed the saved profile or original images.");
            window.Width=960; Capture("Vision-narrow"); window.Width=1440;
            window.Go("Settings"); window.UpdateLayout(); Find<Button>(window).Single(x=>AutomationProperties.GetName(x)=="Reset display to original").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var reset=DisplayPreferences.Load(vm.Store.Root);
            if(reset.Tiles!=TileView.Original || reset.HighContrast || reset.LargeLabels || reset.Images!=ImageAppearance.Original) throw new InvalidOperationException("Reset did not restore the original view.");
            window.Go("Communication Editor"); Capture("Reference-editor");
            vm.Create("Practice board", "en-US", false); vm.Target=PreviewTarget.Lcd;
            var guideTile=vm.Document!.Profile.Tiles.First(x=>x.Label=="Water");
            var guideFolder=vm.Document.Profile.Folders.Single(x=>x.Pages.Any(pg=>pg.Slots.Contains(guideTile.Id)));
            vm.Navigator!.Open(guideFolder.Id); vm.SelectedTile=guideTile;
            window.Go("Communication Editor"); window.Render(); Capture("Guide-edit");
            window.Width=960;window.Height=700;Capture("Family-edit-small");window.Width=1180;window.Height=860;
            window.Go("Device & Sync");Capture("Family-send");
            window.Go("Photos & Symbols"); Capture("Guide-pictures");
            window.Go("Settings"); Capture("Guide-vision");
            window.Go("Dashboard"); Capture("Guide-home");
            window.Go("Settings"); window.UpdateLayout();
            Find<Expander>(window).Single(x=>(string?)x.Header=="Watch and advanced settings").IsExpanded=true;window.UpdateLayout();
            var deviceContrast=Find<CheckBox>(window).Single(x=>(string?)x.Content=="High contrast on the PlayLink itself");
            deviceContrast.IsChecked=true; deviceContrast.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            if(!DisplayPreferences.Load(vm.Store.Root).DeviceHighContrast || vm.Display.HighContrast || vm.Dirty) throw new InvalidOperationException("Device contrast must persist independently of the app preview and profile.");
            File.WriteAllBytes(Path.Combine(output,"display-on.json"),PlayLink.Devices.DeviceDisplayConfiguration.Export(true));
            File.WriteAllBytes(Path.Combine(output,"display-off.json"),PlayLink.Devices.DeviceDisplayConfiguration.Export(false));
            window.Go("Device & Sync"); Capture("Device-screen-settings");
            var personal=StarterProfiles.Create("Speech transfer test",true);
            var home=personal.Profile.Folders.Single();
            Editor.AddTile(personal.Profile,home,new(){Label="Water",Phrase="Can I have water please?"});
            Editor.AddTile(personal.Profile,home,new(){Label="Hello",Phrase="Hello, I want to play."});
            personal.Profile.Tiles[0].ImageAssetId=SymbolLibrary.Add(personal,SymbolLibrary.Catalog().First(x=>x.Label=="Carrot")).Id;
            var masterBefore=System.Text.Json.JsonSerializer.Serialize(personal.Profile,ProfileJson.Options);
            var boardBytes=WatchPackage.Build(personal,6,0,(text,voice)=>{
                var wav=PlayLink.Audio.WaveGenerator.Generate(text,voice,CancellationToken.None);
                File.WriteAllBytes(Path.Combine(output,text.StartsWith("Can")?"water.wav":"hello.wav"),wav);return wav;
            });
            File.WriteAllBytes(Path.Combine(output,"personalized.plboard"),boardBytes);
            if(masterBefore!=System.Text.Json.JsonSerializer.Serialize(personal.Profile,ProfileJson.Options))throw new InvalidOperationException("Board generation mutated the master profile.");
            File.WriteAllText(Path.Combine(output, "result.txt"), "PASS: launched release WPF; created, edited, moved and saved fictional vocabulary; assigned/cropped a library picture; saved/reopened; backup/restored; exported/imported with assets; verified all 411 library entries, search/category filtering and selection with retained filters; rendered all ten navigation sections and AMOLED preview. Verified 1/4/6 layout selection and persistence, larger layout labels; high contrast, larger labels, all four tile presets and transformed pictures, persisted preferences, original asset/profile preservation, reset and narrow editor rendering. Verified independent device high-contrast selection and generated both microSD configurations. Verified board voice selection and save/reopen persistence. Generated two actual Windows-voice WAVs and a personalized image/speech package, preserving the master profile. No audible speech or physical hardware exercised. Keyboard/display scaling require manual review.");
            Application.Current.Shutdown(0);
        }
        catch (Exception ex) { File.WriteAllText(Path.Combine(output, "result.txt"), "FAIL: " + ex); Application.Current.Shutdown(1); }
    }
}

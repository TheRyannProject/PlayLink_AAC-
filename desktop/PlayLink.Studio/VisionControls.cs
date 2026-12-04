using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using PlayLink.Rendering;

namespace PlayLink.Studio;

public partial class MainWindow
{
    private bool visionOptionsOpen;
    private void ApplyDisplayTheme()
    {
        var high=VM.Display.HighContrast;
        var colors=new Dictionary<string,string> {
            ["Ink"]=high ? "#000000" : "#20354A", ["CanvasBrush"]=high ? "#FFFFFF" : "#F5F7FA",
            ["SurfaceBrush"]="#FFFFFF", ["SidebarBrush"]=high ? "#FFFFFF" : "#E7EDF4",
            ["LineBrush"]=high ? "#000000" : "#D5DEE7", ["SelectedBrush"]=high ? "#FFE000" : "#D0E2F6",
            ["HeaderBrush"]=high ? "#000000" : "#172B42", ["ButtonBrush"]=high ? "#FFFFFF" : "#E1EBF5"
        };
        foreach(var (name,color) in colors) Application.Current.Resources[name]=new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        ContrastToggle.IsChecked=high;
    }
    private void ChangeDisplay(Action change)
    {
        var oldCount=VM.Display.TileCount; var oldTiles=VM.Display.Tiles; var oldHigh=VM.Display.HighContrast; var oldLarge=VM.Display.LargeLabels; var oldImages=VM.Display.Images;
        try { change(); VM.Display.Save(VM.Store.Root); }
        catch { VM.Display.TileCount=oldCount; VM.Display.Tiles=oldTiles; VM.Display.HighContrast=oldHigh; VM.Display.LargeLabels=oldLarge; VM.Display.Images=oldImages; throw; }
        finally { ApplyDisplayTheme(); }
        VM.SetStatus("Display saved.");
        Render();
    }
    private void ToggleContrast(object sender,RoutedEventArgs e) => Run(()=>ChangeDisplay(()=>VM.Display.HighContrast=ContrastToggle.IsChecked==true));
    private Expander VisionPanel()
    {
        var panel=new Expander { Header="Vision display options", Content=VisionControls(), IsExpanded=visionOptionsOpen, Margin=new(0,12,0,0) };
        panel.Expanded+=(_,_)=>visionOptionsOpen=true; panel.Collapsed+=(_,_)=>visionOptionsOpen=false; return panel;
    }
    private void OpenDisplay(object sender,RoutedEventArgs e) => Go("Settings");
    private void ChooseView(TileView view) => ChangeDisplay(()=> {
        VM.Display.Tiles=view; VM.Display.HighContrast=view!=TileView.Original;
        VM.Display.Images=view switch { TileView.HighContrast=>ImageAppearance.StrongerColors, TileView.WhiteOnBlack=>ImageAppearance.InvertedGrayscale, TileView.YellowOnBlack=>ImageAppearance.YellowOnBlack, _=>ImageAppearance.Original };
    });
    private (Brush Background,Brush Foreground) TileColors(string background,string foreground)
    {
        var view=VM.Display.EffectiveTiles;
        return view switch {
            TileView.WhiteOnBlack=>(Brushes.Black,Brushes.White),
            TileView.YellowOnBlack=>(Brushes.Black,Brushes.Yellow),
            TileView.HighContrast=>(Brushes.White,Brushes.Black),
            _=>(new SolidColorBrush((Color)ColorConverter.ConvertFromString(background)),new SolidColorBrush((Color)ColorConverter.ConvertFromString(foreground)))
        };
    }
    private ImageAppearance TileImages() => VM.Display.EffectiveTiles switch {
        TileView.WhiteOnBlack=>ImageAppearance.InvertedGrayscale, TileView.YellowOnBlack=>ImageAppearance.YellowOnBlack,
        TileView.HighContrast when VM.Display.Images==ImageAppearance.Original=>ImageAppearance.StrongerColors,
        _=>VM.Display.Images
    };
    private UIElement VisionControls()
    {
        var p=Stack(Text("Tile appearance",20));
        var labels=new[]{"Original","High contrast","White on black","Yellow on black"};
        foreach(var view in Enum.GetValues<TileView>()) {
            var selected=VM.Display.EffectiveTiles==view;
            var choice=Button(labels[(int)view],()=>ChooseView(view));
            choice.Content=(selected?"✓  ":"")+labels[(int)view];
            choice.HorizontalContentAlignment=HorizontalAlignment.Left;
            choice.BorderThickness=new(selected?3:1);
            p.Children.Add(choice);
        }
        var large=new CheckBox { Content="Larger, bold tile labels", IsChecked=VM.Display.LargeLabels, Margin=new(0,14,0,12) };
        large.Click+=(_,_)=>Run(()=>ChangeDisplay(()=>VM.Display.LargeLabels=large.IsChecked==true)); p.Children.Add(large);
        p.Children.Add(Button("Reset display to original",()=>ChangeDisplay(()=>{ VM.Display.Tiles=TileView.Original; VM.Display.HighContrast=false; VM.Display.LargeLabels=false; VM.Display.Images=ImageAppearance.Original; })));
        p.Children.Add(new Expander { Header="About these views",Content=Text("Changes tile pictures, backgrounds and labels. Originals stay saved. Choose the view your child recognizes most easily. Watch views are selected separately in watch Settings.",13),Margin=new(0,12,0,0) });
        return p;
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayLink.Studio;
public partial class MainWindow
{
    private UIElement LayoutControls()
    {
        var row=new WrapPanel { Margin=new(0,0,0,8) };
        row.Children.Add(Text("Tiles per page",14));
        foreach(var count in new[]{1,4,6}) {
            var choice=Button($"{count} tile{(count==1?"":"s")}",()=>{ ChangeDisplay(()=>VM.Display.TileCount=count);VM.SetStatus("Layout saved in Studio. Use Send layout to apply it on PlayLink."); });
            choice.BorderThickness=new(VM.Display.TileCount==count?3:1);
            if(VM.Display.TileCount==count)choice.BorderBrush=new SolidColorBrush(Color.FromRgb(245,154,56));
            row.Children.Add(choice);
        }
        row.Children.Add(Button("Send layout",()=>new LayoutSetupWindow(this,VM.Display.TileCount).ShowDialog()));
        return row;
    }
}

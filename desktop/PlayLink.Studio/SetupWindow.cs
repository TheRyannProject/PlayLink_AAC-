using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.Win32;
using PlayLink.Core;
using PlayLink.Rendering;

namespace PlayLink.Studio;

public sealed class SetupWindow : Window
{
    private readonly StackPanel content = new();
    private readonly TextBox name = new() { Text = "My board", MaxLength = 80 };
    private readonly TextBox language = new() { Text = "en-US", MaxLength = 35 };
    private readonly ComboBox device = new() { ItemsSource = PreviewTarget.All };
    private readonly CheckBox empty = new() { Content = "Start with a blank board" };
    public string ProfileName => name.Text.Trim();
    public string PreferredLanguage => language.Text.Trim();
    public PreviewTarget Target => (PreviewTarget)device.SelectedItem;
    public bool Empty => empty.IsChecked == true;
    public string? PicturePath { get; private set; }
    public SetupWindow(Window owner, PreviewTarget target)
    {
        Owner = owner; Title = "Welcome to PlayLink Studio"; Width = 560; Height = 640; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        device.SelectedItem = target; Content = new ScrollViewer { Content = content, Margin = new(30), VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        AutomationProperties.SetName(name, "Profile display name"); AutomationProperties.SetName(language, "Preferred language"); AutomationProperties.SetName(device, "Preview device"); ShowStep();
    }
    private void Text(string text, double size = 17) => content.Children.Add(new TextBlock { Text = text, FontSize = size, Margin = new(0, 0, 0, 20), TextWrapping = TextWrapping.Wrap });
    private Button Button(string text, Action action) { var b = new Button { Content = text }; b.Click += (_, _) => action(); return b; }
    private void ShowStep()
    {
        content.Children.Clear();
        Text("Let's make a board.",28);
        Text("Start with People, I need, Let's play and Talk. You can change every picture and word.");
        Text("Who is this board for?",15); content.Children.Add(name);
        Text("A first name or nickname is enough.",13);
        var options=new StackPanel();
        options.Children.Add(new TextBlock {Text="Watch preview",Margin=new(0,8,0,4)}); options.Children.Add(device);
        options.Children.Add(new TextBlock {Text="Language",Margin=new(0,8,0,4)}); options.Children.Add(language);
        options.Children.Add(empty);
        content.Children.Add(new Expander {Header="Optional choices",Content=options,Margin=new(0,12,0,24)});
        var create=Button("Create my board",()=>{
            if(string.IsNullOrWhiteSpace(ProfileName)||string.IsNullOrWhiteSpace(PreferredLanguage)) {MessageBox.Show(this,"Give your board a name.");name.Focus();return;}
            DialogResult=true;
        });
        create.IsDefault=true;create.Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0,102,204));create.Foreground=System.Windows.Media.Brushes.White;
        content.Children.Add(create);
        content.Children.Add(Button("Not now",()=>DialogResult=false));
    }
}

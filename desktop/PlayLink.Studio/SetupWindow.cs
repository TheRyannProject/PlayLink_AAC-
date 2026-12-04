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
    private readonly TextBox name = new() { Text = "My communication", MaxLength = 80 };
    private readonly TextBox language = new() { Text = "en-US", MaxLength = 35 };
    private readonly ComboBox device = new() { ItemsSource = PreviewTarget.All };
    private readonly CheckBox empty = new() { Content = "Start with an empty editable profile" };
    private int step;
    public string ProfileName => name.Text.Trim();
    public string PreferredLanguage => language.Text.Trim();
    public PreviewTarget Target => (PreviewTarget)device.SelectedItem;
    public bool Empty => empty.IsChecked == true;
    public string? PicturePath { get; private set; }
    public SetupWindow(Window owner, PreviewTarget target)
    {
        Owner = owner; Title = "Welcome to PlayLink Studio"; Width = 650; Height = 640; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        device.SelectedItem = target; Content = new ScrollViewer { Content = content, Margin = new(30), VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        AutomationProperties.SetName(name, "Profile display name"); AutomationProperties.SetName(language, "Preferred language"); AutomationProperties.SetName(device, "Preview device"); ShowStep();
    }
    private void Text(string text, double size = 17) => content.Children.Add(new TextBlock { Text = text, FontSize = size, Margin = new(0, 0, 0, 20), TextWrapping = TextWrapping.Wrap });
    private Button Button(string text, Action action) { var b = new Button { Content = text }; b.Click += (_, _) => action(); return b; }
    private void ShowStep()
    {
        content.Children.Clear(); Text($"STEP {step + 1} OF 6", 12);
        switch (step)
        {
            case 0: Text("A familiar picture. A way to connect.", 28); Text("PlayLink helps you personalize a picture-based communication device for someone you care about."); Text("PlayLink is a prototype under development. It is not a replacement for professional AAC evaluation or an established communication system."); break;
            case 1:
                Text("Create a profile", 28); Text("A nickname is enough. No account, diagnosis or medical details are needed.");
                Text("Profile display name"); content.Children.Add(name); Text("Preferred language"); content.Children.Add(language);
                content.Children.Add(Button(PicturePath is null ? "Add optional profile picture" : "Profile picture selected — change", () => { var file = new OpenFileDialog { Filter = "Photographs|*.png;*.jpg;*.jpeg" }; if (file.ShowDialog(this) == true) { PicturePath = file.FileName; ShowStep(); } })); break;
            case 2: Text("Choose a preview device", 28); content.Children.Add(device); Text("The AMOLED is experimental and hardware support is pending. You can change this preview later without rebuilding your vocabulary. Physical synchronization is unavailable."); break;
            case 3: Text("Choose a starting layout", 28); Text("The starter layout includes People, I need, Let's play and Talk. Everything can be personalized."); content.Children.Add(empty); Text("Empty profiles can be edited and saved, but cannot be synchronized until they contain usable communication choices."); break;
            case 4: Text("Make it familiar", 28); Text("After setup, choose a tile in Edit board. Change its label and phrase, add familiar photographs, then adjust the crop under Pictures. Save when you are ready."); break;
            case 5:
                Text("Your starting layout", 28);
                var panel = new UniformGrid { Columns = 2, Rows = 2, Width = 280, Height = 250 };
                foreach (var label in Empty ? new[] { "Empty", "Empty", "Empty", "Empty" } : new[] { "People", "I need", "Let's play", "Talk" }) panel.Children.Add(new Button { Content = label, IsEnabled = false });
                content.Children.Add(panel); Text($"{ProfileName} · {Target.Name}"); Text("Next, try your profile in Try it. Use Device setup from Home to install or update firmware. Sending your edited profile over USB is not available yet."); break;
        }
        var buttons = new WrapPanel();
        if (step > 0) buttons.Children.Add(Button("Back", () => { step--; ShowStep(); }));
        buttons.Children.Add(Button(step == 5 ? "Create profile" : "Continue", () =>
        {
            if (step == 1 && (string.IsNullOrWhiteSpace(ProfileName) || string.IsNullOrWhiteSpace(PreferredLanguage))) { MessageBox.Show(this, "Enter a display name and preferred language."); return; }
            if (step == 5) DialogResult = true; else { step++; ShowStep(); }
        })); content.Children.Add(buttons);
    }
}

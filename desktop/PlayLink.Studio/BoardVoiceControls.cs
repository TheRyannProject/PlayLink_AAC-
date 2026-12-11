using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using PlayLink.Audio;

namespace PlayLink.Studio;

public partial class MainWindow
{
    private sealed record VoiceChoice(string Name, string Label);

    private UIElement BoardVoiceControls()
    {
        var prefs = VM.Document!.Profile.Voice;
        var speech = VM.Speech as WindowsSpeech;
        var choices = new List<VoiceChoice> { new("", "Keep watch recordings / Windows default" + (speech is null ? "" : " — " + speech.DefaultVoiceName)) };
        choices.AddRange((VM.Speech?.Voices ?? []).Select(name => new VoiceChoice(name, speech?.DescribeVoice(name) ?? name)));
        if (!choices.Any(x => x.Name == prefs.Name)) choices.Add(new(prefs.Name, prefs.Name + " (not installed on this computer)"));
        var picker = new ComboBox { ItemsSource = choices, DisplayMemberPath = "Label", SelectedValuePath = "Name", SelectedValue = prefs.Name, MinWidth = 240, MaxWidth = 600, HorizontalAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(picker, "Voice for this board");
        picker.SelectionChanged += (_, _) =>
        {
            if (rendering || picker.SelectedItem is not VoiceChoice choice) return;
            VM.StopSpeech(); prefs.Name = choice.Name; VM.MarkDirty();
            VM.SetStatus("Board voice changed. Listen to try it, then save and send your board.");
        };
        return Stack(Text("Voice for this board", 18), picker,
            Row(Button("Listen to voice", () => VM.Speak("Hello! This is my voice. Let's play together.")), Button("Save voice", VM.Save)),
            Text("Applies to every tile with spoken words, including tiles imported from the watch. Recordings without spoken words stay unchanged.", 12));
    }
}

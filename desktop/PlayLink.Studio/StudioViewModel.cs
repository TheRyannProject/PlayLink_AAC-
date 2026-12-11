using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using PlayLink.Audio;
using PlayLink.Core;
using PlayLink.Devices;
using PlayLink.Profiles;
using PlayLink.Rendering;

namespace PlayLink.Studio;

public sealed class StudioViewModel : INotifyPropertyChanged, IDisposable
{
    public static string[] Sections => ["Dashboard", "Profiles", "Communication Editor", "Photos & Symbols", "Phrases & Voice", "Watch Preview", "Device & Sync", "Backup & Restore", "Settings", "Help & Safety"];
    public ProfileStore Store { get; }
    public DisplayPreferences Display { get; private set; } = new();
    public ProfileDocument? Document { get; private set; }
    public Navigator? Navigator { get; internal set; }
    public Tile? SelectedTile { get; set; }
    public ISpeechPreview? Speech { get; }
    public SimulatedDevice Simulation { get; } = new();
    public PreviewTarget Target { get; set; } = PreviewTarget.Lcd;
    public bool CommunicationMode { get; set; }
    public bool Enlarged { get; set; } = true;
    public bool Dirty { get; private set; }
    public string Status { get; private set; } = "Ready.";
    public string Section { get; set; } = "Dashboard";
    public string Header => $"{Document?.Profile.DisplayName ?? ""}{(Dirty ? "  •  Unsaved changes" : "")}";
    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? Changed;
    public StudioViewModel(string? root = null)
    {
        Store = new(root);
        try { Display = DisplayPreferences.Load(Store.Root); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { Status = "Display preferences could not be loaded. Using the standard view; profiles are unchanged."; }
        try {
            var speech = new WindowsSpeech();
            speech.PlaybackFailed += message => System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() => SetStatus("Voice could not play: " + message + " Check Windows sound output and Voice settings.")));
            Speech = speech;
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidOperationException or PlatformNotSupportedException) { Status = "Offline speech is unavailable on this Windows installation. Profile editing is available."; }
    }
    public void Notify([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new(name));
    public void Refresh() { Notify(nameof(Header)); Notify(nameof(Status)); Changed?.Invoke(); }
    public void SetStatus(string message) { Status = message; Notify(nameof(Status)); }
    public void MarkDirty() { Dirty = true; Notify(nameof(Header)); }
    public void Create(string name, string language, bool empty)
    {
        var doc = StarterProfiles.Create(name, empty); doc.Profile.Language = language; if (!empty) SymbolLibrary.ApplyStarter(doc); ProfileValidator.RequireValid(doc.Profile);
        Store.Save(doc); Adopt(doc); SetStatus("Board created.");
    }
    public void Adopt(ProfileDocument doc) { ImageService.ValidateImages(doc); Document = doc; Navigator = new(doc.Profile); SelectedTile = null; Dirty = false; Refresh(); }
    public void Open(string id) { var doc = Store.Load(id, out var recovered); Adopt(doc); SetStatus(recovered ? "Recovered the previous saved revision. Review it and save to replace the damaged current file." : "Profile opened."); }
    public void Save() { if (Document is null) return; Store.Save(Document); Dirty = false; Refresh(); SetStatus($"Saved."); }
    public void Duplicate() { if (Document is null) return; var copy = Document.Duplicate(); Store.Save(copy); Adopt(copy); SetStatus("Created an independent copy."); }
    public void CloseProfile() { Document = null; Navigator = null; SelectedTile = null; Dirty = false; Refresh(); }
    public void AddPhrase()
    {
        if (Document is null || Navigator is null) return;
        var t = new Tile { Label = "New phrase", Phrase = "Hello" }; Editor.AddTile(Document.Profile, Navigator.Folder, t); SelectedTile = t; MarkDirty(); Refresh();
    }
    public void AddFolder(string name)
    {
        if (Document is null || Navigator is null) return;
        var folder = Editor.AddFolder(Document.Profile, Navigator.Folder, name); Navigator.Open(folder.Id); SelectedTile = null; MarkDirty(); Refresh();
    }
    private System.Media.SoundPlayer? recording;
    private MemoryStream? recordingStream;
    public void StopSpeech(){Speech?.Stop();recording?.Stop();recording?.Dispose();recording=null;recordingStream?.Dispose();recordingStream=null;}
    public void SpeakTile(Tile tile) {
        if(Document is not null && TileSpeech.UseRecording(Document.Profile,tile) && tile.AudioAssetId is string id && Document.AssetBytes.TryGetValue(id,out var bytes)) {
            StopSpeech();recordingStream=new MemoryStream(bytes,false);recording=new System.Media.SoundPlayer(recordingStream);recording.Load();recording.Play();SetStatus("Playing the recording imported from PlayLink.");
        } else Speak(tile.Phrase);
    }
    public void Speak(string text)
    {
        if (Speech is null) throw new InvalidOperationException("No offline speech engine is available.");
        if (Document?.Profile.Voice.Volume == 0) throw new InvalidOperationException("Voice preview is muted. Open Settings → Voice and raise Preview volume.");
        StopSpeech();Speech.Speak(text, Document?.Profile.Voice ?? new()); SetStatus("Playing through this computer's offline Windows voice.");
    }
    public void Select(Tile tile)
    {
        if (CommunicationMode) { if (tile.Kind == TileKind.Folder) {if(tile.AudioAssetId is not null || !string.IsNullOrWhiteSpace(tile.Phrase))SpeakTile(tile);Navigator!.Open(tile.TargetFolderId!);} else SpeakTile(tile); }
        else SelectedTile = tile;
        Refresh();
    }
    public void Dispose() {StopSpeech();Speech?.Dispose();}
}

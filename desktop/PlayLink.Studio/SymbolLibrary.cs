using System.IO;
using System.Text.Json;
using System.Windows.Media.Imaging;
using PlayLink.Core;
using PlayLink.Rendering;

namespace PlayLink.Studio;
public static class SymbolLibrary
{
    public static readonly (int Id, string Label)[] Symbols = [(0,"Yes"),(1,"No"),(2,"Hello"),(4,"Stop"),(9,"Help"),(14,"Drink"),(16,"More"),(17,"Bathroom"),(18,"Play"),(21,"People"),(27,"Love")];
    public static string FilePath(int id) => Path.Combine(AppContext.BaseDirectory, "Assets", "Symbols", id + ".png");
    public sealed record Entry(string Label, string Category, string Path, string Source, string Author, string License, string Attribution);
    private static readonly Dictionary<string,BitmapSource> thumbnails = [];
    public static BitmapSource Thumbnail(Entry entry)
    {
        if (!thumbnails.TryGetValue(entry.Path,out var bitmap)) { bitmap=ImageService.Optimized(File.ReadAllBytes(entry.Path),new(),72); thumbnails.Add(entry.Path,bitmap); }
        return bitmap;
    }
    public static IReadOnlyList<Entry> Catalog()
    {
        var entries = new List<Entry>();
        foreach (var directory in new[] { "Symbols", "Generic" })
        {
            var folder = Path.Combine(AppContext.BaseDirectory,"Assets",directory); var path = Path.Combine(folder,"asset-notices.json");
            if (!File.Exists(path)) continue;
            var json = File.ReadAllText(path).TrimStart('\uFEFF');
            using var document = JsonDocument.Parse(json);
            foreach(var item in document.RootElement.EnumerateArray())
            { string Get(string key) => item.GetProperty(key).GetString()!; entries.Add(new(Get("label"),Get("category"),System.IO.Path.Combine(folder,Get("file")),Get("source"),Get("author"),Get("license"),Get("attribution"))); }
        }
        return entries;
    }
    public static Asset Add(ProfileDocument doc, Entry entry)
    {
        var a=ImageService.Import(doc,entry.Path); a.Source=entry.Source; a.Author=entry.Author; a.License=entry.License; a.Attribution=entry.Attribution; return a;
    }
    public static Asset Add(ProfileDocument doc, int id)
    {
        var a = ImageService.Import(doc, FilePath(id)); a.Source = "PlayLink desktop/Pictures.ps1"; a.Author = "The Ryann Project contributors"; a.License = "GPL-3.0"; a.Attribution = "Original PlayLink trial illustration; not a validated AAC symbol."; return a;
    }
    public static void ApplyStarter(ProfileDocument doc)
    {
        foreach (var t in doc.Profile.Tiles)
        {
            int? id = t.Label switch { "People" or "Family" or "Friends" => 21, "I need" or "Help" => 9, "Let's play" or "Play with me" or "Toys" => 18, "Talk" or "Hello" => 2, "Water" => 14, "Bathroom" => 17, "Yes" => 0, "No" => 1, "Stop" => 4, "More" => 16, _ => null };
            if (id is not null && File.Exists(FilePath(id.Value))) t.ImageAssetId = Add(doc, id.Value).Id;
        }
    }
}

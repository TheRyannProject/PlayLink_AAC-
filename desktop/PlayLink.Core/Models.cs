using System.Text.Json;
using System.Text.Json.Serialization;

namespace PlayLink.Core;

public static class ProfileJson
{
    public static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, MaxDepth = 32, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, Converters = { new JsonStringEnumConverter(allowIntegerValues: false) } };
    public static T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, Options), Options)!;
    public static string Id() => Guid.NewGuid().ToString("N");
}
public enum TileKind { Phrase, Folder }
public sealed class Profile
{
    [JsonRequired] public int SchemaVersion { get; set; } = 1;
    [JsonRequired] public string Id { get; set; } = ProfileJson.Id();
    [JsonRequired] public int Revision { get; set; }
    [JsonRequired] public string DisplayName { get; set; } = "New profile";
    [JsonRequired] public string Language { get; set; } = "en-US";
    [JsonRequired] public string HomeFolderId { get; set; } = "";
    [JsonRequired] public string? PictureAssetId { get; set; }
    [JsonRequired] public string ApplicationVersion { get; set; } = "0.1.0";
    [JsonRequired] public string? MinimumFirmwareVersion { get; set; }
    [JsonRequired] public VoicePreferences Voice { get; set; } = new();
    [JsonRequired] public List<Folder> Folders { get; set; } = [];
    [JsonRequired] public List<Tile> Tiles { get; set; } = [];
    [JsonRequired] public List<Asset> Assets { get; set; } = [];
}
public sealed class VoicePreferences
{
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public int Rate { get; set; }
    [JsonRequired] public int Volume { get; set; } = 70;
}
public sealed class Folder
{
    [JsonRequired] public string Id { get; set; } = ProfileJson.Id();
    [JsonRequired] public string Name { get; set; } = "New folder";
    [JsonRequired] public List<Page> Pages { get; set; } = [new()];
    public override string ToString() => Name;
}
public sealed class Page
{
    [JsonRequired] public string Id { get; set; } = ProfileJson.Id();
    [JsonRequired] public string?[] Slots { get; set; } = new string?[4];
}
public sealed class Tile
{
    [JsonRequired] public string Id { get; set; } = ProfileJson.Id();
    [JsonRequired] public string Label { get; set; } = "New phrase";
    [JsonRequired] public TileKind Kind { get; set; }
    [JsonRequired] public string Phrase { get; set; } = "";
    [JsonRequired] public string? TargetFolderId { get; set; }
    [JsonRequired] public string? ImageAssetId { get; set; }
    [JsonRequired] public string? AudioAssetId { get; set; }
    [JsonRequired] public string Background { get; set; } = "#E7F0EB";
    [JsonRequired] public string Foreground { get; set; } = "#163D3B";
    [JsonRequired] public Crop Crop { get; set; } = new();
    public override string ToString() => Label;
}
public sealed class Crop
{
    [JsonRequired] public double X { get; set; }
    [JsonRequired] public double Y { get; set; }
    [JsonRequired] public double Size { get; set; } = 1;
}
public sealed class Asset
{
    [JsonRequired] public string Id { get; set; } = ProfileJson.Id();
    [JsonRequired] public string FileName { get; set; } = "";
    [JsonRequired] public string MediaType { get; set; } = "image/png";
    [JsonRequired] public string Sha256 { get; set; } = "";
    [JsonRequired] public string Source { get; set; } = "Local import";
    [JsonRequired] public string Author { get; set; } = "User supplied";
    [JsonRequired] public string License { get; set; } = "Private; redistribution not established";
    [JsonRequired] public string Attribution { get; set; } = "";
}
public sealed class ProfileDocument
{
    public Profile Profile { get; set; } = new();
    public Dictionary<string, byte[]> AssetBytes { get; set; } = [];
    public ProfileDocument Duplicate()
    {
        var copy = ProfileJson.Clone(Profile);
        copy.Id = ProfileJson.Id(); copy.DisplayName += " (copy)"; copy.Revision = 0;
        return new() { Profile = copy, AssetBytes = AssetBytes.ToDictionary(x => x.Key, x => x.Value.ToArray()) };
    }
}
public static class StarterProfiles
{
    public static ProfileDocument Create(string name, bool empty = false)
    {
        var p = new Profile { DisplayName = name };
        var home = new Folder { Name = "Home" }; p.Folders.Add(home); p.HomeFolderId = home.Id;
        if (!empty)
        {
            foreach (var category in new[] { "People", "I need", "Let's play", "Talk" })
            {
                var folder = Editor.AddFolder(p, home, category);
                var words = category switch { "People" => new[] { "Family", "Friends" }, "I need" => ["Water", "Food", "Bathroom", "Help"], "Let's play" => ["Play with me", "Outside", "Toys", "More"], _ => ["Yes", "No", "Stop", "Hello"] };
                foreach (var word in words)
                    if (category == "People") Editor.AddFolder(p, folder, word);
                    else Editor.AddTile(p, folder, new Tile { Label = word, Phrase = word == "Water" ? "Can I please have some water?" : word });
            }
        }
        return new() { Profile = p };
    }
}

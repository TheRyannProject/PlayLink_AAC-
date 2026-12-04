using System.Text.RegularExpressions;

namespace PlayLink.Core;

public static partial class ProfileValidator
{
    [GeneratedRegex("^[a-f0-9]{32}$")] public static partial Regex IdPattern();
    [GeneratedRegex("^#[a-fA-F0-9]{6}$")] private static partial Regex ColorPattern();
    [GeneratedRegex("^[A-Fa-f0-9]{64}$")] private static partial Regex HashPattern();
    public static List<string> Validate(Profile p, bool forSync = false)
    {
        var errors = new List<string>();
        if (p.SchemaVersion != 1) errors.Add("Unsupported profile schema version.");
        if (!IdPattern().IsMatch(p.Id ?? "")) errors.Add("Invalid profile ID.");
        if (p.Revision < 0) errors.Add("Invalid profile revision.");
        if (string.IsNullOrWhiteSpace(p.ApplicationVersion) || p.ApplicationVersion.Length > 80 || p.MinimumFirmwareVersion?.Length > 80) errors.Add("Invalid application or firmware version metadata.");
        if (string.IsNullOrWhiteSpace(p.DisplayName) || p.DisplayName.Length > 80) errors.Add("Profile name must contain 1–80 characters.");
        if (string.IsNullOrWhiteSpace(p.Language) || p.Language.Length > 35) errors.Add("Set a preferred language.");
        if (p.Folders is null || p.Tiles is null || p.Assets is null || p.Voice is null) { errors.Add("Required profile collections are missing."); return errors; }
        if (p.Folders.Count is < 1 or > 256 || p.Tiles.Count > 2048 || p.Assets.Count > 512) errors.Add("Profile exceeds supported size limits.");
        if (p.Folders.Any(x => x is null || x.Pages is null || x.Pages.Count is < 1 or > 512 || x.Pages.Any(pg => pg is null || pg.Slots is null || pg.Slots.Length != 4)) || p.Tiles.Any(x => x is null) || p.Assets.Any(x => x is null)) { errors.Add("Each folder needs pages containing exactly four slots."); return errors; }
        var ids = p.Folders.Select(x => x.Id).Concat(p.Tiles.Select(x => x.Id)).Concat(p.Assets.Select(x => x.Id)).Concat(p.Folders.SelectMany(f => f.Pages).Select(pg => pg.Id)).ToList();
        if (ids.Any(id => !IdPattern().IsMatch(id ?? "")) || ids.Distinct().Count() != ids.Count) { errors.Add("IDs must be unique 32-character hexadecimal identifiers."); return errors; }
        if (p.Folders.Sum(f => f.Pages.Count) > 2048) errors.Add("Too many pages.");
        var folders = p.Folders.ToDictionary(f => f.Id); var tiles = p.Tiles.ToDictionary(t => t.Id); var assets = p.Assets.ToDictionary(a => a.Id);
        if (!folders.ContainsKey(p.HomeFolderId ?? "")) { errors.Add("Home folder is missing."); return errors; }
        if (p.PictureAssetId is not null && (!assets.TryGetValue(p.PictureAssetId, out var pic) || pic.MediaType is not ("image/png" or "image/jpeg"))) errors.Add("Profile picture is missing or not an image.");
        if (p.Voice.Rate is < -10 or > 10 || p.Voice.Volume is < 0 or > 100) errors.Add("Voice rate or volume is out of range.");
        if (p.Voice.Name is null || p.Voice.Name.Length > 300) errors.Add("Invalid voice name.");
        var placed = new HashSet<string>();
        foreach (var f in p.Folders)
        {
            if (string.IsNullOrWhiteSpace(f.Name) || f.Name.Length > 80) errors.Add("Folder names must contain 1–80 characters.");
            foreach (var id in f.Pages.SelectMany(pg => pg.Slots).OfType<string>())
                if (!tiles.ContainsKey(id) || !placed.Add(id)) errors.Add("A page has a missing or multiply placed tile.");
        }
        if (placed.Count != tiles.Count) errors.Add("Every tile must appear in exactly one page slot.");
        foreach (var t in p.Tiles)
        {
            if (string.IsNullOrWhiteSpace(t.Label) || t.Label.Length > 80 || t.Phrase is null || t.Phrase.Length > 500) errors.Add("Tile labels require 1–80 characters; phrases allow up to 500.");
            if (!Enum.IsDefined(t.Kind)) errors.Add("Unknown tile type.");
            if (t.Kind == TileKind.Folder && !folders.ContainsKey(t.TargetFolderId ?? "")) errors.Add("A tile points to a missing folder.");
            if (t.Kind == TileKind.Phrase && t.TargetFolderId is not null) errors.Add("Phrase tiles cannot point to folders.");
            if (t.ImageAssetId is not null && (!assets.TryGetValue(t.ImageAssetId, out var image) || image.MediaType is not ("image/png" or "image/jpeg"))) errors.Add("Tile image reference is missing or invalid.");
            if (t.AudioAssetId is not null && (!assets.TryGetValue(t.AudioAssetId, out var audio) || audio.MediaType != "audio/wav")) errors.Add("Tile audio reference is missing or invalid.");
            if (!ColorPattern().IsMatch(t.Background ?? "") || !ColorPattern().IsMatch(t.Foreground ?? "")) errors.Add("Use #RRGGBB tile colors.");
            if (t.Crop is null || !double.IsFinite(t.Crop.X) || !double.IsFinite(t.Crop.Y) || !double.IsFinite(t.Crop.Size) || t.Crop.Size is < .2 or > 1 || t.Crop.X is < 0 or > 1 || t.Crop.Y is < 0 or > 1) errors.Add("Image crop is outside the original image.");
            if (forSync && t.Kind == TileKind.Phrase && string.IsNullOrWhiteSpace(t.Phrase)) errors.Add("A phrase is empty.");
        }
        foreach (var a in p.Assets)
        {
            var extension = a.MediaType switch { "image/png" => ".png", "image/jpeg" => ".jpg", "audio/wav" => ".wav", _ => "!" };
            var dir = a.MediaType == "audio/wav" ? "audio" : "images";
            if (a.FileName != $"assets/{dir}/{a.Id}{extension}" || !HashPattern().IsMatch(a.Sha256 ?? "")) errors.Add("Invalid asset type, path or SHA-256 hash.");
            if (string.IsNullOrWhiteSpace(a.Source) || string.IsNullOrWhiteSpace(a.Author) || string.IsNullOrWhiteSpace(a.License)) errors.Add("Asset source, author and license are required.");
            if (a.Source?.Length > 300 || a.Author?.Length > 300 || a.License?.Length > 300 || a.Attribution is null || a.Attribution.Length > 1000) errors.Add("Asset attribution exceeds supported length.");
        }
        var visiting = new HashSet<string>(); var visited = new HashSet<string>();
        void Visit(string id, int depth)
        {
            if (depth > 64) { errors.Add("Folder nesting exceeds 64 levels."); return; }
            if (visiting.Contains(id)) { errors.Add("Navigation loop detected."); return; }
            if (!visited.Add(id)) return;
            visiting.Add(id);
            foreach (var tileId in folders[id].Pages.SelectMany(pg => pg.Slots).OfType<string>())
                if (tiles.TryGetValue(tileId, out var tile) && tile.Kind == TileKind.Folder && folders.ContainsKey(tile.TargetFolderId ?? "")) Visit(tile.TargetFolderId!, depth + 1);
            visiting.Remove(id);
        }
        Visit(p.HomeFolderId!, 0);
        if (visited.Count != folders.Count) errors.Add("A folder is unreachable from Home.");
        if (forSync && (p.Tiles.Count == 0 || p.Folders.Any(f => f.Pages.All(pg => pg.Slots.All(s => s is null)))) ) errors.Add("Empty folders cannot be synchronized. Add communication choices first.");
        return errors.Distinct().ToList();
    }
    public static void RequireValid(Profile p) { var errors = Validate(p); if (errors.Count > 0) throw new InvalidDataException(string.Join("\n", errors)); }
}

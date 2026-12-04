using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PlayLink.Core;

namespace PlayLink.Profiles;

public sealed record Manifest(int SchemaVersion, string ProfileId, int Revision, string ApplicationVersion, DateTimeOffset CreatedUtc);
public static class ProfileArchive
{
    public const long MaxArchiveBytes = 128 * 1024 * 1024;
    public const long MaxAssetBytes = 20 * 1024 * 1024;
    public const int MaxEntries = 520;
    public const int MaxJsonBytes = 2 * 1024 * 1024;
    public static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    public static byte[] Write(ProfileDocument doc)
    {
        ProfileValidator.RequireValid(doc.Profile); VerifyAssets(doc);
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            void Add(string name, byte[] bytes) { using var s = zip.CreateEntry(name, CompressionLevel.Optimal).Open(); s.Write(bytes); }
            void Json(string name, object value) { var bytes = JsonSerializer.SerializeToUtf8Bytes(value, ProfileJson.Options); if (bytes.Length > MaxJsonBytes) throw new InvalidDataException("Profile JSON is too large."); Add(name, bytes); }
            Json("manifest.json", new Manifest(1, doc.Profile.Id, doc.Profile.Revision, "0.1.0", DateTimeOffset.UtcNow));
            Json("profile.json", doc.Profile); Json("licenses/asset-notices.json", doc.Profile.Assets);
            Add("README.txt", Encoding.UTF8.GetBytes("PlayLink Studio profile schema 1. May contain private photographs and speech. Not encrypted. No hardware compatibility is asserted.\n"));
            foreach (var asset in doc.Profile.Assets) Add(asset.FileName, doc.AssetBytes[asset.Id]);
        }
        if (output.Length > MaxArchiveBytes) throw new InvalidDataException("Archive exceeds 128 MiB.");
        return output.ToArray();
    }
    public static ProfileDocument Read(string path)
    {
        using var file = File.OpenRead(path);
        return Read(file);
    }
    public static ProfileDocument Read(Stream stream)
    {
        try { return ReadChecked(stream); }
        catch (JsonException ex) { throw new InvalidDataException("The profile contains malformed or unsupported JSON.", ex); }
        catch (ArgumentException ex) { throw new InvalidDataException("The profile archive is invalid.", ex); }
    }
    private static ProfileDocument ReadChecked(Stream stream)
    {
        if (!stream.CanSeek || stream.Length > MaxArchiveBytes) throw new InvalidDataException("Archive exceeds 128 MiB or is not seekable.");
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read, true);
        if (zip.Entries.Count > MaxEntries) throw new InvalidDataException("Too many archive entries.");
        var entries = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
        long total = 0;
        foreach (var e in zip.Entries)
        {
            var path = e.FullName;
            if (path.Length > 160 || path.Contains('\\') || path.Contains(':') || path.StartsWith('/') || path.Split('/').Any(s => s is "" or "." or "..") || !entries.TryAdd(path, e)) throw new InvalidDataException("Unsafe or duplicate archive path.");
            if (e.Length > MaxAssetBytes || e.Length < 0 || (total += e.Length) > MaxArchiveBytes) throw new InvalidDataException("Archive expands beyond allowed limits.");
            if (e.Length > 1024 * 1024 && e.Length / Math.Max(e.CompressedLength, 1) > 200) throw new InvalidDataException("Suspicious archive compression ratio.");
        }
        byte[] ReadEntry(string name, long limit)
        {
            if (!entries.TryGetValue(name, out var e) || e.FullName != name) throw new InvalidDataException($"Required archive entry is missing: {name}.");
            if (e.Length > limit) throw new InvalidDataException("Archive entry exceeds its size limit.");
            using var input = e.Open(); using var buffer = new MemoryStream(); var block = new byte[8192]; int count;
            while ((count = input.Read(block)) > 0) { if (buffer.Length + count > limit) throw new InvalidDataException("Archive entry expanded beyond its size limit."); buffer.Write(block, 0, count); }
            if (buffer.Length != e.Length) throw new InvalidDataException("Archive entry size mismatch.");
            return buffer.ToArray();
        }
        T Json<T>(string name)
        {
            var bytes = ReadEntry(name, MaxJsonBytes);
            using var tree = JsonDocument.Parse(bytes, new() { MaxDepth = 32 });
            void NoDuplicates(JsonElement node)
            {
                if (node.ValueKind == JsonValueKind.Object)
                {
                    var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var prop in node.EnumerateObject()) { if (!names.Add(prop.Name)) throw new InvalidDataException("Duplicate JSON property."); NoDuplicates(prop.Value); }
                }
                else if (node.ValueKind == JsonValueKind.Array) foreach (var child in node.EnumerateArray()) NoDuplicates(child);
            }
            NoDuplicates(tree.RootElement);
            return JsonSerializer.Deserialize<T>(bytes, ProfileJson.Options) ?? throw new InvalidDataException("Required JSON data is null.");
        }
        var manifest = Json<Manifest>("manifest.json");
        var profile = Json<Profile>("profile.json"); ProfileValidator.RequireValid(profile);
        if (manifest.SchemaVersion != 1 || manifest.ProfileId != profile.Id || manifest.Revision != profile.Revision) throw new InvalidDataException("Manifest does not match the profile.");
        var notices = Json<List<Asset>>("licenses/asset-notices.json");
        if (JsonSerializer.Serialize(notices, ProfileJson.Options) != JsonSerializer.Serialize(profile.Assets, ProfileJson.Options)) throw new InvalidDataException("Asset notices do not match the profile.");
        ReadEntry("README.txt", 16384);
        var allowed = new HashSet<string>(profile.Assets.Select(a => a.FileName), StringComparer.Ordinal) { "manifest.json", "profile.json", "licenses/asset-notices.json", "README.txt" };
        if (entries.Keys.Any(k => !allowed.Contains(k))) throw new InvalidDataException("Unexpected archive entry.");
        var doc = new ProfileDocument { Profile = profile };
        foreach (var a in profile.Assets) doc.AssetBytes.Add(a.Id, ReadEntry(a.FileName, MaxAssetBytes));
        VerifyAssets(doc); return doc;
    }
    public static void VerifyAssets(ProfileDocument doc)
    {
        long total = 0;
        if (doc.AssetBytes.Count != doc.Profile.Assets.Count) throw new InvalidDataException("Asset content and metadata disagree.");
        foreach (var a in doc.Profile.Assets)
        {
            if (!doc.AssetBytes.TryGetValue(a.Id, out var bytes) || bytes.Length > MaxAssetBytes || (total += bytes.Length) > MaxArchiveBytes - 3 * MaxJsonBytes) throw new InvalidDataException("Missing or oversized asset.");
            if (!Hash(bytes).Equals(a.Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("An asset failed its SHA-256 integrity check.");
            var valid = a.MediaType switch { "image/png" => bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10}), "image/jpeg" => bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255, "audio/wav" => bytes.Length >= 12 && Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF" && Encoding.ASCII.GetString(bytes, 8, 4) == "WAVE", _ => false };
            if (!valid) throw new InvalidDataException("An asset does not match its declared file type.");
        }
    }
}

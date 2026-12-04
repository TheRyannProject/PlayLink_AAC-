using PlayLink.Core;

namespace PlayLink.Profiles;

public sealed record ProfileSummary(string Id, string Name, int Revision, DateTime Modified, bool Recovered)
{
    public override string ToString() => $"{Name} · revision {Revision}";
}
public sealed record BackupInfo(string Path, DateTime Created, int Revision)
{
    public override string ToString() => $"{Created:g} · revision {Revision}";
}
public sealed class ProfileStore
{
    public string Root { get; }
    public List<string> Warnings { get; } = [];
    public ProfileStore(string? root = null) { Root = root ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "The Ryann Project", "PlayLink Studio"); Directory.CreateDirectory(Root); }
    private string PathFor(string id) { if (!ProfileValidator.IdPattern().IsMatch(id)) throw new InvalidDataException("Invalid profile ID."); return Path.Combine(Root, id + ".playlink"); }
    public List<ProfileSummary> List()
    {
        Warnings.Clear(); var result = new List<ProfileSummary>();
        foreach (var path in Directory.EnumerateFiles(Root, "*.playlink"))
        {
            try { var doc = Load(Path.GetFileNameWithoutExtension(path), out var recovered); result.Add(new(doc.Profile.Id, doc.Profile.DisplayName, doc.Profile.Revision, File.GetLastWriteTime(path), recovered)); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException) { Warnings.Add("A local profile could not be opened. Its files were retained; use a backup or inspect the storage folder."); }
        }
        return result.OrderBy(x => x.Name).ToList();
    }
    public ProfileDocument Load(string id, out bool recovered)
    {
        var path = PathFor(id); recovered = false; ProfileDocument doc;
        try { doc = ProfileArchive.Read(path); }
        catch (Exception ex) when ((ex is IOException or InvalidDataException) && File.Exists(path + ".previous")) { doc = ProfileArchive.Read(path + ".previous"); recovered = true; }
        if (doc.Profile.Id != id) throw new InvalidDataException("Stored profile ID does not match its filename.");
        return doc;
    }
    public void Save(ProfileDocument doc)
    {
        var oldRevision = doc.Profile.Revision;
        var path = PathFor(doc.Profile.Id);
        using var saveLock = new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (File.Exists(path))
        {
            var current = Load(doc.Profile.Id, out _);
            if (current.Profile.Revision != oldRevision) throw new IOException("This profile changed in another window. Reopen it before saving.");
        }
        doc.Profile.Revision = checked(oldRevision + 1);
        try { AtomicWrite(path, ProfileArchive.Write(doc)); }
        catch { doc.Profile.Revision = oldRevision; throw; }
    }
    public static void AtomicWrite(string path, byte[] bytes)
    {
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough)) { file.Write(bytes); file.Flush(true); }
            if (File.Exists(path)) File.Replace(temp, path, path + ".previous"); else File.Move(temp, path);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
    public ProfileDocument Import(string path) { var doc = ProfileArchive.Read(path).Duplicate(); doc.Profile.DisplayName = doc.Profile.DisplayName.Replace(" (copy)", " (imported)"); Save(doc); return doc; }
    public void Delete(string id)
    {
        var path = PathFor(id); File.Delete(path); File.Delete(path + ".previous");
        // Backups are kept independently, with an explicit UI action to remove them.
    }
    public BackupInfo Backup(ProfileDocument doc)
    {
        var directory = Path.Combine(Root, "Backups", doc.Profile.Id); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMddTHHmmssfff}-{Guid.NewGuid():N}.playlink");
        AtomicWrite(path, ProfileArchive.Write(doc)); return new(path, File.GetCreationTime(path), doc.Profile.Revision);
    }
    public List<BackupInfo> Backups(string id)
    {
        PathFor(id); var directory = Path.Combine(Root, "Backups", id);
        if (!Directory.Exists(directory)) return [];
        var result = new List<BackupInfo>();
        foreach (var path in Directory.EnumerateFiles(directory, "*.playlink"))
        {
            try { result.Add(new(path, File.GetCreationTime(path), ProfileArchive.Read(path).Profile.Revision)); }
            catch (Exception ex) when (ex is IOException or InvalidDataException) { Warnings.Add("A damaged backup was retained but cannot be restored."); }
        }
        return result.OrderByDescending(b => b.Created).ToList();
    }
    public ProfileDocument Restore(BackupInfo backup, ProfileDocument current)
    {
        var doc = ProfileArchive.Read(backup.Path);
        if (doc.Profile.Id != current.Profile.Id) throw new InvalidDataException("Backup belongs to another profile.");
        Backup(current); doc.Profile.Revision = current.Profile.Revision; Save(doc); return doc;
    }
    public void DeleteBackup(BackupInfo backup)
    {
        var root = Path.GetFullPath(Path.Combine(Root, "Backups")) + Path.DirectorySeparatorChar;
        if (!Path.GetFullPath(backup.Path).StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Backup path is outside local storage.");
        File.Delete(backup.Path);
    }
}

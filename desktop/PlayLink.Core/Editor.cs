namespace PlayLink.Core;

public static class Editor
{
    // Append after the last occupied slot, never compact established positions.
    public static void AddTile(Profile p, Folder folder, Tile tile)
    {
        if (p.Tiles.Count >= 2048) throw new InvalidOperationException("This profile has reached the 2,048 tile limit.");
        var page = folder.Pages[^1];
        var last = Array.FindLastIndex(page.Slots, x => x is not null);
        if (last == 3) { page = new(); folder.Pages.Add(page); last = -1; }
        page.Slots[last + 1] = tile.Id; p.Tiles.Add(tile);
    }
    public static Folder AddFolder(Profile p, Folder parent, string name)
    {
        if (p.Folders.Count >= 256) throw new InvalidOperationException("This profile has reached the 256 folder limit.");
        var folder = new Folder { Name = name }; p.Folders.Add(folder);
        AddTile(p, parent, new() { Label = name, Kind = TileKind.Folder, TargetFolderId = folder.Id });
        return folder;
    }
    public static void DeleteTile(Profile p, string id)
    {
        foreach (var page in p.Folders.SelectMany(f => f.Pages))
            for (var i = 0; i < 4; i++) if (page.Slots[i] == id) page.Slots[i] = null;
        p.Tiles.RemoveAll(t => t.Id == id);
        PruneUnreachable(p);
    }
    public static Folder ConvertToFolder(Profile p, Tile tile)
    {
        if (!p.Tiles.Contains(tile)) throw new InvalidOperationException("The selected tile is not in this profile.");
        if (tile.Kind == TileKind.Folder) return p.Folders.Single(f => f.Id == tile.TargetFolderId);
        if (p.Folders.Count >= 256) throw new InvalidOperationException("This profile has reached the 256 folder limit.");
        var folder = new Folder { Name = tile.Label };
        p.Folders.Add(folder);
        tile.Kind = TileKind.Folder;
        tile.TargetFolderId = folder.Id;
        return folder;
    }
    public static void ConvertToPhrase(Profile p, Tile tile)
    {
        if (!p.Tiles.Contains(tile)) throw new InvalidOperationException("The selected tile is not in this profile.");
        tile.Kind = TileKind.Phrase;
        tile.TargetFolderId = null;
        PruneUnreachable(p);
    }
    private static void PruneUnreachable(Profile p)
    {
        // Remove only descendants no longer reachable, retaining shared folders.
        var reachable = new HashSet<string>();
        void Visit(string folderId)
        {
            if (!reachable.Add(folderId)) return;
            var f = p.Folders.Single(x => x.Id == folderId);
            foreach (var tileId in f.Pages.SelectMany(x => x.Slots).OfType<string>())
            {
                var t = p.Tiles.Single(x => x.Id == tileId);
                if (t.Kind == TileKind.Folder) Visit(t.TargetFolderId!);
            }
        }
        Visit(p.HomeFolderId);
        p.Folders.RemoveAll(f => !reachable.Contains(f.Id));
        var used = p.Folders.SelectMany(f => f.Pages).SelectMany(x => x.Slots).OfType<string>().ToHashSet();
        p.Tiles.RemoveAll(t => !used.Contains(t.Id));
    }
    public static void Move(Profile p, string tileId, Folder target, int pageIndex, int slot)
    {
        if (slot is < 0 or > 3 || pageIndex < 0 || pageIndex >= target.Pages.Count) throw new InvalidOperationException("Choose an existing page and slot 1–4.");
        var source = p.Folders.SelectMany(f => f.Pages).Single(pg => pg.Slots.Contains(tileId));
        var from = Array.IndexOf(source.Slots, tileId);
        var destination = target.Pages[pageIndex];
        var swapped = destination.Slots[slot];
        source.Slots[from] = swapped; destination.Slots[slot] = tileId;
        var errors = ProfileValidator.Validate(p);
        if (errors.Count > 0) { destination.Slots[slot] = swapped; source.Slots[from] = tileId; throw new InvalidOperationException(string.Join("\n", errors)); }
    }
}
public sealed class Navigator
{
    private readonly Profile profile;
    private readonly Stack<(string Folder, int Page)> history = new();
    public string FolderId { get; private set; }
    public int PageIndex { get; private set; }
    public Folder Folder => profile.Folders.Single(f => f.Id == FolderId);
    public bool CanBack => history.Count > 0;
    public int TileCount { get; private set; } = 4;
    private string[] OrderedIds => Folder.Pages.SelectMany(p=>p.Slots).OfType<string>().ToArray();
    public int PageCount => TileCount==4?Folder.Pages.Count:Math.Max(1,(OrderedIds.Length+TileCount-1)/TileCount);
    public bool CanMore => PageIndex + 1 < PageCount;
    public void SetLayout(int count) {
        if(count is not (1 or 4 or 6)) throw new ArgumentOutOfRangeException(nameof(count));
        if(TileCount==count)return;
        TileCount=count;PageIndex=0;history.Clear();
    }
    public Navigator(Profile p) { profile = p; FolderId = p.HomeFolderId; }
    public Tile?[] Tiles {
        get {
            PageIndex=Math.Min(PageIndex,PageCount-1);
            var ids=TileCount==4?Folder.Pages[PageIndex].Slots:OrderedIds.Skip(PageIndex*TileCount).Take(TileCount).Cast<string?>().Concat(Enumerable.Repeat<string?>(null,TileCount)).Take(TileCount).ToArray();
            return ids.Select(id=>profile.Tiles.SingleOrDefault(t=>t.Id==id)).ToArray();
        }
    }
    public void Open(string id) { if (!profile.Folders.Any(f => f.Id == id)) throw new InvalidOperationException("Folder is missing."); history.Push((FolderId, PageIndex)); FolderId = id; PageIndex = 0; }
    public void MoveTileHere(string tileId, int visibleSlot)
    {
        if (visibleSlot < 0 || visibleSlot >= TileCount) throw new ArgumentOutOfRangeException(nameof(visibleSlot));
        if (!OrderedIds.Contains(tileId)) throw new InvalidOperationException("Choose a tile in this folder.");
        var target = Tiles[visibleSlot];
        if (TileCount == 4) { Editor.Move(profile, tileId, Folder, PageIndex, visibleSlot); return; }
        if (target is null) throw new InvalidOperationException("Drop onto another tile to swap positions.");
        var page = Folder.Pages.Single(p => p.Slots.Contains(target.Id));
        Editor.Move(profile, tileId, Folder, Folder.Pages.IndexOf(page), Array.IndexOf(page.Slots, target.Id));
    }
    public void More() { if (!CanMore) return; history.Push((FolderId, PageIndex)); PageIndex++; }
    public void Back() { if (history.TryPop(out var state)) { FolderId = state.Folder; PageIndex = state.Page; } }
    public void Home() { history.Clear(); FolderId = profile.HomeFolderId; PageIndex = 0; }
}

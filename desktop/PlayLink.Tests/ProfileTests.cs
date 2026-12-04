using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using PlayLink.Core;
using PlayLink.Devices;
using PlayLink.Profiles;
using PlayLink.Rendering;
using Xunit;

namespace PlayLink.Tests;

public sealed class ProfileTests : IDisposable
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DeviceDisplayExportMatchesBoundedFirmwareContract(bool high)
    {
        var bytes=DeviceDisplayConfiguration.Export(high);
        Assert.InRange(bytes.Length,1,256);
        Assert.False(bytes.AsSpan().StartsWith(new byte[]{239,187,191}));
        using var json=JsonDocument.Parse(bytes); var value=json.RootElement;
        Assert.Equal(3,value.EnumerateObject().Count());
        Assert.Equal(1,value.GetProperty("schemaVersion").GetInt32());
        Assert.Equal("waveshare-esp32-s3-touch-lcd-1.83",value.GetProperty("boardId").GetString());
        Assert.Equal(high,value.GetProperty("highContrast").GetBoolean());
    }
    [Theory]
    [InlineData(1)] [InlineData(4)] [InlineData(6)]
    public void LayoutPreservesVocabularyAndCanonicalPositions(int count)
    {
        var p=StarterProfiles.Create("Layout test",true).Profile;
        var folder=p.Folders.Single();
        for(int i=0;i<9;i++) Editor.AddTile(p,folder,new(){Label="Choice "+i,Phrase="Phrase "+i});
        Editor.DeleteTile(p,folder.Pages[0].Slots[2]!);
        var before=JsonSerializer.Serialize(p,ProfileJson.Options);
        var expected=folder.Pages.SelectMany(x=>x.Slots).OfType<string>().ToArray();
        var nav=new Navigator(p);nav.SetLayout(count);
        var actual=new List<string>();
        do {actual.AddRange(nav.Tiles.OfType<Tile>().Select(t=>t.Id));if(!nav.CanMore)break;nav.More();} while(true);
        Assert.Equal(expected,actual);Assert.Equal(before,JsonSerializer.Serialize(p,ProfileJson.Options));
        nav.SetLayout(4);nav.Home();Assert.Null(nav.Tiles[2]);
        Assert.Throws<ArgumentOutOfRangeException>(()=>nav.SetLayout(2));
    }
    private readonly string root = Path.Combine(Path.GetTempPath(), "PlayLink-tests-" + Guid.NewGuid().ToString("N"));
    public void Dispose() { if (Directory.Exists(root)) Directory.Delete(root, true); }
    private static ProfileDocument Basic() => StarterProfiles.Create("Fictional basic communication");
    private static ProfileDocument Usable()
    {
        var d = Basic();
        foreach (var f in d.Profile.Folders.Where(f => f.Pages.All(pg => pg.Slots.All(s => s is null))).ToList()) Editor.AddTile(d.Profile, f, new() { Label = "Hello", Phrase = "Hello" });
        return d;
    }
    [Fact] public void StarterAndEmptyAreEditableButEmptyCannotSync() { Assert.Empty(ProfileValidator.Validate(Basic().Profile)); var p = StarterProfiles.Create("Empty", true).Profile; Assert.Empty(ProfileValidator.Validate(p)); Assert.NotEmpty(ProfileValidator.Validate(p, true)); }
    [Fact] public void StableIdsSurviveRenameAndRoundTrip()
    {
        var d = Basic(); var ids = d.Profile.Tiles.Select(t => t.Id).ToArray(); d.Profile.Tiles[0].Label = "New name";
        using var ms = new MemoryStream(ProfileArchive.Write(d)); var restored = ProfileArchive.Read(ms);
        Assert.Equal(ids, restored.Profile.Tiles.Select(t => t.Id)); Assert.Equal("New name", restored.Profile.Tiles[0].Label);
    }
    [Fact] public void DuplicateIsIndependent() { var d = Basic(); var copy = d.Duplicate(); copy.Profile.Tiles[0].Label = "Changed"; Assert.NotEqual(d.Profile.Id, copy.Profile.Id); Assert.NotEqual(d.Profile.Tiles[0].Label, copy.Profile.Tiles[0].Label); Assert.Equal(0, copy.Profile.Revision); }
    [Fact] public void SaveLoadRevisionDelete()
    {
        var s = new ProfileStore(root); var d = Basic(); s.Save(d); Assert.Equal(1, d.Profile.Revision); s.Save(d); Assert.Equal(2, d.Profile.Revision);
        var restored = s.Load(d.Profile.Id, out var recovery); Assert.False(recovery); Assert.Equal(2, restored.Profile.Revision); s.Delete(d.Profile.Id); Assert.Empty(s.List());
    }
    [Fact] public void CorruptCurrentRecoversPrevious()
    {
        var s = new ProfileStore(root); var d = Basic(); s.Save(d); s.Save(d); File.WriteAllText(Path.Combine(root, d.Profile.Id + ".playlink"), "interrupted");
        var restored = s.Load(d.Profile.Id, out var recovery); Assert.True(recovery); Assert.Equal(1, restored.Profile.Revision); s.Save(restored); Assert.Equal(2, restored.Profile.Revision);
    }
    [Fact] public void StaleRevisionCannotOverwrite() { var s = new ProfileStore(root); var d = Basic(); s.Save(d); var stale = s.Load(d.Profile.Id, out _); s.Save(d); Assert.Throws<IOException>(() => s.Save(stale)); Assert.Equal(1, stale.Profile.Revision); }
    [Fact] public void BackupRestoresAsNewRevision()
    {
        var s = new ProfileStore(root); var d = Basic(); s.Save(d); var b = s.Backup(d); d.Profile.DisplayName = "Changed"; s.Save(d);
        var restored = s.Restore(b, d); Assert.Equal("Fictional basic communication", restored.Profile.DisplayName); Assert.Equal(3, restored.Profile.Revision); Assert.Equal(2, s.Backups(d.Profile.Id).Count); s.DeleteBackup(b); Assert.Single(s.Backups(d.Profile.Id));
    }
    [Fact] public void ImportDoesNotOverwriteExisting() { var s = new ProfileStore(root); var d = Basic(); s.Save(d); var copy = s.Import(Path.Combine(root, d.Profile.Id + ".playlink")); Assert.NotEqual(d.Profile.Id, copy.Profile.Id); Assert.Equal(2, s.List().Count); }
    [Fact] public void DuplicateIdsRejected() { var p = Basic().Profile; p.Tiles[1].Id = p.Tiles[0].Id; Assert.Contains(ProfileValidator.Validate(p), x => x.Contains("unique")); }
    [Fact] public void MissingFolderRejected() { var p = Basic().Profile; p.Tiles[0].TargetFolderId = ProfileJson.Id(); Assert.Contains(ProfileValidator.Validate(p), x => x.Contains("missing folder")); }
    [Fact] public void CycleRejected() { var p = Basic().Profile; var folder = p.Folders[1]; Editor.AddTile(p, folder, new() { Kind = TileKind.Folder, Label = "Cycle", TargetFolderId = p.HomeFolderId }); Assert.Contains(ProfileValidator.Validate(p), x => x.Contains("loop")); }
    [Fact] public void MissingImageAndAudioReferencesRejected() { var p = Basic().Profile; p.Tiles[0].ImageAssetId = ProfileJson.Id(); p.Tiles[0].AudioAssetId = ProfileJson.Id(); Assert.Contains(ProfileValidator.Validate(p), x => x.Contains("image reference")); Assert.Contains(ProfileValidator.Validate(p), x => x.Contains("audio reference")); }
    [Fact] public void UnsupportedVersionRejected() { var p = Basic().Profile; p.SchemaVersion = 999; Assert.Throws<InvalidDataException>(() => ProfileValidator.RequireValid(p)); }
    [Fact] public void DeletionKeepsPositionsAndAppendDoesNotCompact()
    {
        var d = StarterProfiles.Create("Fixed", true); var p = d.Profile; var f = p.Folders[0];
        for (var i = 0; i < 4; i++) Editor.AddTile(p, f, new() { Label = $"Choice {i}", Phrase = "Hello" });
        var fourth = f.Pages[0].Slots[3]; Editor.DeleteTile(p, f.Pages[0].Slots[1]!); Editor.AddTile(p, f, new() { Label = "New", Phrase = "New" });
        Assert.Null(f.Pages[0].Slots[1]); Assert.Equal(fourth, f.Pages[0].Slots[3]); Assert.Equal(2, f.Pages.Count); Assert.NotNull(f.Pages[1].Slots[0]);
    }
    [Fact] public void ReorderSwapsOnlyTwoSlots()
    {
        var p = Basic().Profile; var home = p.Folders[0]; var before = home.Pages[0].Slots.ToArray(); Editor.Move(p, before[0]!, home, 0, 3);
        Assert.Equal(before[0], home.Pages[0].Slots[3]); Assert.Equal(before[3], home.Pages[0].Slots[0]); Assert.Equal(before[1], home.Pages[0].Slots[1]);
    }
    [Fact] public void InvalidMoveRollsBack() { var p = Basic().Profile; var tile = p.Tiles[0]; var target = p.Folders.Single(f => f.Id == tile.TargetFolderId); var before = JsonSerializer.Serialize(p); Assert.Throws<InvalidOperationException>(() => Editor.Move(p, tile.Id, target, 0, 0)); Assert.Equal(before, JsonSerializer.Serialize(p)); }
    [Fact] public void FolderConversionKeepsIdAndPosition()
    {
        var p=Basic().Profile; var home=p.Folders[0]; var id=home.Pages[0].Slots[0]!; var tile=p.Tiles.Single(t=>t.Id==id);
        Editor.ConvertToPhrase(p,tile);
        Assert.Equal(id,home.Pages[0].Slots[0]); Assert.Equal(TileKind.Phrase,tile.Kind); Assert.Null(tile.TargetFolderId); Assert.Empty(ProfileValidator.Validate(p)); Assert.DoesNotContain(p.Folders,f=>f.Name=="People");
    }
    [Fact] public void FolderConversionPreservesSharedVocabulary()
    {
        var p=Basic().Profile; var home=p.Folders[0]; var original=p.Tiles[0]; var folderId=original.TargetFolderId;
        Editor.AddTile(p,home,new(){Label="Shared people",Kind=TileKind.Folder,TargetFolderId=folderId});
        Editor.ConvertToPhrase(p,original); Assert.Contains(p.Folders,f=>f.Id==folderId); Assert.Empty(ProfileValidator.Validate(p));
    }
    [Fact] public void BackRestoresPriorPageAndHomeClearsHistory()
    {
        var p = Basic().Profile; var home = p.Folders[0]; Editor.AddTile(p, home, new() { Label = "Extra", Phrase = "Extra" });
        var nav = new Navigator(p); Assert.Equal(4, nav.Tiles.Length); nav.More(); Assert.Equal(1, nav.PageIndex); nav.Back(); Assert.Equal(0, nav.PageIndex); nav.Open(p.Folders[1].Id); nav.Home(); Assert.False(nav.CanBack); Assert.Equal(p.HomeFolderId, nav.FolderId);
    }
    [Theory] [InlineData("../evil.txt")] [InlineData("/evil.txt")] [InlineData("C:/evil.txt")] [InlineData("assets\\evil.png")] [InlineData("assets/../evil.png")]
    public void UnsafePathsRejected(string name) { using var ms = new MemoryStream(); using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) zip.CreateEntry(name); ms.Position = 0; Assert.Throws<InvalidDataException>(() => ProfileArchive.Read(ms)); }
    [Fact] public void OversizedEntryRejected() { using var ms = new MemoryStream(); using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) { using var output = zip.CreateEntry("oversize").Open(); output.Write(new byte[ProfileArchive.MaxAssetBytes + 1]); } ms.Position = 0; Assert.Throws<InvalidDataException>(() => ProfileArchive.Read(ms)); }
    [Fact] public void ExcessiveEntryCountRejected() { using var ms = new MemoryStream(); using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) for (var i = 0; i <= ProfileArchive.MaxEntries; i++) zip.CreateEntry($"entry{i}"); ms.Position = 0; Assert.Throws<InvalidDataException>(() => ProfileArchive.Read(ms)); }
    [Fact] public void DuplicateArchiveEntriesRejected() { using var ms = new MemoryStream(); using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) { zip.CreateEntry("profile.json"); zip.CreateEntry("PROFILE.JSON"); } ms.Position = 0; Assert.Throws<InvalidDataException>(() => ProfileArchive.Read(ms)); }
    [Fact] public void MalformedJsonRejected() { using var ms = new MemoryStream(); using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) { using var s = new StreamWriter(zip.CreateEntry("manifest.json").Open()); s.Write("{bad json"); } ms.Position = 0; Assert.Throws<InvalidDataException>(() => ProfileArchive.Read(ms)); }
    [Fact] public void AssetHashesAndMissingBytesChecked()
    {
        var d = Basic(); var a = new Asset(); a.FileName = $"assets/images/{a.Id}.png"; a.Sha256 = new string('A', 64); d.Profile.Assets.Add(a);
        Assert.Throws<InvalidDataException>(() => ProfileArchive.Write(d)); d.AssetBytes[a.Id] = [137,80,78,71,13,10,26,10]; Assert.Throws<InvalidDataException>(() => ProfileArchive.Write(d));
    }
    [Fact] public void PreviewGeometryFitsBothTargets()
    {
        foreach (var t in new[] { PreviewTarget.Lcd, PreviewTarget.Amoled }) { var r = PreviewLayout.Tiles(t); Assert.Equal(4, r.Length); Assert.All(r, x => { Assert.True(x.Right <= t.Width); Assert.True(x.Bottom <= t.Height); }); Assert.False(r[0].IntersectsWith(r[1])); }
    }
    [Fact] public void ContrastDetectsUnreadableText() { Assert.Equal(1, PreviewLayout.Contrast("#FFFFFF", "#FFFFFF"), 5); Assert.True(PreviewLayout.Contrast("#000000", "#FFFFFF") > 20); }
    [Fact] public async Task SimulationDiscoveryIsExplicit() { var device = new SimulatedDevice(); Assert.True((await device.DiscoverAsync()).IsSimulation); Assert.Equal("SIMULATOR", device.Capabilities.BoardId); }
    [Fact] public void SimulationFailurePreservesActiveAndRollbackWorks()
    {
        var d = Usable(); var device = new SimulatedDevice(); var compiler = new SimulationCompiler(); var first = compiler.Compile(d, device.Capabilities); device.Synchronize(first);
        d.Profile.Revision++; var next = compiler.Compile(d, device.Capabilities); Assert.Throws<IOException>(() => device.Synchronize(next, true)); Assert.Equal(0, device.Active!.Revision); device.Synchronize(next); Assert.Equal(1, device.Active.Revision); device.Rollback(); Assert.Equal(0, device.Active.Revision);
    }
    [Fact] public void SimulationCompilerRejectsRealBoard() { var device = new SimulatedDevice(); Assert.Throws<InvalidOperationException>(() => new SimulationCompiler().Compile(Usable(), device.Capabilities with { IsSimulation = false })); }
    [Fact] public void ThreeFictionalProfilesRoundTrip()
    {
        var samples = new[] { Basic(), StarterProfiles.Create("Fictional family"), StarterProfiles.Create("Fictional expanded vocabulary") };
        Editor.AddFolder(samples[1].Profile, samples[1].Profile.Folders.Single(f => f.Name == "Family"), "Person A");
        var expanded = samples[2].Profile; var folder = Editor.AddFolder(expanded, expanded.Folders.Single(f => f.Name == "Talk"), "Activities");
        for (var i = 0; i < 13; i++) Editor.AddTile(expanded, folder, new() { Label = "Choice " + i, Phrase = "Fictional phrase " + i });
        foreach (var d in samples) { using var ms = new MemoryStream(ProfileArchive.Write(d)); var restored = ProfileArchive.Read(ms); Assert.Equal(JsonSerializer.Serialize(d.Profile), JsonSerializer.Serialize(restored.Profile)); }
    }
}

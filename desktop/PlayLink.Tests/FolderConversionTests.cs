using PlayLink.Core;
using PlayLink.Profiles;
using Xunit;

namespace PlayLink.Tests;

public sealed class FolderConversionTests
{
    [Fact]
    public void ConversionPreservesContentPositionAndAllowsChildren()
    {
        var p = StarterProfiles.Create("Conversion", true).Profile;
        var home = p.Folders.Single();
        var tile = new Tile { Label = "Play", Phrase = "Play with me", ImageAssetId = "picture", AudioAssetId = "recording" };
        Editor.AddTile(p, home, tile);
        var folder = Editor.ConvertToFolder(p, tile);
        Assert.Equal(tile.Id, home.Pages[0].Slots[0]);
        Assert.Equal("Play with me", tile.Phrase);
        Assert.Equal("picture", tile.ImageAssetId);
        Assert.Equal("recording", tile.AudioAssetId);
        Assert.Equal(TileKind.Folder, tile.Kind);
        Assert.Equal(folder.Id, tile.TargetFolderId);
        Assert.Same(folder, Editor.ConvertToFolder(p, tile));
        var child = new Tile { Label = "Ball", Phrase = "Ball" };
        Editor.AddTile(p, folder, child);
        Editor.DeleteTile(p, child.Id);
        Assert.Contains(tile, p.Tiles);
        Assert.Contains(folder, p.Folders);
        Assert.Null(folder.Pages[0].Slots[0]);
        Editor.ConvertToPhrase(p, tile);
        Assert.Equal("Play with me", tile.Phrase);
        Assert.Equal(tile.Id, home.Pages[0].Slots[0]);
        Assert.DoesNotContain(folder, p.Folders);
    }

    [Fact]
    public void FolderLimitLeavesSpeakingTileUntouched()
    {
        var p = StarterProfiles.Create("Limit", true).Profile;
        var tile = new Tile { Label = "Hello", Phrase = "Hello" };
        Editor.AddTile(p, p.Folders[0], tile);
        while (p.Folders.Count < 256) p.Folders.Add(new Folder());
        Assert.Throws<InvalidOperationException>(() => Editor.ConvertToFolder(p, tile));
        Assert.Equal(TileKind.Phrase, tile.Kind);
        Assert.Null(tile.TargetFolderId);
        Assert.Equal(256, p.Folders.Count);
    }
}

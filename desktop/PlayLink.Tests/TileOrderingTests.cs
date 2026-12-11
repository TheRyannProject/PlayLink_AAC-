using PlayLink.Core;
using PlayLink.Profiles;
using Xunit;

namespace PlayLink.Tests;

public sealed class TileOrderingTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(6)]
    public void VisibleDropResolvesCanonicalSlotsAcrossPages(int layout)
    {
        var p = StarterProfiles.Create("Ordering", true).Profile;
        var folder = p.Folders.Single();
        for (var i = 0; i < 10; i++) Editor.AddTile(p, folder, new Tile { Label = "Tile " + i, Phrase = "Phrase " + i });
        Editor.DeleteTile(p, folder.Pages[0].Slots[1]!);
        var source = p.Tiles[0];
        var nav = new Navigator(p); nav.SetLayout(layout); nav.More();
        var target = nav.Tiles[0]!;
        nav.MoveTileHere(source.Id, 0);
        Assert.Equal(source.Id, nav.Tiles[0]!.Id);
        Assert.Equal(target.Id, folder.Pages[0].Slots[0]);
        Assert.Null(folder.Pages[0].Slots[1]);
        Assert.Empty(ProfileValidator.Validate(p));
        Assert.Equal(9, p.Tiles.Count);
    }

    [Fact]
    public void FourTileLayoutCanMoveIntoEmptySpace()
    {
        var p = StarterProfiles.Create("Ordering", true).Profile;
        var tile = new Tile { Label = "Hello", Phrase = "Hello" };
        Editor.AddTile(p, p.Folders[0], tile);
        var nav = new Navigator(p);
        nav.MoveTileHere(tile.Id, 3);
        Assert.Null(nav.Tiles[0]);
        Assert.Same(tile, nav.Tiles[3]);
        Assert.Throws<ArgumentOutOfRangeException>(() => nav.MoveTileHere(tile.Id, 4));
        Assert.Throws<InvalidOperationException>(() => nav.MoveTileHere("missing", 0));
        Assert.Empty(ProfileValidator.Validate(p));
    }
}

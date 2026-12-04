using System.IO;
using System.Text.Json;
using PlayLink.Profiles;
using PlayLink.Rendering;

namespace PlayLink.Studio;

public enum TileView { Original, HighContrast, WhiteOnBlack, YellowOnBlack }

public sealed class DisplayPreferences
{
    public int TileCount { get; set; } = 4;
    public TileView Tiles { get; set; }
    public TileView EffectiveTiles => Tiles==TileView.Original && HighContrast?TileView.HighContrast:Tiles;
    public bool HighContrast { get; set; }
    public bool DeviceHighContrast { get; set; }
    public bool LargeLabels { get; set; }
    public ImageAppearance Images { get; set; }
    public static DisplayPreferences Load(string root)
    {
        var path = Path.Combine(root, "display-preferences.json");
        if (!File.Exists(path)) return new();
        var result = JsonSerializer.Deserialize<DisplayPreferences>(File.ReadAllText(path)) ?? new();
        if (!Enum.IsDefined(result.Images)) result.Images = ImageAppearance.Original;
        // Retired preset 4 must not leave its grayscale image filter active.
        if ((int)result.Tiles==4 || result.Images==ImageAppearance.Grayscale) {
            result.Tiles=TileView.Original; result.HighContrast=false; result.Images=ImageAppearance.Original;
        }
        if (!Enum.IsDefined(result.Tiles)) result.Tiles=TileView.Original;
        if(result.TileCount is not (1 or 4 or 6))result.TileCount=4;
        return result;
    }
    public void Save(string root) => ProfileStore.AtomicWrite(Path.Combine(root, "display-preferences.json"), JsonSerializer.SerializeToUtf8Bytes(this));
}

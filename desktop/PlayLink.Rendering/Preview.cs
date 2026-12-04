using System.IO;
using System.Buffers.Binary;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Core;
using PlayLink.Profiles;

namespace PlayLink.Rendering;

public sealed record PreviewTarget(string Id, string Name, int Width, int Height, bool Experimental)
{
    public static readonly PreviewTarget Lcd = new("lcd-1.83", "PlayLink 1.83-inch LCD", 240, 284, false);
    public static readonly PreviewTarget Amoled = new("amoled-2.06", "PlayLink 2.06-inch AMOLED — experimental", 410, 502, true);
    public static readonly PreviewTarget None = new("none", "Configure without a device", 240, 284, false);
    public static PreviewTarget[] All => [Lcd, Amoled, None];
    public override string ToString() => Name;
}
public static class PreviewLayout
{
    public static bool LabelClips(string label, PreviewTarget target)
    {
        var scale=target.Width/240.0;
        var text=new FormattedText(label,System.Globalization.CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal),12*scale,Brushes.Black,1)
        { MaxTextWidth=target.Width/2.0-14 };
        return text.Height>34*scale;
    }
    public static Rect[] Tiles(PreviewTarget target,int count=4) {
        if(count is not (1 or 4 or 6))throw new ArgumentOutOfRangeException(nameof(count));
        int columns=count==1?1:2,rows=count/columns;
        return Enumerable.Range(0,count).Select(i=>new Rect(4+i%columns*(target.Width/(double)columns),4+i/columns*(target.Height/(double)rows),target.Width/(double)columns-8,target.Height/(double)rows-8)).ToArray();
    }
    public static double Contrast(string foreground, string background)
    {
        static double L(string s) { var c = (Color)ColorConverter.ConvertFromString(s); static double V(byte b) { var n = b / 255.0; return n <= 0.04045 ? n / 12.92 : Math.Pow((n + 0.055) / 1.055, 2.4); } return .2126 * V(c.R) + .7152 * V(c.G) + .0722 * V(c.B); }
        var a = L(foreground); var b = L(background); return (Math.Max(a, b) + .05) / (Math.Min(a, b) + .05);
    }
}
public static class ImageService
{
    public const long MaxPixels = 24_000_000;
    public static BitmapSource Decode(byte[] bytes)
    {
        if (bytes.Length > ProfileArchive.MaxAssetBytes) throw new InvalidDataException("Choose a photograph smaller than 20 MiB.");
        CheckDimensions(bytes);
        using var stream = new MemoryStream(bytes);
        var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        if (decoder.Frames.Count != 1) throw new InvalidDataException("Choose a single-frame PNG or JPEG.");
        var frame = decoder.Frames[0];
        if (frame.PixelWidth < 1 || frame.PixelHeight < 1 || (long)frame.PixelWidth * frame.PixelHeight > MaxPixels) throw new InvalidDataException("Choose a photograph up to 24 megapixels.");
        frame.Freeze(); return frame;
    }
    private static void CheckDimensions(byte[] bytes)
    {
        var span = bytes.AsSpan(); int width = 0, height = 0;
        if (span.StartsWith(new byte[] {137,80,78,71,13,10,26,10}))
        {
            if (span.Length < 24 || !span.Slice(12,4).SequenceEqual("IHDR"u8)) throw new InvalidDataException("Invalid PNG header.");
            width = BinaryPrimitives.ReadInt32BigEndian(span.Slice(16,4)); height = BinaryPrimitives.ReadInt32BigEndian(span.Slice(20,4));
        }
        else if (span.Length >= 4 && span[0] == 255 && span[1] == 216)
        {
            var pos = 2;
            while (pos + 4 <= span.Length)
            {
                if (span[pos++] != 255) throw new InvalidDataException("Invalid JPEG marker.");
                while (pos < span.Length && span[pos] == 255) pos++;
                if (pos >= span.Length) break;
                var marker = span[pos++];
                if (marker is 0xD9 or 0xDA) break;
                if (marker is >= 0xD0 and <= 0xD7 or 0x01) continue;
                if (pos + 2 > span.Length) break;
                var length = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(pos,2));
                if (length < 2 || pos + length > span.Length) throw new InvalidDataException("Truncated JPEG segment.");
                if (marker is 0xC0 or 0xC1 or 0xC2)
                {
                    if (length < 8) throw new InvalidDataException("Invalid JPEG dimensions.");
                    height = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(pos + 3,2)); width = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(pos + 5,2)); break;
                }
                pos += length;
            }
        }
        if (width < 1 || height < 1 || width > 24000 || height > 24000 || (long)width * height > MaxPixels) throw new InvalidDataException("Choose a valid PNG or baseline/progressive JPEG up to 24 megapixels.");
    }
    public static Asset Import(ProfileDocument doc, string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext is not (".png" or ".jpg" or ".jpeg")) throw new InvalidDataException("Choose a PNG or JPEG photograph.");
        if (new FileInfo(path).Length > ProfileArchive.MaxAssetBytes) throw new InvalidDataException("Choose a photograph smaller than 20 MiB.");
        var bytes = File.ReadAllBytes(path); Decode(bytes);
        var hash = ProfileArchive.Hash(bytes);
        var existing = doc.Profile.Assets.FirstOrDefault(a => a.Sha256 == hash);
        if (existing is not null) return existing;
        if (doc.Profile.Assets.Count >= 512 || doc.AssetBytes.Values.Sum(b => (long)b.Length) + bytes.Length > ProfileArchive.MaxArchiveBytes - 3 * ProfileArchive.MaxJsonBytes) throw new InvalidDataException("The profile's image storage limit has been reached.");
        var a = new Asset { MediaType = ext == ".png" ? "image/png" : "image/jpeg", Sha256 = hash };
        a.FileName = $"assets/images/{a.Id}{(ext == ".png" ? ".png" : ".jpg")}";
        doc.Profile.Assets.Add(a); doc.AssetBytes.Add(a.Id, bytes); return a;
    }
    public static BitmapSource CropImage(byte[] bytes, Crop crop)
    {
        var original = Decode(bytes);
        var side = Math.Max(1, (int)(Math.Min(original.PixelWidth, original.PixelHeight) * crop.Size));
        var x = Math.Clamp((int)(crop.X * (original.PixelWidth - side)), 0, original.PixelWidth - side);
        var y = Math.Clamp((int)(crop.Y * (original.PixelHeight - side)), 0, original.PixelHeight - side);
        var result = new CroppedBitmap(original, new(x, y, side, side)); result.Freeze(); return result;
    }
    public static BitmapSource Optimized(byte[] bytes, Crop crop, int size)
    {
        var cropped = CropImage(bytes, crop);
        var visual = new DrawingVisual(); using (var dc = visual.RenderOpen()) dc.DrawImage(cropped, new Rect(0, 0, size, size));
        var result = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32); result.Render(visual); result.Freeze(); return result;
    }
    public static byte[] Png(BitmapSource bitmap)
    {
        // Fresh frame intentionally carries no EXIF metadata from the original.
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap)); using var ms = new MemoryStream(); encoder.Save(ms); return ms.ToArray();
    }
    public static void ValidateImages(ProfileDocument doc) { foreach (var a in doc.Profile.Assets.Where(a => a.MediaType.StartsWith("image/", StringComparison.Ordinal))) Decode(doc.AssetBytes[a.Id]); }
}

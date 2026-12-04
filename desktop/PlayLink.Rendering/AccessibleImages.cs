using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PlayLink.Rendering;

public enum ImageAppearance { Original, StrongerColors, BlackAndWhite, Grayscale, InvertedGrayscale, YellowOnBlack }

public static class AccessibleImages
{
    // Display-only derivatives. Never modifies an asset, its metadata, or its crop.
    public static BitmapSource Apply(BitmapSource original, ImageAppearance appearance)
    {
        if (appearance == ImageAppearance.Original) return original;
        if (!Enum.IsDefined(appearance)) throw new ArgumentOutOfRangeException(nameof(appearance));
        var source = new FormatConvertedBitmap(original, PixelFormats.Bgra32, null, 0);
        var stride = checked(source.PixelWidth * 4);
        var pixels = new byte[checked(stride * source.PixelHeight)];
        source.CopyPixels(pixels, stride, 0);
        for (var i = 0; i < pixels.Length; i += 4)
        {
            if (appearance == ImageAppearance.BlackAndWhite)
            {
                var value = .2126 * pixels[i + 2] + .7152 * pixels[i + 1] + .0722 * pixels[i];
                var level = (byte)(value >= 145 ? 255 : 0);
                pixels[i] = pixels[i + 1] = pixels[i + 2] = level;
            }
            else if (appearance is ImageAppearance.Grayscale or ImageAppearance.InvertedGrayscale or ImageAppearance.YellowOnBlack)
            {
                var level=(byte)((54*pixels[i+2]+183*pixels[i+1]+19*pixels[i]+128)>>8);
                if(appearance!=ImageAppearance.Grayscale) { level=(byte)(255-level); if(level>0) level=(byte)(128+(level*127+127)/255); }
                pixels[i]=appearance==ImageAppearance.YellowOnBlack?(byte)0:level;
                pixels[i+1]=pixels[i+2]=level;
            }
            else for (var channel = 0; channel < 3; channel++)
                pixels[i + channel] = (byte)Math.Clamp(Math.Round((pixels[i + channel] - 128) * 1.45 + 128), 0, 255);
            // Alpha is preserved, including antialiased edges.
        }
        var result = BitmapSource.Create(source.PixelWidth, source.PixelHeight, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
        result.Freeze(); return result;
    }
}

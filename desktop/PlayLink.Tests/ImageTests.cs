using System.IO;
using System.Text.Json;
using PlayLink.Core;
using PlayLink.Profiles;
using PlayLink.Rendering;
using Xunit;

namespace PlayLink.Tests;

public class ImageTests
{
    [Fact] public void VisionImageModesPreserveOriginalPixelsAndAlpha()
    {
        Sta(()=>
        {
            byte[] pixels=[20,30,40,255, 210,220,230,128, 140,140,140,0];
            var original=System.Windows.Media.Imaging.BitmapSource.Create(3,1,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,12);
            Assert.Same(original,AccessibleImages.Apply(original,ImageAppearance.Original));
            var strong=AccessibleImages.Apply(original,ImageAppearance.StrongerColors); var output=new byte[12]; strong.CopyPixels(output,12,0);
            Assert.True(output[0]<pixels[0]); Assert.True(output[4]>pixels[4]);
            Assert.Equal(pixels[3],output[3]); Assert.Equal(pixels[7],output[7]); Assert.Equal(pixels[11],output[11]);
            AccessibleImages.Apply(original,ImageAppearance.BlackAndWhite).CopyPixels(output,12,0);
            for(var i=0;i<12;i+=4) {Assert.Contains(output[i],new byte[]{0,255}); Assert.Equal(output[i],output[i+1]); Assert.Equal(output[i],output[i+2]); Assert.Equal(pixels[i+3],output[i+3]);}
            var unchanged=new byte[12]; original.CopyPixels(unchanged,12,0); Assert.Equal(pixels,unchanged);
        });
    }
    [Fact] public void VisionModesDoNotChangeStoredImagesOrDimensions()
    {
        Sta(()=>
        {
            var bytes=ImageService.Png(GenericSymbols.Render(GenericSymbols.All()[12])); var hash=ProfileArchive.Hash(bytes);
            foreach(var mode in Enum.GetValues<ImageAppearance>())
            {
                var result=AccessibleImages.Apply(ImageService.Optimized(bytes,new(){Size=.6,X=.2,Y=.4},82),mode);
                Assert.Equal(82,result.PixelWidth); Assert.Equal(82,result.PixelHeight); Assert.Equal(hash,ProfileArchive.Hash(bytes));
            }
        });
    }
    [Fact] public void GrayscaleAndDarkPictureModesMapLuminanceAndPreserveAlpha()
    {
        Sta(()=>{
            byte[] pixels=[0,0,255,77,255,255,255,255,0,0,0,0];
            var original=System.Windows.Media.Imaging.BitmapSource.Create(3,1,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,12);
            foreach(var mode in new[]{ImageAppearance.Grayscale,ImageAppearance.InvertedGrayscale,ImageAppearance.YellowOnBlack}) {
                var output=new byte[12];AccessibleImages.Apply(original,mode).CopyPixels(output,12,0);
                Assert.Equal((byte)77,output[3]);Assert.Equal((byte)255,output[7]);Assert.Equal((byte)0,output[11]);
                Assert.Equal((byte)(mode==ImageAppearance.Grayscale?54:228),output[2]);
                Assert.Equal(output[2],output[1]);Assert.Equal(mode==ImageAppearance.YellowOnBlack?(byte)0:output[2],output[0]);
            }
            var unchanged=new byte[12];original.CopyPixels(unchanged,12,0);Assert.Equal(pixels,unchanged);
        });
    }
    private static void Sta(Action action)
    {
        Exception? failure=null; var t=new Thread(()=>{try{action();}catch(Exception ex){failure=ex;}}); t.SetApartmentState(ApartmentState.STA); t.Start(); t.Join(); if(failure is not null) throw new AggregateException(failure);
    }
    [Fact] public void All368GenericVectorsRenderAndRoundTrip()
    {
        Sta(()=>
        {
            var symbols=GenericSymbols.All(); Assert.Equal(368,symbols.Count); Assert.Equal(368,symbols.Select(x=>x.Id).Distinct().Count());
            var hashes=new HashSet<string>();
            foreach(var s in symbols) { var bitmap=GenericSymbols.Render(s); var bytes=ImageService.Png(bitmap); Assert.True(hashes.Add(ProfileArchive.Hash(bytes)),"Duplicate raster: "+s.Label); var decoded=ImageService.Decode(bytes); Assert.Equal(256,decoded.PixelWidth); Assert.Equal(256,decoded.PixelHeight); }
        });
    }
    [Fact] public void OriginalCropAndOptimizedImageAreIndependent()
    {
        Sta(()=>
        {
            var original=ImageService.Png(GenericSymbols.Render(GenericSymbols.All()[12],512)); var hash=ProfileArchive.Hash(original);
            var small=ImageService.Optimized(original,new(){Size=.5,X=1,Y=1},82); Assert.Equal(82,small.PixelWidth); Assert.Equal(hash,ProfileArchive.Hash(original));
            var large=ImageService.Optimized(original,new(),140); Assert.Equal(140,large.PixelWidth); Assert.Null(large.Metadata);
        });
    }
    [Fact] public void HugePngHeaderRejectedBeforeDecode()
    {
        var bytes=new byte[24]; new byte[]{137,80,78,71,13,10,26,10}.CopyTo(bytes,0); "IHDR"u8.CopyTo(bytes.AsSpan(12)); System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(bytes.AsSpan(16),100000); System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(bytes.AsSpan(20),100000);
        Assert.Throws<InvalidDataException>(()=>ImageService.Decode(bytes));
    }
    [Fact] public void PreviewMeasuresActualLabelWrapping()
    {
        Sta(()=>{foreach(var target in new[]{PreviewTarget.Lcd,PreviewTarget.Amoled}) {Assert.False(PreviewLayout.LabelClips("Water",target)); Assert.True(PreviewLayout.LabelClips("This communication label is much too long for a two-line watch tile",target));}});
    }
    [Fact] public void ProfileJsonRequiresAllFields() { Assert.Throws<JsonException>(()=>JsonSerializer.Deserialize<Profile>("{}",ProfileJson.Options)); }
    [Fact] public void NullVoiceAndCollectionsAreValidationErrors()
    {
        var p=StarterProfiles.Create("Test").Profile; p.Voice=null!; Assert.NotEmpty(ProfileValidator.Validate(p)); p.Folders=null!; Assert.NotEmpty(ProfileValidator.Validate(p));
    }
    [Fact] public void CorruptProfileListDoesNotCrash()
    {
        var root=Path.Combine(Path.GetTempPath(),"PlayLink-list-"+Guid.NewGuid()); Directory.CreateDirectory(root);
        try { File.WriteAllText(Path.Combine(root,ProfileJson.Id()+".playlink"),"damaged"); var s=new ProfileStore(root); Assert.Empty(s.List()); Assert.Single(s.Warnings); } finally { Directory.Delete(root,true); }
    }
}

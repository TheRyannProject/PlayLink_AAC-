using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Core;
using PlayLink.Audio;
using System.Security.Cryptography;
namespace PlayLink.Rendering;
public static class WatchPackage
{
    public const int Capacity=0x3f0000;
    public static byte[] Build(ProfileDocument doc,int layout,int view,Func<string,VoicePreferences,byte[]> speech,Action<string>? progress=null)
    {
        var p=doc.Profile;var errors=ProfileValidator.Validate(p,true);
        if(errors.Count>0)throw new InvalidDataException(string.Join("\n",errors));
        if(p.Tiles.Count>128 || p.Folders.Any(f=>f.Pages.Count>16))throw new InvalidDataException("This watch supports up to 128 tiles and 16 saved pages per folder.");
        if(layout is not (1 or 4 or 6) || view is <0 or >3)throw new InvalidDataException("Invalid watch display choice.");
        var folders=p.Folders.Select((f,i)=>(f.Id,Name:f.Id==p.HomeFolderId?"home":$"f{i:000}")).ToDictionary(x=>x.Id,x=>x.Name);
        var files=new List<(string Name,byte[] Data)>();var phrases=new List<object>();
        var audioCache=new Dictionary<string,byte[]>();var stored=new Dictionary<string,string>();int index=0;
        string AddFile(string name,byte[] data) {
            var hash=Path.GetExtension(name)+Convert.ToHexString(SHA256.HashData(data));
            if(stored.TryGetValue(hash,out var existing))return existing;
            stored[hash]=name;files.Add((name,data));return name;
        }
        foreach(var folder in p.Folders)for(int page=0;page<folder.Pages.Count;page++)for(int slot=0;slot<4;slot++) {
            var id=folder.Pages[page].Slots[slot];if(id is null)continue;
            var tile=p.Tiles.Single(t=>t.Id==id);var key=$"t{index:000}";var icon=$"i{index:000}";index++;
            if(tile.Label.Length>23 || tile.Label.Any(c=>c<32 || c>126))throw new InvalidDataException($"Shorten '{tile.Label}' to 23 basic English characters for this watch's screen. Spoken phrases can be longer.");
            var filename=tile.Kind==TileKind.Phrase || tile.AudioAssetId is not null || !string.IsNullOrWhiteSpace(tile.Phrase)?key+".wav":"";
            if(filename.Length>0) {
                progress?.Invoke("Making speech: "+tile.Label);
                byte[] wav;
                if(TileSpeech.UseRecording(p,tile)) wav=WaveGenerator.Normalize(doc.AssetBytes[tile.AudioAssetId!]);
                else if(!audioCache.TryGetValue(tile.Phrase,out wav!)) {wav=speech(tile.Phrase,p.Voice);audioCache[tile.Phrase]=wav;}
                filename=AddFile(filename,wav);
            }
            var pixels=new byte[64*64*4];
            if(tile.ImageAssetId is not null) {
                var bitmap=ImageService.Optimized(doc.AssetBytes[tile.ImageAssetId],tile.Crop,64);
                var converted=new FormatConvertedBitmap(bitmap,PixelFormats.Bgra32,null,0);converted.CopyPixels(pixels,64*4,0);
            } else {
                var color=(Color)ColorConverter.ConvertFromString(tile.Background);
                for(int i=0;i<pixels.Length;i+=4) {pixels[i]=color.B;pixels[i+1]=color.G;pixels[i+2]=color.R;pixels[i+3]=255;}
            }
            icon=Path.GetFileNameWithoutExtension(AddFile(icon+".bgra",pixels));
            phrases.Add(new {id=key,label=tile.Label,file=filename,icon,category=folders[folder.Id],target=tile.Kind==TileKind.Folder?folders[tile.TargetFolderId!]:"",color=tile.Background,page,position=slot,enabled=true,silent=filename.Length==0,spoken=tile.Phrase});
            if(files.Sum(f=>(long)f.Data.Length)>Capacity-65536)throw new InvalidDataException("This board is too large for the watch. Use fewer tiles or shorter spoken phrases.");
        }
        var json=JsonSerializer.SerializeToUtf8Bytes(new {version=2,voice=new {name=p.Voice.Name,rate=p.Voice.Rate,volume=p.Voice.Volume},phrases});
        int aligned=(json.Length+3)&~3;int offset=64+aligned+files.Count*40;
        int total=offset+files.Sum(f=>(f.Data.Length+3)&~3);
        if(total>Capacity || json.Length>65536)throw new InvalidDataException("Board exceeds the watch's storage capacity.");
        using var stream=new MemoryStream();using var w=new BinaryWriter(stream,Encoding.ASCII,true);
        w.Write("PLBOARD1"u8);w.Write(total);w.Write(json.Length);w.Write(files.Count);w.Write(layout);w.Write(view);w.Write(p.Revision);w.Write(Encoding.ASCII.GetBytes(p.Id));w.Write(json);w.Write(new byte[aligned-json.Length]);
        foreach(var f in files) {var name=new byte[32];Encoding.ASCII.GetBytes(f.Name).CopyTo(name,0);w.Write(name);w.Write(f.Data.Length);w.Write(offset);offset+=(f.Data.Length+3)&~3;}
        foreach(var f in files) {w.Write(f.Data);w.Write(new byte[((f.Data.Length+3)&~3)-f.Data.Length]);}
        return stream.ToArray();
    }
}

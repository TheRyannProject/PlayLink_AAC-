using System.Buffers.Binary;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Audio;
using PlayLink.Core;
using PlayLink.Profiles;
namespace PlayLink.Rendering;
public sealed record ImportedWatchBoard(ProfileDocument Document,int Layout,int View);
public static class WatchImport
{
    public static ImportedWatchBoard Read(byte[] data, VoicePreferences? fallbackVoice = null)
    {
        if(data.Length<64 || data.Length>WatchPackage.Capacity || !data.AsSpan(0,8).SequenceEqual("PLBOARD1"u8))throw new InvalidDataException("Invalid watch board.");
        int U(int at) {uint value=BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(at,4));if(value>int.MaxValue)throw new InvalidDataException("Invalid board length.");return (int)value;}
        int total=U(8),jsonSize=U(12),count=U(16),layout=U(20),view=U(24);
        if(total!=data.Length || jsonSize is <1 or >65536 || count is <1 or >256 || layout is not (1 or 4 or 6) || view is <0 or >3)throw new InvalidDataException("Invalid watch board header.");
        int table=64+((jsonSize+3)&~3),offset=table+count*40;
        if(offset>data.Length)throw new InvalidDataException("Truncated board table.");
        var files=new Dictionary<string,byte[]>();
        for(int i=0;i<count;i++) {
            int at=table+i*40,end=Array.IndexOf(data,(byte)0,at,32),size=U(at+32),start=U(at+36);
            if(end<=at || start!=offset || size<1 || size>data.Length-offset)throw new InvalidDataException("Invalid board asset.");
            string name=Encoding.ASCII.GetString(data,at,end-at);
            if(name.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='.') || !files.TryAdd(name,data.AsSpan(offset,size).ToArray()))throw new InvalidDataException("Invalid or duplicate asset name.");
            offset=checked(offset+((size+3)&~3));if(offset>data.Length)throw new InvalidDataException("Truncated asset.");
        }
        if(offset!=data.Length)throw new InvalidDataException("Unexpected board data.");
        using var json=JsonDocument.Parse(data.AsMemory(64,jsonSize));var root=json.RootElement;
        if(root.GetProperty("version").GetInt32()!=2)throw new InvalidDataException("Unsupported catalog.");
        var entries=root.GetProperty("phrases").EnumerateArray().Where(x=>x.GetProperty("enabled").GetBoolean()).ToArray();
        if(entries.Length is <1 or >128)throw new InvalidDataException("Invalid tile count.");
        var doc=new ProfileDocument();var profile=doc.Profile;profile.DisplayName="Imported from PlayLink";
        if (root.TryGetProperty("voice", out var voice)) profile.Voice=JsonSerializer.Deserialize<VoicePreferences>(voice.GetRawText(),ProfileJson.Options) ?? throw new InvalidDataException("Invalid board voice.");
        else if (fallbackVoice is not null) profile.Voice=ProfileJson.Clone(fallbackVoice);
        var folders=new Dictionary<string,Folder>();
        string Str(JsonElement e,string key)=>e.TryGetProperty(key,out var value)?value.GetString()??"":"";
        foreach(var e in entries) {
            string category=Str(e,"category");if(category.Length is <1 or >19)throw new InvalidDataException("Invalid folder.");
            if(!folders.ContainsKey(category)){var folder=new Folder{Name=category=="home"?"Home":category};folders[category]=folder;profile.Folders.Add(folder);}
        }
        if(!folders.TryGetValue("home",out var home))throw new InvalidDataException("Home is missing.");profile.HomeFolderId=home.Id;
        var assets=new Dictionary<string,string>();
        string AssetFor(string name,bool audio) {
            if(assets.TryGetValue(name,out var id))return id;
            if(!files.TryGetValue(name,out var bytes))throw new InvalidDataException("Watch asset is missing.");
            if(audio)bytes=WaveGenerator.Normalize(bytes);
            else {if(bytes.Length!=16384)throw new InvalidDataException("Invalid watch picture.");var bmp=BitmapSource.Create(64,64,96,96,PixelFormats.Bgra32,null,bytes,256);bytes=ImageService.Png(bmp);}
            var asset=new Asset{MediaType=audio?"audio/wav":"image/png",Source="Imported from PlayLink",Author="Watch owner"};
            asset.FileName=$"assets/{(audio?"audio":"images")}/{asset.Id}.{(audio?"wav":"png")}";asset.Sha256=ProfileArchive.Hash(bytes);
            profile.Assets.Add(asset);doc.AssetBytes.Add(asset.Id,bytes);assets[name]=asset.Id;return asset.Id;
        }
        foreach(var e in entries) {
            string target=Str(e,"target"),label=Str(e,"label"),file=Str(e,"file");bool silent=e.TryGetProperty("silent",out var flag)&&flag.GetBoolean();
            var folder=folders[Str(e,"category")];int page=e.GetProperty("page").GetInt32(),slot=e.GetProperty("position").GetInt32();
            if(page is <0 or >15 || slot is <0 or >3)throw new InvalidDataException("Invalid tile position.");
            while(folder.Pages.Count<=page)folder.Pages.Add(new Page());
            if(folder.Pages[page].Slots[slot] is not null)throw new InvalidDataException("Duplicate tile position.");
            var tile=new Tile{Label=label,Kind=target.Length>0?TileKind.Folder:TileKind.Phrase,Phrase=silent?"":e.TryGetProperty("spoken",out var spoken)?spoken.GetString()??label:label,Background=Str(e,"color"),ImageAssetId=AssetFor(Str(e,"icon")+".bgra",false)};
            if(target.Length>0) {if(!folders.TryGetValue(target,out var destination))throw new InvalidDataException("Missing target folder.");tile.TargetFolderId=destination.Id;destination.Name=label;}
            if(!silent)tile.AudioAssetId=AssetFor(file,true);
            profile.Tiles.Add(tile);folder.Pages[page].Slots[slot]=tile.Id;
        }
        ProfileValidator.RequireValid(profile);return new(doc,layout,view);
    }
}

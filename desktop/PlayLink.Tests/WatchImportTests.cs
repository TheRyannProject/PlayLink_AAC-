using System.IO;
using PlayLink.Audio;
using PlayLink.Core;
using PlayLink.Profiles;
using PlayLink.Rendering;
using Xunit;
namespace PlayLink.Tests;
public class WatchImportTests
{
    [Theory]
    [InlineData("Microsoft Zira")]
    [InlineData("Microsoft David")]
    public void SelectedVoiceReplacesImportedSpeechWithoutDeletingOriginal(string voice)=>Sta(()=>{
        var doc=StarterProfiles.Create("Voice regression",true);
        Editor.AddTile(doc.Profile,doc.Profile.Folders[0],new(){Label="Watch",Phrase="I want to watch"});
        var old=WaveGenerator.FromPcm([1,2,3,4]);
        var imported=WatchImport.Read(WatchPackage.Build(doc,4,0,(_,_)=>old)).Document;
        var tile=imported.Profile.Tiles.Single();var recording=tile.AudioAssetId!;
        Assert.True(TileSpeech.UseRecording(imported.Profile,tile));
        imported.Profile.Voice.Name=voice;
        Assert.False(TileSpeech.UseRecording(imported.Profile,tile));
        var replacement=WaveGenerator.FromPcm([5,6,7,8]);int calls=0;
        var rebuilt=WatchPackage.Build(imported,4,0,(text,prefs)=>{calls++;Assert.Equal(voice,prefs.Name);Assert.Equal("I want to watch",text);return replacement;});
        Assert.Equal(1,calls);
        var roundtrip=WatchImport.Read(rebuilt).Document;
        Assert.Equal(voice,roundtrip.Profile.Voice.Name);
        Assert.Equal(replacement,roundtrip.AssetBytes[roundtrip.Profile.Tiles.Single().AudioAssetId!]);
        Assert.Equal(old,imported.AssetBytes[recording]);
        tile.Phrase="";Assert.True(TileSpeech.UseRecording(imported.Profile,tile));
    });
    private static void Sta(Action action){Exception? failure=null;var t=new Thread(()=>{try{action();}catch(Exception e){failure=e;}});t.SetApartmentState(ApartmentState.STA);t.Start();t.Join();if(failure is not null)throw new AggregateException(failure);}
    [Fact] public void ImportPreservesRecordingAndTextThroughResendAndArchive()=>Sta(()=>{
        var doc=StarterProfiles.Create("Original",true);Editor.AddTile(doc.Profile,doc.Profile.Folders[0],new(){Label="Water",Phrase="Can I have water?"});
        var wav=WaveGenerator.FromPcm([1,2,3,4]);var first=WatchPackage.Build(doc,6,2,(_,_)=>wav);
        var imported=WatchImport.Read(first);Assert.NotEqual(doc.Profile.Id,imported.Document.Profile.Id);Assert.Equal(6,imported.Layout);Assert.Equal("Can I have water?",imported.Document.Profile.Tiles[0].Phrase);
        var tile=imported.Document.Profile.Tiles[0];Assert.Equal(wav,imported.Document.AssetBytes[tile.AudioAssetId!]);
        var second=WatchPackage.Build(imported.Document,6,2,(_,_)=>throw new Exception("Existing recording must be retained"));
        var again=WatchImport.Read(second);Assert.Equal(wav,again.Document.AssetBytes[again.Document.Profile.Tiles[0].AudioAssetId!]);
        Assert.NotEmpty(ProfileArchive.Write(imported.Document));
        var broken=first.ToArray();broken[8]=0;Assert.Throws<InvalidDataException>(()=>WatchImport.Read(broken));
    });
    [Fact] public void PhysicalWatchFixtureWhenProvided()=>Sta(()=>{
        var path=Environment.GetEnvironmentVariable("PLAYLINK_IMPORT_FIXTURE");if(string.IsNullOrEmpty(path))return;
        var imported=WatchImport.Read(File.ReadAllBytes(path));
        Assert.Equal(93,imported.Document.Profile.Tiles.Count);Assert.Equal(44,imported.Document.Profile.Assets.Count(a=>a.MediaType=="audio/wav"));
        Assert.Empty(ProfileValidator.Validate(imported.Document.Profile,true));
        File.WriteAllBytes(Path.ChangeExtension(path,".playlink"),ProfileArchive.Write(imported.Document));
        var rebuilt=WatchPackage.Build(imported.Document,imported.Layout,imported.View,(_,_)=>throw new Exception("Do not replace imported speech"));
        var again=WatchImport.Read(rebuilt);Assert.Equal(93,again.Document.Profile.Tiles.Count);
        File.WriteAllBytes(Path.ChangeExtension(path,".roundtrip.plboard"),rebuilt);
    });
    [Fact] public void ImportRetainsSpeakingFolderBehavior()=>Sta(()=>{
        var doc=StarterProfiles.Create("Folder",true);var home=doc.Profile.Folders[0];var nested=Editor.AddFolder(doc.Profile,home,"Mom");
        var folder=doc.Profile.Tiles.Single();folder.Phrase="Mom";Editor.AddTile(doc.Profile,nested,new(){Label="Love",Phrase="I love you"});
        var imported=WatchImport.Read(WatchPackage.Build(doc,4,0,(_,_)=>WaveGenerator.FromPcm([1,2]))).Document;
        Assert.NotNull(imported.Profile.Tiles.Single(t=>t.Kind==TileKind.Folder).AudioAssetId);
        Assert.Empty(ProfileValidator.Validate(imported.Profile,true));
    });
}

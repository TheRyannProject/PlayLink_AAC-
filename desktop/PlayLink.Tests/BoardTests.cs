using System.Buffers.Binary;
using System.IO;
using PlayLink.Audio;
using PlayLink.Core;
using PlayLink.Rendering;
using Xunit;
namespace PlayLink.Tests;
public class BoardTests
{
    [Fact] public void WavNormalizationRejectsWrongFormatAndOversizedSpeech()
    {
        var wav=WaveGenerator.FromPcm(new byte[32000]);Assert.Equal(wav,WaveGenerator.Normalize(wav));
        wav[24]=0;Assert.Throws<InvalidDataException>(()=>WaveGenerator.Normalize(wav));
        Assert.Throws<InvalidDataException>(()=>WaveGenerator.FromPcm(new byte[480002]));
        Assert.Throws<InvalidDataException>(()=>WaveGenerator.FromPcm([]));
    }
    [Fact] public void EmptyFoldersAndUnsupportedLabelsFailBeforeGeneration()
    {
        var doc=StarterProfiles.Create("Empty",true);
        byte[] Speak(string text,VoicePreferences voice)=>throw new Exception("Should not generate");
        Assert.Throws<InvalidDataException>(()=>WatchPackage.Build(doc,4,0,Speak));
        Editor.AddTile(doc.Profile,doc.Profile.Folders.Single(),new(){Label=new string('x',24),Phrase="Hello"});
        Assert.Throws<InvalidDataException>(()=>WatchPackage.Build(doc,4,0,Speak));
    }
    [Fact] public void BoardUsesUniqueFilesAndPreservesOriginalProfile()
    {
        var doc=StarterProfiles.Create("Test",true);var home=doc.Profile.Folders.Single();
        Editor.AddTile(doc.Profile,home,new(){Label="One",Phrase="Hello"});Editor.AddTile(doc.Profile,home,new(){Label="Two",Phrase="Hello"});
        int calls=0;var before=System.Text.Json.JsonSerializer.Serialize(doc.Profile,ProfileJson.Options);
        var bytes=WatchPackage.Build(doc,6,0,(_,_)=>{calls++;return WaveGenerator.FromPcm(new byte[100]);});
        Assert.Equal(1,calls);Assert.Equal(4,BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(16)));Assert.Equal(bytes.Length,BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(8)));
        Assert.Equal(before,System.Text.Json.JsonSerializer.Serialize(doc.Profile,ProfileJson.Options));
    }
}

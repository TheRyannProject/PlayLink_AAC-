using System.Buffers.Binary;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using PlayLink.Core;
namespace PlayLink.Audio;
public static class WaveGenerator
{
    public static string DefaultVoiceName() {using var synth=new SpeechSynthesizer();return synth.Voice.Name;}
    public static byte[] Generate(string text,VoicePreferences voice,CancellationToken cancel) => Task.Run(()=>GenerateCore(text,voice,cancel),cancel).GetAwaiter().GetResult();
    private static byte[] GenerateCore(string text,VoicePreferences voice,CancellationToken cancel)
    {
        cancel.ThrowIfCancellationRequested();
        if(string.IsNullOrWhiteSpace(text) || text.Length>500)throw new InvalidDataException("Enter a spoken phrase of 1–500 characters.");
        using var synth=new SpeechSynthesizer();
        if(!string.IsNullOrEmpty(voice.Name))synth.SelectVoice(voice.Name);
        synth.Rate=voice.Rate;synth.Volume=100; // Watch volume remains adjustable independently.
        using var output=new MemoryStream();
        synth.SetOutputToAudioStream(output,new SpeechAudioFormatInfo(16000,AudioBitsPerSample.Sixteen,AudioChannel.Mono));
        using var completed=new ManualResetEvent(false);Exception? failure=null;
        synth.SpeakCompleted+=(_,e)=>{failure=e.Error;completed.Set();};
        synth.SpeakAsync(text);
        if(WaitHandle.WaitAny([completed,cancel.WaitHandle],TimeSpan.FromSeconds(45))!=0) {
            synth.SpeakAsyncCancelAll();cancel.ThrowIfCancellationRequested();throw new TimeoutException("Speech generation took too long. Shorten this phrase or try another Windows voice.");
        }
        cancel.ThrowIfCancellationRequested();if(failure is not null)throw failure;synth.SetOutputToNull();
        return FromPcm(output.ToArray());
    }
    public static byte[] Normalize(byte[] input)
    {
        var b=input.AsSpan();
        if(b.Length<12 || !b[..4].SequenceEqual("RIFF"u8) || !b.Slice(8,4).SequenceEqual("WAVE"u8))throw new InvalidDataException("Voice did not create a WAV file.");
        bool format=false;byte[]? pcm=null;
        for(int at=12;at<=b.Length-8;) {
            uint length=BinaryPrimitives.ReadUInt32LittleEndian(b.Slice(at+4,4));
            if(length>int.MaxValue || length>b.Length-at-8)throw new InvalidDataException("Truncated WAV file.");
            var chunk=b.Slice(at+8,(int)length);
            if(b.Slice(at,4).SequenceEqual("fmt "u8))format=chunk.Length>=16 && BinaryPrimitives.ReadUInt16LittleEndian(chunk)==1 && BinaryPrimitives.ReadUInt16LittleEndian(chunk[2..])==1 && BinaryPrimitives.ReadUInt32LittleEndian(chunk[4..])==16000 && BinaryPrimitives.ReadUInt16LittleEndian(chunk[14..])==16;
            if(b.Slice(at,4).SequenceEqual("data"u8))pcm=chunk.ToArray();
            at+=8+(int)length+((int)length&1);
        }
        if(!format || pcm is null || pcm.Length==0 || pcm.Length%2!=0 || pcm.Length>16000*2*15)throw new InvalidDataException("Each phrase must produce up to 15 seconds of mono 16-bit, 16 kHz speech.");
        return FromPcm(pcm);
    }
    public static byte[] FromPcm(byte[] pcm)
    {
        if(pcm.Length==0 || pcm.Length%2!=0 || pcm.Length>480000)throw new InvalidDataException("Keep spoken phrases to 15 seconds or less.");
        using var stream=new MemoryStream();using var w=new BinaryWriter(stream);
        w.Write("RIFF"u8);w.Write(36+pcm.Length);w.Write("WAVEfmt "u8);w.Write(16);w.Write((ushort)1);w.Write((ushort)1);w.Write(16000);w.Write(32000);w.Write((ushort)2);w.Write((ushort)16);w.Write("data"u8);w.Write(pcm.Length);w.Write(pcm);
        return stream.ToArray();
    }
}

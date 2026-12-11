using System.Speech.Synthesis;
using PlayLink.Core;

namespace PlayLink.Audio;

public interface ISpeechPreview : IDisposable
{
    IReadOnlyList<string> Voices { get; }
    void Speak(string text, VoicePreferences voice);
    void Stop();
}
public sealed class WindowsSpeech : ISpeechPreview
{
    private readonly SpeechSynthesizer synth = new();
    public string DefaultVoiceName { get; }
    public string DescribeVoice(string name)
    {
        var info = synth.GetInstalledVoices().FirstOrDefault(v => v.Enabled && v.VoiceInfo.Name == name)?.VoiceInfo;
        return info is null ? name : $"{info.Gender} — {name} · {info.Culture.DisplayName}";
    }
    public event Action<string>? PlaybackFailed;
    public WindowsSpeech()
    {
        DefaultVoiceName = synth.Voice.Name;
        synth.SetOutputToDefaultAudioDevice();
        synth.SpeakCompleted += (_, e) => { if (e.Error is not null) PlaybackFailed?.Invoke(e.Error.Message); };
    }
    public IReadOnlyList<string> Voices => synth.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name).ToList();
    public void Speak(string text, VoicePreferences voice)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new InvalidOperationException("Enter a spoken phrase first.");
        if (text.Length > 500) throw new InvalidOperationException("Keep phrases within 500 characters.");
        if (Voices.Count == 0) throw new InvalidOperationException("No offline Windows voice is installed.");
        synth.SpeakAsyncCancelAll();
        synth.SelectVoice(string.IsNullOrEmpty(voice.Name) ? DefaultVoiceName : voice.Name);
        synth.Rate = voice.Rate; synth.Volume = voice.Volume;
        synth.SpeakAsync(text); // Text, not SSML: user phrases cannot inject markup.
    }
    public void Stop() => synth.SpeakAsyncCancelAll();
    public void Dispose() { synth.SpeakAsyncCancelAll(); synth.Dispose(); }
}

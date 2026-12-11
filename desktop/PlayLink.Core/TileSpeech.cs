namespace PlayLink.Core;

public static class TileSpeech
{
    // An explicit board voice overrides old watch audio when editable words exist.
    // Recording-only tiles and boards without an explicit voice retain their audio.
    public static bool UseRecording(Profile profile, Tile tile) => tile.AudioAssetId is not null &&
        (string.IsNullOrWhiteSpace(profile.Voice.Name) || string.IsNullOrWhiteSpace(tile.Phrase));
}

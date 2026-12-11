using System.IO;
using System.Text.Json;
using System.Windows;

namespace PlayLink.Studio;

internal static class PrepareSavedBoard
{
    internal static async Task Run(MainWindow owner, StudioViewModel vm, string[] args)
    {
        string Arg(string key) { var i = Array.IndexOf(args, key); return i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new ArgumentException("Missing " + key); }
        var output = Arg("--report");
        try
        {
            vm.Open(Arg("--prepare-saved-board"));
            var doc = vm.Document!;
            var voice = Arg("--voice");
            if (vm.Speech?.Voices.Contains(voice) != true) throw new InvalidOperationException("Requested voice is not installed.");
            var backup = vm.Store.Backup(doc);
            if (args.Contains("--recover-words"))
            {
                var recovered = JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Arg("--recover-words")))!;
                foreach (var tile in doc.Profile.Tiles)
                    if (tile.Phrase == tile.Label && recovered.TryGetValue(tile.Id, out var words)) tile.Phrase = words;
            }
            doc.Profile.Voice.Name = voice; vm.MarkDirty(); vm.Save();
            var dialog = new BoardSyncWindow(owner, doc, vm.Store.Root, vm.Display.TileCount, (int)vm.Display.EffectiveTiles);
            dialog.Show();
            var package = await dialog.PrepareForSmoke();
            dialog.Close();
            File.WriteAllText(output, JsonSerializer.Serialize(new { ok = true, package, backup = backup.Path, profile = doc.Profile.Id, voice, revision = doc.Profile.Revision }));
            Application.Current.Shutdown(0);
        }
        catch (Exception e) { File.WriteAllText(output, JsonSerializer.Serialize(new { ok = false, error = e.ToString() })); Application.Current.Shutdown(1); }
    }
}

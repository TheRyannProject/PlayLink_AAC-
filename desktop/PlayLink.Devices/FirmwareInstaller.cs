using System.Diagnostics;
using System.Text.Json;

namespace PlayLink.Devices;

public sealed class FirmwareInstaller
{
    private Process? running;
    public bool IsRunning => running is { HasExited: false };
    public static string WorkerPath => Path.Combine(AppContext.BaseDirectory,"Tools","PlayLink.Flasher","PlayLink.Flasher.exe");
    public static string BundlePath => Path.Combine(AppContext.BaseDirectory,"Assets","Firmware");
    public static bool IsAvailable => File.Exists(WorkerPath) && File.Exists(Path.Combine(BundlePath,"manifest.json"));
    public void RequestCancel()
    {
        if (IsRunning) { running!.StandardInput.WriteLine("cancel"); running.StandardInput.Flush(); }
    }
    public async Task<int> RunAsync(IEnumerable<string> arguments, Action<JsonElement> message)
    {
        if(IsRunning) throw new InvalidOperationException("A device operation is already running.");
        if(!IsAvailable) throw new FileNotFoundException("The firmware installer is missing. Extract the complete PlayLink Studio download and try again.");
        var start=new ProcessStartInfo(WorkerPath) { UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true, RedirectStandardError=true, RedirectStandardInput=true };
        foreach(var arg in arguments) start.ArgumentList.Add(arg);
        using var process=new Process { StartInfo=start }; running=process;
        try
        {
            if(!process.Start()) throw new IOException("The firmware installer could not start.");
            var stderr=process.StandardError.ReadToEndAsync();
            while(await process.StandardOutput.ReadLineAsync() is string line)
            {
                if(string.IsNullOrWhiteSpace(line)) continue;
                try { using var json=JsonDocument.Parse(line); message(json.RootElement.Clone()); }
                catch(JsonException) { /* A native loader diagnostic is not a success response. */ }
            }
            await process.WaitForExitAsync();
            var errors=await stderr;
            if(process.ExitCode!=0 && !string.IsNullOrWhiteSpace(errors))
            {
                using var json=JsonDocument.Parse(JsonSerializer.Serialize(new { type="error",message=errors.Length>2000?errors[..2000]:errors })); message(json.RootElement.Clone());
            }
            return process.ExitCode;
        }
        finally { running=null; }
    }
}

using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using PlayLink.Audio;
using PlayLink.Core;
using PlayLink.Devices;
using PlayLink.Rendering;
namespace PlayLink.Studio;
public sealed class BoardSyncWindow : Window
{
    private sealed record Port(string Name,string Label) {public override string ToString()=>Label;}
    private readonly FirmwareInstaller worker=new();
    private readonly ComboBox ports=new() {MinWidth=320};
    private readonly Button refresh=new(){Content="Find devices"},prepare=new(){Content="Make speech and prepare board"},send=new(){Content="Send board"},cancel=new(){Content="Cancel"};
    private readonly TextBlock status=new(){Text="Connect PlayLink with a USB data cable.",TextWrapping=TextWrapping.Wrap,Margin=new(0,16,0,0)};
    private readonly ProgressBar progress=new(){Height=16,Maximum=100,Margin=new(0,12,0,0)};
    private readonly ProfileDocument document;
    private readonly string root;
    private readonly int layout,view;
    private string? package;
    private bool busy,cancellable,transferConfirmed;
    private CancellationTokenSource? preparation;
    public BoardSyncWindow(Window owner,ProfileDocument doc,string dataRoot,int count,int tileView)
    {
        Owner=owner;document=doc.Duplicate();document.Profile=ProfileJson.Clone(doc.Profile);root=dataRoot;layout=count;view=tileView;
        Title="Send your board to PlayLink";Width=610;Height=460;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var panel=new StackPanel{Margin=new(24)};
        panel.Children.Add(new TextBlock{Text="Make PlayLink yours",FontSize=26,Margin=new(0,0,0,12)});
        panel.Children.Add(new TextBlock{Text=$"{doc.Profile.DisplayName} · {doc.Profile.Tiles.Count} tile{(doc.Profile.Tiles.Count==1?"":"s")}",FontSize=18,Margin=new(0,0,0,12)});
        panel.Children.Add(new TextBlock{Text="Creates speech using this PC’s Windows voice, then sends your words and pictures. Sending replaces the watch’s current board after verification. Requires firmware 0.4.6 or later.",TextWrapping=TextWrapping.Wrap,Margin=new(0,0,0,12)});
        panel.Children.Add(ports);var row=new WrapPanel();row.Children.Add(refresh);row.Children.Add(prepare);panel.Children.Add(row);
        var actions=new WrapPanel();actions.Children.Add(send);actions.Children.Add(cancel);panel.Children.Add(actions);panel.Children.Add(progress);panel.Children.Add(status);Content=panel;
        refresh.Click+=async(_,_)=>await Scan();prepare.Click+=async(_,_)=>await Prepare();send.Click+=async(_,_)=>await Send();
        cancel.Click+=(_,_)=>{preparation?.Cancel();if(worker.IsRunning)worker.RequestCancel();cancel.IsEnabled=false;};
        ports.SelectionChanged+=(_,_)=>Controls();Closing+=(_,e)=>{if(busy)e.Cancel=true;};Loaded+=async(_,_)=>{InitialScan=Scan();await InitialScan;};Controls();
    }
    private void Controls(){refresh.IsEnabled=ports.IsEnabled=prepare.IsEnabled=!busy;send.IsEnabled=!busy && package is not null && ports.SelectedItem is Port;cancel.IsEnabled=busy && cancellable;}
    internal Task InitialScan {get;private set;}=Task.CompletedTask;
    internal async Task<string> PrepareForSmoke() {await InitialScan;await Prepare();return package??throw new InvalidOperationException(status.Text);}
    internal async Task SendForSmoke(string port)
    {
        await InitialScan;ports.SelectedItem=ports.Items.Cast<Port>().Single(p=>p.Name==port);
        if(!send.IsEnabled)throw new InvalidOperationException("Prepared board is not ready to send.");
        await Send();if(!transferConfirmed)throw new IOException(status.Text);
    }
    private async Task Scan()
    {
        busy=true;cancellable=false;Controls();
        try {await worker.RunAsync(["ports"],m=>{
            if(m.GetProperty("type").GetString()=="ports") {var list=m.GetProperty("items").EnumerateArray().Select(p=>new Port(p.GetProperty("port").GetString()!,p.GetProperty("label").GetString()!)).ToArray();ports.ItemsSource=list;if(list.Length==1)ports.SelectedIndex=0;status.Text=list.Length==0?"No device found. You can still prepare your board.":"Choose PlayLink, then make speech and prepare your board.";}
            else if(m.TryGetProperty("message",out var text))status.Text=text.GetString();
        });}catch(Exception e){status.Text=e.Message;}finally{busy=false;Controls();}
    }
    private async Task Prepare()
    {
        busy=cancellable=true;package=null;preparation=new();Controls();progress.IsIndeterminate=true;
        var token=preparation.Token;var completion=new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread=new Thread(()=>{
            try {
                if(string.IsNullOrEmpty(document.Profile.Voice.Name))document.Profile.Voice.Name=WaveGenerator.DefaultVoiceName();
                var audioFolder=Path.Combine(root,"GeneratedAudio",document.Profile.Id);Directory.CreateDirectory(audioFolder);
                var bytes=WatchPackage.Build(document,layout,view,(text,voice)=>{
                    token.ThrowIfCancellationRequested();var key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {text,voice.Name,voice.Rate,format="pcm16k-v1"}))));
                    var file=Path.Combine(audioFolder,key+".wav");
                    if(File.Exists(file))return WaveGenerator.Normalize(File.ReadAllBytes(file));
                    var wav=WaveGenerator.Generate(text,voice,token);PlayLink.Profiles.ProfileStore.AtomicWrite(file,wav);return wav;
                },text=>{token.ThrowIfCancellationRequested();Dispatcher.BeginInvoke(()=>status.Text=text);});
                token.ThrowIfCancellationRequested();var folder=Path.Combine(root,"DeviceBoards",document.Profile.Id);Directory.CreateDirectory(folder);
                var path=Path.Combine(folder,Convert.ToHexString(SHA256.HashData(bytes))+".plboard");PlayLink.Profiles.ProfileStore.AtomicWrite(path,bytes);completion.SetResult(path);
            }catch(Exception e){completion.SetException(e);}
        });thread.SetApartmentState(ApartmentState.STA);thread.IsBackground=true;thread.Start();
        try {package=await completion.Task;status.Text=$"Ready: {new FileInfo(package).Length/1024:N0} KB. Click Send board to replace the watch’s board.";}
        catch(OperationCanceledException){status.Text="Preparation cancelled. The watch is unchanged.";}
        catch(Exception e){status.Text=e.Message;}
        finally{preparation.Dispose();preparation=null;busy=false;progress.IsIndeterminate=false;Controls();}
    }
    private async Task Send()
    {
        if(package is null || ports.SelectedItem is not Port port)return;
        busy=cancellable=true;transferConfirmed=false;Controls();bool confirmed=false;status.Text="Checking PlayLink…";
        try {var exit=await worker.RunAsync(["send-board","--port",port.Name,"--package",package],m=>{
            if(m.TryGetProperty("message",out var text))status.Text=text.GetString();
            var type=m.GetProperty("type").GetString();
            if(type=="status") {cancellable=m.GetProperty("cancellable").GetBoolean();var n=m.GetProperty("percent");if(n.ValueKind==JsonValueKind.Number)progress.Value=n.GetDouble();Controls();}
            if(type=="result" && m.GetProperty("ok").GetBoolean())confirmed=true;
        });if(exit==0 && confirmed){progress.Value=100;transferConfirmed=true;}else if(status.Text=="Checking PlayLink…")status.Text="Transfer was not confirmed. Reconnect and try again.";}
        catch(Exception e){status.Text=e.Message;}
        finally{busy=false;Controls();}
    }
}

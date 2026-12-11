using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using PlayLink.Devices;
using PlayLink.Rendering;
namespace PlayLink.Studio;
public sealed class BoardImportWindow:Window
{
    private sealed record Port(string Name,string Label){public override string ToString()=>Label;}
    private readonly FirmwareInstaller worker=new();
    private readonly ComboBox ports=new(){MinWidth=320};
    private readonly Button refresh=new(){Content="Find devices"},read=new(){Content="Import current board"},cancel=new(){Content="Cancel"};
    private readonly TextBlock status=new(){Text="Connect PlayLink with a USB data cable.",TextWrapping=TextWrapping.Wrap,Margin=new(0,16,0,0)};
    private readonly ProgressBar progress=new(){Height=16,Maximum=100,Margin=new(0,12,0,0)};
    private readonly string root;private bool busy;private bool received;
    public ImportedWatchBoard? Imported{get;private set;}
    public string? Model{get;private set;}
    internal Task InitialScan{get;private set;}=Task.CompletedTask;
    public BoardImportWindow(Window owner,string dataRoot)
    {
        Owner=owner;root=dataRoot;Title="Import board from PlayLink";Width=600;Height=360;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var panel=new StackPanel{Margin=new(24)};panel.Children.Add(new TextBlock{Text="Open the board on your watch",FontSize=24,Margin=new(0,0,0,12)});
        panel.Children.Add(new TextBlock{Text="Copies the watch’s choices, pictures and recordings into a new profile. The watch stays unchanged. Requires firmware 0.4.8 or later.",TextWrapping=TextWrapping.Wrap,Margin=new(0,0,0,16)});
        panel.Children.Add(ports);var row=new WrapPanel();row.Children.Add(refresh);row.Children.Add(read);row.Children.Add(cancel);panel.Children.Add(row);panel.Children.Add(progress);panel.Children.Add(status);Content=panel;
        refresh.Click+=async(_,_)=>await Scan();read.Click+=async(_,_)=>await Import();cancel.Click+=(_,_)=>worker.RequestCancel();ports.SelectionChanged+=(_,_)=>Controls();Closing+=(_,e)=>{if(busy)e.Cancel=true;};Loaded+=async(_,_)=>{InitialScan=Scan();await InitialScan;};Controls();
    }
    internal async Task ImportForSmoke(string port) {
        await InitialScan;ports.SelectedItem=ports.Items.Cast<Port>().Single(x=>x.Name==port);await Import();
        if(Imported is null)throw new IOException(status.Text);
    }
    private void Controls(){refresh.IsEnabled=ports.IsEnabled=!busy;read.IsEnabled=!busy&&ports.SelectedItem is Port;cancel.IsEnabled=busy;}
    private async Task Scan()
    {
        busy=true;Controls();try{await worker.RunAsync(["ports"],m=>{if(m.GetProperty("type").GetString()=="ports"){ports.ItemsSource=m.GetProperty("items").EnumerateArray().Select(p=>new Port(p.GetProperty("port").GetString()!,p.GetProperty("label").GetString()!)).ToArray();if(ports.Items.Count==1)ports.SelectedIndex=0;}});}catch(Exception e){status.Text=e.Message;}finally{busy=false;Controls();}
    }
    private async Task Import()
    {
        if(ports.SelectedItem is not Port port)return;
        busy=true;received=false;Controls();var path=Path.Combine(root,"ImportedBoards",Guid.NewGuid().ToString("N")+".plboard");
        try {
            int code=await worker.RunAsync(["read-board","--port",port.Name,"--package",path],m=>{
                var type=m.GetProperty("type").GetString();if(m.TryGetProperty("message",out var message))status.Text=message.GetString();
                if(type=="status"&&m.TryGetProperty("percent",out var percent)&&percent.ValueKind==JsonValueKind.Number)progress.Value=percent.GetDouble();
                if(type=="result"&&m.GetProperty("ok").GetBoolean()){received=true;Model=m.GetProperty("board").GetString();}
            });
            if(code!=0||!received)throw new IOException(status.Text);
            var bytes=File.ReadAllBytes(path);
            PlayLink.Core.VoicePreferences? savedVoice=null;
            if (bytes.Length>=64)
            {
                var sourceId=System.Text.Encoding.ASCII.GetString(bytes,32,32);
                if (PlayLink.Core.ProfileValidator.IdPattern().IsMatch(sourceId) && File.Exists(Path.Combine(root,sourceId+".playlink")))
                {
                    var saved=new PlayLink.Profiles.ProfileStore(root).Load(sourceId,out _);
                    savedVoice=saved.Profile.Voice;
                }
            }
            Imported=WatchImport.Read(bytes,savedVoice);busy=false;DialogResult=true;
        }catch(Exception e){status.Text="Import stopped: "+e.Message;}finally{busy=false;Controls();}
    }
}

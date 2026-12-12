using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using PlayLink.Devices;

namespace PlayLink.Studio;

public sealed class FirmwareSetupWindow : Window
{
    private sealed record Port(string Name,string Label) { public override string ToString()=>Label; }
    private readonly FirmwareInstaller installer=new();
    private readonly string storage;
    private readonly ComboBox models=new() { MinWidth=320 };
    private string AssetsPath=>Path.Combine(AppContext.BaseDirectory,"Assets");
    private FirmwareTarget SelectedFirmware=>models.SelectedItem as FirmwareTarget??throw new InvalidOperationException("Choose the model printed on your watch.");
    private string BoardId=>SelectedFirmware.BoardId;
    private string BundlePath=>Path.Combine(AssetsPath,SelectedFirmware.Directory);
    private readonly ComboBox ports=new() { MinWidth=320 };
    private readonly TextBlock deviceInfo=new() { Text="Connect PlayLink with a USB data cable, then check the device.", Margin=new(0,8,0,14) };
    private readonly TextBlock status=new() { Text="1. Connect your PlayLink",FontSize=20,FontWeight=FontWeights.SemiBold,Margin=new(0,14,0,10) };
    private readonly TextBlock result=new() { Margin=new(0,12,0,12) };
    private readonly ProgressBar progress=new() { Height=16,Minimum=0,Maximum=100,Margin=new(0,8,0,8) };
    private readonly CheckBox board=new() { Content="The model above matches my watch", Margin=new(0,10,0,14) };
    private readonly CheckBox replacement=new() { Content="Replace this device's firmware and settings (a full backup is saved first)", Margin=new(0,8,0,12) };
    private readonly RadioButton update=new() { Content="Update my PlayLink - keep settings and speech", IsChecked=true, Margin=new(0,6,0,10) };
    private readonly RadioButton setup=new() { Content="Set up a device - install PlayLink and starter speech", Margin=new(0,6,0,10) };
    private readonly TextBox details=new() { IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Height=130 };
    private readonly Button refresh=new() { Content="Find devices" }, check=new() { Content="Check device" }, install=new() { Content="Install firmware" }, cancel=new() { Content="Cancel" }, close=new() { Content="Done" }, openFiles=new() { Content="Open backup and log" };
    private JsonElement? inspected;
    private string? checkedPort;
    private string? logFolder;
    private bool busy,cancellable,completed,hadResult,hadError;
    internal Task InitialScan { get; private set; } = Task.CompletedTask;

    public FirmwareSetupWindow(Window owner,string dataRoot)
    {
        Owner=owner;Title="Set up or update PlayLink";Width=820;Height=900;MinWidth=680;MinHeight=650;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        storage=Path.Combine(dataRoot,"DeviceBackups");
        var catalog=FirmwareCatalog.Load(AssetsPath);
        models.ItemsSource=catalog.Targets;
        models.SelectedItem=catalog.Targets.Single(x=>x.BoardId==catalog.DefaultBoardId);
        var content=new StackPanel { Margin=new(26) };
        void Text(string text,int size=14)=>content.Children.Add(new TextBlock { Text=text,FontSize=size,Margin=new(0,0,0,10) });
        Text("Set up or update PlayLink",26);
        Text("Choose the model printed on your watch. The matching firmware is selected automatically. USB alone cannot identify the screen.");
        content.Children.Add(models);
        content.Children.Add(ports);content.Children.Add(Row(refresh,check));content.Children.Add(deviceInfo);content.Children.Add(board);
        Text("2. Choose what to do",18);content.Children.Add(update);content.Children.Add(setup);content.Children.Add(replacement);
        Text("The app checks the firmware files, saves and verifies a complete device backup, installs the firmware, then checks startup. A full backup may take 5–15 minutes, depending on the model and USB connection. Keep the USB cable connected until the app finishes.");
        content.Children.Add(install);content.Children.Add(status);content.Children.Add(progress);content.Children.Add(result);
        content.Children.Add(Row(cancel,openFiles,close));
        content.Children.Add(new Expander { Header="Connection help",Margin=new(0,12,0,8),Content=new TextBlock { Text="Use a USB data cable. Close Arduino Serial Monitor and other tools using the port. If no device appears, try another cable or USB port. If connection fails, hold BOOT while connecting USB, release it, then Find devices and Check device again. Check the printed board model: USB identification cannot verify the screen or board wiring. If an installation is interrupted, reconnect and run the same flow again; the backup and log are kept." } });
        content.Children.Add(new Expander { Header="Technical details",Content=details });
        Content=new ScrollViewer { Content=content,VerticalScrollBarVisibility=ScrollBarVisibility.Auto };
        AutomationProperties.SetName(ports,"Connected PlayLink port");AutomationProperties.SetLiveSetting(status,AutomationLiveSetting.Polite);
        refresh.Click+=async(_,_)=>await RefreshPorts(); check.Click+=async(_,_)=>await CheckDevice();install.Click+=async(_,_)=>await Install();
        cancel.Click+=(_,_)=> { try { installer.RequestCancel(); status.Text="Stopping safely before firmware writing…";cancel.IsEnabled=false; } catch(IOException) { status.Text="The operation has already ended."; } };
        close.Click+=(_,_)=>Close();openFiles.Click+=(_,_)=> { if(logFolder is not null) Process.Start(new ProcessStartInfo("explorer.exe",logFolder){UseShellExecute=true}); };
        models.SelectionChanged+=(_,_)=> { inspected=null;checkedPort=null;completed=false;board.IsChecked=false;deviceInfo.Text="Model changed. Check the device again.";UpdateControls(); };
        ports.SelectionChanged+=(_,_)=> { inspected=null;checkedPort=null;completed=false;deviceInfo.Text="Check this device before installing.";UpdateControls(); };
        board.Click+=(_,_)=>UpdateControls();replacement.Click+=(_,_)=>UpdateControls();update.Checked+=(_,_)=>UpdateControls();setup.Checked+=(_,_)=>UpdateControls();
        Closing+=(_,e)=> { if(busy) { e.Cancel=true;status.Text=cancellable?"Use Cancel to stop safely, then close this window.":"Installation is in progress. Keep the app open and PlayLink connected."; } };
        Loaded+=async(_,_)=> { InitialScan=RefreshPorts();await InitialScan; };UpdateControls();
    }
    internal async Task CheckForSmoke(string portName,bool amoled=false)
    {
        await InitialScan;
        var boardId=amoled?"waveshare-esp32-s3-touch-amoled-2.06":"waveshare-esp32-s3-touch-lcd-1.83";
        models.SelectedItem=models.Items.Cast<FirmwareTarget>().Single(x=>x.BoardId==boardId);
        ports.SelectedItem=ports.Items.Cast<Port>().Single(x=>x.Name==portName);
        await CheckDevice();
        if(inspected is null) throw new InvalidOperationException("Installer inspection did not complete: "+result.Text);
        if(install.IsEnabled) throw new InvalidOperationException("Board confirmation was bypassed.");
        board.IsChecked=true;UpdateControls();
        if(update.IsChecked==true && !install.IsEnabled) throw new InvalidOperationException("Checked device did not enable its install action.");
        if(setup.IsChecked==true && install.IsEnabled) throw new InvalidOperationException("Fresh setup bypassed replacement consent.");
        setup.IsChecked=true;UpdateControls();
        if(install.IsEnabled) throw new InvalidOperationException("New setup did not require replacement consent.");
        replacement.IsChecked=true;UpdateControls();
        if(!install.IsEnabled) throw new InvalidOperationException("Confirmed setup is unavailable.");
        replacement.IsChecked=false;update.IsChecked=inspected.Value.GetProperty("updateCompatible").GetBoolean();
        if(update.IsChecked==true)setup.IsChecked=false;UpdateControls();
    }
    internal async Task SetupForSmoke()
    {
        if(inspected is null) throw new InvalidOperationException("Check the device first.");
        board.IsChecked=true;setup.IsChecked=true;update.IsChecked=false;replacement.IsChecked=true;UpdateControls();
        await Install();
        if(!completed || hadError) throw new InvalidOperationException("Setup failed: "+status.Text+" "+result.Text);
    }
    private static WrapPanel Row(params UIElement[] controls) { var row=new WrapPanel();foreach(var control in controls) row.Children.Add(control);return row; }
    private void UpdateControls()
    {
        models.IsEnabled=ports.IsEnabled=refresh.IsEnabled=board.IsEnabled=!busy;
        check.IsEnabled=!busy && ports.SelectedItem is Port;
        update.IsEnabled=!busy && inspected is JsonElement d && d.GetProperty("updateCompatible").GetBoolean();
        setup.IsEnabled=replacement.IsEnabled=!busy;
        replacement.Visibility=setup.IsChecked==true?Visibility.Visible:Visibility.Collapsed;
        install.Content=setup.IsChecked==true?"Back up and set up PlayLink":"Back up and update PlayLink";
        install.IsEnabled=!busy && !completed && inspected is not null && board.IsChecked==true && (update.IsChecked==true && update.IsEnabled || setup.IsChecked==true && replacement.IsChecked==true);
        cancel.IsEnabled=busy && cancellable;close.IsEnabled=!busy;openFiles.IsEnabled=!busy && logFolder is not null;
    }
    private void OnMessage(JsonElement message)
    {
        string Text(string name)=>message.TryGetProperty(name,out var value)?value.GetString()??"":"";
        var type=Text("type");
        if(type=="log") { if(details.Text.Length>24000) details.Text=details.Text[^12000..]; details.AppendText(Text("message")+Environment.NewLine);details.ScrollToEnd(); }
        else if(type=="status")
        {
            status.Text=Text("message");cancellable=message.GetProperty("cancellable").GetBoolean();
            var percent=message.GetProperty("percent");progress.IsIndeterminate=percent.ValueKind==JsonValueKind.Null;
            if(!progress.IsIndeterminate)progress.Value=percent.GetDouble();UpdateControls();
        }
        else if(type=="ports")
        {
            var list=message.GetProperty("items").EnumerateArray().Select(x=>new Port(x.GetProperty("port").GetString()!,x.GetProperty("label").GetString()!)).ToArray();
            ports.ItemsSource=list;if(list.Length==1)ports.SelectedIndex=0;status.Text=list.Length==0?"No device found. Check the cable and Connection help.":"Select your PlayLink, then Check device.";
            hadResult=true;
        }
        else if(type=="device")
        {
            inspected=message;checkedPort=(ports.SelectedItem as Port)?.Name;hadResult=true;
            var version=Text("installedVersion");deviceInfo.Text=$"ESP32-S3 · {message.GetProperty("flashBytes").GetInt32()/(1024*1024)} MB flash · device {Text("mac")}\n"+(version.Length==0?"No PlayLink firmware identified.":$"Installed PlayLink: {version}. Bundled version: {Text("releaseVersion")}.");
            if(!message.GetProperty("updateCompatible").GetBoolean()) {setup.IsChecked=true;update.IsChecked=false;}
            else {update.IsChecked=true;setup.IsChecked=false;}
            status.Text="Device checked. Confirm the board model and choose an action.";
        }
        else if(type=="session")logFolder=Text("path");
        else if(type=="backup")result.Text="Verified backup saved: "+Text("path");
        else if(type=="result")
        {
            hadResult=true;completed=true;progress.IsIndeterminate=false;progress.Value=100;
            bool booted=message.TryGetProperty("bootVerified",out var b)&&b.GetBoolean();
            status.Text=booted?"PlayLink is ready":"Firmware installed - check the screen";
            result.Text=Text("message")+"\n\nNext: open your profile and choose Send board to PlayLink to send your pictures and speech.";
        }
        else if(type=="cancelled") { hadResult=true;status.Text="Cancelled before writing";result.Text=Text("message"); }
        else if(type=="error") {hadError=true;status.Text="Setup stopped";result.Text=Text("message")+"\n\nSee Connection help below. Any completed backup remains saved.";}
    }
    private async Task Execute(IEnumerable<string> arguments)
    {
        busy=true;cancellable=true;hadResult=hadError=false;completed=false;result.Text="";progress.IsIndeterminate=true;UpdateControls();
        try
        {
            int code=await installer.RunAsync(arguments,OnMessage);
            if(!hadError && (!hadResult || code!=0 && code!=2)) { status.Text="Setup stopped";result.Text="The installer did not report completion. Check the connection and open the log before retrying."; }
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {status.Text="Unable to continue";result.Text=ex.Message;}
        finally {busy=false;cancellable=false;progress.IsIndeterminate=false;UpdateControls();}
    }
    private async Task RefreshPorts() { inspected=null;checkedPort=null;await Execute(["ports"]); }
    private async Task CheckDevice()
    {
        if(ports.SelectedItem is not Port port)return;
        inspected=null;checkedPort=null;await Execute(["inspect","--port",port.Name,"--bundle",BundlePath]);
    }
    private async Task Install()
    {
        if(inspected is not JsonElement device || ports.SelectedItem is not Port port || checkedPort!=port.Name || board.IsChecked!=true)return;
        var mode=setup.IsChecked==true?"setup":"update";
        if(mode=="setup" && replacement.IsChecked!=true)return;
        await Execute(["install","--port",port.Name,"--bundle",BundlePath,"--mode",mode,"--expected-mac",device.GetProperty("mac").GetString()!,"--confirmed-board",BoardId,"--storage",storage]);
        // A port can be re-enumerated or a different board plugged in after a run.
        inspected=null;checkedPort=null;UpdateControls();
    }
}

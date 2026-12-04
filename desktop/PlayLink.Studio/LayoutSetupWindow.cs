using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using PlayLink.Devices;

namespace PlayLink.Studio;
public sealed class LayoutSetupWindow : Window
{
    private sealed record Port(string Name,string Label) { public override string ToString()=>Label; }
    private readonly FirmwareInstaller worker=new();
    private readonly ComboBox ports=new() { MinWidth=300 };
    private readonly Button refresh=new() { Content="Find devices" }, send=new() { Content="Send layout" };
    private readonly TextBlock status=new() { Text="Connect PlayLink with a USB data cable.",TextWrapping=TextWrapping.Wrap,Margin=new(0,16,0,0) };
    private bool busy;
    private readonly int count;
    public LayoutSetupWindow(Window owner,int tiles)
    {
        Owner=owner;count=tiles;Title="Send layout to PlayLink";Width=520;Height=360;ResizeMode=ResizeMode.NoResize;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var panel=new StackPanel { Margin=new(24) };
        panel.Children.Add(new TextBlock { Text=$"{count} tile{(count==1?"":"s")} per page",FontSize=24,Margin=new(0,0,0,12) });
        panel.Children.Add(new TextBlock { Text="Saves the layout on your watch. Its existing phrases and pictures stay in place. Requires firmware 0.4.5 or later.",TextWrapping=TextWrapping.Wrap,Margin=new(0,0,0,12) });
        panel.Children.Add(ports);var row=new WrapPanel();row.Children.Add(refresh);row.Children.Add(send);panel.Children.Add(row);panel.Children.Add(status);Content=panel;
        refresh.Click+=async(_,_)=>await Scan();send.Click+=async(_,_)=>await Send();
        ports.SelectionChanged+=(_,_)=>Controls();Loaded+=async(_,_)=>await Scan();Closing+=(_,e)=>e.Cancel=busy;Controls();
    }
    private void Controls() { ports.IsEnabled=refresh.IsEnabled=!busy;send.IsEnabled=!busy && ports.SelectedItem is Port; }
    private async Task Scan()
    {
        busy=true;Controls();
        try {
            ports.ItemsSource=null;
            await worker.RunAsync(["ports"],m=> {
                if(m.GetProperty("type").GetString()=="ports") {
                    var list=m.GetProperty("items").EnumerateArray().Select(x=>new Port(x.GetProperty("port").GetString()!,x.GetProperty("label").GetString()!)).ToArray();
                    ports.ItemsSource=list;if(list.Length==1)ports.SelectedIndex=0;
                    status.Text=list.Length==0?"No device found. Check the USB data cable.":"Choose your PlayLink, then Send layout.";
                } else if(m.TryGetProperty("message",out var text)) status.Text=text.GetString();
            });
        } catch(Exception e) { status.Text=e.Message; }
        finally { busy=false;Controls(); }
    }
    private async Task Send()
    {
        if(ports.SelectedItem is not Port port)return;
        busy=true;Controls();status.Text="Saving layout…";bool confirmed=false;
        try {
            var exit=await worker.RunAsync(["configure-layout","--port",port.Name,"--tiles",count.ToString()],m=> {
                if(m.TryGetProperty("message",out var text)) status.Text=text.GetString();
                if(m.GetProperty("type").GetString()=="result" && m.TryGetProperty("ok",out var ok) && ok.GetBoolean() && m.GetProperty("tileCount").GetInt32()==count) confirmed=true;
            });
            if(exit==0 && confirmed) status.Text=$"Saved. PlayLink now shows {count} tile{(count==1?"":"s")} per page.";
            else if(status.Text=="Saving layout…")status.Text="Layout was not confirmed. Reconnect and try again.";
        } catch(Exception e) { status.Text=e.Message; }
        finally { busy=false;Controls(); }
    }
}

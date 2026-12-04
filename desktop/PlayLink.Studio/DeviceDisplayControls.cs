using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using PlayLink.Devices;
using PlayLink.Profiles;

namespace PlayLink.Studio;

public partial class MainWindow
{
    private UIElement DeviceDisplayControls()
    {
        var panel=Stack(Text("PlayLink screen (microSD)",20),
            Text("Watch firmware 0.4.4: press BOOT, then tap View to cycle picture and tile modes. Each choice saves automatically. This app preview does not send display choices over USB.",13));
        var high=new CheckBox { Content="High contrast on the PlayLink itself", IsChecked=VM.Display.DeviceHighContrast, Margin=new(0,8,0,12) };
        high.Click+=(_,_)=>Run(()=>
        {
            var previous=VM.Display.DeviceHighContrast;
            try { VM.Display.DeviceHighContrast=high.IsChecked==true; VM.Display.Save(VM.Store.Root); }
            catch { VM.Display.DeviceHighContrast=previous; high.IsChecked=previous; throw; }
            VM.SetStatus("PlayLink screen choice saved here. Export it to microSD to apply it on compatible firmware.");
        });
        panel.Children.Add(high);
        panel.Children.Add(Text("White tiles, black text, and stronger borders. Your pictures, phrases, volume and brightness stay the same. App-only image filters and larger labels are not exported.",13));
        panel.Children.Add(Button("Save PlayLink screen settings…",()=>
        {
            var dialog=new SaveFileDialog { Title="Save display.json in the microSD card root", FileName=DeviceDisplayConfiguration.FileName, Filter="PlayLink screen settings (display.json)|display.json", DefaultExt=".json", AddExtension=true };
            if(dialog.ShowDialog(this)!=true) return;
            if(!Path.GetFileName(dialog.FileName).Equals(DeviceDisplayConfiguration.FileName,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Use the filename display.json so the PlayLink can find it.");
            ProfileStore.AtomicWrite(dialog.FileName,DeviceDisplayConfiguration.Export(VM.Display.DeviceHighContrast));
            VM.SetStatus("Saved display.json. Safely eject the card, insert it with PlayLink powered off, then restart. Firmware 0.4.1+ is required. On 0.4.2+, a saved on-watch display choice takes priority; no device change has been confirmed.");
        }));
        panel.Children.Add(Text("Save display.json at the top level of the card, beside phrases.json if present. Safely eject it from Windows. Power off PlayLink before inserting/removing the card. Restart to load the choice. To return to normal, export with the box unchecked, or remove display.json and restart. The card must remain inserted for the choice to load at boot.",13));
        return panel;
    }
}

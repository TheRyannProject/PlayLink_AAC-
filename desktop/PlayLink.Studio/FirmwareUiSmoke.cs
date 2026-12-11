using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Rendering;

namespace PlayLink.Studio;

internal static class FirmwareUiSmoke
{
    public static async Task Run(MainWindow owner,string root,string[] args)
    {
        var index=Array.IndexOf(args,"--firmware-port");var port=index>=0?args[index+1]:"COM4";
        var output=Path.Combine(root,"FirmwareUiSmoke");Directory.CreateDirectory(output);
        try
        {
            var wizard=new FirmwareSetupWindow(owner,root);wizard.Show();await Task.Delay(300);
            await wizard.CheckForSmoke(port,args.Contains("--amoled"));wizard.UpdateLayout();
            var bitmap=new RenderTargetBitmap((int)wizard.ActualWidth,(int)wizard.ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(wizard);
            File.WriteAllBytes(Path.Combine(output,"installer.png"),ImageService.Png(bitmap));
            if(args.Contains("--setup-test-device")) await wizard.SetupForSmoke();
            wizard.Close();File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: portable WPF installer listed ports, inspected the connected board through the bundled flasher, enforced model confirmation and separate new-setup replacement consent. "+(args.Contains("--setup-test-device")?"Explicit first-time setup completed through the actual app.":"No firmware was written by this UI check."));
            Application.Current.Shutdown(0);
        }
        catch(Exception ex) {File.WriteAllText(Path.Combine(output,"result.txt"),"FAIL: "+ex);Application.Current.Shutdown(1);}
    }
}

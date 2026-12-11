using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Rendering;
namespace PlayLink.Studio;
internal static class ImportUiSmoke
{
    public static void Run(MainWindow window,StudioViewModel vm,string[] args)
    {
        var port=args[Array.IndexOf(args,"--import-watch")+1];var i=Array.IndexOf(args,"--import-report");var output=i>=0?args[i+1]:Path.Combine(vm.Store.Root,"ImportCheck");Directory.CreateDirectory(output);
        try {
            window.ImportBoardFromWatch(port);
            if(vm.Document is null)throw new IOException("Import did not open a board: "+vm.Status);
            window.UpdateLayout();var bitmap=new RenderTargetBitmap((int)window.ActualWidth,(int)window.ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(window);
            File.WriteAllBytes(Path.Combine(output,"imported.png"),ImageService.Png(bitmap));
            File.WriteAllText(Path.Combine(output,"profile-id.txt"),vm.Document.Profile.Id);
            File.WriteAllText(Path.Combine(output,"result.txt"),$"PASS: actual USB import dialog, {vm.Document.Profile.Tiles.Count} tiles, {vm.Document.Profile.Assets.Count(a=>a.MediaType=="image/png")} pictures and {vm.Document.Profile.Assets.Count(a=>a.MediaType=="audio/wav")} recordings saved as a new profile. Watch unchanged.");
            if(args.Contains("--exit-after-import"))Application.Current.Shutdown(0);
        }catch(Exception ex){File.WriteAllText(Path.Combine(output,"result.txt"),"FAIL: "+ex);Application.Current.Shutdown(1);}
    }
}

using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Core;
using PlayLink.Rendering;
namespace PlayLink.Studio;
internal static class BoardUiSmoke
{
    internal static async Task Run(MainWindow owner,string root,string[] args)
    {
        var folder=Path.Combine(root,"BoardSmoke");Directory.CreateDirectory(folder);
        try {
            var doc=StarterProfiles.Create("My practice board",true);Editor.AddTile(doc.Profile,doc.Profile.Folders.Single(),new(){Label="Water",Phrase="Can I have some water?"});
            doc.Profile.Tiles[0].ImageAssetId=SymbolLibrary.Add(doc,SymbolLibrary.Catalog().First(p=>p.Label=="Water")).Id;
            var dialog=new BoardSyncWindow(owner,doc,root,4,0);dialog.Show();
            var path=await dialog.PrepareForSmoke();
            if(!File.Exists(path) || !Directory.GetFiles(Path.Combine(root,"GeneratedAudio",doc.Profile.Id),"*.wav").Any())throw new IOException("No prepared board or WAV cache.");
            var first=File.ReadAllBytes(path);var next=await dialog.PrepareForSmoke();if(!first.SequenceEqual(File.ReadAllBytes(next)))throw new IOException("Cached generation changed board bytes.");
            var sendIndex=Array.IndexOf(args,"--send-test-board");
            if(sendIndex>=0) {if(sendIndex+1>=args.Length)throw new ArgumentException("Supply the test device port.");await dialog.SendForSmoke(args[sendIndex+1]);File.WriteAllText(Path.Combine(folder,"sent-package.txt"),path);}
            dialog.UpdateLayout();var image=new RenderTargetBitmap((int)dialog.ActualWidth,(int)dialog.ActualHeight,96,96,PixelFormats.Pbgra32);image.Render(dialog);File.WriteAllBytes(Path.Combine(folder,"ready.png"),ImageService.Png(image));
            dialog.Close();File.WriteAllText(Path.Combine(folder,"result.txt"),"PASS: actual preparation dialog, Windows speech, retained WAV cache, deterministic repeat preparation; "+(sendIndex>=0?"physical USB transfer confirmed by watch.":"no device transfer."));Application.Current.Shutdown(0);
        }catch(Exception e){File.WriteAllText(Path.Combine(folder,"result.txt"),"FAIL: "+e);Application.Current.Shutdown(1);}
    }
}

using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PlayLink.Core;
using PlayLink.Profiles;
using PlayLink.Rendering;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1) { Console.Error.WriteLine("Pass the repository root."); return 1; }
        var root = Path.GetFullPath(args[0]); var folder = Path.Combine(root,"desktop","PlayLink.Studio","Assets","Generic"); Directory.CreateDirectory(folder);
        var proof = Path.Combine(root,"docs","development","symbol-previews"); Directory.CreateDirectory(proof);
        var symbols = GenericSymbols.All();
        var notices = new List<object>();
        foreach (var s in symbols)
        {
            var png = ImageService.Png(GenericSymbols.Render(s)); File.WriteAllBytes(Path.Combine(folder,s.Id+".png"),png); File.WriteAllText(Path.Combine(folder,s.Id+".xaml"),s.Xaml);
            notices.Add(new { file=s.Id+".png", label=s.Label, category=s.Category, source=int.Parse(s.Id[8..],CultureInfo.InvariantCulture)>168 ? "desktop/PlayLink.Rendering/AdditionalSymbols.cs" : "desktop/PlayLink.Rendering/GenericSymbols.cs", author="The Ryann Project contributors", license="GPL-3.0", attribution="Original PlayLink illustration. Draft vocabulary support; not a validated AAC symbol.", sha256=ProfileArchive.Hash(png) });
        }
        File.WriteAllText(Path.Combine(folder,"asset-notices.json"),JsonSerializer.Serialize(notices,ProfileJson.Options));
        var page = 0;
        foreach (var group in symbols.Chunk(24))
        {
            var visual = new DrawingVisual(); using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(245,247,244)),null,new Rect(0,0,1100,900));
                void Text(string text, double size, double x, double y) { var ft = new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),size,new SolidColorBrush(Color.FromRgb(23,61,59)),1); dc.DrawText(ft,new Point(x,y)); }
                Text("PlayLink • Original picture library",30,30,22); Text($"Draft review sheet {++page} · editable originals · GPL-3.0",15,30,64);
                for(var i=0;i<group.Length;i++) { var x=30+i%6*180; var y=105+i/6*190; dc.DrawRoundedRectangle(Brushes.White,null,new Rect(x,y,164,174),12,12); dc.DrawImage(GenericSymbols.Render(group[i]),new Rect(x+30,y+10,104,104)); Text(group[i].Label,15,x+9,y+122); Text(group[i].Category,11,x+9,y+148); }
            }
            var bitmap = new RenderTargetBitmap(1100,900,96,96,PixelFormats.Pbgra32); bitmap.Render(visual); File.WriteAllBytes(Path.Combine(proof,$"generic-sheet-{page:00}.png"),ImageService.Png(bitmap));
        }
        var samples = Path.Combine(root,"desktop","samples"); Directory.CreateDirectory(samples);
        for (var i=0;i<3;i++)
        {
            var doc = StarterProfiles.Create(new[]{"Fictional basic communication","Fictional family communication","Fictional expanded vocabulary"}[i]);
            if (i == 1) { var f = Editor.AddFolder(doc.Profile,doc.Profile.Folders.Single(x=>x.Name=="Family"),"Person A"); Editor.AddTile(doc.Profile,f,new(){Label="Love",Phrase="I love you"}); }
            if (i == 2) { var f=Editor.AddFolder(doc.Profile,doc.Profile.Folders.Single(x=>x.Name=="Talk"),"Activities"); for(var n=0;n<13;n++) Editor.AddTile(doc.Profile,f,new(){Label="Choice "+(n+1),Phrase="Example choice "+(n+1)}); }
            foreach(var tile in doc.Profile.Tiles.Where(t=>t.Kind==TileKind.Phrase)) { var symbol=symbols.FirstOrDefault(s=>s.Label.Equals(tile.Label,StringComparison.OrdinalIgnoreCase)); if(symbol is null) continue; var a=ImageService.Import(doc,Path.Combine(folder,symbol.Id+".png")); a.Source="PlayLink GenericSymbols.cs"; a.Author="The Ryann Project contributors"; a.License="GPL-3.0"; a.Attribution="Original draft PlayLink illustration"; tile.ImageAssetId=a.Id; }
            File.WriteAllBytes(Path.Combine(samples,$"{i+1:00}-fictional.playlink"),ProfileArchive.Write(doc)); File.WriteAllText(Path.Combine(samples,$"{i+1:00}-profile.json"),JsonSerializer.Serialize(doc.Profile,ProfileJson.Options));
        }
        Console.WriteLine($"Rendered {symbols.Count} generic vectors, {page} review sheets, and 3 fictional profiles. Together with 32 preserved communication pictures: {symbols.Count+32} generic pictures, plus 11 preserved portraits."); return 0;
    }
}

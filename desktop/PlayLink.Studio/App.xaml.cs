using System.IO;
using System.Windows;

namespace PlayLink.Studio;
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            var rootIndex = Array.IndexOf(e.Args, "--data-root");
            var root = rootIndex >= 0 && rootIndex + 1 < e.Args.Length ? e.Args[rootIndex + 1] : null;
            var vm = new StudioViewModel(root); var window = new MainWindow(vm); MainWindow = window; window.Show();
            var openIndex = Array.IndexOf(e.Args, "--open-board");
            if (openIndex >= 0 && openIndex + 1 < e.Args.Length) { vm.Open(e.Args[openIndex + 1]); window.Go("Communication Editor"); }
            if(e.Args.Contains("--prepare-saved-board"))
                window.Dispatcher.BeginInvoke(new Action(async()=>await PrepareSavedBoard.Run(window,vm,e.Args)));
            else if(e.Args.Contains("--import-watch"))
                window.Dispatcher.BeginInvoke(new Action(()=>ImportUiSmoke.Run(window,vm,e.Args)));
            else if (e.Args.Contains("--smoke"))
                window.Dispatcher.BeginInvoke(new Action(() => SmokeCheck.Run(window, vm, e.Args)));
            else if(e.Args.Contains("--board-ui-smoke"))
                window.Dispatcher.BeginInvoke(new Action(async()=>await BoardUiSmoke.Run(window,vm.Store.Root,e.Args)));
            else if(e.Args.Contains("--firmware-ui-smoke"))
                window.Dispatcher.BeginInvoke(new Action(async()=>await FirmwareUiSmoke.Run(window,vm.Store.Root,e.Args)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        { MessageBox.Show("PlayLink Studio could not start. Check access to its local storage folder.\n\n" + ex.Message, "PlayLink Studio"); Shutdown(1); }
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PlayLink.Core;

namespace PlayLink.Studio;

public partial class MainWindow
{
    private sealed record TileDrag(string ProfileId, string FolderId, string TileId);

    private void EnableTileDrag(Button button, Tile? tile, int visibleSlot)
    {
        if (VM.Section != "Communication Editor") return;
        Point? start = null;
        button.AllowDrop = true;
        button.PreviewMouseLeftButtonDown += (_, e) => start = e.GetPosition(this);
        button.PreviewMouseLeftButtonUp += (_, _) => start = null;
        button.PreviewMouseMove += (_, e) =>
        {
            if (tile is null || start is not Point origin || e.LeftButton != MouseButtonState.Pressed) return;
            var point = e.GetPosition(this);
            if (Math.Abs(point.X - origin.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(point.Y - origin.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            start = null;
            e.Handled = true;
            button.ReleaseMouseCapture();
            DragDrop.DoDragDrop(button, new TileDrag(VM.Document!.Profile.Id, VM.Navigator!.FolderId, tile.Id), DragDropEffects.Move);
        };
        bool Accept(DragEventArgs e) => e.Data.GetData(typeof(TileDrag)) is TileDrag drag &&
            drag.ProfileId == VM.Document?.Profile.Id && drag.FolderId == VM.Navigator?.FolderId &&
            VM.Document.Profile.Tiles.Any(t => t.Id == drag.TileId) &&
            (tile is not null || VM.Display.TileCount == 4);
        var border = button.BorderBrush;
        var thickness = button.BorderThickness;
        void Reset() { button.BorderBrush = border; button.BorderThickness = thickness; }
        button.DragOver += (_, e) =>
        {
            var valid = Accept(e);
            e.Effects = valid ? DragDropEffects.Move : DragDropEffects.None;
            if (valid) { button.BorderBrush = Brushes.DodgerBlue; button.BorderThickness = new(5); }
            else Reset();
            e.Handled = true;
        };
        button.DragLeave += (_, _) => Reset();
        button.Drop += (_, e) =>
        {
            Reset(); e.Handled = true;
            if (!Accept(e)) return;
            var drag = (TileDrag)e.Data.GetData(typeof(TileDrag));
            Run(() =>
            {
                VM.Navigator!.MoveTileHere(drag.TileId, visibleSlot);
                VM.SelectedTile = VM.Document!.Profile.Tiles.Single(t => t.Id == drag.TileId);
                VM.MarkDirty(); VM.Refresh();
                VM.SetStatus("Tile moved. Save changes, then Send to watch when ready.");
            });
        };
    }
}

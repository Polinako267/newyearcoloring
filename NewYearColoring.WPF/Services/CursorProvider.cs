using System.Windows.Input;

namespace NewYearColoring.WPF.Services
{
    public static class CursorProvider
    {
        public static Cursor ForTool(string tool) => tool switch
        {
            "Brush" => Cursors.Pen,
            "Eraser" => Cursors.Hand,
            "Pipette" => Cursors.Cross,
            "Fill" => Cursors.Arrow,
            _ => Cursors.Arrow
        };
    }
}

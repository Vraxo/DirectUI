using System.Numerics;

namespace DirectUI;

internal class DataGridState
{
    public int Id { get; set; }
    public List<float> ColumnWidths { get; set; } = new();
    public Vector2 ScrollOffset { get; set; } = Vector2.Zero;
    public int ResizingColumnIndex { get; set; } = -1;

    public int SortColumnIndex { get; set; } = -1;
    public bool SortAscending { get; set; } = true;

    public float ColumnResizeStartWidth { get; set; }
    public float DragStartMouseX { get; set; }
}
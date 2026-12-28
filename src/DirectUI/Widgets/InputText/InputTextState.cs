namespace DirectUI;

internal record struct LineEditUndoRecord(string Text, int CaretPosition, int SelectionAnchor, float ScrollPixelOffset);

internal class InputTextState
{
    internal int CaretPosition;
    internal int SelectionAnchor;

    internal bool HasSelection => CaretPosition != SelectionAnchor;
    internal int SelectionStart => Math.Min(CaretPosition, SelectionAnchor);
    internal int SelectionEnd => Math.Max(CaretPosition, SelectionAnchor);

    internal float ScrollPixelOffset;

    internal float BlinkTimer;
    internal bool IsBlinkOn = true;

    internal readonly Stack<LineEditUndoRecord> UndoStack = new();
    internal readonly Stack<LineEditUndoRecord> RedoStack = new();
    internal const int HistoryLimit = 50;
}
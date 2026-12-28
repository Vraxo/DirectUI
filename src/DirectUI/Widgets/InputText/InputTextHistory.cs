using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextHistory
{
    internal static void PushUndoState(string text, InputTextState state)
    {
        var lastState = state.UndoStack.Count > 0 ? state.UndoStack.Peek() : default;
        if (state.UndoStack.Count > 0 && lastState.Text == text && lastState.CaretPosition == state.CaretPosition && lastState.SelectionAnchor == state.SelectionAnchor) return;

        if (state.UndoStack.Count >= InputTextState.HistoryLimit) state.UndoStack.Pop();
        state.UndoStack.Push(new LineEditUndoRecord(text, state.CaretPosition, state.SelectionAnchor, state.ScrollPixelOffset));
        state.RedoStack.Clear();
    }

    internal static void Undo(ref string text, InputTextState state)
    {
        if (state.UndoStack.Count == 0) return;
        state.RedoStack.Push(new LineEditUndoRecord(text, state.CaretPosition, state.SelectionAnchor, state.ScrollPixelOffset));
        var lastState = state.UndoStack.Pop();
        text = lastState.Text;
        state.CaretPosition = lastState.CaretPosition;
        state.SelectionAnchor = lastState.SelectionAnchor;
        state.ScrollPixelOffset = lastState.ScrollPixelOffset;
    }

    internal static void Redo(ref string text, InputTextState state)
    {
        if (state.RedoStack.Count == 0) return;
        state.UndoStack.Push(new LineEditUndoRecord(text, state.CaretPosition, state.SelectionAnchor, state.ScrollPixelOffset));
        var nextState = state.RedoStack.Pop();
        text = nextState.Text;
        state.CaretPosition = nextState.CaretPosition;
        state.SelectionAnchor = nextState.SelectionAnchor;
        state.ScrollPixelOffset = nextState.ScrollPixelOffset;
    }
}

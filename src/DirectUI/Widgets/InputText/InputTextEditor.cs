using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextEditor
{
    internal static (bool textChanged, bool enterPressed) ProcessInput(ref string text, InputTextState state, Vector2 size, int maxLength, Vector2 textMargin, InputState input)
    {
        bool textChanged = false;
        bool enterPressed = false;

        state.BlinkTimer += UI.Context.DeltaTime;

        if (state.BlinkTimer > 0.5f)
        {
            state.BlinkTimer = 0;
            state.IsBlinkOn = !state.IsBlinkOn;
            UI.MarkFullFrameDirty();
        }

        bool isCtrlHeld = input.HeldKeys.Contains(Keys.Control);
        bool isShiftHeld = input.HeldKeys.Contains(Keys.Shift);

        if (input.TypedCharacters.Any())
        {


            InputTextHistory.PushUndoState(text, state);

            if (state.HasSelection)
            {
                text = text.Remove(state.SelectionStart, state.SelectionEnd - state.SelectionStart);
                state.CaretPosition = state.SelectionStart;
                textChanged = true;
            }

            var chars = input.TypedCharacters.ToArray();

            StringBuilder debug = new StringBuilder();
            debug.AppendLine("=== RAW INPUT DEBUG ===");
            debug.AppendLine($"Character count: {chars.Length}");

            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                debug.AppendLine($"Char {i}: '{c}' (U+{(ushort)c:X4}) - High: {char.IsHighSurrogate(c)}, Low: {char.IsLowSurrogate(c)}");

                if (c >= '\uE000' && c <= '\uF8FF')
                {
                    int possibleEmojiCode = c + 0x1000;
                    debug.AppendLine($"  PUA character - possible emoji: U+{possibleEmojiCode:X4}");
                }
            }

            System.Diagnostics.Debug.WriteLine(debug.ToString());

            string typedString = string.Concat(chars.Select(c => InputTextEmojiCorrection.CorrectPuaCharacter(c)));

            System.Diagnostics.Debug.WriteLine($"After PUA correction: '{typedString}' (Length: {typedString.Length})");

            StringInfo si = new StringInfo(typedString);
            for (int i = 0; i < si.LengthInTextElements; i++)
            {
                string grapheme = si.SubstringByTextElements(i, 1);

                if (text.Length + grapheme.Length > maxLength)
                    break;

                text = text.Insert(state.CaretPosition, grapheme);
                state.CaretPosition += grapheme.Length;
                textChanged = true;

                System.Diagnostics.Debug.WriteLine($"Inserted corrected grapheme: '{grapheme}' (Length: {grapheme.Length})");
            }

            if (textChanged)
            {
                state.SelectionAnchor = state.CaretPosition;
            }
        }

        foreach (var key in input.PressedKeys)
        {
            bool hasTextChangedThisKey = false;
            InputTextHistory.PushUndoState(text, state);
            switch (key)
            {
                case Keys.Enter:
                    enterPressed = true;
                    break;
                case Keys.A when isCtrlHeld:
                    state.SelectionAnchor = 0;
                    state.CaretPosition = text.Length;
                    break;
                case Keys.Backspace:
                    if (state.HasSelection)
                    {
                        text = text.Remove(state.SelectionStart, state.SelectionEnd - state.SelectionStart);
                        state.CaretPosition = state.SelectionStart;
                        hasTextChangedThisKey = true;
                    }
                    else if (state.CaretPosition > 0)
                    {
                        if (isCtrlHeld)
                        {
                            int removeCount = state.CaretPosition - InputTextNavigation.FindPreviousWordStart(text, state.CaretPosition);
                            text = text.Remove(state.CaretPosition - removeCount, removeCount);
                            state.CaretPosition -= removeCount;
                        }
                        else
                        {
                            int prevBoundary = InputTextNavigation.FindPreviousGraphemeBoundary(text, state.CaretPosition);
                            int graphemeLength = state.CaretPosition - prevBoundary;
                            text = text.Remove(prevBoundary, graphemeLength);
                            state.CaretPosition = prevBoundary;
                        }
                        hasTextChangedThisKey = true;
                    }
                    if (hasTextChangedThisKey) state.SelectionAnchor = state.CaretPosition;
                    break;
                case Keys.Delete:
                    if (state.HasSelection)
                    {
                        text = text.Remove(state.SelectionStart, state.SelectionEnd - state.SelectionStart);
                        state.CaretPosition = state.SelectionStart;
                        hasTextChangedThisKey = true;
                    }
                    else if (state.CaretPosition < text.Length)
                    {
                        if (isCtrlHeld)
                        {
                            int removeCount = InputTextNavigation.FindNextWordEnd(text, state.CaretPosition) - state.CaretPosition;
                            text = text.Remove(state.CaretPosition, removeCount);
                        }
                        else
                        {
                            int nextBoundary = InputTextNavigation.FindNextGraphemeBoundary(text, state.CaretPosition);
                            int graphemeLength = nextBoundary - state.CaretPosition;
                            text = text.Remove(state.CaretPosition, graphemeLength);
                        }
                        hasTextChangedThisKey = true;
                    }
                    if (hasTextChangedThisKey) state.SelectionAnchor = state.CaretPosition;
                    break;
                case Keys.LeftArrow:
                    if (isShiftHeld)
                    {
                        var newPos = isCtrlHeld ? InputTextNavigation.FindPreviousWordStart(text, state.CaretPosition) : InputTextNavigation.FindPreviousGraphemeBoundary(text, state.CaretPosition);
                        state.CaretPosition = newPos;
                    }
                    else
                    {
                        var newPos = state.HasSelection ? state.SelectionStart : (isCtrlHeld ? InputTextNavigation.FindPreviousWordStart(text, state.CaretPosition) : InputTextNavigation.FindPreviousGraphemeBoundary(text, state.CaretPosition));
                        state.CaretPosition = newPos;
                        state.SelectionAnchor = state.CaretPosition;
                    }
                    break;
                case Keys.RightArrow:
                    if (isShiftHeld)
                    {
                        var newPos = isCtrlHeld ? InputTextNavigation.FindNextWordEnd(text, state.CaretPosition) : InputTextNavigation.FindNextGraphemeBoundary(text, state.CaretPosition);
                        state.CaretPosition = newPos;
                    }
                    else
                    {
                        var newPos = state.HasSelection ? state.SelectionEnd : (isCtrlHeld ? InputTextNavigation.FindNextWordEnd(text, state.CaretPosition) : InputTextNavigation.FindNextGraphemeBoundary(text, state.CaretPosition));
                        state.CaretPosition = newPos;
                        state.SelectionAnchor = state.CaretPosition;
                    }
                    break;
                case Keys.Home:
                    state.CaretPosition = 0;
                    if (!isShiftHeld) state.SelectionAnchor = state.CaretPosition;
                    break;
                case Keys.End:
                    state.CaretPosition = text.Length;
                    if (!isShiftHeld) state.SelectionAnchor = state.CaretPosition;
                    break;
                case Keys.Z when isCtrlHeld: InputTextHistory.Undo(ref text, state); hasTextChangedThisKey = true; break;
                case Keys.Y when isCtrlHeld: InputTextHistory.Redo(ref text, state); hasTextChangedThisKey = true; break;
            }
            if (hasTextChangedThisKey) textChanged = true;
        }

        state.CaretPosition = Math.Clamp(state.CaretPosition, 0, text.Length);

        if (textChanged || input.PressedKeys.Any(k => k is Keys.LeftArrow or Keys.RightArrow or Keys.Home or Keys.End || (k == Keys.A && isCtrlHeld)))
        {
            InputTextNavigation.UpdateView(text, state, size, textMargin);
            state.IsBlinkOn = true;
            state.BlinkTimer = 0;
        }

        return (textChanged, enterPressed);
    }
}

using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextNavigation
{
    internal static int GetCaretPositionFromMouse(Vector2 mousePos, string text, InputTextState state, bool isPassword, char passwordChar, ButtonStyle style, Rect widgetBounds, Vector2 textMargin, ITextService textService)
    {
        var textForHitTest = isPassword ? new string(passwordChar, text.Length) : text;
        var contentRectForHitTest = new Rect(
            widgetBounds.X + textMargin.X,
            widgetBounds.Y + textMargin.Y,
            Math.Max(0, widgetBounds.Width - textMargin.X * 2),
            Math.Max(0, widgetBounds.Height - textMargin.Y * 2)
        );

        var textLayout = textService.GetTextLayout(textForHitTest, style, new(float.MaxValue, widgetBounds.Height), new Alignment(HAlignment.Left, VAlignment.Center));
        if (textLayout is null) return state.CaretPosition;

        float relativeClickX = mousePos.X - contentRectForHitTest.Left + state.ScrollPixelOffset;
        float relativeClickY = mousePos.Y - contentRectForHitTest.Top;
        var hitTestResult = textLayout.HitTestPoint(new Vector2(relativeClickX, relativeClickY));

        int newCaretPos = hitTestResult.TextPosition;
        if (hitTestResult.IsTrailingHit) newCaretPos++;
        return Math.Clamp(newCaretPos, 0, text.Length);
    }

    internal static int FindPreviousWordStart(string text, int currentPos)
    {
        if (currentPos == 0) return 0;
        int pos = currentPos - 1;
        while (pos > 0 && char.IsWhiteSpace(text[pos])) pos--;
        while (pos > 0 && !char.IsWhiteSpace(text[pos - 1])) pos--;
        return pos;
    }

    internal static int FindNextWordEnd(string text, int currentPos)
    {
        if (currentPos >= text.Length) return text.Length;
        int pos = currentPos;
        while (pos < text.Length && char.IsWhiteSpace(text[pos])) pos++;
        while (pos < text.Length && !char.IsWhiteSpace(text[pos])) pos++;
        while (pos < text.Length && char.IsWhiteSpace(text[pos])) pos++;
        return pos;
    }

    internal static int FindNextGraphemeBoundary(string text, int currentPosition)
    {
        if (currentPosition >= text.Length) return text.Length;

        StringInfo si = new StringInfo(text);
        int textElementIndex = 0;
        int charIndex = 0;

        while (charIndex <= currentPosition && textElementIndex < si.LengthInTextElements)
        {
            string element = si.SubstringByTextElements(textElementIndex, 1);
            if (charIndex + element.Length > currentPosition)
            {
                return charIndex + element.Length;
            }
            charIndex += element.Length;
            textElementIndex++;
        }

        return text.Length;
    }

    internal static int FindPreviousGraphemeBoundary(string text, int currentPosition)
    {
        if (currentPosition <= 0) return 0;

        StringInfo si = new StringInfo(text);
        int textElementIndex = 0;
        int charIndex = 0;

        while (charIndex < currentPosition && textElementIndex < si.LengthInTextElements)
        {
            string element = si.SubstringByTextElements(textElementIndex, 1);
            int nextCharIndex = charIndex + element.Length;

            if (nextCharIndex >= currentPosition)
            {
                return charIndex;
            }

            charIndex = nextCharIndex;
            textElementIndex++;
        }

        return currentPosition;
    }

    internal static void UpdateView(string text, InputTextState state, Vector2 size, Vector2 textMargin)
    {
        float availableWidth = size.X - textMargin.X * 2;
        var style = new ButtonStyle();

        var textLayout = UI.Context.TextService.GetTextLayout(text, style, new(float.MaxValue, size.Y), new Alignment(HAlignment.Left, VAlignment.Center));
        if (textLayout is null) return;

        var hitTestMetrics = textLayout.HitTestTextPosition(state.CaretPosition, false);
        float caretAbsoluteX = hitTestMetrics.Point.X;

        float viewStart = state.ScrollPixelOffset;
        float viewEnd = state.ScrollPixelOffset + availableWidth;
        const float caretWidth = 1.0f;
        const float caretVisibilityPadding = 1.0f;

        if (caretAbsoluteX + caretWidth > viewEnd)
        {
            state.ScrollPixelOffset = (caretAbsoluteX + caretWidth + caretVisibilityPadding) - availableWidth;
        }
        else if (caretAbsoluteX < viewStart)
        {
            state.ScrollPixelOffset = caretAbsoluteX;
        }

        float maxScroll = Math.Max(0, textLayout.Size.X + caretWidth + caretVisibilityPadding - availableWidth);
        state.ScrollPixelOffset = Math.Clamp(state.ScrollPixelOffset, 0, maxScroll);
    }
}

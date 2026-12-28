using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextRenderer
{
    internal static void DrawSelectionHighlight(string text, InputTextState state, ButtonStyle style, Rect contentRect)
    {
        if (!state.HasSelection) return;

        var textService = UI.Context.TextService;
        var renderer = UI.Context.Renderer;

        var textLayout = textService.GetTextLayout(text, style, new(float.MaxValue, contentRect.Height), new Alignment(HAlignment.Left, VAlignment.Center));
        if (textLayout is null) return;

        var selectionStartMetrics = textLayout.HitTestTextPosition(state.SelectionStart, false);
        var selectionEndMetrics = textLayout.HitTestTextPosition(state.SelectionEnd, false);

        float startX = contentRect.Left + selectionStartMetrics.Point.X - state.ScrollPixelOffset;
        float endX = contentRect.Left + selectionEndMetrics.Point.X - state.ScrollPixelOffset;
        float width = endX - startX;

        if (width <= 0) return;

        Rect highlightRect = new(startX, contentRect.Top, width, contentRect.Height);

        var selectionColor = DefaultTheme.Accent;
        selectionColor.A = 100;
        var selectionStyle = new BoxStyle { FillColor = selectionColor, Roundness = 0f, BorderLength = 0f };

        renderer.DrawBox(highlightRect, selectionStyle);
    }

    internal static void DrawVisibleText(string fullText, InputTextState state, Vector2 size, ButtonStyle style, Vector2 contentTopLeft)
    {
        if (string.IsNullOrEmpty(fullText)) return;

        var context = UI.Context;
        var renderer = context.Renderer;
        var textService = context.TextService;

        var textLayout = textService.GetTextLayout(fullText, style, new(float.MaxValue, size.Y),
            new Alignment(HAlignment.Left, VAlignment.Center));
        if (textLayout is null) return;

        const float yOffsetCorrection = -1.5f;
        Vector2 drawOrigin = new Vector2(contentTopLeft.X - state.ScrollPixelOffset, contentTopLeft.Y + yOffsetCorrection);

        renderer.DrawText(drawOrigin, fullText, style,
            new Alignment(HAlignment.Left, VAlignment.Center),
            new Vector2(float.MaxValue, size.Y), style.FontColor);
    }

    internal static void DrawCaret(string text, InputTextState state, Vector2 size, ButtonStyle style, Rect contentRect)
    {
        var textService = UI.Context.TextService;
        var renderer = UI.Context.Renderer;

        var textLayout = textService.GetTextLayout(text, style, new(float.MaxValue, size.Y), new Alignment(HAlignment.Left, VAlignment.Center));
        if (textLayout is null) return;

        var hitTestMetrics = textLayout.HitTestTextPosition(state.CaretPosition, false);
        float caretX = contentRect.Left + hitTestMetrics.Point.X - state.ScrollPixelOffset;
        Rect caretRect = new(caretX, contentRect.Top, 1, contentRect.Height);
        renderer.DrawBox(caretRect, new BoxStyle { FillColor = style.FontColor, Roundness = 0f, BorderLength = 0f });
    }
}

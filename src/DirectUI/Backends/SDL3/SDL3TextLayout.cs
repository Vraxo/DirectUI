using DirectUI.Core;
using SDL3;
using System.Numerics;

namespace DirectUI.Backends.SDL3;

internal unsafe class SDL3TextLayout : ITextLayout
{
    public Vector2 Size { get; }
    public string Text { get; }

    private readonly nint _fontPtr;

    public SDL3TextLayout(string text, nint fontPtr)
    {
        Text = text;
        _fontPtr = fontPtr;

        if (!string.IsNullOrEmpty(text) && fontPtr != nint.Zero)
        {
            if (TTF.GetStringSize(fontPtr, text, 0, out int w, out int h))
            {
                Size = new Vector2(w, h);
            }
            else
            {
                Console.WriteLine($"Error measuring text '{text}': {SDL.GetError()}");
                Size = Vector2.Zero;
            }
        }
        else
        {
            Size = Vector2.Zero;
        }
    }

    public TextHitTestMetrics HitTestTextPosition(int textPosition, bool isTrailingHit)
    {
        if (string.IsNullOrEmpty(Text)) return new TextHitTestMetrics(Vector2.Zero, Vector2.Zero);

        float approxCharWidth = Size.X / Math.Max(1, Text.Length);
        float x = textPosition * approxCharWidth;
        float width = approxCharWidth;

        if (isTrailingHit) x += approxCharWidth;

        x = Math.Clamp(x, 0, Size.X);

        return new TextHitTestMetrics(new Vector2(x, 0), new Vector2(width, Size.Y));
    }

    public TextHitTestResult HitTestPoint(Vector2 point)
    {
        if (string.IsNullOrEmpty(Text))
        {
            return new TextHitTestResult(0, false, false, new TextHitTestMetrics(Vector2.Zero, Vector2.Zero));
        }

        bool isInside = point.X >= 0 && point.X <= Size.X && point.Y >= 0 && point.Y <= Size.Y;

        float approxCharWidth = (Text.Length > 0) ? Size.X / Text.Length : 0;
        int textPosition = 0;
        bool isTrailingHit = false;

        if (approxCharWidth > 0)
        {
            textPosition = (int)(point.X / approxCharWidth);
            isTrailingHit = (point.X % approxCharWidth) > (approxCharWidth / 2f);
        }

        textPosition = Math.Clamp(textPosition, 0, Text.Length);
        if (isTrailingHit && textPosition < Text.Length)
        {
            textPosition++;
        }
        textPosition = Math.Clamp(textPosition, 0, Text.Length);

        float hitMetricX = (textPosition == 0) ? 0 : (textPosition * approxCharWidth);
        if (isTrailingHit && textPosition > 0) hitMetricX -= approxCharWidth;

        return new TextHitTestResult(textPosition, isTrailingHit, isInside,
            new TextHitTestMetrics(new Vector2(hitMetricX, 0), new Vector2(approxCharWidth, Size.Y)));
    }

    public void Dispose()
    {
    }
}
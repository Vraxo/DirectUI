using System.Numerics;
using Vortice.Direct2D1;

namespace DirectUI.Core;

public interface IRenderer
{
    Vector2 RenderTargetSize { get; }

    void DrawLine(Vector2 p1, Vector2 p2, Color color, float strokeWidth);

    void DrawBox(Vortice.Mathematics.Rect rect, BoxStyle style);

    void DrawText(Vector2 origin, string text, ButtonStyle style, Alignment alignment, Vector2 maxSize, Color color);

    void DrawImage(byte[] imageData, string imageKey, Vortice.Mathematics.Rect destination);

    void PushClipRect(Vortice.Mathematics.Rect rect, AntialiasMode antialiasMode = AntialiasMode.PerPrimitive);

    void PopClipRect();

    void Flush();
}
using System.Numerics;
using Vortice.Mathematics;

namespace DirectUI;

public static partial class UI
{
    public static void Image(string id, byte[] imageData, Vector2 size)
    {
        if (!IsContextValid() || imageData is null || imageData.Length == 0)
        {
            Context.Layout.AdvanceLayout(size);
            return;
        }

        var context = Context;
        var scale = context.UIScale;
        var logicalSize = size;
        var physicalSize = logicalSize * scale;
        var drawPos = context.Layout.ApplyLayout(Vector2.Zero);
        var bounds = new Rect(drawPos.X, drawPos.Y, physicalSize.X, physicalSize.Y);

        if (!context.Layout.IsRectVisible(bounds))
        {
            context.Layout.AdvanceLayout(logicalSize);
            return;
        }

        context.Renderer.DrawImage(imageData, id, bounds);

        context.Layout.AdvanceLayout(logicalSize);
    }
}
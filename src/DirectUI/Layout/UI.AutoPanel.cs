using System.Numerics;
using Vortice.Mathematics;

namespace DirectUI;

public static partial class UI
{
    public static Rect AutoPanel(
        string id,
        float logicalWidth,
        Action<float> drawContent,
        BoxStyle? style = null,
        Vector2 padding = default,
        float gap = 5f)
    {
        if (!IsContextValid()) return default;

        int intId = id.GetHashCode();
        var context = Context;
        var scale = context.UIScale;

        Vector2 finalPadding = (padding == default) ? new Vector2(5, 5) : padding;
        float innerContentLogicalWidth = logicalWidth - finalPadding.X * 2;
        if (innerContentLogicalWidth < 0) innerContentLogicalWidth = 0;

        var contentLogicalSize = CalculateLayout(() =>
        {
            BeginVBoxContainer(id + "_calc", Vector2.Zero, gap);
            drawContent(innerContentLogicalWidth);
            EndVBoxContainer();
        });

        float contentLogicalHeight = contentLogicalSize.Y;
        var panelLogicalSize = new Vector2(logicalWidth, contentLogicalHeight + finalPadding.Y * 2);

        var panelLogicalPosition = context.Layout.GetCurrentPosition();
        var panelPhysicalPosition = panelLogicalPosition * scale;
        var panelPhysicalSize = panelLogicalSize * scale;
        var panelBounds = new Rect(panelPhysicalPosition.X, panelPhysicalPosition.Y, panelPhysicalSize.X, panelPhysicalSize.Y);

        if (!context.Layout.IsRectVisible(panelBounds))
        {
            context.Layout.AdvanceLayout(panelLogicalSize);
            return panelBounds;
        }

        var finalStyle = style ?? new BoxStyle { FillColor = new Color(30, 30, 30, 255), Roundness = 0.1f, BorderLength = 0f };
        context.Renderer.DrawBox(panelBounds, finalStyle);

        var contentLogicalPosition = panelLogicalPosition + finalPadding;
        var contentPhysicalPosition = contentLogicalPosition * scale;
        var contentPhysicalSize = new Vector2(innerContentLogicalWidth, contentLogicalHeight) * scale;
        var contentClipRect = new Rect(contentPhysicalPosition.X, contentPhysicalPosition.Y, contentPhysicalSize.X, contentPhysicalSize.Y);

        bool pushedClip = false;
        if (contentClipRect.Width > 0 && contentClipRect.Height > 0)
        {
            context.Renderer.PushClipRect(contentClipRect);
            context.Layout.PushClipRect(contentClipRect);
            pushedClip = true;
        }

        BeginVBoxContainer(id + "_draw", contentLogicalPosition, gap);
        drawContent(innerContentLogicalWidth);
        EndVBoxContainer(advanceParentLayout: false);

        if (pushedClip)
        {
            context.Layout.PopClipRect();
            context.Renderer.PopClipRect();
        }

        context.Layout.AdvanceLayout(panelLogicalSize);

        return panelBounds;
    }
}
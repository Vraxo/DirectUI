using System.Numerics;
using Vortice.Mathematics;

namespace DirectUI;

public static partial class UI
{
    public static bool Knob(
        string id,
        ref float currentValue,
        float minValue,
        float maxValue,
        float radius = 24f,
        KnobStyle? theme = null,
        bool disabled = false,
        float sensitivity = 0.005f)
    {
        if (!IsContextValid()) return false;

        int intId = id.GetHashCode();
        var knobInstance = State.GetOrCreateElement<InternalKnobLogic>(intId);

        Vector2 size = new(radius * 2, radius * 2);
        Vector2 drawPos = Context.Layout.GetCurrentPosition();

        if (Context.Layout.IsInLayoutContainer() && Context.Layout.PeekContainer() is HBoxContainerState hbox)
        {
            if (hbox.VerticalAlignment != VAlignment.Top && hbox.FixedRowHeight.HasValue)
            {
                float yOffset = 0;
                switch (hbox.VerticalAlignment)
                {
                    case VAlignment.Center:
                        yOffset = (hbox.FixedRowHeight.Value - size.Y) / 2f;
                        break;
                    case VAlignment.Bottom:
                        yOffset = hbox.FixedRowHeight.Value - size.Y;
                        break;
                }
                drawPos.Y += yOffset;
            }
        }

        Rect widgetBounds = new(drawPos.X, drawPos.Y, size.X, size.Y);

        if (!Context.Layout.IsRectVisible(widgetBounds))
        {
            Context.Layout.AdvanceLayout(size);
            return false;
        }

        bool valueChanged = knobInstance.UpdateAndDraw(
            intId,
            ref currentValue,
            minValue,
            maxValue,
            radius,
            drawPos,
            theme,
            disabled,
            sensitivity);

        Context.Layout.AdvanceLayout(size);
        return valueChanged;
    }
}
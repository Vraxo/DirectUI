using DirectUI.Animation;
using System.Numerics;
using Vortice.Mathematics;

namespace DirectUI;

public enum ClickResult { None, Click, DoubleClick }

public static partial class UI
{
    public static ClickResult DrawButtonPrimitive(
        int id,
        Vortice.Mathematics.Rect bounds,
        string text,
        ButtonStylePack theme,
        bool disabled,
        Alignment textAlignment,
        DirectUI.Button.ActionMode clickMode,
        DirectUI.Button.ClickBehavior clickBehavior,
        Vector2 textMargin,
        out Rect renderBounds,
        out ButtonStyle animatedStyle,
        bool isActive = false,
        int layer = 1,
        AnimationInfo? animation = null)
    {
        var context = UI.Context;
        var scale = context.UIScale;
        var state = UI.State;
        var renderer = context.Renderer;
        var textService = context.TextService;
        var input = context.InputState;

        ClickResult clickResult = ClickResult.None;
        renderBounds = bounds;

        bool isFocused = !disabled && state.FocusedElementId == id;
        bool isHovering = !disabled && bounds.Width > 0 && bounds.Height > 0 && bounds.Contains(input.MousePosition.X, input.MousePosition.Y);
        if (isHovering)
        {
            var currentClip = context.Layout.GetCurrentClipRect();
            if (!currentClip.Contains(input.MousePosition.X, input.MousePosition.Y))
            {
                isHovering = false;
            }
        }
        if (isHovering)
        {
            state.SetPotentialInputTarget(id);
        }

        bool isPressed = state.ActivelyPressedElementId == id;

        bool primaryActionPressedThisFrame = (clickBehavior is DirectUI.Button.ClickBehavior.Left or DirectUI.Button.ClickBehavior.Both) && input.WasLeftMousePressedThisFrame;
        bool secondaryActionPressedThisFrame = (clickBehavior is DirectUI.Button.ClickBehavior.Right or DirectUI.Button.ClickBehavior.Both) && input.WasRightMousePressedThisFrame;
        bool anyActionPressedThisFrame = primaryActionPressedThisFrame || secondaryActionPressedThisFrame;

        bool primaryActionHeld = (clickBehavior is DirectUI.Button.ClickBehavior.Left or DirectUI.Button.ClickBehavior.Both) && input.IsLeftMouseDown;
        bool secondaryActionHeld = (clickBehavior is DirectUI.Button.ClickBehavior.Right or DirectUI.Button.ClickBehavior.Both) && input.IsRightMouseDown;
        bool anyActionHeld = primaryActionHeld || secondaryActionHeld;


        if (!anyActionHeld && isPressed)
        {
            if (isHovering && clickMode == DirectUI.Button.ActionMode.Release)
            {
                if (state.InputCaptorId == id)
                {
                    clickResult = state.RegisterClick(id);
                }
            }
            state.ClearActivePress(id);
            isPressed = false;
        }

        if (anyActionPressedThisFrame && isHovering && state.PotentialInputTargetId == id && !state.DragInProgressFromPreviousFrame)
        {
            state.ClickCaptureServer.RequestCapture(id, layer);
            if (state.TrySetActivePress(id, layer))
            {
                state.SetFocus(id);
            }
        }

        if (clickMode == DirectUI.Button.ActionMode.Press && state.PressActionWinnerId == id && state.InputCaptorId == id)
        {
            clickResult = state.RegisterClick(id);
        }

        isPressed = state.ActivelyPressedElementId == id;
        ButtonStyle targetStyle = ResolveButtonStylePrimitive(theme, isHovering, isPressed, disabled, isFocused, isActive);
        Vector2 animatedScale = targetStyle.Scale;

        AnimationInfo? finalAnimation = animation ?? targetStyle.Animation ?? theme.Animation;


        if (finalAnimation is not null && !disabled)
        {
            var animManager = state.AnimationManager;
            var currentTime = context.TotalTime;

            var fillColor = animManager.GetOrAnimate(HashCode.Combine(id, "FillColor"), targetStyle.FillColor, currentTime, finalAnimation.Duration, finalAnimation.Easing);
            var borderColor = animManager.GetOrAnimate(HashCode.Combine(id, "BorderColor"), targetStyle.BorderColor, currentTime, finalAnimation.Duration, finalAnimation.Easing);
            var borderLength = animManager.GetOrAnimate(HashCode.Combine(id, "BorderLength"), targetStyle.BorderLength, currentTime, finalAnimation.Duration, finalAnimation.Easing);
            animatedScale = animManager.GetOrAnimate(HashCode.Combine(id, "Scale"), targetStyle.Scale, currentTime, finalAnimation.Duration, finalAnimation.Easing);

            animatedStyle = new ButtonStyle(targetStyle)
            {
                FillColor = fillColor,
                BorderColor = borderColor,
                BorderLength = borderLength,
                Scale = animatedScale
            };
        }
        else
        {
            animatedStyle = targetStyle;
        }


        var renderStyle = new ButtonStyle(animatedStyle)
        {
            FontSize = animatedStyle.FontSize * scale,
            BorderLengthTop = animatedStyle.BorderLengthTop * scale,
            BorderLengthRight = animatedStyle.BorderLengthRight * scale,
            BorderLengthBottom = animatedStyle.BorderLengthBottom * scale,
            BorderLengthLeft = animatedStyle.BorderLengthLeft * scale
        };

        if (bounds.Width > 0 && bounds.Height > 0)
        {
            Vector2 center = new Vector2(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f);
            float renderWidth = bounds.Width * animatedScale.X;
            float renderHeight = bounds.Height * animatedScale.Y;
            renderBounds = new Rect(
                center.X - renderWidth / 2f,
                center.Y - renderHeight / 2f,
                renderWidth,
                renderHeight
            );

            renderer.DrawBox(renderBounds, renderStyle);

            DrawTextPrimitive(renderBounds, text, renderStyle, textAlignment, textMargin);
        }

        return clickResult;
    }

    internal static ButtonStyle ResolveButtonStylePrimitive(ButtonStylePack theme, bool isHovering, bool isPressed, bool isDisabled, bool isFocused, bool isActive)
    {
        theme.UpdateCurrentStyle(isHovering, isPressed, isDisabled, isFocused, isActive);
        ButtonStyle baseStyle = theme.Current;

        var finalStyle = new ButtonStyle
        {
            FillColor = baseStyle.FillColor,
            BorderColor = baseStyle.BorderColor,
            FontColor = baseStyle.FontColor,
            BorderLengthTop = baseStyle.BorderLengthTop,
            BorderLengthRight = baseStyle.BorderLengthRight,
            BorderLengthBottom = baseStyle.BorderLengthBottom,
            BorderLengthLeft = baseStyle.BorderLengthLeft,
            Roundness = baseStyle.Roundness,
            FontName = baseStyle.FontName,
            FontSize = baseStyle.FontSize,
            FontWeight = baseStyle.FontWeight,
            FontStyle = baseStyle.FontStyle,
            FontStretch = baseStyle.FontStretch,
            Scale = baseStyle.Scale,
            Animation = baseStyle.Animation
        };

        if (isDisabled)
        {
            finalStyle.FillColor = GetStyleColor(StyleColor.ButtonDisabled, finalStyle.FillColor);
            finalStyle.BorderColor = GetStyleColor(StyleColor.BorderDisabled, finalStyle.BorderColor);
            finalStyle.FontColor = GetStyleColor(StyleColor.TextDisabled, finalStyle.FontColor);
        }
        else if (isPressed)
        {
            finalStyle.FillColor = GetStyleColor(StyleColor.ButtonPressed, finalStyle.FillColor);
            finalStyle.BorderColor = GetStyleColor(StyleColor.BorderPressed, finalStyle.BorderColor);
        }
        else if (isHovering && !isActive)
        {
            finalStyle.FillColor = GetStyleColor(StyleColor.ButtonHovered, finalStyle.FillColor);
            finalStyle.BorderColor = GetStyleColor(StyleColor.BorderHovered, finalStyle.BorderColor);
        }
        else if (isFocused && !isActive)
        {
            finalStyle.BorderColor = GetStyleColor(StyleColor.BorderFocused, finalStyle.BorderColor);
        }
        else if (!isActive)
        {
            finalStyle.FillColor = GetStyleColor(StyleColor.Button, finalStyle.FillColor);
            finalStyle.BorderColor = GetStyleColor(StyleColor.Border, finalStyle.BorderColor);
        }

        if (!isDisabled)
        {
            finalStyle.FontColor = GetStyleColor(StyleColor.Text, finalStyle.FontColor);
        }

        finalStyle.Roundness = GetStyleVar(StyleVar.FrameRounding, finalStyle.Roundness);
        finalStyle.BorderLength = GetStyleVar(StyleVar.FrameBorderSize, finalStyle.BorderLength);

        return finalStyle;
    }

    public static void DrawTextPrimitive(
        Vortice.Mathematics.Rect bounds,
        string text,
        ButtonStyle style,
        Alignment textAlignment,
        Vector2 textMargin)
    {
        if (string.IsNullOrEmpty(text)) return;

        var renderer = UI.Context.Renderer;

        Vector2 drawOrigin = bounds.TopLeft;
        Vector2 maxSize = new Vector2(bounds.Width, bounds.Height);

        switch (textAlignment.Horizontal)
        {
            case HAlignment.Left:
                drawOrigin.X += textMargin.X;
                maxSize.X = Math.Max(0, maxSize.X - textMargin.X);
                break;
            case HAlignment.Right:
                maxSize.X = Math.Max(0, maxSize.X - textMargin.X);
                break;
            case HAlignment.Center:
                drawOrigin.X += textMargin.X;
                maxSize.X = Math.Max(0, maxSize.X - textMargin.X * 2);
                break;
        }

        switch (textAlignment.Vertical)
        {
            case VAlignment.Top:
                drawOrigin.Y += textMargin.Y;
                maxSize.Y = Math.Max(0, maxSize.Y - textMargin.Y);
                break;
            case VAlignment.Bottom:
                maxSize.Y = Math.Max(0, maxSize.Y - textMargin.Y);
                break;
            case VAlignment.Center:
                drawOrigin.Y += textMargin.Y;
                maxSize.Y = Math.Max(0, maxSize.Y - textMargin.Y * 2);
                break;
        }

        renderer.DrawText(drawOrigin, text, style, textAlignment, maxSize, style.FontColor);
    }
}
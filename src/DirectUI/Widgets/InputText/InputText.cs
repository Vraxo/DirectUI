using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;
using D2D = Vortice.Direct2D1;

namespace DirectUI;

internal class InputText
{
    public InputTextResult UpdateAndDraw(
        int intId,
        ref string text,
        InputTextState state,
        Vector2 position,
        Vector2 size,
        ButtonStylePack? theme,
        string placeholderText,
        bool isPassword,
        char passwordChar,
        int maxLength,
        bool disabled,
        Vector2 textMargin)
    {
        var context = UI.Context;
        var uiState = UI.State;
        var renderer = context.Renderer;
        var textService = context.TextService;
        var input = context.InputState;

        var themeId = HashCode.Combine(intId, "theme");
        var finalTheme = theme ?? uiState.GetOrCreateElement<ButtonStylePack>(themeId);

        if (theme is null)
        {
            finalTheme.Roundness = 0.2f;
            finalTheme.BorderLength = 1f;
            finalTheme.Normal.FillColor = new Color4(30 / 255f, 30 / 255f, 30 / 255f, 1.0f);
            finalTheme.Normal.BorderColor = DefaultTheme.NormalBorder;
            finalTheme.Hover.FillColor = finalTheme.Normal.FillColor;
            finalTheme.Hover.BorderColor = DefaultTheme.HoverBorder;
            finalTheme.Focused.FillColor = finalTheme.Normal.FillColor;
            finalTheme.Focused.BorderColor = DefaultTheme.FocusBorder;
            finalTheme.Disabled.FillColor = finalTheme.Normal.FillColor;
            finalTheme.Disabled.BorderColor = DefaultTheme.DisabledBorder;
        }

        Rect bounds = new(position.X, position.Y, size.X, size.Y);
        bool textChanged = false;
        bool enterPressed = false;

        bool isHovering = bounds.Contains(input.MousePosition.X, input.MousePosition.Y);
        if (isHovering)
        {
            uiState.SetPotentialInputTarget(intId);
        }

        bool isPressed = uiState.ActivelyPressedElementId == intId;
        bool isFocused = uiState.FocusedElementId == intId;

        finalTheme.UpdateCurrentStyle(isHovering, isPressed, disabled, isFocused);
        var currentStyle = finalTheme.Current;

        if (isPressed && input.IsLeftMouseDown && input.MousePosition != input.PreviousMousePosition)
        {
            int newCaretPos = InputTextNavigation.GetCaretPositionFromMouse(input.MousePosition, text, state, isPassword, passwordChar, currentStyle, bounds, textMargin, textService);
            if (newCaretPos != state.CaretPosition)
            {
                state.CaretPosition = newCaretPos;
                InputTextNavigation.UpdateView(text, state, size, textMargin);
            }
        }
        else if (input.WasLeftMousePressedThisFrame && isHovering && !disabled && uiState.PotentialInputTargetId == intId)
        {
            if (uiState.TrySetActivePress(intId, 1))
            {
                uiState.SetFocus(intId);

                int newCaretPos = InputTextNavigation.GetCaretPositionFromMouse(input.MousePosition, text, state, isPassword, passwordChar, currentStyle, bounds, textMargin, textService);

                bool isShiftHeld = input.HeldKeys.Contains(Keys.Shift);
                if (!isShiftHeld)
                {
                    state.SelectionAnchor = newCaretPos;
                }
                state.CaretPosition = newCaretPos;

                state.IsBlinkOn = true;
                state.BlinkTimer = 0;
                InputTextNavigation.UpdateView(text, state, size, textMargin);
            }
        }

        if (isPressed && !input.IsLeftMouseDown)
        {
            uiState.ClearActivePress(intId);
        }

        if (isFocused && !disabled)
        {
            (textChanged, enterPressed) = InputTextEditor.ProcessInput(ref text, state, size, maxLength, textMargin, input);
        }

        renderer.DrawBox(bounds, finalTheme.Current);

        Rect contentRect = new Rect(
            bounds.X + textMargin.X,
            bounds.Y + textMargin.Y,
            Math.Max(0, bounds.Width - textMargin.X * 2),
            Math.Max(0, bounds.Height - textMargin.Y * 2)
        );
        renderer.PushClipRect(contentRect, D2D.AntialiasMode.PerPrimitive);

        string textToDraw;
        ButtonStyle styleToDraw;

        if (string.IsNullOrEmpty(text) && !isFocused)
        {
            textToDraw = placeholderText;
            styleToDraw = new ButtonStyle(finalTheme.Disabled)
            {
                FontColor = new Color4(100 / 255f, 100 / 255f, 100 / 255f, 1.0f)
            };
        }
        else
        {
            textToDraw = isPassword ? new string(passwordChar, text.Length) : text;
            styleToDraw = finalTheme.Current;

            if (input.TypedCharacters.Any() && !isPassword)
            {
                InputTextDebug.DebugStringInfo("Text to draw: " + textToDraw);
            }
        }

        InputTextRenderer.DrawSelectionHighlight(textToDraw, state, styleToDraw, contentRect);
        InputTextRenderer.DrawVisibleText(textToDraw, state, size, styleToDraw, contentRect.TopLeft);

        if (isFocused && state.IsBlinkOn)
        {
            InputTextRenderer.DrawCaret(textToDraw, state, size, finalTheme.Current, contentRect);
        }

        renderer.PopClipRect();

        return new InputTextResult(textChanged, enterPressed);
    }
}

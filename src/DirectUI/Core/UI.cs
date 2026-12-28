using DirectUI.Core;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Mathematics;

namespace DirectUI;

public static partial class UI
{
    public static UIContext Context { get; private set; } = null!;
    public static UIPersistentState State => Context.State;
    public static bool IsRendering
    {
        get; private set;
    } = false;

    private class NullRenderer : IRenderer
    {
        public Vector2 RenderTargetSize { get; }

        public NullRenderer(Vector2 renderTargetSize)
        {
            RenderTargetSize = renderTargetSize;
        }

        public void DrawBox(Rect rect, BoxStyle style) { }
        public void DrawImage(byte[] imageData, string imageKey, Rect destination) { }
        public void DrawLine(Vector2 p1, Vector2 p2, Color color, float strokeWidth) { }
        public void DrawText(Vector2 origin, string text, ButtonStyle style, Alignment alignment, Vector2 maxSize, Color color) { }
        public void Flush() { }
        public void PopClipRect(Rect rect, AntialiasMode antialiasMode = AntialiasMode.PerPrimitive) { }
        public void PushClipRect(Rect rect, AntialiasMode antialiasMode = AntialiasMode.PerPrimitive) { }

        public void PopClipRect()
        {
            throw new NotImplementedException();
        }
    }

    public static Vector2 CalculateLayout(Action layoutCode)
    {
        if (!IsContextValid()) return Vector2.Zero;

        var originalLayout = Context.Layout;
        var originalRenderer = Context.Renderer;
        var originalIsLayoutPass = Context.IsLayoutPass;

        var calculationLayout = new UILayoutManager(Context.UIScale);
        calculationLayout.BeginVBox("calc_root".GetHashCode(), Vector2.Zero, 0);

        Context.Layout = calculationLayout;
        Context.Renderer = new NullRenderer(originalRenderer.RenderTargetSize);
        Context.IsLayoutPass = true;

        try
        {
            layoutCode();
        }
        finally
        {
            Context.Layout = originalLayout;
            Context.Renderer = originalRenderer;
            Context.IsLayoutPass = originalIsLayoutPass;
        }

        if (calculationLayout.ContainerStackCount > 0)
        {
            var measuredVBox = (VBoxContainerState)calculationLayout.PopContainer();
            return measuredVBox.GetAccumulatedSize();
        }

        return Vector2.Zero;
    }

    public static void BeginFrame(UIContext context)
    {
        IsRendering = true;

        UI.Context = context;

        context.State.AnimationManager.Update(context.TotalTime);

        context.State.ResetFrameState(context.InputState);

        UI.Context.Layout.ClearStack();
        UI.Context.treeStateStack.Clear();
    }

    public static void EndFrame()
    {
        var pressWinner = UI.State.ClickCaptureServer.GetWinner();
        if (pressWinner.HasValue)
        {
            UI.State.SetNextFramePressWinner(pressWinner.Value);
        }

        if (UI.Context.InputState.WasLeftMousePressedThisFrame && UI.State.InputCaptorId == 0 && !UI.State.IsPopupOpen)
        {
            UI.State.SetFocus(0);
        }

        HandlePopupLogic();

        if (!UI.Context.InputState.IsLeftMouseDown && UI.State.ActivelyPressedElementId != 0)
        {
            UI.State.ClearAllActivePressState();
        }

        if (UI.Context.Layout.ContainerStackCount > 0)
        {
            Console.WriteLine($"Warning: Mismatch in Begin/End container calls. {UI.Context.Layout.ContainerStackCount} containers left open at EndFrame.");
            UI.Context.Layout.ClearStack();
        }
        if (UI.Context.treeStateStack.Count > 0)
        {
            Console.WriteLine($"Warning: Mismatch in Begin/End Tree calls. {UI.Context.treeStateStack.Count} trees left open at EndFrame.");
            UI.Context.treeStateStack.Clear();
        }

        UI.Context = null!;
        IsRendering = false;
    }

    private static void HandlePopupLogic()
    {
        if (!UI.State.IsPopupOpen) return;

        if (!UI.State.PopupWasOpenedThisFrame && (UI.Context.InputState.WasLeftMousePressedThisFrame || UI.Context.InputState.WasRightMousePressedThisFrame))
        {
            if (!UI.State.PopupBounds.Contains(UI.Context.InputState.MousePosition))
            {
                UI.State.ClearActivePopup();
                return;
            }
        }

        UI.State.PopupDrawCallback?.Invoke(UI.Context);
    }

    public static bool BeginContextMenu(string widgetId)
    {
        if (!IsContextValid()) return false;

        int intId = widgetId.GetHashCode();
        var state = UI.State;
        var input = UI.Context.InputState;

        if (input.WasRightMousePressedThisFrame && state.PotentialInputTargetId == intId)
        {
            state.ClearActivePopup();
            return true;
        }

        return false;
    }

    public static int ContextMenu(string popupId, string[] items)
    {
        if (!IsContextValid() || items is null || items.Length == 0) return -1;

        var context = UI.Context;
        var state = UI.State;
        int intId = popupId.GetHashCode();

        if (state.PopupResultAvailable && state.PopupResultOwnerId == intId)
        {
            return state.PopupResult;
        }

        if (!state.IsPopupOpen || state.ActivePopupId != intId)
        {
            float itemHeight = 25;
            float itemWidth = 150;
            float popupHeight = items.Length * itemHeight;
            var popupPosition = context.InputState.MousePosition;
            var popupBounds = new Vortice.Mathematics.Rect(popupPosition.X, popupPosition.Y, itemWidth, popupHeight);

            Action<UIContext> drawCallback = (ctx) =>
            {
                var popupStyle = new BoxStyle { FillColor = DefaultTheme.NormalFill, BorderColor = DefaultTheme.FocusBorder, BorderLength = 1f, Roundness = 0.1f };
                ctx.Renderer.DrawBox(popupBounds, popupStyle);

                for (int i = 0; i < items.Length; i++)
                {
                    var itemBounds = new Vortice.Mathematics.Rect(popupBounds.X, popupBounds.Y + i * itemHeight, popupBounds.Width, itemHeight);
                    var itemTheme = new ButtonStylePack { Roundness = 0f, BorderLength = 0f };
                    itemTheme.Normal.FillColor = DefaultTheme.Transparent;
                    itemTheme.Hover.FillColor = DefaultTheme.HoverFill;
                    itemTheme.Pressed.FillColor = DefaultTheme.Accent;

                    int itemId = HashCode.Combine(intId, "item", i);

                    if (DrawButtonPrimitive(itemId, itemBounds, items[i], itemTheme, false, new Alignment(HAlignment.Left, VAlignment.Center), DirectUI.Button.ActionMode.Release, DirectUI.Button.ClickBehavior.Left, new Vector2(5, 0), out _, out _, isActive: false, layer: 100) != ClickResult.None)
                    {
                        state.SetPopupResult(intId, i);
                        state.ClearActivePopup();
                    }
                }
            };

            state.SetActivePopup(intId, drawCallback, popupBounds);
        }

        return -1;
    }

    public static float GetAvailableContentWidth()
    {
        if (!IsContextValid()) return 0;

        if (Context.ContentWidthStack.Count > 0)
        {
            return Context.ContentWidthStack.Peek();
        }

        return Context.Renderer.RenderTargetSize.X;
    }

    public static void MarkFullFrameDirty()
    {
        if (IsContextValid())
        {
            Context.State.MarkFullFrameDirty();
        }
    }

    public static void MarkDirty(Rect region)
    {
        if (IsContextValid())
        {
            Context.State.MarkRegionDirty(region);
        }
    }


    private static bool IsContextValid()
    {
        if (UI.Context?.Renderer is null || UI.Context?.TextService is null)
        {
            Console.WriteLine($"Error: UI method called outside BeginFrame/EndFrame or context is invalid.");
            return false;
        }
        return true;
    }
}
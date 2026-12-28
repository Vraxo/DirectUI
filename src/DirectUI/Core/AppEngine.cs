using DirectUI.Core;
using DirectUI.Diagnostics;
using DirectUI.Input;
using System.Diagnostics;
using Vortice.Mathematics;

namespace DirectUI;

public class AppEngine
{
    public static bool UseRegionBasedDirtying { get; set; } = true;

    private readonly Action<UIContext> _drawCallback;
    private readonly FpsCounter _fpsCounter;
    private readonly InputManager _inputManager;
    private readonly Stopwatch _frameTimer = new();
    private long _lastFrameTicks;
    private readonly UIPersistentState _persistentState;

    public bool ShowFpsCounter { get; set; } = true;
    public InputManager Input => _inputManager;
    public Color4 BackgroundColor { get; }
    public float UIScale { get; set; } = 1.0f;

    public bool IsFullFrameDirty => _persistentState.IsFullFrameDirty;
    public bool HasDirtyRegions => _persistentState.HasDirtyRegions;
    public IReadOnlyList<Rect> DirtyRects => _persistentState.DirtyRects;
    public bool HasActiveAnimations => _persistentState.AnimationManager.IsAnimating;

    public bool IsDirty => IsFullFrameDirty || HasDirtyRegions;
    public void MarkDirty() => MarkFullFrameDirty();
    public void ClearDirtyFlag() => ClearDirtyState();

    public AppEngine(Action<UIContext> drawCallback, Color4 backgroundColor)
    {
        _drawCallback = drawCallback ?? throw new ArgumentNullException(nameof(drawCallback));
        BackgroundColor = backgroundColor;
        _fpsCounter = new FpsCounter();
        _inputManager = new InputManager();
        _persistentState = new UIPersistentState();

        _frameTimer.Start();
        _lastFrameTicks = _frameTimer.ElapsedTicks;
    }

    public void MarkFullFrameDirty() => _persistentState.MarkFullFrameDirty();
    public void MarkRegionDirty(Rect region) => _persistentState.MarkRegionDirty(region);
    public void ClearDirtyState() => _persistentState.ClearDirtyState();


    public void Initialize(ITextService textService, IRenderer renderer)
    {
        _fpsCounter.Initialize(textService, renderer);
    }

    public void Cleanup()
    {
        _fpsCounter.Cleanup();
    }

    public void UpdateAndRender(IRenderer renderer, ITextService textService)
    {
        if (UI.IsRendering) return;

        long currentTicks = _frameTimer.ElapsedTicks;
        float deltaTime = (float)(currentTicks - _lastFrameTicks) / Stopwatch.Frequency;
        _lastFrameTicks = currentTicks;
        float totalTime = (float)_frameTimer.Elapsed.TotalSeconds;

        deltaTime = Math.Min(deltaTime, 1.0f / 15.0f);

        _fpsCounter.Update();

        try
        {
            var inputState = _inputManager.GetCurrentState();

            var uiContext = new UIContext(renderer, textService, inputState, deltaTime, totalTime, UIScale);
            uiContext.State = _persistentState;
            UI.BeginFrame(uiContext);

            _drawCallback(uiContext);

            if (ShowFpsCounter)
            {
                _fpsCounter.Draw();
            }

            UI.EndFrame();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred during UI drawing: {ex}");
        }
        finally
        {
            _inputManager.PrepareNextFrame();
        }
    }
}
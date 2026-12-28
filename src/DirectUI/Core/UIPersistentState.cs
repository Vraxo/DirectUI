using DirectUI.Animation;
using Vortice.Mathematics;

namespace DirectUI;

public class UIPersistentState
{
    private readonly Dictionary<int, object> uiElements = new();
    private readonly Dictionary<int, object?> _userData = new();

    private int _activePopupId;
    private Action<UIContext>? _popupDrawCallback;
    private Rect _popupBounds;
    public bool PopupWasOpenedThisFrame { get; private set; }


    private int _nextFramePopupResult;
    private bool _nextFramePopupResultAvailable;
    private int _nextFramePopupResultOwnerId;

    public int PopupResult { get; private set; }
    public bool PopupResultAvailable { get; private set; }
    public int PopupResultOwnerId { get; private set; }


    public T GetOrCreateElement<T>(int id) where T : new()
    {
        if (uiElements.TryGetValue(id, out object? element) && element is T existingElement)
        {
            return existingElement;
        }

        T newElement = new();
        uiElements[id] = newElement;
        return newElement;
    }

    public void SetUserData(int id, object? data)
    {
        if (data is not null)
        {
            _userData[id] = data;
        }
        else
        {
            _userData.Remove(id);
        }
    }

    public object? GetUserData(int id)
    {
        return _userData.TryGetValue(id, out var data) ? data : null;
    }


    public int ActivelyPressedElementId { get; private set; } = 0;
    public bool DragInProgressFromPreviousFrame { get; private set; } = false;
    public int FocusedElementId { get; private set; } = 0;

    public int LastClickedElementId { get; private set; } = 0;
    public float LastClickTime { get; private set; } = -1.0f;
    public const float DoubleClickThreshold = 0.4f;

    public int PotentialInputTargetId { get; private set; } = 0;
    public int InputCaptorId { get; private set; } = 0;
    private int _inputCaptorLayer = -1;
    public ClickCaptureServer ClickCaptureServer { get; } = new();

    public int PressActionWinnerId { get; private set; }
    private int _nextFramePressWinnerId;

    public AnimationManager AnimationManager { get; } = new();

    public bool IsFullFrameDirty { get; private set; } = true;
    private readonly List<Rect> _dirtyRects = new();
    public IReadOnlyList<Rect> DirtyRects => _dirtyRects;
    public bool HasDirtyRegions => _dirtyRects.Count > 0;


    public void ResetFrameState(InputState input)
    {
        ClickCaptureServer.Clear();
        DragInProgressFromPreviousFrame = input.IsLeftMouseDown && ActivelyPressedElementId != 0;
        PotentialInputTargetId = 0;


        PressActionWinnerId = _nextFramePressWinnerId;
        _nextFramePressWinnerId = 0;

        PopupResult = _nextFramePopupResult;
        PopupResultAvailable = _nextFramePopupResultAvailable;
        PopupResultOwnerId = _nextFramePopupResultOwnerId;

        _nextFramePopupResult = 0;
        _nextFramePopupResultAvailable = false;
        _nextFramePopupResultOwnerId = 0;

        PopupWasOpenedThisFrame = false;
    }

    public void MarkFullFrameDirty() => IsFullFrameDirty = true;
    public void MarkRegionDirty(Rect region) => _dirtyRects.Add(region);
    public void ClearDirtyState()
    {
        IsFullFrameDirty = false;
        _dirtyRects.Clear();
    }

    public bool IsPopupOpen => _activePopupId != 0;
    public int ActivePopupId => _activePopupId;
    public Rect PopupBounds => _popupBounds;
    public Action<UIContext>? PopupDrawCallback => _popupDrawCallback;

    public void SetActivePopup(int ownerId, Action<UIContext> drawCallback, Rect bounds)
    {
        if (UI.Context.IsLayoutPass) return;
        _activePopupId = ownerId;
        _popupDrawCallback = drawCallback;
        _popupBounds = bounds;
        PopupWasOpenedThisFrame = true;
    }

    public void SetPopupResult(int ownerId, int result)
    {
        if (UI.Context.IsLayoutPass) return;
        _nextFramePopupResultOwnerId = ownerId;
        _nextFramePopupResult = result;
        _nextFramePopupResultAvailable = true;
    }

    public void ClearActivePopup()
    {
        if (UI.Context.IsLayoutPass) return;
        _activePopupId = 0;
        _popupDrawCallback = null;
        _popupBounds = default;
    }


    public bool IsElementActive()
    {
        return ActivelyPressedElementId != 0;
    }

    public void SetPotentialInputTarget(int id)
    {
        if (IsPopupOpen && !_popupBounds.Contains(UI.Context.InputState.MousePosition))
        {
            return;
        }

        PotentialInputTargetId = id;
    }

    public bool TrySetActivePress(int id, int layer)
    {
        if (UI.Context.IsLayoutPass) return false;
        if (layer >= _inputCaptorLayer)
        {
            _inputCaptorLayer = layer;
            InputCaptorId = id;
            ActivelyPressedElementId = id;
            return true;
        }
        return false;
    }

    public void SetNextFramePressWinner(int id)
    {
        if (UI.Context.IsLayoutPass) return;
        _nextFramePressWinnerId = id;
    }

    public void ClearAllActivePressState()
    {
        if (UI.Context.IsLayoutPass) return;
        ActivelyPressedElementId = 0;
        InputCaptorId = 0;
        _inputCaptorLayer = -1;
    }

    public void ClearActivePress(int id)
    {
        if (UI.Context.IsLayoutPass) return;
        if (ActivelyPressedElementId == id)
        {
            ClearAllActivePressState();
        }
    }

    public void SetFocus(int id)
    {
        if (UI.Context.IsLayoutPass) return;
        FocusedElementId = id;
    }

    public ClickResult RegisterClick(int id)
    {
        if (UI.Context.IsLayoutPass) return ClickResult.None;
        float currentTime = UI.Context.TotalTime;
        if (LastClickedElementId == id && (currentTime - LastClickTime) < DoubleClickThreshold)
        {
            LastClickedElementId = 0;
            LastClickTime = -1.0f;
            return ClickResult.DoubleClick;
        }
        else
        {
            LastClickedElementId = id;
            LastClickTime = currentTime;
            return ClickResult.Click;
        }
    }
}
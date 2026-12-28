using System.Numerics;

namespace DirectUI;

public readonly struct InputState
{
    public readonly Vector2 MousePosition;
    public readonly Vector2 PreviousMousePosition;
    public readonly bool WasLeftMousePressedThisFrame;
    public readonly bool IsLeftMouseDown;
    public readonly bool WasRightMousePressedThisFrame;
    public readonly bool IsRightMouseDown;
    public readonly bool WasMiddleMousePressedThisFrame;
    public readonly bool IsMiddleMouseDown;
    public readonly float ScrollDelta;
    public readonly IReadOnlyList<char> TypedCharacters;
    public readonly IReadOnlyList<Keys> PressedKeys;
    public readonly IReadOnlyList<Keys> ReleasedKeys;
    public readonly IReadOnlyCollection<Keys> HeldKeys;
    public readonly IReadOnlyList<MouseButton> PressedMouseButtons;

    public InputState(
        Vector2 mousePosition,
        Vector2 previousMousePosition,
        bool wasLeftMousePressedThisFrame,
        bool isLeftMouseDown,
        bool wasRightMousePressedThisFrame,
        bool isRightMouseDown,
        bool wasMiddleMousePressedThisFrame,
        bool isMiddleMouseDown,
        float scrollDelta,
        IReadOnlyList<char> typedCharacters,
        IReadOnlyList<Keys> pressedKeys,
        IReadOnlyList<Keys> releasedKeys,
        IReadOnlyCollection<Keys> heldKeys,
        IReadOnlyList<MouseButton> pressedMouseButtons)
    {
        MousePosition = mousePosition;
        PreviousMousePosition = previousMousePosition;
        WasLeftMousePressedThisFrame = wasLeftMousePressedThisFrame;
        IsLeftMouseDown = isLeftMouseDown;
        WasRightMousePressedThisFrame = wasRightMousePressedThisFrame;
        IsRightMouseDown = isRightMouseDown;
        WasMiddleMousePressedThisFrame = wasMiddleMousePressedThisFrame;
        IsMiddleMouseDown = isMiddleMouseDown;
        ScrollDelta = scrollDelta;
        TypedCharacters = typedCharacters;
        PressedKeys = pressedKeys;
        ReleasedKeys = releasedKeys;
        HeldKeys = heldKeys;
        PressedMouseButtons = pressedMouseButtons;
    }
}
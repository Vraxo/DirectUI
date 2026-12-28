using Raylib_cs;
using SDL3;
using System.Numerics;
using System.Runtime.InteropServices;
using static SDL3.SDL;
using DirectUI.Backends.Raylib;
using DirectUI.Backends.SDL3;
using DirectUI.Backends.Veldrid;

namespace DirectUI.Input;

public class InputManager
{
    private Vector2 _currentMousePos = new(-1, -1);
    private Vector2 _previousMousePos = new(-1, -1);
    private bool _isLeftMouseButtonDown;
    private bool _isRightMouseButtonDown;
    private bool _isMiddleMouseButtonDown;
    private readonly HashSet<Keys> _heldKeys = new();

    private bool _wasLeftMouseClickedThisFrame;
    private bool _wasRightMouseClickedThisFrame;
    private bool _wasMiddleMouseClickedThisFrame;
    private float _scrollDeltaThisFrame;
    private readonly Queue<char> _typedCharsThisFrame = new();
    private readonly List<Keys> _pressedKeysThisFrame = new();
    private readonly List<Keys> _releasedKeysThisFrame = new();
    private readonly List<MouseButton> _pressedMouseButtonsThisFrame = new();

    public bool HasInputSinceLastFrame { get; private set; } = true;

    public InputState GetCurrentState()
    {
        return new(
            _currentMousePos,
            _previousMousePos,
            _wasLeftMouseClickedThisFrame,
            _isLeftMouseButtonDown,
            _wasRightMouseClickedThisFrame,
            _isRightMouseButtonDown,
            _wasMiddleMouseClickedThisFrame,
            _isMiddleMouseButtonDown,
            _scrollDeltaThisFrame,
            [.. _typedCharsThisFrame],
            _pressedKeysThisFrame,
            _releasedKeysThisFrame,
            _heldKeys,
            [.. _pressedMouseButtonsThisFrame]
        );
    }

    public void PrepareNextFrame()
    {
        _previousMousePos = _currentMousePos;
        _wasLeftMouseClickedThisFrame = false;
        _wasRightMouseClickedThisFrame = false;
        _wasMiddleMouseClickedThisFrame = false;
        _scrollDeltaThisFrame = 0f;
        _typedCharsThisFrame.Clear();
        _pressedKeysThisFrame.Clear();
        _releasedKeysThisFrame.Clear();
        _pressedMouseButtonsThisFrame.Clear();
        HasInputSinceLastFrame = false;
    }

    public void SetMousePosition(int x, int y)
    {
        _currentMousePos = new Vector2(x, y);
        HasInputSinceLastFrame = true;
    }

    public void AddMouseWheelDelta(float delta)
    {
        _scrollDeltaThisFrame += delta;
        HasInputSinceLastFrame = true;
    }

    public void SetMouseDown(MouseButton button)
    {
        _pressedMouseButtonsThisFrame.Add(button);
        HasInputSinceLastFrame = true;

        if (button == MouseButton.Left)
        {
            _isLeftMouseButtonDown = true;
            _wasLeftMouseClickedThisFrame = true;
        }
        else if (button == MouseButton.Right)
        {
            _isRightMouseButtonDown = true;
            _wasRightMouseClickedThisFrame = true;
        }
        else if (button == MouseButton.Middle)
        {
            _isMiddleMouseButtonDown = true;
            _wasMiddleMouseClickedThisFrame = true;
        }
    }

    public void SetMouseUp(MouseButton button)
    {
        HasInputSinceLastFrame = true;
        if (button == MouseButton.Left)
        {
            _isLeftMouseButtonDown = false;
        }
        else if (button == MouseButton.Right)
        {
            _isRightMouseButtonDown = false;
        }
        else if (button == MouseButton.Middle)
        {
            _isMiddleMouseButtonDown = false;
        }
    }

    public void AddCharacterInput(string text)
    {
        foreach (char c in text)
        {
            _typedCharsThisFrame.Enqueue(c);
        }
        HasInputSinceLastFrame = true;

        if (text.Length == 2 && char.IsSurrogatePair(text[0], text[1]))
        {
        }
    }

    public void AddCharacterInput(char c)
    {
        if (!char.IsControl(c) || c == '\t' || c == '\n')
        {
            _typedCharsThisFrame.Enqueue(c);
            HasInputSinceLastFrame = true;
        }
    }

    public void AddKeyPressed(Keys key)
    {
        if (!_heldKeys.Contains(key))
        {
            _pressedKeysThisFrame.Add(key);
            _heldKeys.Add(key);
            HasInputSinceLastFrame = true;
        }
    }

    public void AddKeyReleased(Keys key)
    {
        if (_heldKeys.Contains(key))
        {
            _releasedKeysThisFrame.Add(key);
            _heldKeys.Remove(key);
            HasInputSinceLastFrame = true;
        }
    }

    public void HardReset()
    {
        _isLeftMouseButtonDown = false;
        _isRightMouseButtonDown = false;
        _isMiddleMouseButtonDown = false;
        _heldKeys.Clear();
        PrepareNextFrame();
    }


    public void ProcessVeldridInput(Veldrid.InputSnapshot snapshot)
    {
        VeldridInputAdapter.ProcessVeldridInput(this, snapshot);
    }

    public void ProcessRaylibInput()
    {
        RaylibInputAdapter.ProcessRaylibInput(this);
    }

    public unsafe void ProcessSDL3Event(Event sdlEvent)
    {
        SDL3InputAdapter.ProcessSDL3Event(this, sdlEvent);
    }
}

using DirectUI.Input;
using Raylib_cs;
using SDL3;
using System.Numerics;
using System.Runtime.InteropServices;
using static SDL3.SDL;

namespace DirectUI.Backends.SDL3;

internal static class SDL3InputAdapter
{
    internal static unsafe void ProcessSDL3Event(InputManager manager, Event sdlEvent)
    {
        switch ((EventType)sdlEvent.Type)
        {
            case EventType.MouseButtonDown:
                manager.SetMousePosition((int)sdlEvent.Button.X, (int)sdlEvent.Button.Y);
                manager.SetMouseDown(MapSDL3MouseButtonToDirectUIButton(sdlEvent.Button.Button));
                break;
            case EventType.MouseButtonUp:
                manager.SetMousePosition((int)sdlEvent.Button.X, (int)sdlEvent.Button.Y);
                manager.SetMouseUp(MapSDL3MouseButtonToDirectUIButton(sdlEvent.Button.Button));
                break;
            case EventType.MouseMotion:
                manager.SetMousePosition((int)sdlEvent.Motion.X, (int)sdlEvent.Motion.Y);
                break;
            case EventType.MouseWheel:
                float deltaY = sdlEvent.Wheel.Y;
                manager.AddMouseWheelDelta(deltaY);
                break;
            case EventType.KeyDown:
                Keys mappedKeyDown = MapSDL3ScanCodeToDirectUIKey(sdlEvent.Key.Scancode);
                if (mappedKeyDown != Keys.Unknown) manager.AddKeyPressed(mappedKeyDown);
                break;
            case EventType.KeyUp:
                Keys mappedKeyUp = MapSDL3ScanCodeToDirectUIKey(sdlEvent.Key.Scancode);
                if (mappedKeyUp != Keys.Unknown) manager.AddKeyReleased(mappedKeyUp);
                break;
            case EventType.TextInput:
                string typedText = Marshal.PtrToStringUTF8(sdlEvent.Text.Text);
                if (!string.IsNullOrEmpty(typedText))
                {
                    foreach (char c in typedText)
                    {
                        manager.AddCharacterInput(c);
                    }
                }
                break;
        }
    }

    private static MouseButton MapSDL3MouseButtonToDirectUIButton(byte sdlButton)
    {
        return sdlButton switch
        {
            SDL.ButtonLeft => MouseButton.Left,
            SDL.ButtonMiddle => MouseButton.Middle,
            SDL.ButtonRight => MouseButton.Right,
            SDL.ButtonX1 => MouseButton.XButton1,
            SDL.ButtonX2 => MouseButton.XButton2,
            _ => MouseButton.Left,
        };
    }

    private static Keys MapSDL3ScanCodeToDirectUIKey(Scancode sdlScancode)
    {
        return sdlScancode switch
        {
            Scancode.Backspace => Keys.Backspace,
            Scancode.Tab => Keys.Tab,
            Scancode.Return => Keys.Enter,
            Scancode.LShift => Keys.Shift,
            Scancode.RShift => Keys.Shift,
            Scancode.LCtrl => Keys.Control,
            Scancode.RCtrl => Keys.Control,
            Scancode.LAlt => Keys.Alt,
            Scancode.RAlt => Keys.Alt,
            Scancode.Pause => Keys.Pause,
            Scancode.Capslock => Keys.CapsLock,
            Scancode.Escape => Keys.Escape,
            Scancode.Space => Keys.Space,
            Scancode.Pageup => Keys.PageUp,
            Scancode.Pagedown => Keys.PageDown,
            Scancode.End => Keys.End,
            Scancode.Home => Keys.Home,
            Scancode.Left => Keys.LeftArrow,
            Scancode.Up => Keys.UpArrow,
            Scancode.Right => Keys.RightArrow,
            Scancode.Down => Keys.DownArrow,
            Scancode.Insert => Keys.Insert,
            Scancode.Delete => Keys.Delete,
            Scancode.A => Keys.A,
            Scancode.B => Keys.B,
            Scancode.C => Keys.C,
            Scancode.D => Keys.D,
            Scancode.E => Keys.E,
            Scancode.F => Keys.F,
            Scancode.G => Keys.G,
            Scancode.H => Keys.H,
            Scancode.I => Keys.I,
            Scancode.J => Keys.J,
            Scancode.K => Keys.K,
            Scancode.L => Keys.L,
            Scancode.M => Keys.M,
            Scancode.N => Keys.N,
            Scancode.O => Keys.O,
            Scancode.P => Keys.P,
            Scancode.Q => Keys.Q,
            Scancode.R => Keys.R,
            Scancode.S => Keys.S,
            Scancode.T => Keys.T,
            Scancode.U => Keys.U,
            Scancode.V => Keys.V,
            Scancode.W => Keys.W,
            Scancode.X => Keys.X,
            Scancode.Y => Keys.Y,
            Scancode.Z => Keys.Z,
            Scancode.F1 => Keys.F1,
            Scancode.F2 => Keys.F2,
            Scancode.F3 => Keys.F3,
            Scancode.F4 => Keys.F4,
            Scancode.F5 => Keys.F5,
            Scancode.F6 => Keys.F6,
            Scancode.F7 => Keys.F7,
            Scancode.F8 => Keys.F8,
            Scancode.F9 => Keys.F9,
            Scancode.F10 => Keys.F10,
            Scancode.F11 => Keys.F11,
            Scancode.F12 => Keys.F12,
            Scancode.LGUI => Keys.LeftWindows,
            Scancode.RGUI => Keys.RightWindows,
            Scancode.Application => Keys.Menu,
            _ => Keys.Unknown,
        };
    }
}

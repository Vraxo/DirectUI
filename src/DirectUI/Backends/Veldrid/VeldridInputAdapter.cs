using DirectUI.Input;
using Raylib_cs;
using SDL3;
using System.Numerics;
using System.Runtime.InteropServices;
using static SDL3.SDL;

namespace DirectUI.Backends.Veldrid;

internal static class VeldridInputAdapter
{
    internal static void ProcessVeldridInput(InputManager manager, Veldrid.InputSnapshot snapshot)
    {
        manager.SetMousePosition((int)snapshot.MousePosition.X, (int)snapshot.MousePosition.Y);
        manager.AddMouseWheelDelta(snapshot.WheelDelta);

        foreach (Veldrid.KeyEvent keyEvent in snapshot.KeyEvents)
        {
            Keys mappedKey = MapVeldridKeyToDirectUIKey(keyEvent.Key);
            if (mappedKey == Keys.Unknown) continue;

            if (keyEvent.Down)
            {
                manager.AddKeyPressed(mappedKey);
            }
            else
            {
                manager.AddKeyReleased(mappedKey);
            }
        }

        foreach (var mouseEvent in snapshot.MouseEvents)
        {
            MouseButton mappedButton = MapVeldridMouseButtonToDirectUIButton(mouseEvent.MouseButton);
            if (mouseEvent.Down)
            {
                manager.SetMouseDown(mappedButton);
            }
            else
            {
                manager.SetMouseUp(mappedButton);
            }
        }

        foreach (char c in snapshot.KeyCharPresses)
        {
            manager.AddCharacterInput(c);
        }
    }

    private static Keys MapVeldridKeyToDirectUIKey(Veldrid.Key key)
    {
        throw new NotImplementedException();
    }

    private static MouseButton MapVeldridMouseButtonToDirectUIButton(Veldrid.MouseButton vdButton)
    {
        return vdButton switch
        {
            Veldrid.MouseButton.Left => MouseButton.Left,
            Veldrid.MouseButton.Right => MouseButton.Right,
            Veldrid.MouseButton.Middle => MouseButton.Middle,
            Veldrid.MouseButton.Button1 => MouseButton.XButton1,
            Veldrid.MouseButton.Button2 => MouseButton.XButton2,
            _ => MouseButton.Left,
        };
    }
}

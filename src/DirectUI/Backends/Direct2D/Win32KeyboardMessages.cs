using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DirectUI.Backends.Direct2D;

internal static class Win32KeyboardMessages
{
    internal static IntPtr Handle_WmKey(Win32Window window, bool isDown, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        Keys key = (Keys)wParam;
        if (isDown) window.RaiseKeyDown(key);
        else window.RaiseKeyUp(key);
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmChar(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        window.RaiseChar((char)wParam);
        return IntPtr.Zero;
    }
}

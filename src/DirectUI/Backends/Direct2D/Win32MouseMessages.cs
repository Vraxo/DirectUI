using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DirectUI.Backends.Direct2D;

internal static class Win32MouseMessages
{
    internal static IntPtr Handle_WmMouseMove(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        window.RaiseMouseMove(NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmMouseButton(Win32Window window, MouseButton button, IntPtr hWnd, IntPtr wParam, IntPtr lParam, bool isDown)
    {
        if (isDown) NativeMethods.SetCapture(hWnd);
        else NativeMethods.ReleaseCapture();

        if (isDown) window.RaiseMouseDown(button, NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        else window.RaiseMouseUp(button, NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmXMouseButton(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam, bool isDown)
    {
        short xButton = NativeMethods.HiWord(wParam);
        MouseButton button = (xButton == 1) ? MouseButton.XButton1 : MouseButton.XButton2;

        if (isDown) NativeMethods.SetCapture(hWnd);
        else NativeMethods.ReleaseCapture();

        if (isDown) window.RaiseMouseDown(button, NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        else window.RaiseMouseUp(button, NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmMouseWheel(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        short wheelDelta = NativeMethods.HiWord(wParam);
        window.RaiseMouseWheel((float)wheelDelta / 120.0f);
        return IntPtr.Zero;
    }
}

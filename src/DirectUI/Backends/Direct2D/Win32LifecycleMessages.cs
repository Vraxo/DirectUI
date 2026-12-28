using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DirectUI.Backends.Direct2D;

internal static class Win32LifecycleMessages
{
    internal static IntPtr Handle_WmPaint(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        window.RaisePaint();
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmSize(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        window.RaiseSize(NativeMethods.LoWord(lParam), NativeMethods.HiWord(lParam));
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmClose(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        if (window.RaiseClose())
        {
            NativeMethods.DestroyWindow(hWnd);
        }
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmDestroy(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        Console.WriteLine($"WM_DESTROY for {window.Handle}.");
        Win32WindowHost.UnregisterWindow(window);
        window.RaiseDestroy();

        if (window.IsOwnerless)
        {
            Win32WindowHost.Exit();
        }
        return IntPtr.Zero;
    }

    internal static IntPtr Handle_WmNcDestroy(Win32Window window, IntPtr hWnd, IntPtr wParam, IntPtr lParam)
    {
        Console.WriteLine($"WM_NCDESTROY: Releasing GCHandle for {hWnd}.");

        IntPtr ptr = NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWLP_USERDATA);

        if (ptr != IntPtr.Zero)
        {
            var handle = GCHandle.FromIntPtr(ptr);

            if (handle.IsAllocated)
            {
                handle.Free();
            }

            NativeMethods.SetWindowLongPtr(hWnd, NativeMethods.GWLP_USERDATA, IntPtr.Zero);
        }

        window.ReleaseGcHandle();

        window.ClearHwnd();
        return IntPtr.Zero;
    }
}

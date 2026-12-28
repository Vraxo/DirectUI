using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DirectUI.Backends.Direct2D;

public abstract class Win32Window : IDisposable
{
    private readonly string _windowClassName;
    private readonly string _windowTitle;
    private readonly int _initialWidth;
    private readonly int _initialHeight;
    private IntPtr _hwnd = IntPtr.Zero;
    private IntPtr _hInstance = IntPtr.Zero;
    private NativeMethods.WndProc _wndProcDelegate;
    private bool _isDisposed = false;
    private static readonly HashSet<string> RegisteredClassNames = new HashSet<string>();
    private GCHandle _gcHandle;

    private readonly Dictionary<uint, Func<IntPtr, IntPtr, IntPtr, IntPtr>> _messageHandlers;

    public IntPtr Handle => _hwnd;
    public string Title => _windowTitle;
    public int Width { get; protected set; }
    public int Height { get; protected set; }
    protected IntPtr OwnerHandle { get; private set; } = IntPtr.Zero;

    protected Win32Window(string title, int width, int height, string className = null)
    {
        _windowTitle = title ?? "Win32 Window";
        _initialWidth = width > 0 ? width : 800;
        _initialHeight = height > 0 ? height : 600;
        Width = _initialWidth;
        Height = _initialHeight;
        _windowClassName = className ?? ("Win32Window_" + Guid.NewGuid().ToString("N"));
        _wndProcDelegate = Win32MessageRouter.WindowProcedure;

        _messageHandlers = new Dictionary<uint, Func<IntPtr, IntPtr, IntPtr, IntPtr>>();
        InitializeMessageHandlers();
    }

    private void InitializeMessageHandlers()
    {
        _messageHandlers.Add(NativeMethods.WM_PAINT, (h, w, l) => Win32LifecycleMessages.Handle_WmPaint(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_SIZE, (h, w, l) => Win32LifecycleMessages.Handle_WmSize(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_MOUSEMOVE, (h, w, l) => Win32MouseMessages.Handle_WmMouseMove(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_LBUTTONDOWN, (h, w, l) => Win32MouseMessages.Handle_WmMouseButton(this, MouseButton.Left, h, w, l, true));
        _messageHandlers.Add(NativeMethods.WM_LBUTTONUP, (h, w, l) => Win32MouseMessages.Handle_WmMouseButton(this, MouseButton.Left, h, w, l, false));
        _messageHandlers.Add(NativeMethods.WM_RBUTTONDOWN, (h, w, l) => Win32MouseMessages.Handle_WmMouseButton(this, MouseButton.Right, h, w, l, true));
        _messageHandlers.Add(NativeMethods.WM_MBUTTONDOWN, (h, w, l) => Win32MouseMessages.Handle_WmMouseButton(this, MouseButton.Middle, h, w, l, true));
        _messageHandlers.Add(NativeMethods.WM_MBUTTONUP, (h, w, l) => Win32MouseMessages.Handle_WmMouseButton(this, MouseButton.Middle, h, w, l, false));
        _messageHandlers.Add(NativeMethods.WM_XBUTTONDOWN, (h, w, l) => Win32MouseMessages.Handle_WmXMouseButton(this, h, w, l, true));
        _messageHandlers.Add(NativeMethods.WM_XBUTTONUP, (h, w, l) => Win32MouseMessages.Handle_WmXMouseButton(this, h, w, l, false));
        _messageHandlers.Add(NativeMethods.WM_MOUSEWHEEL, (h, w, l) => Win32MouseMessages.Handle_WmMouseWheel(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_KEYDOWN, (h, w, l) => Win32KeyboardMessages.Handle_WmKey(this, true, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_KEYUP, (h, w, l) => Win32KeyboardMessages.Handle_WmKey(this, false, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_SYSKEYUP, (h, w, l) => Win32KeyboardMessages.Handle_WmKey(this, false, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_CHAR, (h, w, l) => Win32KeyboardMessages.Handle_WmChar(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_CLOSE, (h, w, l) => Win32LifecycleMessages.Handle_WmClose(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_DESTROY, (h, w, l) => Win32LifecycleMessages.Handle_WmDestroy(this, h, w, l));
        _messageHandlers.Add(NativeMethods.WM_NCDESTROY, (h, w, l) => Win32LifecycleMessages.Handle_WmNcDestroy(this, h, w, l));
    }

    public bool Create(IntPtr owner = default, uint? style = null, int? x = null, int? y = null)
    {
        OwnerHandle = owner;

        if (_hwnd != IntPtr.Zero)
        {
            return true;
        }

        if (!TryCreateWindow(owner, style, x, y))
        {
            Console.WriteLine("Window creation failed.");
            Dispose();
            return false;
        }

        if (!Initialize())
        {
            Console.WriteLine("Derived init failed.");
            Dispose();
            return false;
        }

        NativeMethods.ShowWindow(_hwnd, NativeMethods.SW_SHOWNORMAL);
        NativeMethods.UpdateWindow(_hwnd);

        return true;
    }

    private bool TryCreateWindow(IntPtr owner, uint? style, int? x, int? y)
    {
        _hInstance = NativeMethods.GetModuleHandle(null);

        if (_hInstance == IntPtr.Zero)
        {
            _hInstance = Process.GetCurrentProcess().Handle;
        }

        Win32WindowHost.RegisterWindow(this);

        lock (RegisteredClassNames)
        {
            if (!RegisteredClassNames.Contains(_windowClassName))
            {
                NativeMethods.WNDCLASSEX wndClass = new()
                {
                    cbSize = Marshal.SizeOf(typeof(NativeMethods.WNDCLASSEX)),
                    style = NativeMethods.CS_HREDRAW | NativeMethods.CS_VREDRAW,
                    lpfnWndProc = _wndProcDelegate,
                    hInstance = _hInstance,
                    lpszClassName = _windowClassName,
                    hIcon = NativeMethods.LoadIcon(IntPtr.Zero, (IntPtr)32512),
                    hCursor = NativeMethods.LoadCursor(IntPtr.Zero, 32512),
                };

                if (NativeMethods.RegisterClassEx(ref wndClass) == 0)
                {
                    Console.WriteLine($"RegisterClassEx failed: {Marshal.GetLastWin32Error()}");
                    return false;
                }

                RegisteredClassNames.Add(_windowClassName);
                Console.WriteLine($"Class '{_windowClassName}' registered.");
            }
        }

        _gcHandle = GCHandle.Alloc(this, GCHandleType.Normal);

        uint windowStyle = style ?? (NativeMethods.WS_OVERLAPPEDWINDOW | NativeMethods.WS_VISIBLE);

        int finalX = x ?? NativeMethods.CW_USEDEFAULT;
        int finalY = y ?? NativeMethods.CW_USEDEFAULT;

        _hwnd = NativeMethods.CreateWindowEx(
            0,
            _windowClassName,
            _windowTitle,
            windowStyle,
            finalX,
            finalY,
            _initialWidth,
            _initialHeight,
            owner,
            IntPtr.Zero,
            _hInstance,
            GCHandle.ToIntPtr(_gcHandle));

        if (_hwnd == IntPtr.Zero)
        {
            Console.WriteLine($"CreateWindowEx failed: {Marshal.GetLastWin32Error()}");

            if (_gcHandle.IsAllocated)
            {
                _gcHandle.Free();
            }

            return false;
        }

        Console.WriteLine($"Window created: {_hwnd}"); return true;
    }

    protected virtual IntPtr HandleMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (_messageHandlers.TryGetValue(msg, out var handler))
        {
            return handler(hWnd, wParam, lParam);
        }
        return NativeMethods.DefWindowProc(hWnd, msg, wParam, lParam);
    }

    internal IntPtr DispatchMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        return HandleMessage(hWnd, msg, wParam, lParam);
    }

    internal bool IsOwnerless => OwnerHandle == IntPtr.Zero;

    internal void RaisePaint() => OnPaint();

    internal void RaiseSize(int width, int height)
    {
        Width = width;
        Height = height;
        OnSize(width, height);
    }

    internal void RaiseMouseMove(int x, int y) => OnMouseMove(x, y);

    internal void RaiseMouseDown(MouseButton button, int x, int y) => OnMouseDown(button, x, y);

    internal void RaiseMouseUp(MouseButton button, int x, int y) => OnMouseUp(button, x, y);

    internal void RaiseMouseWheel(float delta) => OnMouseWheel(delta);

    internal void RaiseKeyDown(Keys key) => OnKeyDown(key);

    internal void RaiseKeyUp(Keys key) => OnKeyUp(key);

    internal void RaiseChar(char c) => OnChar(c);

    internal bool RaiseClose() => OnClose();

    internal void RaiseDestroy() => OnDestroy();

    internal void ReleaseGcHandle()
    {
        if (_gcHandle.IsAllocated)
        {
            _gcHandle.Free();
            _gcHandle = default;
        }
    }

    internal void ClearHwnd()
    {
        _hwnd = IntPtr.Zero;
    }

    public void Close()
    {
        if (_hwnd == IntPtr.Zero)
        {
            return;
        }

        NativeMethods.PostMessage(_hwnd, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
    }

    public void Invalidate()
    {
        if (_hwnd == IntPtr.Zero)
        {
            return;
        }

        NativeMethods.InvalidateRect(_hwnd, IntPtr.Zero, false);
    }

    public virtual void FrameUpdate()
    {

    }

    internal bool GetWindowRect(out NativeMethods.RECT rect)
    {
        if (Handle == IntPtr.Zero)
        {
            rect = default;
            return false;
        }

        return NativeMethods.GetWindowRect(Handle, out rect);
    }

    protected virtual bool Initialize()
    {
        return true;
    }

    protected abstract void OnPaint();

    protected virtual void OnSize(int width, int height)
    {

    }

    protected virtual void OnMouseDown(MouseButton button, int x, int y)
    {

    }

    protected virtual void OnMouseUp(MouseButton button, int x, int y)
    {

    }

    protected virtual void OnMouseMove(int x, int y)
    {

    }

    protected virtual void OnKeyDown(Keys key)
    {

    }

    protected virtual void OnKeyUp(Keys key)
    {

    }

    protected virtual void OnMouseWheel(float delta)
    {

    }

    protected virtual void OnChar(char c)
    {

    }

    protected virtual bool OnClose()
    {
        return true;
    }

    protected virtual void OnDestroy()
    {

    }

    protected virtual void Cleanup()
    {

    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (disposing)
        {
            Console.WriteLine("Disposing Win32Window (managed)...");
            Cleanup();
        }

        Console.WriteLine("Disposing Win32Window (unmanaged)...");

        if (_hwnd != IntPtr.Zero)
        {
            Console.WriteLine($"Destroying window {_hwnd} during Dispose...");
            NativeMethods.DestroyWindow(_hwnd);
            _hwnd = IntPtr.Zero;
        }
        else
        {
            if (_gcHandle.IsAllocated)
            {
                Console.WriteLine("Freeing dangling GCHandle during Dispose (unexpected, but cleaning up).");
                _gcHandle.Free();
                _gcHandle = default;
            }
        }

        _isDisposed = true;

        Console.WriteLine("Win32Window disposed.");
    }

    ~Win32Window()
    {
        Console.WriteLine("Win32Window Finalizer!");
        Dispose(false);
    }
}
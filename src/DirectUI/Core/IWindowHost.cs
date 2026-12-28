using DirectUI.Input;
using Vortice.Mathematics;
using SizeI = Vortice.Mathematics.SizeI;

namespace DirectUI.Core;

public interface IWindowHost : IDisposable
{
    IntPtr Handle { get; }

    AppEngine AppEngine { get; }

    InputManager Input { get; }

    SizeI ClientSize { get; }

    bool ShowFpsCounter { get; set; }

    IModalWindowService ModalWindowService { get; }

    bool Initialize(Action<UIContext> uiDrawCallback, Color4 backgroundColor, float initialScale = 1.0f);

    void RunLoop();

    void Cleanup();
}
namespace DirectUI.Core;

public interface IModalWindowService
{
    void OpenModalWindow(string title, int width, int height, Action<UIContext> drawCallback, Action<int>? onClosedCallback = null);

    void CloseModalWindow(int resultCode = 0);

    bool IsModalWindowOpen { get; }
}

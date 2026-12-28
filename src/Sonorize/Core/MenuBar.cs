using System;
using System.Numerics;
using DirectUI;
using DirectUI.Core;

namespace Sonorize.Core;

public class MenuBar
{
    private readonly Action _onOpenSettings;

    public MenuBar(Action onOpenSettings)
    {
        _onOpenSettings = onOpenSettings ?? throw new ArgumentNullException(nameof(onOpenSettings));
    }

    public void Draw(UIContext context)
    {
    }
}
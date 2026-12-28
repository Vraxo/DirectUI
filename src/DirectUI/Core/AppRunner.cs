using DirectUI.Backends.SDL3;
using DirectUI.Backends.SkiaSharp;
using DirectUI.Core;
using DirectUI.Styling;
using DirectUI.Backends.Direct2D;
using DirectUI.Backends.Raylib;

namespace DirectUI;

public static class ApplicationRunner
{
    private static bool _isSavedOnExit = false;

    public static void Run(GraphicsBackend backend, Func<IWindowHost, IAppLogic> appLogicFactory)
    {
        IWindowHost? host = null;
        IAppLogic? appLogic = null;

        var settings = SettingsManager.LoadSettings();

        StyleManager.LoadStylesFromFile(Path.Combine(AppContext.BaseDirectory, "Data", "styles.yaml"));

        Action? saveAction = null;

        try
        {
            host = backend switch
            {
                GraphicsBackend.Raylib => new RaylibWindowHost("My Raylib App", 1024, 768, new Vortice.Mathematics.Color4(45 / 255f, 45 / 255f, 45 / 255f, 1.0f)),
                GraphicsBackend.Direct2D => new Win32WindowHost("My D2D App", 1024, 768),
                GraphicsBackend.SDL3 => new SDL3WindowHost("My SDL3 App", 1024, 768, new Vortice.Mathematics.Color4(45 / 255f, 45 / 255f, 45 / 255f, 1.0f)),
                GraphicsBackend.SkiaSharp => new SilkNetWindowHost("My Skia App", 1024, 768, new Vortice.Mathematics.Color4(45 / 255f, 45 / 255f, 45 / 255f, 1.0f)),
                _ => throw new ArgumentOutOfRangeException(nameof(backend), backend, "Unsupported graphics backend.")
            };

            Console.WriteLine($"Using {backend} Backend.");

            appLogic = appLogicFactory(host);

            if (host.Initialize(appLogic.DrawUI, new Vortice.Mathematics.Color4(45 / 255f, 45 / 255f, 45 / 255f, 1.0f), settings.UIScale))
            {
                saveAction = () =>
                {
                    if (_isSavedOnExit || appLogic is null) return;

                    Console.WriteLine("Exit detected. Saving application state...");
                    appLogic.SaveState();

                    if (host?.AppEngine is not null)
                    {
                        settings.UIScale = host.AppEngine.UIScale;
                        SettingsManager.SaveSettings(settings);
                        Console.WriteLine($"Saved UI Scale: {settings.UIScale}");
                    }

                    _isSavedOnExit = true;
                };

                AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
                {
                    saveAction?.Invoke();
                };

                host.RunLoop();
            }
            else
            {
                Console.WriteLine($"Failed to initialize {backend} application.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unhandled exception occurred: {ex}");
        }
        finally
        {
            saveAction?.Invoke();

            host?.Cleanup();
            host?.Dispose();
        }
    }

}
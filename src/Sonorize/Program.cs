using DirectUI;
using Sonorize.Core;

namespace Sonorize;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var backend = GraphicsBackend.SkiaSharp;
        ApplicationRunner.Run(backend, host => new SonorizeLogic(host));
    }
}
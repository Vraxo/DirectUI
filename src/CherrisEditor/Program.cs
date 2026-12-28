using System;
using DirectUI;
using DirectUI.Core;
using CherrisEditor.Core;

namespace CherrisEditor
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationRunner.Run(GraphicsBackend.SkiaSharp,
                (host) => new EditorAppLogic(host));
        }
    }
}
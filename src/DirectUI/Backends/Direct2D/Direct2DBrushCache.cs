using DirectUI.Core;
using SharpGen.Runtime;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DirectWrite;
using Vortice.DXGI;
using Vortice.Mathematics;
using InputElementDescription = Vortice.Direct3D11.InputElementDescription;

namespace DirectUI.Backends.Direct2D;

internal sealed class Direct2DBrushCache : IDisposable
{
    private readonly DuiGraphicsDevice _graphicsDevice;
    private readonly Dictionary<Color, ID2D1SolidColorBrush> _brushCache = new();

    internal Direct2DBrushCache(DuiGraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    internal ID2D1SolidColorBrush? GetOrCreateBrush(Drawing.Color color)
    {
        var renderTarget = _graphicsDevice.RenderTarget;
        if (renderTarget is null)
        {
            return null;
        }

        if (_brushCache.TryGetValue(color, out var brush) && brush is not null)
        {
            return brush;
        }

        if (brush is null && _brushCache.ContainsKey(color))
        {
            _brushCache.Remove(color);
        }

        try
        {
            Vortice.Mathematics.Color4 color4 = color;
            brush = renderTarget.CreateSolidColorBrush(color4);
            if (brush is not null)
            {
                _brushCache[color] = brush;
                return brush;
            }

            Console.WriteLine($"Warning: CreateSolidColorBrush returned null for color {color}");
            return null;
        }
        catch (SharpGenException ex) when (ex.ResultCode.Code == Vortice.Direct2D1.ResultCode.RecreateTarget.Code)
        {
            Console.WriteLine($"Brush creation failed due to RecreateTarget error (Color: {color}). External cleanup needed.");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating brush for color {color}: {ex.Message}");
            return null;
        }
    }

    public void Dispose()
    {
        foreach (var pair in _brushCache)
        {
            pair.Value?.Dispose();
        }
        _brushCache.Clear();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Daw.Core;
using DirectUI;
using DirectUI.Core;
using DirectUI.Input;
using Vortice.Mathematics;
using Daw.Song;

namespace Daw.PianoRoll;

internal sealed class PianoRollCoordinates
{
    private readonly PianoRollState _state;
    private Song? _song;

    internal Song? Song
    {
        get => _song;
        set => _song = value;
    }

    internal PianoRollCoordinates(PianoRollState state)
    {
        _state = state;
    }

    internal float GetPixelsPerMs()
    {
        if (_song is null || _song.Tempo <= 0) return 0.0f;
        float msPerBeat = (float)(60000.0 / _song.Tempo);
        return (DawMetrics.PixelsPerBeat / msPerBeat) * _state.Zoom;
    }

    internal Vector2 GridToScreen(float timeMs, int pitch, Rect gridArea)
    {
        float pixelsPerMs = GetPixelsPerMs();
        float pitchHeight = gridArea.Height / (DawMetrics.MaxPitch - DawMetrics.MinPitch + 1);
        float x = gridArea.X + (timeMs * pixelsPerMs) - _state.PanOffset.X;
        float y = gridArea.Y + ((DawMetrics.MaxPitch - pitch) * pitchHeight) - _state.PanOffset.Y;
        return new Vector2(x, y);
    }

    internal (float timeMs, int pitch) ScreenToGrid(Vector2 screenPos, Rect gridArea)
    {
        float pixelsPerMs = GetPixelsPerMs();
        if (pixelsPerMs <= 0) return (0, DawMetrics.MinPitch);

        float pitchHeight = gridArea.Height / (DawMetrics.MaxPitch - DawMetrics.MinPitch + 1);
        float timeMs = (screenPos.X - gridArea.X + _state.PanOffset.X) / pixelsPerMs;
        int pitch = DawMetrics.MaxPitch - (int)((screenPos.Y - gridArea.Y + _state.PanOffset.Y) / pitchHeight);

        timeMs = Math.Max(0, timeMs);
        pitch = Math.Clamp(pitch, DawMetrics.MinPitch, DawMetrics.MaxPitch);

        return (timeMs, pitch);
    }
}

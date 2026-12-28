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

internal sealed class PianoRollGridRenderer
{
    private readonly PianoRollState _state;
    private readonly PianoRollCoordinates _coordinates;
    private readonly bool[] _isBlackKey = new bool[12];

    internal PianoRollGridRenderer(PianoRollState state, PianoRollCoordinates coordinates)
    {
        _state = state;
        _coordinates = coordinates;

        var blackKeys = new[] { 1, 3, 6, 8, 10 };
        for (int i = 0; i < 12; i++)
        {
            _isBlackKey[i] = blackKeys.Contains(i);
        }
    }

    internal void DrawKeyboard(Rect keyboardArea)
    {
        var renderer = UI.Context.Renderer;
        float pitchHeight = keyboardArea.Height / (DawMetrics.MaxPitch - DawMetrics.MinPitch + 1);

        for (int pitch = DawMetrics.MaxPitch; pitch >= DawMetrics.MinPitch; pitch--)
        {
            float y = keyboardArea.Y + (DawMetrics.MaxPitch - pitch) * pitchHeight;
            var keyRect = new Rect(keyboardArea.X, y, keyboardArea.Width, pitchHeight);

            bool isBlack = _isBlackKey[pitch % 12];
            var keyColor = isBlack ? DawTheme.PianoBlackKey : DawTheme.PianoWhiteKey;
            var textColor = isBlack ? DawTheme.PianoWhiteKey : DawTheme.PianoBlackKey;

            renderer.DrawBox(keyRect, new BoxStyle { FillColor = keyColor, BorderColor = DawTheme.Border, BorderLengthLeft = 0, Roundness = 0 });

            if (pitch % 12 == 0)
            {
                UI.Text($"key_label_{pitch}", $"C{pitch / 12 - 1}",
                    new Vector2(keyRect.Left + 5, keyRect.Top),
                    new ButtonStyle { FontColor = textColor, FontSize = 10 });
            }
        }
    }

    internal void DrawGrid(Rect gridArea, Song song)
    {
        var renderer = UI.Context.Renderer;
        float pixelsPerMs = _coordinates.GetPixelsPerMs();
        if (pixelsPerMs <= 0) return;

        float msPerBeat = (float)(60000.0 / song.Tempo);
        float pitchHeight = gridArea.Height / (DawMetrics.MaxPitch - DawMetrics.MinPitch + 1);
        float pixelsPerBeat = msPerBeat * pixelsPerMs;

        for (int pitch = DawMetrics.MaxPitch; pitch >= DawMetrics.MinPitch; pitch--)
        {
            float y = gridArea.Y + (DawMetrics.MaxPitch - pitch) * pitchHeight;
            var color = _isBlackKey[pitch % 12] ? DawTheme.PanelBackground : DawTheme.Background;
            renderer.DrawBox(new Rect(gridArea.X, y, gridArea.Width, pitchHeight), new BoxStyle { FillColor = color, Roundness = 0 });
        }

        float startX = gridArea.X - (_state.PanOffset.X % pixelsPerBeat);
        int beatIndex = (int)(_state.PanOffset.X / pixelsPerBeat);

        for (float x = startX; x < gridArea.Right; x += pixelsPerBeat)
        {
            bool isMeasure = beatIndex % 4 == 0;
            var color = isMeasure ? DawTheme.PianoRollGridAccent : DawTheme.PianoRollGrid;
            renderer.DrawLine(new Vector2(x, gridArea.Y), new Vector2(x, gridArea.Bottom), color, 1f);
            beatIndex++;
        }

        if (song is not null && song.IsLoopingEnabled)
        {
            float loopStartX = gridArea.X + (song.LoopStartMs * pixelsPerMs) - _state.PanOffset.X;
            float loopEndX = gridArea.X + (song.LoopEndMs * pixelsPerMs) - _state.PanOffset.X;
            var loopRect = new Rect(loopStartX, gridArea.Y, loopEndX - loopStartX, gridArea.Height);

            var loopOverlayColor = new Color4(DawTheme.Accent.R, DawTheme.Accent.G, DawTheme.Accent.B, 0.2f);
            renderer.DrawBox(loopRect, new BoxStyle { FillColor = loopOverlayColor, Roundness = 0, BorderLength = 0 });
        }
    }

    internal void DrawNotes(Rect gridArea, Song? song, MidiTrack? activeTrack)
    {
        if (song is null || activeTrack is null) return;
        var renderer = UI.Context.Renderer;

        float pixelsPerMs = _coordinates.GetPixelsPerMs();
        if (pixelsPerMs <= 0) return;

        foreach (var note in activeTrack.Events)
        {
            var noteScreenPos = _coordinates.GridToScreen(note.StartTimeMs, note.Pitch, gridArea);
            float width = note.DurationMs * pixelsPerMs;
            var noteRect = new Rect(noteScreenPos.X, noteScreenPos.Y, width, DawMetrics.NoteHeight);

            if (noteRect.Right < gridArea.X || noteRect.X > gridArea.Right)
                continue;

            bool isSelected = _state.SelectedNotes.Contains(note);
            var style = new BoxStyle
            {
                FillColor = DawTheme.Accent,
                BorderColor = isSelected ? DawTheme.Selection : DawTheme.AccentBright,
                BorderLength = isSelected ? 2f : 1f,
                Roundness = 0.1f
            };
            renderer.DrawBox(noteRect, style);
        }
    }

    internal void DrawSelectionBox()
    {
        if (!_state.IsBoxSelecting) return;
        var style = new BoxStyle
        {
            FillColor = new Color4(DawTheme.Selection.R, DawTheme.Selection.G, DawTheme.Selection.B, 0.2f),
            BorderColor = DawTheme.Selection,
            BorderLength = 1f,
            Roundness = 0f
        };
        UI.Context.Renderer.DrawBox(_state.SelectionBox, style);
    }

    internal void DrawPlaybackCursor(Rect gridArea, bool isPlaying, long currentTimeMs)
    {
        if (!isPlaying) return;

        float pixelsPerMs = _coordinates.GetPixelsPerMs();
        if (pixelsPerMs <= 0) return;
        float cursorX = gridArea.X + (currentTimeMs * pixelsPerMs) - _state.PanOffset.X;

        if (cursorX < gridArea.X || cursorX > gridArea.Right) return;

        var renderer = UI.Context.Renderer;
        renderer.DrawLine(
            new Vector2(cursorX, gridArea.Y),
            new Vector2(cursorX, gridArea.Bottom),
            DawTheme.AccentBright,
            2f);
    }
}

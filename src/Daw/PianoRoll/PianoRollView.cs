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

public class PianoRollView
{
    private readonly PianoRollState _state = new();
    private readonly PianoRollCoordinates _coordinates;
    private readonly PianoRollInteractionHandler _interactionHandler;
    private readonly PianoRollGridRenderer _gridRenderer;
    private readonly VelocityPaneView _velocityPaneView = new();
    private MidiTrack? _activeTrack;
    private Song? _song;
    private PianoRollTool _currentTool;

    public PianoRollView()
    {
        _coordinates = new PianoRollCoordinates(_state);
        _interactionHandler = new PianoRollInteractionHandler(_state, _coordinates);
        _gridRenderer = new PianoRollGridRenderer(_state, _coordinates);
    }

    public Vector2 GetPanOffset() => _state.PanOffset;
    public float GetZoom() => _state.Zoom;

    public void Draw(Rect viewArea, MidiTrack? activeTrack, Song song, bool isPlaying, long currentTimeMs, PianoRollTool currentTool)
    {
        _activeTrack = activeTrack;
        _song = song;
        _coordinates.Song = song;
        _currentTool = currentTool;
        var renderer = UI.Context.Renderer;
        var input = UI.Context.InputState;

        var gridArea = new Rect(viewArea.X + DawMetrics.KeyboardWidth, viewArea.Y, viewArea.Width - DawMetrics.KeyboardWidth, viewArea.Height);

        _interactionHandler.HandleInput(input, gridArea, _song, _activeTrack, _currentTool);

        if (_activeTrack is not null)
        {
            _gridRenderer.DrawKeyboard(new Rect(viewArea.X, viewArea.Y, DawMetrics.KeyboardWidth, viewArea.Height));
            _gridRenderer.DrawGrid(gridArea, song);
            _gridRenderer.DrawNotes(gridArea, _song, _activeTrack);
            _gridRenderer.DrawSelectionBox();
            _gridRenderer.DrawPlaybackCursor(gridArea, isPlaying, currentTimeMs);
        }
        else
        {
            var textSize = UI.Context.TextService.MeasureText("No track selected. Please add or select a track.", new ButtonStyle());
            var textPos = new Vector2(
                gridArea.X + (gridArea.Width - textSize.X) / 2,
                gridArea.Y + (gridArea.Height - textSize.Y) / 2
            );
            UI.Text("no_track_selected", "No track selected. Please add or select a track.", textPos);
        }
    }

    public void DrawVelocityPane(Rect velocityArea, Song song)
    {
        _velocityPaneView.Draw(velocityArea, UI.Context, _state, _activeTrack, song, _state.PanOffset, _state.Zoom);
    }
}

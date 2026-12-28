using System;
using System.Numerics;
using Daw.Audio;
using Daw.Core;
using DirectUI;
using DirectUI.Core;
using Vortice.Mathematics;
using Daw.Arrangement;
using Daw.PianoRoll;
using Daw.Song;

namespace Daw.Core;

public class DawAppLogic : IAppLogic
{
    private readonly AudioEngine _audioEngine;
    private readonly MidiEngine _midiEngine;
    private Song _song;
    private const string SongFilePath = "mysong.dawjson";

    // --- UI State ---
    private int _activeTrackIndex = 0;
    private float _leftPanelWidth = 250; // Increased width to accommodate inspector
    private float _bottomPanelHeight = 100; // State for the new velocity panel
    private PianoRollTool _currentTool = PianoRollTool.Select;

    // --- Child Views ---
    private readonly MenuBarView _menuBarView;
    private readonly TransportView _transportView;
    private readonly TimelineView _timelineView;
    private readonly TrackListView _trackListView;
    private readonly InspectorView _inspectorView; // Added InspectorView
    private readonly PianoRollToolbarView _pianoRollToolbarView;
    private readonly PianoRollView _pianoRollView;
    private readonly IWindowHost _host;

    /// <summary>
    /// A small helper class to robustly manage state passed to and from a modal dialog.
    /// This avoids potential C# closure issues with ref-modified variables.
    /// </summary>
    private class RenameModalState
    {
        public string Name;
        public RenameModalState(string initialName) { Name = initialName; }
    }

    public DawAppLogic(IWindowHost host)
    {
        _host = host;
        _audioEngine = new AudioEngine();
        _midiEngine = new MidiEngine(_audioEngine);
        _song = SongSerializer.Load(SongFilePath) ?? CreateDefaultSong();

        _menuBarView = new MenuBarView();
        _transportView = new TransportView(_midiEngine);
        _timelineView = new TimelineView();
        _trackListView = new TrackListView();
        _inspectorView = new InspectorView(); // Instantiate InspectorView
        _pianoRollToolbarView = new PianoRollToolbarView();
        _pianoRollView = new PianoRollView();
    }

    private static Song CreateDefaultSong()
    {
        var song = new Song { Tempo = 120 };
        var leadTrack = new MidiTrack("Lead Melody");
        song.Tracks.Add(leadTrack);

        // Basic C Major Scale
        leadTrack.Events.Add(new NoteEvent(0, 480, 60, 100));     // C
        leadTrack.Events.Add(new NoteEvent(500, 480, 62, 100));    // D
        leadTrack.Events.Add(new NoteEvent(1000, 480, 64, 100));   // E
        leadTrack.Events.Add(new NoteEvent(1500, 480, 65, 100));   // F
        leadTrack.Events.Add(new NoteEvent(2000, 480, 67, 100));   // G
        leadTrack.Events.Add(new NoteEvent(2500, 480, 69, 100));   // A
        leadTrack.Events.Add(new NoteEvent(3000, 480, 71, 100));   // B
        leadTrack.Events.Add(new NoteEvent(3500, 480, 72, 100));   // C
        return song;
    }

    public void DrawUI(UIContext context)
    {
        // Poll the engine every frame for time-sensitive updates like looping
        _midiEngine.Update();

        var windowSize = context.Renderer.RenderTargetSize;

        // Ensure active track index is always valid before drawing
        if (_activeTrackIndex >= _song.Tracks.Count)
        {
            _activeTrackIndex = Math.Max(0, _song.Tracks.Count - 1);
        }

        // --- Step 1: Draw the entire UI. ---
        // This allows all components to process input and update their internal state for this frame.
        DrawTopBar(windowSize);
        DrawMainContent(windowSize);

        // --- Step 2: Handle actions that were generated during the draw pass. ---
        // This is the correct order for an immediate-mode GUI.
        HandleGlobalActions();
        HandleTrackActions();
    }

    private void HandleGlobalActions()
    {
        var fileAction = _menuBarView.GetAction();
        switch (fileAction)
        {
            case MenuBarView.FileAction.Save:
                SongSerializer.Save(_song, SongFilePath);
                break;
            case MenuBarView.FileAction.Load:
                _midiEngine.Stop();
                _song = SongSerializer.Load(SongFilePath) ?? CreateDefaultSong();
                _activeTrackIndex = 0;
                break;
            case MenuBarView.FileAction.Export:
                _midiEngine.ExportToMidiFile(_song, "export.mid");
                break;
        }
    }

    private void HandleTrackActions()
    {
        var (action, index) = _trackListView.GetAction();
        if (action == TrackListView.TrackAction.None) return;

        switch (action)
        {
            case TrackListView.TrackAction.Delete:
                if (index >= 0 && index < _song.Tracks.Count)
                {
                    _song.Tracks.RemoveAt(index);
                }
                break;
            case TrackListView.TrackAction.Rename:
                if (index >= 0 && index < _song.Tracks.Count)
                {
                    PromptForTrackName(index);
                }
                break;
            case TrackListView.TrackAction.MoveUp:
                if (index > 0 && index < _song.Tracks.Count)
                {
                    var track = _song.Tracks[index];
                    _song.Tracks.RemoveAt(index);
                    _song.Tracks.Insert(index - 1, track);
                    _activeTrackIndex = index - 1; // Keep selection on the moved track
                }
                break;
            case TrackListView.TrackAction.MoveDown:
                if (index >= 0 && index < _song.Tracks.Count - 1)
                {
                    var track = _song.Tracks[index];
                    _song.Tracks.RemoveAt(index);
                    _song.Tracks.Insert(index + 1, track);
                    _activeTrackIndex = index + 1; // Keep selection on the moved track
                }
                break;
        }
    }

    private void PromptForTrackName(int trackIndex)
    {
        // Use a state object to robustly capture the string being modified by the modal.
        var modalState = new RenameModalState(_song.Tracks[trackIndex].Name);

        Console.WriteLine($"[RENAME-LOG] Opening rename dialog for track {trackIndex}. Initial name: '{modalState.Name}'.");

        Action<UIContext> drawCallback = (ctx) =>
        {
            // This is the UI for the modal window. It's drawn every frame the modal is open.
            UI.BeginVBoxContainer("rename_vbox", new Vector2(10, 10), 15);

            UI.Text("rename_prompt", "Enter new track name:");

            // The 'ref modalState.Name' here modifies the field on the captured 'modalState' object.
            if (UI.InputText("rename_input", ref modalState.Name, new Vector2(280, 25)))
            {
                // This log will fire every time a character is typed in the InputText widget.
                Console.WriteLine($"[RENAME-LOG] InputText changed. In-modal name is now: '{modalState.Name}'");
            }

            var hboxPos = UI.Context.Layout.GetCurrentPosition();
            UI.BeginHBoxContainer("rename_buttons", hboxPos, 10);
            if (UI.Button("rename_ok", "OK", new Vector2(80, 25)))
            {
                // Close the modal and indicate success with result code 0.
                _host.ModalWindowService.CloseModalWindow(0);
            }
            if (UI.Button("rename_cancel", "Cancel", new Vector2(80, 25)))
            {
                // Close the modal and indicate cancellation with result code 1.
                _host.ModalWindowService.CloseModalWindow(1);
            }
            UI.EndHBoxContainer();

            UI.EndVBoxContainer();
        };

        // This is the callback that executes *after* the modal window is closed.
        Action<int> onClosedCallback = (resultCode) =>
        {
            // This is the crucial moment. We log the value from our state object.
            Console.WriteLine($"[RENAME-LOG] Closed dialog for track {trackIndex}. Result code: {resultCode}.");
            Console.WriteLine($"[RENAME-LOG] Final captured value of name: '{modalState.Name}'.");

            if (resultCode == 0 && !string.IsNullOrWhiteSpace(modalState.Name))
            {
                // If OK was pressed and the name is valid, apply the change.
                _song.Tracks[trackIndex].Name = modalState.Name;
                Console.WriteLine($"[RENAME-LOG] SUCCESS: Applied new name '{modalState.Name}' to track {trackIndex}.");
            }
            else
            {
                // If Cancel was pressed or the name is invalid, do not change anything.
                Console.WriteLine($"[RENAME-LOG] CANCELED: Rename aborted. Track name remains '{_song.Tracks[trackIndex].Name}'.");
            }
        };

        _host.ModalWindowService.OpenModalWindow("Rename Track", 300, 160, drawCallback, onClosedCallback);
    }

    private void DrawTopBar(Vector2 windowSize)
    {
        var topBarArea = new Rect(0, 0, windowSize.X, DawMetrics.TopBarHeight);
        var style = new BoxStyle { FillColor = DawTheme.PanelBackground, BorderColor = DawTheme.Border, BorderLengthBottom = 1, Roundness = 0 };
        UI.Context.Renderer.DrawBox(topBarArea, style);

        // Position menu bar and transport within the top bar
        _menuBarView.Draw(new Vector2(0, 0));
        _transportView.Draw(new Vector2(0, 30), _song);
    }

    private void DrawMainContent(Vector2 windowSize)
    {
        // --- Left Panel: Track List and Inspector ---
        UI.BeginResizableVPanel("left_panel", ref _leftPanelWidth, HAlignment.Left, topOffset: DawMetrics.TopBarHeight, minWidth: 200, maxWidth: 400);
        
        // This VBox now contains both the track list and the inspector
        UI.BeginVBoxContainer("left_panel_vbox", UI.Context.Layout.GetCurrentPosition(), 10);
        
        _trackListView.Draw(_song, ref _activeTrackIndex);
        
        UI.Separator(200, verticalPadding: 10);
        
        var activeTrack = (_song.Tracks.Count > 0 && _activeTrackIndex < _song.Tracks.Count) 
            ? _song.Tracks[_activeTrackIndex] 
            : null;
        _inspectorView.Draw(activeTrack);

        UI.EndVBoxContainer();
        UI.EndResizableVPanel();

        // Right side for Timeline and Piano Roll
        float mainContentX = _leftPanelWidth;
        float mainContentWidth = windowSize.X - _leftPanelWidth;

        // Container for the main editing area (Timeline + Piano Roll + Velocity Pane)
        UI.BeginResizableHPanel("editor_panel", ref _bottomPanelHeight,
            reservedLeftSpace: mainContentX,
            reservedRightSpace: 0,
            topOffset: DawMetrics.TopBarHeight,
            minHeight: 50, maxHeight: 300);

        // This inner part is the Velocity Editor Pane
        var velocityPaneArea = new Rect(
            mainContentX,
            windowSize.Y - _bottomPanelHeight,
            mainContentWidth,
            _bottomPanelHeight
        );

        // Draw the background for the velocity pane
        UI.Context.Renderer.DrawBox(velocityPaneArea, new BoxStyle { FillColor = DawTheme.Background, Roundness = 0 });

        // Pass the song object, which is now required for tempo-correct scaling.
        _pianoRollView.DrawVelocityPane(velocityPaneArea, _song);

        UI.EndResizableHPanel();


        // Calculate the area available for the upper section (Timeline and Piano Roll)
        float upperAreaHeight = windowSize.Y - DawMetrics.TopBarHeight - _bottomPanelHeight;
        if (upperAreaHeight < 0) upperAreaHeight = 0;

        // Timeline
        var timelineArea = new Rect(mainContentX, DawMetrics.TopBarHeight, mainContentWidth, DawMetrics.TimelineHeight);
        float timelineBottom = timelineArea.Y + timelineArea.Height;
        if (timelineBottom <= upperAreaHeight + DawMetrics.TopBarHeight)
        {
            _timelineView.Draw(timelineArea, _song, _pianoRollView.GetPanOffset(), _pianoRollView.GetZoom());
        }


        // Toolbar for Piano Roll Tools
        float toolbarY = DawMetrics.TopBarHeight + DawMetrics.TimelineHeight;
        var toolbarArea = new Rect(mainContentX, toolbarY, mainContentWidth, DawMetrics.PianoRollToolbarHeight);
        float toolbarBottom = toolbarArea.Y + toolbarArea.Height;
        if (toolbarBottom <= upperAreaHeight + DawMetrics.TopBarHeight)
        {
            _pianoRollToolbarView.Draw(toolbarArea, ref _currentTool);
        }

        // Piano Roll
        float pianoRollY = toolbarY + DawMetrics.PianoRollToolbarHeight;
        float availablePianoRollHeight = windowSize.Y - pianoRollY - _bottomPanelHeight;
        if (availablePianoRollHeight > 0)
        {
            var pianoRollArea = new Rect(mainContentX, pianoRollY, mainContentWidth, availablePianoRollHeight);
            var pianoRollActiveTrack = (_song.Tracks.Count > 0) ? _song.Tracks[_activeTrackIndex] : null;
            _pianoRollView.Draw(pianoRollArea, pianoRollActiveTrack, _song, _midiEngine.IsPlaying, _midiEngine.CurrentTimeMs, _currentTool);
        }
    }

    public void SaveState()
    {
        SongSerializer.Save(_song, SongFilePath);
        _midiEngine.Dispose();
        _audioEngine.Dispose();
    }
}

using System;
using System.Numerics;
using Daw.Core;
using DirectUI;
using Daw.Song;

namespace Daw.Arrangement;

public class TrackListView
{
    public enum TrackAction { None, Rename, Delete, MoveUp, MoveDown }
    private (TrackAction, int) _requestedAction = (TrackAction.None, -1);

    private int _contextMenuTrackIndex = -1;

    public void Draw(Song song, ref int activeTrackIndex)
    {
        UI.Text("track_list_header", "Tracks");
        UI.Separator(100);

        for (int i = 0; i < song.Tracks.Count; i++)
        {
            var track = song.Tracks[i];
            bool isActive = (i == activeTrackIndex);
            string trackId = $"track_{i}";

            var theme = new ButtonStylePack();
            theme.Normal.FillColor = isActive ? DawTheme.Accent : DawTheme.ControlFill;
            theme.Hover.FillColor = isActive ? DawTheme.AccentBright : DawTheme.ControlFillHover;
            theme.Pressed.FillColor = DawTheme.AccentBright;

            if (UI.Button(trackId, track.Name, new Vector2(220, 30), theme, isActive: isActive, clickBehavior: DirectUI.Button.ClickBehavior.Left))
            {
                activeTrackIndex = i;
            }

            if (UI.BeginContextMenu(trackId))
            {
                _contextMenuTrackIndex = i;
                Console.WriteLine($"[DEBUG] Opening context menu for track index: {i}");
            }
        }

        if (_contextMenuTrackIndex != -1)
        {
            int choice = UI.ContextMenu($"track_context_{_contextMenuTrackIndex}", new[] { "Rename", "Delete", "Move Up", "Move Down" });

            if (choice != -1)
            {
                Console.WriteLine($"[DEBUG] ContextMenu returned choice: {choice} for track index: {_contextMenuTrackIndex}");
                switch (choice)
                {
                    case 0: _requestedAction = (TrackAction.Rename, _contextMenuTrackIndex); break;
                    case 1: _requestedAction = (TrackAction.Delete, _contextMenuTrackIndex); break;
                    case 2: _requestedAction = (TrackAction.MoveUp, _contextMenuTrackIndex); break;
                    case 3: _requestedAction = (TrackAction.MoveDown, _contextMenuTrackIndex); break;
                }
                Console.WriteLine($"[DEBUG] RequestedAction set to: {_requestedAction.Item1}");

                _contextMenuTrackIndex = -1;
            }
            else if (!UI.State.IsPopupOpen)
            {
                _contextMenuTrackIndex = -1;
            }
        }

        if (UI.Button("add_track_button", "+ Add Track", new Vector2(220, 25), DawTheme.ToolbarButton))
        {
            song.Tracks.Add(new MidiTrack($"Track {song.Tracks.Count + 1}"));
            activeTrackIndex = song.Tracks.Count - 1;
        }
    }

    public (TrackAction action, int trackIndex) GetAction()
    {
        var actionToReturn = _requestedAction;
        if (actionToReturn.Item1 != TrackAction.None)
        {
            Console.WriteLine($"[DEBUG] DawAppLogic is consuming action: {actionToReturn.Item1} for index {actionToReturn.Item2}");
            _requestedAction = (TrackAction.None, -1);
        }
        return actionToReturn;
    }
}

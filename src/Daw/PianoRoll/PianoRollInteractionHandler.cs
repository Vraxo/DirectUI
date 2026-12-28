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

internal sealed class PianoRollInteractionHandler
{
    private readonly PianoRollState _state;
    private readonly PianoRollCoordinates _coordinates;
    private Dictionary<NoteEvent, (int StartTime, int Pitch)> _dragStartStates = new();

    internal PianoRollInteractionHandler(PianoRollState state, PianoRollCoordinates coordinates)
    {
        _state = state;
        _coordinates = coordinates;
    }

    internal void HandleInput(InputState input, Rect gridArea, Song? song, MidiTrack? activeTrack, PianoRollTool currentTool)
    {
        if (song is null || activeTrack is null) return;

        bool isHoveringGrid = gridArea.Contains(input.MousePosition);

        if (input.WasMiddleMousePressedThisFrame && isHoveringGrid) _state.IsPanning = true;
        if (!input.IsMiddleMouseDown) _state.IsPanning = false;
        if (_state.IsPanning) _state.PanOffset += input.MousePosition - input.PreviousMousePosition;

        if (isHoveringGrid && input.ScrollDelta != 0)
        {
            _state.Zoom += input.ScrollDelta * 0.1f * _state.Zoom;
            _state.Zoom = Math.Clamp(_state.Zoom, 0.1f, 10f);
        }

        if (input.WasLeftMousePressedThisFrame && isHoveringGrid)
        {
            HandleLeftClick(input, gridArea, song, activeTrack, currentTool);
        }

        if (_state.IsBoxSelecting)
        {
            float x = Math.Min(_state.BoxSelectionStart.X, input.MousePosition.X);
            float y = Math.Min(_state.BoxSelectionStart.Y, input.MousePosition.Y);
            float width = Math.Abs(_state.BoxSelectionStart.X - input.MousePosition.X);
            float height = Math.Abs(_state.BoxSelectionStart.Y - input.MousePosition.Y);
            _state.SelectionBox = new Rect(x, y, width, height);
        }

        if (!input.IsLeftMouseDown)
        {
            if (_state.IsBoxSelecting)
            {
                FinalizeBoxSelection(gridArea, activeTrack);
            }
            _state.IsBoxSelecting = false;
            _state.NoteBeingDragged = null;
            _state.IsResizingRight = false;
            _dragStartStates.Clear();
        }

        if (currentTool == PianoRollTool.Select)
        {
            HandleDragAndResize(input, gridArea, song, activeTrack);
        }
    }

    internal void FinalizeBoxSelection(Rect gridArea, MidiTrack? activeTrack)
    {
        _state.SelectedNotes.Clear();
        if (activeTrack is null) return;

        float pixelsPerMs = _coordinates.GetPixelsPerMs();
        if (pixelsPerMs <= 0) return;

        foreach (var note in activeTrack.Events)
        {
            var notePos = _coordinates.GridToScreen(note.StartTimeMs, note.Pitch, gridArea);
            var noteWidth = note.DurationMs * pixelsPerMs;
            var noteRect = new Rect(notePos.X, notePos.Y, noteWidth, DawMetrics.NoteHeight);

            bool intersects = _state.SelectionBox.Left < noteRect.Right &&
                              _state.SelectionBox.Right > noteRect.Left &&
                              _state.SelectionBox.Top < noteRect.Bottom &&
                              _state.SelectionBox.Bottom > noteRect.Top;

            if (intersects)
            {
                _state.SelectedNotes.Add(note);
            }
        }
    }

    internal void HandleLeftClick(InputState input, Rect gridArea, Song? song, MidiTrack? activeTrack, PianoRollTool currentTool)
    {
        var (hitNote, isEdge) = HitTestNotes(input.MousePosition, gridArea, song, activeTrack);
        bool isShiftHeld = input.HeldKeys.Contains(Keys.Shift);

        switch (currentTool)
        {
            case PianoRollTool.Select:
                if (hitNote is not null)
                {
                    if (isShiftHeld)
                    {
                        if (_state.SelectedNotes.Contains(hitNote)) _state.SelectedNotes.Remove(hitNote);
                        else _state.SelectedNotes.Add(hitNote);
                    }
                    else
                    {
                        if (!_state.SelectedNotes.Contains(hitNote))
                        {
                            _state.SelectedNotes.Clear();
                            _state.SelectedNotes.Add(hitNote);
                        }
                    }

                    if (isEdge && _state.SelectedNotes.Count == 1)
                    {
                        _state.IsResizingRight = true;
                    }
                    else
                    {
                        _state.NoteBeingDragged = hitNote;
                        var noteScreenPos = _coordinates.GridToScreen(hitNote.StartTimeMs, hitNote.Pitch, gridArea);
                        _state.DragStartOffset = input.MousePosition - noteScreenPos;
                        _dragStartStates = _state.SelectedNotes.ToDictionary(n => n, n => (n.StartTimeMs, n.Pitch));
                    }
                }
                else
                {
                    if (!isShiftHeld) _state.SelectedNotes.Clear();
                    _state.IsBoxSelecting = true;
                    _state.BoxSelectionStart = input.MousePosition;
                    _state.SelectionBox = new Rect(input.MousePosition.X, input.MousePosition.Y, 0, 0);
                }
                break;

            case PianoRollTool.Pencil:
                if (hitNote is not null)
                {
                    activeTrack?.Events.Remove(hitNote);
                    if (_state.SelectedNotes.Contains(hitNote)) _state.SelectedNotes.Remove(hitNote);
                }
                else
                {
                    AddNewNote(input.MousePosition, gridArea, song, activeTrack);
                }
                break;
        }
    }

    internal void HandleDragAndResize(InputState input, Rect gridArea, Song? song, MidiTrack? activeTrack)
    {
        if (song is null) return;

        float msPerBeat = (float)(60000.0 / song.Tempo);
        float quantization = msPerBeat / 4;

        if (_state.NoteBeingDragged is not null)
        {
            var targetNoteScreenPos = input.MousePosition - _state.DragStartOffset;
            var (targetTime, targetPitch) = _coordinates.ScreenToGrid(targetNoteScreenPos, gridArea);

            var dragNoteStart = _dragStartStates[_state.NoteBeingDragged];
            int timeDelta = (int)targetTime - dragNoteStart.StartTime;
            int pitchDelta = targetPitch - dragNoteStart.Pitch;

            foreach (var note in _state.SelectedNotes)
            {
                var originalState = _dragStartStates[note];
                float newTime = originalState.StartTime + timeDelta;
                note.StartTimeMs = (int)(Math.Round(newTime / quantization) * quantization);
                note.Pitch = originalState.Pitch + pitchDelta;
            }
        }

        var singleSelected = _state.GetSingleSelectedNote();
        if (_state.IsResizingRight && singleSelected is not null)
        {
            var gridPos = _coordinates.ScreenToGrid(input.MousePosition, gridArea);
            float endEdgeTime = (int)(Math.Round(gridPos.timeMs / quantization) * quantization);
            int newDuration = (int)endEdgeTime - singleSelected.StartTimeMs;
            singleSelected.DurationMs = Math.Max((int)quantization, newDuration);
        }

        if (_state.SelectedNotes.Count > 0 && input.PressedKeys.Contains(Keys.Delete))
        {
            foreach (var note in _state.SelectedNotes) activeTrack?.Events.Remove(note);
            _state.SelectedNotes.Clear();
        }
    }

    internal void AddNewNote(Vector2 screenPos, Rect gridArea, Song? song, MidiTrack? activeTrack)
    {
        if (song is null || activeTrack is null) return;
        var (time, pitch) = _coordinates.ScreenToGrid(screenPos, gridArea);

        float msPerBeat = (float)(60000.0 / song.Tempo);
        float msPer16th = msPerBeat / 4;
        time = (int)(Math.Round(time / msPer16th) * msPer16th);

        var newNote = new NoteEvent((int)time, (int)msPer16th * 2, pitch, 100);
        activeTrack.Events.Add(newNote);
        _state.SelectedNotes.Clear();
        _state.SelectedNotes.Add(newNote);
    }

    internal (NoteEvent? note, bool isEdge) HitTestNotes(Vector2 screenPos, Rect gridArea, Song? song, MidiTrack? activeTrack)
    {
        if (song is null || activeTrack is null) return (null, false);
        const float edgeWidth = 8f;

        float pixelsPerMs = _coordinates.GetPixelsPerMs();
        if (pixelsPerMs <= 0) return (null, false);

        foreach (var note in activeTrack.Events.AsEnumerable().Reverse())
        {
            var noteScreenPos = _coordinates.GridToScreen(note.StartTimeMs, note.Pitch, gridArea);
            float width = note.DurationMs * pixelsPerMs;
            var noteRect = new Rect(noteScreenPos.X, noteScreenPos.Y, width, DawMetrics.NoteHeight);

            if (noteRect.Contains(screenPos))
            {
                bool isEdge = screenPos.X > noteRect.Right - edgeWidth;
                return (note, isEdge);
            }
        }
        return (null, false);
    }
}

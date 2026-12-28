using System.Linq;
using System.Numerics;
using Daw.Core;
using DirectUI;
using DirectUI.Input;
using Vortice.Mathematics;
using Daw.Song;

namespace Daw.PianoRoll;

public class VelocityPaneView
{
    private float GetPixelsPerMs(Song song, float zoom)
    {
        if (song.Tempo <= 0) return 0;
        float msPerBeat = (float)(60000.0 / song.Tempo);
        return (DawMetrics.PixelsPerBeat / msPerBeat) * zoom;
    }

    public void Draw(Rect viewArea, UIContext context, PianoRollState state, MidiTrack? track, Song? song, Vector2 panOffset, float zoom)
    {
        HandleVelocityInput(context.InputState, viewArea, state, track, song);
        DrawVelocityBars(context, viewArea, state, track, song, panOffset, zoom);
    }

    private void HandleVelocityInput(InputState input, Rect velocityArea, PianoRollState state, MidiTrack? track, Song? song)
    {
        if (track is null || song is null) return;

        bool isHoveringVelocity = velocityArea.Contains(input.MousePosition);

        if (isHoveringVelocity && input.WasLeftMousePressedThisFrame)
        {
            var hitNote = HitTestVelocityBars(input.MousePosition, velocityArea, track, song, state.PanOffset, state.Zoom);
            if (hitNote is not null)
            {
                state.VelocityBarBeingDragged = hitNote;
                state.SelectedNotes.Clear();
                state.SelectedNotes.Add(hitNote);
            }
        }

        if (!input.IsLeftMouseDown)
        {
            state.VelocityBarBeingDragged = null;
        }

        if (state.VelocityBarBeingDragged is not null)
        {
            float mouseY = input.MousePosition.Y;
            float areaY = velocityArea.Y;
            float areaHeight = velocityArea.Height;

            float ratio = 1.0f - (mouseY - areaY) / areaHeight;
            int newVelocity = (int)(Math.Clamp(ratio, 0f, 1f) * 127);

            state.VelocityBarBeingDragged.Velocity = newVelocity;
        }
    }

    private void DrawVelocityBars(UIContext context, Rect velocityArea, PianoRollState state, MidiTrack? track, Song? song, Vector2 panOffset, float zoom)
    {
        if (track is null || song is null) return;

        float pixelsPerMs = GetPixelsPerMs(song, zoom);
        if (pixelsPerMs <= 0) return;

        const float chordOffset = 4f;

        var notesByTime = track.Events.GroupBy(n => n.StartTimeMs).OrderBy(g => g.Key);

        foreach (var chord in notesByTime)
        {
            int noteIndexInChord = 0;
            foreach (var note in chord)
            {
                float baseNoteStartPx = (note.StartTimeMs * pixelsPerMs) - panOffset.X;
                float noteStartPx = baseNoteStartPx + (noteIndexInChord * chordOffset);
                float noteEndPx = noteStartPx + 2f;

                if (noteEndPx < 0 || noteStartPx > velocityArea.Width)
                {
                    noteIndexInChord++;
                    continue;
                }

                float barHeight = (note.Velocity / 127f) * velocityArea.Height;
                var barRect = new Rect(
                    velocityArea.X + noteStartPx,
                    velocityArea.Y + (velocityArea.Height - barHeight),
                    2f,
                    barHeight
                );

                var color = state.SelectedNotes.Contains(note) ? DawTheme.Selection : DawTheme.AccentBright;

                context.Renderer.DrawBox(barRect, new BoxStyle { FillColor = color, Roundness = 0 });

                var headRect = new Rect(velocityArea.X + noteStartPx - 2, barRect.Y - 2, 6, 6);
                context.Renderer.DrawBox(headRect, new BoxStyle { FillColor = color, Roundness = 0.5f });

                noteIndexInChord++;
            }
        }
    }

    private NoteEvent? HitTestVelocityBars(Vector2 screenPos, Rect velocityArea, MidiTrack track, Song song, Vector2 panOffset, float zoom)
    {
        float pixelsPerMs = GetPixelsPerMs(song, zoom);
        if (pixelsPerMs <= 0) return null;

        const float chordOffset = 4f;

        var notesByTime = track.Events.GroupBy(n => n.StartTimeMs).OrderBy(g => g.Key);

        foreach (var chord in notesByTime.Reverse())
        {
            int noteIndexInChord = 0;
            foreach (var note in chord)
            {
                float baseNoteStartPx = (note.StartTimeMs * pixelsPerMs) - panOffset.X;
                float noteStartPx = velocityArea.X + baseNoteStartPx + (noteIndexInChord * chordOffset);

                var hitRect = new Rect(noteStartPx - 4, velocityArea.Y, 8, velocityArea.Height);

                if (hitRect.Contains(screenPos))
                {
                    return note;
                }
                noteIndexInChord++;
            }
        }
        return null;
    }
}
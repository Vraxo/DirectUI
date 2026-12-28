using System.Collections.Generic;
using System.Numerics;
using Daw.Core;
using Vortice.Mathematics;
using Daw.Song;

namespace Daw.PianoRoll;

public class PianoRollState
{
    public List<NoteEvent> SelectedNotes { get; } = new();
    public NoteEvent? NoteBeingDragged { get; set; }
    public NoteEvent? VelocityBarBeingDragged { get; set; }
    public Vector2 DragStartOffset { get; set; }
    public bool IsResizingRight { get; set; }
    public bool IsPanning { get; set; }

    public bool IsBoxSelecting { get; set; } = false;
    public Vector2 BoxSelectionStart { get; set; }
    public Rect SelectionBox { get; set; }


    public Vector2 PanOffset { get; set; } = Vector2.Zero;
    public float Zoom { get; set; } = 1.0f;

    public NoteEvent? GetSingleSelectedNote() => SelectedNotes.Count == 1 ? SelectedNotes[0] : null;
}
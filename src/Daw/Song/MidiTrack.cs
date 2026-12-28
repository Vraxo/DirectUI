using System.Collections.Generic;
using Daw.Audio;

namespace Daw.Song;

public class MidiTrack
{
    public string Name { get; set; } = "New Track";
    public List<NoteEvent> Events { get; set; } = new();
    public OscillatorType OscillatorType { get; set; } = OscillatorType.Sine;


    public MidiTrack() { }

    public MidiTrack(string name)
    {
        Name = name;
    }
}

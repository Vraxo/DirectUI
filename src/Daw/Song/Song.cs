using System.Collections.Generic;

namespace Daw.Song;

public class Song
{
    public double Tempo { get; set; } = 120.0;

    public List<MidiTrack> Tracks { get; set; } = new();

    public bool IsLoopingEnabled { get; set; } = false;

    public long LoopStartMs { get; set; } = 0;

    public long LoopEndMs { get; set; } = 4000;
}

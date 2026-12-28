using System;
using System.Collections.Concurrent;
using System.Linq;
using Daw.Core;
using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using Melanchall.DryWetMidi.Multimedia;
using Daw.Song;

namespace Daw.Audio;

public class MidiEngine : IDisposable
{
    private readonly AudioEngine _audioEngine;
    private Playback? _playback;
    private Song? _currentSong;

    public bool IsPlaying => _playback?.IsRunning ?? false;
    public long CurrentTimeMs
    {
        get
        {
            if (_playback is null || !_playback.IsRunning) return 0;

            if (_currentSong is { IsLoopingEnabled: true } && _currentSong.LoopEndMs > _currentSong.LoopStartMs)
            {
                long loopRelativeTime = (long)_playback.GetCurrentTime<MetricTimeSpan>().TotalMilliseconds;
                return _currentSong.LoopStartMs + loopRelativeTime;
            }

            return (long)_playback.GetCurrentTime<MetricTimeSpan>().TotalMilliseconds;
        }
    }

    public MidiEngine(AudioEngine audioEngine)
    {
        _audioEngine = audioEngine ?? throw new ArgumentNullException(nameof(audioEngine));
    }

    public void Update()
    {
        _audioEngine.Update();
    }

    public MidiFile ConvertToMidiFile(Song song)
    {
        var midiFile = new MidiFile();
        var timeDivision = new TicksPerQuarterNoteTimeDivision(480);
        midiFile.TimeDivision = timeDivision;

        var tempoMap = TempoMap.Create(timeDivision, Tempo.FromBeatsPerMinute(song.Tempo));

        var conductorTrack = new TrackChunk();
        conductorTrack.Events.Add(new SetTempoEvent(Tempo.FromBeatsPerMinute(song.Tempo).MicrosecondsPerQuarterNote));
        midiFile.Chunks.Add(conductorTrack);

        for (int i = 0; i < song.Tracks.Count; i++)
        {
            if (i >= 16)
            {
                Console.WriteLine($"Warning: Skipping track {i+1} ('{song.Tracks[i].Name}') as it exceeds the 16-channel MIDI limit.");
                continue;
            }
        
            var songTrack = song.Tracks[i];
            var trackChunk = new TrackChunk();

            var notes = songTrack.Events.Select(noteEvent =>
            {
                var startTimeSpan = new MetricTimeSpan(0, 0, 0, noteEvent.StartTimeMs);
                var durationTimeSpan = new MetricTimeSpan(0, 0, 0, noteEvent.DurationMs);

                long timeInTicks = TimeConverter.ConvertTo<MidiTimeSpan>(startTimeSpan, tempoMap).TimeSpan;
                long durationInTicks = LengthConverter.ConvertTo<MidiTimeSpan>(durationTimeSpan, timeInTicks, tempoMap).TimeSpan;

                return new Note((SevenBitNumber)noteEvent.Pitch, durationInTicks, timeInTicks)
                {
                    Velocity = (SevenBitNumber)noteEvent.Velocity,
                    Channel = (FourBitNumber)i
                };
            });

            trackChunk.AddObjects(notes);
            midiFile.Chunks.Add(trackChunk);
        }

        return midiFile;
    }

    public void ExportToMidiFile(Song song, string filePath)
    {
        var midiFile = ConvertToMidiFile(song);
        midiFile.Write(filePath, overwriteFile: true);
        Console.WriteLine($"Song successfully exported to '{filePath}'.");
    }

    public void Play(Song song)
    {
        Stop();

        var midiFile = ConvertToMidiFile(song);
        _currentSong = song;

        Playback playback;

        if (song.IsLoopingEnabled && song.LoopEndMs > song.LoopStartMs)
        {
            var tempoMap = midiFile.GetTempoMap();
            var loopStart = new MetricTimeSpan(0, 0, 0, (int)song.LoopStartMs);
            var loopEnd = new MetricTimeSpan(0, 0, 0, (int)song.LoopEndMs);
            long loopStartTimeTicks = TimeConverter.ConvertFrom(loopStart, tempoMap);
            long loopEndTimeTicks = TimeConverter.ConvertFrom(loopEnd, tempoMap);

            var loopedTrackChunk = new TrackChunk();
            loopedTrackChunk.Events.Add(new SetTempoEvent(Tempo.FromBeatsPerMinute(song.Tempo).MicrosecondsPerQuarterNote));

            var notes = midiFile.GetNotes();
            var notesInLoop = notes.Where(n => n.Time < loopEndTimeTicks && n.EndTime > loopStartTimeTicks);

            foreach (var note in notesInLoop)
            {
                long newStartTicks = Math.Max(note.Time, loopStartTimeTicks);
                long newEndTicks = Math.Min(note.EndTime, loopEndTimeTicks);
                newStartTicks -= loopStartTimeTicks;
                newEndTicks -= loopStartTimeTicks;

                if (newEndTicks > newStartTicks)
                {
                    var newNote = new Note(note.NoteNumber, newEndTicks - newStartTicks, newStartTicks)
                    {
                        Velocity = note.Velocity,
                        OffVelocity = note.OffVelocity,
                        Channel = note.Channel
                    };
                    loopedTrackChunk.AddObjects(new[] { newNote });
                }
            }

            var loopedMidiFile = new MidiFile(loopedTrackChunk);
            loopedMidiFile.TimeDivision = midiFile.TimeDivision;
            playback = loopedMidiFile.GetTimedEvents().Select(e => e.Event).GetPlayback(loopedMidiFile.GetTempoMap());
            playback.Loop = true;
        }
        else
        {
            var allEvents = midiFile.Chunks.OfType<TrackChunk>().SelectMany(c => c.Events);
            playback = allEvents.GetPlayback(midiFile.GetTempoMap());
        }

        _playback = playback;
        _playback.NotesPlaybackStarted += OnNotesPlaybackStarted;
        _playback.NotesPlaybackFinished += OnNotesPlaybackFinished;
        _playback.Start();
    }

    public void Stop()
    {
        if (_playback is not null)
        {
            _playback.Stop();
            _playback.NotesPlaybackStarted -= OnNotesPlaybackStarted;
            _playback.NotesPlaybackFinished -= OnNotesPlaybackFinished;
            _playback.Dispose();
            _playback = null;
        }
        _audioEngine.StopAllVoices();
        _currentSong = null;
    }

    private void OnNotesPlaybackStarted(object? sender, NotesEventArgs e)
    {
        if (_currentSong is null) return;

        foreach (var note in e.Notes)
        {
            if (note.Channel < _currentSong.Tracks.Count)
            {
                var track = _currentSong.Tracks[note.Channel];
                _audioEngine.NoteOn(note.NoteNumber, note.Velocity, track.OscillatorType);
            }
            else
            {
                _audioEngine.NoteOn(note.NoteNumber, note.Velocity, OscillatorType.Sine);
            }
        }
    }

    private void OnNotesPlaybackFinished(object? sender, NotesEventArgs e)
    {
        foreach (var note in e.Notes)
        {
            _audioEngine.NoteOff(note.NoteNumber);
        }
    }

    public void Dispose()
    {
        Stop();
    }
}

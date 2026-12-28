using System;
using System.Collections.Generic;
using System.Linq;
using ManagedBass;
using Sonorize.Library;

namespace Sonorize.Playback;

public enum PlaybackEndAction { NextInQueue, RepeatSong, DoNothing }
public enum PlaybackMode { Sequential, Shuffle }

public class PlaybackManager : IDisposable
{
    private readonly AudioPlayer _audioPlayer;
    private readonly Random _random = new();
    private IReadOnlyList<MusicFile> _tracklist = new List<MusicFile>();

    public int CurrentTrackIndex { get; private set; } = -1;
    public MusicFile? CurrentTrack => (CurrentTrackIndex >= 0 && CurrentTrackIndex < _tracklist.Count) ? _tracklist[CurrentTrackIndex] : null;

    public PlaybackState State => _audioPlayer.CurrentState;
    public bool IsPlaying => State == PlaybackState.Playing;
    public double CurrentPosition => _audioPlayer.GetPosition();
    public double TotalDuration => _audioPlayer.GetLength();
    public bool HasTracks => _tracklist.Any();

    public float Volume
    {
        get => _audioPlayer.Volume;
        set => _audioPlayer.Volume = value;
    }

    public PlaybackEndAction EndAction { get; set; } = PlaybackEndAction.NextInQueue;
    public PlaybackMode Mode { get; set; } = PlaybackMode.Sequential;

    public PlaybackManager(AudioPlayer audioPlayer)
    {
        _audioPlayer = audioPlayer;
    }

    public void SetTracklist(IReadOnlyList<MusicFile> tracks)
    {
        _tracklist = tracks;
        if (CurrentTrackIndex >= _tracklist.Count)
        {
            Stop();
        }
    }

    public void Play(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= _tracklist.Count)
        {
            Stop();
            return;
        }

        CurrentTrackIndex = trackIndex;
        var track = _tracklist[CurrentTrackIndex];
        _audioPlayer.Play(track.FilePath);
    }

    public void TogglePlayPause()
    {
        if (CurrentTrackIndex == -1 && _tracklist.Any())
        {
            Play(0);
        }
        else
        {
            switch (State)
            {
                case PlaybackState.Playing:
                    _audioPlayer.Pause();
                    break;
                case PlaybackState.Paused:
                    _audioPlayer.Resume();
                    break;
                case PlaybackState.Stopped:
                    if (CurrentTrack is not null) Play(CurrentTrackIndex);
                    break;
            }
        }
    }

    public void Stop()
    {
        _audioPlayer.Stop();
        CurrentTrackIndex = -1;
    }

    public void Next()
    {
        if (!_tracklist.Any()) return;

        int nextIndex = GetNextTrackIndex();
        Play(nextIndex);
    }

    public void Previous()
    {
        if (!_tracklist.Any()) return;

        int prevIndex = CurrentTrackIndex - 1;
        if (prevIndex < 0)
        {
            prevIndex = _tracklist.Count - 1;
        }
        Play(prevIndex);
    }

    public void Seek(double position)
    {
        _audioPlayer.Seek(position);
    }

    public void Update()
    {
        if (State == PlaybackState.Stopped && CurrentTrackIndex != -1)
        {
            HandleSongFinished();
        }
    }

    private void HandleSongFinished()
    {
        switch (EndAction)
        {
            case PlaybackEndAction.DoNothing:
                Stop();
                break;

            case PlaybackEndAction.RepeatSong:
                Play(CurrentTrackIndex);
                break;

            case PlaybackEndAction.NextInQueue:
                Next();
                break;
        }
    }

    private int GetNextTrackIndex()
    {
        if (_tracklist.Count <= 1) return 0;

        if (Mode == PlaybackMode.Shuffle)
        {
            int next;
            do
            {
                next = _random.Next(_tracklist.Count);
            } while (next == CurrentTrackIndex);
            return next;
        }
        else
        {
            int nextIndex = CurrentTrackIndex + 1;
            if (nextIndex >= _tracklist.Count)
            {
                nextIndex = 0;
            }
            return nextIndex;
        }
    }

    public void Dispose()
    {
        _audioPlayer.Dispose();
        GC.SuppressFinalize(this);
    }
}
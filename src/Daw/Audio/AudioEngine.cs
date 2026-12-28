using System;
using System.Collections.Generic;
using System.Linq;
using CSCore;
using CSCore.CoreAudioAPI;
using CSCore.SoundOut;
using Daw.Core;

namespace Daw.Audio;

public class AudioEngine : IDisposable
{
    private readonly ISoundOut _soundOut;
    private readonly MixingSampleSource _mixer;
    private readonly List<SynthesizerVoice> _voices = new();
    private const int MaxVoices = 32;

    public AudioEngine()
    {
        _soundOut = new WasapiOut(true, AudioClientShareMode.Exclusive, 20);

        _mixer = new MixingSampleSource(1, 44100);

        for (int i = 0; i < MaxVoices; i++)
        {
            _voices.Add(new SynthesizerVoice(44100));
        }

        _soundOut.Initialize(_mixer.ToWaveSource());
        _soundOut.Play();
    }

    public void NoteOn(int pitch, int velocity, OscillatorType oscType)
    {
        var voice = _voices.FirstOrDefault(v => !v.IsActive);
        if (voice is not null)
        {
            _mixer.AddSource(voice);
            voice.OscillatorType = oscType;
            voice.NoteOn(pitch, velocity);
        }
        else
        {
            Console.WriteLine("Warning: No free voices available (polyphony limit reached).");
        }
    }

    public void NoteOff(int pitch)
    {
        var freq = (float)SynthesizerVoice.MidiToFrequency(pitch);
        foreach (var voice in _voices.Where(v => v.IsActive && Math.Abs(v.Frequency - freq) < 0.1))
        {
            voice.NoteOff();
        }
    }

    public void StopAllVoices()
    {
        foreach (var voice in _voices.Where(v => v.IsActive))
        {
            voice.NoteOff();
        }
    }


    public void Update()
    {
        var inactiveVoices = _mixer.GetSources()
                                   .OfType<SynthesizerVoice>()
                                   .Where(v => !v.IsActive)
                                   .ToList();

        foreach (var voice in inactiveVoices)
        {
            _mixer.RemoveSource(voice);
        }
    }


    public void Dispose()
    {
        _soundOut?.Stop();
        _soundOut?.Dispose();
    }
}

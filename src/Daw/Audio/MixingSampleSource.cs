using System;
using System.Collections.Generic;
using System.Linq;
using CSCore;

namespace Daw.Audio;

public class MixingSampleSource : ISampleSource
{
    private readonly List<ISampleSource> _sampleSources = new();
    private readonly object _lockObject = new();
    private float[]? _sourceBuffer;

    public WaveFormat WaveFormat { get; }
    public long Position { get; set; }
    public long Length => 0;
    public bool CanSeek => false;

    public MixingSampleSource(int channels, int sampleRate)
    {
        WaveFormat = new WaveFormat(sampleRate, 32, channels, AudioEncoding.IeeeFloat);
    }

    public void AddSource(ISampleSource source)
    {
        lock (_lockObject)
        {
            if (!_sampleSources.Contains(source))
            {
                _sampleSources.Add(source);
            }
        }
    }

    public void RemoveSource(ISampleSource source)
    {
        lock (_lockObject)
        {
            _sampleSources.Remove(source);
        }
    }

    public IReadOnlyList<ISampleSource> GetSources()
    {
        lock (_lockObject)
        {
            return _sampleSources.ToList();
        }
    }


    public int Read(float[] buffer, int offset, int count)
    {
        if (_sourceBuffer is null || _sourceBuffer.Length < count)
        {
            _sourceBuffer = new float[count];
        }

        Array.Clear(buffer, offset, count);

        ISampleSource[] sourcesToProcess;
        lock (_lockObject)
        {
            sourcesToProcess = _sampleSources.ToArray();
        }

        foreach (var source in sourcesToProcess)
        {
            int read = source.Read(_sourceBuffer, 0, count);
            for (int i = 0; i < read; i++)
            {
                buffer[offset + i] += _sourceBuffer[i];
            }
        }

        return count;
    }

    public void Dispose()
    {
    }
}
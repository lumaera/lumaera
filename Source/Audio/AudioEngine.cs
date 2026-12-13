using System;

namespace Lumaera.Audio;

public sealed class AudioEngine : IDisposable
{
    private nint _handle;

    public ulong SampleTime
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == 0, this);
            return NativeAudio.GetTime(_handle);
        }
    }
    public uint SampleRate
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == 0, this);
            return NativeAudio.GetSampleRate(_handle);
        }
    }
    public TimeSpan Time => TimeSpan.FromSeconds(SampleTime / (double) SampleRate);

    public AudioEngine()
    {
        int result = NativeAudio.Create(out _handle);
        if (result != 0)
        {
            throw new InvalidOperationException($"Failed to initialize audio engine: {result}");
        }
    }

    public void PlayMusic(string path)
    {
        ObjectDisposedException.ThrowIf(_handle == 0, this);

        int result = NativeAudio.MusicPlay(_handle, path);
        if (result != 0)
        {
            throw new InvalidOperationException($"Failed to play music: {result}");
        }
    }
    public void StopMusic()
    {
        ObjectDisposedException.ThrowIf(_handle == 0, this);
        NativeAudio.MusicStop(_handle);
    }

    public void Dispose()
    {
        if (_handle == 0)
            return;

        NativeAudio.Dispose(_handle);
        _handle = 0;
    }
}
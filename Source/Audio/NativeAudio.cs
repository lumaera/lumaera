using System.Runtime.InteropServices;

namespace Lumaera.Audio;

internal static partial class NativeAudio
{
    private const string LibraryName = "lumaera_audio";

    [LibraryImport(LibraryName, EntryPoint = "la_create")]
    internal static partial int Create(out nint engine);

    [LibraryImport(LibraryName, EntryPoint = "la_dispose")]
    internal static partial void Dispose(nint engine);

    [LibraryImport(LibraryName, EntryPoint = "la_music_play", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int MusicPlay(nint engine, string path);

    [LibraryImport(LibraryName, EntryPoint = "la_music_stop")]
    internal static partial void MusicStop(nint engine);
}
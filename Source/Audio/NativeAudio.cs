using System.Runtime.InteropServices;

namespace Lumaera.Audio;

internal static partial class NativeAudio
{
    [LibraryImport("lumaera_audio", EntryPoint = "la_audio_get_version")]
    internal static partial int GetVersion();
}
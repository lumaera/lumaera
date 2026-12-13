#define MINIAUDIO_IMPLEMENTATION
#include "miniaudio.h"
#include "lumaera_audio.h"

int la_audio_get_version(void)
{
	return MA_VERSION_MAJOR * 10000 + MA_VERSION_MINOR * 100 + MA_VERSION_REVISION;
}
#define STB_VORBIS_HEADER_ONLY
#include "stb_vorbis.c"

#define MINIAUDIO_IMPLEMENTATION
#include "miniaudio.h"

#undef STB_VORBIS_HEADER_ONLY
#include "stb_vorbis.c"

#include "lumaera_audio.h"
#include <stdlib.h>

struct la_engine
{
    ma_engine engine;
    ma_sound* music;
};

static void la_music_destroy(ma_sound* music)
{
    if (music != NULL)
    {
        ma_sound_stop(music);
        ma_sound_uninit(music);
        free(music);
    }
}

int la_create(la_engine** out_engine)
{
    if (out_engine == NULL)
    {
        return MA_INVALID_ARGS;
    }

    *out_engine = NULL;

    la_engine* engine = (la_engine*)calloc(1, sizeof(*engine));
    if (engine == NULL)
    {
        return MA_OUT_OF_MEMORY;
    }

    ma_result result = ma_engine_init(NULL, &engine->engine);
    if (result != MA_SUCCESS)
    {
        free(engine);
        return result;
    }

    *out_engine = engine;
    return MA_SUCCESS;
}

void la_dispose(la_engine* engine)
{
    if (engine == NULL)
    {
        return;
    }

    la_music_destroy(engine->music);
    ma_engine_uninit(&engine->engine);
    free(engine);
}

ma_uint64 la_get_time(la_engine* engine)
{
    if (engine == NULL)
    {
        return 0;
    }

    return ma_engine_get_time(&engine->engine);
}

ma_uint32 la_get_sample_rate(la_engine* engine)
{
    if (engine == NULL)
    {
        return 0;
    }
    return ma_engine_get_sample_rate(&engine->engine);
}

int la_music_play(la_engine* engine, const char* path)
{
    if (engine == NULL || path == NULL || path[0] == '\0')
    {
        return MA_INVALID_ARGS;
    }

    ma_sound* music = (ma_sound*)malloc(sizeof(*music));
    if (music == NULL)
    {
        return MA_OUT_OF_MEMORY;
    }

    ma_result result = ma_sound_init_from_file(
        &engine->engine,
        path,
        MA_SOUND_FLAG_STREAM,
        NULL,
        NULL,
        music);
    if (result != MA_SUCCESS)
    {
        free(music);
        return result;
    }

    result = ma_sound_start(music);
    if (result != MA_SUCCESS)
    {
        ma_sound_uninit(music);
        free(music);
        return result;
    }

    la_music_destroy(engine->music);
    engine->music = music;
    return MA_SUCCESS;
}

void la_music_stop(la_engine* engine)
{
    if (engine == NULL)
    {
        return;
    }

    la_music_destroy(engine->music);
    engine->music = NULL;
}

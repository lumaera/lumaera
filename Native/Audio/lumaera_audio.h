#ifdef _WIN32
    #define LA_API __declspec(dllexport)
#else
    #define LA_API __attribute__((visibility("default")))
#endif

typedef struct la_engine la_engine;

LA_API int la_create(la_engine** out_engine);
LA_API void la_dispose(la_engine* engine);
LA_API ma_uint64 la_get_time(la_engine* engine);
LA_API ma_uint32 la_get_sample_rate(la_engine* engine);

LA_API int la_music_play(la_engine* engine, const char* path);
LA_API void la_music_stop(la_engine* engine);
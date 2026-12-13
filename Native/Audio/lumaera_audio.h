#ifdef _WIN32
    #define LA_API __declspec(dllexport)
#else
    #define LA_API __attribute__((visibility("default")))
#endif

LA_API int la_audio_get_version(void);
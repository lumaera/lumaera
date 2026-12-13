cmake_minimum_required(VERSION 3.20)

project(lumaera_audio LANGUAGES C)

add_library(lumaera_audio SHARED
    lumaera_audio.c
)

target_include_directories(lumaera_audio PRIVATE
    ${CMAKE_CURRENT_SOURCE_DIR}
)

set_target_properties(lumaera_audio PROPERTIES
    C_STANDARD 11
    C_STANDARD_REQUIRED ON
    C_VISIBILITY_PRESET hidden
)
# Native SDL2 Audio DLLs

Place the native Windows DLLs matching your build's `PlatformTarget` here:

- `x64\` (default build target): 64-bit DLLs from official `SDL2-*-win32-x64.zip` and `SDL2_mixer-*-win32-x64.zip`.
- `x86\`: 32-bit DLLs from official `SDL2-*-win32-x86.zip` and `SDL2_mixer-*-win32-x86.zip`.

Required files:
- `SDL2.dll`
- `SDL2_mixer.dll`

If using an older SDL2_mixer 2.0.x build (instead of 2.6+/2.8+ which includes built-in OGG Vorbis support), also include:
- `libogg-0.dll`
- `libvorbis-0.dll`
- `libvorbisfile-3.dll`

All `*.dll` files in `native\<PlatformTarget>\` are copied to the output directory with `PreserveNewest`.
If the DLLs are absent, `Syobon.WinForms` still starts cleanly with audio disabled and displays a notice in the window title.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Syobon.Audio.Sdl2;

/// <summary>
/// Minimal P/Invoke declarations strictly for SDL2 audio and SDL2_mixer.
/// Uses underlying exported functions (SDL_RWFromFile + Mix_LoadWAV_RW, Mix_PlayChannelTimed)
/// because Mix_LoadWAV and Mix_PlayChannel are C macros, not DLL exports.
/// </summary>
internal static class NativeMethods
{
    private const string Sdl2Dll = "SDL2.dll";
    private const string Sdl2MixerDll = "SDL2_mixer.dll";

    public const uint SDL_INIT_AUDIO = 0x00000010u;
    public const ushort AUDIO_S16LSB = 0x8010;
    public const int MIX_INIT_OGG = 0x00000010;
    public const int MIX_MAX_VOLUME = 128;

    private static readonly byte[] ReadBinaryMode = ToUtf8NullTerminated("rb");

    [DllImport(Sdl2Dll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int SDL_Init(uint flags);

    [DllImport(Sdl2Dll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void SDL_QuitSubSystem(uint flags);

    [DllImport(Sdl2Dll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr SDL_GetError();

    [DllImport(Sdl2Dll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr SDL_RWFromFile(byte[] file, byte[] mode);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_Init(int flags);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_Quit();

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_OpenAudio(int frequency, ushort format, int channels, int chunksize);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_CloseAudio();

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_AllocateChannels(int numchans);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr Mix_LoadMUS(byte[] file);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_FreeMusic(IntPtr music);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr Mix_LoadWAV_RW(IntPtr src, int freesrc);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_FreeChunk(IntPtr chunk);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_PlayMusic(IntPtr music, int loops);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_HaltMusic();

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_VolumeMusic(int volume);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_PlayingMusic();

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_PlayChannelTimed(int channel, IntPtr chunk, int loops, int ticks);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_HaltChannel(int channel);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_Playing(int channel);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr Mix_GetChunk(int channel);

    [DllImport(Sdl2MixerDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr Mix_GetError();

    public static IntPtr LoadWavFile(string path)
    {
        IntPtr rw = SDL_RWFromFile(ToUtf8NullTerminated(path), ReadBinaryMode);
        if (rw == IntPtr.Zero)
        {
            return IntPtr.Zero;
        }

        // freesrc = 1 transfers ownership of the RWops handle to SDL2_mixer (even on failure).
        return Mix_LoadWAV_RW(rw, 1);
    }

    public static IntPtr LoadMusicFile(string path)
    {
        return Mix_LoadMUS(ToUtf8NullTerminated(path));
    }

    public static int PlayChannel(int channel, IntPtr chunk, int loops)
    {
        return Mix_PlayChannelTimed(channel, chunk, loops, -1);
    }

    public static string GetSdlError() => PtrToUtf8String(SDL_GetError());
    public static string GetMixError() => PtrToUtf8String(Mix_GetError());

    public static byte[] ToUtf8NullTerminated(string value)
    {
        int byteCount = Encoding.UTF8.GetByteCount(value);
        byte[] buffer = new byte[byteCount + 1];
        Encoding.UTF8.GetBytes(value, 0, value.Length, buffer, 0);
        buffer[byteCount] = 0;
        return buffer;
    }

    private static string PtrToUtf8String(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
        {
            return string.Empty;
        }

        int len = 0;
        while (Marshal.ReadByte(ptr, len) != 0)
        {
            len++;
        }

        if (len == 0)
        {
            return string.Empty;
        }

        byte[] bytes = new byte[len];
        Marshal.Copy(ptr, bytes, 0, len);
        return Encoding.UTF8.GetString(bytes);
    }
}

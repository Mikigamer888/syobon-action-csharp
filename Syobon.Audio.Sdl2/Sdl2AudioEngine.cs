using System;
using System.Collections.Generic;
using System.IO;
using Syobon.Core;

namespace Syobon.Audio.Sdl2;

/// <summary>
/// SDL2 / SDL2_mixer audio engine strictly scoped to audio (SDL_INIT_AUDIO).
/// Loads external BGM/*.ogg and SE/*.ogg relative to the executable directory,
/// separates BGM (music stream) and SE (allocated mixing channels), and safely
/// halts/frees all native resources in Dispose().
/// </summary>
public sealed class Sdl2AudioEngine : IAudioEngine, IDisposable
{
    private readonly object _sync = new object();
    private readonly IntPtr[] _music = new IntPtr[GameConstants.BgmSlots];
    private readonly IntPtr[] _chunks = new IntPtr[GameConstants.SfxSlots];
    private readonly int[] _lastChannel = new int[GameConstants.SfxSlots];
    private readonly List<string> _warnings = new List<string>();

    private bool _sdlAudioInitialized;
    private bool _mixInitialized;
    private bool _audioOpened;
    private bool _disposed;
    private int _channelCount;

    public bool IsAvailable { get; private set; }
    public string StatusMessage { get; private set; } = "Uninitialized";
    public IReadOnlyList<string> Warnings => _warnings;
    public int LoadedBgmCount { get; private set; }
    public int LoadedSfxCount { get; private set; }

    public Sdl2AudioEngine()
    {
        for (int i = 0; i < _lastChannel.Length; i++)
        {
            _lastChannel[i] = -1;
        }
    }

    ~Sdl2AudioEngine()
    {
        Dispose(disposing: false);
    }

    /// <summary>
    /// Initializes SDL_INIT_AUDIO + SDL2_mixer and loads all audio assets relative to baseDirectory.
    /// Returns false (never throws for missing native DLLs or audio hardware) when audio is unavailable.
    /// </summary>
    public bool InitializeAndLoad(string baseDirectory, bool enableSound = true)
    {
        lock (_sync)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(Sdl2AudioEngine));
            }

            if (!enableSound)
            {
                IsAvailable = false;
                StatusMessage = "Audio disabled (-nosound)";
                return false;
            }

            try
            {
                if (NativeMethods.SDL_Init(NativeMethods.SDL_INIT_AUDIO) < 0)
                {
                    StatusMessage = $"SDL_Init(AUDIO) failed: {NativeMethods.GetSdlError()}";
                    return false;
                }

                _sdlAudioInitialized = true;

                int mixFlags = NativeMethods.Mix_Init(NativeMethods.MIX_INIT_OGG);
                _mixInitialized = true;
                if ((mixFlags & NativeMethods.MIX_INIT_OGG) == 0)
                {
                    _warnings.Add($"Mix_Init(OGG) warning: {NativeMethods.GetMixError()}");
                }

                if (NativeMethods.Mix_OpenAudio(
                        GameConstants.AudioSampleRate,
                        NativeMethods.AUDIO_S16LSB,
                        GameConstants.AudioOutputChannels,
                        GameConstants.AudioChunkSize) != 0)
                {
                    StatusMessage = $"Mix_OpenAudio failed: {NativeMethods.GetMixError()}";
                    ShutdownNativeLocked();
                    return false;
                }

                _audioOpened = true;
                _channelCount = NativeMethods.Mix_AllocateChannels(GameConstants.AudioMixingChannels);
                IsAvailable = true;

                LoadAssetsLocked(baseDirectory);

                StatusMessage = _warnings.Count == 0
                    ? $"SDL2_mixer ready ({LoadedBgmCount} BGM, {LoadedSfxCount} SE, {_channelCount} ch)"
                    : $"SDL2_mixer ready with {_warnings.Count} warning(s)";
                return true;
            }
            catch (DllNotFoundException ex)
            {
                StatusMessage = $"Missing native audio DLL ({ex.Message}). See C#\\native\\README.md.";
                ShutdownNativeLocked();
                return false;
            }
            catch (BadImageFormatException ex)
            {
                StatusMessage = $"Native audio DLL architecture mismatch ({ex.Message}). Expected {(IntPtr.Size == 8 ? "x64" : "x86")}.";
                ShutdownNativeLocked();
                return false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Audio init error: {ex.Message}";
                ShutdownNativeLocked();
                return false;
            }
        }
    }

    private void LoadAssetsLocked(string baseDirectory)
    {
        foreach (var kv in AssetManifest.BgmFiles)
        {
            int idx = (int)kv.Key;
            string fullPath = AssetManifest.Resolve(baseDirectory, kv.Value);
            if (!File.Exists(fullPath))
            {
                _warnings.Add($"Missing BGM: {kv.Value}");
                continue;
            }

            IntPtr mus = NativeMethods.LoadMusicFile(fullPath);
            if (mus == IntPtr.Zero)
            {
                _warnings.Add($"Failed to load {kv.Value}: {NativeMethods.GetMixError()}");
                continue;
            }

            _music[idx] = mus;
            LoadedBgmCount++;
        }

        foreach (var kv in AssetManifest.SfxFiles)
        {
            int idx = (int)kv.Key;
            string fullPath = AssetManifest.Resolve(baseDirectory, kv.Value);
            if (!File.Exists(fullPath))
            {
                _warnings.Add($"Missing SE: {kv.Value}");
                continue;
            }

            IntPtr chunk = NativeMethods.LoadWavFile(fullPath);
            if (chunk == IntPtr.Zero)
            {
                _warnings.Add($"Failed to load {kv.Value}: {NativeMethods.GetMixError()}");
                continue;
            }

            _chunks[idx] = chunk;
            LoadedSfxCount++;
        }
    }

    public void PlayBgm(BgmId bgm, bool loop = true)
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            int idx = (int)bgm;
            if (idx <= 0 || idx >= _music.Length || _music[idx] == IntPtr.Zero) return;

            // SDL2_mixer: loops = -1 for infinite loop, 1 to play once (0 plays zero times).
            NativeMethods.Mix_PlayMusic(_music[idx], loop ? -1 : 1);
        }
    }

    public void StopBgm()
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            NativeMethods.Mix_HaltMusic();
        }
    }

    public void SetBgmVolumePercent(int percent)
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            int clamped = Math.Max(0, Math.Min(100, percent));
            int volume = NativeMethods.MIX_MAX_VOLUME * clamped / 100;
            NativeMethods.Mix_VolumeMusic(volume);
        }
    }

    public void PlaySfx(SfxId sfx)
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            int idx = (int)sfx;
            if (idx <= 0 || idx >= _chunks.Length || _chunks[idx] == IntPtr.Zero) return;

            int channel = NativeMethods.PlayChannel(-1, _chunks[idx], 0);
            if (channel >= 0)
            {
                _lastChannel[idx] = channel;
            }
        }
    }

    public void StopSfx(SfxId sfx)
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            int idx = (int)sfx;
            if (idx <= 0 || idx >= _chunks.Length || _chunks[idx] == IntPtr.Zero) return;

            int ch = _lastChannel[idx];
            if (ch >= 0 && NativeMethods.Mix_Playing(ch) != 0 && NativeMethods.Mix_GetChunk(ch) == _chunks[idx])
            {
                NativeMethods.Mix_HaltChannel(ch);
            }
        }
    }

    public void StopAllSfx()
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return;
            NativeMethods.Mix_HaltChannel(-1);
        }
    }

    public bool IsSfxPlaying(SfxId sfx)
    {
        lock (_sync)
        {
            if (_disposed || !IsAvailable) return false;
            int idx = (int)sfx;
            if (idx <= 0 || idx >= _chunks.Length || _chunks[idx] == IntPtr.Zero) return false;

            int ch = _lastChannel[idx];
            return ch >= 0 && NativeMethods.Mix_Playing(ch) != 0 && NativeMethods.Mix_GetChunk(ch) == _chunks[idx];
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        lock (_sync)
        {
            if (_disposed) return;
            _disposed = true;
            ShutdownNativeLocked();
            if (disposing)
            {
                StatusMessage = "Disposed";
            }
        }
    }

    private void ShutdownNativeLocked()
    {
        IsAvailable = false;

        if (_audioOpened)
        {
            try
            {
                NativeMethods.Mix_HaltChannel(-1);
                NativeMethods.Mix_HaltMusic();
            }
            catch
            {
                // Ignore native errors during teardown.
            }
        }

        for (int i = 0; i < _music.Length; i++)
        {
            if (_music[i] != IntPtr.Zero)
            {
                try { NativeMethods.Mix_FreeMusic(_music[i]); } catch { }
                _music[i] = IntPtr.Zero;
            }
        }

        for (int i = 0; i < _chunks.Length; i++)
        {
            if (_chunks[i] != IntPtr.Zero)
            {
                try { NativeMethods.Mix_FreeChunk(_chunks[i]); } catch { }
                _chunks[i] = IntPtr.Zero;
            }
            _lastChannel[i] = -1;
        }

        if (_audioOpened)
        {
            try { NativeMethods.Mix_CloseAudio(); } catch { }
            _audioOpened = false;
        }

        if (_mixInitialized)
        {
            try { NativeMethods.Mix_Quit(); } catch { }
            _mixInitialized = false;
        }

        if (_sdlAudioInitialized)
        {
            try { NativeMethods.SDL_QuitSubSystem(NativeMethods.SDL_INIT_AUDIO); } catch { }
            _sdlAudioInitialized = false;
        }

        LoadedBgmCount = 0;
        LoadedSfxCount = 0;
    }
}

namespace Syobon.Core;

/// <summary>
/// Audio contract consumed by Syobon.Core and implemented by Syobon.Audio.Sdl2.
/// </summary>
public interface IAudioEngine
{
    bool IsAvailable { get; }
    string StatusMessage { get; }

    void PlayBgm(BgmId bgm, bool loop = true);
    void StopBgm();
    void SetBgmVolumePercent(int percent);

    void PlaySfx(SfxId sfx);
    void StopSfx(SfxId sfx);
    void StopAllSfx();
    bool IsSfxPlaying(SfxId sfx);
}

/// <summary>
/// No-op fallback used when running headless or with -nosound.
/// </summary>
public sealed class NullAudioEngine : IAudioEngine
{
    public static readonly NullAudioEngine Instance = new();

    public bool IsAvailable => false;
    public string StatusMessage => "Audio disabled";

    public void PlayBgm(BgmId bgm, bool loop = true) { }
    public void StopBgm() { }
    public void SetBgmVolumePercent(int percent) { }
    public void PlaySfx(SfxId sfx) { }
    public void StopSfx(SfxId sfx) { }
    public void StopAllSfx() { }
    public bool IsSfxPlaying(SfxId sfx) => false;
}

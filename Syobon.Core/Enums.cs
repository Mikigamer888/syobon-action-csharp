namespace Syobon.Core;

/// <summary>
/// Top-level program mode matching mainZ in main.h / main.cpp.
/// </summary>
public enum GameMode
{
    Playing = 1,
    Ending = 2,
    Lives = 10,
    Title = 100
}

/// <summary>
/// BGM track indices matching otom[1..5] in loadg.cpp:220-224.
/// </summary>
public enum BgmId
{
    None = 0,
    Field = 1,      // BGM/field.ogg   (50%)
    Dungeon = 2,    // BGM/dungeon.ogg (40%)
    Star4 = 3,      // BGM/star4.ogg   (50%)
    Castle = 4,     // BGM/castle.ogg  (50%)
    Puyo = 5        // BGM/puyo.ogg    (50%)
}

/// <summary>
/// Sound effect indices matching oto[1..18] in loadg.cpp:228-245.
/// Slot 2 (SE/brockcoin.ogg) is commented out in the reference source.
/// </summary>
public enum SfxId
{
    None = 0,
    Jump = 1,           // SE/jump.ogg
    // BrockCoin = 2,   // SE/brockcoin.ogg (commented out in loadg.cpp:229)
    BrockBreak = 3,     // SE/brockbreak.ogg
    Coin = 4,           // SE/coin.ogg
    Humi = 5,           // SE/humi.ogg
    Koura = 6,          // SE/koura.ogg
    Dokan = 7,          // SE/dokan.ogg
    BrockKinoko = 8,    // SE/brockkinoko.ogg
    PowerUp = 9,        // SE/powerup.ogg
    Kirra = 10,         // SE/kirra.ogg
    Goal = 11,          // SE/goal.ogg
    Death = 12,         // SE/death.ogg
    PSwitch = 13,       // SE/Pswitch.ogg
    JumpBlock = 14,     // SE/jumpBlock.ogg
    HintBlock = 15,     // SE/hintBlock.ogg
    Stage4Clear = 16,   // SE/4-clear.ogg
    AllClear = 17,      // SE/allclear.ogg
    TekiFire = 18       // SE/tekifire.ogg
}

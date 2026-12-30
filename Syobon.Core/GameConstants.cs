namespace Syobon.Core;

/// <summary>
/// Constants mapped from DxLib.h, DxLib.cpp, main.h, main.cpp, and loadg.cpp.
/// Coordinates and velocities use fixed-point units where 100 = 1 pixel.
/// </summary>
public static class GameConstants
{
    // Display & Window (DxLib.cpp:20-27, main.h:227)
    public const int ScreenWidth = 480;
    public const int ScreenHeight = 420;
    public const string WindowTitle = "Syobon Action (しょぼんのアクション)";

    // Fixed-point coordinate scale
    public const int Scale = 100;
    public const int FxMax = 48000;
    public const int FyMax = 42000;
    public const int PlayerScrollMaxX = 21000;     // mascrollmax (main.h:146)
    public const int DefaultScrollMaxX = 360000;   // scrollx = 3600 * 100 (main.cpp:4992)

    // Timing (main.cpp:4487-4492)
    public const int TargetTps = 30;
    public const int FastForwardTps = 60;          // Space held
    public const double NormalTickSeconds = 1.0 / TargetTps;
    public const double FastForwardTickSeconds = 1.0 / FastForwardTps;

    // Tile grid (main.cpp:5006-5007)
    public const int TileSize = 29;
    public const int TileOffsetY = -12;
    public const int BlockSize = 3000;             // xx[1] = 3000 (main.cpp:1780)
    public const int BlockPad = 200;               // xx[0] = 200 (main.cpp:1779)

    // Array capacities (main.h, DxLib.h)
    public const int SMax = 31;                    // smax: ground/pipes/traps/goal/checkpoint
    public const int TMax = 641;                   // tmax: blocks
    public const int EMax = 201;                   // emax: effects/debris/coins
    public const int AMax = 24;                    // amax: enemies/items
    public const int BMax = 81;                    // bmax: enemy spawners
    public const int NMax = 41;                    // nmax: background scenery
    public const int SrMax = 21;                   // srmax: lifts
    public const int StageRows = 17;               // stagedate[17][2001]
    public const int StageCols = 2001;
    public const int StageLoadCols = 1001;         // stage() loop 0..1000
    public const int GrapSlots = 161;              // grap[161][8]
    public const int GrapGroups = 8;
    public const int MgrapSlots = 51;              // mgrap[51]
    public const int BgmSlots = 6;                 // otom[6] (1..5 used)
    public const int SfxSlots = 19;                // oto[19] (1..18 used, 2 commented out)
    public const int FontMax = 64;                 // FONT_MAX

    // Player spawn & hitboxes (main.cpp:1151-1158, 4206-4207)
    public const int PlayerSpawnX = 5600;
    public const int PlayerSpawnY = 32000;
    public const int PlayerWidth = 3000;
    public const int PlayerHeight = 3600;
    public const int PlayerGiantWidth = 5200;
    public const int PlayerGiantHeight = 7300;
    public const int InitialLivesOnStart = 2;      // main.cpp:4475 (header starts at 3, reset to 2 on Enter)

    // Player physics (main.cpp:1264-1773)
    public const int Gravity = 100;
    public const int AccelNormal = 40;
    public const int AccelIce = 20;
    public const int MaxAirSpeed = 500;
    public const int MaxRunTarget = 700;
    public const int MaxSpeed = 800;
    public const int MaxFallSpeed = 1600;
    public const int FrictionNormalStep = 60;
    public const int FrictionNormalStop = 30;
    public const int FrictionIceStep = 10;
    public const int FrictionIceStop = 5;
    public const int JumpVelocity = -1200;
    public const int JumpHoldLowVelocity = -1300;
    public const int JumpHoldMidVelocity = -1400;
    public const int JumpHoldHighVelocity = -1500;
    public const int JumpHoldMidThreshold = 200;
    public const int JumpHoldHighThreshold = 600;
    public const int JumpInitialTimer = 10;
    public const int JumpHoldTriggerTimer = 8;
    public const int JumpHoldMinVel = -900;
    public const int JumpOffsetY = -400;
    public const int PitDeathY = 52000;
    public const int CastleLavaDeathY = 38000;

    // Color key & palette (DxLib.cpp:253, loadg.cpp:37, main.cpp:39-52, 1110)
    public const byte ColorKeyR = 9 * 16 + 9;      // 153
    public const byte ColorKeyG = 255;
    public const byte ColorKeyB = 255;
    public const byte SkyBgR = 160;
    public const byte SkyBgG = 180;
    public const byte SkyBgB = 250;
    public const byte DarkBgR = 10;
    public const byte DarkBgG = 10;
    public const byte DarkBgB = 10;

    // Audio configuration (DxLib.cpp:44-45, main.cpp:10412-10413)
    public const int AudioSampleRate = 22050;
    public const int AudioChunkSize = 1024;
    // Original DxLib.cpp passed 4 here; 2 (stereo output) + 16 Mix channels ensures Windows compatibility.
    public const int AudioOutputChannels = 2;
    public const int AudioMixingChannels = 16;
    public const int BgmVolumeDefaultPercent = 50;
    public const int BgmVolumeDungeonPercent = 40;
}

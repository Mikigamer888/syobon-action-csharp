using System.Collections.Generic;
using System.IO;

namespace Syobon.Core;

public readonly struct SpriteSliceDef
{
    public readonly int Index;
    public readonly int Group;
    public readonly int SourceMgrap;
    public readonly int X;
    public readonly int Y;
    public readonly int Width;
    public readonly int Height;

    public SpriteSliceDef(int index, int group, int sourceMgrap, int x, int y, int width, int height)
    {
        Index = index;
        Group = group;
        SourceMgrap = sourceMgrap;
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }
}

/// <summary>
/// External asset path table and sprite slicing definitions mapped line-for-line from loadg.cpp.
/// All paths are relative to the executable base directory.
/// </summary>
public static class AssetManifest
{
    public const string IconFile = "icon.ico";
    public const string FontFile = @"res\sazanami-gothic.ttf";

    public static readonly IReadOnlyDictionary<int, string> SpriteSheets = new Dictionary<int, string>
    {
        { 0, @"res\player.PNG" },
        { 1, @"res\brock.PNG" },
        { 2, @"res\item.PNG" },
        { 3, @"res\teki.PNG" },
        { 4, @"res\haikei.PNG" },
        { 5, @"res\brock2.PNG" },
        { 6, @"res\omake.PNG" },
        { 7, @"res\omake2.PNG" },
        { 30, @"res\syobon3.PNG" }
    };

    public static readonly IReadOnlyDictionary<BgmId, string> BgmFiles = new Dictionary<BgmId, string>
    {
        { BgmId.Field, @"BGM\field.ogg" },
        { BgmId.Dungeon, @"BGM\dungeon.ogg" },
        { BgmId.Star4, @"BGM\star4.ogg" },
        { BgmId.Castle, @"BGM\castle.ogg" },
        { BgmId.Puyo, @"BGM\puyo.ogg" }
    };

    public static readonly IReadOnlyDictionary<SfxId, string> SfxFiles = new Dictionary<SfxId, string>
    {
        { SfxId.Jump, @"SE\jump.ogg" },
        { SfxId.BrockBreak, @"SE\brockbreak.ogg" },
        { SfxId.Coin, @"SE\coin.ogg" },
        { SfxId.Humi, @"SE\humi.ogg" },
        { SfxId.Koura, @"SE\koura.ogg" },
        { SfxId.Dokan, @"SE\dokan.ogg" },
        { SfxId.BrockKinoko, @"SE\brockkinoko.ogg" },
        { SfxId.PowerUp, @"SE\powerup.ogg" },
        { SfxId.Kirra, @"SE\kirra.ogg" },
        { SfxId.Goal, @"SE\goal.ogg" },
        { SfxId.Death, @"SE\death.ogg" },
        { SfxId.PSwitch, @"SE\Pswitch.ogg" },
        { SfxId.JumpBlock, @"SE\jumpBlock.ogg" },
        { SfxId.HintBlock, @"SE\hintBlock.ogg" },
        { SfxId.Stage4Clear, @"SE\4-clear.ogg" },
        { SfxId.AllClear, @"SE\allclear.ogg" },
        { SfxId.TekiFire, @"SE\tekifire.ogg" }
    };

    public static readonly IReadOnlyList<SpriteSliceDef> SpriteSlices = BuildSlices();

    public static string Resolve(string baseDirectory, string relativePath)
    {
        return Path.Combine(baseDirectory, relativePath);
    }

    public static int GetDefaultBgmVolumePercent(BgmId bgm)
    {
        return bgm == BgmId.Dungeon
            ? GameConstants.BgmVolumeDungeonPercent
            : GameConstants.BgmVolumeDefaultPercent;
    }

    private static List<SpriteSliceDef> BuildSlices()
    {
        var list = new List<SpriteSliceDef>(96)
        {
            // Player (loadg.cpp:60-65)
            new(40, 0, 0, 0, 0, 30, 36),
            new(0, 0, 0, 31 * 4, 0, 30, 36),
            new(1, 0, 0, 31 * 1, 0, 30, 36),
            new(2, 0, 0, 31 * 2, 0, 30, 36),
            new(3, 0, 0, 31 * 3, 0, 30, 36),
            new(41, 0, 6, 50, 0, 51, 73),
        };

        // Blocks (loadg.cpp:69-80)
        for (int t = 0; t <= 6; t++)
        {
            list.Add(new(t, 1, 1, 33 * t, 0, 30, 30));
            list.Add(new(t + 30, 1, 1, 33 * t, 33, 30, 30));
            list.Add(new(t + 60, 1, 1, 33 * t, 66, 30, 30));
            list.Add(new(t + 90, 1, 1, 33 * t, 99, 30, 30));
        }

        list.Add(new(8, 1, 1, 33 * 7, 0, 30, 30));
        list.Add(new(16, 1, 2, 33 * 6, 0, 24, 27));
        list.Add(new(10, 1, 1, 33 * 9, 0, 30, 30));
        list.Add(new(40, 1, 1, 33 * 9, 33, 30, 30));
        list.Add(new(70, 1, 1, 33 * 9, 66, 30, 30));
        list.Add(new(100, 1, 1, 33 * 9, 99, 30, 30));

        // Blocks 2 (loadg.cpp:83-90)
        for (int t = 0; t <= 6; t++)
        {
            list.Add(new(t, 5, 5, 33 * t, 0, 30, 30));
        }

        list.Add(new(10, 5, 5, 33 * 1, 33, 30, 30));
        list.Add(new(11, 5, 5, 33 * 2, 33, 30, 30));
        list.Add(new(12, 5, 5, 33 * 0, 66, 30, 30));
        list.Add(new(13, 5, 5, 33 * 1, 66, 30, 30));
        list.Add(new(14, 5, 5, 33 * 2, 66, 30, 30));

        // Items (loadg.cpp:94-96)
        for (int t = 0; t <= 5; t++)
        {
            list.Add(new(t, 2, 2, 33 * t, 0, 30, 30));
        }

        // Enemies (loadg.cpp:100-137)
        list.Add(new(0, 3, 3, 33 * 0, 0, 30, 30));
        list.Add(new(1, 3, 3, 33 * 1, 0, 30, 43));
        list.Add(new(2, 3, 3, 33 * 2, 0, 30, 30));
        list.Add(new(3, 3, 3, 33 * 3, 0, 30, 44));
        list.Add(new(4, 3, 3, 33 * 4, 0, 33, 35));
        list.Add(new(5, 3, 7, 0, 0, 37, 55));
        list.Add(new(6, 3, 7, 38 * 2, 0, 36, 50));
        list.Add(new(150, 3, 7, 38 * 2 + 37 * 2, 0, 36, 50));
        list.Add(new(7, 3, 3, 33 * 6 + 1, 0, 32, 32));
        list.Add(new(8, 3, 7, 38 * 2 + 37 * 3, 0, 37, 47));
        list.Add(new(151, 3, 7, 38 * 3 + 37 * 3, 0, 37, 47));
        list.Add(new(9, 3, 3, 33 * 7 + 1, 0, 26, 30));
        list.Add(new(10, 3, 6, 214, 0, 46, 16));

        list.Add(new(30, 3, 7, 0, 56, 30, 36));
        list.Add(new(155, 3, 7, 31 * 3, 56, 30, 36));
        list.Add(new(31, 3, 6, 50, 74, 49, 79));

        list.Add(new(80, 3, 4, 151, 31, 70, 40));
        list.Add(new(81, 3, 4, 151, 72, 70, 40));
        list.Add(new(130, 3, 4, 151 + 71, 72, 70, 40));
        list.Add(new(82, 3, 5, 33 * 1, 0, 30, 30));
        list.Add(new(83, 3, 6, 0, 0, 49, 48));
        list.Add(new(84, 3, 3, 33 * 5 + 1, 0, 30, 30));
        list.Add(new(86, 3, 6, 102, 66, 49, 59));
        list.Add(new(152, 3, 6, 152, 66, 49, 59));
        list.Add(new(90, 3, 6, 102, 0, 64, 63));

        list.Add(new(100, 3, 2, 33 * 1, 0, 30, 30));
        list.Add(new(101, 3, 2, 33 * 7, 0, 30, 30));
        list.Add(new(102, 3, 2, 33 * 3, 0, 30, 30));
        list.Add(new(105, 3, 2, 33 * 5, 0, 30, 30));
        list.Add(new(110, 3, 2, 33 * 4, 0, 30, 30));

        // Background (loadg.cpp:142-153)
        list.Add(new(0, 4, 4, 0, 0, 150, 90));
        list.Add(new(1, 4, 4, 151, 0, 65, 29));
        list.Add(new(2, 4, 4, 151, 31, 70, 40));
        list.Add(new(3, 4, 4, 0, 91, 100, 90));
        list.Add(new(4, 4, 4, 151, 113, 51, 29));
        list.Add(new(5, 4, 4, 222, 0, 28, 60));
        list.Add(new(6, 4, 4, 151, 143, 90, 40));
        list.Add(new(30, 4, 4, 293, 0, 149, 90));
        list.Add(new(31, 4, 4, 293, 92, 64, 29));
        list.Add(new(20, 4, 4, 40, 182, 40, 60));

        // Lift debris (loadg.cpp:158)
        list.Add(new(0, 5, 6, 167, 0, 45, 45));

        return list;
    }
}

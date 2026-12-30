using System;

namespace Syobon.Core;

/// <summary>
/// Full deterministic 30 TPS simulation engine ported from C++ original source/main.cpp.
/// Split across partial files:
///   SyobonSimulation.cs         - Loop, title/lives/ending, stage loader, player physics, spawners
///   SyobonSimulation.Blocks.cs  - Block collisions and special blocks (100..800)
///   SyobonSimulation.World.cs   - Ground/pipes/falling blocks/triggers, lifts, effects
///   SyobonSimulation.Enemies.cs - Enemy/item AI, player-enemy combat, tekizimen()
/// </summary>
public sealed partial class SyobonSimulation
{
    private readonly IAudioEngine _audio;
    private readonly Random _rng;
    private bool _prevAnyKeyDown;

    public GameState State { get; } = new();
    public bool ExitRequested { get; private set; }
    public BgmId CurrentBgm { get; private set; } = BgmId.None;

    public SyobonSimulation(IAudioEngine? audio = null, int? seed = null)
    {
        _audio = audio ?? NullAudioEngine.Instance;
        _rng = seed.HasValue ? new Random(seed.Value) : new Random();
    }

    public int GetTargetTps(in InputState input)
    {
        return input.Space ? GameConstants.FastForwardTps : GameConstants.TargetTps;
    }

    private int Rand(int max)
    {
        return max <= 1 ? 0 : _rng.Next(max);
    }

    private static bool IsAnyKeyDown(in InputState input)
    {
        return input.Left || input.Right || input.Up || input.Down ||
               input.JumpZ || input.Enter || input.Space || input.F1 || input.O ||
               input.Digit0 || input.Digit1 || input.Digit2 || input.Digit3 || input.Digit4 ||
               input.Digit5 || input.Digit6 || input.Digit7 || input.Digit8 || input.Digit9;
    }

    public void Tick(in InputState input)
    {
        if (input.Escape)
        {
            ExitRequested = true;
            return;
        }

        bool anyKeyDown = IsAnyKeyDown(input);
        bool anyKeyEdge = anyKeyDown && !_prevAnyKeyDown;
        _prevAnyKeyDown = anyKeyDown;

        GameState s = State;

        if (s.Ending == 1)
        {
            s.Mode = GameMode.Ending;
        }

        // Sync ice flag (main.cpp:47-52 ran in rpaint; kept here so Core stays decoupled from rendering).
        s.MRZimen = s.StageColor == 5 ? 1 : 0;

        if (s.Mode == GameMode.Playing && s.TMsgType == 0)
        {
            TickPlaying(input);
        }
        else if (s.Mode == GameMode.Playing && s.TMsgType != 0)
        {
            TickMessageBox(anyKeyEdge);
        }
        else if (s.Mode == GameMode.Ending)
        {
            TickEnding(input);
        }
        else if (s.Mode == GameMode.Lives)
        {
            TickLives();
        }
        else if (s.Mode == GameMode.Title)
        {
            TickTitle(input);
        }

        // Keep ice flag synchronized immediately after stage load/change.
        s.MRZimen = s.StageColor == 5 ? 1 : 0;

        // Per-frame timers that originally ran in rpaint() (main.cpp:844-1062)
        if (s.Mode == GameMode.Playing && s.ZxOn >= 1)
        {
            if (s.MMsgTm >= 1)
            {
                s.MMsgTm--;
            }

            for (int t = 0; t < GameConstants.AMax; t++)
            {
                if (s.AMsgTm[t] >= 1)
                {
                    s.AMsgTm[t]--;
                }
            }

            if (s.BlackTm > 0)
            {
                s.BlackTm--;
                if (s.BlackTm == 0 && s.BlackX == 1)
                {
                    s.ZxOn = 0;
                    s.BlackX = 0;
                }
            }
        }
    }

    public void BgmChange(BgmId bgm)
    {
        _audio.StopBgm();
        CurrentBgm = bgm;
        if (bgm != BgmId.None)
        {
            _audio.PlayBgm(bgm, loop: true);
            _audio.SetBgmVolumePercent(AssetManifest.GetDefaultBgmVolumePercent(bgm));
        }
    }

    public void HaltAllAudio()
    {
        _audio.StopAllSfx();
        _audio.StopBgm();
        CurrentBgm = BgmId.None;
    }

    private void TickMessageBox(bool anyKeyEdge)
    {
        GameState s = State;
        if (s.TMsgTm <= 0)
        {
            s.TMsgType = 0;
            s.WaitingForMessageKey = false;
            return;
        }

        // Mirror rpaint() lines 1003-1033 without blocking the thread on WaitKey().
        if (s.TMsgType == 1)
        {
            s.TMsgY += 1200;
            if (s.TMsgTm == 1)
            {
                s.TMsgTm = 80000000;
                s.TMsgType = 2;
                s.WaitingForMessageKey = true;
            }
            else
            {
                s.TMsgTm--;
            }
        }
        else if (s.TMsgType == 2)
        {
            // Stay open until a fresh key press arrives (matches WaitKey behavior cleanly).
            if (anyKeyEdge)
            {
                s.TMsgY = 0;
                s.TMsgType = 3;
                s.TMsgTm = 16;
                s.WaitingForMessageKey = false;
            }
        }
        else if (s.TMsgType == 3)
        {
            s.TMsgY += 1200;
            if (s.TMsgTm == 1)
            {
                s.TMsgTm = 0;
                s.TMsgType = 0;
                s.TMsgY = 0;
                s.WaitingForMessageKey = false;
            }
            else
            {
                s.TMsgTm--;
            }
        }
    }

    private void TickTitle(in InputState input)
    {
        GameState s = State;
        s.MainTimer++;
        int start = 0;

        if (s.MainTimer <= 10)
        {
            s.MainTimer = 11;
            s.Sta = 1;
            s.Stb = 1;
            s.Stc = 0;
            s.Over = 0;
        }

        if (input.Digit1) { s.Sta = 1; s.Stb = 1; s.Stc = 0; }
        if (input.Digit2) { s.Sta = 1; s.Stb = 2; s.Stc = 0; }
        if (input.Digit3) { s.Sta = 1; s.Stb = 3; s.Stc = 0; }
        if (input.Digit4) { s.Sta = 1; s.Stb = 4; s.Stc = 0; }
        if (input.Digit5) { s.Sta = 2; s.Stb = 1; s.Stc = 0; }
        if (input.Digit6) { s.Sta = 2; s.Stb = 2; s.Stc = 0; }
        if (input.Digit7) { s.Sta = 2; s.Stb = 3; s.Stc = 0; }
        if (input.Digit8) { s.Sta = 2; s.Stb = 4; s.Stc = 0; }
        if (input.Digit9) { s.Sta = 3; s.Stb = 1; s.Stc = 0; }
        if (input.Digit0) { start = 1; s.Over = 1; }
        if (input.Enter || input.JumpZ) { start = 1; }

        if (start == 1)
        {
            s.Mode = GameMode.Lives;
            s.ZxOn = 0;
            s.MainTimer = 0;
            s.Nokori = GameConstants.InitialLivesOnStart;
            s.Fast = 0;
            s.Trap = 0;
            s.Tyuukan = 0;
            s.StagePoint = 0;
            s.TMsgTm = 0;
            s.TMsgType = 0;
            s.WaitingForMessageKey = false;
        }
    }

    private void TickLives()
    {
        GameState s = State;
        s.MainTimer++;
        if (s.Fast == 1)
        {
            s.MainTimer += 2;
        }

        if (s.MainTimer >= 30)
        {
            s.MainTimer = 0;
            s.Mode = GameMode.Playing;
            s.ZxOn = 0;
        }
    }

    private void TickEnding(in InputState input)
    {
        GameState s = State;
        s.MainTimer++;
        const int creditCount = 46;

        if (input.Digit1)
        {
            ExitRequested = true;
            return;
        }

        if (input.Space)
        {
            for (int t = 0; t <= creditCount; t++)
            {
                s.Xx[12 + t] -= 300;
            }
        }

        if (s.MainTimer <= 1)
        {
            s.MainTimer = 2;
            BgmChange(BgmId.Puyo);
            s.Xx[10] = 0;
            for (int t = 0; t <= creditCount; t++)
            {
                s.Xx[12 + t] = 980000;
            }

            // Exact vertical credit positions (main.cpp:4344-4369)
            s.Xx[12] = 460;
            s.Xx[13] = 540;
            s.Xx[14] = 590;
            s.Xx[15] = 650;
            s.Xx[16] = 700;
            s.Xx[17] = 760;
            s.Xx[18] = 810;
            s.Xx[19] = 870;
            s.Xx[20] = 920;

            s.Xx[21] = 1000;
            s.Xx[22] = 1050;
            s.Xx[23] = 1100;
            s.Xx[24] = 1180;
            s.Xx[25] = 1230;

            s.Xx[26] = 1360;
            s.Xx[27] = 1410;
            s.Xx[28] = 1540;
            s.Xx[29] = 1590;

            s.Xx[30] = 1800;

            for (int t = 0; t <= creditCount; t++)
            {
                s.Xx[12 + t] *= 100;
            }
        }

        s.Xx[10] += 1;
        for (int t = 0; t <= creditCount; t++)
        {
            s.Xx[12 + t] -= 100;
        }

        if (s.Xx[30] == -200)
        {
            BgmChange(BgmId.Puyo);
        }

        if (s.Xx[30] <= -400)
        {
            s.Mode = GameMode.Title;
            s.Nokori = GameConstants.InitialLivesOnStart;
            s.MainTimer = 0;
            s.Ending = 0;
        }
    }

    private void TickPlaying(in InputState input)
    {
        GameState s = State;

        if (s.ZxOn == 0)
        {
            InitStage();
        }

        UpdatePlayerInput(input);

        // F1 / O checks inside mainZ == 1 (main.cpp:1237-1248)
        if (input.F1)
        {
            s.Mode = GameMode.Title;
            s.MainTimer = 0;
            HaltAllAudio();
            return;
        }

        if (input.O)
        {
            if (s.MHp >= 1) s.MHp = 0;
            if (s.Stc >= 5) { s.Stc = 0; s.StagePoint = 0; }
        }

        UpdatePlayerPhysics();
        if (s.Mode != GameMode.Playing) return;

        UpdateBlockCollisions();
        UpdateSceneryAndGroundCollisions();

        s.ActAOn[0] = 0;
        s.ActAOn[4] = 0;

        UpdateLifts();
        UpdateEffects();
        UpdateEnemySpawners();
        UpdateEnemies();
        UpdateCameraScroll();
    }

    private void InitStage()
    {
        GameState s = State;
        s.ZxOn = 1;
        s.MainMsgType = 0;
        s.StageColor = 1;
        s.Ma = GameConstants.PlayerSpawnX;
        s.Mb = GameConstants.PlayerSpawnY;
        s.MMuki = 1;
        s.MHp = 1;
        s.Mc = 0;
        s.Md = 0;
        s.MNobia = GameConstants.PlayerWidth;
        s.MNobib = GameConstants.PlayerHeight;
        s.MType = 0;
        s.MxType = 0;
        s.MTm = 0;
        s.MActP = 0;
        s.MAct = 0;
        s.MZimen = 0;
        s.MRZimen = 0;
        s.MKasok = 0;
        s.MJumpTm = 0;
        s.MKeyTm = 0;
        s.MMutekiTm = 0;
        s.MMutekiOn = 0;
        s.MMsgTm = 0;
        s.MMsgType = 0;
        s.Fx = 0;
        s.Fy = 0;
        s.Fzx = 0;
        s.KScroll = 0;
        s.StageOnOff = 0;
        s.ScrollX = GameConstants.DefaultScrollMaxX;
        s.BlackTm = 1;
        s.BlackX = 0;
        Array.Clear(s.ActAOn, 0, s.ActAOn.Length);

        BgmChange(BgmId.Field);
        s.ClearStageArrays();
        LoadCurrentStage();

        // Randomized chaos mode (main.cpp:1175-1210)
        if (s.Over == 1)
        {
            for (int t = 0; t < GameConstants.TMax; t++)
            {
                if (Rand(3) <= 1)
                {
                    s.Ta[t] = (Rand(500) - 1) * 29 * 100;
                    s.Tb[t] = Rand(14) * 100 * 29 - 1200;
                    s.TType[t] = Rand(142);
                    if (s.TType[t] >= 9 && s.TType[t] <= 99)
                    {
                        s.TType[t] = Rand(8);
                    }
                    s.TxType[t] = Rand(4);
                }
            }

            for (int t = 0; t < GameConstants.BMax; t++)
            {
                if (Rand(2) <= 1)
                {
                    s.Ba[t] = (Rand(500) - 1) * 29 * 100;
                    s.Bb[t] = Rand(15) * 100 * 29 - 1200 - 3000;
                    if (Rand(6) == 0)
                    {
                        s.BType[t] = Rand(9);
                    }
                }
            }

            s.SrCo = 0;
            s.Sra[0] = s.Ma + s.Fx;
            s.Srb[0] = (13 * 29 - 12) * 100;
            s.Src[0] = 30 * 100;
            s.SrType[0] = 0;
            s.SrActType[0] = 0;
            s.Sre[0] = 0;
            s.SrSp[0] = 0;
            s.SrCo = 1;

            if (Rand(4) == 0)
            {
                s.StageColor = Rand(5);
            }
        }
    }

    private void LoadCurrentStage()
    {
        GameState s = State;
        s.ScrollX = GameConstants.DefaultScrollMaxX;

        StageData.LoadStageP(this);

        for (int tt = 0; tt < GameConstants.StageLoadCols; tt++)
        {
            for (int t = 0; t < GameConstants.StageRows; t++)
            {
                int val = s.StageDate[t, tt];
                if (val == 0) continue;

                int wx = tt * GameConstants.TileSize;
                int wy = t * GameConstants.TileSize + GameConstants.TileOffsetY;

                if (val >= 1 && val <= 19 && val != 9)
                {
                    Tyobi(wx, wy, val);
                }
                else if (val >= 20 && val <= 29)
                {
                    s.Sra[s.SrCo] = wx * GameConstants.Scale;
                    s.Srb[s.SrCo] = wy * GameConstants.Scale;
                    s.Src[s.SrCo] = 3000;
                    s.SrType[s.SrCo] = 0;
                    s.SrCo = (s.SrCo + 1) % GameConstants.SrMax;
                }
                else if (val == 30)
                {
                    AddSceneryBox(wx * 100, wy * 100, 3000, 6000, 500);
                }
                else if (val == 40)
                {
                    AddSceneryBox(wx * 100, wy * 100, 6000, 3000, 1);
                }
                else if (val == 41)
                {
                    AddSceneryBox(wx * 100 + 500, wy * 100, 5000, 3000, 2);
                }
                else if (val == 43)
                {
                    AddSceneryBox(wx * 100, wy * 100 + 500, 2900, 5300, 1);
                }
                else if (val == 44)
                {
                    AddSceneryBox(wx * 100, wy * 100 + 700, 3900, 5000, 5);
                }
                else if (val >= 50 && val <= 79)
                {
                    s.Ba[s.BCo] = wx * 100;
                    s.Bb[s.BCo] = wy * 100;
                    s.BType[s.BCo] = val - 50;
                    s.BCo = (s.BCo + 1) % GameConstants.BMax;
                }
                else if (val >= 80 && val <= 89)
                {
                    s.Na[s.NCo] = wx * 100;
                    s.Nb[s.NCo] = wy * 100;
                    s.NType[s.NCo] = val - 80;
                    s.NCo = (s.NCo + 1) % GameConstants.NMax;
                }
                else if (val == 9)
                {
                    Tyobi(wx, wy, 800);
                }
                else if (val == 99)
                {
                    AddSceneryBox(wx * 100, wy * 100, 3000, (12 - t) * 3000, 300);
                }
            }
        }

        if (s.Tyuukan >= 1)
        {
            int hits = 0;
            for (int t = 0; t < GameConstants.SMax; t++)
            {
                if (s.SType[t] == 500 && s.Tyuukan >= 1)
                {
                    s.Fx = s.Sa[t] - GameConstants.FxMax / 2;
                    s.Fzx = s.Fx;
                    s.Ma = s.Sa[t] - s.Fx;
                    s.Mb = s.Sb[t] - s.Fy;
                    s.Tyuukan--;
                    hits++;
                    s.Sa[t] = -80000000;
                }
            }
            s.Tyuukan += hits;
        }
    }

    private void AddSceneryBox(int x, int y, int w, int h, int type)
    {
        GameState s = State;
        int slot = s.SCo >= 0 && s.SCo < GameConstants.SMax ? s.SCo : 0;

        // Avoid overwriting explicit slots set by stagep() (e.g. traps 0..4, pipe 28, falling blocks 26/27/29).
        if (s.Sa[slot] > -8000000)
        {
            for (int i = 0; i < GameConstants.SMax; i++)
            {
                int candidate = (slot + i) % GameConstants.SMax;
                if (s.Sa[candidate] <= -8000000)
                {
                    slot = candidate;
                    break;
                }
            }
        }

        s.Sa[slot] = x;
        s.Sb[slot] = y;
        s.Sc[slot] = w;
        s.Sd[slot] = h;
        s.SType[slot] = type;
        s.SCo = (slot + 1) % GameConstants.SMax;
    }

    private void UpdatePlayerInput(in InputState input)
    {
        GameState s = State;
        int jumpEdge = 0;
        s.ActAOn[2] = 0;
        s.ActAOn[3] = 0;

        if (s.MKeyTm <= 0)
        {
            if (input.Left && s.KeyTm <= 0)
            {
                s.ActAOn[0] = -1;
                s.MMuki = 0;
                s.ActAOn[4] = -1;
            }
            if (input.Right && s.KeyTm <= 0)
            {
                s.ActAOn[0] = 1;
                s.MMuki = 1;
                s.ActAOn[4] = 1;
            }
            if (input.Down)
            {
                s.ActAOn[3] = 1;
            }
        }

        bool jumpHeld = input.JumpZ || input.Up;
        if (s.MKeyTm <= 0 && jumpHeld)
        {
            if (s.ActAOn[1] == 10)
            {
                s.ActAOn[1] = 1;
                jumpEdge = 1;
            }
            s.ActAOn[2] = 1;
        }

        if (jumpHeld)
        {
            if (s.MJumpTm == GameConstants.JumpHoldTriggerTimer && s.Md >= GameConstants.JumpHoldMinVel)
            {
                s.Md = GameConstants.JumpHoldLowVelocity;
                if (s.Mc >= GameConstants.JumpHoldMidThreshold || s.Mc <= -GameConstants.JumpHoldMidThreshold)
                    s.Md = GameConstants.JumpHoldMidVelocity;
                if (s.Mc >= GameConstants.JumpHoldHighThreshold || s.Mc <= -GameConstants.JumpHoldHighThreshold)
                    s.Md = GameConstants.JumpHoldHighVelocity;
            }
            if (jumpEdge == 0)
            {
                s.ActAOn[1] = 10;
            }
        }

        int accel = s.MRZimen == 1 ? GameConstants.AccelIce : GameConstants.AccelNormal;
        if (s.ActAOn[0] == -1)
        {
            if (!(s.MZimen == 0 && s.Mc < -GameConstants.MaxAirSpeed))
            {
                if (s.Mc >= -GameConstants.MaxRunTarget)
                {
                    s.Mc -= accel;
                    if (s.Mc < -GameConstants.MaxRunTarget) s.Mc = -GameConstants.MaxRunTarget - 1;
                }
                if (s.Mc < -GameConstants.MaxRunTarget && s.AtkTm <= 0)
                    s.Mc -= accel / 10;
            }
            if (s.MRZimen != 1)
            {
                if (s.Mc > 100 && s.MZimen == 0) s.Mc -= accel * 2 / 3;
                if (s.Mc > 100 && s.MZimen == 1) s.Mc -= accel + accel / 2;
                s.ActAOn[0] = 3;
                s.MKasok++;
            }
        }

        if (s.ActAOn[0] == 1)
        {
            if (!(s.MZimen == 0 && s.Mc > GameConstants.MaxAirSpeed))
            {
                if (s.Mc <= GameConstants.MaxRunTarget)
                {
                    s.Mc += accel;
                    if (s.Mc > GameConstants.MaxRunTarget) s.Mc = GameConstants.MaxRunTarget + 1;
                }
                if (s.Mc > GameConstants.MaxRunTarget && s.AtkTm <= 0)
                    s.Mc += accel / 10;
            }
            if (s.MRZimen != 1)
            {
                if (s.Mc < -100 && s.MZimen == 0) s.Mc += accel * 2 / 3;
                if (s.Mc < -100 && s.MZimen == 1) s.Mc += accel + accel / 2;
                s.ActAOn[0] = 3;
                s.MKasok++;
            }
        }

        if (s.ActAOn[0] == 0 && s.MKasok > 0) s.MKasok -= 2;
        if (s.MKasok > 8) s.MKasok = 8;
        if (s.MZimen != 1) s.MRZimen = 0;

        if (s.MJumpTm >= 0) s.MJumpTm--;
        if (s.ActAOn[1] == 1 && s.MZimen == 1)
        {
            s.Mb += GameConstants.JumpOffsetY;
            s.Md = GameConstants.JumpVelocity;
            s.MJumpTm = GameConstants.JumpInitialTimer;
            _audio.PlaySfx(SfxId.Jump);
            s.MZimen = 0;
        }
        if (s.ActAOn[1] <= 9) s.ActAOn[1] = 0;

        if (s.MMutekiTm >= -1) s.MMutekiTm--;
    }

    private void UpdatePlayerPhysics()
    {
        GameState s = State;

        // HP depleted -> death sequence (main.cpp:1405-1436)
        if (s.MHp <= 0 && s.MHp >= -9)
        {
            s.MKeyTm = 12;
            s.MHp = -20;
            s.MType = 200;
            s.MTm = 0;
            HaltAllAudio();
            _audio.PlaySfx(SfxId.Death);
            _audio.StopSfx(SfxId.Stage4Clear);
        }

        if (s.MType == 200)
        {
            s.MTm++;
            if (s.MTm <= 11) { s.Mc = 0; s.Md = 0; }
            if (s.MTm == 12) { s.Md = -1200; }
            if (s.MTm >= 12) { s.Mc = 0; }
            if (s.MTm >= 100 || s.Fast == 1)
            {
                s.ZxOn = 0;
                s.Mode = GameMode.Lives;
                s.MTm = 0;
                s.MainTimer = 0;
                s.MKeyTm = 0;
                s.Nokori--;
                if (s.Fast == 1) s.MType = 0;
                return;
            }
        }

        // Note-block warp (main.cpp:1439-1454)
        if (s.MType == 2)
        {
            s.MTm++;
            s.MKeyTm = 2;
            s.Md = -1500;
            if (s.Mb <= -6000)
            {
                s.BlackX = 1;
                s.BlackTm = 20;
                s.Stc += 5;
                s.StageRr = 0;
                _audio.StopBgm();
                CurrentBgm = BgmId.None;
                s.MTm = 0;
                s.MType = 0;
                s.MKeyTm = -1;
            }
        }

        // Spring jump-out death (main.cpp:1457-1463)
        if (s.MType == 3)
        {
            s.Md = -2400;
            if (s.Mb <= -6000)
            {
                s.Mb = -80000000;
                s.MHp = 0;
            }
        }

        // Special movement states (main.cpp:1465-1679)
        if (s.MType >= 100 && s.MType != 200)
        {
            s.MTm++;

            // Pipe entry / launch animations (main.cpp:1469-1572)
            if (s.MType == 100)
            {
                if (s.MxType == 0)
                {
                    s.Mc = 0;
                    s.Md = 0;
                    const int pipeIdx = 28;
                    if (s.MTm <= 16)
                    {
                        s.Mb += 240;
                        s.MZz = 100;
                    }
                    if (s.MTm == 17) s.Mb = -80000000;
                    if (s.MTm == 23) s.Sa[pipeIdx] -= 100;
                    if (s.MTm >= 44 && s.MTm <= 60)
                    {
                        s.Sa[pipeIdx] += (s.MTm % 2 == 0) ? 200 : -200;
                    }
                    if (s.MTm >= 61 && s.MTm <= 77)
                    {
                        s.Sa[pipeIdx] += (s.MTm % 2 == 0) ? 400 : -400;
                    }
                    if (s.MTm >= 78 && s.MTm <= 94)
                    {
                        s.Sa[pipeIdx] += (s.MTm % 2 == 0) ? 600 : -600;
                    }
                    if (s.MTm >= 110)
                    {
                        s.Sb[pipeIdx] -= s.MZz;
                        s.MZz += 80;
                        if (s.MZz > 1600) s.MZz = 1600;
                    }
                    if (s.MTm == 160)
                    {
                        s.MType = 0;
                        s.MHp--;
                    }
                }
                else if (s.MxType == 10)
                {
                    s.Mc = 0;
                    s.Md = 0;
                    if (s.MTm <= 16) s.Ma += 240;
                    if (s.MTm == 16) s.Mb -= 1100;
                    if (s.MTm == 20) _audio.PlaySfx(SfxId.Kirra);
                    if (s.MTm >= 24)
                    {
                        s.Ma -= 2000;
                        s.MMuki = 0;
                    }
                    if (s.MTm >= 48)
                    {
                        s.MType = 0;
                        s.MHp--;
                    }
                }
                else
                {
                    s.Mc = 0;
                    s.Md = 0;
                    if (s.MTm <= 16 && s.MxType != 3) s.Mb += 240;
                    if (s.MTm <= 16 && s.MxType == 3) s.Ma += 240;
                    if (s.MTm == 19 && s.MxType == 2)
                    {
                        s.MHp = 0;
                        s.MType = 2000;
                        s.MTm = 0;
                        s.MMsgTm = 30;
                        s.MMsgType = 51;
                    }
                    if (s.MTm == 19 && s.MxType == 5)
                    {
                        s.MHp = 0;
                        s.MType = 2000;
                        s.MTm = 0;
                        s.MMsgTm = 30;
                        s.MMsgType = 52;
                    }
                    if (s.MTm == 20)
                    {
                        if (s.MxType == 6) s.Stc += 10;
                        else s.Stc++;
                        s.Mb = -80000000;
                        s.MxType = 0;
                        s.BlackX = 1;
                        s.BlackTm = 20;
                        s.StageRr = 0;
                        _audio.StopBgm();
                        CurrentBgm = BgmId.None;
                    }
                }
            }

            // Stage clear flagpole walk (main.cpp:1574-1599)
            if (s.MType == 300)
            {
                s.MKeyTm = 3;
                if (s.MTm <= 1) { s.Mc = 0; s.Md = 0; }
                if (s.MTm >= 2 && s.MTm <= 42) { s.Md = 600; s.MMuki = 1; }
                if (s.MTm > 43 && s.MTm <= 108) { s.Mc = 300; }
                if (s.MTm == 110) { s.Mb = -80000000; s.Mc = 0; }
                if (s.MTm == 250)
                {
                    s.Stb++;
                    s.Stc = 0;
                    s.ZxOn = 0;
                    s.Tyuukan = 0;
                    s.Mode = GameMode.Lives;
                    s.MainTimer = 0;
                    s.MType = 0;
                    return;
                }
            }

            // Castle clear / World clear (main.cpp:1601-1677)
            if (s.MType == 301 || s.MType == 302)
            {
                s.MKeyTm = 3;
                if (s.MTm <= 1) { s.Mc = 0; s.Md = 0; }
                if (s.MTm >= 2 && ((s.MType == 301 && s.MTm <= 102) || (s.MType == 302 && s.MTm <= 60)))
                {
                    const int scrollStep = 500;
                    s.Ma -= scrollStep;
                    s.Fx += scrollStep;
                    s.Fzx += scrollStep;
                }
                if (s.MTm >= 2 && s.MTm <= 100)
                {
                    s.Mc = 250;
                    s.MMuki = 1;
                }
                if (s.MTm == 200)
                {
                    _audio.PlaySfx(SfxId.AllClear);
                    if (s.MType == 301)
                    {
                        s.Na[s.NCo] = 117 * 29 * 100 - 1100;
                        s.Nb[s.NCo] = 4 * 29 * 100;
                        s.NType[s.NCo] = 101;
                        s.NCo = (s.NCo + 1) % GameConstants.NMax;

                        s.Na[s.NCo] = 115 * 29 * 100 - 1100;
                        s.Nb[s.NCo] = 6 * 29 * 100;
                        s.NType[s.NCo] = 102;
                        s.NCo = (s.NCo + 1) % GameConstants.NMax;
                    }
                    else
                    {
                        s.Na[s.NCo] = 132 * 29 * 100 - 1100;
                        s.Nb[s.NCo] = 4 * 29 * 100;
                        s.NType[s.NCo] = 101;
                        s.NCo = (s.NCo + 1) % GameConstants.NMax;

                        s.Na[s.NCo] = 130 * 29 * 100 - 1100;
                        s.Nb[s.NCo] = 6 * 29 * 100;
                        s.NType[s.NCo] = 102;
                        s.NCo = (s.NCo + 1) % GameConstants.NMax;
                    }
                }
                if (s.MTm == 440)
                {
                    if (s.MType == 301)
                    {
                        s.Ending = 1;
                        s.Mode = GameMode.Ending;
                        s.MainTimer = 0;
                    }
                    else
                    {
                        s.Sta++;
                        s.Stb = 1;
                        s.Stc = 0;
                        s.ZxOn = 0;
                        s.Tyuukan = 0;
                        s.Mode = GameMode.Lives;
                        s.MainTimer = 0;
                    }
                    s.MType = 0;
                    return;
                }
            }
        }

        // Integrate position & animation counter (main.cpp:1682-1694)
        if (s.MKeyTm >= 1) s.MKeyTm--;
        s.Ma += s.Mc;
        s.Mb += s.Md;
        s.MActP += s.Mc < 0 ? -s.Mc : s.Mc;

        if (s.MType <= 9 || s.MType == 200 || s.MType == 300 || s.MType == 301 || s.MType == 302)
        {
            s.Md += GameConstants.Gravity;
        }

        // Max speed caps (main.cpp:1697-1715)
        if (s.MType == 0)
        {
            if (s.Mc > GameConstants.MaxSpeed && s.Mc < GameConstants.MaxSpeed + 200) s.Mc = GameConstants.MaxSpeed;
            if (s.Mc > GameConstants.MaxSpeed + 200) s.Mc -= 200;
            if (s.Mc < -GameConstants.MaxSpeed && s.Mc > -GameConstants.MaxSpeed - 200) s.Mc = -GameConstants.MaxSpeed;
            if (s.Mc < -GameConstants.MaxSpeed - 200) s.Mc += 200;
            if (s.Md > GameConstants.MaxFallSpeed) s.Md = GameConstants.MaxFallSpeed;
        }

        // Ground friction (main.cpp:1718-1750)
        if (s.MZimen == 1 && s.ActAOn[0] != 3)
        {
            if (s.MType <= 9 || s.MType == 300 || s.MType == 301 || s.MType == 302)
            {
                int stop = s.MRZimen == 1 ? GameConstants.FrictionIceStop : GameConstants.FrictionNormalStop;
                int step = s.MRZimen == 1 ? GameConstants.FrictionIceStep : GameConstants.FrictionNormalStep;
                if (s.Mc >= -stop && s.Mc <= stop) s.Mc = 0;
                if (s.Mc >= stop) s.Mc -= step;
                if (s.Mc <= -stop) s.Mc += step;
            }
        }

        s.MZimen = 0;

        // Screen bounds (main.cpp:1755-1773)
        if (s.MType <= 9 && s.MHp >= 1)
        {
            if (s.Ma < 100) { s.Ma = 100; s.Mc = 0; }
            if (s.Ma + s.MNobia > GameConstants.FxMax) { s.Ma = GameConstants.FxMax - s.MNobia; s.Mc = 0; }
        }

        if (s.Mb >= GameConstants.CastleLavaDeathY && s.MHp >= 0 && s.StageColor == 4)
        {
            s.MHp = -2;
            s.MMsgTm = 30;
            s.MMsgType = 55;
        }
        if (s.Mb >= GameConstants.PitDeathY && s.MHp >= 0)
        {
            s.MHp = -2;
        }
    }

    private void UpdateCameraScroll()
    {
        GameState s = State;
        if (s.KScroll != 1 && s.KScroll != 2)
        {
            if (s.Ma > GameConstants.PlayerScrollMaxX && s.Fzx < s.ScrollX)
            {
                int diff = s.Ma - GameConstants.PlayerScrollMaxX;
                s.Ma = GameConstants.PlayerScrollMaxX;
                s.Fx += diff;
                s.Fzx += diff;
            }
        }
    }

    private void SpawnBrickDebris(int tx, int ty)
    {
        Eyobi(tx + 1200, ty + 1200, 300, -1000, 0, 160, 1000, 1000, 1, 120);
        Eyobi(tx + 1200, ty + 1200, -300, -1000, 0, 160, 1000, 1000, 1, 120);
        Eyobi(tx + 1200, ty + 1200, 240, -1400, 0, 160, 1000, 1000, 1, 120);
        Eyobi(tx + 1200, ty + 1200, -240, -1400, 0, 160, 1000, 1000, 1, 120);
    }

    public void Tyobi(int x, int y, int type)
    {
        GameState s = State;
        s.Ta[s.TCo] = x * GameConstants.Scale;
        s.Tb[s.TCo] = y * GameConstants.Scale;
        s.TType[s.TCo] = type;
        s.TCo++;
        if (s.TCo >= GameConstants.TMax) s.TCo = 0;
    }

    public void BrockBreak(int t)
    {
        State.Ta[t] = -800000;
    }

    public void Eyobi(int xa, int xb, int xc, int xd, int xe, int xf, int xnobia, int xnobib, int xgtype, int xtm)
    {
        GameState s = State;
        s.Ea[s.ECo] = xa;
        s.Eb[s.ECo] = xb;
        s.Ec[s.ECo] = xc;
        s.Ed[s.ECo] = xd;
        s.Ee[s.ECo] = xe;
        s.Ef[s.ECo] = xf;
        s.ENobia[s.ECo] = xnobia;
        s.ENobib[s.ECo] = xnobib;
        s.EgType[s.ECo] = xgtype;
        s.ETm[s.ECo] = xtm;
        s.ECo++;
        if (s.ECo >= GameConstants.EMax) s.ECo = 0;
    }

    /// <summary>
    /// Spawns an enemy or item matching ayobi() in C++ original source/main.cpp:10599-10696.
    /// </summary>
    public void Ayobi(int xa, int xb, int xc, int xd, int xnotm, int xtype, int xxtype)
    {
        GameState s = State;
        int rz = 0;
        for (int t1 = 0; t1 <= 1; t1++)
        {
            t1 = 2;
            if (s.Aa[s.ACo] >= -9000 && s.Aa[s.ACo] <= 30000)
            {
                t1 = 0;
            }
            rz++;

            if (rz <= GameConstants.AMax)
            {
                t1 = 3;
                int idx = s.ACo;
                s.Aa[idx] = xa;
                s.Ab[idx] = xb;
                s.Ac[idx] = xxtype > 100 ? xxtype : xc;
                s.Ad[idx] = xd;
                s.AType[idx] = xtype;
                if (xxtype >= 0 && xxtype <= 99100)
                {
                    s.AxType[idx] = xxtype;
                }
                s.ANotm[idx] = xnotm;
                if (s.Aa[idx] - s.Fx <= s.Ma + s.MNobia / 2) s.AMuki[idx] = 1;
                if (s.Aa[idx] - s.Fx > s.Ma + s.MNobia / 2) s.AMuki[idx] = 0;
                if (s.ABrockTm[idx] >= 1) s.AMuki[idx] = 1;
                if (s.ABrockTm[idx] == 20) s.AMuki[idx] = 0;

                if (xtype >= 0 && xtype < s.Anx.Length)
                {
                    s.ANobia[idx] = s.Anx[xtype];
                    s.ANobib[idx] = s.Any[xtype];
                }
                else
                {
                    s.ANobia[idx] = 0;
                    s.ANobib[idx] = 0;
                }

                // Original DxLib.h defined CheckSoundMem(s) as !s, so loaded SFX always played.
                if (xtype == 7)
                {
                    _audio.PlaySfx(SfxId.Kirra);
                }
                if (xtype == 10)
                {
                    _audio.PlaySfx(SfxId.TekiFire);
                }

                s.AZimenType[idx] = 1;

                if (xtype == 87)
                {
                    s.ATm[idx] = Rand(179) - 90;
                }

                s.ACo++;
                if (s.ACo >= GameConstants.AMax - 1)
                {
                    s.ACo = 0;
                }
            }
        }
    }
}

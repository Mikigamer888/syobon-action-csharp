using System;

namespace Syobon.Core;

/// <summary>
/// Complete deterministic simulation state mirroring main.h globals.
/// </summary>
public sealed class GameState
{
    public GameMode Mode = GameMode.Title;
    public int MainTimer;                          // maintm

    // Stage selection & flags
    public int StageColor = 1;                     // stagecolor
    public int Sta = 1;
    public int Stb = 4;
    public int Stc;
    public int Fast = 1;
    public int Trap = 1;
    public int Tyuukan;                            // midpoint checkpoint flag
    public int Ending;
    public int Over;
    public int StageOnOff;
    public int StagePoint;
    public int StageRr;
    public int ZxOn;

    // Player
    public int MainMsgType;
    public int Ma;
    public int Mb;
    public int MNobia = GameConstants.PlayerWidth;
    public int MNobib = GameConstants.PlayerHeight;
    public int MHp = 1;
    public int Mc;
    public int Md;
    public int MActType;
    public int AtkOn;
    public int AtkTm;
    public int MActSok;
    public int MSStar;
    public int Nokori = 3;
    public int MActP;
    public int MAct;
    public int MType;
    public int MxType;
    public int MTm;
    public int MZz;
    public int MZimen;
    public int MRZimen;
    public int MKasok;
    public int MMuki = 1;
    public int MMukiTm;
    public int MJumpTm;
    public int MKeyTm;
    public int MClearTm;
    public int MMutekiTm;
    public int MMutekiOn;
    public int MzTm;
    public int MzType;
    public readonly int[] ActAOn = new int[7];
    public int MMsgTm;
    public int MMsgType;
    public int KeyTm;

    // Camera / Scroll
    public int Fx;
    public int Fy;
    public int Fzx;
    public int Fzy;
    public int Fma;
    public int Fmb;
    public int ScrollX = GameConstants.DefaultScrollMaxX;
    public int ScrollY;
    public int KScroll;
    public int BlackTm = 1;
    public int BlackX;

    // Ground / Pipes / Traps / Goal / Checkpoint (smax = 31)
    public int SCo;
    public readonly int[] Sa = new int[GameConstants.SMax];
    public readonly int[] Sb = new int[GameConstants.SMax];
    public readonly int[] Sc = new int[GameConstants.SMax];
    public readonly int[] Sd = new int[GameConstants.SMax];
    public readonly int[] SType = new int[GameConstants.SMax];
    public readonly int[] SxType = new int[GameConstants.SMax];
    public readonly int[] Sr = new int[GameConstants.SMax];
    public readonly int[] SgType = new int[GameConstants.SMax];

    // Blocks (tmax = 641)
    public int TCo;
    public readonly int[] Ta = new int[GameConstants.TMax];
    public readonly int[] Tb = new int[GameConstants.TMax];
    public readonly int[] Tc = new int[GameConstants.TMax];
    public readonly int[] Td = new int[GameConstants.TMax];
    public readonly int[] THp = new int[GameConstants.TMax];
    public readonly int[] TType = new int[GameConstants.TMax];
    public readonly int[] TItem = new int[GameConstants.TMax];
    public readonly int[] TxType = new int[GameConstants.TMax];

    // Effects (emax = 201)
    public int ECo;
    public readonly int[] Ea = new int[GameConstants.EMax];
    public readonly int[] Eb = new int[GameConstants.EMax];
    public readonly int[] ENobia = new int[GameConstants.EMax];
    public readonly int[] ENobib = new int[GameConstants.EMax];
    public readonly int[] Ec = new int[GameConstants.EMax];
    public readonly int[] Ed = new int[GameConstants.EMax];
    public readonly int[] Ee = new int[GameConstants.EMax];
    public readonly int[] Ef = new int[GameConstants.EMax];
    public readonly int[] ETm = new int[GameConstants.EMax];
    public readonly int[] EgType = new int[GameConstants.EMax];

    // Enemies & Items (amax = 24)
    public int ACo;
    public readonly int[] Aa = new int[GameConstants.AMax];
    public readonly int[] Ab = new int[GameConstants.AMax];
    public readonly int[] ANobia = new int[GameConstants.AMax];
    public readonly int[] ANobib = new int[GameConstants.AMax];
    public readonly int[] Ac = new int[GameConstants.AMax];
    public readonly int[] Ad = new int[GameConstants.AMax];
    public readonly int[] Ae = new int[GameConstants.AMax];
    public readonly int[] Af = new int[GameConstants.AMax];
    public readonly int[] ABrockTm = new int[GameConstants.AMax];
    public readonly int[] AActA = new int[GameConstants.AMax];
    public readonly int[] AActB = new int[GameConstants.AMax];
    public readonly int[] AZimenType = new int[GameConstants.AMax];
    public readonly int[] AxZimen = new int[GameConstants.AMax];
    public readonly int[] AType = new int[GameConstants.AMax];
    public readonly int[] AxType = new int[GameConstants.AMax];
    public readonly int[] AMuki = new int[GameConstants.AMax];
    public readonly int[] AHp = new int[GameConstants.AMax];
    public readonly int[] ANotm = new int[GameConstants.AMax];
    public readonly int[] ATm = new int[GameConstants.AMax];
    public readonly int[] A2Tm = new int[GameConstants.AMax];
    public readonly int[] AMsgTm = new int[GameConstants.AMax];
    public readonly int[] AMsgType = new int[GameConstants.AMax];
    public readonly int[] Anx = new int[160];
    public readonly int[] Any = new int[160];

    // Enemy spawners (bmax = 81)
    public int BCo;
    public readonly int[] Ba = new int[GameConstants.BMax];
    public readonly int[] Bb = new int[GameConstants.BMax];
    public readonly int[] BTm = new int[GameConstants.BMax];
    public readonly int[] BType = new int[GameConstants.BMax];
    public readonly int[] BxType = new int[GameConstants.BMax];
    public readonly int[] Bz = new int[GameConstants.BMax];

    // Background scenery (nmax = 41)
    public int NCo;
    public readonly int[] Na = new int[GameConstants.NMax];
    public readonly int[] Nb = new int[GameConstants.NMax];
    public readonly int[] Nc = new int[GameConstants.NMax];
    public readonly int[] Nd = new int[GameConstants.NMax];
    public readonly int[] NType = new int[GameConstants.NMax];
    public readonly int[] Ne = new int[GameConstants.NMax];
    public readonly int[] Nf = new int[GameConstants.NMax];
    public readonly int[] Ng = new int[GameConstants.NMax];
    public readonly int[] Nx = new int[GameConstants.NMax];

    // Lifts (srmax = 21)
    public int SrCo;
    public readonly int[] Sra = new int[GameConstants.SrMax];
    public readonly int[] Srb = new int[GameConstants.SrMax];
    public readonly int[] Src = new int[GameConstants.SrMax];
    public readonly int[] Srd = new int[GameConstants.SrMax];
    public readonly int[] Sre = new int[GameConstants.SrMax];
    public readonly int[] Srf = new int[GameConstants.SrMax];
    public readonly int[] SrType = new int[GameConstants.SrMax];
    public readonly int[] SrGType = new int[GameConstants.SrMax];
    public readonly int[] SrActType = new int[GameConstants.SrMax];
    public readonly int[] SrSp = new int[GameConstants.SrMax];
    public readonly int[] SrMuki = new int[GameConstants.SrMax];
    public readonly int[] SrOn = new int[GameConstants.SrMax];
    public readonly int[] SrEe = new int[GameConstants.SrMax];
    public readonly int[] SrSok = new int[GameConstants.SrMax];
    public readonly int[] SrMoveP = new int[GameConstants.SrMax];
    public readonly int[] SrMove = new int[GameConstants.SrMax];

    // Stage tile grid (17 x 2001)
    public readonly byte[,] StageDate = new byte[GameConstants.StageRows, GameConstants.StageCols];

    // Message block state (non-blocking replacement for WaitKey at tmsgtm == 15)
    public int TMsgTm;
    public int TMsgType;
    public int TMsgX;
    public int TMsgY;
    public int TMsgNobiX;
    public int TMsgNobiY;
    public int TMsg;
    public bool WaitingForMessageKey;

    // Scratch arrays matching main.h
    public readonly int[] Xx = new int[91];
    public readonly double[] Xd = new double[11];
    public readonly string[] Xs = new string[31];

    public const double Pai = 3.1415926535;

    public GameState()
    {
        for (int i = 0; i < Xs.Length; i++)
        {
            Xs[i] = string.Empty;
        }
    }

    public void ClearStageArrays()
    {
        for (int t = 0; t < GameConstants.SMax; t++)
        {
            Sa[t] = -9000000;
            Sb[t] = 1;
            Sc[t] = 1;
            Sd[t] = 1;
            SgType[t] = 0;
            SType[t] = 0;
            SxType[t] = 0;
            Sr[t] = 0;
        }

        for (int t = 0; t < GameConstants.TMax; t++)
        {
            Ta[t] = -9000000;
            Tb[t] = 1;
            Tc[t] = 1;
            Td[t] = 1;
            THp[t] = 0;
            TType[t] = 0;
            TItem[t] = 0;
            TxType[t] = 0;
        }

        for (int t = 0; t < GameConstants.SrMax; t++)
        {
            Sra[t] = -9000000;
            Srb[t] = 1;
            Src[t] = 1;
            Srd[t] = 1;
            Sre[t] = 0;
            Srf[t] = 0;
            SrType[t] = 0;
            SrGType[t] = 0;
            SrActType[t] = 0;
            SrMuki[t] = 0;
            SrOn[t] = 0;
            SrEe[t] = 0;
            SrSok[t] = 0;
            SrMove[t] = 0;
            SrMoveP[t] = 0;
            SrSp[t] = 0;
        }

        for (int t = 0; t < GameConstants.AMax; t++)
        {
            Aa[t] = -9000000;
            Ab[t] = 1;
            Ac[t] = 0;
            Ad[t] = 1;
            Ae[t] = 0;
            Af[t] = 0;
            AActA[t] = 0;
            AActB[t] = 0;
            AZimenType[t] = 0;
            AxZimen[t] = 0;
            AType[t] = 0;
            AxType[t] = 0;
            AMuki[t] = 0;
            AHp[t] = 0;
            ANotm[t] = 0;
            ANobia[t] = 0;
            ANobib[t] = 0;
            ATm[t] = 0;
            A2Tm[t] = 0;
            ABrockTm[t] = 0;
            AMsgTm[t] = 0;
            AMsgType[t] = 0;
        }

        for (int t = 0; t < GameConstants.BMax; t++)
        {
            Ba[t] = -9000000;
            Bb[t] = 1;
            Bz[t] = 1;
            BTm[t] = 0;
            BType[t] = 0;
            BxType[t] = 0;
        }

        for (int t = 0; t < GameConstants.EMax; t++)
        {
            Ea[t] = -9000000;
            Eb[t] = 1;
            Ec[t] = 1;
            Ed[t] = 1;
            Ee[t] = 0;
            Ef[t] = 0;
            ENobia[t] = 0;
            ENobib[t] = 0;
            EgType[t] = 0;
            ETm[t] = 0;
        }

        for (int t = 0; t < GameConstants.NMax; t++)
        {
            Na[t] = -9000000;
            Nb[t] = 1;
            Nc[t] = 1;
            Nd[t] = 1;
            Ng[t] = 0;
            NType[t] = 0;
            // Preserve Ne[t]/Nf[t] loaded from sprite sheet dimensions (loadg.cpp:190-200).
        }

        Array.Clear(StageDate, 0, StageDate.Length);
        SCo = 0;
        TCo = 0;
        ACo = 0;
        BCo = 0;
        ECo = 0;
        NCo = 0;
        SrCo = 0;
    }
}

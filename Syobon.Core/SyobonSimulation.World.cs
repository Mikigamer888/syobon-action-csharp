namespace Syobon.Core;

public sealed partial class SyobonSimulation
{
    /// <summary>
    /// Ground, pipes, falling traps, invisible stage triggers, lava bubbles, goal pole, checkpoint.
    /// Mapped line-for-line from main.cpp:2406-2797.
    /// </summary>
    private void UpdateSceneryAndGroundCollisions()
    {
        GameState s = State;
        for (int t = 0; t < GameConstants.SMax; t++)
        {
            int sx = s.Sa[t] - s.Fx;
            int sy = s.Sb[t] - s.Fy;
            if (sx + s.Sc[t] < -12000 || sx > GameConstants.FxMax)
            {
                continue;
            }

            const int x0 = 200;
            const int x1 = 2400;
            const int x2 = 1000;
            int crushed = 0;
            int st = s.SType[t];

            if ((st <= 99 || st == 200) && s.MType < 10)
            {
                // Falling ceiling/trap blocks (main.cpp:2419-2483)
                if (st == 51)
                {
                    if (s.Ma + s.MNobia > sx + x0 + 3000
                        && s.Ma < sx + s.Sc[t] - x0
                        && s.Mb + s.MNobib > sy + 3000
                        && s.SgType[t] == 0
                        && s.SxType[t] == 0)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = 0;
                    }
                    if (s.Ma + s.MNobia > sx + x0 + 1000
                        && s.Ma < sx + s.Sc[t] - x0
                        && s.Mb + s.MNobib > sy + 3000
                        && s.SgType[t] == 0
                        && s.SxType[t] == 10)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = 0;
                    }
                    if (s.SxType[t] == 1 && s.Sb[27] >= 25000 && s.Sa[27] > s.Ma + s.MNobia && t != 27 && s.SgType[t] == 0)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = 0;
                    }
                    if (s.SxType[t] == 2 && s.Sb[28] >= 48000 && t != 28 && s.SgType[t] == 0 && s.MHp >= 1)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = 0;
                    }
                    if (((s.SxType[t] == 3 && s.Mb >= 30000) || (s.SxType[t] == 4 && s.Mb >= 25000))
                        && s.SgType[t] == 0 && s.MHp >= 1
                        && s.Ma + s.MNobia > sx + x0 + 3000 - 300
                        && s.Ma < sx + s.Sc[t] - x0)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = s.SxType[t] == 4 ? 100 : 0;
                    }

                    if (s.SgType[t] == 1 && s.Sb[t] <= GameConstants.FyMax + 18000)
                    {
                        s.Sr[t] += 120;
                        if (s.Sr[t] >= 1600) s.Sr[t] = 1600;
                        s.Sb[t] += s.Sr[t];
                        sy = s.Sb[t] - s.Fy;
                        if (s.Ma + s.MNobia > sx + x0
                            && s.Ma < sx + s.Sc[t] - x0
                            && s.Mb + s.MNobib > sy
                            && s.Mb < sy + s.Sd[t] + x0)
                        {
                            s.MHp--;
                            crushed = 1;
                        }
                    }
                }

                // Falling ground blocks (main.cpp:2485-2502)
                if (st == 52)
                {
                    if (s.SgType[t] == 0
                        && s.Ma + s.MNobia > sx + x0 + 2000
                        && s.Ma < sx + s.Sc[t] - x0 - 2500
                        && s.Mb + s.MNobib > sy - 3000)
                    {
                        s.SgType[t] = 1;
                        s.Sr[t] = 0;
                    }
                    if (s.SgType[t] == 1)
                    {
                        s.Sr[t] += 120;
                        if (s.Sr[t] >= 1600) s.Sr[t] = 1600;
                        s.Sb[t] += s.Sr[t];
                    }
                }

                // Solid collision (main.cpp:2504-2541)
                if (crushed == 0)
                {
                    if (s.Ma + s.MNobia > sx + x0
                        && s.Ma < sx + s.Sc[t] - x0
                        && s.Mb + s.MNobib > sy
                        && s.Mb + s.MNobib < sy + x1
                        && s.Md >= -100)
                    {
                        s.Mb = s.Sb[t] - s.Fy - s.MNobib + 100;
                        s.Md = 0;
                        s.MZimen = 1;
                    }
                    if (s.Ma + s.MNobia > sx - x0
                        && s.Ma < sx + x2
                        && s.Mb + s.MNobib > sy + x1 * 3 / 4
                        && s.Mb < sy + s.Sd[t] - x2)
                    {
                        s.Ma = sx - x0 - s.MNobia;
                        s.Mc = 0;
                    }
                    if (s.Ma + s.MNobia > sx + s.Sc[t] - x0
                        && s.Ma < sx + s.Sc[t] + x0
                        && s.Mb + s.MNobib > sy + x1 * 3 / 4
                        && s.Mb < sy + s.Sd[t] - x2)
                    {
                        s.Ma = sx + s.Sc[t] + x0;
                        s.Mc = 0;
                    }
                    if (s.Ma + s.MNobia > sx + x0 * 2
                        && s.Ma < sx + s.Sc[t] - x0 * 2
                        && s.Mb > sy + s.Sd[t] - x1
                        && s.Mb < sy + s.Sd[t] + x0)
                    {
                        s.Mb = sy + s.Sd[t] + x0;
                        if (s.Md < 0) s.Md = -s.Md * 2 / 3;
                    }
                }

                // Vertical enterable pipe (main.cpp:2544-2588)
                if (st == 50)
                {
                    if (s.Ma + s.MNobia > sx + 2800
                        && s.Ma < sx + s.Sc[t] - 3000
                        && s.Mb + s.MNobib > sy - 1000
                        && s.Mb + s.MNobib < sy + x1 + 3000
                        && s.MZimen == 1
                        && s.ActAOn[3] == 1
                        && s.MType == 0)
                    {
                        int xt = s.SxType[t];
                        if (xt == 0 || xt == 1 || xt == 2 || xt == 5 || xt == 6)
                        {
                            s.MType = 100;
                            s.MTm = 0;
                            _audio.PlaySfx(SfxId.Dokan);
                            s.MxType = xt;
                        }
                    }
                }

                // Horizontal enterable pipe (main.cpp:2591-2616)
                if (st == 40)
                {
                    if (s.Ma + s.MNobia > sx - 300
                        && s.Ma < sx + s.Sc[t] - 1000
                        && s.Mb > sy + 1000
                        && s.Mb + s.MNobib < sy + x1 + 4000
                        && s.MZimen == 1
                        && s.ActAOn[4] == 1
                        && s.MType == 0)
                    {
                        int xt = s.SxType[t];
                        if (xt == 0)
                        {
                            s.MTm = 0;
                            _audio.PlaySfx(SfxId.Dokan);
                            s.MType = 100;
                            s.MxType = 10;
                        }
                        else if (xt == 2)
                        {
                            s.MxType = 3;
                            s.MTm = 0;
                            _audio.PlaySfx(SfxId.Dokan);
                            s.MType = 100;
                        }
                        else if (xt == 6)
                        {
                            s.MType = 3;
                            s.MTm = 0;
                            _audio.PlaySfx(SfxId.Dokan);
                            s.MxType = 6;
                        }
                    }
                }
            }
            else
            {
                // Invisible triggers, goal pole, midpoint, lava bubble spawner (main.cpp:2620-2794)
                if (s.Ma + s.MNobia > sx + x0
                    && s.Ma < sx + s.Sc[t] - x0
                    && s.Mb + s.MNobib > sy
                    && s.Mb < sy + s.Sd[t] + x0)
                {
                    if (st == 100)
                    {
                        if (s.SxType[t] == 0 || (s.SxType[t] == 1 && s.TType[1] != 3))
                        {
                            Ayobi(s.Sa[t] + 1000, 32000, 0, 0, 0, 3, 0);
                            s.Sa[t] = -800000000;
                            _audio.PlaySfx(SfxId.Kirra);
                        }
                    }
                    else if (st == 101)
                    {
                        Ayobi(s.Sa[t] + 6000, -4000, 0, 0, 0, 3, 1);
                        s.Sa[t] = -800000000;
                        _audio.PlaySfx(SfxId.Kirra);
                    }
                    else if (st == 102)
                    {
                        int xt = s.SxType[t];
                        if (xt == 0)
                        {
                            for (int t3 = 0; t3 <= 3; t3++)
                            {
                                Ayobi(s.Sa[t] + t3 * 3000, -3000, 0, 0, 0, 0, 0);
                            }
                        }
                        if (xt == 1 && s.Mb >= 16000)
                        {
                            Ayobi(s.Sa[t] + 1500, 44000, 0, -2000, 0, 4, 0);
                        }
                        else if (xt == 2)
                        {
                            Ayobi(s.Sa[t] + 4500, 30000, 0, -1600, 0, 5, 0);
                            _audio.PlaySfx(SfxId.Kirra);
                            s.SxType[t] = 3;
                            s.Sa[t] -= 12000;
                        }
                        else if (xt == 3)
                        {
                            s.Sa[t] += 12000;
                            s.SxType[t] = 4;
                        }
                        else if (xt == 4)
                        {
                            Ayobi(s.Sa[t] + 4500, 30000, 0, -1600, 0, 5, 0);
                            _audio.PlaySfx(SfxId.Kirra);
                            s.SxType[t] = 0;
                        }
                        else if (xt == 7)
                        {
                            s.MainMsgType = 1;
                        }
                        else if (xt == 8)
                        {
                            Ayobi(s.Sa[t] - 8000, 26000, 0, -1600, 0, 5, 0);
                            _audio.PlaySfx(SfxId.Kirra);
                        }
                        else if (xt == 9)
                        {
                            for (int t3 = 0; t3 <= 2; t3++)
                            {
                                Ayobi(s.Sa[t] + t3 * 3000 + 3000, 48000, 0, -6000, 0, 3, 0);
                            }
                        }
                        if (xt == 10)
                        {
                            s.Sa[t] -= 5 * 30 * 100;
                            s.SType[t] = 101;
                        }
                        if (xt == 12)
                        {
                            for (int t3 = 1; t3 <= 3; t3++)
                            {
                                Ayobi(s.Sa[t] + t3 * 3000 - 1000, 40000, 0, -2600, 0, 9, 0);
                            }
                        }
                        if (xt == 20)
                        {
                            s.ScrollX = 0;
                        }
                        if (xt == 30)
                        {
                            s.Sa[t] = -80000000;
                            s.Md = 0;
                            _audio.StopBgm();
                            CurrentBgm = BgmId.None;
                            s.MType = 302;
                            s.MTm = 0;
                            _audio.PlaySfx(SfxId.Stage4Clear);
                        }

                        if (xt != 3 && xt != 4 && xt != 10)
                        {
                            s.Sa[t] = -800000000;
                        }
                    }
                    else if (st == 103)
                    {
                        if (s.SxType[t] == 0)
                        {
                            s.AMsgTm[s.ACo] = 10;
                            s.AMsgType[s.ACo] = 50;
                            Ayobi(s.Sa[t] + 9000, s.Sb[t] + 2000, 0, 0, 0, 79, 0);
                            s.Sa[t] = -800000000;
                        }
                        if (s.SxType[t] == 1 && s.TType[6] <= 6)
                        {
                            s.AMsgTm[s.ACo] = 10;
                            s.AMsgType[s.ACo] = 50;
                            Ayobi(s.Sa[t] - 12000, s.Sb[t] + 2000, 0, 0, 0, 79, 0);
                            s.Sa[t] = -800000000;
                            s.TxType[9] = 500;
                        }
                    }
                    else if (st == 104 && s.SxType[t] == 0)
                    {
                        for (int i = 0; i <= 4; i++)
                        {
                            Ayobi(s.Sa[t] + 12000, s.Sb[t] + 5000, 0, 0, 0, 79, i);
                        }
                        s.Sa[t] = -800000000;
                    }
                    else if (st == 105 && s.MZimen == 0 && s.Md >= 0)
                    {
                        s.Ta[1] -= 1000;
                        s.Ta[2] += 1000;
                        s.SxType[t]++;
                        if (s.SxType[t] >= 3) s.Sa[t] = -8000000;
                    }
                    else if (st == 300 && s.MType == 0 && s.Mb < sy + s.Sd[t] + x0 - 3000 && s.MHp >= 1)
                    {
                        _audio.StopBgm();
                        CurrentBgm = BgmId.None;
                        s.MType = 300;
                        s.MTm = 0;
                        s.Ma = s.Sa[t] - s.Fx - 2000;
                        _audio.PlaySfx(SfxId.Goal);
                    }
                    else if (st == 500 && s.MType == 0 && s.MHp >= 1)
                    {
                        s.Tyuukan += 1;
                        s.Sa[t] = -80000000;
                    }
                }

                if (st == 180)
                {
                    s.Sr[t]++;
                    if (s.Sr[t] >= s.SgType[t])
                    {
                        s.Sr[t] = 0;
                        Ayobi(s.Sa[t], 30000, Rand(600) - 300, -1600 - Rand(900), 0, 84, 0);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Moving, falling, crumbling, conveyor, and trampoline lifts (main.cpp:2805-3065).
    /// </summary>
    private void UpdateLifts()
    {
        GameState s = State;
        for (int t = 0; t < GameConstants.SrMax; t++)
        {
            int x10 = s.Sra[t];
            int x11 = s.Srb[t];
            int x12 = s.Src[t];
            int x8 = x10 - s.Fx;
            int x9 = x11 - s.Fy;

            if (x8 + x12 < -12010 || x8 > GameConstants.FxMax + 12100)
            {
                continue;
            }

            const int x0 = 500;
            int x1 = 1200;
            if (s.Md >= 100) x1 = 900 + s.Md;
            if (s.Md > x1) x1 = s.Md + 100;

            s.Srb[t] += s.Sre[t];
            s.Sre[t] += s.Srf[t];

            switch (s.SrActType[t])
            {
                case 1:
                    if (s.SrOn[t] == 1) s.Srf[t] = 60;
                    break;
                case 5:
                    s.SrMuki[t] = s.SrMove[t] == 0 ? 0 : 1;
                    if (s.Srb[t] - s.Fy < -2100) s.Srb[t] = GameConstants.FyMax + s.Fy + s.ScrollY + 2000;
                    if (s.Srb[t] - s.Fy > GameConstants.FyMax + s.ScrollY + 2000) s.Srb[t] = -2100 + s.Fy;
                    break;
                case 6:
                    if (s.SrOn[t] == 1) s.Srf[t] = 40;
                    break;
            }

            if (!(s.MzTm >= 1 && s.MzType == 1 && s.ActAOn[3] == 1) && s.MHp >= 1)
            {
                if (s.Ma + s.MNobia > x8 + x0
                    && s.Ma < x8 + x12 - x0
                    && s.Mb + s.MNobib > x9
                    && s.Mb + s.MNobib < x9 + x1
                    && s.Md >= -100)
                {
                    s.Mb = x9 - s.MNobib + 100;
                    if (s.SrType[t] == 1)
                    {
                        s.Sre[10] = 900;
                        s.Sre[11] = 900;
                    }

                    if (s.SrSp[t] != 12)
                    {
                        s.MZimen = 1;
                        s.Md = 0;
                    }
                    else
                    {
                        s.Md = -800;
                    }

                    if (s.SrActType[t] == 1 && s.SrOn[t] == 0) s.SrOn[t] = 1;
                    if ((s.SrActType[t] == 1 && s.SrOn[t] == 1) || s.SrActType[t] == 3 || s.SrActType[t] == 5)
                    {
                        s.Mb += s.Sre[t];
                    }

                    if (s.SrActType[t] == 7)
                    {
                        if (s.ActAOn[2] != 1)
                        {
                            s.Md = -600;
                            s.Mb -= 810;
                        }
                        else
                        {
                            s.Mb -= 400;
                            s.Md = -1400;
                            s.MJumpTm = 10;
                        }
                    }

                    if (s.SrSp[t] == 1)
                    {
                        _audio.PlaySfx(SfxId.BrockBreak);
                        Eyobi(s.Sra[t] + 200, s.Srb[t] - 1000, -240, -1400, 0, 160, 4500, 4500, 2, 120);
                        Eyobi(s.Sra[t] + 4300, s.Srb[t] - 1000, 240, -1400, 0, 160, 4500, 4500, 3, 120);
                        s.Sra[t] = -70000000;
                    }
                    else if (s.SrSp[t] == 2)
                    {
                        s.Mc = -2400;
                        s.SrMove[t]++;
                        if (s.SrMove[t] >= 100)
                        {
                            s.MHp = 0;
                            s.MMsgType = 53;
                            s.MMsgTm = 30;
                            s.SrMove[t] = -5000;
                        }
                    }
                    else if (s.SrSp[t] == 3)
                    {
                        s.Mc = 2400;
                        s.SrMove[t]++;
                        if (s.SrMove[t] >= 100)
                        {
                            s.MHp = 0;
                            s.MMsgType = 53;
                            s.MMsgTm = 30;
                            s.SrMove[t] = -5000;
                        }
                    }
                }

                if ((s.SrSp[t] == 2 || s.SrSp[t] == 3) && s.Mc != -2400 && s.SrMove[t] > 0)
                {
                    s.SrMove[t]--;
                }

                if (s.SrSp[t] == 11)
                {
                    if (s.Ma + s.MNobia > x8 + x0 - 2000 && s.Ma < x8 + x12 - x0)
                    {
                        s.SrOn[t] = 1;
                    }
                    if (s.SrOn[t] == 1)
                    {
                        s.Srf[t] = 60;
                        s.Srb[t] += s.Sre[t];
                    }
                }

                if (s.Ma + s.MNobia > x8 + x0 && s.Ma < x8 + x12 - x0
                    && s.Mb > x9 - x1 / 2 && s.Mb < x9 + x1 / 2
                    && s.SrType[t] == 2)
                {
                    if (s.Md < 0) s.Md = -s.Md;
                    s.Mb += 110;
                    if (s.MMutekiTm <= 0) s.MHp -= 1;
                    if (s.MMutekiOn != 1) s.MMutekiTm = 40;
                }

                if (s.SrActType[t] == 6 && s.Ma + s.MNobia > x8 + x0 && s.Ma < x8 + x12 - x0)
                {
                    s.SrOn[t] = 1;
                }
            }

            if (s.SrActType[t] == 2 || s.SrActType[t] == 4)
            {
                s.Sra[t] += s.SrMuki[t] == 0 ? -s.SrSok[t] : s.SrSok[t];
            }
            if (s.SrActType[t] == 3 || s.SrActType[t] == 5)
            {
                s.Srb[t] += s.SrMuki[t] == 0 ? -s.SrSok[t] : s.SrSok[t];
            }

            // Apply lifts to enemies (main.cpp:3049-3062)
            for (int tt = 0; tt < GameConstants.AMax; tt++)
            {
                if (s.AZimenType[tt] == 1)
                {
                    if (s.Aa[tt] + s.ANobia[tt] - s.Fx > x8 + x0
                        && s.Aa[tt] - s.Fx < x8 + x12 - x0
                        && s.Ab[tt] + s.ANobib[tt] > x11 - 100
                        && s.Ab[tt] + s.ANobib[tt] < x11 + x1 + 500
                        && s.Ad[tt] >= -100)
                    {
                        s.Ab[tt] = x9 - s.ANobib[tt] + 100;
                        s.Ad[tt] = 0;
                        s.AxZimen[tt] = 1;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Particles and temporary graphic effects (main.cpp:3068-3087).
    /// </summary>
    private void UpdateEffects()
    {
        GameState s = State;
        for (int t = 0; t < GameConstants.EMax; t++)
        {
            int x0 = s.Ea[t] - s.Fx;
            int x1 = s.Eb[t] - s.Fy;
            int x2 = s.ENobia[t] / 100;
            int x3 = s.ENobib[t] / 100;
            if (s.ETm[t] >= 0) s.ETm[t]--;

            if (x0 + x2 * 100 >= -10 && x1 <= GameConstants.FxMax
                && x1 + x3 * 100 >= -8010 && x3 <= GameConstants.FyMax
                && s.ETm[t] >= 0)
            {
                s.Ea[t] += s.Ec[t];
                s.Eb[t] += s.Ed[t];
                s.Ec[t] += s.Ee[t];
                s.Ed[t] += s.Ef[t];
            }
            else
            {
                s.Ea[t] = -9000000;
            }
        }
    }
}

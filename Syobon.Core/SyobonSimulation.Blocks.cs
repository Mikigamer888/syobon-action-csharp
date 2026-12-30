namespace Syobon.Core;

public sealed partial class SyobonSimulation
{
    /// <summary>
    /// Full block collision and special block trigger logic mapped from main.cpp:1777-2403.
    /// </summary>
    private void UpdateBlockCollisions()
    {
        GameState s = State;
        s.Xx[15] = 0;

        for (int t = 0; t < GameConstants.TMax; t++)
        {
            const int x0 = 200;
            const int x1 = 3000;
            const int x2 = 1000;
            const int x3 = 3000;
            int bx = s.Ta[t] - s.Fx;
            int by = s.Tb[t] - s.Fy;

            if (bx + x1 < -10 - x3 || bx > GameConstants.FxMax + 12000 + x3)
            {
                continue;
            }

            if (s.MType != 200 && s.MType != 1 && s.MType != 2)
            {
                int tt = s.TType[t];
                int hitBottom = 0;

                if (tt < 1000 && tt != 800 && tt != 140 && tt != 141)
                {
                    // Top landing (main.cpp:1795-1892)
                    if (s.MzType != 1 && tt != 7 && tt != 110 && tt != 114)
                    {
                        if (s.Ma + s.MNobia > bx + x0 * 2 + 100
                            && s.Ma < bx + x1 - x0 * 2 - 100
                            && s.Mb + s.MNobib > by
                            && s.Mb + s.MNobib < by + x1
                            && s.Md >= -100)
                        {
                            if (tt != 115 && tt != 400 && tt != 117 && tt != 118 && tt != 120)
                            {
                                s.Mb = by - s.MNobib + 100;
                                s.Md = 0;
                                s.MZimen = 1;
                            }
                            else if (tt == 115)
                            {
                                // Fragile block collapses when stood on
                                _audio.PlaySfx(SfxId.BrockBreak);
                                SpawnBrickDebris(s.Ta[t], s.Tb[t]);
                                BrockBreak(t);
                            }
                            else if (tt == 400)
                            {
                                // P-switch converts all non-hidden blocks into coins
                                s.Md = 0;
                                s.Ta[t] = -8000000;
                                _audio.PlaySfx(SfxId.PSwitch);
                                for (int i = 0; i < GameConstants.TMax; i++)
                                {
                                    if (s.TType[i] != 7)
                                    {
                                        s.TType[i] = 800;
                                    }
                                }
                                _audio.StopBgm();
                                CurrentBgm = BgmId.None;
                            }
                            else if (tt == 117)
                            {
                                // Warp note block
                                _audio.PlaySfx(SfxId.JumpBlock);
                                s.Md = -1500;
                                s.MType = 2;
                                s.MTm = 0;
                                if (s.TxType[t] >= 2 && s.MType == 2)
                                {
                                    s.MType = 0;
                                    s.Md = -1600;
                                    s.TxType[t] = 3;
                                }
                                if (s.TxType[t] == 0)
                                {
                                    s.TxType[t] = 1;
                                }
                            }
                            else if (tt == 120)
                            {
                                // Killer spring launches player off-screen
                                s.Md = -2400;
                                s.MType = 3;
                                s.MTm = 0;
                            }
                        }
                    }

                    // Order swap between bottom & side collisions (main.cpp:1896-2048)
                    if (!(s.MzTm >= 1 && s.MzType == 1))
                    {
                        int bottomPass = 0;
                        int sidePass = 1;
                        if (s.MZimen == 1 || s.MJumpTm >= 10)
                        {
                            bottomPass = 3;
                            sidePass = 0;
                        }

                        for (int pass = 0; pass <= 1; pass++)
                        {
                            // Bottom head-bump
                            if (pass == bottomPass && s.MType != 100 && s.TType[t] != 117)
                            {
                                if (s.Ma + s.MNobia > bx + x0 * 2 + 800
                                    && s.Ma < bx + x1 - x0 * 2 - 800
                                    && s.Mb > by - x0 * 2
                                    && s.Mb < by + x1 - x0 * 2
                                    && s.Md <= 0)
                                {
                                    hitBottom = 1;
                                    s.Mb = by + x1 + x0;
                                    if (s.Md < 0) s.Md = -s.Md * 2 / 3;

                                    if (s.TType[t] == 1 && s.MZimen == 0)
                                    {
                                        _audio.PlaySfx(SfxId.BrockBreak);
                                        SpawnBrickDebris(s.Ta[t], s.Tb[t]);
                                        BrockBreak(t);
                                    }
                                    if (s.TType[t] == 2 && s.MZimen == 0)
                                    {
                                        _audio.PlaySfx(SfxId.Coin);
                                        Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                                        s.TType[t] = 3;
                                    }
                                    if (s.TType[t] == 7)
                                    {
                                        _audio.PlaySfx(SfxId.Coin);
                                        Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                                        s.Mb = by + x1 + x0;
                                        s.TType[t] = 3;
                                        if (s.Md < 0) s.Md = -s.Md * 2 / 3;
                                    }
                                    if (s.TType[t] == 10)
                                    {
                                        s.MMsgTm = 30;
                                        s.MMsgType = 3;
                                        s.MHp--;
                                    }
                                }
                            }

                            // Side wall collision
                            if (pass == sidePass && s.Xx[15] == 0)
                            {
                                int curType = s.TType[t];
                                if (curType != 7 && curType != 110 && curType != 117 && curType != 114 && s.Ta[t] >= -20000)
                                {
                                    if (s.Ma + s.MNobia > bx
                                        && s.Ma < bx + x2
                                        && s.Mb + s.MNobib > by + x1 / 2 - x0
                                        && s.Mb < by + x2
                                        && s.Mc >= 0)
                                    {
                                        s.Ma = bx - s.MNobia;
                                        s.Mc = 0;
                                    }
                                    if (s.Ma + s.MNobia > bx + x2
                                        && s.Ma < bx + x1
                                        && s.Mb + s.MNobib > by + x1 / 2 - x0
                                        && s.Mb < by + x2
                                        && s.Mc <= 0)
                                    {
                                        s.Ma = bx + x1;
                                        s.Mc = 0;
                                    }
                                }
                            }
                        }
                    }
                }

                // Coin pickup (main.cpp:2052-2064)
                if (s.TType[t] == 800)
                {
                    if (s.Mb > by - x0 * 2 - 2000
                        && s.Mb < by + x1 - x0 * 2 + 2000
                        && s.Ma + s.MNobia > bx - 400
                        && s.Ma < bx + x1)
                    {
                        s.Ta[t] = -800000;
                        _audio.PlaySfx(SfxId.Coin);
                    }
                }

                // Sword clear trigger (main.cpp:2066-2083)
                if (s.TType[t] == 140)
                {
                    if (s.Mb > by - x0 * 2 - 2000
                        && s.Mb < by + x1 - x0 * 2 + 2000
                        && s.Ma + s.MNobia > bx - 400
                        && s.Ma < bx + x1)
                    {
                        s.Ta[t] = -800000;
                        s.SrActType[20] = 1;
                        s.SrOn[20] = 1;
                        _audio.StopBgm();
                        CurrentBgm = BgmId.None;
                        s.MType = 301;
                        s.MTm = 0;
                        _audio.PlaySfx(SfxId.Stage4Clear);
                    }
                }

                // Special trolling blocks (main.cpp:2085-2360)
                if (s.TType[t] == 100)
                {
                    if (s.Mb > by - x0 * 2 - 2000
                        && s.Mb < by + x1 - x0 * 2 + 2000
                        && s.Ma + s.MNobia > bx - 400
                        && s.Ma < bx + x1
                        && s.Md <= 0)
                    {
                        if (s.TxType[t] == 0)
                        {
                            s.Tb[t] = s.Mb + s.Fy - 1200 - x1;
                        }
                    }

                    if (s.TxType[t] == 1 && hitBottom == 1)
                    {
                        if (s.Ma + s.MNobia > bx - 400 && s.Ma < bx + x1 / 2 - 1500)
                        {
                            s.Ta[t] += 3000;
                        }
                        else if (s.Ma + s.MNobia >= bx + x1 / 2 - 1500 && s.Ma < bx + x1)
                        {
                            s.Ta[t] -= 3000;
                        }
                    }

                    if (hitBottom == 1 && s.TxType[t] == 0)
                    {
                        _audio.PlaySfx(SfxId.Coin);
                        Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                        s.TType[t] = 3;
                    }
                }

                if (s.TType[t] == 101 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockKinoko);
                    s.TType[t] = 3;
                    s.ABrockTm[s.ACo] = 16;
                    if (s.TxType[t] == 0) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 0, 0);
                    if (s.TxType[t] == 1) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 4, 0);
                    if (s.TxType[t] == 3) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 101, 0);
                    if (s.TxType[t] == 4)
                    {
                        s.ABrockTm[s.ACo] = 20;
                        Ayobi(s.Ta[t] - 400, s.Tb[t] - 1600, 0, 0, 0, 6, 0);
                    }
                    if (s.TxType[t] == 10) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 101, 0);
                }

                if (s.TType[t] == 102 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockKinoko);
                    s.TType[t] = 3;
                    s.ABrockTm[s.ACo] = 16;
                    if (s.TxType[t] == 0) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 100, 0);
                    if (s.TxType[t] == 2) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 100, 2);
                    if (s.TxType[t] == 3) Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 102, 1);
                }

                if (s.TType[t] == 103 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockKinoko);
                    s.TType[t] = 3;
                    s.ABrockTm[s.ACo] = 16;
                    Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 100, 1);
                }

                if (s.TType[t] == 104 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockKinoko);
                    s.TType[t] = 3;
                    s.ABrockTm[s.ACo] = 16;
                    Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 110, 0);
                }

                // Poison mushroom factory (110 -> 111)
                if (s.TType[t] == 110 && hitBottom == 1)
                {
                    s.TType[t] = 111;
                    s.THp[t] = 999;
                }
                if (s.TType[t] == 111 && s.Ta[t] - s.Fx >= 0)
                {
                    s.THp[t]++;
                    if (s.THp[t] >= 16)
                    {
                        s.THp[t] = 0;
                        _audio.PlaySfx(SfxId.BrockKinoko);
                        s.ABrockTm[s.ACo] = 16;
                        Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 102, 1);
                    }
                }

                // Multi-coin block (112 -> 113)
                if (s.TType[t] == 112 && hitBottom == 1)
                {
                    s.TType[t] = 113;
                    s.THp[t] = 999;
                    s.TItem[t] = 0;
                }
                if (s.TType[t] == 113 && s.Ta[t] - s.Fx >= 0)
                {
                    if (s.TItem[t] <= 19) s.THp[t]++;
                    if (s.THp[t] >= 3)
                    {
                        s.THp[t] = 0;
                        s.TItem[t]++;
                        _audio.PlaySfx(SfxId.Coin);
                        Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                    }
                }

                // Hidden poison / coin / ON-OFF block (114)
                if (s.TType[t] == 114 && hitBottom == 1)
                {
                    if (s.TxType[t] == 0)
                    {
                        _audio.PlaySfx(SfxId.BrockKinoko);
                        s.TType[t] = 3;
                        s.ABrockTm[s.ACo] = 16;
                        Ayobi(s.Ta[t], s.Tb[t], 0, 0, 0, 102, 1);
                    }
                    else if (s.TxType[t] == 2)
                    {
                        _audio.PlaySfx(SfxId.Coin);
                        Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                        s.TType[t] = 115;
                        s.TxType[t] = 0;
                    }
                    else if (s.TxType[t] == 10)
                    {
                        if (s.StageOnOff == 1)
                        {
                            s.TType[t] = 130;
                            s.StageOnOff = 0;
                            _audio.PlaySfx(SfxId.PSwitch);
                            s.TxType[t] = 2;
                            for (int i = 0; i < GameConstants.AMax; i++)
                            {
                                if ((s.AType[i] == 87 || s.AType[i] == 88) && s.AxType[i] == 105)
                                {
                                    s.AxType[i] = 110;
                                }
                            }
                        }
                        else
                        {
                            _audio.PlaySfx(SfxId.Coin);
                            Eyobi(s.Ta[t] + 10, s.Tb[t], 0, -800, 0, 40, 3000, 3000, 0, 16);
                            s.TType[t] = 3;
                        }
                    }
                }

                // P-switch spawner block (116)
                if (s.TType[t] == 116 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockKinoko);
                    s.TType[t] = 3;
                    Tyobi(s.Ta[t] / 100, (s.Tb[t] / 100) - 29, 400);
                }

                // Firebar length upgrade switch (124)
                if (s.TType[t] == 124 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.PSwitch);
                    for (int i = 0; i < GameConstants.AMax; i++)
                    {
                        if ((s.AType[i] == 87 || s.AType[i] == 88) && s.AxType[i] == 101)
                        {
                            s.AxType[i] = 120;
                        }
                    }
                    s.TType[t] = 3;
                }

                // ON / OFF switches (130 / 131)
                if (s.TType[t] == 130)
                {
                    if (hitBottom == 1 && s.TxType[t] != 1)
                    {
                        s.StageOnOff = 0;
                        _audio.PlaySfx(SfxId.PSwitch);
                    }
                }
                else if (s.TType[t] == 131)
                {
                    if (hitBottom == 1 && s.TxType[t] != 2)
                    {
                        s.StageOnOff = 1;
                        _audio.PlaySfx(SfxId.PSwitch);
                        if (s.TxType[t] == 1)
                        {
                            for (int i = 0; i < GameConstants.AMax; i++)
                            {
                                if ((s.AType[i] == 87 || s.AType[i] == 88) && s.AxType[i] == 105)
                                {
                                    s.AxType[i] = 110;
                                }
                            }
                            s.BxType[3] = 105;
                        }
                    }
                }

                // Hint message block (300)
                if (s.TType[t] == 300 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.HintBlock);
                    if (s.TxType[t] <= 100)
                    {
                        s.TMsgType = 1;
                        s.TMsgTm = 15;
                        s.TMsgY = 300 + (s.TxType[t] - 1);
                        s.TMsg = s.TxType[t];
                    }
                    if (s.TxType[t] == 540)
                    {
                        s.TMsgType = 1;
                        s.TMsgTm = 15;
                        s.TMsgY = 400;
                        s.TMsg = 100;
                        s.TxType[t] = 541;
                    }
                }

                // Breakable hint block (301)
                if (s.TType[t] == 301 && hitBottom == 1)
                {
                    _audio.PlaySfx(SfxId.BrockBreak);
                    SpawnBrickDebris(s.Ta[t], s.Tb[t]);
                    BrockBreak(t);
                }
            }
            else if (s.MType == 1)
            {
                // Giant player smashes every block touched (main.cpp:2361-2383)
                if (s.Ma + s.MNobia > bx
                    && s.Ma < bx + x1
                    && s.Mb + s.MNobib > by
                    && s.Mb < by + x1)
                {
                    _audio.PlaySfx(SfxId.BrockBreak);
                    SpawnBrickDebris(s.Ta[t], s.Tb[t]);
                    BrockBreak(t);
                }
            }

            // ON/OFF block state sync (main.cpp:2385-2390)
            if (s.TType[t] == 130 && s.StageOnOff == 0)
            {
                s.TType[t] = 131;
            }
            if (s.TType[t] == 131 && s.StageOnOff == 1)
            {
                s.TType[t] = 130;
            }

            // Moving hint block troll (main.cpp:2392-2400)
            if (s.TType[t] == 300 && s.TxType[t] >= 500 && s.Ta[t] >= -6000)
            {
                if (s.TxType[t] <= 539) s.TxType[t]++;
                if (s.TxType[t] >= 540) s.Ta[t] -= 500;
            }
        }
    }
}

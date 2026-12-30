using System;

namespace Syobon.Core;

public sealed partial class SyobonSimulation
{
    /// <summary>
    /// Enemy spawners triggered as the camera approaches (main.cpp:3090-3140).
    /// </summary>
    private void UpdateEnemySpawners()
    {
        GameState s = State;
        for (int t = 0; t < GameConstants.BMax; t++)
        {
            if (s.Ba[t] < -80000) continue;

            if (s.BTm[t] >= 0)
            {
                s.BTm[t]--;
            }

            int bt = s.BType[t];
            int width = bt >= 0 && bt < s.Anx.Length ? s.Anx[bt] : 0;

            for (int tt = 0; tt <= 1; tt++)
            {
                int spawn = 0;

                if (s.Bz[t] == 0 && s.BTm[t] < 0
                    && s.Ba[t] - s.Fx >= GameConstants.FxMax + 2000
                    && s.Ba[t] - s.Fx < GameConstants.FxMax + 2000 + s.Mc
                    && tt == 0)
                {
                    spawn = 1;
                    s.AMuki[s.ACo] = 0;
                }
                if (s.Bz[t] == 0 && s.BTm[t] < 0
                    && s.Ba[t] - s.Fx >= -400 - width + s.Mc
                    && s.Ba[t] - s.Fx < -400 - width
                    && tt == 1)
                {
                    spawn = 1;
                    s.AMuki[s.ACo] = 1;
                }
                if (s.Bz[t] == 1
                    && s.Ba[t] - s.Fx >= -width
                    && s.Ba[t] - s.Fx <= GameConstants.FxMax + 4000
                    && s.Bb[t] - s.Fy >= -9000
                    && s.Bb[t] - s.Fy <= GameConstants.FyMax + 4000
                    && s.BTm[t] < 0)
                {
                    spawn = 1;
                    s.Bz[t] = 0;
                }

                if (spawn == 1)
                {
                    s.BTm[t] = bt >= 10 ? 9999999 : 401;
                    Ayobi(s.Ba[t], s.Bb[t], 0, 0, 0, bt, s.BxType[t]);
                }
            }
        }
    }

    /// <summary>
    /// Enemy/item AI, shell kicks, Defrag-san, Morara, Nyassun, firebars, player combat (main.cpp:3143-4297).
    /// </summary>
    private void UpdateEnemies()
    {
        GameState s = State;
        for (int t = 0; t < GameConstants.AMax; t++)
        {
            int ax = s.Aa[t] - s.Fx;
            int ay = s.Ab[t] - s.Fy;
            int aw = s.ANobia[t];
            int ah = s.ANobib[t];
            const int margin = 12000;

            if (s.ANotm[t] >= 0) s.ANotm[t]--;

            if (!(ax + aw >= -margin && ax <= GameConstants.FxMax + margin
                && ay + ah >= -9010 && ay <= GameConstants.FyMax + 20000))
            {
                s.Aa[t] = -9000000;
                continue;
            }

            s.AActA[t] = 0;
            s.AActB[t] = 0;
            int speed = 0;

            switch (s.AType[t])
            {
                case 0:
                case 1:
                    speed = 100;
                    break;

                case 2: // Shell
                    speed = s.AxType[t] >= 1 ? 800 : 0;
                    if (s.AxType[t] >= 1)
                    {
                        for (int tt = 0; tt < GameConstants.AMax; tt++)
                        {
                            if (t == tt) continue;
                            int ox = s.Aa[tt] - s.Fx;
                            int oy = s.Ab[tt] - s.Fy;
                            if (s.Aa[t] + s.ANobia[t] - s.Fx > ox + 500
                                && s.Aa[t] - s.Fx < ox + s.ANobia[tt] - 500
                                && s.Ab[t] + s.ANobib[t] - s.Fy > oy - 800
                                && s.Ab[t] + s.ANobib[t] - s.Fy < oy + 6300)
                            {
                                s.Aa[tt] = -800000;
                                _audio.PlaySfx(SfxId.Koura);
                            }
                        }
                    }
                    break;

                case 3: // Flying fish (Aramaki)
                    s.AZimenType[t] = 0;
                    if (s.AxType[t] == 0) s.Ab[t] -= 800;
                    if (s.AxType[t] == 1) s.Ab[t] += 1200;
                    break;

                case 4: // Super Jien (copies player jump)
                    speed = 120;
                    if (s.ATm[t] >= 0) s.ATm[t]--;
                    if (Math.Abs(s.Ma + s.MNobia - ax - 500) < 9000
                        && Math.Abs((s.Ma < ax - s.ANobia[t] + 500) ? 1 : 0) < 3000
                        && s.Md <= -600 && s.ATm[t] <= 0)
                    {
                        if (s.AxType[t] == 1 && s.MZimen == 0 && s.AxZimen[t] == 1)
                        {
                            s.Ad[t] = -1600;
                            s.ATm[t] = 40;
                            s.Ab[t] -= 1000;
                        }
                    }
                    break;

                case 5: // Bear (Kuma)
                    speed = 160;
                    break;

                case 6: // Defrag-san (throws player, steals flagpole, throws items)
                    if (s.AZimenType[t] == 30)
                    {
                        s.Ad[t] = -1600;
                        s.Ab[t] += s.Ad[t];
                    }
                    speed = 120;
                    if (s.ATm[t] >= 10)
                    {
                        s.ATm[t]++;
                        if (s.MHp >= 1)
                        {
                            if (s.ATm[t] <= 19)
                            {
                                s.Ma = ax;
                                s.Mb = ay - 3000;
                                s.MType = 0;
                            }
                            speed = 0;
                            if (s.ATm[t] == 20)
                            {
                                s.Mc = 700;
                                s.MKeyTm = 24;
                                s.Md = -1200;
                                s.Mb = ay - 4000;
                                s.AMuki[t] = 1;
                                if (s.AxType[t] == 1)
                                {
                                    s.Mc = 840;
                                    s.AxType[t] = 0;
                                }
                            }
                            if (s.ATm[t] == 40)
                            {
                                s.AMuki[t] = 0;
                                s.ATm[t] = 0;
                            }
                        }
                    }

                    if (s.AxType[t] == 1)
                    {
                        for (int tt = 0; tt < GameConstants.SMax; tt++)
                        {
                            if (s.SType[tt] == 300
                                && s.Aa[t] - s.Fx >= -8000
                                && s.Aa[t] >= s.Sa[tt] + 2000
                                && s.Aa[t] <= s.Sa[tt] + 3600
                                && s.AxZimen[t] == 1)
                            {
                                s.Sa[tt] = -800000;
                                s.ATm[t] = 100;
                            }
                        }
                        if (s.ATm[t] == 100)
                        {
                            Eyobi(s.Aa[t], s.Ab[t] + 3000 - 31500, 0, 0, 0, 0, 1000, 28800, 4, 20);
                            if (s.MType == 300)
                            {
                                s.MType = 0;
                                _audio.StopSfx(SfxId.Goal);
                                BgmChange(BgmId.Field);
                            }
                            for (int t1 = 0; t1 < GameConstants.SMax; t1++)
                            {
                                if (s.SType[t1] == 104) s.Sa[t1] = -80000000;
                            }
                        }
                        if (s.ATm[t] == 120)
                        {
                            Eyobi(s.Aa[t], s.Ab[t] + 3000 - 31500, 600, -1200, 0, 160, 1000, 28800, 4, 240);
                            s.AMuki[t] = 1;
                        }
                        if (s.ATm[t] == 140)
                        {
                            s.AMuki[t] = 0;
                            s.ATm[t] = 0;
                        }
                    }

                    if (s.ATm[t] >= 220)
                    {
                        s.ATm[t] = 0;
                        s.AMuki[t] = 0;
                    }

                    for (int tt = 0; tt < GameConstants.AMax; tt++)
                    {
                        if (t != tt && s.AType[tt] >= 100)
                        {
                            int ox = s.Aa[tt] - s.Fx;
                            int oy = s.Ab[tt] - s.Fy;
                            if (s.Aa[t] + s.ANobia[t] - s.Fx > ox + 500
                                && s.Aa[t] - s.Fx < ox + s.ANobia[tt] - 500
                                && s.Ab[t] + s.ANobib[t] - s.Fy > oy - 800
                                && s.Ab[t] + s.ANobib[t] - s.Fy < oy + 6300)
                            {
                                s.AMuki[tt] = 1;
                                s.Aa[tt] = s.Aa[t] + 300;
                                s.Ab[tt] = s.Ab[t] - 3000;
                                s.ABrockTm[tt] = 120;
                                s.ATm[t] = 200;
                                s.AMuki[t] = 1;
                            }
                        }
                    }
                    break;

                case 7: // Cannon ball
                    s.AZimenType[t] = 0;
                    if (s.AxType[t] == 0) speed = 400;
                    if (s.AxType[t] == 1) speed = -400;
                    if (s.AxType[t] == 2) s.Ab[t] -= 400;
                    if (s.AxType[t] == 3) s.Ab[t] += 400;
                    break;

                case 8: // Super Boon (waving flyer)
                    s.AZimenType[t] = 0;
                    if (s.ATm[t] == 0) { s.Af[t] += 20; s.Ad[t] += 20; }
                    if (s.ATm[t] == 1) { s.Af[t] -= 20; s.Ad[t] -= 20; }
                    if (s.Ad[t] > 300) s.Ad[t] = 300;
                    if (s.Ad[t] < -300) s.Ad[t] = -300;
                    if (s.Af[t] >= 1200) s.ATm[t] = 1;
                    if (s.Af[t] < 0) s.ATm[t] = 0;
                    s.Ab[t] += s.Ad[t];
                    break;

                case 151: // Grounded Boon
                    s.AZimenType[t] = 2;
                    break;

                case 9: // Lava bubble
                    s.AZimenType[t] = 5;
                    s.Ab[t] += s.Ad[t];
                    s.Ad[t] += 100;
                    if (s.Ab[t] >= GameConstants.FyMax + 1000) s.Ad[t] = 900;
                    if (s.Ab[t] >= GameConstants.FyMax + 12000)
                    {
                        s.Ab[t] = GameConstants.FyMax;
                        s.Ad[t] = -2600;
                    }
                    break;

                case 10: // Fireball
                    s.AZimenType[t] = 0;
                    if (s.AxType[t] == 0) speed = 400;
                    if (s.AxType[t] == 1) speed = -400;
                    break;

                case 30: // Morara
                    s.ATm[t]++;
                    if (s.AxType[t] == 0)
                    {
                        if (s.ATm[t] == 50 && s.Mb >= 6000)
                        {
                            s.Ac[t] = 300;
                            s.Ad[t] -= 1600;
                            s.Ab[t] -= 1000;
                        }
                        for (int tt = 0; tt < GameConstants.AMax; tt++)
                        {
                            if (t != tt && s.AType[tt] == 102)
                            {
                                int ox = s.Aa[tt] - s.Fx;
                                int oy = s.Ab[tt] - s.Fy;
                                if (s.Aa[t] + s.ANobia[t] - s.Fx > ox + 500
                                    && s.Aa[t] - s.Fx < ox + s.ANobia[tt] - 500
                                    && s.Ab[t] + s.ANobib[t] - s.Fy > oy - 800
                                    && s.Ab[t] + s.ANobib[t] - s.Fy < oy + 6300)
                                {
                                    s.Aa[tt] = -800000;
                                    s.AxType[t] = 1;
                                    s.Ad[t] = -1600;
                                    s.AMsgTm[t] = 30;
                                    s.AMsgType[t] = 25;
                                }
                            }
                        }
                    }
                    if (s.AxType[t] == 1)
                    {
                        s.AZimenType[t] = 0;
                        s.Ab[t] += s.Ad[t];
                        s.Ad[t] += 120;
                    }
                    break;

                case 79: // Wave cannon laser (Hadouhou)
                    s.AZimenType[t] = 0;
                    speed = 1600;
                    if (s.AxType[t] == 1) { speed = 1200; s.Ab[t] -= 200; }
                    if (s.AxType[t] == 2) { speed = 1200; s.Ab[t] += 200; }
                    if (s.AxType[t] == 3) { speed = 900; s.Ab[t] -= 600; }
                    if (s.AxType[t] == 4) { speed = 900; s.Ab[t] += 600; }
                    break;

                case 80:
                case 81:
                case 82:
                case 83:
                    s.AZimenType[t] = 0;
                    break;

                case 84:
                    s.AZimenType[t] = 2;
                    break;

                case 85: // Fake flagpole
                    if (s.AxType[t] == 0)
                    {
                        s.AxType[t] = 1;
                        s.AMuki[t] = 1;
                    }
                    if (s.Mb >= 30000 && s.Ma >= ax - 15000 && s.Ma <= ax && s.AxType[t] == 1)
                    {
                        s.AxType[t] = 5;
                        s.AMuki[t] = 0;
                    }
                    if (s.Mb >= 24000 && s.Ma <= ax + 24000 && s.Ma >= ax && s.AxType[t] == 1)
                    {
                        s.AxType[t] = 5;
                        s.AMuki[t] = 1;
                    }
                    if (s.AxType[t] == 5) speed = 400;
                    break;

                case 86: // Nyassun (Thwomp)
                    s.AZimenType[t] = 4;
                    if (s.Ma >= ax - s.MNobia - s.Xx[26] && s.Ma <= ax + s.ANobia[t] + s.Xx[26])
                    {
                        s.ATm[t] = 1;
                    }
                    if (s.ATm[t] == 1) s.Ab[t] += 1200;
                    break;

                case 87: // Rotating firebar (CW/CCW)
                case 88: // Rotating firebar (mirrored X)
                    s.AZimenType[t] = 0;
                    s.ATm[t] += s.Aa[t] % 10 != 1 ? 6 : -6;
                    if (s.ATm[t] > 720) s.ATm[t] -= 720;
                    if (s.ATm[t] < 0) s.ATm[t] += 720;

                    for (int tt = 0; tt <= s.AxType[t] % 100; tt++)
                    {
                        s.Xx[26] = 18;
                        double angle = s.ATm[t] * GameState.Pai / 180.0 / 2.0;
                        double dx = (s.AType[t] == 87 ? 1.0 : -1.0) * tt * 18 * Math.Cos(angle);
                        double dy = tt * 18 * Math.Sin(angle);
                        int fxPos = ax + (int)dx * 100 - 900;
                        int fyPos = ay + (int)dy * 100 - 900;
                        if (s.Ma + s.MNobia > fxPos + 800
                            && s.Ma < fxPos + 1000
                            && s.Mb + s.MNobib > fyPos + 800
                            && s.Mb < fyPos + 1000)
                        {
                            s.MHp -= 1;
                            s.MMsgType = 51;
                            s.MMsgTm = 30;
                        }
                    }
                    break;

                case 90: // Giant enemy
                    speed = 160;
                    break;

                case 100: // Mushroom (normal / bad / giant)
                    s.AZimenType[t] = 1;
                    speed = 100;
                    if (s.AxType[t] == 2)
                    {
                        for (int tt = 0; tt < GameConstants.AMax; tt++)
                        {
                            if (t == tt) continue;
                            int ox = s.Aa[tt] - s.Fx;
                            int oy = s.Ab[tt] - s.Fy;
                            if (s.Aa[t] + s.ANobia[t] - s.Fx > ox + 500
                                && s.Aa[t] - s.Fx < ox + s.ANobia[tt] - 500
                                && s.Ab[t] + s.ANobib[t] - s.Fy > oy - 800
                                && s.Ab[t] + s.ANobib[t] - s.Fy < oy + 4800)
                            {
                                if (s.AType[tt] == 0 || s.AType[tt] == 4)
                                {
                                    s.AType[tt] = 90;
                                    s.ANobia[tt] = 6400;
                                    s.ANobib[tt] = 6300;
                                    s.AxType[tt] = 0;
                                    s.Aa[tt] -= 1050;
                                    s.Ab[tt] -= 1050;
                                    _audio.PlaySfx(SfxId.PowerUp);
                                    s.Aa[t] = -80000000;
                                }
                            }
                        }
                    }
                    break;

                case 102: // Poison mushroom
                    s.AZimenType[t] = 1;
                    speed = s.AxType[t] == 1 ? 200 : 100;
                    break;

                case 110: // Killer star
                    s.AZimenType[t] = 1;
                    speed = 200;
                    if (s.AxZimen[t] == 1)
                    {
                        s.Ab[t] -= 1200;
                        s.Ad[t] = -1400;
                    }
                    break;

                case 200:
                    s.AZimenType[t] = 1;
                    speed = 100;
                    break;
            }

            if (s.ABrockTm[t] >= 1) speed = 0;
            s.AActA[t] += s.AMuki[t] == 0 ? -speed : speed;

            if (s.Ad[t] > 1200 && s.AZimenType[t] != 5) s.Ad[t] = 1200;
            s.Aa[t] += s.AActA[t];

            if ((s.AZimenType[t] >= 1 || s.AZimenType[t] == -1) && s.ABrockTm[t] <= 0)
            {
                s.Aa[t] += s.Ac[t];
                if (s.AZimenType[t] >= 1 && s.AZimenType[t] <= 3)
                {
                    s.Ab[t] += s.Ad[t];
                    s.Ad[t] += 120;
                }

                if (s.AxZimen[t] == 1)
                {
                    if (s.Ac[t] >= 200) s.Ac[t] -= 100;
                    else if (s.Ac[t] <= -200) s.Ac[t] += 100;
                    else s.Ac[t] = 0;
                }

                s.AxZimen[t] = 0;
                if (s.AZimenType[t] != 2)
                {
                    TekiZimen(t);
                }
            }

            // Emerging from block (main.cpp:3892-3905)
            if (s.ABrockTm[t] > 0)
            {
                s.ABrockTm[t]--;
                if (s.ABrockTm[t] < 100) s.Ab[t] -= 180;
                if (s.ABrockTm[t] == 100)
                {
                    s.Ab[t] -= 800;
                    s.Ad[t] = -1200;
                    s.Ac[t] = 700;
                    s.ABrockTm[t] = 0;
                }
            }

            // Refresh screen-space coordinates after enemy movement
            ax = s.Aa[t] - s.Fx;
            ay = s.Ab[t] - s.Fy;
            int fallPad = s.Md >= 100 ? s.Md : 0;
            int noDefaultBounce = 0;

            // Player stomp check (main.cpp:3921-4013)
            if (s.Ma + s.MNobia > ax + 500
                && s.Ma < ax + s.ANobia[t] - 500
                && s.Mb + s.MNobib > ay + 800
                && s.Mb + s.MNobib < ay + 1600 + fallPad
                && (s.MMutekiTm <= 0 || s.Md >= 100)
                && s.ABrockTm[t] <= 0)
            {
                if (s.AType[t] != 4 && s.AType[t] != 9 && s.AType[t] != 10
                    && (s.AType[t] <= 78 || s.AType[t] == 85)
                    && s.MZimen != 1 && s.MType != 200)
                {
                    if (s.AType[t] == 0)
                    {
                        if (s.AxType[t] == 0) s.Aa[t] = -900000;
                        if (s.AxType[t] == 1)
                        {
                            _audio.PlaySfx(SfxId.Humi);
                            s.Mb = ay - 900 - s.ANobib[t];
                            s.Md = -2100;
                            noDefaultBounce = 1;
                            s.ActAOn[2] = 0;
                        }
                    }

                    if (s.AType[t] == 1)
                    {
                        s.AType[t] = 2;
                        s.ANobib[t] = 3000;
                        s.AxType[t] = 0;
                    }
                    else if (s.AType[t] == 2 && s.Md >= 0)
                    {
                        if (s.AxType[t] == 1 || s.AxType[t] == 2)
                        {
                            s.AxType[t] = 0;
                        }
                        else if (s.AxType[t] == 0)
                        {
                            s.AxType[t] = 1;
                            s.AMuki[t] = (s.Ma + s.MNobia > ax + 500 && s.Ma < ax + s.ANobia[t] / 2 - 1000) ? 1 : 0;
                        }
                    }

                    if (s.AType[t] == 3) noDefaultBounce = 1;
                    if (s.AType[t] == 6)
                    {
                        s.ATm[t] = 10;
                        s.Md = 0;
                        s.ActAOn[2] = 0;
                    }
                    if (s.AType[t] == 7) s.Aa[t] = -900000;
                    if (s.AType[t] == 8)
                    {
                        s.AType[t] = 151;
                        s.Ad[t] = 0;
                    }

                    if (s.AType[t] != 85)
                    {
                        if (noDefaultBounce == 0)
                        {
                            _audio.PlaySfx(SfxId.Humi);
                            s.Mb = ay - 1000 - s.ANobib[t];
                            s.Md = -1000;
                        }
                    }
                    else if (noDefaultBounce == 0)
                    {
                        _audio.PlaySfx(SfxId.Humi);
                        s.Mb = ay - 4000;
                        s.Md = -1000;
                        s.AxType[t] = 5;
                    }

                    if (s.ActAOn[2] == 1)
                    {
                        s.Md = -1600;
                        s.ActAOn[2] = 0;
                    }
                }
            }

            // Player body contact check (main.cpp:4020-4291)
            int hitPadY = 0;
            if (s.AType[t] == 4 || s.AType[t] == 9 || s.AType[t] == 10) hitPadY = -3000;
            if (s.AType[t] == 82 || s.AType[t] == 83 || s.AType[t] == 84) hitPadY = -3200;
            if (s.AType[t] == 85) hitPadY = -s.ANobib[t] + 6000;

            if (s.Ma + s.MNobia > ax + 500
                && s.Ma < ax + s.ANobia[t] - 500
                && s.Mb < ay + s.ANobib[t] - 500
                && s.Mb + s.MNobib > ay + s.ANobib[t] - 250 + hitPadY
                && s.ANotm[t] <= 0 && s.ABrockTm[t] <= 0)
            {
                if (s.MMutekiOn == 1) s.Aa[t] = -9000000;

                if (s.MMutekiTm <= 0 && (s.AType[t] <= 99 || s.AType[t] >= 200))
                {
                    if (s.MMutekiOn != 1 && s.MType != 200)
                    {
                        if ((s.AType[t] != 2 || s.AxType[t] != 0) && s.MHp >= 1 && s.AType[t] != 6)
                        {
                            s.MHp -= 1;
                        }
                        if (s.AType[t] == 6) s.ATm[t] = 10;

                        if (s.MHp == 0)
                        {
                            TriggerEnemyKillQuote(t);
                            if (s.AType[t] == 80) s.AType[t] = 81;
                        }

                        if (s.AType[t] == 2)
                        {
                            if (s.AxType[t] == 0)
                            {
                                if (s.Ma + s.MNobia > ax + 500 && s.Ma < ax + s.ANobia[t] / 2 - 1000)
                                {
                                    s.AxType[t] = 1;
                                    s.AMuki[t] = 1;
                                    s.Aa[t] = s.Ma + s.MNobia + s.Fx + s.Mc;
                                    s.MMutekiTm = 5;
                                }
                                else
                                {
                                    s.AxType[t] = 1;
                                    s.AMuki[t] = 0;
                                    s.Aa[t] = s.Ma - s.ANobia[t] + s.Fx - s.Mc;
                                    s.MMutekiTm = 5;
                                }
                            }
                            else
                            {
                                s.MHp -= 1;
                            }
                        }
                    }
                }

                // Item pickup (main.cpp:4193-4289)
                if (s.AType[t] >= 100 && s.AType[t] <= 199)
                {
                    if (s.AType[t] == 100 && s.AxType[t] == 0)
                    {
                        s.MMsgTm = 30;
                        s.MMsgType = 1;
                        _audio.PlaySfx(SfxId.PowerUp);
                    }
                    else if (s.AType[t] == 100 && s.AxType[t] == 1)
                    {
                        s.MMsgTm = 30;
                        s.MMsgType = 2;
                        _audio.PlaySfx(SfxId.PowerUp);
                    }
                    else if (s.AType[t] == 100 && s.AxType[t] == 2)
                    {
                        s.MNobia = GameConstants.PlayerGiantWidth;
                        s.MNobib = GameConstants.PlayerGiantHeight;
                        _audio.PlaySfx(SfxId.PowerUp);
                        s.Ma -= 1100;
                        s.Mb -= 4000;
                        s.MType = 1;
                        s.MHp = 50000000;
                    }
                    else if (s.AType[t] == 101)
                    {
                        s.MHp -= 1;
                        s.MMsgTm = 30;
                        s.MMsgType = 11;
                    }
                    else if (s.AType[t] == 102)
                    {
                        s.MHp -= 1;
                        s.MMsgTm = 30;
                        s.MMsgType = 10;
                    }
                    else if (s.AType[t] == 105)
                    {
                        if (s.AxType[t] == 0)
                        {
                            _audio.PlaySfx(SfxId.Coin);
                            s.SgType[26] = 6;
                        }
                        if (s.AxType[t] == 1)
                        {
                            s.TxType[7] = 80;
                            _audio.PlaySfx(SfxId.Coin);
                            Ayobi(s.Aa[t] - 25000, -12000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] - 29000, -3000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] + 13000, -6000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] + 14000, -9000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] + 19000, -12000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] + 20000, -6000, 0, 0, 0, 110, 0);
                            Ayobi(s.Aa[t] + 25000, -7000, 0, 0, 0, 110, 0);
                            s.Tb[0] += 9000;
                        }
                    }
                    else if (s.AType[t] == 110)
                    {
                        s.MHp -= 1;
                        s.MMsgTm = 30;
                        s.MMsgType = 3;
                    }

                    s.Aa[t] = -90000000;
                }
            }
        }
    }

    private void TriggerEnemyKillQuote(int t)
    {
        GameState s = State;
        int at = s.AType[t];

        if (at == 0 || at == 7 || at == 4)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = Rand(7) + 1 + 1000 + (s.Stb - 1) * 10;
        }
        else if (at == 1)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = Rand(2) + 15;
        }
        else if (at == 2 && s.AxType[t] >= 1 && s.MMutekiTm <= 0)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = 18;
        }
        else if (at == 3)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = 20;
        }
        else if (at == 5)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = 21;
        }
        else if (at == 9 || at == 10)
        {
            s.MMsgTm = 30;
            s.MMsgType = 54;
        }
        else if (at == 31)
        {
            s.AMsgTm[t] = 30;
            s.AMsgType[t] = 24;
        }
        else if (at == 80 || at == 81)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = 30;
        }
        else if (at == 82)
        {
            s.AMsgTm[t] = 20;
            s.AMsgType[t] = Rand(1) + 31;
            s.AType[t] = 83;
            s.Aa[t] -= 1000;
            s.Ab[t] -= 900;
        }
        else if (at == 84)
        {
            s.MMsgTm = 30;
            s.MMsgType = 50;
        }
        else if (at == 85)
        {
            s.AMsgTm[t] = 60;
            s.AMsgType[t] = Rand(1) + 85;
        }
    }

    /// <summary>
    /// Enemy ground/wall/block collision ported from tekizimen() (main.cpp:4498-4688).
    /// </summary>
    private void TekiZimen(int t)
    {
        GameState s = State;

        // Walls / pipes
        for (int tt = 0; tt < GameConstants.SMax; tt++)
        {
            int sx = s.Sa[tt] - s.Fx;
            int sy = s.Sb[tt] - s.Fy;
            if (sx + s.Sc[tt] < -12010 || sx > GameConstants.FxMax + 12100 || s.SType[tt] > 99)
            {
                continue;
            }

            const int x0 = 200;
            const int x1 = 2000;
            const int x2 = 1000;

            if (s.Aa[t] + s.ANobia[t] - s.Fx > sx - x0
                && s.Aa[t] - s.Fx < sx + x2
                && s.Ab[t] + s.ANobib[t] - s.Fy > sy + x1 * 3 / 4
                && s.Ab[t] - s.Fy < sy + s.Sd[tt] - x2)
            {
                s.Aa[t] = sx - x0 - s.ANobia[t] + s.Fx;
                s.AMuki[t] = 0;
            }
            if (s.Aa[t] + s.ANobia[t] - s.Fx > sx + s.Sc[tt] - x0
                && s.Aa[t] - s.Fx < sx + s.Sc[tt] + x0
                && s.Ab[t] + s.ANobib[t] - s.Fy > sy + x1 * 3 / 4
                && s.Ab[t] - s.Fy < sy + s.Sd[tt] - x2)
            {
                s.Aa[t] = sx + s.Sc[tt] + x0 + s.Fx;
                s.AMuki[t] = 1;
            }
            if (s.Aa[t] + s.ANobia[t] - s.Fx > sx + x0
                && s.Aa[t] - s.Fx < sx + s.Sc[tt] - x0
                && s.Ab[t] + s.ANobib[t] - s.Fy > sy
                && s.Ab[t] + s.ANobib[t] - s.Fy < sy + s.Sd[tt] - x1
                && s.Ad[t] >= -100)
            {
                s.Ab[t] = s.Sb[tt] - s.ANobib[t] + 100;
                s.Ad[t] = 0;
                s.AxZimen[t] = 1;
            }
            if (s.Aa[t] + s.ANobia[t] - s.Fx > sx + x0
                && s.Aa[t] - s.Fx < sx + s.Sc[tt] - x0
                && s.Ab[t] - s.Fy > sy + s.Sd[tt] - x1
                && s.Ab[t] - s.Fy < sy + s.Sd[tt] + x0)
            {
                s.Ab[t] = sy + s.Sd[tt] + x0 + s.Fy;
                if (s.Ad[t] < 0) s.Ad[t] = -s.Ad[t] * 2 / 3;
            }
        }

        // Blocks
        for (int tt = 0; tt < GameConstants.TMax; tt++)
        {
            const int x0 = 200;
            const int x1 = 3000;
            const int x2 = 1000;
            int bx = s.Ta[tt] - s.Fx;
            int by = s.Tb[tt] - s.Fy;

            if (bx + x1 < -12010 || bx > GameConstants.FxMax + 12000) continue;

            if (s.AType[t] != 86 && s.AType[t] != 90 && s.TType[tt] != 140)
            {
                if (s.TType[tt] != 7 && s.TType[tt] != 117)
                {
                    if (s.Aa[t] + s.ANobia[t] - s.Fx > bx + x0
                        && s.Aa[t] - s.Fx < bx + x1 - x0
                        && s.Ab[t] + s.ANobib[t] - s.Fy > by
                        && s.Ab[t] + s.ANobib[t] - s.Fy < by + x1
                        && s.Ad[t] >= -100)
                    {
                        s.Ab[t] = by - s.ANobib[t] + 100 + s.Fy;
                        s.Ad[t] = 0;
                        s.AxZimen[t] = 1;
                        if (s.TType[tt] == 120)
                        {
                            s.Ad[t] = -1600;
                            s.AZimenType[t] = 30;
                        }
                    }
                }

                if (s.TType[tt] != 117)
                {
                    if (s.Aa[t] + s.ANobia[t] - s.Fx > bx + x0
                        && s.Aa[t] - s.Fx < bx + x1 - x0
                        && s.Ab[t] - s.Fy > by
                        && s.Ab[t] - s.Fy < by + x1 + x0)
                    {
                        s.Ab[t] = by + x1 + x0 + s.Fy;
                        if (s.Ad[t] < 0) s.Ad[t] = 0;
                    }
                }

                int hitSide = 0;
                if ((s.AType[t] >= 100 || s.TType[tt] != 7 || (s.TType[tt] == 7 && s.AType[t] == 2))
                    && s.TType[tt] != 117)
                {
                    if (s.Aa[t] + s.ANobia[t] - s.Fx > bx
                        && s.Aa[t] - s.Fx < bx + x2
                        && s.Ab[t] + s.ANobib[t] - s.Fy > by + x1 / 2 - x0
                        && s.Ab[t] - s.Fy < by + x2)
                    {
                        s.Aa[t] = bx - s.ANobia[t] + s.Fx;
                        s.Ac[t] = 0;
                        s.AMuki[t] = 0;
                        hitSide = 1;
                    }
                    if (s.Aa[t] + s.ANobia[t] - s.Fx > bx + x1 - x0 * 2
                        && s.Aa[t] - s.Fx < bx + x1
                        && s.Ab[t] + s.ANobib[t] - s.Fy > by + x1 / 2 - x0
                        && s.Ab[t] - s.Fy < by + x2)
                    {
                        s.Aa[t] = bx + x1 + s.Fx;
                        s.Ac[t] = 0;
                        s.AMuki[t] = 1;
                        hitSide = 1;
                    }

                    // Shell breaks bricks and reveals hidden blocks
                    if (hitSide == 1 && s.AType[t] == 2)
                    {
                        if (s.TType[tt] == 7)
                        {
                            _audio.PlaySfx(SfxId.Coin);
                            s.TType[tt] = 3;
                            Eyobi(s.Ta[tt] + 10, s.Tb[tt], 0, -800, 0, 40, 3000, 3000, 0, 16);
                        }
                        else if (s.TType[tt] == 1)
                        {
                            _audio.PlaySfx(SfxId.BrockBreak);
                            SpawnBrickDebris(s.Ta[tt], s.Tb[tt]);
                            BrockBreak(tt);
                        }
                    }
                }
            }

            if (s.AType[t] == 86 || s.AType[t] == 90)
            {
                if (s.Aa[t] + s.ANobia[t] - s.Fx > bx
                    && s.Aa[t] - s.Fx < bx + x1
                    && s.Ab[t] + s.ANobib[t] - s.Fy > by
                    && s.Ab[t] - s.Fy < by + x1)
                {
                    _audio.PlaySfx(SfxId.BrockBreak);
                    SpawnBrickDebris(s.Ta[tt], s.Tb[tt]);
                    BrockBreak(tt);
                }
            }

            // Enemy touches sword trigger (main.cpp:4676-4685)
            if (s.TType[tt] == 140)
            {
                if (s.Ab[t] - s.Fy > by - x0 * 2 - 2000
                    && s.Ab[t] - s.Fy < by + x1 - x0 * 2 + 2000
                    && s.Aa[t] + s.ANobia[t] - s.Fx > bx - 400
                    && s.Aa[t] - s.Fx < bx + x1)
                {
                    s.Ta[tt] = -800000;
                    s.SrActType[20] = 1;
                    s.SrOn[20] = 1;
                }
            }
        }
    }
}

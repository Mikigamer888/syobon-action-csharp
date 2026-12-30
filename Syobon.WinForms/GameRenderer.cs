using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Syobon.Core;

namespace Syobon.WinForms;

/// <summary>
/// Full GDI+ renderer ported from rpaint() (main.cpp:33-1131) and ttmsg() (main.cpp:10446-10566).
/// </summary>
public sealed class GameRenderer
{
    private static readonly Color SkyBg = Color.FromArgb(GameConstants.SkyBgR, GameConstants.SkyBgG, GameConstants.SkyBgB);
    private static readonly Color DarkBg = Color.FromArgb(GameConstants.DarkBgR, GameConstants.DarkBgG, GameConstants.DarkBgB);
    private static readonly Color PipeGreen = Color.FromArgb(0, 230, 0);
    private static readonly Color GroundGreen = Color.FromArgb(40, 200, 40);
    private static readonly Color LiftYellowFill = Color.FromArgb(220, 220, 0);
    private static readonly Color LiftYellowBorder = Color.FromArgb(180, 180, 0);
    private static readonly Color LiftGreenFill = Color.FromArgb(0, 220, 0);
    private static readonly Color LiftGreenBorder = Color.FromArgb(0, 180, 0);
    private static readonly Color LiftGreyFill = Color.FromArgb(180, 180, 180);
    private static readonly Color LiftGreyBorder = Color.FromArgb(150, 150, 150);
    private static readonly Color TreeCanopyFill = Color.FromArgb(0, 200, 0);
    private static readonly Color TreeCanopyBorder = Color.FromArgb(0, 160, 0);
    private static readonly Color TreeTrunkFill = Color.FromArgb(180, 120, 60);
    private static readonly Color TreeTrunkBorder = Color.FromArgb(100, 80, 20);
    private static readonly Color BrickDebrisBrown = Color.FromArgb(9 * 16, 6 * 16, 3 * 16);
    private static readonly Color BrickDebrisDungeon = Color.FromArgb(0, 120, 160);
    private static readonly Color BrickDebrisCastle = Color.FromArgb(192, 192, 192);
    private static readonly Color GoalGold = Color.FromArgb(250, 250, 0);
    private static readonly Color FakeGoalCyan = Color.FromArgb(0, 250, 200);
    private static readonly Color FireballOrange = Color.FromArgb(230, 120, 0);

    public void Render(Graphics g, GameState s, AssetManager assets)
    {
        g.CompositingMode = CompositingMode.SourceOver;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

        switch (s.Mode)
        {
            case GameMode.Title:
                RenderTitle(g, assets);
                break;
            case GameMode.Lives:
                RenderLives(g, s, assets);
                break;
            case GameMode.Playing:
                RenderPlaying(g, s, assets);
                break;
            case GameMode.Ending:
                RenderEnding(g, s, assets);
                break;
        }
    }

    private static void RenderTitle(Graphics g, AssetManager assets)
    {
        g.Clear(SkyBg);

        Bitmap? logo = assets.GetSheet(30);
        if (logo != null)
        {
            g.DrawImageUnscaled(logo, 240 - 380 / 2, 60);
        }

        DrawSprite(g, assets, 0, 4, 12 * 30, 10 * 29 - 12);
        DrawSprite(g, assets, 1, 4, 6 * 30, 12 * 29 - 12);
        DrawSprite(g, assets, 0, 0, 2 * 30, 12 * 29 - 12 - 6);

        for (int t = 0; t <= 16; t++)
        {
            DrawSprite(g, assets, 5, 1, 29 * t, 13 * 29 - 12);
            DrawSprite(g, assets, 6, 1, 29 * t, 14 * 29 - 12);
        }

        g.DrawString("Enterキーを押せ!!", assets.GetFont(16), Brushes.Black, 240 - 8 * 20 / 2, 250);
    }

    private static void RenderLives(Graphics g, GameState s, AssetManager assets)
    {
        g.Clear(Color.Black);
        DrawSprite(g, assets, 0, 0, 190, 190);
        g.DrawString($" × {s.Nokori}", assets.GetFont(16), Brushes.White, 230, 200);
    }

    private static void RenderEnding(Graphics g, GameState s, AssetManager assets)
    {
        g.Clear(Color.Black);
        Font font = assets.GetFont(16);

        g.DrawString("制作・プレイに関わった方々", font, Brushes.White, 240 - 13 * 20 / 2, s.Xx[12] / 100);
        g.DrawString("ステージ１　プレイ", font, Brushes.White, 240 - 9 * 20 / 2, s.Xx[13] / 100);
        g.DrawString("TODO: Fix this encoding error...", font, Brushes.White, 240 - 6 * 20 / 2, s.Xx[14] / 100);
        g.DrawString("ステージ２　プレイ", font, Brushes.White, 240 - 9 * 20 / 2, s.Xx[15] / 100);
        g.DrawString("友人　willowlet ", font, Brushes.White, 240 - 8 * 20 / 2, s.Xx[16] / 100);
        g.DrawString("ステージ３　プレイ", font, Brushes.White, 240 - 9 * 20 / 2, s.Xx[17] / 100);
        g.DrawString("友人　willowlet ", font, Brushes.White, 240 - 8 * 20 / 2, s.Xx[18] / 100);
        g.DrawString("ステージ４　プレイ", font, Brushes.White, 240 - 9 * 20 / 2, s.Xx[19] / 100);
        g.DrawString("友人２　ann ", font, Brushes.White, 240 - 6 * 20 / 2, s.Xx[20] / 100);
        g.DrawString("ご協力", font, Brushes.White, 240 - 3 * 20 / 2, s.Xx[21] / 100);
        g.DrawString("Ｔ先輩", font, Brushes.White, 240 - 3 * 20 / 2, s.Xx[22] / 100);
        g.DrawString("Ｓ先輩", font, Brushes.White, 240 - 3 * 20 / 2, s.Xx[23] / 100);
        g.DrawString("動画技術提供", font, Brushes.White, 240 - 6 * 20 / 2, s.Xx[24] / 100);
        g.DrawString("Ｋ先輩", font, Brushes.White, 240 - 3 * 20 / 2, s.Xx[25] / 100);
        g.DrawString("動画キャプチャ・編集・エンコード", font, Brushes.White, 240 - 16 * 20 / 2, s.Xx[26] / 100);
        g.DrawString("willowlet ", font, Brushes.White, 240 - 5 * 20 / 2, s.Xx[27] / 100);
        g.DrawString("プログラム・描画・ネタ・動画編集", font, Brushes.White, 240 - 16 * 20 / 2, s.Xx[28] / 100);
        g.DrawString("ちく", font, Brushes.White, 240 - 2 * 20 / 2, s.Xx[29] / 100);
        g.DrawString("プレイしていただき　ありがとうございました〜", font, Brushes.White, 240 - 22 * 20 / 2, s.Xx[30] / 100);
    }

    private static void RenderPlaying(Graphics g, GameState s, AssetManager assets)
    {
        Color bg = (s.StageColor == 2 || s.StageColor == 4) ? DarkBg : SkyBg;
        g.Clear(bg);

        if (s.ZxOn < 1) return;

        int colorRow = s.StageColor switch
        {
            2 => 30,
            4 => 60,
            5 => 90,
            _ => 0
        };

        Font font16 = assets.GetFont(16);

        // Background scenery (main.cpp:60-106)
        for (int t = 0; t < GameConstants.NMax; t++)
        {
            int x = s.Na[t] - s.Fx;
            int y = s.Nb[t] - s.Fy;
            if (x + 16000 < -10 || x > GameConstants.FxMax) continue;

            int ntype = s.NType[t];
            if (ntype == 3)
            {
                DrawSprite(g, assets, ntype, 4, x / 100 - 5, y / 100);
            }
            else if (ntype >= 0 && ntype < 40)
            {
                int idx = (ntype == 1 || ntype == 2) && s.StageColor == 5 ? ntype + 30 : ntype;
                DrawSprite(g, assets, idx, 4, x / 100, y / 100);
            }
            else if (ntype == 100)
            {
                g.DrawString("51", font16, Brushes.White, x / 100 + s.Fma, y / 100 + s.Fmb);
            }
            else if (ntype == 101)
            {
                g.DrawString("ゲームクリアー", font16, Brushes.White, x / 100 + s.Fma, y / 100 + s.Fmb);
            }
            else if (ntype == 102)
            {
                g.DrawString("プレイしてくれてありがとー", font16, Brushes.White, x / 100 + s.Fma, y / 100 + s.Fmb);
            }
        }

        // Effects (main.cpp:109-155)
        using (var goldBrush = new SolidBrush(GoalGold))
        {
            for (int t = 0; t < GameConstants.EMax; t++)
            {
                int x = s.Ea[t] - s.Fx;
                int y = s.Eb[t] - s.Fy;
                int w = s.ENobia[t] / 100;
                int h = s.ENobib[t] / 100;
                if (x + w * 100 < -10 || y > GameConstants.FxMax || y + h * 100 < -8010 || h > GameConstants.FyMax)
                    continue;

                int px = x / 100;
                int py = y / 100;
                int eg = s.EgType[t];

                if (eg == 0)
                {
                    DrawSprite(g, assets, 0, 2, px, py);
                }
                else if (eg == 1)
                {
                    Color c = s.StageColor == 2
                        ? BrickDebrisDungeon
                        : s.StageColor == 4
                            ? BrickDebrisCastle
                            : BrickDebrisBrown;
                    using var brush = new SolidBrush(c);
                    g.FillEllipse(brush, px - 7, py - 7, 14, 14);
                    g.DrawEllipse(Pens.Black, px - 7, py - 7, 14, 14);
                }
                else if (eg == 2 || eg == 3)
                {
                    DrawSprite(g, assets, 0, 5, px, py, mirror: eg == 3);
                }
                else if (eg == 4)
                {
                    g.FillRectangle(Brushes.White, px + 10, py, 10, h);
                    g.DrawRectangle(Pens.Black, px + 10, py, 10, h);
                    g.FillEllipse(goldBrush, px + 4, py - 10, 20, 20);
                    g.DrawEllipse(Pens.Black, px + 4, py - 10, 20, 20);
                }
            }
        }

        // Lifts (main.cpp:158-219)
        for (int t = 0; t < GameConstants.SrMax; t++)
        {
            int x = s.Sra[t] - s.Fx;
            int y = s.Srb[t] - s.Fy;
            if (x + s.Src[t] < -10 || y > GameConstants.FxMax + 12100 || s.Src[t] / 100 < 1)
                continue;

            int px = x / 100;
            int py = y / 100;
            int pw = s.Src[t] / 100;
            int sp = s.SrSp[t];
            int h = sp == 1 ? 12 : 14;

            if (sp <= 9 || sp >= 20)
            {
                Color fill = (sp == 2 || sp == 3) ? LiftGreenFill : sp == 21 ? LiftGreyFill : LiftYellowFill;
                Color border = (sp == 2 || sp == 3) ? LiftGreenBorder : sp == 21 ? LiftGreyBorder : LiftYellowBorder;
                using var fb = new SolidBrush(fill);
                using var bp = new Pen(border);
                g.FillRectangle(fb, px, py, pw, h);
                g.DrawRectangle(bp, px, py, pw, h);
            }
            else if (sp <= 14)
            {
                if (s.Src[t] >= 5000)
                {
                    using var cb = new SolidBrush(TreeCanopyFill);
                    using var cp = new Pen(TreeCanopyBorder);
                    using var tb = new SolidBrush(TreeTrunkFill);
                    using var tp = new Pen(TreeTrunkBorder);
                    g.FillRectangle(cb, px, py, pw, 30);
                    g.DrawRectangle(cp, px, py, pw, 30);
                    g.FillRectangle(tb, px + 20, py + 30, pw - 40, 480);
                    g.DrawRectangle(tp, px + 20, py + 30, pw - 40, 480);
                }
            }
            else if (sp == 15)
            {
                for (int t2 = 0; t2 <= 2; t2++)
                {
                    DrawSprite(g, assets, 1, 1, px + t2 * 29, py);
                }
            }
        }

        // Player (main.cpp:222-256)
        if (s.MActP >= 2000)
        {
            s.MActP -= 2000;
            s.MAct = s.MAct == 0 ? 1 : 0;
        }
        bool playerMirror = s.MMuki == 0;
        int playerPx = s.Ma / 100;
        int playerPy = s.Mb / 100;

        if (s.MType == 1)
        {
            DrawSprite(g, assets, 41, 0, playerPx, playerPy, playerMirror);
        }
        else if (s.MType == 200)
        {
            DrawSprite(g, assets, 3, 0, playerPx, playerPy, playerMirror);
        }
        else if (s.MZimen == 1)
        {
            DrawSprite(g, assets, s.MAct == 0 ? 0 : 1, 0, playerPx, playerPy, playerMirror);
        }
        else
        {
            DrawSprite(g, assets, 2, 0, playerPx, playerPy, playerMirror);
        }

        // Enemies & items (main.cpp:259-428)
        RenderEnemies(g, s, assets, colorRow);

        // Blocks (main.cpp:431-528)
        RenderBlocks(g, s, assets, colorRow);

        // Scenery / ground / pipes / traps / goal / checkpoint (main.cpp:531-797)
        RenderSceneryAndPipes(g, s, assets, colorRow);

        // Firebars (main.cpp:800-840)
        RenderFirebars(g, s);

        // Player message (main.cpp:843-877)
        if (s.MMsgTm >= 1)
        {
            string msg = GetPlayerMessage(s.MMsgType);
            if (msg.Length > 0)
            {
                int mx = (s.Ma + s.MNobia + 300) / 100;
                int my = s.Mb / 100;
                g.DrawString(msg, font16, Brushes.Black, mx - 1, my - 1);
                g.DrawString(msg, font16, Brushes.Black, mx + 1, my + 1);
                g.DrawString(msg, font16, Brushes.White, mx, my);
            }
        }

        // Enemy messages with 8-direction edge outline (main.cpp:881-1000)
        for (int t = 0; t < GameConstants.AMax; t++)
        {
            if (s.AMsgTm[t] < 1) continue;
            string msg = GetEnemyMessage(s.AMsgType[t]);
            if (msg.Length == 0) continue;

            int mx = (s.Aa[t] + s.ANobia[t] + 300 - s.Fx) / 100;
            int my = s.AMsgType[t] != 31
                ? (s.Ab[t] - s.Fy) / 100
                : (s.Ab[t] - s.Fy - 800) / 100;

            DrawEdgeString(g, msg, font16, Brushes.White, mx, my);
        }

        // Hint message block window (main.cpp:1003-1033, 10446-10566)
        if (s.TMsgTm > 0 && s.TMsgType != 0)
        {
            RenderMessageBox(g, s, assets);
        }

        // Owata Zone banner (main.cpp:1036-1049)
        if (s.MainMsgType == 1)
        {
            Font font20 = assets.GetFont(20);
            g.DrawString("WELCOME TO OWATA ZONE", font20, Brushes.White, 126, 100);
            for (int t2 = 0; t2 <= 2; t2++)
            {
                g.DrawString("1", font20, Brushes.White, 88 + t2 * 143, 210);
            }
        }

        // Black transition overlay (main.cpp:1052-1061)
        if (s.BlackTm > 0)
        {
            g.Clear(Color.Black);
        }
    }

    private static void RenderEnemies(Graphics g, GameState s, AssetManager assets, int colorRow)
    {
        using var goldBrush = new SolidBrush(GoalGold);
        using var fakeCyanBrush = new SolidBrush(FakeGoalCyan);

        for (int t = 0; t < GameConstants.AMax; t++)
        {
            int x = s.Aa[t] - s.Fx;
            int y = s.Ab[t] - s.Fy;
            int w = s.ANobia[t] / 100;
            int h = s.ANobib[t] / 100;
            if (x + w * 100 < -3010 || y > GameConstants.FxMax + 3000 || y + h * 100 < -10 || h > GameConstants.FyMax)
                continue;

            int px = x / 100;
            int py = y / 100;
            int at = s.AType[t];
            int ax = s.AxType[t];
            bool mirror = s.AMuki[t] == 1 && at < 100;
            bool drewVert = false;

            if (at == 3 && ax == 1)
            {
                DrawSpriteVertFlipped(g, assets, at, 3, px + 13, py + 15);
                drewVert = true;
            }
            if (at == 9 && s.Ad[t] >= 1)
            {
                DrawSpriteVertFlipped(g, assets, at, 3, px + 13, py + 15);
                drewVert = true;
            }

            if (at < 200 && !drewVert && at != 6 && at != 79 && at != 86 && at != 30)
            {
                if (!((at == 80 || at == 81) && ax == 1))
                {
                    DrawSprite(g, assets, at, 3, px, py, mirror);
                }
            }

            if (at == 6)
            {
                int idx = (s.ATm[t] >= 10 && s.ATm[t] <= 19) || (s.ATm[t] >= 100 && s.ATm[t] <= 119) || s.ATm[t] >= 200
                    ? 150
                    : 6;
                DrawSprite(g, assets, idx, 3, px, py, mirror);
            }
            else if (at == 30)
            {
                DrawSprite(g, assets, ax == 1 ? 155 : 30, 3, px, py, mirror);
            }
            else if (at == 81 && ax == 1)
            {
                DrawSprite(g, assets, 130, 3, px, py, mirror);
            }
            else if (at == 79)
            {
                g.FillRectangle(goldBrush, px, py, w, h);
                g.DrawRectangle(Pens.Black, px, py, w, h);
            }
            else if (at == 82)
            {
                if (ax == 0) DrawSprite(g, assets, 5 + colorRow, 1, px, py, mirror);
                else if (ax == 1) DrawSprite(g, assets, 4 + colorRow, 1, px, py, mirror);
                else if (ax == 2) DrawSprite(g, assets, 1, 5, px, py, mirror);
            }
            else if (at == 83)
            {
                if (ax == 0) DrawSprite(g, assets, 5 + colorRow, 1, px + 10, py + 9, mirror);
                else if (ax == 1) DrawSprite(g, assets, 4 + colorRow, 1, px + 10, py + 9, mirror);
            }
            else if (at == 85)
            {
                g.FillRectangle(Brushes.White, px + 10, py, 10, h);
                g.DrawRectangle(Pens.Black, px + 10, py, 10, h);
                g.FillEllipse(fakeCyanBrush, px + 4, py - 10, 20, 20);
                g.DrawEllipse(Pens.Black, px + 4, py - 10, 20, 20);
            }
            else if (at == 86)
            {
                bool angry = s.Ma >= x - s.MNobia - 4000 && s.Ma <= x + s.ANobia[t] + 4000;
                DrawSprite(g, assets, angry ? 152 : 86, 3, px, py, mirror);
            }
            else if (at == 200)
            {
                DrawSprite(g, assets, 0, 3, px, py, mirror);
            }
        }
    }

    private static void RenderBlocks(Graphics g, GameState s, AssetManager assets, int colorRow)
    {
        for (int t = 0; t < GameConstants.TMax; t++)
        {
            int x = s.Ta[t] - s.Fx;
            int y = s.Tb[t] - s.Fy;
            if (x + 3200 < -10 || y > GameConstants.FxMax) continue;

            int px = x / 100;
            int py = y / 100;
            int tt = s.TType[t];
            int tx = s.TxType[t];

            if (tt < 100 && tt > 0)
            {
                DrawSprite(g, assets, tt + colorRow, 1, px, py);
            }

            if (tx != 10)
            {
                if (tt == 100 || tt == 101 || tt == 102 || tt == 103
                    || (tt == 104 && tx == 1) || (tt == 114 && tx == 1) || tt == 116)
                {
                    DrawSprite(g, assets, 2 + colorRow, 1, px, py);
                }
                if (tt == 112 || (tt == 104 && tx == 0) || (tt == 115 && tx == 1))
                {
                    DrawSprite(g, assets, 1 + colorRow, 1, px, py);
                }
                if (tt == 111 || tt == 113 || (tt == 115 && tx == 0) || tt == 124)
                {
                    DrawSprite(g, assets, 3 + colorRow, 1, px, py);
                }
            }

            if (tt == 117 && tx == 1) DrawSprite(g, assets, 4, 5, px, py);
            if (tt == 117 && tx >= 3) DrawSprite(g, assets, 3, 5, px, py);
            if (tt == 115 && tx == 3) DrawSprite(g, assets, 1 + colorRow, 1, px, py);
            if (tt == 120 && tx != 1) DrawSprite(g, assets, 16, 1, px + 3, py + 2);
            if (tt == 130) DrawSprite(g, assets, 10, 5, px, py);
            if (tt == 131) DrawSprite(g, assets, 11, 5, px, py);
            if (tt == 140) DrawSprite(g, assets, 12, 5, px, py);
            if (tt == 141) DrawSprite(g, assets, 13, 5, px, py);
            if (tt == 142) DrawSprite(g, assets, 14, 5, px, py);
            if (tt == 300 || tt == 301) DrawSprite(g, assets, 1, 5, px, py);
            if (tt == 400) DrawSprite(g, assets, 2, 5, px, py);
            if (tt == 800) DrawSprite(g, assets, 0, 2, px + 2, py + 1);
        }
    }

    private static void RenderSceneryAndPipes(Graphics g, GameState s, AssetManager assets, int colorRow)
    {
        using var pipeBrush = new SolidBrush(PipeGreen);
        using var groundBrush = new SolidBrush(GroundGreen);
        using var goldBrush = new SolidBrush(GoalGold);

        // Pass 1: ground, pipes, falling blocks, traps, goal, checkpoint (main.cpp:531-742)
        for (int t = 0; t < GameConstants.SMax; t++)
        {
            int sx = s.Sa[t] - s.Fx;
            int sy = s.Sb[t] - s.Fy;
            int sw = s.Sc[t];
            int sh = s.Sd[t];
            if (sx + sw < -10 || sx > GameConstants.FxMax + 1100) continue;

            int px = sx / 100 + s.Fma;
            int py = sy / 100 + s.Fmb;
            int pw = sw / 100;
            int ph = sh / 100;
            int st = s.SType[t];
            int xt = s.SxType[t];

            if (st == 0)
            {
                g.FillRectangle(groundBrush, px, py, pw, ph);
                g.DrawRectangle(Pens.Black, px, py, pw, ph);
            }
            else if (st == 1)
            {
                g.FillRectangle(pipeBrush, px, py, pw, ph);
                g.DrawRectangle(Pens.Black, px, py, pw, ph);
            }
            else if (st == 2)
            {
                g.FillRectangle(pipeBrush, px, py + 1, pw, ph);
                g.DrawLine(Pens.Black, px, py, px, py + ph);
                g.DrawLine(Pens.Black, px + pw, py, px + pw, py + ph);
            }
            else if (st == 5)
            {
                g.FillRectangle(pipeBrush, px, py + 1, pw, ph);
                g.DrawLine(Pens.Black, px, py, px + pw, py);
                g.DrawLine(Pens.Black, px, py + ph, px + pw, py + ph);
            }
            else if (st == 51)
            {
                if (xt == 0)
                {
                    for (int t3 = 0; t3 <= sw / 3000; t3++) DrawSprite(g, assets, 1, 1, px + 29 * t3, py);
                }
                else if (xt == 1 || xt == 2)
                {
                    for (int t3 = 0; t3 <= sw / 3000; t3++) DrawSprite(g, assets, 31, 1, px + 29 * t3, py);
                }
                else if (xt == 3 || xt == 4)
                {
                    for (int t3 = 0; t3 <= sw / 3000; t3++)
                    {
                        for (int t2 = 0; t2 <= sh / 3000; t2++)
                        {
                            DrawSprite(g, assets, 65, 1, px + 29 * t3, py + 29 * t2);
                        }
                    }
                }
                else if (xt == 10)
                {
                    for (int t3 = 0; t3 <= sw / 3000; t3++) DrawSprite(g, assets, 65, 1, px + 29 * t3, py);
                }
            }
            else if (st == 52)
            {
                for (int t3 = 0; t3 <= sw / 3000; t3++)
                {
                    if (xt == 0)
                    {
                        DrawSprite(g, assets, 5 + colorRow, 1, px + 29 * t3, py);
                        DrawSprite(g, assets, (s.StageColor != 4 ? 6 : 5) + colorRow, 1, px + 29 * t3, py + 29);
                    }
                    else if (xt == 1)
                    {
                        for (int t2 = 0; t2 <= sh / 3000; t2++)
                            DrawSprite(g, assets, 1 + colorRow, 1, px + 29 * t3, py + 29 * t2);
                    }
                    else if (xt == 2)
                    {
                        for (int t2 = 0; t2 <= sh / 3000; t2++)
                            DrawSprite(g, assets, 5 + colorRow, 1, px + 29 * t3, py + 29 * t2);
                    }
                }
            }
            else if (s.Trap == 1 && st >= 100 && st <= 299)
            {
                Pen pen = (s.StageColor == 2 || s.StageColor == 4) ? Pens.White : Pens.Black;
                g.DrawRectangle(pen, px, py, pw, ph);
            }
            else if (st == 300)
            {
                int gx = sx / 100;
                int gy = sy / 100;
                g.FillRectangle(Brushes.White, gx + 10, gy, 10, ph - 8);
                g.DrawRectangle(Pens.Black, gx + 10, gy, 10, ph - 8);
                g.FillEllipse(goldBrush, gx + 4, gy - 10, 20, 20);
                g.DrawEllipse(Pens.Black, gx + 4, gy - 10, 20, 20);
            }
            else if (st == 500)
            {
                DrawSprite(g, assets, 20, 4, sx / 100, sy / 100);
            }
        }

        // Pass 2: pipe & block ground overlay so player goes "inside" pipes (main.cpp:745-797)
        for (int t = 0; t < GameConstants.SMax; t++)
        {
            int sx = s.Sa[t] - s.Fx;
            int sy = s.Sb[t] - s.Fy;
            int sw = s.Sc[t];
            int sh = s.Sd[t];
            if (sx + sw < -10 || sx > GameConstants.FxMax + 1100) continue;

            int px = sx / 100 + s.Fma;
            int py = sy / 100 + s.Fmb;
            int pw = sw / 100;
            int ph = sh / 100;
            int st = s.SType[t];

            if (st == 40)
            {
                g.FillRectangle(pipeBrush, px, py + 1, pw, ph);
                g.DrawRectangle(Pens.Black, px, py + 1, pw, ph);
            }
            else if (st == 50)
            {
                g.FillRectangle(pipeBrush, px + 5, py + 30, 50, ph - 30);
                g.DrawLine(Pens.Black, px + 5, py + 30, px + 5, py + ph);
                g.DrawLine(Pens.Black, px + 55, py + 30, px + 55, py + ph);
                g.FillRectangle(pipeBrush, px, py + 1, 60, 30);
                g.DrawRectangle(Pens.Black, px, py + 1, 60, 30);
            }
            else if (st == 200)
            {
                for (int t3 = 0; t3 <= sw / 3000; t3++)
                {
                    for (int t2 = 0; t2 <= sh / 3000; t2++)
                    {
                        DrawSprite(g, assets, 65, 1, px + 29 * t3, py + 29 * t2);
                    }
                }
            }
        }
    }

    private static void RenderFirebars(Graphics g, GameState s)
    {
        using var fireBrush = new SolidBrush(FireballOrange);
        for (int t = 0; t < GameConstants.AMax; t++)
        {
            int at = s.AType[t];
            if (at != 87 && at != 88) continue;

            int x = s.Aa[t] - s.Fx;
            int y = s.Ab[t] - s.Fy;
            if (x < -12010 || y > GameConstants.FxMax + 12000 || y < -10) continue;

            int count = s.AxType[t] % 100;
            double angle = s.ATm[t] * GameState.Pai / 180.0 / 2.0;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);

            for (int tt = 0; tt <= count; tt++)
            {
                int ox = (int)(tt * 18 * cos);
                int oy = (int)(tt * 18 * sin);
                int cx = x / 100 + (at == 87 ? ox : -ox);
                int cy = y / 100 + oy;
                g.FillEllipse(fireBrush, cx - 8, cy - 8, 16, 16);
                g.DrawEllipse(Pens.Black, cx - 8, cy - 8, 16, 16);
            }
        }
    }

    private static void RenderMessageBox(Graphics g, GameState s, AssetManager assets)
    {
        const int bx = 60;
        const int by = 40;
        int h = s.TMsgY / 100;

        if (s.TMsgType == 1 || s.TMsgType == 2)
        {
            g.FillRectangle(Brushes.Black, bx, by, 360, h);
            g.DrawRectangle(Pens.White, bx, by, 360, h);
        }

        if (s.TMsgType == 2)
        {
            Font font = assets.GetFont(20);
            void Line(string text, int row) => g.DrawString(text, font, Brushes.White, bx + 6, by + 6 + row * 24);

            switch (s.TMsg)
            {
                case 0:
                    Line("テスト　hoge", 0);
                    break;
                case 1:
                    Line("ステージ 1 より", 0);
                    Line("特殊的なものが増えたので", 1);
                    Line("気をつけてくれよ〜", 2);
                    Line("後、アイテムの一部を利用するかも…", 4);
                    Line("                       ちく より", 6);
                    break;
                case 2:
                    Line("            ？が必要です ", 3);
                    Line("                         m9(^Д^)", 6);
                    break;
                case 3:
                    Line("   別にコインに意味ないけどね ", 3);
                    Line("                      (・ω・ )ﾉｼ", 6);
                    break;
                case 4:
                    Line("この先に隠しブロックがあります ", 2);
                    Line("注意してください !!", 4);
                    break;
                case 5:
                    Line(" 前回よりも難易度を下げましたので", 1);
                    Line(" 気楽にプレイしてください    ", 3);
                    Line("                       ちく より", 6);
                    break;
                case 6:
                    Line(" そこにいる敵のそばによると、      ", 1);
                    Line(" 自分と一緒にジャンプしてくれます。", 2);
                    Line("   可愛いですね。                  ", 3);
                    break;
                case 7:
                    Line(" あの敵は連れて来れましたか?、     ", 1);
                    Line(" 連れて来れなかった貴方は、        ", 2);
                    Line(" そこの落とし穴から Let's dive!    ", 3);
                    break;
                case 8:
                    Line("そんな容易に", 1);
                    Line("ヒントに頼るもんじゃないぜ", 2);
                    Line("ほら、さっさと次行きな!!", 3);
                    break;
                case 9:
                    Line(" 正真正銘のファイナルステージ。    ", 1);
                    Line(" クリアすれば遂にエンディング!!    ", 2);
                    Line(" その土管から戻ってもいいんだぜ?   ", 3);
                    break;
                case 10:
                    Line(" 床が凍ってるから、すっごい滑るよ。", 1);
                    break;
                case 100:
                    Line("え？私ですか？ ", 0);
                    Line("いやぁ、ただの通りすがりの", 2);
                    Line("ヒントブロックですよ〜", 3);
                    Line("決して怪しいブロックじゃないですよ", 5);
                    Line("                          (…チッ)", 6);
                    break;
            }
        }
        else if (s.TMsgType == 3)
        {
            int remH = ((14 * 1200 + 1500) / 100) - h;
            if (remH > 0)
            {
                g.FillRectangle(Brushes.Black, bx, by + h, 360, remH);
                g.DrawRectangle(Pens.White, bx, by + h, 360, remH);
            }
        }
    }

    private static string GetPlayerMessage(int type) => type switch
    {
        1 => "お、おいしい!!",
        2 => "毒は無いが……",
        3 => "刺さった!!",
        10 => "食べるべきではなかった!!",
        11 => "俺は燃える男だ!!",
        50 => "体が……焼ける……",
        51 => "たーまやー!!",
        52 => "見事にオワタ",
        53 => "足が、足がぁ!!",
        54 => "流石は摂氏800度!!",
        55 => "溶岩と合体したい……",
        _ => string.Empty
    };

    private static string GetEnemyMessage(int type) => type switch
    {
        1001 => "ヤッフー!!",
        1002 => "え?俺勝っちゃったの?",
        1003 => "貴様の死に場所はここだ!",
        1004 => "二度と会う事もないだろう",
        1005 => "俺、最強!!",
        1006 => "一昨日来やがれ!!",
        1007 => "漢に後退の二文字は無い!!",
        1008 => "ハッハァ!!",
        1011 => "ヤッフー!!",
        1012 => "え?俺勝っちゃったの?",
        1013 => "貴様の死に場所はここだ!",
        1014 => "身の程知らずが……",
        1015 => "油断が死を招く",
        1016 => "おめでたい奴だ",
        1017 => "屑が!!",
        1018 => "無謀な……",
        1021 => "ヤッフー!!",
        1022 => "え?俺勝っちゃったの?",
        1023 => "二度と会う事もないだろう",
        1024 => "身の程知らずが……",
        1025 => "僕は……負けない!!",
        1026 => "貴様に見切れる筋は無い",
        1027 => "今死ね、すぐ死ね、骨まで砕けろ!!",
        1028 => "任務完了!!",
        1031 => "ヤッフー!!",
        1032 => "え?俺勝っちゃったの?",
        1033 => "貴様の死に場所はここだ!",
        1034 => "身の程知らずが……",
        1035 => "油断が死を招く",
        1036 => "おめでたい奴だ",
        1037 => "屑が!!",
        1038 => "無謀な……",
        15 => "鉄壁!!よって、無敵!!",
        16 => "丸腰で勝てるとでも?",
        17 => "パリイ!!",
        18 => "自業自得だ",
        20 => "Zzz",
        21 => "ク、クマー",
        24 => "?",
        25 => "食べるべきではなかった!!",
        30 => "うめぇ!!",
        31 => "ブロックを侮ったな?",
        32 => "シャキーン",
        50 => "波動砲!!",
        85 => "裏切られたとでも思ったか?",
        86 => "ポールアターック!!",
        _ => string.Empty
    };

    private static void DrawEdgeString(Graphics g, string text, Font font, Brush fill, int x, int y)
    {
        g.DrawString(text, font, Brushes.Black, x - 1, y - 1);
        g.DrawString(text, font, Brushes.Black, x, y - 1);
        g.DrawString(text, font, Brushes.Black, x + 1, y - 1);
        g.DrawString(text, font, Brushes.Black, x - 1, y);
        g.DrawString(text, font, Brushes.Black, x + 1, y);
        g.DrawString(text, font, Brushes.Black, x - 1, y + 1);
        g.DrawString(text, font, Brushes.Black, x, y + 1);
        g.DrawString(text, font, Brushes.Black, x + 1, y + 1);
        g.DrawString(text, font, fill, x, y);
    }

    private static void DrawSprite(Graphics g, AssetManager assets, int index, int group, int x, int y, bool mirror = false)
    {
        Bitmap? spr = assets.GetSprite(index, group, mirror);
        if (spr != null)
        {
            g.DrawImageUnscaled(spr, x, y);
        }
    }

    private static void DrawSpriteVertFlipped(Graphics g, AssetManager assets, int index, int group, int centerX, int centerY)
    {
        Bitmap? spr = assets.GetSpriteVertFlipped(index, group);
        if (spr != null)
        {
            g.DrawImageUnscaled(spr, centerX - spr.Width / 2, centerY - spr.Height / 2);
        }
    }
}

using System;

namespace Syobon.Core;

/// <summary>
/// Complete stage data (1-1 through 3-1 including all sub-stages, traps, lifts, and spawners)
/// automatically converted from C++ original source/main.cpp:5127-10403.
/// </summary>
public static class StageData
{
    public static void LoadStageP(SyobonSimulation sim)
    {
        GameState s = sim.State;
        int t = 0;
        int tt = 0;
        _ = tt;

            s.ScrollX = 3600 * 100;
        //byte stagedate[16][801];
        //byte stagedate2[16][801];
        //1-レンガ,2-コイン,3-空,4-土台//5-6地面//7-隠し//
        //1-1
            if (s.Sta == 1 && s.Stb == 1 && s.Stc == 0) {
        //new byte stagedate[16][801]={
        //                                                                                                                                                                                     中間
        	LoadGrid(s, Grid1);
        //追加情報
        	sim.Tyobi(8 * 29, 9 * 29 - 12, 100);
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(13 * 29, 9 * 29 - 12, 102);
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(14 * 29, 5 * 29 - 12, 101);
        	sim.Tyobi(35 * 29, 8 * 29 - 12, 110);
        	sim.Tyobi(47 * 29, 9 * 29 - 12, 103);
        	sim.Tyobi(59 * 29, 9 * 29 - 12, 112);
        	sim.Tyobi(67 * 29, 9 * 29 - 12, 104);
        	s.SCo = 0;
        	t = s.SCo;
        	s.Sa[t] = 20 * 29 * 100 + 500;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 5000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 100;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 54 * 29 * 100 - 500;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 7000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 101;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 112 * 29 * 100 + 1000;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 117 * 29 * 100;
        	s.Sb[t] = (2 * 29 - 12) * 100 - 1500;
        	s.Sc[t] = 15000;
        	s.Sd[t] = 3000;
        	s.SType[t] = 103;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 125 * 29 * 100;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 9000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 101;
        	s.SCo++;
        //t=sco;sa[t]=77*29*100;sb[t]=(6*29-12)*100-1500;sc[t]=12000;sd[t]=3000;stype[t]=103;sco++;
        	t = 28;
        	s.Sa[t] = 29 * 29 * 100 + 500;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 49 * 29 * 100;
        	s.Sb[t] = (5 * 29 - 12) * 100;
        	s.Sc[t] = 9000 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 51;
        	s.SgType[t] = 0;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 72 * 29 * 100;
        	s.Sb[t] = (13 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 5 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 52;
        	s.SCo++;
        	s.BCo = 0;
        	t = s.BCo;
        	s.Ba[t] = 27 * 29 * 100;
        	s.Bb[t] = (9 * 29 - 12) * 100;
        	s.BType[t] = 0;
        	s.BxType[t] = 0;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 103 * 29 * 100;
        	s.Bb[t] = (5 * 29 - 12 + 10) * 100;
        	s.BType[t] = 80;
        	s.BxType[t] = 0;
        	s.BCo++;
        //t=bco;ba[t]=13*29*100;bb[t]=(5*29-12)*100;btype[t]=81;bxtype[t]=0;bco++;
            }				//sta1
        //1-2(地上)
            if (s.Sta == 1 && s.Stb == 2 && s.Stc == 0) {
        //マリ　地上　入れ
        //Mix_HaltMusic();
        	sim.BgmChange((BgmId)1);
        //PlaySoundMem(oto[0],DX_PLAYTYPE_LOOP) ;
        	s.ScrollX = 0 * 100;
        //ma=3000;mb=3000;
        	LoadGrid(s, Grid2);
        	s.TCo = 0;
        //ヒント1
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(4 * 29, 9 * 29 - 12, 300);
        //tyobi(7*29,9*29-12,300);
        //毒1
        	sim.Tyobi(13 * 29, 8 * 29 - 12, 114);
        //t=28;
        	s.SCo = 0;
        	t = s.SCo;
        	s.Sa[t] = 14 * 29 * 100 + 500;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 1;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 12 * 29 * 100;
        	s.Sb[t] = (11 * 29 - 12) * 100;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 6000 - 200;
        	s.SType[t] = 40;
        	s.SxType[t] = 0;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 14 * 29 * 100 + 1000;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 5000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 100;
        	s.SxType[t] = 1;
        	s.SCo++;
        //ブロックもどき
        //t=bco;ba[t]=7*29*100;bb[t]=(9*29-12)*100;btype[t]=82;bxtype[t]=0;bco++;
            }				//sta2
        //1-2-1(地下)
            if (s.Sta == 1 && s.Stb == 2 && s.Stc == 1) {
        //マリ　地下　入れ
        	sim.BgmChange((BgmId)2);
        	s.ScrollX = 4080 * 100;
        	s.Ma = 6000;
        	s.Mb = 3000;
        	s.StageColor = 2;
        	LoadGrid(s, Grid3);
        //{ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 0, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}
        	s.TCo = 0;
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(7 * 29, 9 * 29 - 12, 102);
        	sim.Tyobi(10 * 29, 9 * 29 - 12, 101);
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(49 * 29, 9 * 29 - 12, 114);
        	for (t = 0; t >= -7; t--) {
        	    sim.Tyobi(53 * 29, t * 29 - 12, 1);
        	}
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(80 * 29, 5 * 29 - 12, 104);
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(78 * 29, 5 * 29 - 12, 102);
        //txtype[tco]=1;tyobi(11*29,9*29-12,114);//毒1
        	s.SCo = 0;
        	t = s.SCo;
        	s.Sa[t] = 2 * 29 * 100;
        	s.Sb[t] = (13 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 1 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 52;
        	s.SCo++;
        //t=sco;sa[t]=19*29*100;sb[t]=(13*29-12)*100;sc[t]=3000*1-1;sd[t]=3000;stype[t]=52;sco++;
        	t = s.SCo;
        	s.Sa[t] = 24 * 29 * 100;
        	s.Sb[t] = (13 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 1 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 52;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 43 * 29 * 100 + 500;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SxType[t] = 1;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 53 * 29 * 100 + 500;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SxType[t] = 2;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 129 * 29 * 100;
        	s.Sb[t] = (7 * 29 - 12) * 100;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 6000 - 200;
        	s.SType[t] = 40;
        	s.SxType[t] = 2;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 154 * 29 * 100;
        	s.Sb[t] = 3000;
        	s.Sc[t] = 9000;
        	s.Sd[t] = 3000;
        	s.SType[t] = 102;
        	s.SxType[t] = 7;
        	s.SCo++;
        //ブロックもどき
        	t = 27;
        	s.Sa[t] = 69 * 29 * 100;
        	s.Sb[t] = (1 * 29 - 12) * 100;
        	s.Sc[t] = 9000 * 2 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 51;
        	s.SxType[t] = 0;
        	s.SgType[t] = 0;
        	s.SCo++;
        	t = 28;
        	s.Sa[t] = 66 * 29 * 100;
        	s.Sb[t] = (1 * 29 - 12) * 100;
        	s.Sc[t] = 9000 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 51;
        	s.SxType[t] = 1;
        	s.SgType[t] = 0;
        	s.SCo++;
        	t = 29;
        	s.Sa[t] = 66 * 29 * 100;
        	s.Sb[t] = (-2 * 29 - 12) * 100;
        	s.Sc[t] = 9000 * 3 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 51;
        	s.SxType[t] = 2;
        	s.SgType[t] = 0;
        	s.SCo++;
        //26 ファイアー土管
        	t = 26;
        	s.Sa[t] = 103 * 29 * 100 - 1500;
        	s.Sb[t] = (9 * 29 - 12) * 100 - 2000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 3000;
        	s.SType[t] = 180;
        	s.SxType[t] = 0;
        	s.Sr[t] = 0;
        	s.SgType[t] = 48;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 102 * 29 * 100;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 2;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 123 * 29 * 100;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 5 - 1;
        	s.Sd[t] = 3000 * 5;
        	s.SType[t] = 52;
        	s.SxType[t] = 1;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 131 * 29 * 100;
        	s.Sb[t] = (1 * 29 - 12) * 100;
        	s.Sc[t] = 4700;
        	s.Sd[t] = 3000 * 8 - 700;
        	s.SType[t] = 1;
        	s.SxType[t] = 0;
        	s.SCo++;
        //t=sco;sa[t]=44*29*100;sb[t]=-6000;sc[t]=9000;sd[t]=70000;stype[t]=102;sco++;
        //オワタゾーン
        	t = s.SCo;
        	s.Sa[t] = 143 * 29 * 100;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 5;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 148 * 29 * 100;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 5;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 153 * 29 * 100;
        	s.Sb[t] = (9 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 12000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 5;
        	s.SCo++;
        	s.BCo = 0;
        	t = s.BCo;
        	s.Ba[t] = 18 * 29 * 100;
        	s.Bb[t] = (10 * 29 - 12) * 100;
        	s.BType[t] = 82;
        	s.BxType[t] = 1;
        	s.BCo++;
        //t=bco;ba[t]=52*29*100;bb[t]=(2*29-12)*100;btype[t]=82;bxtype[t]=1;bco++;
        	t = s.BCo;
        	s.Ba[t] = 51 * 29 * 100 + 1000;
        	s.Bb[t] = (2 * 29 - 12 + 10) * 100;
        	s.BType[t] = 80;
        	s.BxType[t] = 1;
        	s.BCo++;
        //？ボール
        	t = s.BCo;
        	s.Ba[t] = 96 * 29 * 100 + 100;
        	s.Bb[t] = (10 * 29 - 12) * 100;
        	s.BType[t] = 105;
        	s.BxType[t] = 0;
        	s.BCo++;
        //リフト
        	s.SrCo = 0;
        	t = s.SrCo;
        	s.Sra[t] = 111 * 29 * 100;
        	s.Srb[t] = (8 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 5;
        	s.Sre[t] = -300;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 111 * 29 * 100;
        	s.Srb[t] = (0 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 5;
        	s.Sre[t] = -300;
        	s.SrCo++;
        	t = 10;
        	s.Sra[t] = 116 * 29 * 100;
        	s.Srb[t] = (4 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 1;
        	s.SrActType[t] = 5;
        	s.Sre[t] = 300;
        	s.SrCo++;
        	t = 11;
        	s.Sra[t] = 116 * 29 * 100;
        	s.Srb[t] = (12 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 1;
        	s.SrActType[t] = 5;
        	s.Sre[t] = 300;
        	s.SrCo++;
        //ヒント1
        //tyobi(4*29,9*29-12,300);
        //tyobi(7*29,9*29-12,300);
        //毒1
        //tyobi(13*29,8*29-12,114);
        //t=28;
        //sco=0;
        //t=sco;
        //sa[t]=14*29*100+500;sb[t]=(9*29-12)*100;sc[t]=6000;sd[t]=12000-200;stype[t]=50;sxtype[t]=1;sco++;
        //stagedatex[0][0];
            }				//sta1-2-1
        //1-2(地上)
            if (s.Sta == 1 && s.Stb == 2 && s.Stc == 2) {
        //マリ　地上　入れ
        //Mix_HaltMusic();
        	sim.BgmChange((BgmId)1);
        //PlaySoundMem(oto[0],DX_PLAYTYPE_LOOP) ;
        	s.ScrollX = 900 * 100;
        	s.Ma = 7500;
        	s.Mb = 3000 * 9;
        	LoadGrid(s, Grid4);
        	t = s.SCo;
        	s.Sa[t] = 5 * 29 * 100 + 500;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SxType[t] = 8;
        	s.SCo++;
        //空飛ぶ土管
        	t = 28;
        	s.Sa[t] = 44 * 29 * 100 + 500;
        	s.Sb[t] = (10 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 9000 - 200;
        	s.SType[t] = 50;
        	s.SCo++;
        //ポールもどき
        	s.BCo = 0;
        	t = s.BCo;
        	s.Ba[t] = 19 * 29 * 100;
        	s.Bb[t] = (2 * 29 - 12) * 100;
        	s.BType[t] = 85;
        	s.BxType[t] = 0;
        	s.BCo++;
            }				//sta2
        //必要BGM+SE
        //1-3(地上)
            if (s.Sta == 1 && s.Stb == 3 && s.Stc == 6) {
        	s.Stc = 0;
            }
            if (s.Sta == 1 && s.Stb == 3 && s.Stc == 0) {
        //Mix_HaltMusic();
        	sim.BgmChange((BgmId)1);
        //PlaySoundMem(oto[0],DX_PLAYTYPE_LOOP) ;
        	s.ScrollX = 3900 * 100;
        //ma=3000;mb=3000;
        	LoadGrid(s, Grid5);
        	s.TCo = 0;
        	sim.Tyobi(22 * 29, 3 * 29 - 12, 1);
        //毒1
        	sim.Tyobi(54 * 29, 9 * 29 - 12, 116);
        //音符+
        	sim.Tyobi(18 * 29, 14 * 29 - 12, 117);
        	sim.Tyobi(19 * 29, 14 * 29 - 12, 117);
        	sim.Tyobi(20 * 29, 14 * 29 - 12, 117);
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(61 * 29, 9 * 29 - 12, 101);	//5
        	sim.Tyobi(74 * 29, 9 * 29 - 12, 7);	//6
        //ヒント2
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(28 * 29, 9 * 29 - 12, 300);	//7
        //ファイア
        	s.TxType[s.TCo] = 3;
        	sim.Tyobi(7 * 29, 9 * 29 - 12, 101);
        //ヒント3
        	s.TxType[s.TCo] = 4;
        	sim.Tyobi(70 * 29, 8 * 29 - 12, 300);	//9
        //もろいぶろっく×３
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(58 * 29, 13 * 29 - 12, 115);
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(59 * 29, 13 * 29 - 12, 115);
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(60 * 29, 13 * 29 - 12, 115);
        //ヒントブレイク
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(111 * 29, 6 * 29 - 12, 301);
        //ジャンプ
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(114 * 29, 9 * 29 - 12, 120);
        //ファイア
        //tyobi(7*29,9*29-12,101);
        	s.BCo = 0;
        	t = s.BCo;
        	s.Ba[t] = 101 * 29 * 100;
        	s.Bb[t] = (5 * 29 - 12) * 100;
        	s.BType[t] = 4;
        	s.BxType[t] = 1;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 146 * 29 * 100;
        	s.Bb[t] = (10 * 29 - 12) * 100;
        	s.BType[t] = 6;
        	s.BxType[t] = 1;
        	s.BCo++;
        	t = s.SCo;
        	s.Sa[t] = 9 * 29 * 100;
        	s.Sb[t] = (13 * 29 - 12) * 100;
        	s.Sc[t] = 9000 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 52;
        	s.SCo++;
        //t=sco;sa[t]=58*29*100;sb[t]=(13*29-12)*100;sc[t]=9000-1;sd[t]=3000;stype[t]=52;sco++;
        //土管
        	t = s.SCo;
        	s.Sa[t] = 65 * 29 * 100 + 500;
        	s.Sb[t] = (10 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 9000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 1;
        	s.SCo++;
        //t=28;sa[t]=65*29*100;sb[t]=(10*29-12)*100;sc[t]=6000;sd[t]=9000-200;stype[t]=50;sco++;
        //トラップ
        	t = s.SCo;
        	s.Sa[t] = 74 * 29 * 100;
        	s.Sb[t] = (8 * 29 - 12) * 100 - 1500;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 3000;
        	s.SType[t] = 103;
        	s.SxType[t] = 1;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 96 * 29 * 100 - 3000;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 9000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SxType[t] = 10;
        	s.SCo++;
        //ポール砲
        	t = s.SCo;
        	s.Sa[t] = 131 * 29 * 100 - 1500;
        	s.Sb[t] = (1 * 29 - 12) * 100 - 3000;
        	s.Sc[t] = 15000;
        	s.Sd[t] = 14000;
        	s.SType[t] = 104;
        	s.SCo++;
        //？ボール
        	t = s.BCo;
        	s.Ba[t] = 10 * 29 * 100 + 100;
        	s.Bb[t] = (11 * 29 - 12) * 100;
        	s.BType[t] = 105;
        	s.BxType[t] = 1;
        	s.BCo++;
        //ブロックもどき
        	t = s.BCo;
        	s.Ba[t] = 43 * 29 * 100;
        	s.Bb[t] = (11 * 29 - 12) * 100;
        	s.BType[t] = 82;
        	s.BxType[t] = 1;
        	s.BCo++;
        //t=bco;ba[t]=146*29*100;bb[t]=(12*29-12)*100;btype[t]=82;bxtype[t]=1;bco++;
        //うめぇ
        	t = s.BCo;
        	s.Ba[t] = 1 * 29 * 100;
        	s.Bb[t] = (2 * 29 - 12 + 10) * 100 - 1000;
        	s.BType[t] = 80;
        	s.BxType[t] = 0;
        	s.BCo++;
        //リフト
        	s.SrCo = 0;
        	t = s.SrCo;
        	s.Sra[t] = 33 * 29 * 100;
        	s.Srb[t] = (3 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 1;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 39 * 29 * 100 - 2000;
        	s.Srb[t] = (6 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 1;
        	s.Sre[t] = 0;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 45 * 29 * 100 + 1500;
        	s.Srb[t] = (10 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 2;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 95 * 29 * 100;
        	s.Srb[t] = (7 * 29 - 12) * 100;
        	s.Src[t] = 180 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 10;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 104 * 29 * 100;
        	s.Srb[t] = (9 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 12;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 117 * 29 * 100;
        	s.Srb[t] = (3 * 29 - 12) * 100;
        	s.Src[t] = 90 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 1;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 15;
        	s.SrCo++;
        	t = s.SrCo;
        	s.Sra[t] = 124 * 29 * 100;
        	s.Srb[t] = (5 * 29 - 12) * 100;
        	s.Src[t] = 210 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.Sre[t] = 0;
        	s.SrSp[t] = 10;
        	s.SrCo++;
        	if (s.StagePoint == 1) {
        	    s.StagePoint = 0;
        	    s.Ma = 4500;
        	    s.Mb = -3000;
        	    s.Tyuukan = 0;
        	}
            }				//sta3
        //1-3(地下)
            if (s.Sta == 1 && s.Stb == 3 && s.Stc == 1) {
        //マリ　地上　入れ
        //Mix_HaltMusic();
        	sim.BgmChange((BgmId)2);
        //PlaySoundMem(oto[0],DX_PLAYTYPE_LOOP) ;
        	s.ScrollX = 0 * 100;
        	s.Ma = 6000;
        	s.Mb = 6000;
        	s.StageColor = 2;
        	LoadGrid(s, Grid6);
        	s.TCo = 0;
        //tyobi(15*29,12*29-12,111);
        	s.Stc = 0;
            }				//sta3
        //1-3(空中)
            if (s.Sta == 1 && s.Stb == 3 && s.Stc == 5) {
        	s.StageColor = 3;
        	sim.BgmChange((BgmId)3);
        	s.ScrollX = 0 * 100;
        	s.Ma = 3000;
        	s.Mb = 33000;
        	s.StagePoint = 1;
        	LoadGrid(s, Grid7);
        	s.SCo = 0;
        	t = s.SCo;
        	s.Sa[t] = 14 * 29 * 100 - 5;
        	s.Sb[t] = (11 * 29 - 12) * 100;
        	s.Sc[t] = 6000;
        	s.Sd[t] = 15000 - 200;
        	s.SType[t] = 50;
        	s.SxType[t] = 1;
        	s.SCo++;
        //t=sco;sa[t]=12*29*100;sb[t]=(11*29-12)*100;sc[t]=3000;sd[t]=6000-200;stype[t]=40;sxtype[t]=0;sco++;
        //t=sco;sa[t]=14*29*100+1000;sb[t]=-6000;sc[t]=5000;sd[t]=70000;stype[t]=100;sxtype[t]=1;sco++;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(12 * 29, 4 * 29 - 12, 112);
        //ヒント3
        	s.TxType[s.TCo] = 3;
        	sim.Tyobi(12 * 29, 8 * 29 - 12, 300);
        //txtype[tco]=0;tyobi(13*29,4*29-12,110);
        //stc=0;
            }				//sta5
        //1-4(地下)
            if (s.Sta == 1 && s.Stb == 4 && s.Stc == 0) {
        //マリ　地上　入れ
        //Mix_HaltMusic();
        	sim.BgmChange((BgmId)4);
        //PlaySoundMem(oto[0],DX_PLAYTYPE_LOOP) ;
        	s.ScrollX = 4400 * 100;
        	s.Ma = 12000;
        	s.Mb = 6000;
        	s.StageColor = 4;
        	LoadGrid(s, Grid8);
        	s.SCo = 0;		//sco=140;
        	t = s.SCo;
        	s.Sa[t] = 35 * 29 * 100 - 1500 + 750;
        	s.Sb[t] = (8 * 29 - 12) * 100 - 1500;
        	s.Sc[t] = 1500;
        	s.Sd[t] = 3000;
        	s.SType[t] = 105;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 67 * 29 * 100;
        	s.Sb[t] = (4 * 29 - 12) * 100;
        	s.Sc[t] = 9000 - 1;
        	s.Sd[t] = 3000 * 1 - 1;
        	s.SType[t] = 51;
        	s.SxType[t] = 3;
        	s.SgType[t] = 0;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 73 * 29 * 100;
        	s.Sb[t] = (13 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 1 - 1;
        	s.Sd[t] = 3000;
        	s.SType[t] = 52;
        	s.SCo++;
        //t=sco;sa[t]=79*29*100;sb[t]=(13*29-12)*100;sc[t]=30*3*100-1;sd[t]=6000-200;stype[t]=51;sxtype[t]=4;sco++;
        //t=sco;sa[t]=83*29*100;sb[t]=(-2*29-12)*100;sc[t]=30*5*100-1;sd[t]=3000-200;stype[t]=51;sxtype[t]=4;sco++;
        	t = s.SCo;
        	s.Sa[t] = 123 * 29 * 100;
        	s.Sb[t] = (1 * 29 - 12) * 100;
        	s.Sc[t] = 30 * 6 * 100 - 1 + 0;
        	s.Sd[t] = 3000 - 200;
        	s.SType[t] = 51;
        	s.SxType[t] = 10;
        	s.SCo++;
        //スクロール消し
        	t = s.SCo;
        	s.Sa[t] = 124 * 29 * 100 + 3000;
        	s.Sb[t] = (2 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 1 - 1;
        	s.Sd[t] = 300000;
        	s.SType[t] = 102;
        	s.SxType[t] = 20;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 148 * 29 * 100 + 1000;
        	s.Sb[t] = (-12 * 29 - 12) * 100;
        	s.Sc[t] = 3000 * 1 - 1;
        	s.Sd[t] = 300000;
        	s.SType[t] = 102;
        	s.SxType[t] = 30;
        	s.SCo++;
        //3連星
        	t = s.SCo;
        	s.Sa[t] = 100 * 29 * 100 + 1000;
        	s.Sb[t] = -6000;
        	s.Sc[t] = 3000;
        	s.Sd[t] = 70000;
        	s.SType[t] = 102;
        	s.SxType[t] = 12;
        	s.SCo++;
        //地面1
        	t = s.SCo;
        	s.Sa[t] = 0 * 29 * 100 - 0;
        	s.Sb[t] = 9 * 29 * 100 + 1700;
        	s.Sc[t] = 3000 * 7 - 1;
        	s.Sd[t] = 3000 * 5 - 1;
        	s.SType[t] = 200;
        	s.SxType[t] = 0;
        	s.SCo++;
        	t = s.SCo;
        	s.Sa[t] = 11 * 29 * 100;
        	s.Sb[t] = -1 * 29 * 100 + 1700;
        	s.Sc[t] = 3000 * 8 - 1;
        	s.Sd[t] = 3000 * 4 - 1;
        	s.SType[t] = 200;
        	s.SxType[t] = 0;
        	s.SCo++;
        	s.BCo = 0;
        	t = s.BCo;
        	s.Ba[t] = 8 * 29 * 100 - 1400;
        	s.Bb[t] = (2 * 29 - 12) * 100 + 500;
        	s.BType[t] = 86;
        	s.BxType[t] = 0;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 42 * 29 * 100 - 1400;
        	s.Bb[t] = (-2 * 29 - 12) * 100 + 500;
        	s.BType[t] = 86;
        	s.BxType[t] = 0;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 29 * 29 * 100 + 1500;
        	s.Bb[t] = (7 * 29 - 12) * 100 + 1500;
        	s.BType[t] = 87;
        	s.BxType[t] = 105;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 47 * 29 * 100 + 1500;
        	s.Bb[t] = (9 * 29 - 12) * 100 + 1500;
        	s.BType[t] = 87;
        	s.BxType[t] = 110;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 70 * 29 * 100 + 1500;
        	s.Bb[t] = (9 * 29 - 12) * 100 + 1500;
        	s.BType[t] = 87;
        	s.BxType[t] = 105;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 66 * 29 * 100 + 1501;
        	s.Bb[t] = (4 * 29 - 12) * 100 + 1500;
        	s.BType[t] = 87;
        	s.BxType[t] = 101;
        	s.BCo++;
        	t = s.BCo;
        	s.Ba[t] = 85 * 29 * 100 + 1501;
        	s.Bb[t] = (4 * 29 - 12) * 100 + 1500;
        	s.BType[t] = 87;
        	s.BxType[t] = 105;
        	s.BCo++;
        //ステルスうめぇ
        	t = s.BCo;
        	s.Ba[t] = 57 * 29 * 100;
        	s.Bb[t] = (2 * 29 - 12 + 10) * 100 - 500;
        	s.BType[t] = 80;
        	s.BxType[t] = 1;
        	s.BCo++;
        //ブロックもどき
        	t = s.BCo;
        	s.Ba[t] = 77 * 29 * 100;
        	s.Bb[t] = (5 * 29 - 12) * 100;
        	s.BType[t] = 82;
        	s.BxType[t] = 2;
        	s.BCo++;
        //ボス
        	t = s.BCo;
        	s.Ba[t] = 130 * 29 * 100;
        	s.Bb[t] = (8 * 29 - 12) * 100;
        	s.BType[t] = 30;
        	s.BxType[t] = 0;
        	s.BCo++;
        //クックル
        	t = s.BCo;
        	s.Ba[t] = 142 * 29 * 100;
        	s.Bb[t] = (10 * 29 - 12) * 100;
        	s.BType[t] = 31;
        	s.BxType[t] = 0;
        	s.BCo++;
        //マグマ
        	s.NCo = 0;
        	s.Na[s.NCo] = 7 * 29 * 100 - 300;
        	s.Nb[s.NCo] = 14 * 29 * 100 - 1200;
        	s.NType[s.NCo] = 6;
        	s.NCo++;
        	if (s.NCo >= GameConstants.NMax)
        	    s.NCo = 0;
        	s.Na[s.NCo] = 41 * 29 * 100 - 300;
        	s.Nb[s.NCo] = 14 * 29 * 100 - 1200;
        	s.NType[s.NCo] = 6;
        	s.NCo++;
        	if (s.NCo >= GameConstants.NMax)
        	    s.NCo = 0;
        	s.Na[s.NCo] = 149 * 29 * 100 - 1100;
        	s.Nb[s.NCo] = 10 * 29 * 100 - 600;
        	s.NType[s.NCo] = 100;
        	s.NCo++;
        	if (s.NCo >= GameConstants.NMax)
        	    s.NCo = 0;
        	s.TCo = 0;
        //ON-OFFブロック
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(29 * 29, 3 * 29 - 12, 130);
        //1-2
        	sim.Tyobi(34 * 29, 9 * 29 - 12, 5);
        	sim.Tyobi(35 * 29, 9 * 29 - 12, 5);
        //隠し
        	sim.Tyobi(55 * 29 + 15, 6 * 29 - 12, 7);
        //tyobi(62*29,9*29-12,2);
        //隠しON-OFF
        	s.TxType[s.TCo] = 10;
        	sim.Tyobi(50 * 29, 9 * 29 - 12, 114);
        //ヒント3
        	s.TxType[s.TCo] = 5;
        	sim.Tyobi(1 * 29, 5 * 29 - 12, 300);
        //ファイア
        	s.TxType[s.TCo] = 3;
        	sim.Tyobi(86 * 29, 9 * 29 - 12, 101);
        //キノコなし　普通
        //txtype[tco]=2;tyobi(81*29,1*29-12,5);
        //音符
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(86 * 29, 6 * 29 - 12, 117);
        //もろいぶろっく×３
        	for (t = 0; t <= 2; t++) {
        	    s.TxType[s.TCo] = 3;
        	    sim.Tyobi((79 + t) * 29, 13 * 29 - 12, 115);
        	}
        //ジャンプ
        	s.TxType[s.TCo] = 3;
        	sim.Tyobi(105 * 29, 11 * 29 - 12, 120);
        //毒1
        	s.TxType[s.TCo] = 3;
        	sim.Tyobi(109 * 29, 7 * 29 - 12, 102);
        //デフラグ
        	s.TxType[s.TCo] = 4;
        	sim.Tyobi(111 * 29, 7 * 29 - 12, 101);
        //剣
        	sim.Tyobi(132 * 29, 8 * 29 - 12 - 3, 140);
        	sim.Tyobi(131 * 29, 9 * 29 - 12, 141);
        //メロン
        	sim.Tyobi(161 * 29, 12 * 29 - 12, 142);
        //ファイアバー強化
        	sim.Tyobi(66 * 29, 4 * 29 - 12, 124);
        //リフト
        	s.SrCo = 0;
        	t = s.SrCo;
        	s.Sra[t] = 93 * 29 * 100;
        	s.Srb[t] = (10 * 29 - 12) * 100;
        	s.Src[t] = 60 * 100;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 1;
        	s.Sre[t] = 0;
        	s.SrCo++;
        	t = 20;
        	s.Sra[t] = 119 * 29 * 100 + 300;
        	s.Srb[t] = (10 * 29 - 12) * 100;
        	s.Src[t] = 12 * 30 * 100 + 1000;
        	s.SrType[t] = 0;
        	s.SrActType[t] = 0;
        	s.SrSp[t] = 21;
        	s.Sre[t] = 0;
        	s.SrCo++;
        	s.Stc = 0;
            }				//sta4
            if (s.Sta == 2 && s.Stb == 1 && s.Stc == 0) {	// 2-1
        	s.Ma = 5600;
        	s.Mb = 32000;
        	sim.BgmChange((BgmId)1);
        	s.StageColor = 1;
        	s.ScrollX = 2900 * (113 - 19);
        	//
        	LoadGrid(s, Grid9);
        	//追加情報
        	s.TCo = 0;
        	//
        	s.TxType[s.TCo] = 6;
        	sim.Tyobi(1 * 29, 9 * 29 - 12, 300);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(40 * 29, 9 * 29 - 12, 110);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 7;
        	sim.Tyobi(79 * 29, 7 * 29 - 12, 300);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 2;
        	sim.Tyobi(83 * 29, 7 * 29 - 12, 102);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(83 * 29, 2 * 29 - 12, 114);
        	s.TCo += 1;
        	//
        	for (int i = -1; i > -7; i -= 1) {
        	    sim.Tyobi(85 * 29, i * 29 - 12, 4);
        	    s.TCo += 1;
        	}
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 30 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 12000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 51 * 29 * 100;
        	s.Sb[s.SCo] = (4 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 51;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 84 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 105 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 15000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.BCo = 0;
        	//
        	s.Ba[s.BCo] = 6 * 29 * 100;
        	s.Bb[s.BCo] = (3 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 13 * 29 * 100;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100;
        	s.BType[s.BCo] = 4;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 23 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 25 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 27 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 88 * 29 * 100;
        	s.Bb[s.BCo] = (12 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
            }
            if (s.Sta == 2 && s.Stb == 2 && s.Stc == 0) {	//2-2(地上)
        	sim.BgmChange((BgmId)1);
        	s.StageColor = 1;
        	s.ScrollX = 2900 * (19 - 19);
        	//
        	LoadGrid(s, Grid10);
        	//
        	s.Sa[s.SCo] = 14 * 29 * 100 + 200;
        	s.Sb[s.SCo] = -6000;
        	s.Sc[s.SCo] = 5000;
        	s.Sd[s.SCo] = 70000;
        	s.SType[s.SCo] = 100;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 12 * 29 * 100 + 1200;
        	s.Sb[s.SCo] = -6000;
        	s.Sc[s.SCo] = 7000;
        	s.Sd[s.SCo] = 70000;
        	s.SType[s.SCo] = 101;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 12 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SgType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 14 * 29 * 100;
        	s.Sb[s.SCo] = (9 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000;
        	s.Sd[s.SCo] = 12000 - 200;
        	s.SType[s.SCo] = 50;
        	s.SxType[s.SCo] = 1;
        	s.SCo += 1;
        	//
        	sim.Tyobi(6 * 29, 9 * 29 - 12, 110);
        	//
            }
            if (s.Sta == 2 && s.Stb == 2 && s.Stc == 1) {	//2-2(地下)
        	sim.BgmChange((BgmId)2);
        	s.StageColor = 2;
        	s.Ma = 7500;
        	s.Mb = 9000;
        	s.ScrollX = 2900 * (137 - 19);
        //
        	LoadGrid(s, Grid11);
        	//
        	s.BCo = 0;
        	s.Ba[s.BCo] = 32 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (-2 * 29 - 12) * 100 + 500;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = (31 * 29 - 12) * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 7;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 38 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 38 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 42 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 42 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 46 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 46 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 58 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 66 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 76 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (-2 * 29 - 12) * 100 + 500;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 2 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 300000 - 6001;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 3 * 29 * 100;
        	s.Sb[s.SCo] = (7 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 3000;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 105;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 107 * 29 * 100;
        	s.Sb[s.SCo] = (9 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 24000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 1;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 111 * 29 * 100;
        	s.Sb[s.SCo] = (7 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 3000;
        	s.Sd[s.SCo] = 6000 - 200;
        	s.SType[s.SCo] = 40;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 113 * 29 * 100 + 1100;
        	s.Sb[s.SCo] = (0 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 4700;
        	s.Sd[s.SCo] = 27000 - 1000;
        	s.SType[s.SCo] = 0;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 128 * 29 * 100;
        	s.Sb[s.SCo] = (9 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 24000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 1;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 131 * 29 * 100;
        	s.Sb[s.SCo] = (9 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 3000;
        	s.Sd[s.SCo] = 6000 - 200;
        	s.SType[s.SCo] = 40;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 133 * 29 * 100 + 1100;
        	s.Sb[s.SCo] = (0 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 4700;
        	s.Sd[s.SCo] = 32000;
        	s.SType[s.SCo] = 0;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.TCo = 0;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(0 * 29, 0 * 29 - 12, 4);
        	s.TCo = 1;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(2 * 29, 9 * 29 - 12, 4);
        	s.TCo = 2;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(3 * 29, 9 * 29 - 12, 4);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(5 * 29, 9 * 29 - 12, 115);
        	s.TCo += 1;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(6 * 29, 9 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(5 * 29, 10 * 29 - 12, 115);
        	s.TCo += 1;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(6 * 29, 10 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(5 * 29, 11 * 29 - 12, 115);
        	s.TCo += 1;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(6 * 29, 11 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(5 * 29, 12 * 29 - 12, 115);
        	s.TCo += 1;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(6 * 29, 12 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(70 * 29, 7 * 29 - 12, 115);
        	s.TCo += 1;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(71 * 29, 7 * 29 - 12, 115);
        	s.TCo += 1;
        	//
            }
            if (s.Sta == 2 && s.Stb == 2 && s.Stc == 2) {	// 2-2 地上
        //
        	sim.BgmChange((BgmId)1);
        	s.StageColor = 1;
        	s.ScrollX = 2900 * (36 - 19);
        	s.Ma = 7500;
        	s.Mb = 3000 * 9;
        //
        	LoadGrid(s, Grid12);
        	//
        	s.BCo = 0;
        	s.Ba[s.BCo] = 9 * 29 * 100;
        	s.Bb[s.BCo] = (12 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 10 * 29 * 100;
        	s.Bb[s.BCo] = (11 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 11 * 29 * 100;
        	s.Bb[s.BCo] = (10 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 12 * 29 * 100;
        	s.Bb[s.BCo] = (9 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 13 * 29 * 100;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 14 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 15 * 29 * 100;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 16 * 29 * 100;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 17 * 29 * 100;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 18 * 29 * 100;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 19 * 29 * 100;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 20 * 29 * 100;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
            }
        //
            if (s.Sta == 2 && s.Stb == 3 && s.Stc == 0) {	// 2-3
        	s.Ma = 7500;
        	s.Mb = 3000 * 8;
        	sim.BgmChange((BgmId)1);
        	s.StageColor = 1;
        	s.ScrollX = 2900 * (126 - 19);
        	//
        	LoadGrid(s, Grid13);
        	//
        	s.TCo = 0;
        	s.TxType[s.TCo] = 0;
        	for (int i = -1; i > -7; i -= 1) {
        	    sim.Tyobi(55 * 29, i * 29 - 12, 4);
        	    s.TCo += 1;
        	}
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(64 * 29, 12 * 29 - 12, 120);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(66 * 29, 3 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(67 * 29, 3 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(68 * 29, 3 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 8;
        	sim.Tyobi(60 * 29, 6 * 29 - 12, 300);
        	s.TCo += 1;
        	s.SCo = 0;
        	s.Ba[s.SCo] = (102 * 29 - 12) * 100;
        	s.Bb[s.SCo] = (10 * 29 - 12) * 100;
        	s.BType[s.SCo] = 50;
        	s.BxType[s.SCo] = 1;
        	s.SCo += 1;
        	//
        	s.SrCo = 0;
        	s.Sra[s.SrCo] = 1 * 29 * 100;
        	s.Srb[s.SrCo] = (10 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 5 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 1;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 10;
        	s.SrCo++;
        	//
        	s.Sra[s.SrCo] = 18 * 29 * 100;
        	s.Srb[s.SrCo] = (4 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 3 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 10;
        	s.SrCo++;
        	//
        	s.Sra[s.SrCo] = 35 * 29 * 100;
        	s.Srb[s.SrCo] = (4 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 5 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 10;
        	s.SrCo++;
        	//
        	s.Sra[s.SrCo] = 35 * 29 * 100;
        	s.Srb[s.SrCo] = (8 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 5 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 10;
        	s.SrCo++;
        	//
        	s.Sra[s.SrCo] = 94 * 29 * 100;
        	s.Srb[s.SrCo] = (6 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 3 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 1;
        	s.SrCo++;
        	//
            }
        //
            if (s.Sta == 2 && s.Stb == 4 && (s.Stc == 0 || s.Stc == 10 || s.Stc == 12)) {	// 2-4(1番)
        	if (s.Stc == 0) {
        	    s.Ma = 7500;
        	    s.Mb = 3000 * 4;
        	} else {
        	    s.Ma = 19500;
        	    s.Mb = 3000 * 11;
        	    s.Stc = 0;
        	}
        	sim.BgmChange((BgmId)4);
        	s.StageColor = 4;
        	s.ScrollX = 2900 * (40 - 19);
        	//
        	LoadGrid(s, Grid14);
        	//
        	s.TCo = 0;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(0 * 29, -1 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(4 * 29, -1 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(1 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(6 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(7 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.BCo = 0;
        	s.Ba[s.BCo] = 2 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (-2 * 29 - 12) * 100 + 500;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 20 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (5 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 17 * 29 * 100;
        	s.Sb[s.SCo] = (9 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 21000 - 1;
        	s.Sd[s.SCo] = 3000 - 1;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 27 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000;
        	s.Sd[s.SCo] = 6000;
        	s.SType[s.SCo] = 50;
        	s.SxType[s.SCo] = 6;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 34 * 29 * 100;
        	s.Sb[s.SCo] = (5 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000;
        	s.Sd[s.SCo] = 30000;
        	s.SType[s.SCo] = 50;
        	s.SxType[s.SCo] = 1;
        	s.SCo += 1;
        	//
            }
            if (s.Sta == 2 && s.Stb == 4 && s.Stc == 1) {	// 2-4(2番)
        	s.Ma = 4500;
        	s.Mb = 3000 * 11;
        	sim.BgmChange((BgmId)4);
        	s.StageColor = 4;
        	s.ScrollX = 2900 * (21 - 19);
        	//
        	LoadGrid(s, Grid15);
        	//
        	s.TCo = 0;
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(12 * 29, 13 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(13 * 29, 13 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(14 * 29, 13 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 6 * 29 * 100;
        	s.Sb[s.SCo] = (6 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 18000 - 1;
        	s.Sd[s.SCo] = 6000 - 1;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 12 * 29 * 100;
        	s.Sb[s.SCo] = (8 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000 - 1;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 15 * 29 * 100;
        	s.Sb[s.SCo] = (11 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 3000;
        	s.Sd[s.SCo] = 6000;
        	s.SType[s.SCo] = 40;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 17 * 29 * 100 + 1100;
        	s.Sb[s.SCo] = (0 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 4700;
        	s.Sd[s.SCo] = 38000;
        	s.SType[s.SCo] = 0;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
            }
            if (s.Sta == 2 && s.Stb == 4 && s.Stc == 2) {	// 2-4(3番)
        	s.Ma = 4500;
        	s.Mb = 3000 * 11;
        	sim.BgmChange((BgmId)5);	//6
        	s.StageColor = 4;
        	s.ScrollX = 2900 * (128 - 19);
        	//
        	LoadGrid(s, Grid16);
        	//
        	s.TCo = 0;
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(1 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(2 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 9;
        	sim.Tyobi(3 * 29, 4 * 29 - 12, 300);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(32 * 29, 9 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(76 * 29, 14 * 29 - 12, 5);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(108 * 29, 11 * 29 - 12, 141);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(109 * 29, 10 * 29 - 12 - 3, 140);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 0;
        	sim.Tyobi(121 * 29, 10 * 29 - 12, 142);
        	s.TCo += 1;
        	//
        	s.BCo = 0;
        	s.Ba[s.BCo] = 0 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 2 * 29 * 100;
        	s.Bb[s.BCo] = (0 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 3 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 6 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 9 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 107;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 25 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (2 * 29 - 12) * 100 - 400;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 40 * 29 * 100;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 42 * 29 * 100;
        	s.Bb[s.BCo] = (8 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 43 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 47 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 57 * 29 * 100;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 77 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (2 * 29 - 12) * 100 - 400;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 83 * 29 * 100 - 1400;
        	s.Bb[s.BCo] = (2 * 29 - 12) * 100 - 400;
        	s.BType[s.BCo] = 86;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 88 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (9 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 88 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (9 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 90 * 29 * 100;
        	s.Bb[s.BCo] = (9 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 107 * 29 * 100;
        	s.Bb[s.BCo] = (10 * 29 - 12) * 100;
        	s.BType[s.BCo] = 30;
        	s.BxType[s.BCo] = 0;
        	s.BCo += 1;
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 13 * 29 * 100;
        	s.Sb[s.SCo] = (8 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 33000 - 1;
        	s.Sd[s.SCo] = 3000 - 1;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 13 * 29 * 100;
        	s.Sb[s.SCo] = (0 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 33000 - 1;
        	s.Sd[s.SCo] = 3000 - 1;
        	s.SType[s.SCo] = 51;
        	s.SxType[s.SCo] = 3;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 10 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000;
        	s.Sd[s.SCo] = 6000;
        	s.SType[s.SCo] = 50;
        	s.SxType[s.SCo] = 6;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 46 * 29 * 100;
        	s.Sb[s.SCo] = (12 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000 - 1;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 2;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 58 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 6000;
        	s.Sd[s.SCo] = 6000;
        	s.SType[s.SCo] = 50;
        	s.SxType[s.SCo] = 6;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 101 * 29 * 100 - 1500;
        	s.Sb[s.SCo] = (10 * 29 - 12) * 100 - 3000;
        	s.Sc[s.SCo] = 12000;
        	s.Sd[s.SCo] = 12000;
        	s.SType[s.SCo] = 104;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 102 * 29 * 100 + 3000;
        	s.Sb[s.SCo] = (2 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 3000 - 1;
        	s.Sd[s.SCo] = 300000;
        	s.SType[s.SCo] = 102;
        	s.SxType[s.SCo] = 20;
        	s.SCo += 1;
        	//
        	s.SrCo = 0;
        	s.Sra[s.SrCo] = 74 * 29 * 100 - 1500;
        	s.Srb[s.SrCo] = (7 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 2 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 1;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 0;
        	s.SrCo = 20;
        	//
        	s.Sra[s.SrCo] = 97 * 29 * 100;
        	s.Srb[s.SrCo] = (12 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 12 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 21;
        	s.SrCo += 1;
        	//
            }
            if (s.Sta == 3 && s.Stb == 1 && s.Stc == 0) {	// 3-1
        	s.Ma = 5600;
        	s.Mb = 32000;
        	sim.BgmChange((BgmId)1);
        	s.StageColor = 5;
        	s.ScrollX = 2900 * (112 - 19);
        	LoadGrid(s, Grid17);
        	//追加情報
        	s.TCo = 0;
        	//
        	s.TxType[s.TCo] = 10;
        	sim.Tyobi(2 * 29, 9 * 29 - 12, 300);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(63 * 29, 13 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.TxType[s.TCo] = 1;
        	sim.Tyobi(64 * 29, 13 * 29 - 12, 115);
        	s.TCo += 1;
        	//
        	s.SCo = 0;
        	s.Sa[s.SCo] = 13 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.Sa[s.SCo] = 84 * 29 * 100;
        	s.Sb[s.SCo] = (13 * 29 - 12) * 100;
        	s.Sc[s.SCo] = 9000 - 1;
        	s.Sd[s.SCo] = 3000;
        	s.SType[s.SCo] = 52;
        	s.SxType[s.SCo] = 0;
        	s.SCo += 1;
        	//
        	s.BCo = 0;
        	s.Ba[s.BCo] = 108 * 29 * 100;
        	s.Bb[s.BCo] = (6 * 29 - 12) * 100;
        	s.BType[s.BCo] = 6;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 33 * 29 * 100;
        	s.Bb[s.BCo] = (10 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 36 * 29 * 100;
        	s.Bb[s.BCo] = (0 * 29 - 12) * 100;
        	s.BType[s.BCo] = 80;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 78 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 88;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 80 * 29 * 100 + 1500;
        	s.Bb[s.BCo] = (7 * 29 - 12) * 100 + 1500;
        	s.BType[s.BCo] = 87;
        	s.BxType[s.BCo] = 105;
        	s.BCo += 1;
        	//
        	s.Ba[s.BCo] = 85 * 29 * 100;
        	s.Bb[s.BCo] = (11 * 29 - 12) * 100;
        	s.BType[s.BCo] = 82;
        	s.BxType[s.BCo] = 1;
        	s.BCo += 1;
        	//
        	s.SrCo = 0;
        	s.Sra[s.SrCo] = 41 * 29 * 100;
        	s.Srb[s.SrCo] = (3 * 29 - 12) * 100;
        	s.Src[s.SrCo] = 3 * 3000;
        	s.SrType[s.SrCo] = 0;
        	s.SrActType[s.SrCo] = 0;
        	s.Sre[s.SrCo] = 0;
        	s.SrSp[s.SrCo] = 3;
        	s.SrCo = 0;
        	//
            }
    }

    private static void LoadGrid(GameState s, byte[][] rows)
    {
        Array.Clear(s.StageDate, 0, s.StageDate.Length);
        for (int r = 0; r < rows.Length && r < GameConstants.StageRows; r++)
        {
            byte[] row = rows[r];
            for (int c = 0; c < row.Length && c < GameConstants.StageLoadCols; c++)
            {
                s.StageDate[r, c] = row[c];
            }
        }
    }

    private static readonly byte[][] Grid1 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 98, 98, 1, 1, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 1, 98, 1, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 1, 98, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 1, 98, 0, 0, 0, 2, 0, 0, 2, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 40, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 4, 0, 7, 7, 7, 7, 7, 40, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 83, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 41, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 41, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 40, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 0, 0, 0, 0, 50, 0, 0, 81, 41, 0, 0, 0, 0, 0, 81, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 50, 0, 0, 51, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 4, 4, 4, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 41, 0, 0, 0, 0, 0, 50, 0, 50, 0, 0, 41, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 4, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid2 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 7 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 83, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 44, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid3 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0 },
        new byte[] { 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 4, 4, 4, 4, 4, 4, 4, 4, 4, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 98, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 44, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 54, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 7, 7, 7, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 98, 2, 2, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 7, 7, 7, 7, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 4, 4, 4, 4, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 4, 0, 51, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 1, 1, 4, 4, 4, 4, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 0, 4, 0, 0, 0, 0, 4, 0, 4, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 40, 0, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 4, 4, 4, 4, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 7, 0, 0, 0, 0, 0, 0, 0, 50, 0, 50, 0, 4, 0, 4, 0, 4, 0, 4, 0, 50, 0, 0, 4, 0, 4, 0, 4, 0, 4, 0, 0, 0, 0, 50, 50, 50, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 41, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 4, 4, 4, 4, 1, 1, 1, 1, 1, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0 },
        new byte[] { 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 0, 6, 6, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid4 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 83, 0, 0 },
        new byte[] { 0, 0, 40, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 41, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid5 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 57, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 54, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 51, 0, 0, 0, 84, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 57, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 58, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 56, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 83, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 84, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 83, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 85, 85, 0, 0, 0, 0, 0, 0, 0, 97, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 50, 0, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 0, 0, 0, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid6 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 1, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
        new byte[] { 1, 54, 0, 54, 0, 54, 0, 54, 0, 54, 0, 54, 0, 54, 0, 54, 1, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 1, 8, 8, 8, 8 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid7 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 9, 0, 9, 0, 9, 0, 9, 0, 9, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 9, 0, 9, 0, 9, 0, 9, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 9, 0, 9, 0, 9, 0, 9, 0, 9, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 0, 0, 8, 8, 8, 8, 8 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid8 =
    {
        new byte[] { 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 7, 7, 7, 7, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 3, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 3, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 7, 7, 2, 2, 7, 5, 5, 5, 5, 0, 0, 0, 3, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 59, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 59, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 40, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 41, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 86, 0, 0, 86, 0, 5, 5, 5, 5, 5, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 86, 0, 0, 86, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 86, 5, 5, 5, 5, 5, 86, 0, 0, 86, 0, 0, 5, 5, 5, 5, 5, 5, 5, 86, 0, 0, 86, 5, 5, 5, 5, 86, 0, 0, 86, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 86, 0, 5, 5, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 41, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid9 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 4, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 4, 0, 0, 0, 0, 4, 4, 4, 4, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 4, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 4, 4, 4, 4, 4, 0, 0, 4, 7, 7, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 2, 2, 98, 2, 4, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 10, 10, 0, 0, 10, 10, 10, 10, 4, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 7, 0, 4, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 7, 7, 7, 4, 4, 4, 0, 0, 0, 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 7, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 0, 50, 0, 0, 50, 81, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 81, 0, 0, 0, 0, 0, 0, 4, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 5, 5, 5 },
        new byte[] { 6, 6, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 6, 6, 0, 0, 0, 0, 0, 6, 6, 6 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid10 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 0, 0, 0 },
        new byte[] { 0, 80, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid11 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 98, 4, 4, 4, 4, 4, 4, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 98, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 0, 0, 1, 1, 1, 1, 1, 1, 0, 0, 0, 10, 10, 10, 10, 10, 10, 10, 10, 10, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 51, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 10, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 3, 0, 0, 0, 3, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 57, 0, 0, 0, 0, 0, 57, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 10, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 44, 0, 0, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 7, 7, 7, 0, 97, 0, 0, 0, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        new byte[] { 4, 7, 7, 7, 7, 7, 7, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4, 4, 0, 0, 0, 1, 1, 0, 0, 0, 0, 44, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 1, 1, 0, 0, 0, 97, 0, 0, 0, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1 },
        new byte[] { 4, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4, 0, 0, 0, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1 },
        new byte[] { 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 5, 5, 5, 0, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1 },
        new byte[] { 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 0, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 6, 6, 6, 0, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid12 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 51, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 40, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 41, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 54, 0, 0 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid13 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 7, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 56, 0, 0, 0, 0, 0, 0, 0, 0, 4, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 99, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 51, 0, 1, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 82, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 1, 0, 0, 0, 1, 7, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 10, 4, 4, 4, 0, 54, 0, 54, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 58, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 4, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 4, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 58, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 52, 0, 0, 0, 0, 4, 1, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 5, 5, 5, 5, 5 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 0, 6, 6, 6, 6, 6 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid14 =
    {
        new byte[] { 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 10, 0, 0, 0, 10, 10, 10, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 10, 10, 10, 5, 5, 5, 5, 5 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 7, 7, 7, 3, 7, 0, 7, 5, 0, 0, 5, 5, 5, 0, 58, 0, 5, 0, 0, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 59, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 59, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 5, 5, 5, 5, 5, 40, 0, 5, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 59, 0, 5, 5, 5, 5, 5 },
        new byte[] { 5, 86, 5, 5, 5, 5, 41, 0, 5, 86, 0, 0, 86, 5, 5, 5, 5, 86, 0, 0, 86, 0, 0, 86, 5, 0, 86, 5, 5, 5, 86, 0, 0, 5, 5, 5, 5, 5 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 59, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid15 =
    {
        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 98 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 7, 7, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 5, 5, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 10, 10, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 44, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 97, 0, 0, 0 },
        new byte[] { 0, 40, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 5, 5, 5 },
        new byte[] { 86, 41, 0, 86, 0, 5, 86, 0, 0, 86, 0, 5, 86, 0, 0, 86, 0, 0, 86 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid16 =
    {
        new byte[] { 5, 5, 5, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 5, 5, 5, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 5, 0, 0, 5, 0, 5, 0, 10, 10, 5, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 60, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 0, 5, 0, 5, 0, 0, 0, 5, 0, 5, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 3, 0, 5, 0, 3, 0, 0, 0, 5, 0, 5, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 5, 0, 0, 5, 0, 5, 5, 5, 0, 5, 0, 5, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 7, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 3, 0, 0, 3, 0, 0, 3, 7, 0, 3, 7, 7, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 5, 0, 5, 0, 0, 0, 5, 0, 5, 10, 10, 0, 5, 0, 5, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 7, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 5, 0, 0, 0, 5, 0, 5, 7, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 30, 0, 5, 0, 0, 0, 0, 0, 0, 7, 7, 5, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 5, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 5, 5, 5, 5, 0, 0, 5, 0, 0, 7, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 5, 0, 0, 0, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 0, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 0, 5, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 5, 59, 0, 59, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 40, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 0, 5, 0, 5, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 5, 0, 59, 0, 5, 5, 5, 5, 5, 0, 0, 0, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 5, 41, 0, 5, 86, 0, 5, 86, 0, 5, 5, 5, 5, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 5, 86, 0, 0, 86, 0, 0, 86, 5, 0, 86, 0, 5, 86, 5, 0, 5, 86, 0, 0, 5, 5, 5, 5, 86, 0, 0, 5, 86, 59, 0, 5, 5, 5, 5, 5, 86, 0, 0, 86, 5, 5, 86, 0, 0, 86, 0, 0, 86, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 86, 0, 0, 86, 0, 0, 86, 0, 0, 86, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 0, 0, 0, 0, 0, 59, 0, 59, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 59, 0, 59, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

    private static readonly byte[][] Grid17 =
    {
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 4, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 99, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 7, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 7, 7, 7, 7, 4, 0, 0, 82, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 10, 10, 0, 0, 10, 10, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 7, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 3, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 7, 4, 4, 4, 4, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 0, 0, 0, 4, 0, 7, 7, 4, 4, 4, 4, 0, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 4, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 51, 1, 0, 81, 0, 0, 1, 1, 1, 1, 1, 7, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 7, 0, 0, 4, 4, 4, 4, 4, 4, 4, 4, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 4, 4, 4, 4, 4, 4, 4 },
        new byte[] { 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 0, 0, 0, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 5, 5, 5, 5, 5, 5, 0, 0, 7, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 0, 0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },
        new byte[] { 0, 0, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0, 6, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 0, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 0, 0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6 },
        new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
    };

}

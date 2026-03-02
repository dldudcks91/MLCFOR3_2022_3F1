using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

[Serializable]
public class StageInfo
{
    public int _StageID { get; set; }
    public int _Star { get; set; }
    public int _MaxScore { get; set; }
    public bool _IsClear { get; set; }
}

[Serializable]
public class UserInfo
{
    public string _ID { get; set; }     //  유저 아이디
    public List<StageInfo> _LStageInfo { get; set; }    //  스테이지 정보
    public int _TotalScore { get; set; }    //  통합 점수
    public int _LastStage { get; set; } //  마지막으로 깬 스테이지 번호

    public int _KeyMoney { get; set; }          //  키 화폐

    //  업적용
    public int _DestroyCnt { get; set; }        //  자동차가 폭발된 횟수
    public int _ClearStageCnt { get; set; }     //  클리어한 스테이지 횟수
    public int _GetItemCnt { get; set; }        //  먹은 부품 아이템 갯수
    public int _GetOilCnt { get; set; }         //  먹은 오일 아이템 갯수
    public int _ConsumeOilCnt { get; set; }     //  소비한 오일의 양
    public int _ComboCnt { get; set; }          //  총 콤보 수
    public int _MaxCombo { get; set; }          //  최고기록 콤보 수
    public float _TotalPlayTime { get; set; }   //  누적 플레이 시간
    public int _TotalFeverCnt { get; set; }     //  누적 피버 횟수
    public int _TotalCrashCnt { get; set; }     //  누적 충돌 횟수
    public int _FailStageCnt { get; set; }      //  실패한 스테이지 횟수

    //  무한모드용
    public float _InfiBestMiles { get; set; }     //  무한모드 기록 마일
    public float _InfiTotalMiles { get; set; }    //  무한모드 총 마일

    //  멀티용
    public string _MultiID { get; set; }        //  아이디
    public int _Score { get; set; }             //  점수
    public float _Odds { get; set; }            //  승률
    public int _TotalPlayCnt { get; set; }      //  총 플레이 횟수
    public int _WinCnt { get; set; }            //  이긴 플레이 횟수
    public int _LoseCnt { get; set; }           //  진 플레이 횟수
    public int _WinningStreak { get; set; }     //  연승
    public int _LosingStreak { get; set; }      //  연패

    //  스킬
    public int _BoosterLevel { get; set; }      //  부스터 스킬
    public int _SlowLevel { get; set; }         //  슬로우 스킬
    public int _TimeLevel { get; set; }         //  시간 정복자 스킬
    public int _BumperLevel { get; set; }       //  견고한 범퍼 스킬
    public int _LuckyLevel { get; set; }        //  도로위의 행운아 스킬
    public int _MagnetLevel { get; set; }       //  자석 스킬

    public bool _IsBooster { get; set; }        //  부스터 스킬 잠금 여부
    public bool _IsSlow { get; set; }           //  슬로우 스킬 잠금 여부
    public bool _IsTime { get; set; }           //  시간 정복자 스킬 잠금 여부
    public bool _IsBumper { get; set; }         //  견고한 범퍼 스킬 잠금 여부
    public bool _IsLucky { get; set; }          //  도로위의 행운아 스킬 잠금 여부
    public bool _IsMagnet { get; set; }         //  자석 스킬 잠금 여부

    public int _DataVersion { get; set; }     //  유저 데이터 저장 버전
    public bool _IsNoADs { get; set; }      //  광고 제거 구입 유무
    public int _ADsCount { get; set; }      //  광고를 보기 위한 유저의 플레이 횟수

    //  업적
    // achievement_achi_01 - 이제 게임을 시작하지
    public bool achievement_achi_01 { get; set; }
    // achievement_achi_02 - 운전의 달인 (누적 점수)
    public bool achievement_achi_02_1 { get; set; }
    public bool achievement_achi_02_2 { get; set; }
    public bool achievement_achi_02_3 { get; set; }
    public bool achievement_achi_02_4 { get; set; }
    public bool achievement_achi_02_5 { get; set; }
    // achievement_achi_03 - 오래된 친구 (누적 플레이 시간)
    public bool achievement_achi_03_1 { get; set; }
    public bool achievement_achi_03_2 { get; set; }
    public bool achievement_achi_03_3 { get; set; }
    public bool achievement_achi_03_4 { get; set; }
    public bool achievement_achi_03_5 { get; set; }
    // achievement_achi_04 - 많을 수록 좋잖아? (누적 오일)
    public bool achievement_achi_04_1 { get; set; }
    public bool achievement_achi_04_2 { get; set; }
    public bool achievement_achi_04_3 { get; set; }
    public bool achievement_achi_04_4 { get; set; }
    public bool achievement_achi_04_5 { get; set; }
    public bool achievement_achi_04_6 { get; set; }
    // achievement_achi_05 - 뛰어난 추격자 (스테이지 넘버)
    public bool achievement_achi_05_1 { get; set; }
    public bool achievement_achi_05_2 { get; set; }
    public bool achievement_achi_05_3 { get; set; }
    public bool achievement_achi_05_4 { get; set; }
    public bool achievement_achi_05_5 { get; set; }
    // achievement_achi_06 - 달려!달려! (누적 피버)
    public bool achievement_achi_06_1 { get; set; }
    public bool achievement_achi_06_2 { get; set; }
    public bool achievement_achi_06_3 { get; set; }
    public bool achievement_achi_06_4 { get; set; }
    public bool achievement_achi_06_5 { get; set; }
    // achievement_achi_07 - 콤보 마스터 (최고 콤보)
    public bool achievement_achi_07_1 { get; set; }
    public bool achievement_achi_07_2 { get; set; }
    public bool achievement_achi_07_3 { get; set; }
    public bool achievement_achi_07_4 { get; set; }
    public bool achievement_achi_07_5 { get; set; }
    // achievement_achi_08 - 부품 수집가 (누적 획득 아이템)
    public bool achievement_achi_08_1 { get; set; }
    public bool achievement_achi_08_2 { get; set; }
    public bool achievement_achi_08_3 { get; set; }
    public bool achievement_achi_08_4 { get; set; }
    public bool achievement_achi_08_5 { get; set; }
    public bool achievement_achi_08_6 { get; set; }
    // achievement_achi_09 - 조심해 (누적 차량 충돌 횟수)
    public bool achievement_achi_09_1 { get; set; }
    public bool achievement_achi_09_2 { get; set; }
    public bool achievement_achi_09_3 { get; set; }
    public bool achievement_achi_09_4 { get; set; }
    public bool achievement_achi_09_5 { get; set; }
    public bool achievement_achi_09_6 { get; set; }
    // achievement_achi_10 - 끊기있는 도전자 (실패 누적 횟수)
    public bool achievement_achi_10_1 { get; set; }
    public bool achievement_achi_10_2 { get; set; }
    public bool achievement_achi_10_3 { get; set; }
    public bool achievement_achi_10_4 { get; set; }
    public bool achievement_achi_10_5 { get; set; }
    // achievement_achi_11 - 반가운 손님
    public bool achievement_achi_11 { get; set; }
    // achievement_achi_13 - 승자의 여유 (대전모드 누적 승리)
    public bool achievement_achi_13_1 { get; set; }
    public bool achievement_achi_13_2 { get; set; }
    public bool achievement_achi_13_3 { get; set; }
    public bool achievement_achi_13_4 { get; set; }
    public bool achievement_achi_13_5 { get; set; }
    // achievement_achi_14 - 무한 질주 (무한모드 최고 마일) 추가 키
    public bool achievement_achi_14_1 { get; set; }
    public bool achievement_achi_14_2 { get; set; }
    public bool achievement_achi_14_3 { get; set; }
    public bool achievement_achi_14_4 { get; set; }
    public bool achievement_achi_14_5 { get; set; }
}

public struct UserKeyInfo
{
    public bool _IsSaved { get; set; }
    public int _KeyMoney { get; set; }          //  키머니
}

public struct UserInfiInfo
{
    public bool _IsSaved { get; set; }
    public float _Miles { get; set; }
    public int _KeyValue { get; set; }
}

public struct MultiUserInfo
{
    public bool _IsSaved { get; set; }
    public int _Score { get; set; }             //  점수
    public float _Odds { get; set; }            //  승률
    public int _TotalPlayCnt { get; set; }      //  총 플레이 횟수
    public int _WinCnt { get; set; }            //  이긴 플레이 횟수
    public int _LoseCnt { get; set; }           //  진 플레이 횟수
    public int _WinningStreak { get; set; }     //  연승
    public int _LosingStreak { get; set; }      //  연패
    public int _KeyMoney { get; set; }          //  키 갯수
}

public struct SkillUserInfo
{
    public bool _IsSaved { get; set; }

    public int _BoosterLevel { get; set; }      //  부스터 스킬
    public int _SlowLevel { get; set; }         //  슬로우 스킬
    public int _TimeLevel { get; set; }         //  시간 정복자 스킬
    public int _BumperLevel { get; set; }       //  견고한 범퍼 스킬
    public int _LuckyLevel { get; set; }        //  도로위의 행운아 스킬
    public int _MagnetLevel { get; set; }       //  자석 스킬
}

public struct StageClearedUserInfo
{
    public bool _IsSaved { get; set; }
    public int _Stage { get; set; }         //  그 스테이지의 번호
    public int _Score { get; set; }         //  그 스테이지에서 받은 점수
    public int _DestoryCnt { get; set; }    //  그 스테이지에서 폭발된 횟수
    public int _GetItemCnt { get; set; }    //  그 스테이지에서 먹은 부품 아이템 갯수
    public int _GetOilCnt { get; set; }     //  그 스테이지에서 먹은 오일 아이템 갯수
    public int _ConsumeOilCnt { get; set; } //  그 스테이지에서 소비한 오일의 양
    public int _ComboCnt { get; set; }      //  그 스테이지에서 달성한 총 콤보 수
    public int _MaxCombo { get; set; }      //  그 스테이지에서 달성한 최고기록 콤보 수
    public bool _IsClear { get; set; }      //  그 스테이지의 클리어 여부 v

    public float _PlayTime { get; set; }    //  그 스테이지에서 플레이 타임 v
    public int _FeverCnt { get; set; }      //  그 스테이지에서 활성화된 피버의 횟수 v
    public bool _IsTime { get; set; }       //  시간이 부족하여 스테이지를 실패함
    public bool _IsOil { get; set; }        //  오일이 부족하여 스테이지를 실패함
    public bool _IsDestroy { get; set; }    //  폭파되어 스테이지를 실패함
    public int _CrashCnt { get; set; }      //  충돌한 횟수
}

public class UserDataManager : MonoSingleton<UserDataManager>
{
    public UserInfo _UserInfo = new UserInfo();
    public float _PlayTime = 0;

    // achievement_achi_01 - 이제 게임을 시작하지
    public int achievement_achi_01 = 0;
    // achievement_achi_02 - 운전의 달인 (누적 점수)
    public int achievement_achi_02_1 = 5000;
    public int achievement_achi_02_2 = 15000;
    public int achievement_achi_02_3 = 30000;
    public int achievement_achi_02_4 = 100000;
    public int achievement_achi_02_5 = 200000;
    // achievement_achi_03 - 오래된 친구 (누적 플레이 시간)
    public int achievement_achi_03_1 = 3600;
    public int achievement_achi_03_2 = 18000;
    public int achievement_achi_03_3 = 36000;
    public int achievement_achi_03_4 = 72000;
    public int achievement_achi_03_5 = 86400;
    // achievement_achi_04 - 많을 수록 좋잖아? (누적 오일)
    public int achievement_achi_04_1 = 20;
    public int achievement_achi_04_2 = 100;
    public int achievement_achi_04_3 = 500;
    public int achievement_achi_04_4 = 1000;
    public int achievement_achi_04_5 = 2000;
    public int achievement_achi_04_6 = 4000;
    // achievement_achi_05 - 뛰어난 추격자 (스테이지 넘버)
    public int achievement_achi_05_1 = 20;
    public int achievement_achi_05_2 = 40;
    public int achievement_achi_05_3 = 60;
    public int achievement_achi_05_4 = 80;
    public int achievement_achi_05_5 = 100;
    // achievement_achi_06 - 달려!달려! (누적 피버)
    public int achievement_achi_06_1 = 10;
    public int achievement_achi_06_2 = 50;
    public int achievement_achi_06_3 = 150;
    public int achievement_achi_06_4 = 300;
    public int achievement_achi_06_5 = 500;
    // achievement_achi_07 - 콤보 마스터 (최고 콤보)
    public int achievement_achi_07_1 = 10;
    public int achievement_achi_07_2 = 15;
    public int achievement_achi_07_3 = 20;
    public int achievement_achi_07_4 = 23;
    public int achievement_achi_07_5 = 26;
    // achievement_achi_08 - 부품 수집가 (누적 획득 아이템)
    public int achievement_achi_08_1 = 1000;
    public int achievement_achi_08_2 = 5000;
    public int achievement_achi_08_3 = 10000;
    public int achievement_achi_08_4 = 15000;
    public int achievement_achi_08_5 = 30000;
    public int achievement_achi_08_6 = 50000;
    // achievement_achi_09 - 조심해 (누적 차량 충돌 횟수)
    public int achievement_achi_09_1 = 100;
    public int achievement_achi_09_2 = 1000;
    public int achievement_achi_09_3 = 5000;
    public int achievement_achi_09_4 = 10000;
    public int achievement_achi_09_5 = 20000;
    public int achievement_achi_09_6 = 40000;
    // achievement_achi_10 - 끊기있는 도전자 (실패 누적 횟수)
    public int achievement_achi_10_1 = 10;
    public int achievement_achi_10_2 = 50;
    public int achievement_achi_10_3 = 150;
    public int achievement_achi_10_4 = 300;
    public int achievement_achi_10_5 = 500;
    // achievement_achi_11 - 반가운 손님
    public int achievement_achi_11 = 0;
    // achievement_achi_13 - 승자의 여유 (대전모드 누적 승리)
    public int achievement_achi_13_1 = 10;
    public int achievement_achi_13_2 = 50;
    public int achievement_achi_13_3 = 150;
    public int achievement_achi_13_4 = 300;
    public int achievement_achi_13_5 = 500;
    // achievement_achi_14 - 무한 질주 (무한모드 최고 마일) 추가 키
    public int achievement_achi_14_1 = 1000;
    public int achievement_achi_14_2 = 2000;
    public int achievement_achi_14_3 = 3000;
    public int achievement_achi_14_4 = 4000;
    public int achievement_achi_14_5 = 5000;

    //  유저 데이터 초기화
    public void InitUserInfo()
    {
        _UserInfo = new UserInfo();

        _UserInfo._ID = "GUEST";
        _UserInfo._TotalScore = 0;
        _UserInfo._LastStage = 0;
        _UserInfo._LStageInfo = new List<StageInfo>();

        for (int i = 0; i < 100; i++)
        {
            StageInfo temp_stageinfo = new StageInfo();
            temp_stageinfo._StageID = i + 1;
            temp_stageinfo._MaxScore = 0;
            temp_stageinfo._IsClear = false;
            temp_stageinfo._Star = 0;

            _UserInfo._LStageInfo.Add(temp_stageinfo);
        }

        _UserInfo._KeyMoney = 0;

        _UserInfo._DestroyCnt = 0;
        _UserInfo._ClearStageCnt = 0;
        _UserInfo._GetItemCnt = 0;
        _UserInfo._GetOilCnt = 0;
        _UserInfo._ConsumeOilCnt = 0;
        _UserInfo._ComboCnt = 0;
        _UserInfo._MaxCombo = 0;

        _UserInfo._InfiBestMiles = 0;
        _UserInfo._InfiTotalMiles = 0;

        _UserInfo._MultiID = "";
        _UserInfo._Score = 0;
        _UserInfo._Odds = 0;
        _UserInfo._TotalPlayCnt = 0;
        _UserInfo._WinCnt = 0;
        _UserInfo._LoseCnt = 0;
        _UserInfo._WinningStreak = 0;
        _UserInfo._LosingStreak = 0;

        //  스킬
        _UserInfo._BoosterLevel = 0;        //  부스터 스킬
        _UserInfo._SlowLevel = 0;           //  슬로우 스킬
        _UserInfo._TimeLevel = 0;           //  시간 정복자 스킬
        _UserInfo._BumperLevel = 0;         //  견고한 범퍼 스킬
        _UserInfo._LuckyLevel = 0;          //  도로위의 행운아 스킬
        _UserInfo._MagnetLevel = 0;         //  자석 스킬

        _UserInfo._IsBooster = true;
        _UserInfo._IsSlow = true;
        _UserInfo._IsTime = true;
        _UserInfo._IsBumper = true;
        _UserInfo._IsLucky = true;
        _UserInfo._IsMagnet = true;

        _UserInfo._DataVersion = 0;         //  데이타 버전
        _UserInfo._IsNoADs = false;
        _UserInfo._ADsCount = 0;

        //  업적

        // achievement_achi_01 - 이제 게임을 시작하지
        _UserInfo.achievement_achi_01 = false;
        // achievement_achi_02 - 운전의 달인 (누적 점수)
        _UserInfo.achievement_achi_02_1 = false;
        _UserInfo.achievement_achi_02_2 = false;
        _UserInfo.achievement_achi_02_3 = false;
        _UserInfo.achievement_achi_02_4 = false;
        _UserInfo.achievement_achi_02_5 = false;
        // achievement_achi_03 - 오래된 친구 (누적 플레이 시간)
        _UserInfo.achievement_achi_03_1 = false;
        _UserInfo.achievement_achi_03_2 = false;
        _UserInfo.achievement_achi_03_3 = false;
        _UserInfo.achievement_achi_03_4 = false;
        _UserInfo.achievement_achi_03_5 = false;
        // achievement_achi_04 - 많을 수록 좋잖아? (누적 오일)
        _UserInfo.achievement_achi_04_1 = false;
        _UserInfo.achievement_achi_04_2 = false;
        _UserInfo.achievement_achi_04_3 = false;
        _UserInfo.achievement_achi_04_4 = false;
        _UserInfo.achievement_achi_04_5 = false;
        _UserInfo.achievement_achi_04_6 = false;
        // achievement_achi_05 - 뛰어난 추격자 (스테이지 넘버)
        _UserInfo.achievement_achi_05_1 = false;
        _UserInfo.achievement_achi_05_2 = false;
        _UserInfo.achievement_achi_05_3 = false;
        _UserInfo.achievement_achi_05_4 = false;
        _UserInfo.achievement_achi_05_5 = false;
        // achievement_achi_06 - 달려!달려! (누적 피버)
        _UserInfo.achievement_achi_06_1 = false;
        _UserInfo.achievement_achi_06_2 = false;
        _UserInfo.achievement_achi_06_3 = false;
        _UserInfo.achievement_achi_06_4 = false;
        _UserInfo.achievement_achi_06_5 = false;
        // achievement_achi_07 - 콤보 마스터 (최고 콤보)
        _UserInfo.achievement_achi_07_1 = false;
        _UserInfo.achievement_achi_07_2 = false;
        _UserInfo.achievement_achi_07_3 = false;
        _UserInfo.achievement_achi_07_4 = false;
        _UserInfo.achievement_achi_07_5 = false;
        // achievement_achi_08 - 부품 수집가 (누적 획득 아이템)
        _UserInfo.achievement_achi_08_1 = false;
        _UserInfo.achievement_achi_08_2 = false;
        _UserInfo.achievement_achi_08_3 = false;
        _UserInfo.achievement_achi_08_4 = false;
        _UserInfo.achievement_achi_08_5 = false;
        _UserInfo.achievement_achi_08_6 = false;
        // achievement_achi_09 - 조심해 (누적 차량 충돌 횟수)
        _UserInfo.achievement_achi_09_1 = false;
        _UserInfo.achievement_achi_09_2 = false;
        _UserInfo.achievement_achi_09_3 = false;
        _UserInfo.achievement_achi_09_4 = false;
        _UserInfo.achievement_achi_09_5 = false;
        _UserInfo.achievement_achi_09_6 = false;
        // achievement_achi_10 - 끊기있는 도전자 (실패 누적 횟수)
        _UserInfo.achievement_achi_10_1 = false;
        _UserInfo.achievement_achi_10_2 = false;
        _UserInfo.achievement_achi_10_3 = false;
        _UserInfo.achievement_achi_10_4 = false;
        _UserInfo.achievement_achi_10_5 = false;
        // achievement_achi_11 - 반가운 손님
        _UserInfo.achievement_achi_11 = false;
        // achievement_achi_13 - 승자의 여유 (대전모드 누적 승리)
        _UserInfo.achievement_achi_13_1 = false;
        _UserInfo.achievement_achi_13_2 = false;
        _UserInfo.achievement_achi_13_3 = false;
        _UserInfo.achievement_achi_13_4 = false;
        _UserInfo.achievement_achi_13_5 = false;
        // achievement_achi_14 - 무한 질주 (무한모드 최고 마일) 추가 키
        _UserInfo.achievement_achi_14_1 = false;
        _UserInfo.achievement_achi_14_2 = false;
        _UserInfo.achievement_achi_14_3 = false;
        _UserInfo.achievement_achi_14_4 = false;
        _UserInfo.achievement_achi_14_5 = false;

        GameInfoManager.instance._GNS = GoogleNetworkState.LOAD_INITSUCCESS;
    }

    public override void Init()
    {
        DontDestroyOnLoad(this);
    }

    public bool CompareStageMaxscore(int stageid, int score)
    {
        if (_UserInfo._LStageInfo[stageid - 1]._MaxScore <= score)
            return true;
        else
            return false;
    }

    //  스테이지 정보 갱신
    public void SetUserStageInfo(int stageid, int star, int maxscore, bool isclear)
    {
        if (CompareStageMaxscore(stageid, maxscore))
        {
            _UserInfo._LStageInfo[stageid - 1]._MaxScore = maxscore;
            SetUserTotalScore();
        }

        _UserInfo._LStageInfo[stageid - 1]._Star = star;
        _UserInfo._LStageInfo[stageid - 1]._IsClear = isclear;
    }

    //  유저 토탈 점수 갱신
    public void SetUserTotalScore()
    {
        int temp_totalscore = 0;

        for (int i = 0; i < _UserInfo._LStageInfo.Count; i++)
            temp_totalscore += _UserInfo._LStageInfo[i]._MaxScore;

        _UserInfo._TotalScore = temp_totalscore;
    }

    //  유저 라스트 스테이지 정보 갱신
    public void SetUserLastStage()
    {
        //int temp_Stage = 0;

        for (int i = 0; i < _UserInfo._LStageInfo.Count; i++)
        {
            if (!_UserInfo._LStageInfo[i]._IsClear)
            {
                _UserInfo._LastStage = i;
            }
        }
    }

    //  유저 라스트 스테이지 정보 참조
    public int GetUserLastStage()
    {
        //int temp_Stage = 0;

        //for (int i = 0; i < _UserInfo._LStageInfo.Count; i++)
        //{
        //    if (!_UserInfo._LStageInfo[i]._IsClear)
        //        temp_Stage = i;
        //}

        return _UserInfo._LastStage;
    }

    //  업적 정보 갱신
    public void RenewalUserAchievement(ACHIEVEMENT achievement)
    {
        switch (achievement)
        {
            case ACHIEVEMENT.NONE: break;
            // achievement_achi_01 - 이제 게임을 시작하지
            case ACHIEVEMENT.START_GAME: _UserInfo.achievement_achi_01 = true; break;
            // achievement_achi_02 - 운전의 달인 (누적 점수)
            case ACHIEVEMENT.DRIVER_MASTER_1: _UserInfo.achievement_achi_02_1 = true; break;
            case ACHIEVEMENT.DRIVER_MASTER_2: _UserInfo.achievement_achi_02_2 = true; break;
            case ACHIEVEMENT.DRIVER_MASTER_3: _UserInfo.achievement_achi_02_3 = true; break;
            case ACHIEVEMENT.DRIVER_MASTER_4: _UserInfo.achievement_achi_02_4 = true; break;
            case ACHIEVEMENT.DRIVER_MASTER_5: _UserInfo.achievement_achi_02_5 = true; break;
            // achievement_achi_03 - 오래된 친구 (누적 플레이 시간)
            case ACHIEVEMENT.OLD_FRIEND_1: _UserInfo.achievement_achi_03_1 = true; break;
            case ACHIEVEMENT.OLD_FRIEND_2: _UserInfo.achievement_achi_03_2 = true; break;
            case ACHIEVEMENT.OLD_FRIEND_3: _UserInfo.achievement_achi_03_3 = true; break;
            case ACHIEVEMENT.OLD_FRIEND_4: _UserInfo.achievement_achi_03_4 = true; break;
            case ACHIEVEMENT.OLD_FRIEND_5: _UserInfo.achievement_achi_03_5 = true; break;
            // achievement_achi_04 - 많을 수록 좋잖아? (누적 오일)
            case ACHIEVEMENT.THE_MORE_1: _UserInfo.achievement_achi_04_1 = true; break;
            case ACHIEVEMENT.THE_MORE_2: _UserInfo.achievement_achi_04_2 = true; break;
            case ACHIEVEMENT.THE_MORE_3: _UserInfo.achievement_achi_04_3 = true; break;
            case ACHIEVEMENT.THE_MORE_4: _UserInfo.achievement_achi_04_4 = true; break;
            case ACHIEVEMENT.THE_MORE_5: _UserInfo.achievement_achi_04_5 = true; break;
            case ACHIEVEMENT.THE_MORE_6: _UserInfo.achievement_achi_04_6 = true; break;
            // achievement_achi_05 - 뛰어난 추격자 (스테이지 넘버)
            case ACHIEVEMENT.OUTSTANDING_CHASER_1: _UserInfo.achievement_achi_05_1 = true; break;
            case ACHIEVEMENT.OUTSTANDING_CHASER_2: _UserInfo.achievement_achi_05_2 = true; break;
            case ACHIEVEMENT.OUTSTANDING_CHASER_3: _UserInfo.achievement_achi_05_3 = true; break;
            case ACHIEVEMENT.OUTSTANDING_CHASER_4: _UserInfo.achievement_achi_05_4 = true; break;
            case ACHIEVEMENT.OUTSTANDING_CHASER_5: _UserInfo.achievement_achi_05_5 = true; break;
            // achievement_achi_06 - 달려!달려! (누적 피버)
            case ACHIEVEMENT.RUNRUN_1: _UserInfo.achievement_achi_06_1 = true; break;
            case ACHIEVEMENT.RUNRUN_2: _UserInfo.achievement_achi_06_2 = true; break;
            case ACHIEVEMENT.RUNRUN_3: _UserInfo.achievement_achi_06_3 = true; break;
            case ACHIEVEMENT.RUNRUN_4: _UserInfo.achievement_achi_06_4 = true; break;
            case ACHIEVEMENT.RUNRUN_5: _UserInfo.achievement_achi_06_5 = true; break;
            // achievement_achi_07 - 콤보 마스터 (최고 콤보)
            case ACHIEVEMENT.COMBO_MASTER_1: _UserInfo.achievement_achi_07_1 = true; break;
            case ACHIEVEMENT.COMBO_MASTER_2: _UserInfo.achievement_achi_07_2 = true; break;
            case ACHIEVEMENT.COMBO_MASTER_3: _UserInfo.achievement_achi_07_3 = true; break;
            case ACHIEVEMENT.COMBO_MASTER_4: _UserInfo.achievement_achi_07_4 = true; break;
            case ACHIEVEMENT.COMBO_MASTER_5: _UserInfo.achievement_achi_07_5 = true; break;
            // achievement_achi_08 - 부품 수집가 (누적 획득 아이템)
            case ACHIEVEMENT.COLLECTOR_1: _UserInfo.achievement_achi_08_1 = true; break;
            case ACHIEVEMENT.COLLECTOR_2: _UserInfo.achievement_achi_08_2 = true; break;
            case ACHIEVEMENT.COLLECTOR_3: _UserInfo.achievement_achi_08_3 = true; break;
            case ACHIEVEMENT.COLLECTOR_4: _UserInfo.achievement_achi_08_4 = true; break;
            case ACHIEVEMENT.COLLECTOR_5: _UserInfo.achievement_achi_08_5 = true; break;
            case ACHIEVEMENT.COLLECTOR_6: _UserInfo.achievement_achi_08_6 = true; break;
            // achievement_achi_09 - 조심해 (누적 차량 충돌 횟수)
            case ACHIEVEMENT.BECAREFUL_1: _UserInfo.achievement_achi_09_1 = true; break;
            case ACHIEVEMENT.BECAREFUL_2: _UserInfo.achievement_achi_09_2 = true; break;
            case ACHIEVEMENT.BECAREFUL_3: _UserInfo.achievement_achi_09_3 = true; break;
            case ACHIEVEMENT.BECAREFUL_4: _UserInfo.achievement_achi_09_4 = true; break;
            case ACHIEVEMENT.BECAREFUL_5: _UserInfo.achievement_achi_09_5 = true; break;
            case ACHIEVEMENT.BECAREFUL_6: _UserInfo.achievement_achi_09_6 = true; break;
            // achievement_achi_10 - 끊기있는 도전자 (실패 누적 횟수)
            case ACHIEVEMENT.CHALLENGER_1: _UserInfo.achievement_achi_10_1 = true; break;
            case ACHIEVEMENT.CHALLENGER_2: _UserInfo.achievement_achi_10_2 = true; break;
            case ACHIEVEMENT.CHALLENGER_3: _UserInfo.achievement_achi_10_3 = true; break;
            case ACHIEVEMENT.CHALLENGER_4: _UserInfo.achievement_achi_10_4 = true; break;
            case ACHIEVEMENT.CHALLENGER_5: _UserInfo.achievement_achi_10_5 = true; break;
            // achievement_achi_11 - 반가운 손님
            case ACHIEVEMENT.NICE_GUEST: _UserInfo.achievement_achi_11 = true; break;
            // achievement_achi_13 - 승자의 여유 (대전모드 누적 승리)
            case ACHIEVEMENT.MARGIN_1: _UserInfo.achievement_achi_13_1 = true; break;
            case ACHIEVEMENT.MARGIN_2: _UserInfo.achievement_achi_13_2 = true; break;
            case ACHIEVEMENT.MARGIN_3: _UserInfo.achievement_achi_13_3 = true; break;
            case ACHIEVEMENT.MARGIN_4: _UserInfo.achievement_achi_13_4 = true; break;
            case ACHIEVEMENT.MARGIN_5: _UserInfo.achievement_achi_13_5 = true; break;
            // achievement_achi_14 - 무한 질주 (무한모드 최고 마일) 추가 키
            case ACHIEVEMENT.GALLOP_1: _UserInfo.achievement_achi_14_1 = true; break;
            case ACHIEVEMENT.GALLOP_2: _UserInfo.achievement_achi_14_2 = true; break;
            case ACHIEVEMENT.GALLOP_3: _UserInfo.achievement_achi_14_3 = true; break;
            case ACHIEVEMENT.GALLOP_4: _UserInfo.achievement_achi_14_4 = true; break;
            case ACHIEVEMENT.GALLOP_5: _UserInfo.achievement_achi_14_5 = true; break;
        }

        //  갱신
        LocalDatabase.instance.SetUserData();
    }

    //  유저 정보 갱신
    public void RenewalUserInfo()
    {
        Debug.Log("99999999999999999999999999999999999999999999          1           9999999999999999999999999999999999999999999999999");
        StageClearedUserInfo scui = GameInfoManager.instance._TempUserInfo;
        UserKeyInfo uki = GameInfoManager.instance._TempUserKeyInfo;

        _UserInfo._KeyMoney += uki._KeyMoney;

        //클리어한 횟수 갱신 및 스테이지 클리어 정보 갱신
        if (scui._IsClear)
        {
            _UserInfo._ClearStageCnt++;
            _UserInfo._LStageInfo[scui._Stage]._IsClear = true;

            if (scui._Stage > _UserInfo._LastStage)
                _UserInfo._LastStage = scui._Stage;
        }
        else
        {
            _UserInfo._FailStageCnt++;  //  총 실패 횟수

            //if (scui._Stage != 1)
            //{
            //    _UserInfo._LStageInfo[scui._Stage - 1]._IsClear = true;
            //    _UserInfo._LastStage = scui._Stage - 1;
            //}
        }
        Debug.Log("99999999999999999999999999999999999999999999          2           9999999999999999999999999999999999999999999999999");
        //for (int i = 0; i < _UserInfo._LStageInfo.Count; i++)
        //{
        //    if (!_UserInfo._LStageInfo[i]._IsClear)
        //    {
        //        _UserInfo._LastStage = i;
        //        break;
        //    }
        //}

        //  총 충돌 횟수
        _UserInfo._TotalCrashCnt += scui._CrashCnt;

        //  총 콤보 횟수 갱신
        _UserInfo._ComboCnt += scui._ComboCnt;

        _UserInfo._ConsumeOilCnt += scui._ConsumeOilCnt;    //  소비한 오일 갱신
        _UserInfo._DestroyCnt += scui._DestoryCnt;  //  파괴된 횟수 갱신

        //  부품아이템 먹은 횟수 갱신
        _UserInfo._GetItemCnt += scui._GetItemCnt;

        //  오일아이템 먹은 횟수 갱신
        _UserInfo._GetOilCnt += scui._GetOilCnt;


        //  피버 횟수 갱신
        _UserInfo._TotalFeverCnt += scui._FeverCnt;

        //  플레이 타임 누적
        _UserInfo._TotalPlayTime += scui._PlayTime;
        Debug.Log("99999999999999999999999999999999999999999999          3           9999999999999999999999999999999999999999999999999");
        //  맥스 콤보 갱신
        if (scui._MaxCombo > _UserInfo._MaxCombo)
            _UserInfo._MaxCombo = scui._MaxCombo;

        if (GameInfoManager.instance._GameMode == GameMode.STAGE)
        {
            //  총점수 갱신 (스테이지별 총 점수인지, 아니면 지금가지 얻은 모든 점수인지 결정해야 함)
            //  스테이지 점수 갱신
            if (_UserInfo._LStageInfo[scui._Stage - 1]._MaxScore < scui._Score)
            {
                int temp_inta = scui._Score - _UserInfo._LStageInfo[scui._Stage - 1]._MaxScore; //  얼마나 늘었나
                _UserInfo._LStageInfo[scui._Stage - 1]._MaxScore = scui._Score; //  해당 스테이지 최고 점수를 갱신
                _UserInfo._TotalScore += temp_inta; //  토탈 점수 갱신

                //  구글 리더보드 점수 갱신(스테이지 리더보드)
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.PostScoreLeaderboard(_UserInfo._TotalScore, GPGSIds.leaderboard);
#elif !UNITY_EDITOR && UNITY_IOS
            AGCManager.instance.SetLeaderBoard(_UserInfo._TotalScore, "stage");
#elif UNITY_EDITOR

#endif
            }
        }

        Debug.Log("99999999999999999999999999999999999999999999          4           9999999999999999999999999999999999999999999999999");
        //Debug.Log("555555555555555");
        //  리셋
        scui._IsSaved = false;
        scui = new StageClearedUserInfo();

        GameInfoManager.instance._TempUserKeyInfo = new UserKeyInfo();
        uki._IsSaved = false;
        uki = new UserKeyInfo();
        Debug.Log("99999999999999999999999999999999999999999999          5           9999999999999999999999999999999999999999999999999");
        //  로컬에 저장
        LocalDatabase.instance.SetUserData();
    }

    //  유저 정보 갱신 (멀티 버전)
    public void RenewalUserInfoForMulti(bool value) //  true - win, false - lose
    {
        Debug.Log("MUL = Multi User Data Save !!! -------------- 1");

        MultiUserInfo mui = GameInfoManager.instance._TempMultiUserInfo;

        Debug.Log("MUL = -----------------------------------------------  Pre  ------------------------------------------------------");
        Debug.Log("MUL = _WinCnt : " + _UserInfo._WinCnt);
        Debug.Log("MUL = _LoseCnt : " + _UserInfo._LoseCnt);
        Debug.Log("MUL = _WinningStreak : " + _UserInfo._WinningStreak);
        Debug.Log("MUL = _LosingStreak : " + _UserInfo._LosingStreak);
        Debug.Log("MUL = ------------------------------------------------------------------------------------------------------------");

        if (value)
        {
            _UserInfo._WinCnt++;
            _UserInfo._WinningStreak++;
            _UserInfo._LosingStreak = 0;
        }
        else
        {
            _UserInfo._LoseCnt++;
            _UserInfo._WinningStreak = 0;
            _UserInfo._LosingStreak++;
        }

        Debug.Log("MUL = -----------------------------------------------  Pre  ------------------------------------------------------");
        Debug.Log("MUL = _WinCnt : " + _UserInfo._WinCnt);
        Debug.Log("MUL = _LoseCnt : " + _UserInfo._LoseCnt);
        Debug.Log("MUL = _WinningStreak : " + _UserInfo._WinningStreak);
        Debug.Log("MUL = _LosingStreak : " + _UserInfo._LosingStreak);
        Debug.Log("MUL = ------------------------------------------------------------------------------------------------------------");

        _UserInfo._TotalPlayTime += _PlayTime;
        _PlayTime = 0;

        Debug.Log("MUL = -----------------------------------------------  Pro  ------------------------------------------------------");
        Debug.Log("MUL = TotalPlayCnt : " + _UserInfo._TotalPlayCnt);
        Debug.Log("MUL = Score : " + _UserInfo._Score);
        Debug.Log("MUL = Odds : " + _UserInfo._Odds);
        Debug.Log("MUL = ------------------------------------------------------------------------------------------------------------");

        _UserInfo._TotalPlayCnt++;
        _UserInfo._Score += mui._Score;
        _UserInfo._Odds = (_UserInfo._WinCnt * 100.0f) / _UserInfo._TotalPlayCnt;

        Debug.Log("MUL = -----------------------------------------------  Cur  ------------------------------------------------------");
        Debug.Log("MUL = TotalPlayCnt : " + _UserInfo._TotalPlayCnt);
        Debug.Log("MUL = Score : " + _UserInfo._Score);
        Debug.Log("MUL = Odds : " + _UserInfo._Odds);
        Debug.Log("MUL = ------------------------------------------------------------------------------------------------------------");

        //  키 보상
        _UserInfo._KeyMoney += mui._KeyMoney;

        //  구글 리더보드 점수 갱신(멀티 리더보드)
#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance.PostScoreLeaderboard(_UserInfo._Score, GPGSIds.leaderboard_2);
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.SetLeaderBoard(_UserInfo._Score, "versus");
#elif UNITY_EDITOR

#endif
        mui._IsSaved = false;
        mui = new MultiUserInfo();

        //  로컬에 저장
        LocalDatabase.instance.SetUserData();
    }

    //  유저 정보 갱신(상점 버전)
    public void RenewalUserInfoForShop(bool IsNoADs)
    {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 5_1      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
        UserKeyInfo uki = GameInfoManager.instance._TempUserKeyInfo;

        if (IsNoADs)
        {
            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 5      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
            _UserInfo._IsNoADs = true;  //  광고 제거 해줘야 함

            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 5_2      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
        }

        _UserInfo._KeyMoney += uki._KeyMoney;

        GameInfoManager.instance._TempUserKeyInfo = new UserKeyInfo();
        uki._IsSaved = false;
        uki = new UserKeyInfo();
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 6      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");

        //  차고, 상점 정보 갱신 업그레이드 용!
        GameDataManager.SendProtocalMSG("ResetUserkeyInfo");
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 7      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");

        //  
        GameInfoManager.instance._IsNoADs = _UserInfo._IsNoADs;

        //  로컬에 저장
        LocalDatabase.instance.SetUserData();
    }

    //  유저 정보 갱신 (스킬 버전)
    public void RenewalUserInfoForSkill(SKILLTYPE type, bool IsLock)
    {
        if (IsLock)
        {
            Debug.Log("SkillUnLock...........3");
            switch (type)
            {
                case SKILLTYPE.BOOSTER: { _UserInfo._IsBooster = false; _UserInfo._BoosterLevel = 1; } break;
                case SKILLTYPE.SLOW: { _UserInfo._IsSlow = false; _UserInfo._SlowLevel = 1; } break;
                case SKILLTYPE.TIME: { _UserInfo._IsTime = false; _UserInfo._TimeLevel = 1; } break;
                case SKILLTYPE.MAGNET: { _UserInfo._IsMagnet = false; _UserInfo._MagnetLevel = 1; } break;
                case SKILLTYPE.LUCKY: { _UserInfo._IsLucky = false; _UserInfo._LuckyLevel = 1; } break;
                case SKILLTYPE.BUMPER: { _UserInfo._IsBumper = false; _UserInfo._BumperLevel = 1; } break;
                case SKILLTYPE.BOOSTER_SLOW:
                    {
                        Debug.Log("SkillUnLock...........4");
                        _UserInfo._IsBooster = false;
                        _UserInfo._IsSlow = false;

                        _UserInfo._BoosterLevel = 1;
                        _UserInfo._SlowLevel = 1;
                    }
                    break;
            }
        }
        else
        {
            UserKeyInfo uki = GameInfoManager.instance._TempUserKeyInfo;

            switch (type)
            {
                case SKILLTYPE.BOOSTER: { _UserInfo._BoosterLevel++; } break;
                case SKILLTYPE.SLOW: { _UserInfo._SlowLevel++; } break;
                case SKILLTYPE.TIME: { _UserInfo._TimeLevel++; } break;
                case SKILLTYPE.MAGNET: { _UserInfo._MagnetLevel++; } break;
                case SKILLTYPE.LUCKY: { _UserInfo._LuckyLevel++; } break;
                case SKILLTYPE.BUMPER: { _UserInfo._BumperLevel++; } break;
            }

            _UserInfo._KeyMoney -= uki._KeyMoney;

            GameInfoManager.instance._TempUserKeyInfo = new UserKeyInfo();
            uki._IsSaved = false;
            uki = new UserKeyInfo();

            //  로컬에 저장
            LocalDatabase.instance.SetUserData();

            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 1 %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        }

        //  차고 정보 갱신 업그레이드 용!
        GameDataManager.SendProtocalMSG("GarageSetInfoForUpgrade");
    }

    float temp_miles = -1.0f;
    //  유저 정보 갱신 (무한모드 버전)
    public void RenewalUserDataForInfinity()
    {
        UserInfiInfo uii = GameInfoManager.instance._TempUserInfiInfo;

        if (_UserInfo._InfiBestMiles < uii._Miles)
            _UserInfo._InfiBestMiles = uii._Miles;

        _UserInfo._TotalPlayTime += _PlayTime;
        _PlayTime = 0;

        _UserInfo._InfiTotalMiles += uii._Miles;

        _UserInfo._KeyMoney += uii._KeyValue;

        temp_miles = _UserInfo._InfiTotalMiles * 1000.0f;


        //  구글 리더보드 점수 갱신
#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance.PostScoreLeaderboard((long)_UserInfo._InfiBestMiles, GPGSIds.leaderboard_3);
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.SetLeaderBoard((long)_UserInfo._InfiBestMiles, "infinity");
#elif UNITY_EDITOR

#endif
        uii._IsSaved = false;
        uii = new UserInfiInfo();

        //  갱신
        LocalDatabase.instance.SetUserData();
    }

    //#region 유저 데이터 내장 데이터 베이스

    ////public Dictionary<string, float> _rankData { get; private set; }
    ////UserInfo _UserInfo = new UserInfo();
    //private const string _userDataName = "USER_DATA";

    ////  유저 데이터 불러오기
    //public void GetUserData()
    //{
    //    if (PlayerPrefs.HasKey(_userDataName))  //  데이터가 있는가?
    //    {
    //        _UserInfo = (UserInfo)ConvertData.LoadData(PlayerPrefs.GetString(_userDataName));
    //    }
    //    else
    //    {
    //        //  구글에 로그인을 해서 확인해봐야 함
    //        if (Social.localUser.authenticated) //  구글 로그인이 되어있음
    //        {
    //            //  구글에 있는 데이터를 받아와서 저장해야 함

    //            //  여기서 유저한테 이전에 플레이 하신 기록이 있는데 대체 하시겠습니까? 묻고 저장

    //        }
    //        else    //  로그인이 안 되어 있음
    //        {
    //            //  그냥 데이터 초기화해서 내장 디비에 저장
    //            _UserInfo = new UserInfo();
    //            InitUserInfo(); //  유저 데이터 초기화
    //            SetUserData();
    //        }
    //    }
    //}

    ////  모든 유저 데이터 리셋
    //public void AllDataReset()
    //{
    //    InitUserInfo(); //  유저 데이터 초기화
    //    string data = ConvertData.SaveData(_UserInfo);
    //    PlayerPrefs.SetString(_userDataName, data);

    //    SetUserData();


    //    //_rankData.Clear();
    //    //string data = ConvertData.SaveData(_rankData);
    //    //PlayerPrefs.SetString(_userDataName, data);

    //    //SetRankData();
    //}

    ////  유저 데이터 저장
    //public void SetUserData()
    //{
    //    if (null == _UserInfo)
    //    {
    //        _UserInfo = new UserInfo();
    //        InitUserInfo(); //  유저 데이터 초기화
    //    }

    //    string data = ConvertData.SaveData(_UserInfo);
    //    PlayerPrefs.SetString(_userDataName, data);
    //}

    ////  유저 정보 지우기
    //public void ResetRankData()
    //{
    //    if (PlayerPrefs.HasKey(_userDataName))
    //        PlayerPrefs.DeleteKey(_userDataName);
    //}

    ////public bool OverlappingCheck(string name)
    ////{
    ////    return GetRankData().ContainsKey(name);
    ////}

    ////public void DelUserData(string key)
    ////{
    ////    _rankData.Remove(key);
    ////    string data = ConvertData.SaveData(_rankData);
    ////    PlayerPrefs.SetString(_userDataName, data);
    ////}

    ///// <summary>
    ///// 유저 정보 저장
    ///// </summary>
    ///// <param name="name">이름</param>
    ///// <param name="score">점수</param>
    ///// <returns>저장완료 true,  저장실패  false 반환</returns>
    ////public bool RecordRank(string name, float score)
    ////{
    ////    if (_rankData.ContainsKey(name))
    ////    {
    ////        Debug.LogError("Name already exist!! name = " + name);
    ////        return false;
    ////    }

    ////    _rankData.Add(name, score);
    ////    SetRankData();
    ////    Debug.LogError("Rank data save Success!! name = " + name);
    ////    return true;
    ////}



    //#endregion













    //  <string name = "achievement_achi_01" > CgkIupvGy4QEEAIQDg </ string >

    //< string name="achievement_achi_02_i">CgkIupvGy4QEEAIQDw</string>
    //<string name = "achievement_achi_02_ii" > CgkIupvGy4QEEAIQEA </ string >
    //< string name="achievement_achi_02_iii">CgkIupvGy4QEEAIQEQ</string>
    //<string name = "achievement_achi_02_iv" > CgkIupvGy4QEEAIQEg </ string >
    //< string name="achievement_achi_02_v">CgkIupvGy4QEEAIQEw</string>

    //<string name = "achievement_achi_03_i" > CgkIupvGy4QEEAIQFA </ string >
    //< string name="achievement_achi_03_ii">CgkIupvGy4QEEAIQFQ</string>
    //<string name = "achievement_achi_03_iii" > CgkIupvGy4QEEAIQFg </ string >
    //< string name="achievement_achi_03_iv">CgkIupvGy4QEEAIQFw</string>
    //<string name = "achievement_achi_03_v" > CgkIupvGy4QEEAIQGA </ string >

    //< string name="achievement_achi_04_i">CgkIupvGy4QEEAIQGQ</string>
    //<string name = "achievement_achi_04_ii" > CgkIupvGy4QEEAIQGg </ string >
    //< string name="achievement_achi_04_iii">CgkIupvGy4QEEAIQGw</string>
    //<string name = "achievement_achi_04_iv" > CgkIupvGy4QEEAIQHA </ string >
    //< string name="achievement_achi_04_v">CgkIupvGy4QEEAIQHQ</string>

    //<string name = "achievement_achi_05_i" > CgkIupvGy4QEEAIQHg </ string >
    //< string name="achievement_achi_05_ii">CgkIupvGy4QEEAIQHw</string>
    //<string name = "achievement_achi_05_iii" > CgkIupvGy4QEEAIQIA </ string >
    //< string name="achievement_achi_05_iv">CgkIupvGy4QEEAIQIQ</string>
    //<string name = "achievement_achi_05_v" > CgkIupvGy4QEEAIQIg </ string >

    //< string name="achievement_achi_06_i">CgkIupvGy4QEEAIQIw</string>
    //<string name = "achievement_achi_06_ii" > CgkIupvGy4QEEAIQJA </ string >
    //< string name="achievement_achi_06_iii">CgkIupvGy4QEEAIQJQ</string>
    //<string name = "achievement_achi_06_iv" > CgkIupvGy4QEEAIQJg </ string >
    //< string name="achievement_achi_06_v">CgkIupvGy4QEEAIQJw</string>

    //<string name = "achievement_achi_07_i" > CgkIupvGy4QEEAIQKA </ string >
    //< string name="achievement_achi_07_ii">CgkIupvGy4QEEAIQKQ</string>
    //<string name = "achievement_achi_07_iii" > CgkIupvGy4QEEAIQKg </ string >
    //< string name="achievement_achi_07_iv">CgkIupvGy4QEEAIQKw</string>
    //<string name = "achievement_achi_07_v" > CgkIupvGy4QEEAIQLA </ string >

    //< string name="achievement_achi_08_i">CgkIupvGy4QEEAIQLQ</string>
    //<string name = "achievement_achi_08_ii" > CgkIupvGy4QEEAIQLg </ string >
    //< string name="achievement_achi_08_iii">CgkIupvGy4QEEAIQLw</string>
    //<string name = "achievement_achi_08_iv" > CgkIupvGy4QEEAIQMA </ string >
    //< string name="achievement_achi_08_v">CgkIupvGy4QEEAIQMQ</string>

    //<string name = "achievement_achi_09_i" > CgkIupvGy4QEEAIQMg </ string >
    //< string name="achievement_achi_09_ii">CgkIupvGy4QEEAIQMw</string>
    //<string name = "achievement_achi_09_iii" > CgkIupvGy4QEEAIQNA </ string >
    //< string name="achievement_achi_09_iv">CgkIupvGy4QEEAIQNQ</string>
    //<string name = "achievement_achi_09_v" > CgkIupvGy4QEEAIQNg </ string >

    //< string name="achievement_achi_10_i">CgkIupvGy4QEEAIQNw</string>
    //<string name = "achievement_achi_10_ii" > CgkIupvGy4QEEAIQOA </ string >
    //< string name="achievement_achi_10_iii">CgkIupvGy4QEEAIQOQ</string>
    //<string name = "achievement_achi_10_iv" > CgkIupvGy4QEEAIQOg </ string >
    //< string name="achievement_achi_10_v">CgkIupvGy4QEEAIQOw</string>

    //<string name = "achievement_achi_11" > CgkIupvGy4QEEAIQPA </ string >

    //< string name="achievement_achi_13_i">CgkIupvGy4QEEAIQPQ</string>
    //<string name = "achievement_achi_13_ii" > CgkIupvGy4QEEAIQPg </ string >
    //< string name="achievement_achi_13_iii">CgkIupvGy4QEEAIQPw</string>
    //<string name = "achievement_achi_13_iv" > CgkIupvGy4QEEAIQQA </ string >
    //< string name="achievement_achi_13_v">CgkIupvGy4QEEAIQQQ</string>

    //<string name = "achievement_achi_14_i" > CgkIupvGy4QEEAIQQg </ string >
    //< string name="achievement_achi_14_ii">CgkIupvGy4QEEAIQQw</string>
    //<string name = "achievement_achi_14_iii" > CgkIupvGy4QEEAIQRA </ string >
    //< string name="achievement__">CgkIupvGy4QEEAIQCQ</string>
    //<string name = "achievement__" > CgkIupvGy4QEEAIQCg </ string >
    //< string name="achievement__">CgkIupvGy4QEEAIQCw</string>
    //<string name = "achievement__" > CgkIupvGy4QEEAIQDA </ string >
    //< string name="achievement__">CgkIupvGy4QEEAIQDQ</string>
    //<string name = "leaderboard_stage" > CgkIupvGy4QEEAIQBg </ string >
    //< string name="leaderboard_infinity">CgkIupvGy4QEEAIQRQ</string>
    //<string name = "leaderboard_vs" > CgkIupvGy4QEEAIQRg </ string >

}

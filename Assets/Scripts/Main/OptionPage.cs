using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class OptionPage : CPage
{
    //public bool _IsBGMToggle = true;

    //private bool IsBGMToggle = true;
    //public bool _IsBGMToggle
    //{
    //    get { return IsBGMToggle; }
    //    set
    //    {
    //        IsBGMToggle = value;
    //        RefreshOptionPage();
    //    }
    //}

    //private bool IsEffectToggle = true;
    //public bool _IsEffectToggle
    //{
    //    get { return IsEffectToggle; }
    //    set
    //    {
    //        IsEffectToggle = value;
    //        RefreshOptionPage();
    //    }
    //}

    //public bool _IsEffectToggle = true;
    public bool _IsRankToggle = true;
    public bool _IsFaceBookToggle = true;
    public bool _IsTutorialToggle = true;
    public bool _IsNoAdsToggle = true;
    public bool _IsAboutBesideToggle = true;

    public GameObject _BgmBtn;
    public GameObject _EffectBtn;
    public GameObject _ControlModeBtn;
    public GameObject _RankBtn;
    public GameObject _FacebookBtn;
    public GameObject _TutorialBtn;
    public GameObject _NoADsBtn;
    public GameObject _AboutBesideBtn;

    public UILabel _Version;

    public GameObject _LanguagePopup;
    public GameObject _HowT_ProlPopup;

    public GameObject _RestoreBtn;

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  개발자 옵션

    StringBuilder sb = new StringBuilder();

    public GameObject _UserInfoDev;
    public GameObject _UserInfo;
    public GameObject _StageInfo;
    public GameObject _UserInfoBtn;
    public GameObject _StageInfoBtn;

    public List<GameObject> _LUserInfo;
    public List<GameObject> _LStagescore;
    public UILabel _TotalStageScore;

    public UILabel _UserID;
    public UILabel _TotalScore;
    public UILabel _FinalStage;
    public UILabel _KeyCnt;
    public UILabel _DestroyCar;
    public UILabel _ClearCnt;
    public UILabel _EatParts;
    public UILabel _EatOil;
    public UILabel _InfiniteBest;
    public UILabel _InfiniteTotal;
    public UILabel _MultiID;
    public UILabel _MultiScore;
    public UILabel _MultiOdd;
    public UILabel _MultiWinCnt;
    public UILabel _MultiLoseCnt;
    public UILabel _MultiWinStreak;
    public UILabel _MultiLoseStreak;
    public UILabel _BoosterSkillLV;
    public UILabel _SlowskillLV;
    public UILabel _TimeSkillLV;
    public UILabel _BumperSkillLV;
    public UILabel _LuckySkillLV;
    public UILabel _MagnetSkillLV;
    public UILabel _BoostartSkillLock;
    public UILabel _SlowSkillLock;
    public UILabel _TimeskillLock;
    public UILabel _BumperskillLock;
    public UILabel _LuckySkillLock;
    public UILabel _MagnetSkillLock;
    public UILabel _ConsumeOil;
    public UILabel _TotalCombo;
    public UILabel _BestCombo;
    public UILabel _TotalPlayTime;
    public UILabel _TotalFeverCnt;
    public UILabel _TotalHitCnt;
    public UILabel _StageFailCnt;
    public UILabel _IsADs;

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    void OnEnable()
    {
        StartCoroutine(StartPageEvent());
        Init();
    }

    void Init()
    {
        InAppPurchaser.instance._OptionPopup = gameObject;

#if !UNITY_EDITOR && UNITY_ANDROID
        _RestoreBtn.SetActive(false);
#elif !UNITY_EDITOR && UNITY_IOS
        _RestoreBtn.SetActive(true);
#elif UNITY_EDITOR
        _RestoreBtn.SetActive(true);
#endif

        _Version.text = string.Format("Ver {0}", Application.version);

        //_IsBGMToggle = IntToBool(LocalDatabase.instance.GetBGM());
        //_IsEffectToggle = IntToBool(LocalDatabase.instance.GetEFM());

        RefreshOptionPage();
    }

    public void OnUserInfoDev()
    {
        _UserInfoDev.SetActive(true);
        UserInfoPage();
    }

    public void ExitUserInfoDev()
    {
        _UserInfoDev.SetActive(false);
    }

    public void UserInfoPage()
    {
        _UserInfo.SetActive(true);
        _StageInfo.SetActive(false);
        _UserInfoBtn.SetActive(false);
        _StageInfoBtn.SetActive(true);
        
        //  여기서 셋팅
        sb.Length = 0; _UserID.text = sb.AppendFormat("아이디 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._ID).ToString();
        sb.Length = 0; _TotalScore.text = sb.AppendFormat("스테이지 총 점수 : [ff0000]{0}[-] 점", UserDataManager.instance._UserInfo._TotalScore).ToString();
        sb.Length = 0; _FinalStage.text = sb.AppendFormat("최종 클리어 스테이지 : [ff0000]{0}[-] 스테이지", UserDataManager.instance._UserInfo._LastStage).ToString();
        sb.Length = 0; _KeyCnt.text = sb.AppendFormat("키 갯수 : [ff0000]{0}[-] 개", UserDataManager.instance._UserInfo._KeyMoney).ToString();
        sb.Length = 0; _DestroyCar.text = sb.AppendFormat("폭발된 횟수 : [ff0000]{0}[-] 번", UserDataManager.instance._UserInfo._DestroyCnt).ToString();
        sb.Length = 0; _ClearCnt.text = sb.AppendFormat("스테이지 클리어 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._ClearStageCnt).ToString();
        sb.Length = 0; _EatParts.text = sb.AppendFormat("부품 아이템을 획득한 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._GetItemCnt).ToString();
        sb.Length = 0; _EatOil.text = sb.AppendFormat("오일 아이템을 획득한 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._GetOilCnt).ToString();
        sb.Length = 0; _InfiniteBest.text = sb.AppendFormat("무한모드 최고 도달 거리 : [ff0000]{0}[-] Miles", UserDataManager.instance._UserInfo._InfiBestMiles).ToString();
        sb.Length = 0; _InfiniteTotal.text = sb.AppendFormat("무한모드 총 주행한 거리 : [ff0000]{0}[-] Miles", UserDataManager.instance._UserInfo._InfiTotalMiles).ToString();
        sb.Length = 0; _MultiID.text = sb.AppendFormat("멀티 모드 아이디 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._MultiID).ToString();
        sb.Length = 0; _MultiScore.text = sb.AppendFormat("멀티 모드 총 점수 : [ff0000]{0}[-] 점", UserDataManager.instance._UserInfo._Score).ToString();
        sb.Length = 0; _MultiOdd.text = sb.AppendFormat("멀티 모드 승률 : [ff0000]{0}[-] %", UserDataManager.instance._UserInfo._Odds).ToString();
        sb.Length = 0; _MultiWinCnt.text = sb.AppendFormat("멀티 모드 총 이긴 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._WinCnt).ToString();
        sb.Length = 0; _MultiLoseCnt.text = sb.AppendFormat("멀티 모드 총 진 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._LoseCnt).ToString();
        sb.Length = 0; _MultiWinStreak.text = sb.AppendFormat("멀티 모드 현재 연승 : [ff0000]{0}[-] 연승", UserDataManager.instance._UserInfo._WinningStreak).ToString();
        sb.Length = 0; _MultiLoseStreak.text = sb.AppendFormat("멀티 모드 현재 연패 : [ff0000]{0}[-] 연패", UserDataManager.instance._UserInfo._LosingStreak).ToString();
        sb.Length = 0; _BoosterSkillLV.text = sb.AppendFormat("부스터 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BoosterLevel).ToString();
        sb.Length = 0; _SlowskillLV.text = sb.AppendFormat("슬로우 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._SlowLevel).ToString();
        sb.Length = 0; _TimeSkillLV.text = sb.AppendFormat("시간 정복자 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._TimeLevel).ToString();
        sb.Length = 0; _BumperSkillLV.text = sb.AppendFormat("견고한 범퍼 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BumperLevel).ToString();
        sb.Length = 0; _LuckySkillLV.text = sb.AppendFormat("도로위의 행운아 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._LuckyLevel).ToString();
        sb.Length = 0; _MagnetSkillLV.text = sb.AppendFormat("자석 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._MagnetLevel).ToString();
        sb.Length = 0; _BoostartSkillLock.text = sb.AppendFormat("부스터 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsBooster).ToString();
        sb.Length = 0; _SlowSkillLock.text = sb.AppendFormat("슬로우 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsSlow).ToString();
        sb.Length = 0; _TimeskillLock.text = sb.AppendFormat("시간 정복자 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsTime).ToString();
        sb.Length = 0; _BumperskillLock.text = sb.AppendFormat("범퍼 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsBumper).ToString();
        sb.Length = 0; _LuckySkillLock.text = sb.AppendFormat("도로위의 행운아 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsLucky).ToString();
        sb.Length = 0; _MagnetSkillLock.text = sb.AppendFormat("자석 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsMagnet).ToString();
        sb.Length = 0; _ConsumeOil.text = sb.AppendFormat("소비한 오일의 양 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._ConsumeOilCnt).ToString();
        sb.Length = 0; _TotalCombo.text = sb.AppendFormat("총 콤보 : [ff0000]{0}[-] 콤보", UserDataManager.instance._UserInfo._ComboCnt).ToString();
        sb.Length = 0; _BestCombo.text = sb.AppendFormat("최고 콤보 : [ff0000]{0}[-] 콤보", UserDataManager.instance._UserInfo._MaxCombo).ToString();
        sb.Length = 0; _TotalPlayTime.text = sb.AppendFormat("총 플레이 시간 : [ff0000]{0}[-] 초", UserDataManager.instance._UserInfo._TotalPlayTime).ToString();
        sb.Length = 0; _TotalFeverCnt.text = sb.AppendFormat("총 피버 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._TotalFeverCnt).ToString();
        sb.Length = 0; _TotalHitCnt.text = sb.AppendFormat("총 충돌 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._TotalCrashCnt).ToString();
        sb.Length = 0; _StageFailCnt.text = sb.AppendFormat("스테이지 실패 횟수 : [ff0000]{0}[-] 회", UserDataManager.instance._UserInfo._FailStageCnt).ToString();
        sb.Length = 0; _IsADs.text = sb.AppendFormat("광고 제거 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsNoADs).ToString();
    }

    public void StageInfoPage()
    {
        _UserInfo.SetActive(false);
        _StageInfo.SetActive(true);
        _UserInfoBtn.SetActive(true);
        _StageInfoBtn.SetActive(false);
        //  여기서 셋팅

        //Vector3 temp_pos = new Vector3(1.0f, 650.0f, 0f);
        Vector3 temp_pos = new Vector3(-300.0f, 500.0f, 0f);
        int temp_totalscore = 0;
        for (int i = 0; i < _LStagescore.Count; i++)
        {
            if (i <= 30)
            {
                temp_pos = new Vector3(-300.0f, 500.0f, 0f);
                temp_pos.y -= 25 * i;
            }
            else if (i <= 60)
            {
                temp_pos = new Vector3(-50f, 500.0f, 0f);
                temp_pos.y -= 25 * (i - 31);
            }
            else
            {
                temp_pos = new Vector3(200f, 500.0f, 0f);
                temp_pos.y -= 25 * (i - 61);
            }

            _LStagescore[i].transform.localPosition = temp_pos;
            _LStagescore[i].GetComponent<UILabel>().text = string.Format("[ {0} ] : [ff0000]{1}[-]", i + 1, UserDataManager.instance._UserInfo._LStageInfo[i]._MaxScore);

            temp_totalscore += UserDataManager.instance._UserInfo._LStageInfo[i]._MaxScore;
        }

        _TotalStageScore.text = string.Format("Total : {0} 점", temp_totalscore);
    }

    public bool IntToBool(int value)
    {
        if (value == 1)
            return true;
        else
            return false;
    }

    public void OpenFaceBookPage()
    {
#if ACHIEVEMENT
        //  업적(반가운 손님)
        if (!UserDataManager.instance._UserInfo.achievement_achi_11)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance.UnlockAchievement(GPGSIds.achievement_2);
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.SetAchievements("niceguest");
#elif UNITY_EDITOR

#endif            
        }
#endif
        Application.OpenURL("https://www.facebook.com/Beeside-211901639286715/");
    }

    public void RefreshOptionPage()
    {
        if (LocalDatabase.instance._IsOnBGM == 1)
            ResetImgChange(_BgmBtn, "btn_sett_bgsound_on");
        else
            ResetImgChange(_BgmBtn, "btn_sett_bgsound_off");

        if (LocalDatabase.instance._IsOnEFM == 1)
            ResetImgChange(_EffectBtn, "btn_sett_efsound_on");
        else
            ResetImgChange(_EffectBtn, "btn_sett_efsound_off");

        if (_ControlModeBtn != null)
        {
            UISprite spr = _ControlModeBtn.GetComponent<UISprite>();
            if (LocalDatabase.instance._IsControlMode == 1)
                spr.color = Color.white;   // 버튼 모드: 기본 색
            else
                spr.color = new Color(1f, 0.4f, 0.4f);  // 조이스틱 모드: 붉은 색으로 표시
        }
    }

    void ResetImgChange(GameObject obj, string texturename)
    {
        obj.GetComponent<UISprite>().spriteName = texturename;
    }

    public void ClickBGMBtn()
    {
        if (LocalDatabase.instance._IsOnBGM == 1)
            LocalDatabase.instance.IsOnBGM = 2;
        else
        {
            LocalDatabase.instance.IsOnBGM = 1;
            SoundManager.instance.PlayBGM(BGMCLIP.BGM_MANU);
        }

        RefreshOptionPage();
    }

    public void ClickEffectBtn()
    {
        if (LocalDatabase.instance._IsOnEFM == 1)
            LocalDatabase.instance.IsOnEFM = 2;
        else
            LocalDatabase.instance.IsOnEFM = 1;

        RefreshOptionPage();
    }

    public void ClickControlModeBtn()
    {
        if (LocalDatabase.instance._IsControlMode == 1)
            LocalDatabase.instance.IsControlMode = 2;
        else
            LocalDatabase.instance.IsControlMode = 1;

        RefreshOptionPage();
    }

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
            {
                break;
            }
            else if (_BackGround.alpha <= 0.95f)
            {
            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent()
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 2.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent(GameObject obj)
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 4.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
                if (!obj.activeSelf)
                    obj.SetActive(true);
            }

            yield return null;
        }
    }

    //  구글 플레이 게임
    public void GPGLogOut()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.SignOut();
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif

    }

    //  업적 보기
    public void GPGShowAchivement()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowAchievement();

#elif UNITY_EDITOR

#endif
    }

    //  랭크 보기
    public void GPGShowLank()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowSpecificLeaderboard();
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif
    }

    //  클라우드 데이터 로드
    public void CloudDataLoad()
    {
        GameInfoManager.instance.LoadGame();
        StartCoroutine(confirm());
    }

    //  클라우드 세이브 데이터
    public void CloudDataSave()
    {
        GameInfoManager.instance.SaveGame();
        Debug.Log("**********************************     102     **************************************");
        StartCoroutine(confirm());
    }

    //  클라우드 데이터 삭제
    public void CloudDataDelete()
    {
        GameInfoManager.instance.DeleteSavedGameData();
        StartCoroutine(confirm());
    }

    //  테스트 5 인크리
    public void CloudAchivementUp()
    {
        //GPGSManager.instance.IncrementAchievement();
    }

    IEnumerator confirm()
    {
        while (true)
        {
            if (GameInfoManager.instance._GNS != GoogleNetworkState.NONE)
            {
                switch (GameInfoManager.instance._GNS)
                {
                    case GoogleNetworkState.SAVE_SUCCESS: { _savetxt.text = "Save : success"; } break;
                    case GoogleNetworkState.SAVE_ERROR_NOFILE: { _savetxt.text = "Save : nofile"; } break;
                    case GoogleNetworkState.SAVE_ERROR_SAVEFAIL: { _savetxt.text = "Save : save fail"; } break;
                    case GoogleNetworkState.LOAD_SUCCESS: { _loadtxt.text = "Load : Success"; } break;
                    case GoogleNetworkState.LOAD_ERROR_NOFILE: { _loadtxt.text = "Load : nofile"; } break;
                    case GoogleNetworkState.LOAD_ERROR_LOADFAIL: { _loadtxt.text = "Load : load fail"; } break;
                    case GoogleNetworkState.DELETE_DATA_ERROR: { _savetxt.text = "Delete : delete fail"; } break;
                    case GoogleNetworkState.DELETE_DATA_SUCCESS: { _loadtxt.text = "Delete : delete success"; } break;
                }

                GameInfoManager.instance._GNS = GoogleNetworkState.NONE;
                break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    public void OnBackPage() { MainMenu.instance.ChangeMainTitlePage(); }
    public void SetEffectSound() { MainMenu.instance.SetEffectOption(); }
    public void SetBGMSound() { MainMenu.instance.SetBgmOption(); }
    public void OnFaceBookLink() { MainMenu.instance.OpenFaceBookPage(); }
    public void OnLanguagePopup() { _LanguagePopup.SetActive(true); }
    public void OnHowT_ProlPopup() { _HowT_ProlPopup.SetActive(true); }
    public void ShowAboutBeeside()
    {
        AndroidEscape.instance.CState = CurrentState.OPTION_BEESIDE;
        //MainMenu.instance.ChangeCreditPage();
        MainMenu.instance.ShowCredit();
    }


    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  유저 정보 확인하기

    //public GameObject _TestUserInfoUI;
    //public UILabel _destroycnt;
    //public UILabel _clearcnt;
    //public UILabel _getgearitemcnt;
    //public UILabel _getoilitemcnt;
    //public UILabel _consumeoilamount;
    //public UILabel _totalcombocnt;
    //public UILabel _maxcombocnt;
    //public UILabel _lastclearstage;
    //public UILabel _totalscore;
    //public UILabel _userid;

    public UILabel _savetxt;
    public UILabel _loadtxt;

    //public List<GameObject> _LStagescore;

    //public void InitStagescore()
    //{
    //    Vector3 temp_pos = new Vector3(1.0f, 650.0f, 0f);

    //    for (int i = 0; i < _LStagescore.Count; i++)
    //    {
    //        if (i == 50)
    //        {
    //            temp_pos = new Vector3(160.0f, 650.0f, 0f);
    //        }

    //        //if (i >= 50)
    //        //{

    //        //}
    //        //else
    //        //{
    //            temp_pos.y -= 25;
    //            _LStagescore[i].transform.localPosition = temp_pos;
    //            _LStagescore[i].GetComponent<UILabel>().text = string.Format("{0} : {1}", i + 1, UserDataManager.instance._UserInfo._LStageInfo[i]._MaxScore);
    //        //}
    //    }
    //}

    //public void ShowUserInfo()
    //{
    //    InitStagescore();

    //    _destroycnt.text = string.Format("Destory count : {0}", UserDataManager.instance._UserInfo._DestroyCnt.ToString());
    //    _clearcnt.text = string.Format("Clear count : {0}", UserDataManager.instance._UserInfo._ClearStageCnt.ToString());
    //    _getgearitemcnt.text = string.Format("Get GearItem Count : {0}", UserDataManager.instance._UserInfo._GetItemCnt.ToString());
    //    _getoilitemcnt.text = string.Format("Get OilItem Count : {0}", UserDataManager.instance._UserInfo._GetOilCnt.ToString());
    //    _consumeoilamount.text = string.Format("Consume Oil Amount : {0}", UserDataManager.instance._UserInfo._ConsumeOilCnt.ToString());
    //    _totalcombocnt.text = string.Format("Total Combo Count : {0}", UserDataManager.instance._UserInfo._ComboCnt.ToString());
    //    _maxcombocnt.text = string.Format("Max Combo Count : {0}", UserDataManager.instance._UserInfo._MaxCombo.ToString());
    //    _lastclearstage.text = string.Format("Last Clear Stage : {0}", UserDataManager.instance._UserInfo._LastStage.ToString());
    //    _totalscore.text = string.Format("Total Score : {0}", UserDataManager.instance._UserInfo._TotalScore.ToString());
    //    //_userid.text = string.Format("UserID : {0}", UserDataManager.instance._UserInfo._ID.ToString());

    //    _TestUserInfoUI.SetActive(true);
    //}

    //public void CloseTestUserInfoUI()
    //{
    //    _TestUserInfoUI.SetActive(false);
    //}



    //
    //
    //
    //
    //
    //

    /////////// 
    public void SetBoosterSkillUP()
    {
        if (UserDataManager.instance._UserInfo._BoosterLevel < 10)
        {
            UserDataManager.instance._UserInfo._BoosterLevel++;
            sb.Length = 0; _BoosterSkillLV.text = sb.AppendFormat("부스터 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BoosterLevel).ToString();
        }
    }

    public void SetBoosterSkillDown()
    {
        if (UserDataManager.instance._UserInfo._BoosterLevel >= 0)
        {
            UserDataManager.instance._UserInfo._BoosterLevel--;
            sb.Length = 0; _BoosterSkillLV.text = sb.AppendFormat("부스터 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BoosterLevel).ToString();
        }
    }

    /////////// 
    public void SetSlowSkillUP()
    {
        if (UserDataManager.instance._UserInfo._SlowLevel < 10)
        {
            UserDataManager.instance._UserInfo._SlowLevel++;
            sb.Length = 0; _SlowskillLV.text = sb.AppendFormat("슬로우 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._SlowLevel).ToString();
        }
    }

    public void SetSlowSkillDown()
    {
        if (UserDataManager.instance._UserInfo._SlowLevel >= 0)
        {
            UserDataManager.instance._UserInfo._SlowLevel--;
            sb.Length = 0; _SlowskillLV.text = sb.AppendFormat("슬로우 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._SlowLevel).ToString();
        }
    }

    /////////// 
    public void SetTimeSkillUP()
    {
        if (UserDataManager.instance._UserInfo._TimeLevel < 10)
        {
            UserDataManager.instance._UserInfo._TimeLevel++;
            sb.Length = 0; _TimeSkillLV.text = sb.AppendFormat("시간 정복자 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._TimeLevel).ToString();
        }
    }

    public void SetTimeSkillDown()
    {
        if (UserDataManager.instance._UserInfo._TimeLevel >= 0)
        {
            UserDataManager.instance._UserInfo._TimeLevel--;
            sb.Length = 0; _TimeSkillLV.text = sb.AppendFormat("시간 정복자 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._TimeLevel).ToString();
        }
    }

    /////////// 
    public void SetBumperSkillUp()
    {
        if (UserDataManager.instance._UserInfo._BumperLevel < 10)
        {
            UserDataManager.instance._UserInfo._BumperLevel++;
            sb.Length = 0; _BumperSkillLV.text = sb.AppendFormat("견고한 범퍼 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BumperLevel).ToString();
        }
    }

    public void SetBumperSkillDown()
    {
        if (UserDataManager.instance._UserInfo._BumperLevel >= 0)
        {
            UserDataManager.instance._UserInfo._BumperLevel--;
            sb.Length = 0; _BumperSkillLV.text = sb.AppendFormat("견고한 범퍼 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._BumperLevel).ToString();
        }
    }

    /////////// 
    public void SetLuckySkillUP()
    {
        if (UserDataManager.instance._UserInfo._LuckyLevel < 10)
        {
            UserDataManager.instance._UserInfo._LuckyLevel++;
            sb.Length = 0; _LuckySkillLV.text = sb.AppendFormat("도로위의 행운아 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._LuckyLevel).ToString();
        }
    }

    public void SetLuckySkillDown()
    {
        if (UserDataManager.instance._UserInfo._LuckyLevel >= 0)
        {
            UserDataManager.instance._UserInfo._LuckyLevel--;
            sb.Length = 0; _LuckySkillLV.text = sb.AppendFormat("도로위의 행운아 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._LuckyLevel).ToString();
        }
    }

    /////////// 
    public void SetMagnetSkillUP()
    {
        if (UserDataManager.instance._UserInfo._MagnetLevel < 10)
        {
            UserDataManager.instance._UserInfo._MagnetLevel++;
            sb.Length = 0; _MagnetSkillLV.text = sb.AppendFormat("자석 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._MagnetLevel).ToString();
        }
    }

    public void SetMagnetSkillDown()
    {
        if (UserDataManager.instance._UserInfo._MagnetLevel >= 0)
        {
            UserDataManager.instance._UserInfo._MagnetLevel--;
            sb.Length = 0; _MagnetSkillLV.text = sb.AppendFormat("자석 스킬 레벨 : [ff0000]{0}[-] LV", UserDataManager.instance._UserInfo._MagnetLevel).ToString();
        }
    }

    /////////// 
    public void SetBoosterSkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsBooster)
            UserDataManager.instance._UserInfo._IsBooster = false;
        else
            UserDataManager.instance._UserInfo._IsBooster = true;
        
        sb.Length = 0; _BoostartSkillLock.text = sb.AppendFormat("부스터 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsBooster).ToString();
    }

    /////////// 
    public void SetSlowSkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsSlow)
            UserDataManager.instance._UserInfo._IsSlow = false;
        else
            UserDataManager.instance._UserInfo._IsSlow = true;

        sb.Length = 0; _SlowSkillLock.text = sb.AppendFormat("슬로우 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsSlow).ToString();
    }

    /////////// 
    public void SetTimeSkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsTime)
            UserDataManager.instance._UserInfo._IsTime = false;
        else
            UserDataManager.instance._UserInfo._IsTime = true;

        sb.Length = 0; _TimeskillLock.text = sb.AppendFormat("시간 정복자 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsTime).ToString();
    }

    /////////// 
    public void SetBumperSkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsBumper)
            UserDataManager.instance._UserInfo._IsBumper = false;
        else
            UserDataManager.instance._UserInfo._IsBumper = true;

        sb.Length = 0; _BumperskillLock.text = sb.AppendFormat("범퍼 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsBumper).ToString();
    }

    /////////// 
    public void SetLuckySkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsLucky)
            UserDataManager.instance._UserInfo._IsLucky = false;
        else
            UserDataManager.instance._UserInfo._IsLucky = true;

        sb.Length = 0; _LuckySkillLock.text = sb.AppendFormat("도로위의 행운아 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsLucky).ToString();
    }

    /////////// 
    public void SetMagnetSkillLock()
    {
        if (UserDataManager.instance._UserInfo._IsMagnet)
            UserDataManager.instance._UserInfo._IsMagnet = false;
        else
            UserDataManager.instance._UserInfo._IsMagnet = true;

        sb.Length = 0; _MagnetSkillLock.text = sb.AppendFormat("자석 스킬 잠금 : [ff0000]{0}[-]", UserDataManager.instance._UserInfo._IsMagnet).ToString();
    }

    /////////// 
    public void SetMagnetKeyUP()
    {
        if (UserDataManager.instance._UserInfo._KeyMoney < 99999)
        {
            UserDataManager.instance._UserInfo._KeyMoney += 1000;
            sb.Length = 0; _KeyCnt.text = sb.AppendFormat("키 갯수 : [ff0000]{0}[-] 개", UserDataManager.instance._UserInfo._KeyMoney).ToString();

        }
    }

    public void SetMagnetKeyDown()
    {
        if (UserDataManager.instance._UserInfo._KeyMoney >= 0)
        {
            UserDataManager.instance._UserInfo._KeyMoney -= 1000;
            sb.Length = 0; _KeyCnt.text = sb.AppendFormat("키 갯수 : [ff0000]{0}[-] 개", UserDataManager.instance._UserInfo._KeyMoney).ToString();

        }
    }

    public void SetADs()
    {
        if (UserDataManager.instance._UserInfo._IsNoADs)
        {
            UserDataManager.instance._UserInfo._IsNoADs = false;
            sb.Length = 0; _IsADs.text = sb.AppendFormat("광고 제거  : {0}", UserDataManager.instance._UserInfo._IsNoADs).ToString();
        }
        else
        {
            UserDataManager.instance._UserInfo._IsNoADs = true;
            sb.Length = 0; _IsADs.text = sb.AppendFormat("광고 제거  : {0}", UserDataManager.instance._UserInfo._IsNoADs).ToString();
        }
    }

    public void ResetPrologue()
    {
        LocalDatabase.instance.SetPrologue(true);
    }

    public void ResetTutorial()
    {
        LocalDatabase.instance.SetTutorialBasic(true);
        LocalDatabase.instance.SetTutorialSkill(true);
        LocalDatabase.instance.SetTutorialRestore(true);
    }

    public void ShowUnityADs()
    {
        //  플레이 횟수 광고
        //ADsManager.instance.ShowPlayCountAds(ADsManager.ADsTYPE.PLAYCNT);
    }

    public void LoadUserDataForICloud()
    {
#if !UNITY_EDITOR && UNITY_ANDROID

#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.GameLoadForIOS();
#elif UNITY_EDITOR
        AGCManager.instance.GameLoadForIOS();
#endif

    }

    public void LoadUserDataForGoogleCloud()
    {
        //GameInfoManager.instance.LoadGame();
#if !UNITY_EDITOR && UNITY_ANDROID
        GameInfoManager.instance.LoadGame();
        //GPGSManager.instance.OnLoadFromCloud();
#elif !UNITY_EDITOR && UNITY_IOS
#elif UNITY_EDITOR

#endif

    }

    public void ResetLocalDBData()
    {
        LocalDatabase.instance.SetUserData();
        LocalDatabase.instance.UserDataReset();
    }

    public void ResotreForIOS()
    {
        InAppPurchaser.instance.RestorePurchase();
    }

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void ShowToastPopup()
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 730);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 730);

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

        //  팝업 보여줘야 함
        if (_ToastPopup.activeSelf)
        {
            _ToastPopup.SetActive(false);
            _ToastPopup.SetActive(true);
        }
        else
            _ToastPopup.SetActive(true);
    }
}

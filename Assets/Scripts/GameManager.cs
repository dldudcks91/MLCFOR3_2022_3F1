using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
//using GooglePlayGames.BasicApi.Multiplayer;

public struct CreateObjData
{
    public GeneralObj _generalObj;
    public Transform _trans;
    public int _Mtype;
}

public struct CreateItemObjData
{
    public Transform _trans;
}

public struct CreateObstacleObjData
{
    public ObstacleType _type;
    public Transform _trans;
    public int _Mtype;
}

public struct CreateBlankObjData
{
    public CarType _cartype;
    public Transform _trans;
}

public struct GeneralMapInfoData
{
    public int _mapnum;
    public int _itemcnt;
    public int _oilcnt;
    public List<CreateObjData> _createobjdatalist;
    public List<CreateItemObjData> _createitemobjdatalist;
    public List<CreateObstacleObjData> _createobstacleobjdatalist;
}

public struct InfinityMapInfoData
{
    public int _mapnum;
    public int _itemcnt;
    public int _oilcnt;
    public int cartypeIndex;
    public int cartypeTotal;
    public int carpassive;
    public int carspeed;
    public List<CreateObjData> _createobjdatalist;
    public List<CreateItemObjData> _createitemobjdatalist;
    public List<CreateObstacleObjData> _createobstacleobjdatalist;
}

public struct MultiObjectInfo
{
    public int ObjType;
    public int PosIndex;
    //public int MGRIndex;
    //public int LineIndex;
}

public struct MultiBlockInfo
{
    public int MapNum;
    public List<MultiObjectInfo> MuliObjectInfoList;
}

//, MPUpdateListener
public class GameManager : MonoSingleton<GameManager>
{
    public enum GameOverType
    {
        CAUSE_OIL,
        CAUSE_TIME,
        CAUSE_DESTORY,
        SUCCESS_GAME,
    }

    //  디버깅 텍스트
    //public UILabel _TouchCnt;
    //public UILabel _lPlayTime;
    //public UILabel _MaxComboCnt;
    //public UILabel _PassItemCnt;

    public int touch = 0;
    public int _touch
    {
        get { return touch; }
        set
        {
            touch = value;
            //_TouchCnt.text = string.Format("[u]Touch Count : {0}[/u]", touch.ToString());
        }
    }
    float temp_Playtime = -1.0f;
    public float playtimes = 0;
    public float _playtimes
    {
        get { return playtimes; }
        set
        {
            playtimes = value;
#if ACHIEVEMENT
            //  업적 (오래된 친구)
            if (!UserDataManager.instance._UserInfo.achievement_achi_03_5)
            {
                temp_Playtime = UserDataManager.instance._UserInfo._TotalPlayTime + value;
#if !UNITY_EDITOR && UNITY_ANDROID
            if (!UserDataManager.instance._UserInfo.achievement_achi_03_5 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_2); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_4 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_2); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_3 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_2); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_2 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_2); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_1 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____i); }
#elif !UNITY_EDITOR && UNITY_IOS
            if (!UserDataManager.instance._UserInfo.achievement_achi_03_5 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_5); AGCManager.instance.SetAchievements("oldfriend_V"); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_4 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_4); AGCManager.instance.SetAchievements("oldfriend_IV"); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_3 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_3); AGCManager.instance.SetAchievements("oldfriend_III"); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_2 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_2); AGCManager.instance.SetAchievements("oldfriend_II"); }
            else if (!UserDataManager.instance._UserInfo.achievement_achi_03_1 && temp_Playtime >= UserDataManager.instance.achievement_achi_03_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OLD_FRIEND_1); AGCManager.instance.SetAchievements("oldfriend_I"); }
#elif UNITY_EDITOR

#endif
            }
#endif
            //_lPlayTime.text = string.Format("Play Time : {0}", playtimes.ToString());
        }
    }

    public int maxcombocnt = 0;
    public int _maxcombocnt
    {
        get { return maxcombocnt; }
        set
        {
            maxcombocnt = value;
            //_MaxComboCnt.text = string.Format("Max Combo : {0}", maxcombocnt.ToString());
        }
    }

    public int passitemcnt = 0;
    public int _passitemcnt
    {
        get { return passitemcnt; }
        set
        {
            passitemcnt = value;
            //_PassItemCnt.text = string.Format("Pass Item Count : {0}", passitemcnt.ToString());
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////

    public GameObject _GearPanel;
    public GameObject _Oilpanel;
    public GameObject _TimerPanel;

    public GameObject _OilSpriteUnable;
    public GameObject _TimeSpriteUnable;

    public bool _IsGamePlaying = false;
    public bool _IsGameStop = false;

    //  기름
    public TweenScale _OilTweenScale;
    public int _MaxFuel = 60;
    private int _CurFuel = 60;
    public int CurFuel
    {
        get { return _CurFuel; }
        set
        {
            if (value <= 0)
                _CurFuel = 0;
            else
            {
                if (_CurFuel > value)   //  줄어들때
                {
                    _OilTweenScale.enabled = true;
                    _OilTweenScale.ResetToBeginning();
                }
                else    //  늘어날때
                {

                }

                _CurFuel = value;
            }

            if (_CurFuel <= 10)     //  10보다 적으면
            {
                if (!GameInfoManager.instance._IsNoOilFray && GameInfoManager.instance._GameMode == GameMode.STAGE)
                {
                    //  UI
                    AddOilLackHud(_PlayerTrans, _CurFuel.ToString());

                    switch ((StageType)_Stagetype)
                    {
                        case StageType.S_O:
                        case StageType.S_O_T:
                            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OIL_LEAK);
#elif UNITY_EDITOR || UNITY_IOS
                                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OIL_LEAK);
#endif
                            }
                            break;
                    }

                    _FuelGauge.color = Color.red;
                    PlayWarningSound(1);

                    //  
                    _IsLackOil = true;
                }
            }
            else    //  10보다 크면
            {
                _IsLackOil = false;
                _FuelGauge.color = Color.white;
            }

            SetFuelGaugeFillAmount();
            SetFuelLabel();
            //_playerinfoUI.SetfuelUI(_CurFuel, _MaxFuel);
        }
    }

    public UILabel _FuelLabel;
    public UISprite _FuelGauge;
    //public PlayerInfoUI _playerinfoUI;

    public PlayerSkillUI _playerskillUI;

    //  스테이지 타이머
    public TweenScale _TimeTweenScale;
    public UILabel _StageTimerLabel;
    private float _StageTime = 60.0f;
    public float StageTime
    {
        get { return _StageTime; }
        set
        {
            if (value <= 0)
                _StageTime = 0;
            else
                _StageTime = value;

            if (GameInfoManager.instance._GameMode == GameMode.STAGE)
            {
                if ((int)_StageTime == 10)
                {
                    //                PlayWarningSound(2);

                    switch ((StageType)_Stagetype)
                    {
                        case StageType.S_T:
                        case StageType.S_O_T:
                            {
                                _WarnSndType = TIMELECKSOUND.SLOW_SND;
                                if (!_IsLeckSndOn)
                                {
                                    StartCoroutine(OnTimeLeckSound());
                                    _IsLeckSndOn = true;
                                    _IsLackTime = true;
                                }
                            }
                            break;
                    }
                }

                if ((int)_StageTime <= 5)
                {
                    switch ((StageType)_Stagetype)
                    {
                        case StageType.S_T:
                        case StageType.S_O_T:
                            {
                                _WarnSndType = TIMELECKSOUND.FAST_SND;

                            }
                            break;
                    }
                }
            }

            SetStageTimerLabel();
        }
    }

    //  목표 점수
    public TweenScale _GoalTweenScale;
    public int _MaxGoalScore = 0;
    public float _ClearGoalScore = 0;
    public int _CurGoalScore = 0;
    public int CurGoalScore
    {
        get { return _CurGoalScore; }
        set
        {
            if (_MaxGoalScore <= value)
            {
                _CurGoalScore = _MaxGoalScore;
            }
            else
            {
                _CurGoalScore = value;

                _GoalTweenScale.enabled = true;
                _GoalTweenScale.ResetToBeginning();
            }

            SetScoreGaugeFillAmount();
            //SetScoreLabel();
        }
    }

    public UILabel _ScoreLabel;
    public UISprite _ScoreGauge;

    //  팝업
    public GameObject _PauseOption;
    public UILabel _PauseStageNum;

    public GameObject _ClearOption;
    public GameObject _FailOption;
    public GameObject _BackGround;

    public GameObject _InfinityOption;
    public GameObject _MultiOption;
    public GameObject _MultiPauseOption;

    //  스타트 팝업
    public GameObject _MissionPanel;
    public UILabel _MissionTitleTxt;
    public UILabel _GearTxt;
    public UILabel _OilTxt;
    public UILabel _TimeTxt;
    public UILabel _GearVal;
    public UILabel _OilVal;
    public UILabel _TimeVal;

    public GameObject _GearObj;
    public GameObject _OilObj;
    public GameObject _TimeObj;
    //public GameObject _InfiniteLogo;

    public GameObject _MPMiddlePos;
    public GameObject _MPLPos;
    public GameObject _MPLeftPos;
    public GameObject _MPRPos;
    public GameObject _MPRightPos;

    public float _RemainTime = 120.0f;

    public bool _IsMoving = false;
    public float _PressTime = 0.0f;

    //  스테이지 정보
    public int _StageIndex = -1;
    public int _StageNum = -1;
    private int _MapGroupNum = -1;
    private int _ObjectCntIndex = -1;
    private int _CartypeIndex = -1;
    private int _carpassive = -1;
    private int _itemprob = -1;
    private int _oilprob = -1;
    private int _obstacleindex = -1;
    private int _BlanktypeIndex = -1;
    //private int _BlankProb = -1;
    private int _OilAmount = -1;
    private float _PlayTime = -1;
    private int _GoalScore = -1;
    private int _Ambulanceprob = -1;
    public int _Carspeed = -1;
    public int _Stagetype = -1;
    public int _KeyMoney = -1;

    //  현재 플레이어의 정보
    public float currentSpeed = 10.0f; //  초기 속도
    public float acceleration = 0.1f;  //  가속도
    public float maxspeeed = 10.0f;    //  최고 속도
    public float friction = 0.3f;   //  감속도

    //  적차의 정보
    public float EnmeycurrentSpeed = 0.1f; //  초기 속도
    public float Enmeyacceleration = 0.1f;  //  가속도
    public float Enmeymaxspeeed = 2.0f;    //  최고 속도
    public float Enmeyfriction = 0.3f;   //  감속도

    //  아이템의 정보
    public float ItemcurrentSpeed = 10.0f; //  초기 속도
    public float Itemacceleration = 0.1f;  //  가속도
    public float Itemmaxspeeed = 10.0f;    //  최고 속도
    public float Itemfriction = 0.3f;   //  감속도

    public int _BlockNum;   //  총 블록의 갯수
    int _BlockWeightTotal = 0;  //  확률 가중치의 합
    public List<int> _BlockNumList = new List<int>();   //  블록 번호 리스트
    public List<int> _BlockWeightList = new List<int>();    //  블록 가중치 리스트

    public int _ObjectNum;   //  총 오브젝트의 갯수
    int _ObjectCntWeightTotal = 0;  //  확률 가중치의 합
    public List<int> _ObjectCntNumList = new List<int>();   //  오브젝트 갯수 리스트
    public List<int> _ObjectCntWeightList = new List<int>();    //  오브젝트 갯수 가중치 리스트

    public int _ItemNum;
    int _ItemCntWeightTotal = 0;
    int _OilCntWeightTotal = 0;
    public List<int> _ItemCntNumList = new List<int>();
    public List<int> _ItemCntWeightList = new List<int>();
    int _ObstacleCntWeightTotal = 0;

    //  차
    //readonly string[] SlipName = { "SlipCar_W9", "SlipCar_W12" };
    ////readonly string[] SlipName = { "SlipCar_W9", "SlipCar_W12" };
    //readonly string[] DestroyName = { "DestroyCar_Off1", "DestroyCar_Off5" };
    //readonly string[] SlowName_General = { "SlowCar_Off3", "SlowCar_W3", "SlowCar_W6", "SlowCar_W8", "SlowCar_W1" };

    //readonly string[] SlowName_Blank = { "SlowCar_Off3", "SlowCar_W3", "SlowCar_W6", "SlowCar_W8", "SlowCar_W1" };
    //readonly string ADsName = "AdsCar_Off3AD";

    //  새로우 적차
    readonly string[] General = { "W1_General", "W3_General", "W8_General", "W9_General" };
    readonly string[] NormalSlip = { "Police_B_Slip", "Police_S_Slip" };
    readonly string[] NormalDestroy = { "DestroyCar_Off1", "DestroyCar_Off5" };

    readonly string[] MultiSlip = { "Taxi_Slip", "Taxi_Slip" };
    readonly string[] MultiDestroy = { "Army_Destroy", "Army_Destroy" };

    readonly string ADsName = "AdsCar_Off3AD";

    //  아이템
    readonly string[] ItemName = { "Item_Bolt", "Item_Muffler", "Item_Nut", "Item_Pipe", "Item_Wheel" };
    readonly string OilName = "Item_Oilcan";

    //  HudPanel
    public GameObject _HudPanel;
    public Transform _PlayerHudpos;
    public Camera _UiCamera;
    public Camera _MainCamera;

    public GameObject _Player;
    public AI_Player _PlayerAI;
    public float PlayerCurspeed { get { return _PlayerAI.currentSpeed; } }
    public bool IsPlayerDie { get { return _PlayerAI._IsDie; } }
    //public bool IsPlayerFriction { get { return _PlayerAI.IsFriction; } }

    public Transform _PlayerTrans;

    //  콤보
    public int FeverCombo = 0;
    private int ComboCnt = 1;
    public int _ComboCnt { get { return ComboCnt; } set { ComboCnt = value; } }

    bool _IsComboLeft = false;
    StringBuilder sb = new StringBuilder();

    //  Map Data
    public List<List<CreateBlankObjData>> _BlankMapInfoList = new List<List<CreateBlankObjData>>();
    public List<GeneralMapInfoData> _GeneralMapInfoList = new List<GeneralMapInfoData>();
    public List<InfinityMapInfoData> _InfinityMapInfoList = new List<InfinityMapInfoData>();

    Transform _BackMapTrans;
    bool _IsNoOil = false;

    //  클리어, 실패, 멈춤 팝업
    public ClearPopup _ClearPopup;

    public GameObject _ClearEffect;
    public bool _IsClearDirection = false;
    private bool _IsEnablePause = false;    //  pause 버튼 활성화

    public bool _IsGameOver = false;    //  시간, 터짐, 오일.... 로 죽었을때 중복을 없애기 위한 부울값

    //  스킬 정보
    public float _ReduceTime = 0.0f;            //  시간 줄어드는거 
    public int _AvoidProbability = 0;      //  회피 확률
    public int _AdditionScore = 0;  //  추가 점수
    public float _MagnetDistance = 0f;        //  자석 거리

    public bool _IsSlowly = false;
    public bool IsSlowly
    {
        get { return _IsSlowly; }
        set
        {
            _IsSlowly = value;
            _PlayerAI.SetSlowly(_IsSlowly, _Carspeed);
        }
    }

    public bool IsInvincibility = false;
    public bool _IsInvincibility
    {
        get { return IsInvincibility; }
        set
        {
            IsInvincibility = value;
            _PlayerAI.SetBooster(IsInvincibility, _Carspeed);
        }
    }

    public GameObject _InfinityObj;
    public UILabel _InfinityUI;

    private float MaxBreakVal = 10.0f;
    private float BreakOffset = 0.0f;
    public float CurBreakVal = 0.0f;
    public float _CurBreakVal
    {
        get { return CurBreakVal; }
        set
        {
            CurBreakVal = value;
            _playerskillUI.SetSlowUI(CurBreakVal, MaxBreakVal);
        }
    }

    //public UISprite _BreakSprite;

    private float MaxInvincibilityVal = 10.0f;
    private float InvincibilityOffset = 0.0f;
    public float CurInvincibility = 0.0f;
    public float _CurInvincibility
    {
        get { return CurInvincibility; }
        set
        {
            CurInvincibility = value;
            _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);
        }
    }
    //public UISprite _InvincibilitySprite;

    //public UnityStandardAssets.ImageEffects.MotionBlur _Blur;

    public GameObject _PauseBtnTrans;
    public GameObject _InfiPauseBtnTrans;

    public float timeOutThreshold = 15.0f;   //  플레이어가 사라짐을 간주하기 위한 시간.
    //public float timeOutThreshold = 8.5f;   //  플레이어가 사라짐을 간주하기 위한 시간.
    public float _timeOutCheckInterval = 1.0f;  //  시스템이 시간 초과를 확인해야하는 빈도.
    public float _nextTimeoutCheck = 0.0f;  //  시간을 더한 간격


    //  멀티 게임
    //private float _FullDistance = 1080.0f;
    private float _FullDistance = 999.0f;   //  27(개당길이) * 37(블럭 개수)
    public GameObject _SliderObj;
    public UISlider _MySlider;
    public UISlider _EnemySlider;

    public SwipeMotions _SwipMotion;

    private List<MultiBlockInfo> _MultiBlockInfoList;
    private List<MultiBlockInfo> _MasterBlockInfoList;

    private int _MultiMapIndex = -1;

    public bool _IsOtherPlayerOut = false;

    void Start()
    {
        //  메인메뉴에서 추가될 키 초기화
        GameInfoManager.instance._AccumulateKeys = 0;

        //  안드로이드 백버튼 상태 갱신
        AndroidEscape.instance.CState = CurrentState.INGAME;

        //  파츠 셋팅
        if (_PlayerAI != null)
            _PlayerAI.SetCostomParts();
        else
            Debug.Log("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&& 6666 &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");

        SkillSet();     //  스킬 셋팅
        _ClearEffect.SetActive(false);

        BGMCLIP temp_clip = (BGMCLIP)Random.Range(1, SoundManager.instance._arrAudioClip.Length);
        SoundManager.instance.PlayBGM(temp_clip);

        switch (GameInfoManager.instance._GameMode)
        {
            case GameMode.NONE: { } break;
            case GameMode.INFINITY:
                {
                    _SliderObj.SetActive(false);
                    _InfinityObj.SetActive(true);
                    SetInfinityStartUI();

                    //GeneralIndex = 5;

                    StartCoroutine(CreateInfinityBlock());
                    OnMissionPanel();
                }
                break;

            case GameMode.MULTIPLAY:
                {
                    SetupMultiplayerGame();
                    _SliderObj.SetActive(true);
                    _InfinityObj.SetActive(false);
                    SetMultiStartUI();  //  맵 생성해서 슬레이브에 보내줌 (그냥 따로 버전)
                    StartCoroutine(CreateMultiBlock());
                    OnMissionPanel();   //  여기서 게임이 시작됨

                    StartCoroutine(ConfirmMultiPlayer());
                }
                break;

            case GameMode.STAGE:
                {
                    //StartCoroutine(SetDefaultKeyTime(5));

                    ComboCnt = 0;   //  콤보 카운트 갱신

                    _InfinityObj.SetActive(false);
                    InitStageInfo();
                    SetStartUI();

                    switch ((StageType)_Stagetype)
                    {
                        case StageType.S_O:
                        case StageType.S_O_T: { _IsOilLackMode = true; } break;
                    }

                    StartCoroutine(CreateBlock());
                    OnMissionPanel();
                }
                break;
        }

        _PlayerAI._ManualTrail.offset = maxspeeed * -0.01f;
    }

    public void SkillSet()
    {
        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            //  무적 스킬
            InvincibilityOffset = GameDataManager.instance._BoosterSkillData[7]._fvalue;
            MaxInvincibilityVal = 10.0f;
            CurInvincibility = 0.0f;
            _IsInvincibility = false;

            //  슬로우 스킬
            BreakOffset = GameDataManager.instance._SlowSkillData[7]._fvalue;
            MaxBreakVal = 10.0f;
            CurBreakVal = 0.0f;
            _IsSlowly = false;

            //  시간 정복자
            _ReduceTime = GameDataManager.instance._TimeSkillData[7]._fvalue;

            //  견고한 범퍼
            _AvoidProbability = GameDataManager.instance._BumperSkillData[7]._ivalue;

            //  도로위의 행운아
            _AdditionScore = GameDataManager.instance._LuckySkillData[7]._ivalue;

            //  자석
            _MagnetDistance = GameDataManager.instance._MagnetSkillData[7]._fvalue;

            _Magnet = true;
            _SwipMotion.Init();
        }
        else
        {
            //  무적 스킬
            if (UserDataManager.instance._UserInfo._BoosterLevel == 0)
            {
                if (_PlayerAI._HudUIObj != null)
                    _PlayerAI._HudUIObj.GetComponent<PlayerSkillUI>()._OriOil.SetActive(false); //  UI를 보이지 않음
            }
            else
                InvincibilityOffset = GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel]._fvalue;

            MaxInvincibilityVal = 10.0f;
            CurInvincibility = 0.0f;
            _IsInvincibility = false;

            //  슬로우 스킬
            if (UserDataManager.instance._UserInfo._SlowLevel == 0)
            {
                if (_PlayerAI._HudUIObj != null)
                    _PlayerAI._HudUIObj.GetComponent<PlayerSkillUI>()._BlkOil.SetActive(false); //  UI를 보이지 않음
            }
            else
                BreakOffset = GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel]._fvalue;

            MaxBreakVal = 10.0f;
            CurBreakVal = 0.0f;
            _IsSlowly = false;

            //  시간 정복자
            if (UserDataManager.instance._UserInfo._TimeLevel != 0)
                _ReduceTime = GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel]._fvalue;
            else
                _ReduceTime = 7.0f;

            //  견고한 범퍼
            if (UserDataManager.instance._UserInfo._BumperLevel != 0)
                _AvoidProbability = GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel]._ivalue;
            else
                _AvoidProbability = 0;

            //  도로위의 행운아
            if (UserDataManager.instance._UserInfo._LuckyLevel != 0)
                _AdditionScore = GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel]._ivalue;
            else
                _AdditionScore = 0;

            //  자석
            if (UserDataManager.instance._UserInfo._MagnetLevel != 0)
                _MagnetDistance = GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel]._fvalue;
            else
                _MagnetDistance = 0;

            _Magnet = true;
            _SwipMotion.Init();
        }
    }

    public void OnTimeUIScale() //  시간UI 스케일
    {
        _TimeTweenScale.enabled = true;
        _TimeTweenScale.ResetToBeginning();
    }

    IEnumerator OnMissionStartUI()
    {
        yield return new WaitForSeconds(0.5f);

        OnMissionPanel();
    }

    IEnumerator GameStartForVoice()
    {
        yield return new WaitForSeconds(0.5f);

        STARTVOCALCLIP temp_clip = (STARTVOCALCLIP)Random.Range(0, SoundManager.instance._StartVocalClip.Length);
        SoundManager.instance.PlayEFM(temp_clip);

        AddBlahHud(_PlayerTrans);

        //while (true)
        //{
        //    yield return new WaitForSeconds(0.1f);
        //    if (!SoundManager.instance._EfmStorage.isPlaying)
        //        break;
        //}

        yield return new WaitForSeconds(0.5f);

        //if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY && !PhotonNetwork.player.IsMasterClient)
        //{
        //    while (true)
        //    {
        //        if (_IsSlaveReady)
        //            break;

        //        yield return null;
        //    }
        //}

        GameStart();
    }

    void SetInfinityStartUI()
    {
        //  스테이지 목표 셋팅
        sb.Length = 0;
        _StageTimerLabel.text = sb.AppendFormat("{0} s", (int)_StageTime).ToString();
        sb.Length = 0;
        _FuelLabel.text = sb.AppendFormat("{0}L", _CurFuel).ToString();
        _FuelGauge.fillAmount = (float)_CurFuel / (float)_MaxFuel;
        sb.Length = 0;
        _ScoreLabel.text = sb.AppendFormat("{0} / {1}", _CurGoalScore, _MaxGoalScore).ToString();
        _ScoreGauge.fillAmount = (float)_CurGoalScore / (float)_MaxGoalScore;

        //  스테이지 타입 셋팅
        _GearPanel.SetActive(false);
        _Oilpanel.SetActive(false);
        _TimerPanel.SetActive(false);
        _OilSpriteUnable.SetActive(false);
        _TimeSpriteUnable.SetActive(false);
        _IsNoOil = true;

        _PauseBtnTrans.SetActive(false);
        _InfiPauseBtnTrans.SetActive(true);

        _PauseOption.GetComponent<PausePopup>().SetPausePopupInfo(_StageNum, true);

        InfiniteMapGenerator();

        //MultiMapGenerator();
    }

    void SetMultiStartUI()
    {
        //  스테이지 목표 셋팅
        sb.Length = 0;
        _StageTimerLabel.text = sb.AppendFormat("{0} s", (int)_StageTime).ToString();
        sb.Length = 0;
        _FuelLabel.text = sb.AppendFormat("{0}L", _CurFuel).ToString();
        _FuelGauge.fillAmount = (float)_CurFuel / (float)_MaxFuel;
        sb.Length = 0;
        _ScoreLabel.text = sb.AppendFormat("{0} / {1}", _CurGoalScore, _MaxGoalScore).ToString();
        _ScoreGauge.fillAmount = (float)_CurGoalScore / (float)_MaxGoalScore;

        //  스테이지 타입 셋팅
        _GearPanel.SetActive(false);
        _Oilpanel.SetActive(false);
        _TimerPanel.SetActive(false);
        _OilSpriteUnable.SetActive(false);
        _TimeSpriteUnable.SetActive(false);
        _IsNoOil = true;

        _PauseBtnTrans.SetActive(false);
        _InfiPauseBtnTrans.SetActive(true);

        _PauseOption.GetComponent<PausePopup>().SetPausePopupInfo(_StageNum, true);

        //  같은 맵
        //if (PhotonNetwork.player.IsMasterClient)
        //    MultiMapGenerator();
        //else
        //    StartCoroutine("ConfirmMasterData");

        //  다른 맵
        MultiMapGenerator();
    }

    IEnumerator ConfirmMasterData()
    {
        while (true)
        {
            if (GameInfoManager.instance._IsMasterDataDownLoad)
            {
                MultiMapGenerator();
                Debug.Log("ConfirmMasterData corutine");
                break;
            }

            yield return null;
        }
    }

    void SetStartUI()
    {
        //  스테이지 목표 셋팅
        sb.Length = 0;
        _StageTimerLabel.text = sb.AppendFormat("{0} s", (int)_StageTime).ToString();
        sb.Length = 0;
        _FuelLabel.text = sb.AppendFormat("{0}L", _CurFuel).ToString();
        _FuelGauge.fillAmount = (float)_CurFuel / (float)_MaxFuel;
        sb.Length = 0;
        _ScoreLabel.text = sb.AppendFormat("{0} / {1}", _CurGoalScore, _MaxGoalScore).ToString();
        _ScoreGauge.fillAmount = (float)_CurGoalScore / (float)_MaxGoalScore;

        //  스테이지 타입 셋팅
        switch ((StageType)_Stagetype)
        {
            case StageType.NONE: { _GearPanel.SetActive(false); _Oilpanel.SetActive(false); _TimerPanel.SetActive(false); _OilSpriteUnable.SetActive(false); _TimeSpriteUnable.SetActive(false); } break;
            case StageType.S_: { _GearPanel.SetActive(true); _Oilpanel.SetActive(false); _TimerPanel.SetActive(false); _OilSpriteUnable.SetActive(true); _TimeSpriteUnable.SetActive(true); _IsNoOil = true; } break;
            case StageType.S_O: { _GearPanel.SetActive(true); _Oilpanel.SetActive(true); _TimerPanel.SetActive(false); _OilSpriteUnable.SetActive(false); _TimeSpriteUnable.SetActive(true); _IsNoOil = false; } break;
            case StageType.S_O_T: { _GearPanel.SetActive(true); _Oilpanel.SetActive(true); _TimerPanel.SetActive(true); _OilSpriteUnable.SetActive(false); _TimeSpriteUnable.SetActive(false); _IsNoOil = false; } break;
            case StageType.S_T: { _GearPanel.SetActive(true); _Oilpanel.SetActive(false); _TimerPanel.SetActive(true); _OilSpriteUnable.SetActive(true); _TimeSpriteUnable.SetActive(false); _IsNoOil = true; } break;
        }

        _PauseBtnTrans.SetActive(true);
        _InfiPauseBtnTrans.SetActive(false);

        //  UI에 왜 이게 있지? 
        GeneralMapGenerator(30);    //  일반맵 미리 생성해 놓기(30개)
    }

    float temp_Time = 0;    //  스테이지 게임 플레이 시간

    // Update is called once per frame
    float temp_deltaTime = 0;
    public bool _IsTerminateCar = false;

    public bool _IsFever = false;
    float _FeverTime = 0.0f;

    Vector3 _VZero = Vector3.zero;

    public int _ExistentMapCnt = 0;     //  현재 나와있는 맵의 개수

    public bool _IsMultiStart = false;

    IEnumerator CreateMultiBlock()
    {
        MultiMapIndex = _InfinityMapInfoList.Count - 1; //  맵 수만큼 만들기
        MultiMapCreate();
        //StartInifityMapCreate();

        //if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY && !PhotonNetwork.player.IsMasterClient)
        //{
        //    while (true)
        //    {
        //        if (_IsSlaveReady)
        //        {
        //            MultiMapIndex = _InfinityMapInfoList.Count - 1; //  맵 수만큼 만들기
        //            MultiMapCreate();
        //            //StartInifityMapCreate();
        //            break;
        //        }

        //        yield return null;
        //    }
        //}
        //else
        //{
        //    MultiMapIndex = _InfinityMapInfoList.Count - 1; //  맵 수만큼 만들기
        //    MultiMapCreate();
        //    //StartInifityMapCreate();
        //}



        int temp_BlockNum = 1;

        while (true)
        {
            //if (_MultiCarTrans != null && _MultiCar != null)    //  상대방 차가 앞으로 가면 그만큼 맵을 더 많이 생성
            //{
            //    if (_MultiCarTrans.position.z >= 192.0f) temp_BlockNum = 10;
            //    else if (_MultiCarTrans.position.z >= 168.0f) temp_BlockNum = 9;
            //    else if (_MultiCarTrans.position.z >= 144.0f) temp_BlockNum = 8;
            //    else if (_MultiCarTrans.position.z >= 120.0f) temp_BlockNum = 7;
            //    else if (_MultiCarTrans.position.z >= 96.0f) temp_BlockNum = 6;
            //    else if (_MultiCarTrans.position.z >= 72.0f) temp_BlockNum = 5;
            //    else if (_MultiCarTrans.position.z >= 48.0f) temp_BlockNum = 4;
            //    else if (_MultiCarTrans.position.z >= 24.0f) temp_BlockNum = 3;
            //}

            if (_ExistentMapCnt <= temp_BlockNum)   //  맵 생성
            {
                MultiMapCreate();
                _ExistentMapCnt++;
            }

            yield return null;
        }
    }

    IEnumerator CreateInfinityBlock()
    {
        //StartInifityMapCreate();
        InfinityMapCreate();

        while (true)
        {
            if (_ExistentMapCnt <= 1)   //  맵 생성
            {
                InfinityMapCreate();
                _ExistentMapCnt++;
            }

            yield return null;
        }
    }

    IEnumerator CreateBlock()
    {
        StartMapCreate();
        //int temp_BlockNum = 3;
        while (true)
        {
            if (_ExistentMapCnt <= 1)   //  맵 생성
            {
                GeneralMapCreate();
                _ExistentMapCnt++;
            }

            yield return null;
        }
    }

    //Color BoosterM = new Color();
    public float infinitytemp = 0.0f;
    float temp_fillAmount = 0.0f;

    bool _IsLackTime = false;
    bool IsLackTime
    {
        get { return _IsLackTime; }
        set
        {
            _IsLackTime = value;

            if (!_IsLackTime)
                _IsFirstLackTime = true;
        }
    }

    bool _IsLackOil = false;
    bool IsLackOil
    {
        get { return _IsLackOil; }
        set
        {
            _IsLackOil = value;

            if (!_IsLackOil)
                _IsFirstLackOil = true;
        }
    }

    float _LackTimeDtime = 0.0f;
    float _LackOilDtime = 0.0f;

    int temp_MileCnt = -1;

    float temp_NetworkConfirmTime = 0;

    IEnumerator ConfirmMultiPlayer()
    {
        while (true)
        {
            if (_IsGameOver)
            {
                break;
            }
            else
            {
                if (_IsOtherPlayerOut)
                {
                    Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^    234    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^");
                    //GameInfoManager.instance._IsPause = true;
                    _MultiStandLoading.SetActive(false);
                    _BackGround.SetActive(false);
                    Time.timeScale = 1.0f;

                    GameOver(GameOverType.SUCCESS_GAME);
                }
            }

            yield return null;
        }
    }

    //int _temp_nan = 0;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.PageUp))
        {
            //TestTexture();
            SetFever(true);

            //_temp_nan++;
            ////System.Random temp_r = new System.Random((int)System.DateTime.Now.Ticks);
            //int temp_ambulanceprob = GameDataManager.instance._Random.Next(0, 100);
            //Debug.Log(string.Format("[{0}]Random Number : {1}",_temp_nan.ToString(), temp_ambulanceprob.ToString()));
        }

        if (Input.GetKeyDown(KeyCode.PageDown))
        {
            Debug.Log("Setver Time : " + PhotonProtocol.instance.GetServerTime().ToString());
        }

        if (!_IsGamePlaying)
            return;

        temp_deltaTime = Time.smoothDeltaTime;

        if (!_IsGamePlaying || _IsClearDirection) { }
        else
        {
            temp_Time += temp_deltaTime;

            //_SpeedTest.text = string.Format(_PlayerAI.currentSpeed.ToString());

            ////////////////////////////////////////////////////////////////////////////////////////////////////
            //  SLOW Skill

            if (IsSlowly)
            {
                if (CurBreakVal <= 0.0f)
                {
                    _CurBreakVal = 0.0f;
                    IsSlowly = false;
                }
                else
                {
                    _CurBreakVal -= Time.smoothDeltaTime * 5.0f;
                    temp_fillAmount = CurBreakVal / MaxBreakVal;
                }
            }
            else
            {
                if (CurBreakVal < MaxBreakVal)
                {
                    _CurBreakVal += Time.smoothDeltaTime * (MaxBreakVal / BreakOffset);
                    temp_fillAmount = CurBreakVal / MaxBreakVal;
                }
                else
                    _CurBreakVal = MaxBreakVal;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////
            //  Invincibility Skill

            if (_IsInvincibility)
            {
                if (CurInvincibility <= 0.0f)
                {
                    _CurInvincibility = 0.0f;
                    _IsInvincibility = false;
                }
                else
                {
                    _CurInvincibility -= Time.smoothDeltaTime * (MaxInvincibilityVal / InvincibilityOffset);
                    temp_fillAmount = CurInvincibility / MaxInvincibilityVal;

                    //BoosterM = _PlayerAI._Shield.GetComponent<ParticleSystemRenderer>().material.GetColor("_TintColor");// .color;
                    //if (temp_fillAmount > 0.5f)
                    //    BoosterM.a = 0.5f;
                    //else
                    //    BoosterM.a = temp_fillAmount;
                    //_PlayerAI._Shield.GetComponent<ParticleSystemRenderer>().material.SetColor("_TintColor", BoosterM);
                }
            }
            else
            {
                if (CurInvincibility < MaxInvincibilityVal)
                {
                    _CurInvincibility += Time.smoothDeltaTime;
                    temp_fillAmount = CurInvincibility / MaxInvincibilityVal;

                    //BoosterM = _PlayerAI._Shield.GetComponent<ParticleSystemRenderer>().material.GetColor("_TintColor");// .color;
                    //if (temp_fillAmount > 0.5f)
                    //    BoosterM.a = 0.5f;
                    //else
                    //    BoosterM.a = temp_fillAmount;
                    //_PlayerAI._Shield.GetComponent<ParticleSystemRenderer>().material.SetColor("_TintColor", BoosterM);
                }
                else
                    _CurInvincibility = MaxInvincibilityVal;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////

            if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
            {
                if (!_PlayerAI._IsDie)
                {
                    _playtimes = temp_Time;

                    //infinitytemp += currentSpeed * temp_deltaTime;
                    infinitytemp += _PlayerAI.currentSpeed * temp_deltaTime;
                    _InfinityUI.text = infinitytemp.ToString("N1");
#if ACHIEVEMENT
                    //  업적 (무한 질주)

                    if (!UserDataManager.instance._UserInfo.achievement_achi_14_5)
                    {
                        temp_MileCnt = (int)UserDataManager.instance._UserInfo._InfiBestMiles + (int)infinitytemp;

#if !UNITY_EDITOR && UNITY_ANDROID
                        if (!UserDataManager.instance._UserInfo.achievement_achi_14_5 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_8); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_4 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_8); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_3 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_8); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_2 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_8); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_1 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_7); }
#elif !UNITY_EDITOR && UNITY_IOS
                        if (!UserDataManager.instance._UserInfo.achievement_achi_14_5 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_5); AGCManager.instance.SetAchievements("gallop_V"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_4 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_4); AGCManager.instance.SetAchievements("gallop_IV"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_3 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_3); AGCManager.instance.SetAchievements("gallop_III"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_2 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_2); AGCManager.instance.SetAchievements("gallop_II"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_14_1 && temp_MileCnt >= UserDataManager.instance.achievement_achi_14_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.GALLOP_1); AGCManager.instance.SetAchievements("gallop_I"); }
#elif UNITY_EDITOR

#endif
                    }
#endif
                }
            }
            else if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
            {
                if (_IsOtherPlayerOut && !_IsGameOver)
                {
                    //GameInfoManager.instance._IsPause = true;
                    _MultiStandLoading.SetActive(false);
                    _BackGround.SetActive(false);
                    Time.timeScale = 1.0f;

                    GameOver(GameOverType.SUCCESS_GAME);
                }
                else
                {
                    if (_IsMultiStart)
                    {
                        if (_IsUpdateStart)
                            temp_LostingTime += temp_deltaTime;

                        //_playtimes = temp_Time;

                        //if (Time.time > _nextTimeoutCheck)  //  한번씩 확인
                        //{
                        //    CheckForTimeOuts();
                        //    _nextTimeoutCheck = Time.time + _timeOutCheckInterval;
                        //}

                        //  5초에 한번씩 네트워크 확인 후 끊겨 있으면 강제 패배
                        temp_NetworkConfirmTime += temp_deltaTime;

                        if (temp_NetworkConfirmTime >= 5.0f)
                        {
                            temp_NetworkConfirmTime = 0;

                            if (!NetworkManager.instance.CheckNetwork())
                            {
                                GameOver(GameOverType.CAUSE_DESTORY);
                            }
                        }

                        //infinitytemp += currentSpeed * temp_deltaTime;
                        infinitytemp += _PlayerAI.currentSpeed * temp_deltaTime;
                        _MySlider.value = infinitytemp / _FullDistance;

                        if (Time.time > _nextBroadcastTime)
                        {
                            Debug.Log("Init Move : " + _PlayerAI.Trans.position.x.ToString() + "```````````````````````````");

                            PhotonProtocol.instance.SendMyUpdateForEach(_PlayerAI.Trans.position.x, infinitytemp);
                            _nextBroadcastTime = Time.time + .33f;
                        }

                        if (temp_LostingTime >= 5.0f)
                        {
                            GameOver(GameOverType.SUCCESS_GAME);
                        }

                        //if (_MySlider.value >= 1)
                        //{
                        //    Debug.Log("Game Success!! " + infinitytemp.ToString() + "Miles!!!");
                        //    GameOver(GameOverType.SUCCESS_GAME);
                        //}
                    }
                }


            }
            else if (GameInfoManager.instance._GameMode == GameMode.STAGE)
            {
                switch ((StageType)_Stagetype)
                {
                    case StageType.NONE: { } break;
                    case StageType.S_:
                        {
                            if (temp_Time >= 1.0f)
                            {
                                _playtimes = temp_Time;

                                //if (_playtimes >= 120.0f && !_IsTerminateCar)
                                //{
                                //    _IsTerminateCar = true;
                                //    CreateTerminateCar();
                                //}

                                temp_Time = 0;
                            }

                            if (_ClearGoalScore >= _MaxGoalScore)
                                GameOver(GameOverType.SUCCESS_GAME); //  게임 성공
                        }
                        break;

                    case StageType.S_T:
                        {
                            AddLackTimeObj();

                            if (temp_Time >= 1.0f)
                            {
                                _playtimes = temp_Time;
                                StageTime -= temp_Time;
                                temp_Time = 0;
                            }

                            if (StageTime <= 0.0f) GameOver(GameOverType.CAUSE_TIME);    //  게임 실패
                            if (_ClearGoalScore >= _MaxGoalScore)
                                GameOver(GameOverType.SUCCESS_GAME);    //  게임 성공
                        }
                        break;

                    case StageType.S_O:
                        {
                            AddLackOilObj();

                            if (temp_Time >= 1.0f)
                            {
                                _playtimes = temp_Time;

                                //if (_playtimes >= 120.0f && !_IsTerminateCar)
                                //{
                                //    _IsTerminateCar = true;
                                //    CreateTerminateCar();
                                //}

                                temp_Time = 0;
                            }

                            if (_IsMoving)
                            {
                                _PressTime += temp_deltaTime;

                                if (_PressTime >= 0.5f)
                                {
                                    if (!GameInfoManager.instance._IsNoOilFray && !_PlayerAI._IsDie)
                                        CurFuel -= 1;

                                    _PressTime = 0.0f;
                                }
                            }
                            else _PressTime = 0.0f;


                            if (_CurFuel <= 0.0f) GameOver(GameOverType.CAUSE_OIL);  //  게임 실패
                            if (_ClearGoalScore >= _MaxGoalScore)
                                GameOver(GameOverType.SUCCESS_GAME);    //  게임 성공
                        }
                        break;

                    case StageType.S_O_T:
                        {
                            AddLackOilObj();
                            AddLackTimeObj();

                            if (temp_Time >= 1.0f)
                            {
                                _playtimes = temp_Time;
                                StageTime -= temp_Time;
                                temp_Time = 0;
                            }

                            if (_IsMoving)
                            {
                                _PressTime += temp_deltaTime;

                                if (_PressTime >= 0.5f)
                                {
                                    if (!GameInfoManager.instance._IsNoOilFray && !_PlayerAI._IsDie)
                                        CurFuel -= 1;
                                    _PressTime = 0.0f;
                                }
                            }
                            else _PressTime = 0.0f;

                            if (StageTime <= 0.0f) GameOver(GameOverType.CAUSE_TIME);  //  게임 실패
                            if (_CurFuel <= 0.0f) GameOver(GameOverType.CAUSE_OIL);
                            if (_ClearGoalScore >= _MaxGoalScore)
                                GameOver(GameOverType.SUCCESS_GAME);    //  게임 성공
                        }
                        break;
                }
            }

            if (_IsScoreFillGauge)
            {
                if (_CurGoalScore > _ClearGoalScore)
                {
                    _ClearGoalScore += temp_deltaTime * 500.0f;
                    _ScoreGauge.fillAmount = _ClearGoalScore / (float)_MaxGoalScore;

                    sb.Length = 0;

                    if (_ClearGoalScore >= _MaxGoalScore)
                        _ClearGoalScore = _MaxGoalScore;

                    _ScoreLabel.text = sb.AppendFormat("{0} / {1}", (int)_ClearGoalScore, _MaxGoalScore).ToString();
                }
                else
                {
                    if (_CurGoalScore >= _MaxGoalScore)
                    {
                        _CurGoalScore = _MaxGoalScore;
                        _ClearGoalScore = _CurGoalScore;
                    }
                    else
                        _ClearGoalScore = _CurGoalScore;

                    _ScoreGauge.fillAmount = _CurGoalScore / (float)_MaxGoalScore;
                    _IsScoreFillGauge = false;
                }

                //if (_CurGoalScore > temp_Scorebit)
                //{
                //    temp_Scorebit += temp_deltaTime * 500.0f;
                //    _ScoreGauge.fillAmount = temp_Scorebit / (float)_MaxGoalScore;

                //    //sb.Length = 0;
                //    //_ScoreLabel.text = sb.AppendFormat("{0} / {1}", _CurGoalScore, _MaxGoalScore).ToString();
                //}
                //else
                //{
                //    _ScoreGauge.fillAmount = _CurGoalScore / (float)_MaxGoalScore;
                //    _IsScoreFillGauge = false;
                //}
            }
        }

        if (_IsFever)
        {
            if (!_IsGamePlaying)
                return;

            _FeverTime += temp_deltaTime;

            if (_FeverTime >= 3.0f)
            {
                _FeverTime = 0.0f;
                _IsFever = false;
                SetFever(_IsFever);
            }
        }
    }

    bool _IsFirstLackTime = true;
    void AddLackTimeObj()
    {
        if (_IsLackTime)
        {
            Vector3 temp_v = new Vector3(25.0f, 0.0f, 15.0f);

            if (_IsFirstLackTime)
            {
                GameObject LackTimeObj = MapPoolManager.instance.Instantiate("lack_sign_time");
                LackTimeObj.transform.position = new Vector3(3.2f, -0.5f, 16f);
                LackTimeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                LackTimeObj.transform.localRotation = Quaternion.Euler(temp_v);
                LackTimeObj.SetActive(true);
                _IsFirstLackTime = false;
            }

            _LackTimeDtime += temp_deltaTime;

            if (_LackTimeDtime > 2.0f)
            {
                GameObject LackTimeObj = MapPoolManager.instance.Instantiate("lack_sign_time");
                LackTimeObj.transform.position = new Vector3(3.2f, -0.5f, 16f);
                LackTimeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                LackTimeObj.transform.localRotation = Quaternion.Euler(temp_v);
                LackTimeObj.SetActive(true);

                _LackTimeDtime = 0.0f;
            }
        }
        else
        {
            _LackTimeDtime = 0.0f;
        }
    }

    bool _IsFirstLackOil = true;
    void AddLackOilObj()
    {
        if (_IsLackOil)
        {
            Vector3 temp_v = new Vector3(-25.0f, 180.0f, 15.0f);
            if (_IsFirstLackOil)
            {
                GameObject LackOilObj = MapPoolManager.instance.Instantiate("lack_sign_oil");
                LackOilObj.transform.position = new Vector3(-3.06f, -0.5f, 16f);
                LackOilObj.transform.localRotation = Quaternion.Euler(temp_v);
                LackOilObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                LackOilObj.SetActive(true);
                _IsFirstLackOil = false;
            }

            _LackOilDtime += temp_deltaTime;

            if (_LackOilDtime > 2.0f)
            {
                GameObject LackOilObj = MapPoolManager.instance.Instantiate("lack_sign_oil");
                LackOilObj.transform.position = new Vector3(-3.06f, -0.5f, 16f);
                LackOilObj.transform.localRotation = Quaternion.Euler(temp_v);
                LackOilObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                LackOilObj.SetActive(true);

                _LackOilDtime = 0.0f;
            }
        }
        else
        {
            _LackOilDtime = 0.0f;
        }
    }

    public void GameOver(GameOverType causetype)
    {
        if (_IsGameOver)
            return;
        else
            _IsGameOver = true;

        Debug.Log("MUL = Multi User Data Save !!! -------------- 14");
        //  시간 사운드 종료
        _WarnSndType = TIMELECKSOUND.NONE;

        //  부스터 스킬 사운드 스탑
        SoundManager.instance.StopEFMForVolme();

        //  시간, 오일 표지판 초기화
        _IsLackOil = false;
        _IsLackTime = false;

        _IsEnablePause = false;

        BtnReset();

        if (_IsFever)
            StartCoroutine(OnGameOverProgress(causetype));
        else
        {
            Debug.Log("MUL = Multi User Data Save !!! -------------- 16");

            switch (causetype)
            {
                case GameOverType.CAUSE_DESTORY:
                    {
                        _IsGamePlaying = false;
                        _IsGameStop = true;
                        GameInfoManager.instance._IsPause = true;
                        //StartCoroutine(PlayGameOverSound(false));
                        Debug.Log("MUL = Multi User Data Save !!! -------------- 11");
                        GameFail(UserInfoType.ISDESTROY);
                    }
                    break;

                case GameOverType.CAUSE_OIL:
                    {
                        _IsGamePlaying = false;
                        _IsGameStop = true;
                        GameInfoManager.instance._IsPause = true;
                        //StartCoroutine(PlayGameOverSound(false));
                        Debug.Log("MUL = Multi User Data Save !!! -------------- 12");
                        GameFail(UserInfoType.ISOIL);
                    }
                    break;

                case GameOverType.CAUSE_TIME:
                    {
                        _IsGamePlaying = false;
                        _IsGameStop = true;
                        GameInfoManager.instance._IsPause = true;
                        //StartCoroutine(PlayGameOverSound(false));
                        //Debug.Log("MUL = Multi User Data Save !!! -------------- 13");
                        GameFail(UserInfoType.ISTIME);
                    }
                    break;

                case GameOverType.SUCCESS_GAME:
                    {

                        if (_IsPhotonWin)
                        {
                            _IsPhotonWin = false;
                        }
                        else
                        {
                            if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
                            {
                                PhotonProtocol.instance.SendGameOverForEach(0);
                            }
                        }

                        Debug.Log("MUL = Multi User Data Save !!! -------------- 13");
                        //  빡! 채운다
                        //_ScoreGauge.fillAmount = _CurGoalScore / (float)_MaxGoalScore;
                        //_IsScoreFillGauge = false;

                        StartCoroutine(ClearDirection());
                        //StartCoroutine(PlayGameOverSound(true));
                        //GameSuccess();
                    }
                    break;
            }
        }
    }

    IEnumerator PlayGameOverSound(bool IsClear)
    {
        if (IsClear)
        {
            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_CLEAR);

            yield return new WaitForSeconds(0.5f);

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_CLEAR_VOICE);
        }
        else
        {
            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FAIL);

            yield return new WaitForSeconds(0.5f);

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FAIL_VOICE);
        }
    }

    IEnumerator OnGameOverProgress(GameOverType causetype)
    {
        //Debug.Log("MUL = Multi User Data Save !!! -------------- 14");

        _FeverTime = 0.0f;
        _IsFever = false;
        SetFever(false);

        yield return new WaitForSeconds(2.0f);

        _IsGamePlaying = false;
        _IsGameStop = true;
        GameInfoManager.instance._IsPause = true;
        //Time.timeScale = 0.0f;

        switch (causetype)
        {
            case GameOverType.CAUSE_DESTORY: { GameFail(UserInfoType.ISDESTROY); } break;
            case GameOverType.CAUSE_OIL: { GameFail(UserInfoType.ISOIL); } break;
            case GameOverType.CAUSE_TIME: { GameFail(UserInfoType.ISTIME); } break;
            case GameOverType.SUCCESS_GAME:
                {
                    StartCoroutine(ClearDirection());
                    //GameSuccess();
                }
                break;
        }
    }

    bool _Recovery = false;

    IEnumerator ClearDirection()
    {
        Debug.Log("MUL = Multi User Data Save !!! -------------- 20");

        GameObject[] EnemyCars = GameObject.FindGameObjectsWithTag("Enemy");    //  적차
        for (int i = 0; i < EnemyCars.Length; i++)
            MapPoolManager.instance.Remove(EnemyCars[i].gameObject, EnemyCars[i].gameObject.name);
        Debug.Log("MUL = Multi User Data Save !!! -------------- 21");
        GameObject[] DangerCars = GameObject.FindGameObjectsWithTag("DangerCar");   //  위험 차
        for (int i = 0; i < DangerCars.Length; i++)
            MapPoolManager.instance.Remove(DangerCars[i].transform.root.gameObject, DangerCars[i].transform.root.gameObject.name);
        Debug.Log("MUL = Multi User Data Save !!! -------------- 22");
        GameObject[] Items = GameObject.FindGameObjectsWithTag("ITEM"); //  아이템
        for (int i = 0; i < Items.Length; i++)
            MapPoolManager.instance.Remove(Items[i].transform.root.gameObject, Items[i].transform.root.gameObject.name);
        Debug.Log("MUL = Multi User Data Save !!! -------------- 23");
        GameObject[] Obstacles = GameObject.FindGameObjectsWithTag("Obstacle"); //  장애물
        for (int i = 0; i < Obstacles.Length; i++)
            MapPoolManager.instance.Remove(Obstacles[i].gameObject, Obstacles[i].gameObject.name);
        Debug.Log("MUL = Multi User Data Save !!! -------------- 24");
        GameObject[] Effects = GameObject.FindGameObjectsWithTag("Effect"); //  이팩트
        for (int i = 0; i < Effects.Length; i++)
            MapPoolManager.instance.Remove(Effects[i].gameObject, Effects[i].gameObject.name);
        Debug.Log("MUL = Multi User Data Save !!! -------------- 25");
        float temp_dTime = 0.0f;

        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
            _MultiCar.OnCarDestroy();

        //_PlayerAI._playerinfoUI.gameObject.SetActive(false);
        _PlayerAI._playerskillUI.gameObject.SetActive(false);

        _PlayerAI.SetIdentityRotation();

        _IsClearDirection = true;
        StartCoroutine(SetTimeScale());

        Debug.Log("MUL = Multi User Data Save !!! -------------- 26");

        while (true)
        {
            temp_dTime += Time.smoothDeltaTime;

            if (temp_dTime >= 3.0f)
            {
                _IsClearDirection = false;
                Debug.Log("MUL = Multi User Data Save !!! -------------- 10");
                GameSuccess();
                break;
            }

            if (_Recovery)
                _PlayerTrans.Translate(Vector3.forward * 10.0f * Time.smoothDeltaTime, Space.World);
            else
                _PlayerTrans.Translate(Vector3.forward * 4.0f * Time.smoothDeltaTime, Space.World);

            yield return null;
        }
    }

    IEnumerator SetTimeScale()
    {
        yield return new WaitForSeconds(1.0f);

        _IsGamePlaying = false;
        _IsGameStop = true;
        _Recovery = true;
        GameInfoManager.instance._IsPause = true;
        Time.timeScale = 1.0f;

#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_CLEAR_FIRWORK);
#elif UNITY_EDITOR || UNITY_IOS
        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_CLEAR_FIRWORK);
#endif

        ShowClearEffect();

        yield break;
    }

    public void ShowClearEffect()
    {
        GameObject EffectObj = MapPoolManager.instance.Instantiate("ClearEffect");
        EffectObj.transform.position = _PlayerTrans.position;
        EffectObj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        EffectObj.SetActive(true);
    }

    public void SetFever(bool state)
    {
        _IsFever = state;

        if (state)
        {
            _IsFeverSkill = true;
            GameInfoManager.instance._IsNoOilFray = true;

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FEVER);

            int temp_nan = Random.Range(0, 3);
            switch (temp_nan)
            {
                case 0: { SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FEVER_VOICE_1); } break;
                case 1: { SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FEVER_VOICE_2); } break;
                case 2: { SoundManager.instance.PlayEFM(UEFFCLIP.EFF_FEVER_VOICE_3); } break;
            }

            //  오브젝트 전부 파괴
            GameObject[] _npc = GameObject.FindGameObjectsWithTag("Enemy");
            GameObject[] _obstacle = GameObject.FindGameObjectsWithTag("Obstacle");
            GameObject[] Items = GameObject.FindGameObjectsWithTag("ITEM");
            GameObject[] _DangerCar = GameObject.FindGameObjectsWithTag("DangerCar");

            for (int i = 0; i < _obstacle.Length; i++)
                MapPoolManager.instance.Remove(_obstacle[i], _obstacle[i].name);

            for (int i = 0; i < _npc.Length; i++)
                _npc[i].GetComponent<AI_Enemy>().ChangeState(AI_Base.AISTATE.DESTORY);

            for (int i = 0; i < Items.Length; i++)
                MapPoolManager.instance.Remove(Items[i].transform.root.gameObject, Items[i].transform.root.gameObject.name);

            for (int i = 0; i < _DangerCar.Length; i++)
                _DangerCar[i].GetComponent<AI_Enemy>().ChangeState(AI_Base.AISTATE.DESTORY);

            _PlayerAI.SetFever(state);
        }
        else
        {
            _PlayerAI.SetFever(state);
            StartCoroutine(ResetSpeed());
        }
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Skill & Another Car

    public bool _Inverse = false;
    public void InverseSkillLauncher()
    {
        StartCoroutine(OnInverse());
    }

    IEnumerator OnInverse()
    {
        _Inverse = true;
        SetInverseBtn(_Inverse);
        yield return new WaitForSeconds(3.0f);
        _Inverse = false;
        SetInverseBtn(_Inverse);
    }

    public void SetInverseBtn(bool isinverse)
    {
        Vector3 temp_LeftPos = new Vector3(800, 0, 0);
        Vector3 temp_RightPos = new Vector3(-800, 0, 0);

        //if (isinverse)
        //{
        //    _leftBtn.GetComponent<RectTransform>().localPosition = temp_LeftPos;
        //    _rightBtn.GetComponent<RectTransform>().localPosition = temp_RightPos;
        //}
        //else
        //{
        //    _leftBtn.GetComponent<RectTransform>().localPosition = Vector3.zero;
        //    _rightBtn.GetComponent<RectTransform>().localPosition = Vector3.zero;
        //}
    }

    public bool _Magnet = true;
    public void MagnetSkillLauncher()
    {
        StartCoroutine(OnMagnet());
    }

    IEnumerator OnMagnet()
    {
        _Magnet = true;
        yield return new WaitForSeconds(3.0f);
        _Magnet = false;
    }

    public UISprite _SkillGauge;
    public float _SkillGaugeVal = 0.0f;

    public bool _IsFeverSkill = false;
    IEnumerator ResetSpeed()
    {
        yield return new WaitForSeconds(2.0f);

        //  진짜 피버 끝! 속도를 원래 속도로 줄여줘야 함

        _IsFeverSkill = false;
        _PlayerAI.ResetPlayerSpeed();
        GameInfoManager.instance.CalculateFeverScore(_PlayerTrans);
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    void SetStageTimerLabel()
    {
        sb.Length = 0;
        _StageTimerLabel.text = sb.AppendFormat("{0} s", (int)_StageTime).ToString();
    }

    void SetFuelLabel()
    {
        sb.Length = 0;
        _FuelLabel.text = sb.AppendFormat("{0}L", _CurFuel).ToString();
    }

    void SetFuelGaugeFillAmount()
    {
        _FuelGauge.fillAmount = _CurFuel / (float)_MaxFuel;
    }

    void SetScoreLabel()
    {
        sb.Length = 0;

        if (_CurGoalScore >= _MaxGoalScore)
            _CurGoalScore = _MaxGoalScore;

        _ScoreLabel.text = sb.AppendFormat("{0} / {1}", _CurGoalScore, _MaxGoalScore).ToString();
    }

    bool _IsScoreFillGauge = false;
    //float temp_Scorebit = 0;

    void SetScoreGaugeFillAmount()
    {
        _IsScoreFillGauge = true;
        //_ScoreGauge.fillAmount = _CurGoalScore / (float)_MaxGoalScore;
    }

    private int _BlankCarCntTotal = 0;
    private int _EnemyCatTypeTotal = 0;

    void InitStageInfo()
    {
        //  스테이지의 정보를 받아옴
        _StageNum = GameInfoManager.instance._mCurStage;
#if UNITY_EDITOR
        int debugStage = UnityEditor.EditorPrefs.GetInt("DebugStartStage", -1);
        if (debugStage > 0) _StageNum = debugStage;
#endif
        _StageIndex = _StageNum - 1;
        _MapGroupNum = GameDataManager.instance._Stagedata[_StageIndex]._mapindex;
        _ObjectCntIndex = GameDataManager.instance._Stagedata[_StageIndex]._objectCntindex;
        _CartypeIndex = GameDataManager.instance._Stagedata[_StageIndex]._cartypeindex;
        _carpassive = GameDataManager.instance._Stagedata[_StageIndex]._carpassive;
        _itemprob = GameDataManager.instance._Stagedata[_StageIndex]._itemprob;
        _oilprob = GameDataManager.instance._Stagedata[_StageIndex]._oilprob;
        _obstacleindex = GameDataManager.instance._Stagedata[_StageIndex]._obstacleindex;
        //_BlanktypeIndex = GameDataManager.instance._Stagedata[_StageIndex]._blanktypeindex;
        //_BlankProb = GameDataManager.instance._Stagedata[_StageIndex]._blankprob;

        _OilAmount = GameDataManager.instance._Stagedata[_StageIndex]._oilamount;
        //_OilAmount = 15;

        _PlayTime = GameDataManager.instance._Stagedata[_StageIndex]._playtime;
        //_PlayTime = 20;

        _GoalScore = GameDataManager.instance._Stagedata[_StageIndex]._goalscore;

        _Ambulanceprob = GameDataManager.instance._Stagedata[_StageIndex]._ambulanceprob;
        _Carspeed = GameDataManager.instance._Stagedata[_StageIndex]._carspeed;
        _Stagetype = GameDataManager.instance._Stagedata[_StageIndex]._stagetype;

        _KeyMoney = GameDataManager.instance._Stagedata[_StageIndex]._KeyMoney;

        //  블록 가중치 테이블을 받아옴
        for (int i = 0; i < 4; i++)
        {
            _BlockNumList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._blocknum);
            _BlockWeightList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight);
            _BlockWeightTotal += GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight;
        }

        //  블록 차량수 가중치 테이블
        for (int i = 0; i < 20; i++)
        {
            _ObjectCntNumList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._objectnum);
            _ObjectCntWeightList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight);
            _ObjectCntWeightTotal += GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight;
        }

        //  아이템 가중치 테이블
        for (int i = 0; i < 5; i++)
            _ItemCntWeightTotal += GameDataManager.instance._ItempropData[_itemprob]._weightList[i];

        //  오일 가중치 테이블
        for (int i = 0; i < 5; i++)
            _OilCntWeightTotal += GameDataManager.instance._OilpropData[_oilprob]._weightList[i];

        //  장애물 가중치 테이블 데이터
        for (int i = 0; i < 4; i++)
            _ObstacleCntWeightTotal += GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[i];

        //  스테이지 오일, 시간, 목표 점수 등록
        _MaxFuel = _OilAmount;
        _CurFuel = _OilAmount;
        _StageTime = _PlayTime;
        _MaxGoalScore = _GoalScore;
        _CurGoalScore = 0;

        //  적차 타입 가중치 테이블
        for (int i = 0; i < GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList.Count; i++)
            _EnemyCatTypeTotal += GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList[i];

        //  빈맵 미리 생성해 놓기
        //BlankMapGenerator(30);

        //  유저정보 스테이지 갱신
        GameInfoManager.instance.SetUserInfo(UserInfoType.STAGE, _StageNum);

        //  멈춤 팝업에 스테이지 정보 넣기
        _PauseStageNum.text = string.Format("{0} Miles", _StageNum);

        //  팝업 셋팅
        _ClearOption.GetComponent<ClearPopup>().SetClearPopupInfo(_StageNum);
        _FailOption.GetComponent<FailPopup>().SetFailPopupInfo(_StageNum);

        _PauseOption.GetComponent<PausePopup>().SetPausePopupInfo(_StageNum, false);

        _PlayerAI.maxspeeed = _Carspeed;

        //  오일
        //_playerinfoUI.SetfuelUI(_CurFuel, _MaxFuel);
        if (_playerskillUI != null)
            _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);
    }

    void BlankMapGenerator(int count)
    {
        //  위치 프리팹을 불러옴
        GameObject posPrefab = null;
        string temp_prefabname = "ObjPrefab_SpecialBase";
        posPrefab = MapPoolManager.instance.Instantiate(temp_prefabname);
        Vector3 temp_Tp = new Vector3(0.0f, 0.0f, 0.0f);
        Transform temp_Trans = posPrefab.transform;
        temp_Trans.position = temp_Tp;
        temp_Trans.localPosition = temp_Tp;

        for (int k = 0; k < count; k++)
        {
            //  몇 대를 생성 시킬것인가
            int temp_Carnum = -1;
            int nan = -1;

            while (true)
            {
                nan = Random.Range(0, _BlankCarCntTotal);

                if (nan == 0) continue;
                else break;
            }

            for (int j = 0; j < GameDataManager.instance._Blankdata[_BlanktypeIndex - 1]._probabilityList.Count; j++)
            {
                nan -= GameDataManager.instance._Blankdata[_BlanktypeIndex - 1]._probabilityList[j];
                if (nan <= 1)
                {
                    temp_Carnum = j;
                    break;
                }
            }

            GBOManager temp_gboMGR = posPrefab.GetComponent<GBOManager>();

            //  위에 설정한 갯수만큼 위치와 차 종류를 설정
            List<CreateBlankObjData> temp_createobjdata = new List<CreateBlankObjData>();
            List<int> temp_dupleCheck = new List<int>();
            for (int i = 0; i < temp_Carnum; i++)
            {
                int temp_lineListMGRindex = -1;
                while (true)
                {
                    temp_lineListMGRindex = Random.Range(0, temp_gboMGR.lineListMGR.Count);

                    if (temp_dupleCheck.Contains(temp_lineListMGRindex))
                        continue;
                    else
                    {
                        temp_dupleCheck.Add(temp_lineListMGRindex);
                        break;
                    }
                }

                int temp_lineListindex = Random.Range(0, temp_gboMGR.lineListMGR[temp_lineListMGRindex].lineList.Count);

                int temp_carnum = Random.Range(1, 5);
                CreateBlankObjData temp_createblankobjdata = new CreateBlankObjData();
                Transform temp_trans = temp_gboMGR.lineListMGR[temp_lineListMGRindex].lineList[temp_lineListindex].transform;
                temp_createblankobjdata._cartype = (CarType)temp_carnum;
                temp_createblankobjdata._trans = temp_trans;
                temp_createobjdata.Add(temp_createblankobjdata);
            }

            //  생성한 프리팹 제거
            MapPoolManager.instance.Remove(posPrefab, temp_prefabname);

            _BlankMapInfoList.Add(temp_createobjdata);
        }
    }

    //  멀티 맵 생성기 (주어진 데이터)      MultiMapInfo
    void MultiMapGenerator()
    {
        _MultiBlockInfoList = new List<MultiBlockInfo>();

        //for (int p = 0; p < GameDataManager.instance._InfiniteModeData.Count; p++)
        for (int p = 0; p < 45; p++)
        {
            _StageNum = GameDataManager.instance._InfiniteModeData[p]._stagenum;
            _StageIndex = _StageNum - 1;
            _MapGroupNum = GameDataManager.instance._Stagedata[_StageIndex]._mapindex;
            _ObjectCntIndex = GameDataManager.instance._Stagedata[_StageIndex]._objectCntindex;
            _CartypeIndex = GameDataManager.instance._Stagedata[_StageIndex]._cartypeindex;
            _carpassive = GameDataManager.instance._Stagedata[_StageIndex]._carpassive;
            _itemprob = GameDataManager.instance._Stagedata[_StageIndex]._itemprob;
            _oilprob = GameDataManager.instance._Stagedata[_StageIndex]._oilprob;
            _obstacleindex = GameDataManager.instance._Stagedata[_StageIndex]._obstacleindex;
            _OilAmount = GameDataManager.instance._Stagedata[_StageIndex]._oilamount;
            _PlayTime = GameDataManager.instance._Stagedata[_StageIndex]._playtime;
            _GoalScore = GameDataManager.instance._Stagedata[_StageIndex]._goalscore;
            _Ambulanceprob = GameDataManager.instance._Stagedata[_StageIndex]._ambulanceprob;
            _Carspeed = GameDataManager.instance._Stagedata[_StageIndex]._carspeed;
            _Stagetype = GameDataManager.instance._Stagedata[_StageIndex]._stagetype;

            _BlockWeightTotal = _ObjectCntWeightTotal = _ItemCntWeightTotal = _OilCntWeightTotal = _ObstacleCntWeightTotal = _EnemyCatTypeTotal = 0;

            _BlockNumList.Clear();
            _BlockWeightList.Clear();
            _ObjectCntNumList.Clear();
            _ObjectCntWeightList.Clear();

            for (int i = 0; i < 4; i++) //  블록 가중치 테이블을 받아옴
            {
                _BlockNumList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._blocknum);
                _BlockWeightList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight);
                _BlockWeightTotal += GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight;
            }

            for (int i = 0; i < 20; i++)    //  블록 차량수 가중치 테이블
            {
                _ObjectCntNumList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._objectnum);
                _ObjectCntWeightList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight);
                _ObjectCntWeightTotal += GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight;
            }

            for (int i = 0; i < 5; i++) //  아이템 가중치 테이블
                _ItemCntWeightTotal += GameDataManager.instance._ItempropData[_itemprob]._weightList[i];

            for (int i = 0; i < 5; i++) //  오일 가중치 테이블
                _OilCntWeightTotal += GameDataManager.instance._OilpropData[_oilprob]._weightList[i];

            for (int i = 0; i < 4; i++) //  장애물 가중치 테이블 데이터
                _ObstacleCntWeightTotal += GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[i];

            for (int i = 0; i < GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList.Count; i++)   //  적차 타입 가중치 테이블
                _EnemyCatTypeTotal += GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList[i];

            _PlayerAI.maxspeeed = _Carspeed;

            _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);   //  오일

            InfinityMapInfoData temp_gmid = new InfinityMapInfoData();
            temp_gmid.cartypeIndex = _CartypeIndex;
            temp_gmid.carpassive = _carpassive;
            temp_gmid.cartypeTotal = _EnemyCatTypeTotal;
            temp_gmid.carspeed = _Carspeed;

            //  블록에 나올 오브젝트의 갯수를 구함(적차던 아이템이던)
            int temp_ObjectCnt = -1;
            int nan_objectcnt = Random.Range(0, _ObjectCntWeightTotal);
            for (int i = 0; i < _ObjectCntWeightList.Count; i++)
            {
                nan_objectcnt -= _ObjectCntWeightList[i];

                if (nan_objectcnt <= 1)
                {
                    temp_ObjectCnt = _ObjectCntNumList[i];
                    break;
                }
            }

            int temp_Obsatcle = GameDataManager.instance._ObstacleData[_obstacleindex]._num;    //  장애물의 갯수를 구함

            //  블록을 정함
            int nan = Random.Range(0, _BlockWeightTotal);

            for (int j = 0; j < _BlockWeightList.Count; j++)
            {
                nan -= _BlockWeightList[j];

                if (nan <= 1)
                {
                    int temp_num = -1;  //  j가 블록의 등급임

                    //  마스터는 맵의 정보를 가지고 있어야 함 (마스터만 사용)
                    MultiBlockInfo temp_MBI = new MultiBlockInfo();
                    temp_MBI.MuliObjectInfoList = new List<MultiObjectInfo>();

                    //if (PhotonNetwork.player.IsMasterClient)
                    {
                        ////int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호
                        //int temp_blockGroupNum = 1;  //  레벨 그룹번호
                        //temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴

                        //if (temp_blockGroupNum == 1)
                        //{
                        //    if (temp_num == 3)
                        //        temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                        //}
                        //temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                        Debug.Log("");

                        if (_MultiMapIndex != -1)
                        {
                            if (GameDataManager.instance._MultiModeData.ContainsKey(_MultiMapIndex))
                            {
                                if (GameDataManager.instance._MultiModeData[_MultiMapIndex][p] < 1 || GameDataManager.instance._MultiModeData[_MultiMapIndex][p] > 12)
                                    temp_num = 1;
                                else    //  혹시 p가 범위 안에 없는 숫자이면
                                    temp_num = GameDataManager.instance._MultiModeData[_MultiMapIndex][p];
                            }
                            else
                            {
                                temp_num = 1;
                            }
                        }
                        else
                            temp_num = 1;

                        if (p == 0) //  첫블록은 무조건 넓은 맵으로 나와야 함
                            temp_num = 1;

                        temp_gmid._mapnum = temp_num;
                        temp_MBI.MapNum = temp_num;
                    }
                    //else
                    //{
                    //    temp_num = temp_MultiBlockInfoListForSlave[p].MapNum;   //  마스터가 주는 맵 정보로 대체

                    //    for (int i = 0; i < temp_MultiBlockInfoListForSlave.Count; i++)
                    //    {
                    //        string temp_string = string.Format("&&&&&&&&&&&&&&&&&&&&&& temp_MultiBlockInfoListForSlave_{0} : {1}", i.ToString(), temp_MultiBlockInfoListForSlave[i].MapNum.ToString());
                    //        Debug.Log(temp_string);
                    //    }

                    //    temp_gmid._mapnum = temp_num;
                    //}

                    //if (GameInfoManager.instance._IsMaster)
                    //{
                    //    int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호
                    //    temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count - 1); //  블록의 인덱스를 가져옴
                    //    temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                    //    if (p == 0) //  첫블록은 무조건 넓은 맵으로 나와야 함
                    //        temp_num = 1;

                    //    temp_gmid._mapnum = temp_num;
                    //    temp_MBI.MapNum = temp_num;
                    //}
                    //else
                    //{
                    //    temp_num = temp_MultiBlockInfoListForSlave[p].MapNum;   //  마스터가 주는 맵 정보로 대체
                    //    temp_gmid._mapnum = temp_num;
                    //}

                    sb.Length = 0;
                    string temp_prefabname = "";
                    if (temp_num == 10 || temp_num == 11 || temp_num == 12)
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
                    }
                    else
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", temp_num).ToString();
                    }

                    //  적 프리팹 생성
                    GameObject TPrefab = null;
                    Debug.Log("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&     " + temp_prefabname + "     &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
                    TPrefab = MapPoolManager.instance.Instantiate(temp_prefabname);
                    Vector3 temp_Tp = new Vector3(0.0f, 0.0f, 0.0f);
                    Transform temp_Trans = TPrefab.transform;
                    temp_Trans.position = temp_Tp;
                    temp_Trans.localPosition = temp_Tp;

                    //GBOManager temp_gboMGR = TPrefab.GetComponent<GBOManager>();
                    BlockObjPosManager temp_BOPM = TPrefab.GetComponent<BlockObjPosManager>();
                    List<CreateObjData> temp_createobjdata = new List<CreateObjData>();
                    List<CreateObstacleObjData> temp_obstcreateobjdata = new List<CreateObstacleObjData>();

                    //  차, 아이템, 장애물 트랜스폼 저장
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  적 위치
                    //if (GameInfoManager.instance._IsMaster)
                    //if(PhotonNetwork.player.IsMasterClient)
                    {
                        //  적 위치    //////////
                        for (int i = 0; i < temp_BOPM._BlockObjecComponenttList.Count; i++)
                            temp_BOPM._BlockObjecComponenttList[i]._IsShow = false;

                        List<int> temp_dupleCheck = new List<int>();
                        temp_createobjdata = new List<CreateObjData>();

                        for (int i = 0; i < temp_ObjectCnt; i++)
                        {
                            int temp_lineListMGRindex = -1;
                            while (true)
                            {
                                temp_lineListMGRindex = Random.Range(1, 20);

                                if (temp_dupleCheck.Contains(temp_lineListMGRindex))
                                    continue;
                                else
                                {
                                    temp_dupleCheck.Add(temp_lineListMGRindex);
                                    break;
                                }
                            }

                            List<BlockObject> temp_OrderNum = new List<BlockObject>();

                            for (int k = 0; k < temp_BOPM._BlockObjecComponenttList.Count; k++)
                            {
                                if (temp_BOPM._BlockObjecComponenttList[k]._LineNum == temp_lineListMGRindex)
                                    temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[k]);
                            }

                            int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                            Transform temp_trans = null;
                            bool temp_show = false;
                            int temp_Pindex = -1;
                            for (int l = 0; l < temp_OrderNum.Count; l++)
                            {
                                if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                                {
                                    if (temp_OrderNum[l]._IsShow)
                                        temp_show = true;

                                    temp_trans = temp_OrderNum[l].gameObject.transform;

                                    for (int g = 0; g < temp_BOPM._BlockObjecComponenttList.Count; g++)
                                    {
                                        if (temp_BOPM._BlockObjecComponenttList[g]._LineNum == temp_OrderNum[l]._LineNum && temp_BOPM._BlockObjecComponenttList[g]._OrderNum == temp_OrderNum[l]._OrderNum)
                                        {
                                            temp_Pindex = g;
                                            break;
                                        }
                                    }

                                    break;
                                }
                            }

                            if (temp_show)
                                continue;

                            if (temp_trans == null)
                                Debug.Log("NULL !!!!!!!!!!!!!!!!!!!!!1");

                            //  차 타입, 패시브 설정(멀티용)
                            CarType temp_type = MultiEnemyCarTypeCreater(_EnemyCatTypeTotal, _CartypeIndex);
                            AI_Enemy.PassiveType temp_passivetype = MultiEnemyCarPassiveCreater(temp_type, _carpassive);
                            MultiObjectInfo temp_MOI = new MultiObjectInfo();

                            //   타입 정하기
                            MULTIOBJECTTYPE temp_MOType = MULTIOBJECTTYPE.NONE;
                            if (temp_type == CarType.SLOW && temp_passivetype == AI_Enemy.PassiveType.NONE) { temp_MOType = MULTIOBJECTTYPE.SLOW_NONE; }
                            else if (temp_type == CarType.SLOW && temp_passivetype == AI_Enemy.PassiveType.AVOIDER) { temp_MOType = MULTIOBJECTTYPE.SLOW_AVOIDER; }
                            else if (temp_type == CarType.SLOW && temp_passivetype == AI_Enemy.PassiveType.STALKER) { temp_MOType = MULTIOBJECTTYPE.SLOW_STALKER; }
                            else if (temp_type == CarType.SLIP && temp_passivetype == AI_Enemy.PassiveType.NONE) { temp_MOType = MULTIOBJECTTYPE.SLIP_NONE; }
                            else if (temp_type == CarType.SLIP && temp_passivetype == AI_Enemy.PassiveType.AVOIDER) { temp_MOType = MULTIOBJECTTYPE.SLIP_AVOIDER; }
                            else if (temp_type == CarType.SLIP && temp_passivetype == AI_Enemy.PassiveType.STALKER) { temp_MOType = MULTIOBJECTTYPE.SLIP_STALKER; }
                            else if (temp_type == CarType.DESTROY && temp_passivetype == AI_Enemy.PassiveType.NONE) { temp_MOType = MULTIOBJECTTYPE.DESTROY_NONE; }
                            else if (temp_type == CarType.DESTROY && temp_passivetype == AI_Enemy.PassiveType.AVOIDER) { temp_MOType = MULTIOBJECTTYPE.DESTROY_AVOIDER; }
                            else if (temp_type == CarType.DESTROY && temp_passivetype == AI_Enemy.PassiveType.STALKER) { temp_MOType = MULTIOBJECTTYPE.DESTROY_STALKER; }

                            temp_MOI.ObjType = (int)temp_MOType;
                            temp_MOI.PosIndex = temp_Pindex;

                            temp_MBI.MuliObjectInfoList.Add(temp_MOI);

                            CreateObjData temp_cod = new CreateObjData();
                            temp_cod._trans = temp_trans;
                            temp_cod._Mtype = (int)temp_MOType;

                            temp_createobjdata.Add(temp_cod);
                        }

                        //  장애물 위치    //////////
                        List<int> temp_itemdupleCheck = new List<int>();
                        //List<int> temp_obstdupleCheck = new List<int>();

                        temp_obstcreateobjdata = new List<CreateObstacleObjData>();
                        for (int i = 0; i < temp_Obsatcle; i++)
                        {
                            //  타입 정하기
                            int temp_ObstacleCnt = -1;
                            int nan_obstaclecnt = Random.Range(0, _ObstacleCntWeightTotal);
                            for (int n = 0; n < GameDataManager.instance._ObstacleData[_obstacleindex]._weightList.Count; n++)
                            {
                                nan_obstaclecnt -= GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[n];

                                if (nan_obstaclecnt <= 1)
                                {
                                    temp_ObstacleCnt = n;
                                    break;
                                }
                            }

                            if ((ObstacleType)temp_ObstacleCnt == ObstacleType.NOOBS)
                                continue;

                            int temp_lineListMGRindex = -1;
                            while (true)
                            {
                                temp_lineListMGRindex = Random.Range(1, 20);

                                if (temp_itemdupleCheck.Contains(temp_lineListMGRindex))
                                    continue;
                                else
                                {
                                    temp_itemdupleCheck.Add(temp_lineListMGRindex);
                                    break;
                                }
                            }

                            List<BlockObject> temp_OrderNum = new List<BlockObject>();

                            for (int k = 0; k < temp_BOPM._BlockObjecComponenttList.Count; k++)
                            {
                                if (temp_BOPM._BlockObjecComponenttList[k]._LineNum == temp_lineListMGRindex)
                                    temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[k]);
                            }

                            int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                            if ((ObstacleType)temp_ObstacleCnt == ObstacleType.SPEEDBUMP)
                            {
                                while (true)
                                {
                                    temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                                    if (!temp_BOPM._BlockObjecComponenttList[temp_lineListindex]._IsSide)
                                        break;
                                }
                            }

                            Transform temp_trans = null;
                            int temp_Pindex = -1;
                            for (int l = 0; l < temp_OrderNum.Count; l++)
                            {
                                if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                                {
                                    temp_trans = temp_OrderNum[l].gameObject.transform;

                                    for (int g = 0; g < temp_BOPM._BlockObjecComponenttList.Count; g++)
                                    {
                                        if (temp_BOPM._BlockObjecComponenttList[g]._LineNum == temp_OrderNum[l]._LineNum && temp_BOPM._BlockObjecComponenttList[g]._OrderNum == temp_OrderNum[l]._OrderNum)
                                        {
                                            temp_Pindex = g;
                                            break;
                                        }
                                    }
                                    break;
                                }
                            }

                            if (temp_ObstacleCnt == -1)
                                continue;

                            CreateObstacleObjData temp_cod = new CreateObstacleObjData();
                            temp_cod._type = (ObstacleType)temp_ObstacleCnt;
                            temp_cod._trans = temp_trans;
                            temp_cod._Mtype = temp_ObstacleCnt;

                            temp_obstcreateobjdata.Add(temp_cod);

                            //  장애물 타입 설정(멀티용)
                            MultiObjectInfo temp_MOI = new MultiObjectInfo();

                            temp_MOI.ObjType = temp_ObstacleCnt;
                            temp_MOI.PosIndex = temp_Pindex;

                            temp_MBI.MuliObjectInfoList.Add(temp_MOI);
                        }
                    }
                    //else
                    //{
                    //    //Debug.Log("MultiMapGenerator Cnt NUmber : 1");
                    //    CreateObstacleObjData temp_codForVS = new CreateObstacleObjData();
                    //    CreateObjData temp_cod = new CreateObjData();

                    //    for (int i = 0; i < temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList.Count; i++)
                    //    {
                    //        bool temp_obs = true;
                    //        //Debug.Log("MultiMapGenerator Cnt NUmber : 2_" + i.ToString());
                    //        switch (temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].ObjType)
                    //        {
                    //            //  장애물 위치    //////////
                    //            case (int)ObstacleType.SPEEDBUMP:
                    //                {
                    //                    temp_codForVS._type = ObstacleType.SPEEDBUMP;
                    //                    temp_codForVS._trans = temp_BOPM._BlockObjecComponenttList[temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].PosIndex].gameObject.transform;
                    //                }
                    //                break;

                    //            case (int)ObstacleType.OIL:
                    //                {
                    //                    temp_codForVS._type = ObstacleType.OIL;
                    //                    temp_codForVS._trans = temp_BOPM._BlockObjecComponenttList[temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].PosIndex].gameObject.transform;
                    //                }
                    //                break;

                    //            case (int)ObstacleType.OBSTACLE:
                    //                {
                    //                    temp_codForVS._type = ObstacleType.OBSTACLE;
                    //                    temp_codForVS._trans = temp_BOPM._BlockObjecComponenttList[temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].PosIndex].gameObject.transform;
                    //                }
                    //                break;

                    //            //  적 위치    //////////
                    //            case (int)MULTIOBJECTTYPE.DESTROY_AVOIDER:
                    //            case (int)MULTIOBJECTTYPE.DESTROY_NONE:
                    //            case (int)MULTIOBJECTTYPE.DESTROY_STALKER:
                    //            case (int)MULTIOBJECTTYPE.SLIP_AVOIDER:
                    //            case (int)MULTIOBJECTTYPE.SLIP_NONE:
                    //            case (int)MULTIOBJECTTYPE.SLIP_STALKER:
                    //            case (int)MULTIOBJECTTYPE.SLOW_AVOIDER:
                    //            case (int)MULTIOBJECTTYPE.SLOW_NONE:
                    //            case (int)MULTIOBJECTTYPE.SLOW_STALKER:
                    //                {
                    //                    temp_obs = false;
                    //                    temp_cod._trans = temp_BOPM._BlockObjecComponenttList[temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].PosIndex].gameObject.transform;
                    //                }
                    //                break;
                    //        }

                    //        if (temp_obs)
                    //        {
                    //            temp_codForVS._Mtype = temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].ObjType;
                    //            temp_obstcreateobjdata.Add(temp_codForVS);
                    //        }
                    //        else
                    //        {
                    //            temp_cod._Mtype = temp_MultiBlockInfoListForSlave[p].MuliObjectInfoList[i].ObjType;
                    //            temp_createobjdata.Add(temp_cod);
                    //        }

                    //        // Debug.Log("MultiMapGenerator Cnt NUmber : 3_" + i.ToString());
                    //    }
                    //}

                    //Debug.Log("MultiMapGenerator Cnt NUmber : 4");
                    temp_gmid._createobjdatalist = temp_createobjdata;
                    temp_gmid._createobstacleobjdatalist = temp_obstcreateobjdata;

                    // Debug.Log("MultiMapGenerator Cnt NUmber : 5");
                    //  생성한 프리팹 제거
                    MapPoolManager.instance.Remove(TPrefab, temp_prefabname);

                    //  멀티 정보
                    _MultiBlockInfoList.Add(temp_MBI);
                    break;
                }
            }

            _InfinityMapInfoList.Add(temp_gmid);
        }

        //if (PhotonNetwork.player.IsMasterClient)
        //{
        //    PhotonProtocol.instance.SendMapBlockInfoForMaster(GetMultiBlockInfoList());
        //}
        //else
        //{
        //    _IsSlaveReady = true;
        //}
    }

    //  멀티블럭 쪼개기
    public byte[] GetMultiBlockInfoList()
    {
        List<byte> temp_IntList = new List<byte>();
        for (int i = 0; i < _MultiBlockInfoList.Count; i++)
        {
            temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList.Count);  //  오브젝트 개수(적차, 장애물)
            temp_IntList.Add((byte)_MultiBlockInfoList[i].MapNum);    //  맵번호
            for (int j = 0; j < _MultiBlockInfoList[i].MuliObjectInfoList.Count; j++)
            {
                temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList[j].ObjType);
                temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList[j].PosIndex);
            }
        }

        for (int i = 0; i < _MultiBlockInfoList.Count; i++)
        {
            string temp_string = string.Format("&&&&&&&&&&&&&&&&&&&&&& temp_MultiBlockInfoListForSlave_{0} : {1}", i.ToString(), _MultiBlockInfoList[i].MapNum.ToString());
            Debug.Log(temp_string);
        }

        //Debug.Log("temp_IntList 사이즈 전 : " + temp_IntList.Count.ToString());

        //int temp_adding = 0;
        //if (temp_IntList.Count < MultiplayerController.instance._MultiMapBlockDataMessageLength)
        //    temp_adding = MultiplayerController.instance._MultiMapBlockDataMessageLength - temp_IntList.Count;

        //for (int i = 0; i < temp_adding; i++)
        //    temp_IntList.Add(244);

        //Debug.Log("temp_IntList 사이즈 후 : " + temp_IntList.Count.ToString());

        byte[] temp_info = new byte[temp_IntList.Count];
        for (int i = 0; i < temp_IntList.Count; i++)
            temp_info[i] = temp_IntList[i];

        return temp_info;
    }
    //public byte[] GetMultiBlockInfoList()
    //{
    //    List<byte> temp_IntList = new List<byte>();
    //    for (int i = 0; i < _MultiBlockInfoList.Count; i++)
    //    {
    //        temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList.Count);  //  오브젝트 개수(적차, 장애물)
    //        temp_IntList.Add((byte)_MultiBlockInfoList[i].MapNum);    //  맵번호
    //        for (int j = 0; j < _MultiBlockInfoList[i].MuliObjectInfoList.Count; j++)
    //        {
    //            temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList[j].ObjType);
    //            temp_IntList.Add((byte)_MultiBlockInfoList[i].MuliObjectInfoList[j].PosIndex);
    //        }
    //    }

    //    Debug.Log("temp_IntList 사이즈 전 : " + temp_IntList.Count.ToString());

    //    int temp_adding = 0;
    //    if (temp_IntList.Count < MultiplayerController.instance._MultiMapBlockDataMessageLength)
    //        temp_adding = MultiplayerController.instance._MultiMapBlockDataMessageLength - temp_IntList.Count;

    //    for (int i = 0; i < temp_adding; i++)
    //        temp_IntList.Add(244);

    //    Debug.Log("temp_IntList 사이즈 후 : " + temp_IntList.Count.ToString());

    //    byte[] temp_info = new byte[temp_IntList.Count];
    //    for (int i = 0; i < temp_IntList.Count; i++)
    //        temp_info[i] = temp_IntList[i];

    //    return temp_info;
    //}

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    ///////////////////////////////////////////////////////////////////////////////////       테스트 사이즈 채우기 함수들      ///////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    //  사이즈 채우기 1168로...1166으로...
    public void TestSizeConfirm(byte[] data)
    {
        List<byte> _updateMessage = new List<byte>();
        _updateMessage.AddRange(data);

        byte[] messageToSend = _updateMessage.ToArray();
        Debug.Log("메시지 사이즈 : " + messageToSend.Length.ToString());
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    //  사이즈 확인
    List<byte> _updateMessage = new List<byte>(10);

    public byte GetMultiBlockInfoDataLength(int[] list)
    {
        byte temp_length = 0;
        _updateMessage.Clear();

        for (int i = 0; i < list.Length; i++)
            _updateMessage.AddRange(System.BitConverter.GetBytes((float)list[i]));

        byte[] messageToSend = _updateMessage.ToArray();
        temp_length = (byte)messageToSend.Length;

        return temp_length;
    }

    enum PASERTYPE
    {
        NONE,
        BLOCK,
        OBJECT,
    }

    enum OBJTYPE
    {
        NONE,
        OBJECTTYPE,
        POSINDEX,
    }

    List<MultiBlockInfo> temp_MultiBlockInfoListForSlave = new List<MultiBlockInfo>();
    public void SetMultiBlockInfoList(byte[] intarr)
    {
        temp_MultiBlockInfoListForSlave = new List<MultiBlockInfo>();

        PASERTYPE temp_type = PASERTYPE.NONE;
        OBJTYPE temp_objtype = OBJTYPE.OBJECTTYPE;
        MultiBlockInfo temp_MBI = new MultiBlockInfo();
        MultiObjectInfo temp_MOI = new MultiObjectInfo();
        int temp_objCnt = 0;
        int temp_cnt = 0;

        for (int i = 0; i < intarr.Length; i++)
        {
            if (intarr[i] == 244)
                break;

            switch (temp_type)
            {
                case PASERTYPE.NONE:
                    {
                        temp_type = PASERTYPE.BLOCK;
                        temp_objCnt = intarr[i];
                        temp_MBI = new MultiBlockInfo();
                        temp_MBI.MuliObjectInfoList = new List<MultiObjectInfo>();
                        temp_MOI = new MultiObjectInfo();
                    }
                    break;

                case PASERTYPE.BLOCK:
                    {
                        temp_MBI.MapNum = intarr[i];
                        temp_type = PASERTYPE.OBJECT;
                    }
                    break;

                case PASERTYPE.OBJECT:
                    {
                        if (temp_objCnt == 0 || temp_cnt == temp_objCnt)
                        {
                            temp_type = PASERTYPE.NONE;
                            temp_objtype = OBJTYPE.OBJECTTYPE;
                            temp_MultiBlockInfoListForSlave.Add(temp_MBI);
                            temp_cnt = 0;
                        }
                        else
                        {
                            switch (temp_objtype)
                            {
                                case OBJTYPE.OBJECTTYPE: { temp_MOI.ObjType = intarr[i]; temp_objtype = OBJTYPE.POSINDEX; } break;
                                case OBJTYPE.POSINDEX:
                                    {
                                        //switch (intarr[i])
                                        //{
                                        //    case (int)MULTIOBJECTTYPE.DESTROY_AVOIDER:
                                        //    case (int)MULTIOBJECTTYPE.DESTROY_NONE:
                                        //    case (int)MULTIOBJECTTYPE.DESTROY_STALKER:
                                        //    case (int)MULTIOBJECTTYPE.SLIP_AVOIDER:
                                        //    case (int)MULTIOBJECTTYPE.SLIP_NONE:
                                        //    case (int)MULTIOBJECTTYPE.SLIP_STALKER:
                                        //    case (int)MULTIOBJECTTYPE.SLOW_AVOIDER:
                                        //    case (int)MULTIOBJECTTYPE.SLOW_NONE:
                                        //    case (int)MULTIOBJECTTYPE.SLOW_STALKER:
                                        //        {

                                        //        }
                                        //        break;

                                        //    case (int)ObstacleType.SPEEDBUMP:
                                        //    case (int)ObstacleType.OIL:
                                        //    case (int)ObstacleType.OBSTACLE:
                                        //        {

                                        //        }
                                        //        break;
                                        //}

                                        temp_MOI.PosIndex = intarr[i];
                                        temp_MBI.MuliObjectInfoList.Add(temp_MOI);
                                        temp_cnt++;

                                        if (temp_cnt == temp_objCnt)
                                        {
                                            temp_type = PASERTYPE.NONE;
                                            temp_objtype = OBJTYPE.OBJECTTYPE;
                                            temp_MultiBlockInfoListForSlave.Add(temp_MBI);
                                            temp_cnt = 0;
                                        }
                                        else
                                            temp_objtype = OBJTYPE.OBJECTTYPE;
                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
        }

        for (int i = 0; i < temp_MultiBlockInfoListForSlave.Count; i++)
        {
            string temp_string = string.Format("&&&&&&&&&&&&&&&&&&&&&& temp_MultiBlockInfoListForSlave_{0} : {1}", i.ToString(), temp_MultiBlockInfoListForSlave[i].MapNum.ToString());
            Debug.Log(temp_string);
        }
    }

    public CarType MultiEnemyCarTypeCreater(int totalvalue, int cartypeindex)
    {
        CarType temp_type = SelectRandomEnemyCarInfinity(totalvalue, cartypeindex);

        return temp_type;
    }

    public AI_Enemy.PassiveType MultiEnemyCarPassiveCreater(CarType type, int passiveindex)
    {
        AI_Enemy.PassiveType temp_passivetype = GetMultiCarPassive(type, passiveindex);

        return temp_passivetype;
    }

    //  무한 모드 맵 생성기
    void InfiniteMapGenerator()
    {
        int temp_preMapNumber = -1;

        for (int p = 0; p < GameDataManager.instance._InfiniteModeData.Count; p++)
        {
            _StageNum = GameDataManager.instance._InfiniteModeData[p]._stagenum;
            _StageIndex = _StageNum - 1;
            _MapGroupNum = GameDataManager.instance._Stagedata[_StageIndex]._mapindex;
            _ObjectCntIndex = GameDataManager.instance._Stagedata[_StageIndex]._objectCntindex;
            _CartypeIndex = GameDataManager.instance._Stagedata[_StageIndex]._cartypeindex;
            _carpassive = GameDataManager.instance._Stagedata[_StageIndex]._carpassive;
            _itemprob = GameDataManager.instance._Stagedata[_StageIndex]._itemprob;
            _oilprob = GameDataManager.instance._Stagedata[_StageIndex]._oilprob;
            _obstacleindex = GameDataManager.instance._Stagedata[_StageIndex]._obstacleindex;
            _OilAmount = GameDataManager.instance._Stagedata[_StageIndex]._oilamount;
            _PlayTime = GameDataManager.instance._Stagedata[_StageIndex]._playtime;
            _GoalScore = GameDataManager.instance._Stagedata[_StageIndex]._goalscore;
            _Ambulanceprob = GameDataManager.instance._Stagedata[_StageIndex]._ambulanceprob;
            _Carspeed = GameDataManager.instance._Stagedata[_StageIndex]._carspeed;
            _Stagetype = GameDataManager.instance._Stagedata[_StageIndex]._stagetype;

            _BlockWeightTotal = _ObjectCntWeightTotal = _ItemCntWeightTotal = _OilCntWeightTotal = _ObstacleCntWeightTotal = _EnemyCatTypeTotal = 0;

            _BlockNumList.Clear();
            _BlockWeightList.Clear();
            _ObjectCntNumList.Clear();
            _ObjectCntWeightList.Clear();

            for (int i = 0; i < 4; i++) //  블록 가중치 테이블을 받아옴
            {
                _BlockNumList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._blocknum);
                _BlockWeightList.Add(GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight);
                _BlockWeightTotal += GameDataManager.instance._BlockData[_MapGroupNum]._weightList[i]._weight;
            }

            for (int i = 0; i < 20; i++)    //  블록 차량수 가중치 테이블
            {
                _ObjectCntNumList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._objectnum);
                _ObjectCntWeightList.Add(GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight);
                _ObjectCntWeightTotal += GameDataManager.instance._ObjectCntData[_ObjectCntIndex]._weightList[i]._weight;
            }

            for (int i = 0; i < 5; i++) //  아이템 가중치 테이블
                _ItemCntWeightTotal += GameDataManager.instance._ItempropData[_itemprob]._weightList[i];

            for (int i = 0; i < 5; i++) //  오일 가중치 테이블
                _OilCntWeightTotal += GameDataManager.instance._OilpropData[_oilprob]._weightList[i];

            for (int i = 0; i < 4; i++) //  장애물 가중치 테이블 데이터
                _ObstacleCntWeightTotal += GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[i];

            for (int i = 0; i < GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList.Count; i++)   //  적차 타입 가중치 테이블
                _EnemyCatTypeTotal += GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList[i];

            _PlayerAI.maxspeeed = _Carspeed;

            //  오일
            _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);

            InfinityMapInfoData temp_gmid = new InfinityMapInfoData();
            temp_gmid.cartypeIndex = _CartypeIndex;
            temp_gmid.carpassive = _carpassive;
            temp_gmid.cartypeTotal = _EnemyCatTypeTotal;
            temp_gmid.carspeed = _Carspeed;

            //  블록에 나올 오브젝트의 갯수를 구함(적차던 아이템이던)
            int temp_ObjectCnt = -1;

            //int nan_objectcnt = Random.Range(0, _ObjectCntWeightTotal);
            //int nan_objectcnt = GameDataManager.instance._Random.Next(0, _ObjectCntWeightTotal);
            int nan_objectcnt = GameDataManager.instance.Random(0, _ObjectCntWeightTotal);
            for (int i = 0; i < _ObjectCntWeightList.Count; i++)
            {
                nan_objectcnt -= _ObjectCntWeightList[i];

                if (nan_objectcnt <= 1)
                {
                    temp_ObjectCnt = _ObjectCntNumList[i];
                    break;
                }
            }

            int temp_Obsatcle = GameDataManager.instance._ObstacleData[_obstacleindex]._num;    //  장애물의 갯수를 구함
            //int nan = Random.Range(0, _BlockWeightTotal);   //  블록을 정함
            //int nan = GameDataManager.instance._Random.Next(0, _BlockWeightTotal);
            int nan = GameDataManager.instance.Random(0, _BlockWeightTotal);

            for (int j = 0; j < _BlockWeightList.Count; j++)
            {
                //nan -= _BlockWeightList[j];

                //if (nan <= 1)
                //{
                //    //  j가 블록의 등급임
                //    int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호

                //    int temp_num = GameDataManager.instance.Random(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count);
                //    //int temp_num = GameDataManager.instance._Random.Next(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count);
                //    //int temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴

                //    if (temp_blockGroupNum == 1)
                //    {
                //        if (temp_num == 3)
                //            temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                //    }
                //    temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                //    //  첫블록은 무조건 넓은 맵으로 나와야 함
                //    if (p == 0)
                //        temp_num = 1;

                nan -= _BlockWeightList[j];

                if (nan <= 1)
                {
                    int temp_num = -1;

                    if (p == 0) //  첫블록은 무조건 넓은 맵
                    {
                        temp_num = 1;
                    }
                    else    // 두번째 블록부터는 랜덤
                    {
                        while (true)
                        {
                            //  j가 블록의 등급임
                            int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호

                            temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴

                            if (temp_blockGroupNum == 1)
                            {
                                if (temp_num == 3)
                                    temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                            }

                            temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                            //  만약 이전 맵이랑 같은 맵이면 다시 맵번호를 뽑음 다르면 패스~
                            if (temp_num != temp_preMapNumber)
                            {
                                //  맵을 선택했으면 저장함(이전 맵이랑 겹치지 않도록 함)
                                temp_preMapNumber = temp_num;
                                break;
                            }
                        }
                    }

                    temp_gmid._mapnum = temp_num;

                    sb.Length = 0;
                    string temp_prefabname = "";
                    if (temp_num == 10 || temp_num == 11 || temp_num == 12)
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
                    }
                    else
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", temp_num).ToString();
                    }

                    //  적 프리팹 생성
                    GameObject TPrefab = null;
                    TPrefab = MapPoolManager.instance.Instantiate(temp_prefabname);
                    Vector3 temp_Tp = new Vector3(0.0f, 0.0f, 0.0f);
                    Transform temp_Trans = TPrefab.transform;
                    temp_Trans.position = temp_Tp;
                    temp_Trans.localPosition = temp_Tp;

                    BlockObjPosManager temp_BOPM = TPrefab.GetComponent<BlockObjPosManager>();

                    //  차, 아이템, 장애물 트랜스폼 저장
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  적 위치

                    for (int i = 0; i < temp_BOPM._BlockObjecComponenttList.Count; i++)
                        temp_BOPM._BlockObjecComponenttList[i]._IsShow = false;

                    List<int> temp_dupleCheck = new List<int>();
                    List<CreateObjData> temp_createobjdata = new List<CreateObjData>();

                    for (int i = 0; i < temp_ObjectCnt; i++)
                    {
                        int temp_lineListMGRindex = -1;
                        while (true)
                        {
                            //temp_lineListMGRindex = GameDataManager.instance._Random.Next(1, 20);
                            temp_lineListMGRindex = GameDataManager.instance.Random(1, 20);
                            //temp_lineListMGRindex = Random.Range(1, 20);

                            if (temp_dupleCheck.Contains(temp_lineListMGRindex))
                                continue;
                            else
                            {
                                temp_dupleCheck.Add(temp_lineListMGRindex);
                                break;
                            }
                        }

                        List<BlockObject> temp_OrderNum = new List<BlockObject>();

                        for (int k = 0; k < temp_BOPM._BlockObjecComponenttList.Count; k++)
                        {
                            if (temp_BOPM._BlockObjecComponenttList[k]._LineNum == temp_lineListMGRindex)
                                temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[k]);
                        }

                        //int temp_lineListindex = GameDataManager.instance._Random.Next(1, temp_OrderNum.Count);
                        int temp_lineListindex = GameDataManager.instance.Random(1, temp_OrderNum.Count);
                        //int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                        Transform temp_trans = null;
                        bool temp_show = false;
                        for (int l = 0; l < temp_OrderNum.Count; l++)
                        {
                            if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                            {
                                if (temp_OrderNum[l]._IsShow)
                                    temp_show = true;

                                temp_trans = temp_OrderNum[l].gameObject.transform;
                                break;
                            }
                        }

                        if (temp_show)
                            continue;

                        if (temp_trans == null)
                            Debug.Log("NULL !!!!!!!!!!!!!!!!!!!!!1");

                        CreateObjData temp_cod = new CreateObjData();
                        temp_cod._trans = temp_trans;
                        temp_createobjdata.Add(temp_cod);
                    }

                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  장애물 위치
                    List<int> temp_itemdupleCheck = new List<int>();
                    //List<int> temp_obstdupleCheck = new List<int>();

                    List<CreateObstacleObjData> temp_obstcreateobjdata = new List<CreateObstacleObjData>();
                    for (int i = 0; i < temp_Obsatcle; i++)
                    {
                        //  타입 정하기
                        int temp_ObstacleCnt = -1;
                        //int nan_obstaclecnt = GameDataManager.instance._Random.Next(0, _ObstacleCntWeightTotal);
                        int nan_obstaclecnt = GameDataManager.instance.Random(0, _ObstacleCntWeightTotal);
                        //int nan_obstaclecnt = Random.Range(0, _ObstacleCntWeightTotal);
                        for (int n = 0; n < GameDataManager.instance._ObstacleData[_obstacleindex]._weightList.Count; n++)
                        {
                            nan_obstaclecnt -= GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[n];

                            if (nan_obstaclecnt <= 1)
                            {
                                temp_ObstacleCnt = n;
                                break;
                            }
                        }

                        if ((ObstacleType)temp_ObstacleCnt == ObstacleType.NOOBS)
                            continue;

                        int temp_lineListMGRindex = -1;
                        while (true)
                        {
                            //temp_lineListMGRindex = GameDataManager.instance._Random.Next(1, 20);
                            temp_lineListMGRindex = GameDataManager.instance.Random(1, 20);
                            //temp_lineListMGRindex = Random.Range(1, 20);

                            if (temp_itemdupleCheck.Contains(temp_lineListMGRindex))
                                continue;
                            else
                            {
                                temp_itemdupleCheck.Add(temp_lineListMGRindex);
                                break;
                            }
                        }

                        List<BlockObject> temp_OrderNum = new List<BlockObject>();

                        for (int k = 0; k < temp_BOPM._BlockObjecComponenttList.Count; k++)
                        {
                            if (temp_BOPM._BlockObjecComponenttList[k]._LineNum == temp_lineListMGRindex)
                                temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[k]);
                        }

                        //int temp_lineListindex = GameDataManager.instance._Random.Next(1, temp_OrderNum.Count);
                        int temp_lineListindex = GameDataManager.instance.Random(1, temp_OrderNum.Count);
                        //int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                        if ((ObstacleType)temp_ObstacleCnt == ObstacleType.SPEEDBUMP)
                        {
                            while (true)
                            {
                                //temp_lineListindex = GameDataManager.instance._Random.Next(1, temp_OrderNum.Count);
                                temp_lineListindex = GameDataManager.instance.Random(1, temp_OrderNum.Count);
                                //temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                                if (!temp_BOPM._BlockObjecComponenttList[temp_lineListindex]._IsSide)
                                    break;
                            }
                        }

                        Transform temp_trans = null;

                        for (int l = 0; l < temp_OrderNum.Count; l++)
                        {
                            if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                            {
                                temp_trans = temp_OrderNum[l].gameObject.transform;
                                break;
                            }
                        }

                        CreateObstacleObjData temp_cod = new CreateObstacleObjData();
                        temp_cod._type = (ObstacleType)temp_ObstacleCnt;
                        temp_cod._trans = temp_trans;
                        temp_obstcreateobjdata.Add(temp_cod);
                    }

                    temp_gmid._createobjdatalist = temp_createobjdata;
                    temp_gmid._createobstacleobjdatalist = temp_obstcreateobjdata;

                    //  생성한 프리팹 제거
                    MapPoolManager.instance.Remove(TPrefab, temp_prefabname);
                    break;
                }
            }

            _InfinityMapInfoList.Add(temp_gmid);
        }
    }

    bool _IsSlaveReady = false;

    //  맵 번호 정보 int형 저장
    public int[] GetMapNumInfo()
    {
        int[] temp_info = new int[_InfinityMapInfoList.Count];
        Debug.Log("_InfinityMapInfoList Count : " + _InfinityMapInfoList.Count.ToString());
        for (int i = 0; i < _InfinityMapInfoList.Count; i++)
            temp_info[i] = _InfinityMapInfoList[i]._mapnum;

        return temp_info;
    }

    //  스테이지 모드 맵 생성기
    void GeneralMapGenerator(int count)
    {
        int temp_preMapNumber = -1;     //  바로 전에 생성한 맵의 인덱스 번호

        for (int k = 0; k < count; k++)
        {
            GeneralMapInfoData temp_gmid = new GeneralMapInfoData();

            //  블록에 나올 오브젝트의 갯수를 구함(적차던 아이템이던)
            int temp_ObjectCnt = -1;
            int nan_objectcnt = Random.Range(0, _ObjectCntWeightTotal);
            for (int i = 0; i < _ObjectCntWeightList.Count; i++)
            {
                nan_objectcnt -= _ObjectCntWeightList[i];

                if (nan_objectcnt <= 1)
                {
                    temp_ObjectCnt = _ObjectCntNumList[i];
                    break;
                }
            }

            //  아이템의 갯수를 구함
            int temp_ItemCnt = -1;
            int nan_itemcnt = Random.Range(0, _ItemCntWeightTotal);
            for (int i = 0; i < GameDataManager.instance._ItempropData[_itemprob]._weightList.Count; i++)
            {
                nan_itemcnt -= GameDataManager.instance._ItempropData[_itemprob]._weightList[i];

                if (nan_itemcnt <= 1)
                {
                    temp_ItemCnt = i + 1;
                    break;
                }
            }

            //  오일의 갯수를 구함
            int temp_OilCnt = -1;
            int nan_oilcnt = Random.Range(0, _OilCntWeightTotal);

            if (_IsNoOil)
                temp_OilCnt = 0;
            else
            {
                for (int i = 0; i < GameDataManager.instance._OilpropData[_oilprob]._weightList.Count; i++)
                {
                    nan_oilcnt -= GameDataManager.instance._OilpropData[_oilprob]._weightList[i];

                    if (nan_oilcnt <= 1)
                    {
                        temp_OilCnt = i;
                        break;
                    }
                }
            }

            temp_ObjectCnt = temp_ItemCnt + temp_OilCnt + temp_ObjectCnt; //  자동차 + 아이템 + 오일갯수를 구함
            temp_ItemCnt += temp_OilCnt;    //  아이템 갯수에 오일을 더함

            int temp_Obsatcle = GameDataManager.instance._ObstacleData[_obstacleindex]._num;    //  장애물의 갯수를 구함

            temp_gmid._itemcnt = temp_ItemCnt;
            temp_gmid._oilcnt = temp_OilCnt;

            //  블록을 정함
            int nan = Random.Range(0, _BlockWeightTotal);

            for (int j = 0; j < _BlockWeightList.Count; j++)
            {
                nan -= _BlockWeightList[j];

                if (nan <= 1)
                {
                    int temp_num = -1;

                    if (k == 0) //  첫블록은 무조건 넓은 맵
                    {
                        temp_num = 1;
                    }
                    else    // 두번째 블록부터는 랜덤
                    {
                        while (true)
                        {
                            //  j가 블록의 등급임
                            int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호

                            temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴

                            if (temp_blockGroupNum == 1)
                            {
                                if (temp_num == 3)
                                    temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                            }

                            temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                            //  만약 이전 맵이랑 같은 맵이면 다시 맵번호를 뽑음 다르면 패스~
                            if (temp_num != temp_preMapNumber)
                            {
                                //  맵을 선택했으면 저장함(이전 맵이랑 겹치지 않도록 함)
                                temp_preMapNumber = temp_num;
                                break;
                            }
                        }
                    }

                    //  
                    temp_gmid._mapnum = temp_num;

                    sb.Length = 0;
                    string temp_prefabname = "";
                    if (temp_num == 10 || temp_num == 11 || temp_num == 12)
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
                    }
                    else
                    {
                        temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", temp_num).ToString();
                    }


                    //  적 프리팹 생성
                    GameObject TPrefab = null;
                    TPrefab = MapPoolManager.instance.Instantiate(temp_prefabname);
                    Vector3 temp_Tp = new Vector3(0.0f, 0.0f, 0.0f);
                    Transform temp_Trans = TPrefab.transform;
                    temp_Trans.position = temp_Tp;
                    temp_Trans.localPosition = temp_Tp;

                    //GBOManager temp_gboMGR = TPrefab.GetComponent<GBOManager>();
                    BlockObjPosManager temp_BOPM = TPrefab.GetComponent<BlockObjPosManager>();

                    //  차, 아이템, 장애물 트랜스폼 저장
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  적 위치

                    for (int i = 0; i < temp_BOPM._BlockObjecComponenttList.Count; i++)
                        temp_BOPM._BlockObjecComponenttList[i]._IsShow = false;

                    List<int> temp_dupleCheck = new List<int>();
                    List<CreateObjData> temp_createobjdata = new List<CreateObjData>();

                    for (int i = 0; i < temp_ObjectCnt; i++)
                    {
                        int temp_lineListMGRindex = -1;
                        while (true)
                        {
                            temp_lineListMGRindex = Random.Range(1, 20);

                            if (temp_dupleCheck.Contains(temp_lineListMGRindex))
                                continue;
                            else
                            {
                                temp_dupleCheck.Add(temp_lineListMGRindex);
                                break;
                            }
                        }

                        List<BlockObject> temp_OrderNum = new List<BlockObject>();

                        for (int m = 0; m < temp_BOPM._BlockObjecComponenttList.Count; m++)
                        {
                            if (temp_BOPM._BlockObjecComponenttList[m]._LineNum == temp_lineListMGRindex)
                                temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[m]);
                        }

                        int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                        Transform temp_trans = null;
                        bool temp_show = false;
                        for (int l = 0; l < temp_OrderNum.Count; l++)
                        {
                            if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                            {
                                if (temp_OrderNum[l]._IsShow)
                                    temp_show = true;

                                temp_trans = temp_OrderNum[l].gameObject.transform;
                                break;
                            }
                        }

                        if (temp_show)
                            continue;

                        if (temp_trans == null)
                            Debug.Log("NULL !!!!!!!!!!!!!!!!!!!!!1");

                        CreateObjData temp_cod = new CreateObjData();
                        temp_cod._trans = temp_trans;
                        temp_createobjdata.Add(temp_cod);
                    }

                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  아이템 위치
                    List<int> temp_itemdupleCheck = new List<int>();

                    List<CreateItemObjData> temp_itemcreateobjdata = new List<CreateItemObjData>();
                    for (int i = 0; i < temp_ItemCnt; i++)
                    {
                        int temp_lineListMGRindex = -1;
                        while (true)
                        {
                            temp_lineListMGRindex = Random.Range(1, 20);

                            if (temp_itemdupleCheck.Contains(temp_lineListMGRindex))
                                continue;
                            else
                            {
                                temp_itemdupleCheck.Add(temp_lineListMGRindex);
                                break;
                            }
                        }

                        List<BlockObject> temp_OrderNum = new List<BlockObject>();
                        for (int m = 0; m < temp_BOPM._BlockObjecComponenttList.Count; m++)
                        {
                            if (temp_BOPM._BlockObjecComponenttList[m]._LineNum == temp_lineListMGRindex)
                                temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[m]);
                        }

                        int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                        Transform temp_trans = null;
                        bool temp_show = false;
                        for (int l = 0; l < temp_OrderNum.Count; l++)
                        {
                            if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                            {
                                if (temp_OrderNum[l]._IsShow)
                                    temp_show = true;

                                temp_trans = temp_OrderNum[l].gameObject.transform;
                                break;
                            }
                        }

                        if (temp_show)
                            continue;

                        if (temp_trans == null)
                            Debug.Log("NULL !!!!!!!!!!!!!!!!!!!!!2");

                        CreateItemObjData temp_cod = new CreateItemObjData();
                        temp_cod._trans = temp_trans;
                        temp_itemcreateobjdata.Add(temp_cod);
                    }

                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //  장애물 위치

                    //List<int> temp_obstdupleCheck = new List<int>();

                    List<CreateObstacleObjData> temp_obstcreateobjdata = new List<CreateObstacleObjData>();
                    for (int i = 0; i < temp_Obsatcle; i++)
                    {
                        //  타입 정하기
                        int temp_ObstacleCnt = -1;
                        int nan_obstaclecnt = Random.Range(0, _ObstacleCntWeightTotal);
                        for (int n = 0; n < GameDataManager.instance._ObstacleData[_obstacleindex]._weightList.Count; n++)
                        {
                            nan_obstaclecnt -= GameDataManager.instance._ObstacleData[_obstacleindex]._weightList[n];

                            if (nan_obstaclecnt <= 1)
                            {
                                temp_ObstacleCnt = n;
                                break;
                            }
                        }

                        if ((ObstacleType)temp_ObstacleCnt == ObstacleType.NOOBS)
                            continue;

                        int temp_lineListMGRindex = -1;
                        while (true)
                        {
                            temp_lineListMGRindex = Random.Range(1, 20);

                            if (temp_itemdupleCheck.Contains(temp_lineListMGRindex))
                                continue;
                            else
                            {
                                temp_itemdupleCheck.Add(temp_lineListMGRindex);
                                break;
                            }
                        }

                        List<BlockObject> temp_OrderNum = new List<BlockObject>();

                        for (int m = 0; m < temp_BOPM._BlockObjecComponenttList.Count; m++)
                        {
                            if (temp_BOPM._BlockObjecComponenttList[m]._LineNum == temp_lineListMGRindex)
                                temp_OrderNum.Add(temp_BOPM._BlockObjecComponenttList[m]);
                        }

                        int temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                        if ((ObstacleType)temp_ObstacleCnt == ObstacleType.SPEEDBUMP)
                        {
                            while (true)
                            {
                                temp_lineListindex = Random.Range(1, temp_OrderNum.Count);

                                if (!temp_BOPM._BlockObjecComponenttList[temp_lineListindex]._IsSide)
                                    break;
                            }
                        }

                        Transform temp_trans = null;

                        for (int l = 0; l < temp_OrderNum.Count; l++)
                        {
                            if (temp_OrderNum[l]._OrderNum == temp_lineListindex)
                            {
                                temp_trans = temp_OrderNum[l].gameObject.transform;
                                break;
                            }
                        }

                        if (temp_trans == null)
                            Debug.Log("NULL !!!!!!!!!!!!!!!!!!!!!3");

                        CreateObstacleObjData temp_cod = new CreateObstacleObjData();
                        temp_cod._type = (ObstacleType)temp_ObstacleCnt;
                        temp_cod._trans = temp_trans;
                        temp_obstcreateobjdata.Add(temp_cod);
                    }

                    temp_gmid._createobjdatalist = temp_createobjdata;
                    temp_gmid._createitemobjdatalist = temp_itemcreateobjdata;
                    temp_gmid._createobstacleobjdatalist = temp_obstcreateobjdata;

                    //  생성한 프리팹 제거
                    MapPoolManager.instance.Remove(TPrefab, temp_prefabname);
                    break;
                }
            }

            _GeneralMapInfoList.Add(temp_gmid);
        }
    }

    //WaitForSeconds _wait_010 = new WaitForSeconds(0.1f);

    void DeleteEnemyCar(float z)
    {
        //  적차
        GameObject[] EnemyCars = GameObject.FindGameObjectsWithTag("Enemy");
        for (int i = 0; i < EnemyCars.Length; i++)
        {
            if (EnemyCars[i].gameObject.transform.position.z >= z)
                MapPoolManager.instance.Remove(EnemyCars[i].gameObject, EnemyCars[i].gameObject.name);
        }

        //  아이템
        GameObject[] Items = GameObject.FindGameObjectsWithTag("ITEM");
        for (int i = 0; i < Items.Length; i++)
        {
            if (Items[i].transform.root.gameObject.transform.position.z >= z)
                MapPoolManager.instance.Remove(Items[i].transform.root.gameObject, Items[i].transform.root.gameObject.name);
        }
    }

    //void BlankMapCreate()
    //{
    //    GameObject TMap = null;
    //    string temp_name = "Map_0";
    //    TMap = MapPoolManager.instance.Instantiate(temp_name);

    //    if (_BackMapTrans == null)
    //    {
    //        Vector3 temp_P = _VZero;
    //        TMap.transform.position = temp_P;
    //    }
    //    else
    //    {
    //        Vector3 temp_pos = _BackMapTrans.position;
    //        temp_pos.z += 24f;
    //        TMap.transform.position = temp_pos;
    //    }

    //    _BackMapTrans = TMap.transform;
    //    _BlankIndex++;

    //    if (_BlankIndex >= _BlankMapInfoList.Count)
    //        _BlankIndex = 0;
    //}

    void StartInifityMapCreate()
    {
        sb.Length = 0;
        string temp_Blockname = sb.AppendFormat("Map_{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();

        //string temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();
        //sb.Length = 0;
        //string temp_prefabname = "";
        //if (_InfinityMapInfoList[GeneralIndex]._mapnum == 10 || _InfinityMapInfoList[GeneralIndex]._mapnum == 11 || _InfinityMapInfoList[GeneralIndex]._mapnum == 12)
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
        //}
        //else
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();
        //}

        //  블록 생성
        GameObject TMap = null;
        TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
        Transform temp_tMapTrans = TMap.transform;
        if (_BackMapTrans == null)
        {
            Vector3 temp_P = _VZero;
            temp_P.z = 24f;
            temp_tMapTrans.position = temp_P;
            _BackMapTrans = null;
        }
        else
        {
            Vector3 temp_pos = _BackMapTrans.position;
            temp_pos.z += 24f;
            temp_tMapTrans.position = temp_pos;
        }

        _BackMapTrans = temp_tMapTrans;
        GeneralIndex++;

        if (GeneralIndex >= _InfinityMapInfoList.Count)
            GeneralIndex = 0;
    }

    void StartMapCreate()
    {
        sb.Length = 0;
        string temp_Blockname = sb.AppendFormat("Map_{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();

        //string temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();
        //sb.Length = 0;
        //string temp_prefabname = "";
        //if (_GeneralMapInfoList[GeneralIndex]._mapnum == 10 || _GeneralMapInfoList[GeneralIndex]._mapnum == 11 || _GeneralMapInfoList[GeneralIndex]._mapnum == 12)
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
        //}
        //else
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();
        //}

        //  블록 생성
        GameObject TMap = null;
        TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
        Transform temp_tMapTrans = TMap.transform;
        if (_BackMapTrans == null)
        {
            Vector3 temp_P = _VZero;
            //temp_P.z = 24f;
            temp_tMapTrans.position = temp_P;
        }
        else
        {
            Vector3 temp_pos = _BackMapTrans.position;
            temp_pos.z += 24f;
            temp_tMapTrans.position = temp_pos;
        }

        _BackMapTrans = temp_tMapTrans;

        GeneralIndex++;

        if (GeneralIndex >= _GeneralMapInfoList.Count)
            GeneralIndex = 0;
    }

    bool _IsCreateADs = false;
    bool _IsGoalLine = false;

    //  무한 맵 생성
    void InfinityMapCreate()
    {
        if (!_IsInvincibility && !IsSlowly)
        {
            _Carspeed = _InfinityMapInfoList[GeneralIndex].carspeed;
            _PlayerAI.maxspeeed = _Carspeed;
        }

        _IsCreateADs = false;

        sb.Length = 0;
        string temp_Blockname = sb.AppendFormat("Map_{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();

        //string temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();
        //sb.Length = 0;
        //string temp_prefabname = "";
        //if (_InfinityMapInfoList[GeneralIndex]._mapnum == 10 || _InfinityMapInfoList[GeneralIndex]._mapnum == 11 || _InfinityMapInfoList[GeneralIndex]._mapnum == 12)
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
        //}
        //else
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();
        //}

        //  블록 생성
        GameObject TMap = null;
        TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
        Transform temp_tMapTrans = TMap.transform;
        if (_BackMapTrans == null)
        {
            Vector3 temp_P = _VZero;
            temp_P.z = 24f;
            temp_tMapTrans.position = temp_P;
        }
        else
        {
            Vector3 temp_pos = _BackMapTrans.position;
            temp_pos.z += 24f;
            temp_tMapTrans.position = temp_pos;
        }

        _BackMapTrans = temp_tMapTrans;

        //  위의 적차 및 아이템 다 제거
        if (_IsGamePlaying)
            DeleteEnemyCar(temp_tMapTrans.position.z);

        //  저장한 정보로 차량 배치  -  적차랑 아이템이랑 같이 포지션을 공유함
        //bool temp_CreateDestroy = false;

        for (int k = 0; k < _InfinityMapInfoList[GeneralIndex]._createobjdatalist.Count; k++)
        {
            Vector3 temp_pos = _InfinityMapInfoList[GeneralIndex]._createobjdatalist[k]._trans.position;
            temp_pos.z += temp_tMapTrans.position.z;

            CarType temp_type = CarType.NONE;

            temp_type = SelectRandomEnemyCarInfinity(_InfinityMapInfoList[GeneralIndex].cartypeTotal, _InfinityMapInfoList[GeneralIndex].cartypeIndex);

            if (CreateInfinityMapCar(temp_type, temp_pos, _InfinityMapInfoList[GeneralIndex].carpassive)) //  차 확률 계산 테이블 참조하여 생성
            {
                //if (temp_type == CarType.DESTROY)
                //    temp_CreateDestroy = true;
            }
        }

        //  저장한 정보로 장애물 설치
        for (int k = 0; k < _InfinityMapInfoList[GeneralIndex]._createobstacleobjdatalist.Count; k++)
        {
            Vector3 temp_pos = _InfinityMapInfoList[GeneralIndex]._createobstacleobjdatalist[k]._trans.position;
            temp_pos.y = 0.06f;
            temp_pos.z += temp_tMapTrans.position.z;
            CreateObstacleItem(temp_pos, _InfinityMapInfoList[GeneralIndex]._createobstacleobjdatalist[k]._type);
        }

        //if (_Ambulanceprob != 0)
        //{
        //    int temp_ambulanceprob = Random.Range(0, 100);

        //    if (temp_ambulanceprob <= _Ambulanceprob)
        //        CreateAmbulanceCar();
        //}

        //GeneralIndex--;

        //if (GeneralIndex <= 1)
        //{
        //    GameOver(GameOverType.SUCCESS_GAME);
        //}



        GeneralIndex++;

        if (GeneralIndex >= _InfinityMapInfoList.Count)
            GeneralIndex -= 15;
    }

    //  멀티 첫 맵 생성

    //  멀티 맵 생성
    void MultiMapCreate()
    {
        //Debug.Log("MUL LINE : toatl -" + MultiMapIndex.ToString());

        if (!_IsInvincibility && !IsSlowly)
        {
            _Carspeed = _InfinityMapInfoList[GeneralIndex].carspeed;
            _PlayerAI.maxspeeed = _Carspeed;
        }

        _IsCreateADs = false;

        sb.Length = 0;
        string temp_Blockname = sb.AppendFormat("Map_{0}", _InfinityMapInfoList[MultiMapIndex]._mapnum).ToString();
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%     " + temp_Blockname + "     %%%%%%%%%%%%%%%%%%%%%%");
        //string temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[MultiMapIndex]._mapnum).ToString();
        //sb.Length = 0;
        //string temp_prefabname = "";
        //if (_InfinityMapInfoList[GeneralIndex]._mapnum == 10 || _InfinityMapInfoList[GeneralIndex]._mapnum == 11 || _InfinityMapInfoList[GeneralIndex]._mapnum == 12)
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
        //}
        //else
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _InfinityMapInfoList[GeneralIndex]._mapnum).ToString();
        //}

        //  블록 생성
        GameObject TMap = null;
        TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
        Transform temp_tMapTrans = TMap.transform;
        if (_BackMapTrans == null)
        {
            Vector3 temp_P = _VZero;
            temp_P.z = 24f;
            temp_tMapTrans.position = temp_P;
        }
        else
        {
            Vector3 temp_pos = _BackMapTrans.position;
            temp_pos.z += 24f;
            temp_tMapTrans.position = temp_pos;
        }

        //  Test 라인 생성
        //Debug.Log("MUL LINE : " + MultiMapIndex.ToString());
        if (MultiMapIndex <= 4 && !_IsGoalLine)
        {
            _IsGoalLine = true;
            GameObject temp_line = Resources.Load("Prefabs/UI/finish_line") as GameObject;
            GameObject ClonLine = Instantiate(temp_line);
            ClonLine.transform.parent = TMap.transform;
            ClonLine.transform.localPosition = new Vector3(0, 5.2f, 1650.0f);
            ClonLine.transform.localScale = new Vector3(33.0f, 33.0f, 33.0f);
        }

        //if (MultiMapIndex <= 1)
        //{
        //    GameObject temp_line = Resources.Load("Prefabs/UI/finish_line") as GameObject;
        //    GameObject ClonLine = Instantiate(temp_line);
        //    ClonLine.transform.parent = TMap.transform;
        //    ClonLine.transform.localPosition = new Vector3(0, 5.2f, 500.0f);
        //    ClonLine.transform.localScale = new Vector3(33.0f, 33.0f, 33.0f);
        //}

        _BackMapTrans = temp_tMapTrans;
        //  위의 적차 및 아이템 다 제거
        if (_IsGamePlaying)
            DeleteEnemyCar(temp_tMapTrans.position.z);

        //  저장한 정보로 차량 배치  -  적차랑 아이템이랑 같이 포지션을 공유함
        //bool temp_CreateDestroy = false;
        for (int k = 0; k < _InfinityMapInfoList[MultiMapIndex]._createobjdatalist.Count; k++)
        {
            Vector3 temp_pos = _InfinityMapInfoList[MultiMapIndex]._createobjdatalist[k]._trans.position;
            temp_pos.z += temp_tMapTrans.position.z;

            CarType temp_type = CarType.NONE;
            AI_Enemy.PassiveType temp_passivetype = AI_Enemy.PassiveType.NONE;

            switch (_InfinityMapInfoList[MultiMapIndex]._createobjdatalist[k]._Mtype)
            {
                case (int)MULTIOBJECTTYPE.DESTROY_AVOIDER: { temp_type = CarType.DESTROY; temp_passivetype = AI_Enemy.PassiveType.AVOIDER; } break;
                case (int)MULTIOBJECTTYPE.DESTROY_NONE: { temp_type = CarType.DESTROY; temp_passivetype = AI_Enemy.PassiveType.NONE; } break;
                case (int)MULTIOBJECTTYPE.DESTROY_STALKER: { temp_type = CarType.DESTROY; temp_passivetype = AI_Enemy.PassiveType.STALKER; } break;
                case (int)MULTIOBJECTTYPE.SLIP_AVOIDER: { temp_type = CarType.SLIP; temp_passivetype = AI_Enemy.PassiveType.AVOIDER; } break;
                case (int)MULTIOBJECTTYPE.SLIP_NONE: { temp_type = CarType.SLIP; temp_passivetype = AI_Enemy.PassiveType.NONE; } break;
                case (int)MULTIOBJECTTYPE.SLIP_STALKER: { temp_type = CarType.SLIP; temp_passivetype = AI_Enemy.PassiveType.STALKER; } break;
                case (int)MULTIOBJECTTYPE.SLOW_AVOIDER: { temp_type = CarType.SLOW; temp_passivetype = AI_Enemy.PassiveType.AVOIDER; } break;
                case (int)MULTIOBJECTTYPE.SLOW_NONE: { temp_type = CarType.SLOW; temp_passivetype = AI_Enemy.PassiveType.NONE; } break;
                case (int)MULTIOBJECTTYPE.SLOW_STALKER: { temp_type = CarType.SLOW; temp_passivetype = AI_Enemy.PassiveType.STALKER; } break;
            }

            if (CreateMultiMapCar(temp_type, temp_pos, temp_passivetype))
            {
                //if (temp_type == CarType.DESTROY)
                //    temp_CreateDestroy = true;
            }
        }

        //  저장한 정보로 장애물 설치
        for (int k = 0; k < _InfinityMapInfoList[MultiMapIndex]._createobstacleobjdatalist.Count; k++)
        {
            Vector3 temp_pos = _InfinityMapInfoList[MultiMapIndex]._createobstacleobjdatalist[k]._trans.position;
            temp_pos.y = 0.06f;
            temp_pos.z += temp_tMapTrans.position.z;
            ObstacleType temp_obstype = ObstacleType.NONE;
            switch (_InfinityMapInfoList[MultiMapIndex]._createobstacleobjdatalist[k]._Mtype)
            {
                case (int)ObstacleType.SPEEDBUMP: { temp_obstype = ObstacleType.SPEEDBUMP; CreateObstacleItem(temp_pos, temp_obstype); } break;
                case (int)ObstacleType.OIL: { temp_obstype = ObstacleType.OIL; } break;
                case (int)ObstacleType.OBSTACLE: { temp_obstype = ObstacleType.OBSTACLE; } break;
            }
        }

        MultiMapIndex--;

        if (MultiMapIndex <= 1)
        {
            //  맵이 끝남
            //MultiMapIndex = 0;
            //  승리
            MultiMapIndex = _InfinityMapInfoList.Count - 1;
            GameOver(GameOverType.SUCCESS_GAME);
        }
    }

    //  맵 생성
    void GeneralMapCreate()
    {
        _IsCreateADs = false;

        sb.Length = 0;
        string temp_Blockname = sb.AppendFormat("Map_{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();

        //string temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();
        //sb.Length = 0;
        //string temp_prefabname = "";
        //if (_GeneralMapInfoList[GeneralIndex]._mapnum == 10 || _GeneralMapInfoList[GeneralIndex]._mapnum == 11 || _GeneralMapInfoList[GeneralIndex]._mapnum == 12)
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
        //}
        //else
        //{
        //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", _GeneralMapInfoList[GeneralIndex]._mapnum).ToString();
        //}

        //  블록 생성
        GameObject TMap = null;
        TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
        Transform temp_tMapTrans = TMap.transform;
        if (_BackMapTrans == null)
        {
            Vector3 temp_P = _VZero;
            temp_tMapTrans.position = temp_P;
        }
        else
        {
            Vector3 temp_pos = _BackMapTrans.position;
            temp_pos.z += 24f;
            temp_tMapTrans.position = temp_pos;
        }

        _BackMapTrans = temp_tMapTrans;

        //  위의 적차 및 아이템 다 제거
        if (_IsGamePlaying)
            DeleteEnemyCar(temp_tMapTrans.position.z);

        if (!_IsFever)
        {
            //  저장한 정보로 차량 배치  -  적차랑 아이템이랑 같이 포지션을 공유함
            bool temp_CreateDestroy = false;

            int temp_oilcnt = _GeneralMapInfoList[GeneralIndex]._oilcnt;  //  오일의 갯수를 받아와서 오일을 먼저 생성하고 남은 포지션에 차량과, 아이템을 생성함.
            int temp_itemcnt = _GeneralMapInfoList[GeneralIndex]._itemcnt;  //  아이템의 갯수를 받아와서 아이템을 먼저 생성하고 남은 포지션에 차량을 생성함.
            for (int k = 0; k < _GeneralMapInfoList[GeneralIndex]._createobjdatalist.Count; k++)
            {
                if (temp_itemcnt > 0)   //  아이템먼저 생성
                {
                    if (temp_oilcnt > 0) //  아이템 중에 오일을 먼저 생성
                    {
                        Vector3 temp_pos = _GeneralMapInfoList[GeneralIndex]._createitemobjdatalist[k]._trans.position;
                        temp_pos.z += temp_tMapTrans.position.z;
                        CreateOilItem(temp_pos);

                        temp_oilcnt--;
                    }
                    else
                    {
                        Vector3 temp_pos = _GeneralMapInfoList[GeneralIndex]._createitemobjdatalist[k]._trans.position;
                        temp_pos.z += temp_tMapTrans.position.z;
                        CreateComponentItem(temp_pos, false);
                    }

                    temp_itemcnt--;
                }
                else
                {
                    Vector3 temp_pos = _GeneralMapInfoList[GeneralIndex]._createobjdatalist[k]._trans.position;
                    temp_pos.z += temp_tMapTrans.position.z;

                    CarType temp_type = CarType.NONE;

                    while (true)
                    {
                        temp_type = SelectRandomEnemyCar(_IsCreateADs);

                        if (temp_CreateDestroy)
                        {
                            if (temp_type != CarType.DESTROY) break;
                            else continue;
                        }
                        else break;
                    }

                    if (CreateCar(temp_type, temp_pos)) //  차 확률 계산 테이블 참조하여 생성
                    {
                        if (temp_type == CarType.DESTROY)
                            temp_CreateDestroy = true;
                    }
                }
            }

            //  저장한 정보로 장애물 설치
            for (int k = 0; k < _GeneralMapInfoList[GeneralIndex]._createobstacleobjdatalist.Count; k++)
            {
                Vector3 temp_pos = _GeneralMapInfoList[GeneralIndex]._createobstacleobjdatalist[k]._trans.position;
                temp_pos.y = 0.06f;
                temp_pos.z += temp_tMapTrans.position.z;
                CreateObstacleItem(temp_pos, _GeneralMapInfoList[GeneralIndex]._createobstacleobjdatalist[k]._type);
            }

            if (_Ambulanceprob != 0 && !GameInfoManager.instance._IsNoOilFray) //   피버모드일때 응급차가 나오면 안됨, 오일이 소모되지 않는 구간에 응급차가 나오지 못함
            {
                //int temp_ambulanceprob = GameDataManager.instance._Random.Next(1, 101);
                int temp_ambulanceprob = GameDataManager.instance.Random(1, 101);

                if (temp_ambulanceprob <= _Ambulanceprob)
                    CreateAmbulanceCar();
            }
        }

        GeneralIndex++;

        if (GeneralIndex >= _GeneralMapInfoList.Count)
            GeneralIndex = 0;
    }


    //private int _BlankIndex = 0;
    //void BlankBlockCreate(int Cnt)
    //{
    //    GameObject TMap = null;
    //    string temp_name = "Map_0";
    //    TMap = MapPoolManager.instance.Instantiate(temp_name);
    //    Vector3 temp_P = _VZero;
    //    temp_P.z = 24f * Cnt;
    //    TMap.transform.position = temp_P;

    //    //  타입과 위치에 맞는 차 생성
    //    for (int i = 0; i < _BlankMapInfoList[_BlankIndex].Count; i++)
    //    {
    //        CarType temp_carType = _BlankMapInfoList[_BlankIndex][i]._cartype;
    //        string temp_carname = "";
    //        switch ((CarType)temp_carType)
    //        {
    //            case CarType.SLOW:
    //                {
    //                    int temp_num = Random.Range(0, SlowName_Blank.Length);
    //                    temp_carname = SlowName_Blank[temp_num];
    //                }
    //                break;

    //            case CarType.SLIP:
    //                {
    //                    int temp_num = Random.Range(0, SlipName.Length);
    //                    temp_carname = SlipName[temp_num];
    //                }
    //                break;

    //            case CarType.DESTROY:
    //                {
    //                    int temp_num = Random.Range(0, DestroyName.Length);
    //                    temp_carname = DestroyName[temp_num];
    //                }
    //                break;

    //            case CarType.ADS:
    //                {
    //                    if (!GameInfoManager.instance._RemoveADs)
    //                        temp_carname = ADsName;
    //                    else
    //                    {
    //                        int temp_num = Random.Range(0, SlowName_Blank.Length);
    //                        temp_carname = SlowName_Blank[temp_num];
    //                    }
    //                }
    //                break;
    //        }

    //        GameObject SCPrefab = null;
    //        SCPrefab = MapPoolManager.instance.Instantiate(temp_carname);
    //        SCPrefab.transform.position = _BlankMapInfoList[_BlankIndex][i]._trans.position;
    //        Vector3 temp_vec3 = SCPrefab.transform.position;
    //        temp_vec3.z += TMap.transform.position.z;
    //        SCPrefab.transform.position = temp_vec3;
    //    }

    //    _BlankIndex++;

    //    if (_BlankIndex >= _BlankMapInfoList.Count)
    //        _BlankIndex = 0;
    //}

    void StartBlockCreate()
    {
        int nan = Random.Range(0, _BlockWeightTotal);

        for (int j = 0; j < _BlockWeightList.Count; j++)
        {
            nan -= _BlockWeightList[j];

            if (nan <= 1)
            {
                //  j가 블록의 등급임
                int temp_blockGroupNum = _BlockNumList[j];  //  레벨 그룹번호
                int temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                if (temp_blockGroupNum == 1)
                {
                    if (temp_num == 3)
                        temp_num = Random.Range(0, GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1].Count); //  블록의 인덱스를 가져옴
                }
                temp_num = GameDataManager.instance._BlockGroupData[temp_blockGroupNum - 1][temp_num];

                sb.Length = 0;
                string temp_Blockname = sb.AppendFormat("Map_{0}", temp_num).ToString();
                //sb.Length = 0;
                //string temp_prefabname = "";
                //if (temp_num == 10 || temp_num == 11 || temp_num == 12)
                //{
                //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", 1).ToString();
                //}
                //else
                //{
                //    temp_prefabname = sb.AppendFormat("ObjPrefab_Map{0}", temp_num).ToString();
                //}

                //  블록 생성
                GameObject TMap = null;
                TMap = MapPoolManager.instance.Instantiate(temp_Blockname);
                Vector3 temp_P = new Vector3(0.0f, 0.0f, 0.0f);
                temp_P.z = 0.0f;
                TMap.transform.position = temp_P;
                break;
            }
        }
    }

    //  광고용 함수들
    public LeftBtn _leftBtn;
    public RightBtn _rightBtn;
    public VirtualJoystick _virtualJoystick;

    //public NLeftBtn _nleftBtn;
    //public NRightBtn _nrightBtn;

    public void ResetADsPostEvent()
    {
        _PlayerAI.preRight = false;
        _PlayerAI.preLeft = false;
        _PlayerAI.IsLeft = false;
        _PlayerAI.IsRight = false;
        _PlayerAI.IsClick = false;

        _leftBtn.buttonDown = false;
        _rightBtn.buttonDown = false;

        //_nleftBtn.buttonDown = false;
        //_nrightBtn.buttonDown = false;
    }

    private int GeneralIndex = 0;
    private int MultiMapIndex = 0;

    void CreateOilItem(Vector3 pos)
    {
        GameObject OilPrefab = null;
        OilPrefab = MapPoolManager.instance.Instantiate(OilName);
        OilPrefab.transform.position = pos;
        OilPrefab.GetComponent<AI_Item>()._IsFeverVer = false;
        OilPrefab.GetComponent<AI_Item>()._ComboRound.SetActive(false);
    }

    //public ItemManager _ItemManager;
    public void CreateComponentItem(Vector3 pos, bool isfever)
    {
        GameObject ItemPrefab = null;

        if (isfever)
        {
            ItemPrefab = null;
            int temp_num = Random.Range(0, 5);
            ItemPrefab = MapPoolManager.instance.Instantiate(ItemName[temp_num]);
            //ItemPrefab = MapPoolManager.instance.Instantiate(ItemName[3]);
            AI_Item temp_AiItem = ItemPrefab.GetComponent<AI_Item>();
            ItemPrefab.transform.position = pos;

            temp_AiItem._IconRenderer.materials[1].SetFloat("_ReflectionStrength", 0.5f);
            temp_AiItem._IconRenderer.materials[1].SetFloat("_EnvironmentLight", 0.2f);
            temp_AiItem._IconRenderer.materials[1].SetFloat("_Emission", 0.5f);

            temp_AiItem._IsFeverVer = true;
            temp_AiItem._ComboRound.SetActive(false);
        }
        else
        {
            ItemPrefab = null;
            int temp_num = Random.Range(0, 5);
            ItemPrefab = MapPoolManager.instance.Instantiate(ItemName[temp_num]);
            AI_Item temp_AiItem = ItemPrefab.GetComponent<AI_Item>();
            ItemPrefab.transform.position = pos;

            temp_AiItem._IconRenderer.materials[1].SetFloat("_ReflectionStrength", 0.2f);
            temp_AiItem._IconRenderer.materials[1].SetFloat("_EnvironmentLight", 0.2f);
            temp_AiItem._IconRenderer.materials[1].SetFloat("_Emission", 0.2f);

            temp_AiItem._IsFeverVer = false;
            temp_AiItem._ComboRound.SetActive(true);
        }

        //ItemManager.instance.AddItem(ItemPrefab.GetComponent<AI_Item>());
    }

    void CreateObstacleItem(Vector3 pos, ObstacleType type)
    {
        GameObject ObstaclePrefab = null;

        switch (type)
        {
            case ObstacleType.OBSTACLE: { ObstaclePrefab = MapPoolManager.instance.Instantiate("Obst_barrier"); pos.y = 0.2f; } break;
            case ObstacleType.SPEEDBUMP: { ObstaclePrefab = MapPoolManager.instance.Instantiate("Obst_bump"); } break;
            case ObstacleType.OIL: { ObstaclePrefab = MapPoolManager.instance.Instantiate("Obst_skull"); } break;
        }

        //Debug.Log("Pos : " + pos.ToString() + "ObstacleType : " + type.ToString());

        if (ObstaclePrefab == null)
            Debug.Log("ObstaclePrefab is NULL");

        ObstaclePrefab.transform.position = pos;
    }

    bool CreateMultiMapCar(CarType cartype, Vector3 pos, AI_Enemy.PassiveType passive)
    {
        string temp_name = "";
        switch (cartype)
        {
            case CarType.SLOW:
                {
                    //int temp_num = Random.Range(0, SlowName_General.Length);
                    //temp_name = SlowName_General[temp_num];

                    int temp_num = Random.Range(0, General.Length);
                    temp_name = General[temp_num];
                }
                break;

            case CarType.SLIP:
                {
                    //int temp_num = Random.Range(0, SlipName.Length);
                    //temp_name = SlipName[temp_num];

                    int temp_num = Random.Range(0, MultiSlip.Length);
                    temp_name = MultiSlip[temp_num];
                }
                break;

            case CarType.DESTROY:
                {
                    //int temp_num = Random.Range(0, DestroyName.Length);
                    //temp_name = DestroyName[temp_num];

                    int temp_num = Random.Range(0, MultiDestroy.Length);
                    temp_name = MultiDestroy[temp_num];
                }
                break;

            case CarType.ADS:
                {
                    if (!UserDataManager.instance._UserInfo._IsNoADs)
                        temp_name = ADsName;
                    else
                    {
                        //int temp_num = Random.Range(0, SlowName_Blank.Length);
                        //temp_name = SlowName_Blank[temp_num];

                        int temp_num = Random.Range(0, General.Length);
                        temp_name = General[temp_num];
                    }
                }
                break;
        }

        GameObject ECPrefab = null;
        //Debug.Log("CarName : " + temp_name.ToString() + "  CarType : " + cartype.ToString() + "  passive : " + passive.ToString());
        ECPrefab = MapPoolManager.instance.Instantiate(temp_name);
        ECPrefab.transform.position = pos;
        AI_Enemy temp_AIEnemy = ECPrefab.GetComponent<AI_Enemy>();

        //  패시브 설정
        temp_AIEnemy.SetPassive(passive);

        return true;
    }

    bool CreateInfinityMapCar(CarType cartype, Vector3 pos, int passive)
    {
        string temp_name = "";
        int temp_passivenum = 0;
        switch (cartype)
        {
            case CarType.SLOW:
                {
                    //int temp_num = Random.Range(0, SlowName_General.Length);
                    //temp_name = SlowName_General[temp_num];
                    //temp_passivenum = 0;

                    int temp_num = Random.Range(0, General.Length);
                    temp_name = General[temp_num];
                    temp_passivenum = 0;
                }
                break;

            case CarType.SLIP:
                {
                    //int temp_num = Random.Range(0, SlipName.Length);
                    //temp_name = SlipName[temp_num];
                    //temp_passivenum = 1;

                    int temp_num = Random.Range(0, NormalSlip.Length);
                    temp_name = NormalSlip[temp_num];
                    temp_passivenum = 1;
                }
                break;

            case CarType.DESTROY:
                {
                    //int temp_num = Random.Range(0, DestroyName.Length);
                    //temp_name = DestroyName[temp_num];
                    //temp_passivenum = 2;

                    int temp_num = Random.Range(0, NormalDestroy.Length);
                    temp_name = NormalDestroy[temp_num];
                    temp_passivenum = 2;
                }
                break;

            case CarType.ADS:
                {
                    if (!UserDataManager.instance._UserInfo._IsNoADs)
                        temp_name = ADsName;
                    else
                    {
                        //int temp_num = Random.Range(0, SlowName_Blank.Length);
                        //temp_name = SlowName_Blank[temp_num];
                        //temp_passivenum = 1;

                        int temp_num = Random.Range(0, General.Length);
                        temp_name = General[temp_num];
                        temp_passivenum = 1;
                    }
                    //temp_name = ADsName;
                    //temp_passivenum = 3;
                }
                break;
        }

        GameObject ECPrefab = null;

        //Debug.Log("ECPrefab name : " + temp_name.ToString());
        ECPrefab = MapPoolManager.instance.Instantiate(temp_name);
        ECPrefab.transform.position = pos;
        AI_Enemy temp_AIEnemy = ECPrefab.GetComponent<AI_Enemy>();

        //  패시브 설정
        int temp_Index = GameDataManager.instance._CarPassiveProbdata[passive]._probabilityList[temp_passivenum];
        int temp_totalweight = 0;

        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
            temp_totalweight += GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];

        int nan = Random.Range(0, temp_totalweight);
        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
        {
            nan -= GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];
            if (nan <= 1)
            {
                if (i == 0) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                else if (i == 1) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                else if (i == 2) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.STALKER); }
                else if (i == 3) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.AVOIDER); }
                break;
            }
        }

        return true;
    }

    AI_Enemy.PassiveType GetMultiCarPassive(CarType cartype, int passive)
    {
        //string temp_name = "";
        int temp_passivenum = 0;
        switch (cartype)
        {
            case CarType.SLOW:
                {
                    //int temp_num = Random.Range(0, SlowName_General.Length);
                    //temp_name = SlowName_General[temp_num];
                    //temp_passivenum = 0;

                    //int temp_num = Random.Range(0, General.Length);
                    //temp_name = General[temp_num];
                    temp_passivenum = 0;
                }
                break;

            case CarType.SLIP:
                {
                    //int temp_num = Random.Range(0, SlipName.Length);
                    //temp_name = SlipName[temp_num];
                    //temp_passivenum = 1;

                    //int temp_num = Random.Range(0, MultiSlip.Length);
                    //temp_name = MultiSlip[temp_num];
                    temp_passivenum = 1;
                }
                break;

            case CarType.DESTROY:
                {
                    //int temp_num = Random.Range(0, DestroyName.Length);
                    //temp_name = DestroyName[temp_num];
                    //temp_passivenum = 2;

                    //int temp_num = Random.Range(0, MultiDestroy.Length);
                    //temp_name = MultiDestroy[temp_num];
                    temp_passivenum = 2;
                }
                break;

            case CarType.ADS:
                {
                    if (UserDataManager.instance._UserInfo._IsNoADs)
                    {
                        //int temp_num = Random.Range(0, SlowName_Blank.Length);
                        //temp_name = SlowName_Blank[temp_num];
                        //temp_passivenum = 1;

                        //int temp_num = Random.Range(0, General.Length);
                        //temp_name = General[temp_num];
                        temp_passivenum = 1;
                    }
                    //temp_name = ADsName;
                    //temp_passivenum = 3;
                }
                break;
        }

        //  패시브 설정
        int temp_Index = GameDataManager.instance._CarPassiveProbdata[passive]._probabilityList[temp_passivenum];
        int temp_totalweight = 0;

        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
            temp_totalweight += GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];

        int nan = Random.Range(0, temp_totalweight);
        AI_Enemy.PassiveType temp_passivetype = AI_Enemy.PassiveType.NONE;
        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
        {
            nan -= GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];
            if (nan <= 1)
            {
                if (i == 0) { temp_passivetype = AI_Enemy.PassiveType.NONE; }
                else if (i == 1) { temp_passivetype = AI_Enemy.PassiveType.AVOIDER; }
                else if (i == 2) { temp_passivetype = AI_Enemy.PassiveType.STALKER; }
                else if (i == 3) { temp_passivetype = AI_Enemy.PassiveType.NONE; }
                break;
            }
        }

        return temp_passivetype;
    }


    bool CreateCar(CarType cartype, Vector3 pos)
    {
        string temp_name = "";
        int temp_passivenum = 0;
        switch (cartype)
        {
            case CarType.SLOW:
                {
                    //int temp_num = Random.Range(0, SlowName_General.Length);
                    //temp_name = SlowName_General[temp_num];
                    //temp_passivenum = 0;

                    int temp_num = Random.Range(0, General.Length);
                    temp_name = General[temp_num];
                    temp_passivenum = 0;
                }
                break;

            case CarType.SLIP:
                {
                    //int temp_num = Random.Range(0, SlipName.Length);
                    //temp_name = SlipName[temp_num];
                    //temp_passivenum = 1;

                    int temp_num = Random.Range(0, NormalSlip.Length);
                    temp_name = NormalSlip[temp_num];
                    temp_passivenum = 1;
                }
                break;

            case CarType.DESTROY:
                {
                    //int temp_num = Random.Range(0, DestroyName.Length);
                    //temp_name = DestroyName[temp_num];
                    //temp_passivenum = 2;

                    int temp_num = Random.Range(0, NormalDestroy.Length);
                    temp_name = NormalDestroy[temp_num];
                    temp_passivenum = 2;
                }
                break;

            case CarType.ADS:
                {
                    if (!UserDataManager.instance._UserInfo._IsNoADs)
                        temp_name = ADsName;
                    else
                    {
                        //int temp_num = Random.Range(0, SlowName_Blank.Length);
                        //temp_name = SlowName_Blank[temp_num];
                        //temp_passivenum = 1;

                        int temp_num = Random.Range(0, General.Length);
                        temp_name = General[temp_num];
                        temp_passivenum = 1;
                    }
                    //temp_name = ADsName;
                    //temp_passivenum = 3;
                }
                break;
        }

        GameObject ECPrefab = null;
        ECPrefab = MapPoolManager.instance.Instantiate(temp_name);
        ECPrefab.transform.position = pos;
        AI_Enemy temp_AIEnemy = ECPrefab.GetComponent<AI_Enemy>();

        //  패시브 설정
        int temp_Index = GameDataManager.instance._CarPassiveProbdata[_carpassive]._probabilityList[temp_passivenum];
        int temp_totalweight = 0;

        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
            temp_totalweight += GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];

        int nan = Random.Range(0, temp_totalweight);
        for (int i = 0; i < GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList.Count; i++)
        {
            nan -= GameDataManager.instance._CarPassivedata[temp_Index]._probabilityList[i];
            if (nan <= 1)
            {
                //if (i == 0) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                //else if (i == 1) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                //else if (i == 2) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.STALKER); }
                //else if (i == 3) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.AVOIDER); }

                if (i == 0) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                else if (i == 1) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.AVOIDER); }
                else if (i == 2) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.STALKER); }
                else if (i == 3) { temp_AIEnemy.SetPassive(AI_Enemy.PassiveType.NONE); }
                break;
            }
        }

        return true;
    }

    //int temp_totalweight = 0;
    //CarType temp_cartype = CarType.NONE;
    //int nan = 0;

    //  무한맵 랜덤 차 생성
    CarType SelectRandomEnemyCarInfinity(int total, int index)
    {
        int temp_totalweight = total;
        CarType temp_cartype = CarType.NONE;
        int nan = 0;

        nan = Random.Range(0, temp_totalweight);

        for (int j = 0; j < GameDataManager.instance._Cartypedata[index]._probabilityList.Count; j++)
        {
            nan -= GameDataManager.instance._Cartypedata[index]._probabilityList[j];
            if (nan <= 1)
            {
                if (j == 0) { temp_cartype = CarType.SLOW; }
                else if (j == 1) { temp_cartype = CarType.SLIP; }
                else if (j == 2) { temp_cartype = CarType.DESTROY; }
                else if (j == 3)
                {
                    if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
                    {
                        temp_cartype = CarType.SLOW;
                    }
                    else
                    {
                        temp_cartype = CarType.ADS;
                        _IsCreateADs = true;
                    }
                }
                break;
            }
        }

        return temp_cartype;
    }

    //  랜덤 차 생성
    CarType SelectRandomEnemyCar(bool iscreateads)
    {
        int temp_totalweight = _EnemyCatTypeTotal;
        CarType temp_cartype = CarType.NONE;
        int nan = 0;

        if (iscreateads)
        {
            nan = Random.Range(0, temp_totalweight);

            for (int j = 0; j < GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList.Count; j++)
            {
                nan -= GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList[j];
                if (nan <= 1)
                {
                    if (j == 0) { temp_cartype = CarType.SLOW; }
                    else if (j == 1) { temp_cartype = CarType.SLIP; }
                    else if (j == 2) { temp_cartype = CarType.DESTROY; }
                    else if (j == 3) { temp_cartype = (CarType)Random.Range(1, 3); }
                    break;
                }
            }
        }
        else
        {
            nan = Random.Range(0, temp_totalweight);

            for (int j = 0; j < GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList.Count; j++)
            {
                nan -= GameDataManager.instance._Cartypedata[_CartypeIndex]._probabilityList[j];
                if (nan <= 1)
                {
                    if (j == 0) { temp_cartype = CarType.SLOW; }
                    else if (j == 1) { temp_cartype = CarType.SLIP; }
                    else if (j == 2) { temp_cartype = CarType.DESTROY; }
                    else if (j == 3) { temp_cartype = CarType.ADS; _IsCreateADs = true; }
                    break;
                }
            }
        }

        return temp_cartype;
    }

    public void SetWarnningSND()
    {
        if ((StageType)_Stagetype == StageType.S_ || (StageType)_Stagetype == StageType.S_O)
        {
            _WarnSndType = TIMELECKSOUND.NONE;
        }
    }

    private bool _IsLeckSndOn = false;
    TIMELECKSOUND _WarnSndType = TIMELECKSOUND.NONE;
    IEnumerator OnTimeLeckSound()
    {
        //int i = 0;

        bool temp_isexitsnd = true;

        if (GameInfoManager.instance._GameMode == GameMode.STAGE)
        {
            while (temp_isexitsnd)
            {
                switch (_WarnSndType)
                {
                    case TIMELECKSOUND.NONE:
                        {
                            _IsLeckSndOn = false;
                            temp_isexitsnd = false;
                        }
                        break;
                    case TIMELECKSOUND.FAST_SND:
                        {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_WARNNING_TIME);
#elif UNITY_EDITOR || UNITY_IOS
                            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_WARNNING_TIME);
#endif
                            yield return new WaitForSeconds(0.25f);
                        }
                        break;
                    case TIMELECKSOUND.SLOW_SND:
                        {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_WARNNING_TIME);
#elif UNITY_EDITOR || UNITY_IOS
                            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_WARNNING_TIME);
#endif
                            yield return new WaitForSeconds(0.5f);
                        }
                        break;
                }

                yield return null;
            }
        }


        while (temp_isexitsnd)
        {
            switch (_WarnSndType)
            {
                case TIMELECKSOUND.NONE:
                    {
                        _IsLeckSndOn = false;
                        temp_isexitsnd = false;
                    }
                    break;
                case TIMELECKSOUND.FAST_SND:
                    {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_WARNNING_TIME);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_WARNNING_TIME);
#endif
                        yield return new WaitForSeconds(0.25f);
                    }
                    break;
                case TIMELECKSOUND.SLOW_SND:
                    {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_WARNNING_TIME);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_WARNNING_TIME);
#endif
                        yield return new WaitForSeconds(0.5f);
                    }
                    break;
            }

            yield return null;
        }
    }

    public void PlayWarningSound(int num)
    {
        if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
            return;

        //if (num == 1)
        //{
        //    if ((StageType)_Stagetype == StageType.S_O || (StageType)_Stagetype == StageType.S_O_T)
        //        SoundManager.instance.PlayEFM(UEFFCLIP.EFF_WARNNING);
        //}

        //if (num == 2)
        //{
        //    if ((StageType)_Stagetype == StageType.S_T || (StageType)_Stagetype == StageType.S_O_T)
        //        SoundManager.instance.PlayEFM(UEFFCLIP.EFF_WARNNING);
        //}
    }

    //  Value UI

    public void AddOilHud(Transform trans, string _text)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("OilHudUI");
        Transform temp_Trans = HudObj.transform;
        HudObject temp_hudobject = HudObj.GetComponent<HudObject>();
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobject._label.text = _text;
        temp_hudobject._target = trans;
        HudObj.SetActive(true);
        temp_hudobject.StaticHudUI();
    }

    //  부품 점수 UI
    public void AddGearHud(Transform trans, string _text)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("GearHudUI");
        Transform temp_Trans = HudObj.transform;
        HudObject temp_hudobj = HudObj.GetComponent<HudObject>();
        temp_hudobj._Skill.SetActive(false);
        temp_hudobj._NonSkill.SetActive(true);
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobj._label.text = _text;
        temp_hudobj._target = trans;
        HudObj.SetActive(true);
        temp_hudobj.StaticHudUI();
    }

    public void AddGearHudForSkill(Transform trans, string _text)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("GearHudUI");
        Transform temp_Trans = HudObj.transform;
        HudObject temp_hudobj = HudObj.GetComponent<HudObject>();
        temp_hudobj._Skill.SetActive(true);
        temp_hudobj._NonSkill.SetActive(false);
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobj._slabel.text = _text;
        temp_hudobj._target = trans;
        HudObj.SetActive(true);
        temp_hudobj.StaticHudUI();
    }

    //  오일 부족 UI

    bool _IsOilLackMode = false;
    public void AddOilLackHud(Transform trans, string _text)
    {
        if (!_IsOilLackMode)
            return;

        int randomI = Random.Range(0, 2);
        GameObject HudObj = null;

        if (randomI == 1)
            HudObj = MapPoolManager.instance.Instantiate("OilLackHudUI_Right");
        else
            HudObj = MapPoolManager.instance.Instantiate("OilLackHudUI_Left");

        Transform temp_Trans = HudObj.transform;
        OilLackHudObject temp_hudobj = HudObj.GetComponent<OilLackHudObject>();
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobj._label.text = _text;
        temp_hudobj._target = trans;
        HudObj.SetActive(true);
        temp_hudobj.StaticHudUI();
    }

    public void AddHelpHud(Transform trans, bool isright)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("HelpHudUI");
        Transform temp_Trans = HudObj.transform;
        HelpHud temp_hudobj = HudObj.GetComponent<HelpHud>();
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobj._target = trans;

        if (isright)
            temp_hudobj._RightObj.SetActive(false);
        else
            temp_hudobj._LeftObj.SetActive(false);

        HudObj.SetActive(true);
        temp_hudobj.StaticHudUI();
    }

    public void AddBlahHud(Transform trans)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("BlahHudUI");
        Transform temp_Trans = HudObj.transform;
        BlahHud temp_hudobj = HudObj.GetComponent<BlahHud>();
        temp_Trans.parent = _HudPanel.transform;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_hudobj._target = trans;

        HudObj.SetActive(true);
        temp_hudobj.StaticHudUI();
    }

    public void AddPlayerHud(GameObject obj)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("SkillPanel");
        Transform temp_Trans = HudObj.transform;
        PlayerSkillUI temp_playerskillui = HudObj.GetComponent<PlayerSkillUI>();
        temp_Trans.parent = _PlayerHudpos;
        temp_Trans.localScale = Vector3.one;
        temp_Trans.localRotation = Quaternion.identity;
        temp_playerskillui._player = obj.GetComponent<AI_Player>();
        temp_playerskillui._target = obj.transform;
        //temp_playerinfoui.SetUI((StageType)_Stagetype);
        _PlayerAI._HudUIObj = HudObj;
        HudObj.SetActive(true);

        _playerskillUI = temp_playerskillui;
        _PlayerAI._playerskillUI = temp_playerskillui;

        // AI_Player.Start()가 GameManager.Start()보다 늦게 실행될 경우를 대비해
        // _playerskillUI/_HudUIObj 의존 초기화를 여기서 보장
        _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);

        if (UserDataManager.instance._UserInfo._BoosterLevel == 0)
            temp_playerskillui._OriOil.SetActive(false);
        if (UserDataManager.instance._UserInfo._SlowLevel == 0)
            temp_playerskillui._BlkOil.SetActive(false);

        // 플레이어가 런타임에 스폰되므로 VirtualJoystick에 _player를 여기서 주입
        if (_virtualJoystick != null)
        {
            _virtualJoystick._player = _PlayerAI;
            _virtualJoystick.Init();
        }
    }

    public void GetItemEffect(Item item, Vector3 pos, bool IsFeverver)
    {
        if (IsFeverver)
        {
            switch (item)
            {
                case Item.NONE: { } break;
                case Item.BOLT: { StartEffectPlay("eff_f_bolt", pos); } break;
                case Item.MUFFLER: { StartEffectPlay("eff_f_muffler", pos); } break;
                case Item.NUT: { StartEffectPlay("eff_f_nut", pos); } break;
                case Item.OILCAN: { StartEffectPlay("eff_f_oil", pos); } break;
                case Item.PIPIE: { StartEffectPlay("eff_f_pipe", pos); } break;
                case Item.WHEEL: { StartEffectPlay("eff_f_wheel", pos); } break;
            }
        }
        else
        {
            switch (item)
            {
                case Item.NONE: { } break;
                case Item.BOLT: { StartEffectPlay("eff4_bolt", pos); } break;
                case Item.MUFFLER: { StartEffectPlay("eff4_muffler", pos); } break;
                case Item.NUT: { StartEffectPlay("eff4_nut", pos); } break;
                case Item.OILCAN: { StartEffectPlay("eff4_oilcan", pos); } break;
                case Item.PIPIE: { StartEffectPlay("eff4_pipe", pos); } break;
                case Item.WHEEL: { StartEffectPlay("eff4_wheel", pos); } break;
            }
        }
    }

    public void GetItemCombo(Transform trans, int score)
    {
        GameObject HudObj = MapPoolManager.instance.Instantiate("ComboUI");
        Transform hudobjTrans = HudObj.transform;
        hudobjTrans.localScale = Vector3.one;

        Vector3 temp_Pos;
        if (_IsComboLeft)
        {
            //  0.005
            temp_Pos = new Vector3(-1.3f, 0.05f, _PlayerTrans.position.z + 9.0f);
            _IsComboLeft = false;
        }
        else
        {
            temp_Pos = new Vector3(1.3f, 0.05f, _PlayerTrans.position.z + 9.0f);
            _IsComboLeft = true;
        }

        hudobjTrans.localPosition = temp_Pos;
        HudObj.GetComponent<ComboUI>().Init(score);
        HudObj.SetActive(true);
    }

    public void CreateAmbulanceCar()
    {
        GameObject TObj = MapPoolManager.instance.Instantiate("Ambulance");
        Transform hudobjTrans = TObj.transform;

        Vector3 temp_Pos;
        temp_Pos = new Vector3(0.0f, 0.0f, _PlayerTrans.position.z - 5.0f);
        hudobjTrans.position = temp_Pos;
    }

    public void CreateTerminateCar()
    {
        GameObject TObj = MapPoolManager.instance.Instantiate("TerminateCar_Off5");
        Transform hudobjTrans = TObj.transform;

        Vector3 temp_Pos;
        temp_Pos = new Vector3(0.0f, 0.0f, _PlayerTrans.position.z - 5.0f);
        hudobjTrans.position = temp_Pos;
    }

    public void StartEffectPlay(string name, Vector3 pos)
    {
        GameObject EPrefab = null;
        EPrefab = MapPoolManager.instance.Instantiate(name);
        Vector3 temp_Tp = pos;
        temp_Tp.y += 0.4f;
        EPrefab.transform.position = temp_Tp;
        EPrefab.transform.localPosition = temp_Tp;
    }

    public void ShowDestroyPlayerEffect(Transform trans, GameObject obj)
    {
        obj.SetActive(false);
        GameObject EffectObj = MapPoolManager.instance.Instantiate("car_eff_bumb");
        EffectObj.transform.position = trans.position;
        EffectObj.SetActive(true);
        StartCoroutine("DestroyEndGame");
    }

    public void ShowDestroyPlayerEffect_Multi(Transform trans, GameObject obj)
    {
        obj.SetActive(false);
        GameObject EffectObj = MapPoolManager.instance.Instantiate("car_eff_bumb");
        EffectObj.transform.position = trans.position;
        EffectObj.SetActive(true);
    }

    public void ShowDestroyEnemyEffect(Transform trans, GameObject obj, float size)
    {
        //obj.SetActive(false);
        GameObject EffectObj = MapPoolManager.instance.Instantiate("enemy_eff_bumb");
        EffectObj.transform.position = trans.position;
        EffectObj.transform.localScale = new Vector3(size, size, size);
        EffectObj.SetActive(true);

        obj.GetComponent<AI_Enemy>().ReturnToPool();
    }

    public void ShowDestroyObstacleEffect(Transform trans, GameObject obj, float size)
    {
        GameObject EffectObj = MapPoolManager.instance.Instantiate("enemy_eff_bumb");
        EffectObj.transform.position = trans.position;
        EffectObj.transform.localScale = new Vector3(size, size, size);
        EffectObj.SetActive(true);

        MapPoolManager.instance.Remove(obj, obj.name);
    }

    Vector3 temp_CEffpos = new Vector3();
    public void ShowCrushEffedct(Transform trans)
    {
        GameObject EffectObj = MapPoolManager.instance.Instantiate("CrushEffect");
        temp_CEffpos = trans.position;
        temp_CEffpos.z += 0.5f;
        EffectObj.transform.position = temp_CEffpos;
        EffectObj.SetActive(true);
    }


    IEnumerator DestroyEndGame()
    {
        if (_IsGameOver)
        {
            yield return null;
        }
        else
        {
            float temp_time = 0;
            bool _isaction = false;

            while (true)
            {
                temp_time += Time.deltaTime;

                if (temp_time >= 3.0f)
                {
                    _isaction = true;
                    break;
                }
                else
                {
                    if (_IsGameOver)
                        break;
                }

                yield return null;
            }

            if (_isaction)
            {
                Debug.Log("MUL = Multi User Data Save !!! -------------- 15");
                GameOver(GameOverType.CAUSE_DESTORY);
            }
        }
    }

    public void GameStart()
    {
        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
            _IsMultiStart = true;

        try { ApplyControlMode(); }
        catch (System.Exception e) { Debug.LogError("[GameStart] ApplyControlMode error: " + e.Message); }

        GameInfoManager.instance._IsPause = false;
        _BackGround.SetActive(false);
        _IsGamePlaying = true;
    }

    public void ApplyControlMode()
    {
        if (_virtualJoystick == null)
            _virtualJoystick = FindObjectOfType<VirtualJoystick>(true); // inactive 포함 탐색
        bool isJoystick = LocalDatabase.instance._IsControlMode == 2 && _virtualJoystick != null;
        if (_leftBtn != null) _leftBtn.gameObject.SetActive(!isJoystick);
        if (_rightBtn != null) _rightBtn.gameObject.SetActive(!isJoystick);
        if (_virtualJoystick != null) _virtualJoystick.gameObject.SetActive(isJoystick);
    }

    public void BtnReset()
    {
        if (_virtualJoystick != null)
            _virtualJoystick.ResetInfo();
        _leftBtn.ResetInfo();
        _rightBtn.ResetInfo();

        //_nleftBtn.ResetInfo();
        //_nrightBtn.ResetInfo();
    }

    float temp_Win = -1;

    public void GameSuccess()   //  게임 클리어
    {
        GameInfoManager.instance._IsPause = true;

        //  시간 사운드 종료
        _WarnSndType = TIMELECKSOUND.NONE;

        //  인터넷 연결 유무 확인
        bool temp_Isconectnetwork = ConfirmToastForNotNetwork();

        //  버튼 초기화
        BtnReset();

        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            int temp_s = -1;    //  점수
            int temp_key = -1;  //  키
            if (_IsOtherPlayerOut)
            {
                //  승리 – 기본점수(500) + (승리점수(500) + ((승리점수(500) * (연승*10/100)) ,  키 = 승리 점수의 1/100
                temp_s = (int)(100 + (500 + (500 * (UserDataManager.instance._UserInfo._WinningStreak * 0.1f))));

                //  키 보상 계산
                if (temp_Isconectnetwork)   //  인터넷 연결시
                    temp_key = (int)(temp_s * 0.01f);
                else    //  인터넷 미 연결시
                    temp_key = 0;
            }
            else
            {
                //  승리 – 기본점수(100) + (승리점수(500) + ((승리점수(500) * (연승*10/100)) ,  키 = 승리 점수의 1/100
                temp_s = (int)(100 + (500 + (500 * (UserDataManager.instance._UserInfo._WinningStreak * 0.1f))));

                //  키 보상 계산
                if (temp_Isconectnetwork)   //  인터넷 연결시
                    temp_key = (int)(temp_s * 0.01f);
                else    //  인터넷 미 연결시
                    temp_key = 0;
            }

            GameInfoManager.instance._TempMultiUserInfo._Score = temp_s;

            GameInfoManager.instance._AccumulateKeys += temp_key;   //  메인메뉴 키 추가
            GameInfoManager.instance._TempMultiUserInfo._KeyMoney += temp_key;
            _MultiOption.GetComponent<MultiPopup>()._Keyvalue = temp_key;

            GameInfoManager.instance.SetUserInfo(UserInfoType.PLAYTIME, _playtimes);    //  스테이지 클리어 플레이 시간
            UserDataManager.instance._PlayTime = _playtimes;

            _MultiOption.GetComponent<MultiPopup>()._AddKey = temp_key;
            NetworkManager.instance.RenewalUserDataForMulti(true);

            StartCoroutine(PlayGameOverSound(true));
            _ClearEffect.SetActive(true);
            _MultiOption.GetComponent<MultiPopup>().SetMultiPopupInfo(true);
            _MultiOption.SetActive(true);
            _BackGround.SetActive(true);
#if ACHIEVEMENT
            //  업적(승자의 여유)

            if (!UserDataManager.instance._UserInfo.achievement_achi_13_5)
            {
                temp_Win = UserDataManager.instance._UserInfo._WinCnt + 1;
#if !UNITY_EDITOR && UNITY_ANDROID
                if (!UserDataManager.instance._UserInfo.achievement_achi_13_5 && temp_Win >= UserDataManager.instance.achievement_achi_13_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_7); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_4 && temp_Win >= UserDataManager.instance.achievement_achi_13_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_4);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_7); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_3 && temp_Win >= UserDataManager.instance.achievement_achi_13_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_3);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_7); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_2 && temp_Win >= UserDataManager.instance.achievement_achi_13_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_2);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_7); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_1 && temp_Win >= UserDataManager.instance.achievement_achi_13_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_6); }
#elif !UNITY_EDITOR && UNITY_IOS
                if (!UserDataManager.instance._UserInfo.achievement_achi_13_5 && temp_Win >= UserDataManager.instance.achievement_achi_13_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_5); AGCManager.instance.SetAchievements("margin_V"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_4 && temp_Win >= UserDataManager.instance.achievement_achi_13_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_4); AGCManager.instance.SetAchievements("margin_IV"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_3 && temp_Win >= UserDataManager.instance.achievement_achi_13_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_3); AGCManager.instance.SetAchievements("margin_III"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_2 && temp_Win >= UserDataManager.instance.achievement_achi_13_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_2); AGCManager.instance.SetAchievements("margin_II"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_13_1 && temp_Win >= UserDataManager.instance.achievement_achi_13_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.MARGIN_1); AGCManager.instance.SetAchievements("margin_I"); }
#elif UNITY_EDITOR

#endif
            }
#endif
        }
        else
        {
            //  키 보상 계산
            if (temp_Isconectnetwork)   //  인터넷 연결시
            {
                if (!UserDataManager.instance._UserInfo._LStageInfo[_StageNum]._IsClear)    //  첫 클리어 두배 키 보상
                    _KeyMoney *= 2;


                GameInfoManager.instance._TempUserKeyInfo._KeyMoney += _KeyMoney;
            }
            else    //  인터넷 미 연결시
            {
                _KeyMoney = 0;
                GameInfoManager.instance._TempUserKeyInfo._KeyMoney += 0;
            }

            GameInfoManager.instance.SetUserInfo(UserInfoType.PLAYTIME, _playtimes);    //  스테이지 클리어 플레이 시간
            GameInfoManager.instance.SetUserInfo(UserInfoType.ISCLEAR, true);   //  게임 클리어
            GameInfoManager temp_GIM = GameInfoManager.instance;
            //  스테이지 클리어
            temp_GIM._TempUserInfo._IsClear = true;
            //  점수 계산
            int temp_TotalScore = _MaxGoalScore +
                (temp_GIM._TempUserInfo._MaxCombo * 6) + (temp_GIM._TempUserInfo._ComboCnt * 4) + (temp_GIM._TempUserInfo._FeverCnt * 46) -
                (temp_GIM._TempUserInfo._ConsumeOilCnt * 2) - ((int)temp_GIM._TempUserInfo._PlayTime * 9) - (temp_GIM._TempUserInfo._CrashCnt * 5);
            _ClearPopup.SkillUnLockToStage(_StageNum);
            //_ClearPopup.SetClearInfo(temp_TotalScore);
            temp_GIM.SetUserInfo(UserInfoType.SCORE, temp_TotalScore);
            GameInfoManager.instance._AccumulateKeys += _KeyMoney;   //  메인메뉴 키 추가
            _ClearOption.GetComponent<ClearPopup>()._AddKey = _KeyMoney;
            NetworkManager.instance.EenewalUserData();  //  데이터 갱신
            StartCoroutine(PlayGameOverSound(true));
            _ClearEffect.SetActive(true);
//#if ACHIEVEMENT
//            //  업적 (뛰어난 추격자)

//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_5)
//            {
//#if !UNITY_EDITOR && UNITY_ANDROID
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_1 && _StageNum == 20) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_3); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_2 && _StageNum == 40) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_2);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_4); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_3 && _StageNum == 60) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_3);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_4); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_4 && _StageNum == 80) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_4); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_5 && _StageNum == 100) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_4); }
//#elif !UNITY_EDITOR && UNITY_IOS
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_1 && _StageNum == 20) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_1); AGCManager.instance.SetAchievements("outstandingchaser_V"); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_2 && _StageNum == 40) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_2); AGCManager.instance.SetAchievements("outstandingchaser_IV"); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_3 && _StageNum == 60) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_3); AGCManager.instance.SetAchievements("outstandingchaser_III"); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_4 && _StageNum == 80) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_4); AGCManager.instance.SetAchievements("outstandingchaser_II"); }
//            if (!UserDataManager.instance._UserInfo.achievement_achi_05_5 && _StageNum == 100) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.OUTSTANDING_CHASER_5); AGCManager.instance.SetAchievements("outstandingchaser_I"); }
//#elif UNITY_EDITOR

//#endif
//            }
//#endif

//#if ACHIEVEMENT
//            //  업적(운전의 달인)
//            if (!UserDataManager.instance._UserInfo.achievement_achi_02_5)
//            {
//                if (UserDataManager.instance._UserInfo._LStageInfo[temp_GIM._TempUserInfo._Stage - 1]._MaxScore < temp_GIM._TempUserInfo._Score)
//                {
//                    int temp_inta = temp_GIM._TempUserInfo._Score - UserDataManager.instance._UserInfo._LStageInfo[temp_GIM._TempUserInfo._Stage - 1]._MaxScore; //  얼마나 늘었나
//                    UserDataManager.instance._UserInfo._LStageInfo[temp_GIM._TempUserInfo._Stage - 1]._MaxScore = temp_GIM._TempUserInfo._Score; //  해당 스테이지 최고 점수를 갱신
//                    temp_inta += UserDataManager.instance._UserInfo._TotalScore;

//#if !UNITY_EDITOR && UNITY_ANDROID
//                    if (!UserDataManager.instance._UserInfo.achievement_achi_02_5 && temp_inta >= UserDataManager.instance.achievement_achi_02_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_4 && temp_inta >= UserDataManager.instance.achievement_achi_02_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_3 && temp_inta >= UserDataManager.instance.achievement_achi_02_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_2 && temp_inta >= UserDataManager.instance.achievement_achi_02_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_1 && temp_inta >= UserDataManager.instance.achievement_achi_02_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i); }
//#elif !UNITY_EDITOR && UNITY_IOS
//                    if (!UserDataManager.instance._UserInfo.achievement_achi_02_5 && temp_inta >= UserDataManager.instance.achievement_achi_02_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_5); AGCManager.instance.SetAchievements("drivemaster_V"); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_4 && temp_inta >= UserDataManager.instance.achievement_achi_02_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_4); AGCManager.instance.SetAchievements("drivemaster_IV"); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_3 && temp_inta >= UserDataManager.instance.achievement_achi_02_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_3); AGCManager.instance.SetAchievements("drivemaster_III"); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_2 && temp_inta >= UserDataManager.instance.achievement_achi_02_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_2); AGCManager.instance.SetAchievements("drivemaster_II"); }
//                    else if (!UserDataManager.instance._UserInfo.achievement_achi_02_1 && temp_inta >= UserDataManager.instance.achievement_achi_02_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.DRIVER_MASTER_1); AGCManager.instance.SetAchievements("drivemaster_I"); }
//#elif UNITY_EDITOR

//#endif
//                }
//#endif
        }

        _ClearOption.SetActive(true);
        _BackGround.SetActive(true);
    }

    //public UILabel _InfinityMile;
    //public UILabel _InfinityRankMax;
    //public UILabel _InfinityRankCur;
    //private List<RANK_INFO> _rankInfo = new List<RANK_INFO>();

    public void SetInfinityInfo()
    {
        //  마일 체크 및 정렬
        _InfinityOption.GetComponent<InfinityPopup>().SetMileTxt_PosSetting(string.Format("{0}", infinitytemp.ToString("N1")), infinitytemp);

        //  키 셋팅
        _InfinityOption.GetComponent<InfinityPopup>().SetKeyTxt(string.Format("{0}", 99));


        ///////////////////////////////////////////////////         랭킹 모드         /////////////////////////////////////////////////////////////////////
        //_InfinityMile.text = string.Format("{0:#,###} miles", infinitytemp.ToString("N2"));
        ////_InfinityMile.text = infinitytemp.ToString("N2");

        //_rankInfo.Clear();
        //Dictionary<string, float> data = GameInfoManager.instance.GetRankData();

        //IEnumerator it = data.Keys.GetEnumerator();
        //while (it.MoveNext())
        //{
        //    RANK_INFO info = new RANK_INFO();
        //    info._name = (string)it.Current;
        //    info._score = data[info._name];
        //    _rankInfo.Add(info);
        //}

        ////점수 소팅
        //_rankInfo.Sort(new SortRankScore());

        //if (_rankInfo.Count <= 0)
        //{
        //    _InfinityRankCur.text = "1 / 1";
        //    return;
        //}
        //int temp_rank = 0;
        ////랭크 맥임
        //for (int idx = 0; idx < _rankInfo.Count; idx++)
        //{
        //    if (infinitytemp > _rankInfo[idx]._score)
        //    {
        //        temp_rank = _rankInfo.Count + 1;
        //        GameInfoManager.instance.temp_Ranking = (idx + 1);
        //        _InfinityRankCur.text = string.Format("{0:#,###} / {1:#,###}", (idx + 1).ToString(), temp_rank);
        //        break;
        //    }

        //    temp_rank = _rankInfo.Count + 1;
        //    GameInfoManager.instance.temp_Ranking = temp_rank;
        //    _InfinityRankCur.text = string.Format("{0:#,###} / {1:#,###}", temp_rank, temp_rank);
        //}
    }

    public UILabel _MultiResultUI;
    int temp_FailCnt = -1;

    public void GameFail(UserInfoType type)  //  게임 실패
    {
        //NoticePopup.instance.ADsPause = "Test";
        GameInfoManager.instance._IsPause = true;

        bool temp_Isconectnetwork = ConfirmToastForNotNetwork();    //  인터넷 연결 유무 확인

        //  시간 사운드 종료
        _WarnSndType = TIMELECKSOUND.NONE;

        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            //  패배 점수 계산
            int temp_s = 10;
            temp_s = 100 + (50 + (50 * (int)(UserDataManager.instance._UserInfo._LosingStreak * 0.1f)));
            if (temp_s <= 50) temp_s = 50;

            GameInfoManager.instance._TempMultiUserInfo._Score = temp_s;

            _MultiOption.GetComponent<MultiPopup>()._Keyvalue = 0;
            _MultiOption.GetComponent<MultiPopup>().SetMultiPopupInfo(false);

            GameInfoManager.instance.SetUserInfo(UserInfoType.PLAYTIME, _playtimes);    //  스테이지 클리어 플레이 시간
            UserDataManager.instance._PlayTime = _playtimes;
            NetworkManager.instance.RenewalUserDataForMulti(false);
            StartCoroutine(PlayGameOverSound(false));
            _MultiOption.SetActive(true);
            GameInfoManager.instance._IsPause = true;
            _BackGround.SetActive(true);
        }
        else if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
        {
            //  키 계산
            int temp_KeyCnt = -1;
            if (temp_Isconectnetwork)   //  인터넷 연결시
                temp_KeyCnt = (int)(infinitytemp * 0.015f);
            else    //  인터넷 미 연결시
                temp_KeyCnt = 0;

            GameInfoManager.instance._AccumulateKeys += temp_KeyCnt;   //  메인메뉴 키 추가
            GameInfoManager.instance._TempUserInfiInfo._KeyValue = temp_KeyCnt;// + _KeyMoney;
            _InfinityOption.GetComponent<InfinityPopup>()._KeyValue = temp_KeyCnt;
            _InfinityOption.GetComponent<InfinityPopup>()._AddKey = temp_KeyCnt;

            SetInfinityInfo();

            UserDataManager.instance._PlayTime = _playtimes;

            //  점수 저장
            GameInfoManager.instance.SetUserInfo(UserInfoType.PLAYTIME, _playtimes);    //  스테이지 클리어 플레이 시간
            GameInfoManager.instance._TempUserInfiInfo._IsSaved = true;
            //_InfinityMile.text = string.Format("{0:#,###} miles", infinitytemp.ToString("N2"));
            GameInfoManager.instance._TempUserInfiInfo._Miles = infinitytemp;

            NetworkManager.instance.RenewalUserDataForInfinity();

            //  다시 무한모드 맵 생성하기
            InfiniteMapGenerator();

            StartCoroutine(PlayGameOverSound(true));
            _ClearEffect.SetActive(true);
            _InfinityOption.SetActive(true);
            _BackGround.SetActive(true);
        }
        else
        {
            GameInfoManager.instance.SetUserInfo(UserInfoType.PLAYTIME, _playtimes);    //  스테이지 클리어 플레이 시간
            GameInfoManager.instance.SetUserInfo(UserInfoType.ISCLEAR, false);  //  게임 실패 저장
            GameInfoManager.instance.SetUserInfo(type, true);   //  게임 실패 원인 저장

            NetworkManager.instance.EenewalUserData();  //  데이터 갱신

            StartCoroutine(PlayGameOverSound(false));
#if ACHIEVEMENT
            //  업적 (끈기있는 도전자)

            if (!UserDataManager.instance._UserInfo.achievement_achi_10_5)
            {
                temp_FailCnt = UserDataManager.instance._UserInfo._FailStageCnt + 1;
#if !UNITY_EDITOR && UNITY_ANDROID
                if (!UserDataManager.instance._UserInfo.achievement_achi_10_5 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____v); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_4 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____iv); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_3 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____iii); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_2 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____ii); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_1 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement____i_2); }
#elif !UNITY_EDITOR && UNITY_IOS
                if (!UserDataManager.instance._UserInfo.achievement_achi_10_5 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_5); AGCManager.instance.SetAchievements("challenger_V"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_4 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_4); AGCManager.instance.SetAchievements("challenger_IV"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_3 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_3); AGCManager.instance.SetAchievements("challenger_III"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_2 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_2); AGCManager.instance.SetAchievements("challenger_II"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_10_1 && temp_FailCnt >= UserDataManager.instance.achievement_achi_10_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.CHALLENGER_1); AGCManager.instance.SetAchievements("challenger_I"); }
#elif UNITY_EDITOR

#endif
            }
#endif
            _FailOption.SetActive(true);
            _BackGround.SetActive(true);
        }
    }

    public void GameStop()
    {
        _IsGamePlaying = false;
        GameInfoManager.instance._IsPause = true;
        //Time.timeScale = 0.0f;
        _IsGameStop = true;
    }

    public void TempGameResume()
    {
        _IsGamePlaying = true;
        Time.timeScale = 1.0f;
        _IsGameStop = false;
        GameInfoManager.instance._IsPause = false;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Main");
    }

    public void Exit()
    {
        Application.Quit();
    }



    //public bool _IsSliping = false;

    public GameObject _PopupObject = null;

    //  Pause Option
    public void OnPause()
    {
        _WarnSndType = TIMELECKSOUND.NONE;

        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            _PopupObject = _MultiPauseOption;

            AndroidEscape.instance.CState = CurrentState.INGAME_POPUP;

            //if (_PlayerAI._IsDie)
            //    return;

            ////  그냥 나가기?
            //MultiplayerController.instance.LeaveRoom();
            //SceneManager.LoadScene("Main");

            ////  나가면 패배 

            //////////////////////////////////////////////////

            //  정말 나갈꺼냐? 
            //  나가면 진다 팝업!

            GameDataManager.instance.SetTextLanguage(_MultiPauseOption.GetComponent<PausePopup>()._MultiPauseTxt, 709);

            _MultiPauseOption.SetActive(true);
            //GameInfoManager.instance._IsPause = true;
            _BackGround.SetActive(true);
        }
        else
        {
            _PopupObject = _PauseOption;

            if (_IsClearDirection)
                return;

            if (!_IsGamePlaying && !_IsEnablePause)
                return;

            if (_PlayerAI._IsDie)
                return;

            if (_PlayerAI.GetCurState() == AI_Base.AISTATE.SLIP)
                return;

            AndroidEscape.instance.CState = CurrentState.INGAME_POPUP;

            BtnReset();

            _IsGamePlaying = false;
            GameInfoManager.instance._IsPause = true;
            //Time.timeScale = 0.0f;
            _IsGameStop = true;

            _PauseOption.SetActive(true);
            _BackGround.SetActive(true);
            //_Loadmove._IsStop = true;
        }
    }

    public void OnMissionPanel()
    {
        _GearObj.SetActive(false);
        _OilObj.SetActive(false);
        _TimeObj.SetActive(false);

        _BackGround.SetActive(false);

        Transform temp_GearTrans = _GearObj.transform;
        Transform temp_OilTrans = _OilObj.transform;
        Transform temp_TimeTrans = _TimeObj.transform;


        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            _MissionPanel.SetActive(false);
            GameInfoManager.instance._IsPause = true;
            _IsGameStop = true;
            _IsGamePlaying = false;



            if (!PhotonNetwork.player.IsMasterClient)
            {
                SendTimeData();//  시간 보내기
            }

            ReadyForTheMultiPlay();

            //StartStage();
        }
        else if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
        {
            StartStage();

            //_InfiniteLogo.SetActive(true);
            //_MissionPanel.SetActive(true);
            //GameInfoManager.instance._IsPause = true;
        }
        else
        {
            switch ((StageType)_Stagetype)
            {
                case StageType.NONE: { } break;
                case StageType.S_:
                    {
                        _GearObj.SetActive(true);
                        temp_GearTrans.parent = _MPMiddlePos.transform;
                        temp_GearTrans.localPosition = Vector3.zero;
                        sb.Length = 0;
                        _GearVal.text = sb.AppendFormat("{0:#,###}", _GoalScore).ToString();
                    }
                    break;

                case StageType.S_T:
                    {
                        _GearObj.SetActive(true); _TimeObj.SetActive(true);
                        temp_GearTrans.parent = _MPLPos.transform;
                        temp_GearTrans.localPosition = Vector3.zero;
                        temp_TimeTrans.parent = _MPRPos.transform;
                        temp_TimeTrans.localPosition = Vector3.zero;

                        sb.Length = 0;
                        _GearVal.text = sb.AppendFormat("{0:#,###}", _GoalScore).ToString();

                        sb.Length = 0;
                        _TimeVal.text = sb.AppendFormat("{0}s", (int)_PlayTime).ToString();
                    }
                    break;

                case StageType.S_O:
                    {
                        _GearObj.SetActive(true); _OilObj.SetActive(true);
                        temp_GearTrans.parent = _MPLPos.transform;
                        temp_GearTrans.localPosition = Vector3.zero;
                        temp_OilTrans.parent = _MPRPos.transform;
                        temp_OilTrans.localPosition = Vector3.zero;

                        sb.Length = 0;
                        _GearVal.text = sb.AppendFormat("{0:#,###}", _GoalScore).ToString();

                        sb.Length = 0;
                        _OilVal.text = sb.AppendFormat("{0}L", _OilAmount).ToString();
                    }
                    break;

                case StageType.S_O_T:
                    {
                        _GearObj.SetActive(true); _OilObj.SetActive(true); _TimeObj.SetActive(true);
                        temp_GearTrans.parent = _MPLeftPos.transform;
                        temp_GearTrans.localPosition = Vector3.zero;
                        temp_OilTrans.parent = _MPMiddlePos.transform;
                        temp_OilTrans.localPosition = Vector3.zero;
                        temp_TimeTrans.parent = _MPRightPos.transform;
                        temp_TimeTrans.localPosition = Vector3.zero;

                        sb.Length = 0;
                        _GearVal.text = sb.AppendFormat("{0:#,###}", _GoalScore).ToString();

                        sb.Length = 0;
                        _TimeVal.text = sb.AppendFormat("{0}s", (int)_PlayTime).ToString();

                        sb.Length = 0;
                        _OilVal.text = sb.AppendFormat("{0}L", _OilAmount).ToString();
                    }
                    break;
            }

            GameDataManager.instance.SetTextLanguage(_MissionTitleTxt, 717);
            GameDataManager.instance.SetTextLanguage(_GearTxt, 718);
            GameDataManager.instance.SetTextLanguage(_OilTxt, 719);
            GameDataManager.instance.SetTextLanguage(_TimeTxt, 720);

            _MissionPanel.SetActive(true);
            GameInfoManager.instance._IsPause = true;
            _BackGround.SetActive(true);

            Debug.Log("eeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee");

            _IsGameStop = true;
            _IsGamePlaying = false;
        }

        //Time.timeScale = 0.0f;
    }

    public void Resume()
    {
        AndroidEscape.instance.CState = CurrentState.INGAME;

        //_PauseOption.SetActive(false);
        _IsGameStop = false;
        //_IsGamePlaying = true;
        Time.timeScale = 1.0f;

        _IsGamePlaying = true;

        if (_StageTime <= 5)
        {
            _WarnSndType = TIMELECKSOUND.FAST_SND;

            if (!_IsLeckSndOn)
            {
                StartCoroutine(OnTimeLeckSound());
                _IsLeckSndOn = true;
            }
        }
        else if (_StageTime <= 10)
        {
            _WarnSndType = TIMELECKSOUND.SLOW_SND;

            if (!_IsLeckSndOn)
            {
                StartCoroutine(OnTimeLeckSound());
                _IsLeckSndOn = true;
            }
        }

        //    StartCoroutine(GameStartForVoice());
    }

    bool _IsMultiStand = false;
    public GameObject _MultiStandLoading;
    public UILabel _MultiStandingCount;

    public void ReadyForTheMultiPlay()
    {
        StartCoroutine(StandingMultiPlay());
    }

    IEnumerator StandingMultiPlay()
    {
        Debug.Log("Standing Data Loading...................................................");
        _MultiStandLoading.SetActive(true);

        while (_IsMultiStand)
        {
            if (_IsMultiStand)
            {
                _MultiStandLoading.SetActive(false);
                StartStage();
                break;
            }

            yield return null;
        }
    }

    public void StartStage()
    {
        //_PauseOption.SetActive(false);
        _IsGameStop = false;
        _BackGround.SetActive(false);
        //_IsGamePlaying = true;
        Time.timeScale = 1.0f;

        if (!_IsGamePlaying)
            StartCoroutine(GameStartForVoice());    // 목소리가 끝나면 시작
    }

    //  다시하기
    public void ShowAdsReplayGame()
    {
        //  네트워크 체크해서 광고보기
        //  플레이 횟수 광고
        if (GameInfoManager.instance.ShowADsCount())
        {
            if (NetworkManager.instance.CheckNetwork())
            {
                //NetworkManager.instance.EenewalUserData();

                if (!UserDataManager.instance._UserInfo._IsNoADs)   //  광고 제거 구매하지 않음
                {
                    BtnReset();

                    //  플레이 횟수 광고
                    //ADsManager.instance.ShowPlayCountAds(ADsManager.ADsTYPE.REPLAYGAME);
                    UserDataManager.instance._UserInfo._ADsCount = 0;
                    LocalDatabase.instance.SetUserData();
                }
                else
                {
                    //  광고 제거를 구매한 사람

                    ReplayGame();   //  그냥 패스~
                }
            }
            else
            {
                //  인터넷이 연결 안되어 있음, 키는 주지 말아야 함
                ReplayGame();   //  그냥 패스~
            }
        }
        else
        {
            UserDataManager.instance._UserInfo._ADsCount++;
            LocalDatabase.instance.SetUserData();
            ReplayGame();
        }
    }

    public void ReplayGame()
    {
        BtnReset();

        GameInfoManager.instance._IsPause = true;
        _IsGameStop = true;
        _IsGamePlaying = false;

        BGMCLIP temp_clip = (BGMCLIP)Random.Range(1, SoundManager.instance._arrAudioClip.Length);
        SoundManager.instance.PlayBGM(temp_clip);

        //  플레이어 위치 초기화
        Vector3 temp_pos = new Vector3(0, 0, -2.32f);
        _PlayerTrans.position = temp_pos;

        _PlayerAI.ResetPlayer();
        _Player.SetActive(true);

        GameObject[] EnemyCars = GameObject.FindGameObjectsWithTag("Enemy");    //  적차
        for (int i = 0; i < EnemyCars.Length; i++)
            MapPoolManager.instance.Remove(EnemyCars[i].gameObject, EnemyCars[i].gameObject.name);

        GameObject[] DangerCars = GameObject.FindGameObjectsWithTag("DangerCar");   //  위험 차
        for (int i = 0; i < DangerCars.Length; i++)
            MapPoolManager.instance.Remove(DangerCars[i].transform.root.gameObject, DangerCars[i].transform.root.gameObject.name);

        GameObject[] Items = GameObject.FindGameObjectsWithTag("ITEM"); //  아이템
        for (int i = 0; i < Items.Length; i++)
            MapPoolManager.instance.Remove(Items[i].transform.root.gameObject, Items[i].transform.root.gameObject.name);

        GameObject[] Obstacles = GameObject.FindGameObjectsWithTag("Obstacle"); //  장애물
        for (int i = 0; i < Obstacles.Length; i++)
            MapPoolManager.instance.Remove(Obstacles[i].gameObject, Obstacles[i].gameObject.name);

        GameObject[] Effects = GameObject.FindGameObjectsWithTag("Effect"); //  이팩트
        for (int i = 0; i < Effects.Length; i++)
            MapPoolManager.instance.Remove(Effects[i].gameObject, Effects[i].gameObject.name);

        GameObject[] Probs = GameObject.FindGameObjectsWithTag("Prob"); //  간판
        for (int i = 0; i < Probs.Length; i++)
            MapPoolManager.instance.Remove(Probs[i].gameObject, Probs[i].gameObject.name);

        //  콤보
        FeverCombo = 0;
        ComboCnt = 0;

        //  점수
        CurGoalScore = 0;
        _ScoreGauge.fillAmount = _CurGoalScore / (float)_MaxGoalScore;

        _playtimes = 0.0f;  //  플레이시간 리셋
        _MaxFuel = _OilAmount;  //  연료

        //  오일 게이지 색
        _FuelGauge.color = Color.white;

        _CurBreakVal = 0.0f;
        _CurInvincibility = 0.0f;
        _PlayerAI.ResetSkillInfo();

        //  
        _IsTerminateCar = false;

        //
        infinitytemp = 0.0f;
        _InfinityUI.text = "0.00";

        if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
        {
            _ClearEffect.SetActive(false);

            //  인피니티맵 초기화
            GeneralIndex = 0;

            //  다시 무한모드 맵 생성하기
            //InfiniteMapGenerator();
        }
        else
        {
            //  피버취소
            //if (_IsFever)
            //    SetFever(false);

            _IsFever = false;
            _PlayerAI.SetFever(false);
            _PlayerAI.ResetPlayerSpeed();

            //  속도
            _PlayerAI.maxspeeed = _Carspeed;

            GameInfoManager.instance._AccFeverScore = 0;

            //  자원
            _CurGoalScore = 0;
            switch ((StageType)_Stagetype)
            {
                case StageType.NONE: { } break;
                case StageType.S_: { } break;
                case StageType.S_T: { _StageTime = _PlayTime; } break;
                case StageType.S_O: { _CurFuel = _OilAmount; } break;
                case StageType.S_O_T: { _StageTime = _PlayTime; _CurFuel = _OilAmount; } break;
            }

            SetScoreGaugeFillAmount();
            SetScoreLabel();
            SetFuelGaugeFillAmount();
            SetFuelLabel();
            SetStageTimerLabel();
        }

        //_playerinfoUI.SetfuelUI(_CurFuel, _MaxFuel);
        _playerskillUI.SetInvincibilityUI(CurInvincibility, MaxInvincibilityVal);

        GameInfoManager.instance._IsPause = false;
        _IsGameStop = false;

        //_PopupObject.GetComponent<PopupUI>().OffPopupAnimation();

        _IsGameOver = false;

        _FailOption.SetActive(false);
        _PlayerAI.SetIdentityRotation();
        StartStage();
    }

    //  이어하기
    public void ContinueGame()
    {
        _CurBreakVal = 0.0f;
        _CurInvincibility = 0.0f;
        _PlayerAI.ResetSkillInfo();

        BtnReset();

        Vector3 temp_pos = new Vector3(0, 0, -2.32f);
        _PlayerTrans.position = temp_pos;

        _Player.GetComponent<AI_Player>().ResetPlayer();
        _Player.SetActive(true);

        GameObject[] EnemyCars = GameObject.FindGameObjectsWithTag("Enemy");    //  적차
        for (int i = 0; i < EnemyCars.Length; i++)
        {
            Vector3 viewPos = _MainCamera.WorldToViewportPoint(EnemyCars[i].gameObject.transform.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
                MapPoolManager.instance.Remove(EnemyCars[i].gameObject, EnemyCars[i].gameObject.name);
        }

        GameObject[] DangerCars = GameObject.FindGameObjectsWithTag("DangerCar");   //  위험 차
        for (int i = 0; i < DangerCars.Length; i++)
        {
            Vector3 viewPos = _MainCamera.WorldToViewportPoint(DangerCars[i].transform.root.gameObject.transform.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
                MapPoolManager.instance.Remove(DangerCars[i].transform.root.gameObject, DangerCars[i].transform.root.gameObject.name);
        }

        GameObject[] Items = GameObject.FindGameObjectsWithTag("ITEM"); //  아이템
        for (int i = 0; i < Items.Length; i++)
        {
            Vector3 viewPos = _MainCamera.WorldToViewportPoint(Items[i].transform.root.gameObject.transform.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
                MapPoolManager.instance.Remove(Items[i].transform.root.gameObject, Items[i].transform.root.gameObject.name);
        }

        GameObject[] Obstacles = GameObject.FindGameObjectsWithTag("Obstacle"); //  장애물
        for (int i = 0; i < Obstacles.Length; i++)
        {
            Vector3 viewPos = _MainCamera.WorldToViewportPoint(Obstacles[i].transform.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
                MapPoolManager.instance.Remove(Obstacles[i].gameObject, Obstacles[i].gameObject.name);
        }

        GameObject[] Effects = GameObject.FindGameObjectsWithTag("Effect"); //  이팩트
        for (int i = 0; i < Effects.Length; i++)
        {
            Vector3 viewPos = _MainCamera.WorldToViewportPoint(Effects[i].transform.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
                MapPoolManager.instance.Remove(Effects[i].gameObject, Effects[i].gameObject.name);
        }

        //GameObject[] Probs = GameObject.FindGameObjectsWithTag("Prob"); //  이팩트
        //for (int i = 0; i < Probs.Length; i++)
        //{
        //    Vector3 viewPos = _MainCamera.WorldToViewportPoint(Probs[i].transform.position);

        //    if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
        //        MapPoolManager.instance.Remove(Probs[i].gameObject, Probs[i].gameObject.name);
        //}

        //  콤보
        FeverCombo = 0;
        ComboCnt = 0;

        _playtimes = 0.0f;  //  플레이시간 리셋

        //  자원
        float temp_percent = 100.0f - ((_CurGoalScore * 100.0f) / _MaxGoalScore);

        if (temp_percent <= 10.0f)
            temp_percent = 10.0f;

        switch ((StageType)_Stagetype)
        {
            case StageType.NONE: { } break;
            case StageType.S_: { } break;
            case StageType.S_T:
                {
                    float temp_time = _PlayTime * (temp_percent * 0.01f);
                    if (_StageTime <= temp_time)
                        _StageTime = temp_time;
                }
                break;

            case StageType.S_O:
                {
                    int temp_oil = (int)(_MaxFuel * (temp_percent * 0.01f));
                    if (_CurFuel <= temp_oil)
                        _CurFuel = temp_oil;
                }
                break;

            case StageType.S_O_T:
                {
                    float temp_time = _PlayTime * (temp_percent * 0.01f);
                    if (_StageTime <= temp_time)
                        _StageTime = temp_time;

                    int temp_oil = (int)(_MaxFuel * (temp_percent * 0.01f));
                    if (_CurFuel <= temp_oil)
                        _CurFuel = temp_oil;
                }
                break;
        }

        SetFuelGaugeFillAmount();
        SetFuelLabel();
        SetStageTimerLabel();

        //_IsGamePlaying = true;
        GameInfoManager.instance._IsPause = false;
        _IsGameStop = false;

        if (!_IsGamePlaying)
            StartCoroutine(GameStartForVoice());
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Option Function

    public void PauseStageBtn()
    {
        SceneManager.LoadScene("Main");
    }

    public void PauseResumeBtn()
    {
        _IsGameStop = false;
        _IsGamePlaying = true;
        Time.timeScale = 1.0f;
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  NextStage

    public List<GameObject> _NumbersObj;

    int temp_cur = 0;
    int temp_next = 0;
    //Vector3 temp_left = new Vector3(-700.0f, 0, 0);
    Vector3 temp_zero = new Vector3(0, 0, 0);
    Vector3 temp_right = new Vector3(700.0f, 0, 0);
    float temp_dTime = 0;
    //float temp_dTime2 = 0;

    Vector3 temp_curobjpos = new Vector3(0, 0, 0);
    Vector3 temp_nextobjpos = new Vector3(0, 0, 0);

    Vector3 temp_curobjscale = new Vector3(0, 0, 0);
    Vector3 temp_nextobscale = new Vector3(0, 0, 0);

    Transform _curTrans;
    Transform _nextTrans;

    public UIPanel _Coverpanel;
    public UILabel _LoadingTipTxt;
    public UILabel _LoadTitleTxt;
    //public void ChangeNextStage(int curstage, int nextstage)
    //{
    //    //  플레이 횟수 광고
    //    if (GameInfoManager.instance.ShowADsCount())
    //    {
    //        //UnityADsHelper.instance.ShowSkipedAd(UnityADsHelper.ADsTYPE.PLAYCNT);
    //        ADsManager.instance.ShowNormalAds(ADsManager.ADsTYPE.PLAYCNT);
    //        GameInfoManager.instance._ADsCount = 0;
    //    }
    //    else
    //        GameInfoManager.instance._ADsCount++;

    //    temp_cur = curstage;
    //    temp_next = nextstage;

    //    _curTrans = _NumbersObj[temp_cur].transform;
    //    _curTrans.localPosition = temp_zero;
    //    _NumbersObj[temp_cur].SetActive(true);

    //    _nextTrans = _NumbersObj[temp_next].transform;
    //    _nextTrans.localPosition = temp_right;
    //    _NumbersObj[temp_next].SetActive(true);

    //    StartCoroutine(OnAnimationLoding());
    //}

    public void StartLoading(int curstage, int nextstage)
    {
        if (NetworkManager.instance.CheckNetwork())
        {
            if (!UserDataManager.instance._UserInfo._IsNoADs)   //  광고 제거 구매하지 않음
            {
                //  플레이 횟수 광고
                if (GameInfoManager.instance.ShowADsCount())
                {
                    //ADsManager.instance.ShowPlayCountAds(ADsManager.ADsTYPE.PLAYCNT);
                    UserDataManager.instance._UserInfo._ADsCount = 0;
                    LocalDatabase.instance.SetUserData();
                }
                else
                {
                    UserDataManager.instance._UserInfo._ADsCount++;
                    LocalDatabase.instance.SetUserData();
                }
            }

            //NetworkManager.instance.EenewalUserData();
        }
        //else
        //{
        //    NoticePopup.instance._NetworkType = NoticePopup.NETCHECK_TYPE.SAVEDATA;
        //    NoticePopup.instance.NetworkChecker = "Please check your network connection.";
        //}

        temp_cur = curstage;
        temp_next = nextstage;

        _curTrans = _NumbersObj[temp_cur].transform;
        _curTrans.localPosition = temp_zero;
        _NumbersObj[temp_cur].SetActive(true);

        _nextTrans = _NumbersObj[temp_next].transform;
        _nextTrans.localPosition = temp_right;
        _NumbersObj[temp_next].SetActive(true);

        //  로딩팁 수정
        int temp_num = Random.Range(600, 629);
        GameDataManager.instance.SetTextLanguage(_LoadingTipTxt, temp_num);
        GameDataManager.instance.SetTextLanguage(_LoadTitleTxt, 12);

        //int temp_num = Random.Range(0, GameDataManager.instance._LoadingTipData.Count);
        //_LoadingTipTxt.text = GameDataManager.instance._LoadingTipData[temp_num]._texteng;

        _Coverpanel.gameObject.SetActive(true);
        _IsGamePlaying = false;
        Time.timeScale = 1.0f;

        StartCoroutine(OnAnimationLoding());
    }

    IEnumerator OnAnimationLoding()
    {
        float temp_al = 0.0f;

        while (true)
        {
            temp_al += Time.smoothDeltaTime * 8.0f;
            _Coverpanel.alpha = temp_al;

            if (temp_al >= 1.0f)
                break;

            yield return null;
        }

        yield return new WaitForSeconds(1.0f);

        float temp_spd = 1;
        float temp_curscale = 1.0f;
        float temp_nextscale = 0.2f;

        temp_curobjscale = new Vector3(0.5f, 0.5f, 0.5f);
        temp_nextobscale = new Vector3(0.5f, 0.5f, 0.5f);

        _curTrans.localScale = temp_curobjscale;
        _nextTrans.localScale = temp_nextobscale;

        while (true)
        {
            temp_spd *= 1.05f;
            temp_dTime = Time.smoothDeltaTime * 1000.0f * temp_spd;

            temp_curscale = Mathf.Lerp(temp_curscale, 0.5f, 0.05f);
            temp_nextscale = Mathf.Lerp(temp_nextscale, 1.0f, 0.05f);

            temp_curobjpos = _curTrans.localPosition;
            temp_curobjpos.x -= temp_dTime;

            temp_nextobjpos = _nextTrans.localPosition;
            temp_nextobjpos.x -= temp_dTime;

            temp_curobjscale.x = temp_curscale;
            temp_curobjscale.y = temp_curscale;
            temp_curobjscale.z = temp_curscale;

            temp_nextobscale.x = temp_nextscale;
            temp_nextobscale.y = temp_nextscale;
            temp_nextobscale.z = temp_nextscale;

            _curTrans.localScale = temp_curobjscale;
            _nextTrans.localScale = temp_nextobscale;

            if (temp_curobjpos.x <= -700)
            {
                temp_curobjpos.x = -700;
                _curTrans.localPosition = temp_curobjpos;
            }

            if (temp_nextobjpos.x <= 0)
            {
                temp_nextobjpos.x = 0;
                _nextTrans.localPosition = temp_nextobjpos;
            }

            if (temp_curobjpos.x == -700 && temp_nextobjpos.x == 0)
            {
                _curTrans.localScale = Vector3.zero;
                _nextTrans.localScale = Vector3.one;

                Debug.Log("로딩 시작");
                StartNextGame();
                break;
            }

            _curTrans.localPosition = temp_curobjpos;
            _nextTrans.localPosition = temp_nextobjpos;

            yield return null;
        }
    }

    public UISprite slider;
    //public UILabel _text;
    WaitForSeconds _wait = new WaitForSeconds(1.0f);

    void StartNextGame()
    {
        _IsGameOver = false;

        BtnReset();

        _ClearOption.SetActive(false);
        _BackGround.SetActive(false);

        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        //  튜토리얼을 보여줄게 남아있다면
        int temp_nextStageNum = GameInfoManager.instance._mCurStage + 1;

        if (temp_nextStageNum == 1)
        {
            if (LocalDatabase.instance._IsOnTutorialBasic == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialBasic = 2;
                //Application.LoadLevelAdditive("TutorialBasic");
                SceneManager.LoadScene("TutorialBasic", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else if (temp_nextStageNum == 5)
        {
            if (LocalDatabase.instance._IsOnTutorialSkill == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialSkill = 2;
                //Application.LoadLevelAdditive("TutorialSkill");
                SceneManager.LoadScene("TutorialSkill", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else if (temp_nextStageNum == 10)
        {
            if (LocalDatabase.instance._IsOnTutorialRestore == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialRestore = 2;
                //Application.LoadLevelAdditive("TutorialRestore");
                SceneManager.LoadScene("TutorialRestore", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else
            GameInfoManager.instance._IsTutorialShow = true;

        while (true)
        {
            if (GameInfoManager.instance._IsTutorialShow)
            {
                GameInfoManager.instance._IsTutorialShow = false;
                break;
            }

            yield return null;
        }

        GameInfoManager.instance._mCurStage = temp_next;
        slider.fillAmount = 0.0f;
        yield return _wait;
        AsyncOperation async = SceneManager.LoadSceneAsync("NewInGame");
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            float temp_progress = async.progress;

            slider.fillAmount = temp_progress;
            //int temp_persent = (int)(temp_progress * 100);

            if (temp_progress == 0.9f)
            {
                slider.fillAmount = 1.0f;
                yield return _wait;
                async.allowSceneActivation = true;
            }

            yield return true;
        }

        yield return _wait;
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  로컬 랭킹

    //public UIInput _name;
    ////public GameObject _RankUI;
    //public UILabel _Note;
    //bool _IsPerfect = false;

    //public void SetRank(string param)
    //{
    //    _Note.gameObject.SetActive(false);

    //    if (string.IsNullOrEmpty(_name.value))  //  빈칸이면 저장 없이 그냥 메뉴로 감.
    //    {
    //        GameInfoManager.instance.temp_Ranking = -1;
    //        GameInfoManager.instance._IsPause = false;
    //        //_RankUI.SetActive(false);
    //        SceneManager.LoadScene("Main");
    //    }
    //    else    //  이름이 있으면 확인
    //    {
    //        if (GetStrlen(_name.value) > 18)
    //        {
    //            _Note.text = "[ff3a3a]너무 깁니다.";
    //            _Note.gameObject.SetActive(true);
    //            _IsPerfect = false;
    //        }

    //        if (!_IsPerfect)
    //            return;

    //        if (GameInfoManager.instance.OverlappingCheck(_name.value)) //  중복인가?
    //        {
    //            _Note.text = "perform a check for overlapping Identification.";
    //            _Note.gameObject.SetActive(true);
    //        }
    //        else    //  중복이 아닌가?
    //        {
    //            GameInfoManager.instance.RecordRank(_name.value, infinitytemp);
    //            GameInfoManager.instance._IsPause = false;
    //            infinitytemp = 0;
    //            //_RankUI.SetActive(false);
    //            SceneManager.LoadScene("Main");
    //        }
    //    }
    //}

    //public void PerChecker()
    //{
    //    if (string.IsNullOrEmpty(_name.value))
    //    {
    //        _Note.text = "[ff3a3a]입력을 안하면 랭킹에 등록이 안됩니다.";
    //        _Note.gameObject.SetActive(true);
    //        _IsPerfect = false;
    //    }

    //    if (GetStrlen(_name.value) > 18)
    //    {
    //        _Note.text = "[ff3a3a]너무 깁니다.";
    //        _Note.gameObject.SetActive(true);
    //        _IsPerfect = false;
    //    }

    //    else if (GameInfoManager.instance.OverlappingCheck(_name.value)) //  중복인가?
    //    {
    //        _Note.text = "[ff3a3a]중복입니다.";
    //        _Note.gameObject.SetActive(true);
    //        _IsPerfect = false;
    //    }
    //    else    //  중복이 아닌가?
    //    {
    //        _Note.text = "[259fff]사용가능합니다.";
    //        _Note.gameObject.SetActive(true);
    //        _IsPerfect = true;
    //    }
    //}

    public static int GetStrlen(string values)
    {
        char[] obj = values.ToCharArray();
        int cnt = 0;
        for (int i = 0; i < obj.Length; i++)
        {
            byte bt = (byte)((obj[i] & 0xff00) >> 8);
            if (bt == 0)    // alphbet 
                cnt += 1;
            else            // 한글
                cnt += 2;
        }

        return cnt;
    }


    void TestTexture()
    {
        //Texture[] texts = GameObject.FindObjectsOfTypeIncludingAssets(typeof(Texture)) as Texture[];
        Texture[] texts = Resources.FindObjectsOfTypeAll(typeof(Texture)) as Texture[];
        Debug.Log("-----------------------------------------------");
        string strBig = "(Big)";

        int nCount = 0;
        uint nSumMem = 0;
        foreach (Texture text in texts)
        {
            //int nSize = Profiler.GetRuntimeMemorySize(text);
            long nSize = Profiler.GetRuntimeMemorySizeLong(text);

#if UNITY_EDITOR
            if (nSize > (32 * 1024 * 1024))
#else
                if ( nSize > (10 * 1024 * 1024 ))
#endif
                strBig = "- (Big)";
            else
                strBig = "";

            nSumMem += (uint)nSize;

            Debug.Log("[" + nCount.ToString() + "] " + text.name.ToString() + " -> " + sizeToString((uint)nSize) + " (" + nSize.ToString() + ") " + strBig);
            nCount++;
        }

        Debug.Log("Sum (" + nCount.ToString() + ") -> " + sizeToString(nSumMem) + "(" + nSumMem.ToString() + ")");
        Debug.Log("-----------------------------------------------");
        //            yield return new WaitForSeconds(1.0f);
    }

    string sizeToString(uint size)
    {
        if (size == 0) return (size.ToString() + "B");

        uint kb = (uint)((double)size / 1024.0f);
        if (kb == 0) return (size.ToString() + "B");

        uint mb = (uint)((double)kb / 1024.0f);
        if (mb == 0) return (kb.ToString() + "KB");

        uint gb = (uint)((double)mb / 1024.0f);
        if (gb == 0) return (mb.ToString() + "MB");

        uint tb = (uint)((double)gb / 1024.0f);
        if (tb == 0) return (gb.ToString() + "GB");

        return (tb.ToString() + "TB");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // 멀티플레이에 필요한 것들
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public GameObject opponentPrefab;
    private bool _multiplayerReady;
    private string _myParticipantId;
    //private Vector2 _startingPoint = new Vector2(0.09675431f, -1.752321f);
    //private float _startingPointYOffset = 0.2f;
    //private Dictionary<string, OpponentCarController> _opponentScripts;
    private float _nextBroadcastTime = 0;
    private AI_MultiCar _MultiCar;
    //private Transform _MultiCarTrans;
    public bool _IsRoomMaster = false;

    //public UILabel RoomChar;

    //  Photon MultiPlay
    public void SetupMultiplayerGame()
    {
        Vector3 LefttPoint = new Vector3(-1.25f, 0, 0);
        Vector3 RightPoint = new Vector3(1.25f, 0, 0);

        if (PhotonNetwork.player.IsMasterClient)
        {
            _MultiMapIndex = GameInfoManager.instance._MultiMapIndexMine;
            _Player.transform.localPosition = LefttPoint;
            opponentPrefab.SetActive(true);
            _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
            RightPoint.z = -0.5f;
            _MultiCar.Init(RightPoint);
            //_MultiCarTrans = _MultiCar.gameObject.transform;

            //  서버 타이머 만들기
            ExitGames.Client.Photon.Hashtable ht = new ExitGames.Client.Photon.Hashtable { { "StartTime", PhotonNetwork.time } };
            PhotonNetwork.room.SetCustomProperties(ht);
        }
        else
        {
            _MultiMapIndex = GameInfoManager.instance._MultiMapIndex;
            _Player.transform.localPosition = RightPoint;
            opponentPrefab.SetActive(true);
            _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
            LefttPoint.z = -0.5f;
            _MultiCar.Init(LefttPoint);
            //_MultiCarTrans = _MultiCar.gameObject.transform;
        }

        _multiplayerReady = true;
        Debug.Log("MUL : GameManager_ 8");
    }

    //public void SetupMultiplayerGame()
    //{
    //    MultiplayerController.instance.Setting();
    //    //MultiplayerController.instance.updateListener = this;
    //    Vector3 LefttPoint = new Vector3(-1.25f, 0, 0);
    //    Vector3 RightPoint = new Vector3(1.25f, 0, 0);
    //    Vector3 carStartPoint = new Vector3();
    //    _myParticipantId = MultiplayerController.instance.GetMyParticipantId(); //  로컬 플레이어 ID 가져옴
    //    List<Participant> allPlayers = MultiplayerController.instance.GetAllPlayers();  //  멀티 플레이어 컨트롤러에서 정렬 된 참가자 목록을 가져와서 반복 할 수 있다.
    //    for (int i = 0; i < allPlayers.Count; i++)
    //    {
    //        string nextParticipantId = allPlayers[i].ParticipantId;
    //        //Vector3 carStartPoint = new Vector3(_startingPoint.x, _startingPoint.y + (i * _startingPointYOffset), 0);

    //        if (nextParticipantId == _myParticipantId) //   내차 설정하기
    //        {
    //            if (GameInfoManager.instance._IsMaster)
    //                _Player.transform.localPosition = LefttPoint;
    //            else
    //                _Player.transform.localPosition = RightPoint;
    //        }
    //        else    //  상대차 설정하기
    //        {
    //            //GameObject opponentCar;

    //            //if (GameInfoManager.instance._IsMaster)
    //            //{
    //            //    opponentCar = (Instantiate(opponentPrefab, RightPoint, Quaternion.identity) as GameObject);
    //            //    _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
    //            //    _MultiCar.Init(RightPoint);
    //            //    _MultiCarTrans = _MultiCar.gameObject.transform;
    //            //}
    //            //else
    //            //{
    //            //    opponentCar = (Instantiate(opponentPrefab, LefttPoint, Quaternion.identity) as GameObject);
    //            //    _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
    //            //    _MultiCar.Init(LefttPoint);
    //            //    _MultiCarTrans = _MultiCar.gameObject.transform;
    //            //}


    //            if (GameInfoManager.instance._IsMaster)
    //            {
    //                opponentPrefab.SetActive(true);
    //                _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
    //                _MultiCar.Init(RightPoint);
    //                _MultiCarTrans = _MultiCar.gameObject.transform;
    //            }
    //            else
    //            {
    //                opponentPrefab.SetActive(true);
    //                _MultiCar = opponentPrefab.GetComponent<AI_MultiCar>();
    //                _MultiCar.Init(LefttPoint);
    //                _MultiCarTrans = _MultiCar.gameObject.transform;
    //            }
    //        }
    //    }

    //    //if (GameInfoManager.instance._IsMaster)
    //    //    RoomChar.text = "Master";
    //    //else
    //    //    RoomChar.text = "Slave";

    //    _multiplayerReady = true;
    //    Debug.Log("MUL : GameManager_ 8");
    //}

    //  데이터 받기
    public void UpdateReceived(string senderId, float posX, float posY, float velX, float velY, float rotZ)
    {
        if (_multiplayerReady)
        {

        }
    }

    //  상대차와 내차 위치 비교 
    float temp_dist = 0;
    float temp_LostingTime = 0;
    bool _IsUpdateStart = false;
    //  포톤용
    public void UpdataReceived(int messageNum, float posX, float dist)
    {
        if (_multiplayerReady)
        {
            _IsUpdateStart = true;
            temp_LostingTime = 0;

            if (_MultiCar != null)
            {
                temp_dist = infinitytemp - dist; // 내 거리 - 상대 거리

                if (temp_dist < 0)
                {
                    temp_dist = Mathf.Abs(temp_dist);
                    _MultiCar.SetCarInformation(messageNum, posX, temp_dist);
                }
                else if (temp_dist == 0)
                    _MultiCar.SetCarInformation(messageNum, posX, 0);
                else
                {
                    temp_dist = Mathf.Abs(temp_dist);
                    _MultiCar.SetCarInformation(messageNum, posX, -temp_dist);
                }

                _EnemySlider.value = dist / _FullDistance;

                if (_EnemySlider.value >= 1)
                {
                    Debug.Log("MUL = Multi User Data Save !!! -------------- 9");
                    Debug.Log("Game Fail!! Enemy Miles - " + dist.ToString() + "Miles");
                    //GameOver(GameOverType.CAUSE_TIME);
                }
            }
        }
    }
    //public void UpdataReceived(string senderId, int messageNum, float posX, float dist)
    //{
    //    if (_multiplayerReady)
    //    {
    //        if (_MultiCar != null)
    //        {
    //            temp_dist = infinitytemp - dist; // 내 거리 - 상대 거리
    //            //temp_dist *= 1.5f;
    //            //temp_dist *= 2.0f;

    //            if (temp_dist < 0)
    //            {
    //                temp_dist = Mathf.Abs(temp_dist);
    //                _MultiCar.SetCarInformation(messageNum, posX, temp_dist);
    //            }
    //            else if (temp_dist == 0)
    //                _MultiCar.SetCarInformation(messageNum, posX, 0);
    //            else
    //            {
    //                temp_dist = Mathf.Abs(temp_dist);
    //                _MultiCar.SetCarInformation(messageNum, posX, -temp_dist);
    //            }

    //            _EnemySlider.value = dist / _FullDistance;

    //            if (_EnemySlider.value >= 1)
    //            {
    //                Debug.Log("MUL = Multi User Data Save !!! -------------- 9");
    //                Debug.Log("Game Fail!! Enemy Miles - " + dist.ToString() + "Miles");
    //                //GameOver(GameOverType.CAUSE_TIME);
    //            }
    //        }
    //    }
    //}

    //int[] MultiMapInfo;
    public void UpdataReceived(string participantId, int[] data)
    {
        if (_multiplayerReady)
        {
            //MultiMapInfo = null;
            //MultiMapInfo = new int[data.Length];
            //MultiMapInfo = data;

            GameInfoManager.instance._IsMasterDataDownLoad = true;
            Debug.Log("UpdateReceived is Done...");
        }
    }

    bool _IsPhotonWin = false;
    public void UpdataReceived(int state)
    {
        Debug.Log("MUL = Multi User Data Save !!! -------------- 15");
        if (_IsGameStop)
            return;

        if (!_IsGamePlaying)
            return;

        if (_multiplayerReady)
        {
            if (state == 1)
            {
                _IsPhotonWin = true;
                _MultiCar.OnCarDestroy();   //  상대방 차 폭발
                GameOver(GameOverType.SUCCESS_GAME);    //  게임 승리
            }
            else
            {
                //_MultiCar.OnCarDestroy();   //  상대방 차 끝 도착
                GameOver(GameOverType.CAUSE_DESTORY);    //  게임 패배
            }

            Debug.Log("MUL = Multi User Data Save !!! -------------- 8");
        }
    }

    //  포톤용
    public void UpdataReceived(byte[] list)
    {
        Debug.Log("-------------------------------------  Multi Map Block Info !!! 1  ----------------------------------------");

        if (_multiplayerReady)
        {
            SetMultiBlockInfoList(list);
            GameInfoManager.instance._IsMasterDataDownLoad = true;
            Debug.Log("UpdateReceived is Done...");
        }
    }

    //public void UpdataReceived(string participantId, byte[] list)
    //{
    //    Debug.Log("-------------------------------------  Multi Map Block Info !!! 1  ----------------------------------------");

    //    if (_multiplayerReady)
    //    {
    //        SetMultiBlockInfoList(list);
    //        GameInfoManager.instance._IsMasterDataDownLoad = true;
    //        Debug.Log("UpdateReceived is Done...");
    //    }
    //}

    string temp_URL = "https://nv3qn10d81.execute-api.us-east-2.amazonaws.com/MLC/gettime";
    int temp_time = 4;
    IEnumerator ConfirmTimeCall(int time)
    {
        ////float temp_timer = 0.0f;
        //temp_time = 0;
        //WWW www = new WWW(temp_URL);
        //yield return www;
        //temp_time = int.Parse(www.text.Substring(4));

        //float temp_tt = Mathf.Abs(temp_time - time);
        //Debug.Log("Time Data : " + temp_time.ToString() + " Recv Time : " + time.ToString() + " Interval Time : " + temp_tt.ToString());

        //if (temp_tt > 1000)
        //{
        //    //  현재 시간을 다시 상대방에게 보냄
        //    SendTimeData();
        //    yield return null;
        //}
        //else
        //{
        //    PhotonProtocol.instance.SendStartGameDataForEach(1);
        //    //MultiplayerController.instance.SendStartGameData(1);    //  게임 시작 보내기
        //    _MultiStandLoading.SetActive(false);
        //    StartStage();   //  게임 시작
        //}

        double incTimer = PhotonNetwork.time - PhotonProtocol.instance.startTime;
        //PhotonProtocol.instance.SendCurTimeDataForEach((int)incTimer);

        if (incTimer > 1000)
        {
            //  현재 시간을 다시 상대방에게 보냄
            SendTimeData();
            yield return null;
        }
        else
        {
            PhotonProtocol.instance.SendStartGameDataForEach(1);
            //MultiplayerController.instance.SendStartGameData(1);    //  게임 시작 보내기
            _MultiStandLoading.SetActive(false);
            StartStage();   //  게임 시작
        }
    }

    WWW temp_www;

    public void SendTimeData()
    {
        //StartCoroutine(OnSendTimeData());

        Debug.Log("------------------------------------------2----------------------------------------------------");
        Debug.Log("PhotonNetwork.time : " + PhotonNetwork.time);
        Debug.Log("PhotonProtocol.instance.startTime : " + PhotonProtocol.instance.startTime);
        double incTimer = PhotonNetwork.time - PhotonProtocol.instance.startTime;
        Debug.Log("incTimer : " + incTimer);
        Debug.Log("----------------------------------------------------------------------------------------------");
        PhotonProtocol.instance.SendCurTimeDataForEach(incTimer);
    }

    IEnumerator OnSendTimeData()
    {
        temp_www = new WWW(temp_URL);
        yield return temp_www;
        temp_time = int.Parse(temp_www.text.Substring(4));
        Debug.Log("Sending Time Data : " + temp_time.ToString() + "..............................");

        PhotonProtocol.instance.SendCurTimeDataForEach(temp_time);
        //MultiplayerController.instance.SendCurTimeData(temp_time);
    }

    //  포톤용
    public void UpdataReceivedToStanding(double time)    //  스타트 시간 맞추는 함수
    {
        //Debug.Log("Recv Current Time Data......................................");
        //if (_multiplayerReady)
        //    StartCoroutine("ConfirmTimeCall", time);    //  시간 비교

        Debug.Log("Recv Current Time Data......................................   :   " + time.ToString());
        if (_multiplayerReady)
        {
            ConfirmTimeCallForPhoton(time);
        }
    }

    public void ConfirmTimeCallForPhoton(double time)
    {
        double incTimer = PhotonNetwork.time - PhotonProtocol.instance.startTime;
        Debug.Log("----------------------------------------------3------------------------------------------------");
        Debug.Log("PhotonNetwork.time : " + PhotonNetwork.time);
        Debug.Log("PhotonProtocol.instance.startTime : " + PhotonProtocol.instance.startTime);
        float temp_time = Mathf.Abs((float)(incTimer - time));
        Debug.Log("temp_time : " + temp_time);
        Debug.Log("----------------------------------------------------------------------------------------------");
        if (temp_time > 2)
        {
            SendTimeData(); //  현재 시간을 다시 상대방에게 보냄
        }
        else
        {
            PhotonProtocol.instance.SendStartGameDataForEach(1);
            _MultiStandLoading.SetActive(false);
            StartStage();   //  게임 시작
        }
    }

    //  포톤용
    public void UpdateRecvToStartGame(int state)
    {
        Debug.Log("Recv StartGame Data....................................");
        if (_multiplayerReady)
        {
            _MultiStandLoading.SetActive(false);
            StartStage();   //  게임 시작
        }
    }

    //public void UpdateRecvToStartGame(string participantid, int state)
    //{
    //    Debug.Log("Recv StartGame Data....................................");
    //    if (_multiplayerReady)
    //    {
    //        _MultiStandLoading.SetActive(false);
    //        StartStage();   //  게임 시작
    //    }
    //}


    void CheckForTimeOuts()
    {
        // We can skip anybody who's finished.
        if (_MultiCar._LastUpdateTime < Time.time - timeOutThreshold)
            GameOver(GameOverType.SUCCESS_GAME);    //  게임 성공
    }

    bool _IsApplicationpause = false;
    long _APuaseTime = 0;

    private void OnApplicationPause(bool pause)
    {
        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)   //  멀티 일때만
        {
            if (pause)
            {
                Debug.Log("--- pause true ---");

                System.DateTime temp_time = System.DateTime.Now;
                _APuaseTime = temp_time.Ticks;
                _IsApplicationpause = true;
            }
            else
            {
                Debug.Log("--- pause false ---");

                if (_IsApplicationpause)
                {
                    Debug.Log("--- pause false 1---");
                    _IsApplicationpause = false;
                }

                long temp = System.DateTime.Now.Ticks - 75000000;

                Debug.Log("--- _APuaseTiem : " + _APuaseTime.ToString() + " --- Tmep : " + temp.ToString());

                if (_APuaseTime < temp)
                {
                    Debug.Log("--- pause false 2---");
                    PhotonProtocol.instance.LeaveRoom();
                    //MultiplayerController.instance.LeaveRoom();
                    SceneManager.LoadScene("Main");
                }
            }
        }
        else        //  스테이지 모드와 무한 모드일때
        {
            if (!pause)
            {
                _WarnSndType = TIMELECKSOUND.NONE;

                _PopupObject = _PauseOption;

                if (!_IsGamePlaying && !_IsEnablePause)
                    return;

                if (_PlayerAI._IsDie)
                    return;

                if (_PlayerAI.GetCurState() == AI_Base.AISTATE.SLIP)
                    return;

                AndroidEscape.instance.CState = CurrentState.INGAME_POPUP;

                BtnReset();

                _IsGamePlaying = false;
                GameInfoManager.instance._IsPause = true;
                //Time.timeScale = 0.0f;
                _IsGameStop = true;

                _PauseOption.SetActive(true);
                _BackGround.SetActive(true);
                //_Loadmove._IsStop = true;
            }
        }
    }

    public void GameResultForSaveGame(SAVE_RESULT saveresult)
    {
        NoticePopup.instance.ClosePopupToResult();

#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance._SaveResult = SAVE_RESULT.NONE;
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif


        switch (saveresult)
        {
            case SAVE_RESULT.NONE:
                break;
            case SAVE_RESULT.STAGE_WIN:
                {

                }
                break;
            case SAVE_RESULT.STAGE_LOSE:
                {

                }
                break;
            case SAVE_RESULT.MULTI_WIN:
                {

                }
                break;
            case SAVE_RESULT.MULTI_LOSE:
                {

                }
                break;
            case SAVE_RESULT.INFINITY_WIN:
                {

                }
                break;
            default:
                break;
        }
    }

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void ShowToastPopup()
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 723);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 723);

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

    //  인터넷 유무 확인 및 광고 제거 확인
    public bool ConfirmToastForNotNetwork()
    {
        if (UserDataManager.instance._UserInfo._IsNoADs)   //  광고 제거 구매함
        {
            return true;
        }
        else
        {
            if (NetworkManager.instance.CheckNetwork())
            {
                return true;
            }
            else
            {
                StartCoroutine(ShowNotConnectNetwork());

                return false;
            }
        }
    }

    IEnumerator ShowNotConnectNetwork()
    {
        yield return new WaitForSeconds(1.0f);

        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 724);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 724);

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 2.0f;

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


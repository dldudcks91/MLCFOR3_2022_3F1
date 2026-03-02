using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if !UNITY_EDITOR && UNITY_ANDROID
using GooglePlayGames.BasicApi.Multiplayer;

#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif

using UnityEngine.SceneManagement;

public class MultiLobby : MonoSingleton<MultiLobby>
{
    public Transform _PlayerCar;
    public Transform _EnemyCar;
    public MultiLobbyEnemyCar _MLEC;
    //public GameObject _CancelBtn;
    //public UILabel _StartCount;
    public bool _IsMatchMaking = false; //  매칭중
    public GameObject _PrevBtn;
    public GameObject _OptionBtn;
    public UIPanel _ShopBtn;

    public UIPanel _player1info;
    public UIPanel _player2info;

    //  Player1
    public GameObject _PlayerInfoObj;
    public UILabel _ID;
    public UILabel _Odds;
    public UILabel _TotalPlayCnt;
    public UILabel _Win;

    public UILabel _Twinningrate;
    public UILabel _Twins;
    public UILabel _Twinningstreak;
    public UISprite _StrakTex;

    //  Player2
    public GameObject _EPlayerInfoObj;
    public UILabel _EID;
    public UILabel _EOdds;
    public UILabel _ETotalPlayCnt;
    public UILabel _EWin;

    public UILabel _ETwinningrate;
    public UILabel _ETwins;
    public UILabel _ETwinningstreak;
    public UISprite _EStrakTex;
    
    public UILabel _LoadingTipTxt;
    public UILabel _MultiTipTxt;

    LobbyCamera _LobbyCamera;
    public TitleObj _TitleObj;

    //
    public UILabel _Searchtxt;

    public GameObject _3DBtnObj;

    void OnEnable()
    {
        Init();
    }

    // Use this for initialization
    void Start ()
    {
        Init();
    }

    public override void Init()
    {
        //PhotonNetwork.logLevel = PhotonLogLevel.Informational;
        //PhotonNetwork.autoJoinLobby = false;
        //PhotonNetwork.automaticallySyncScene = true;


        //_ID.text = string.Format("{0}", MultiplayerController.instance.GetMyDisplayName());
        //_ID.text = string.Format("MultiLobby.cs 71");

#if !UNITY_EDITOR && UNITY_ANDROID
        if (Social.localUser.authenticated)
            _ID.text = string.Format("{0}", Social.localUser.userName);
        else
            _ID.text = "GUEST";
#elif !UNITY_EDITOR && UNITY_IOS
        //if (AGCManager.instance._IsLogin)
        //    _ID.text = GameCenterManager.Player.Alias;
        //else
        //    _ID.text = "GUEST";

        _ID.text = "GUEST";

        if(GameCenterManager.Player != null)
            _ID.text = GameCenterManager.Player.Alias;

#elif UNITY_EDITOR
        _ID.text = "GUEST";
#endif

        int temp_Cnt = UserDataManager.instance._UserInfo._WinningStreak;
        if (temp_Cnt == 0)
        {
            // "icon_lose" "icon_win"
            _StrakTex.spriteName = "icon_lose";
            //GameDataManager.instance.SetTextLanguage(_Twinningstreak, 7);   //  연패
            _TotalPlayCnt.text = string.Format("{0}", UserDataManager.instance._UserInfo._LosingStreak.ToString());
        }
        else
        {
            _StrakTex.spriteName = "icon_win";
            //GameDataManager.instance.SetTextLanguage(_Twinningstreak, 6);   //  연승
            _TotalPlayCnt.text = string.Format("{0}", UserDataManager.instance._UserInfo._WinningStreak.ToString());
        }

        float temp_odd = 0;
        if (UserDataManager.instance._UserInfo._WinCnt == 0 && UserDataManager.instance._UserInfo._TotalPlayCnt == 0)
            temp_odd = 0;
        else
            temp_odd = (UserDataManager.instance._UserInfo._WinCnt * 100.0f) / UserDataManager.instance._UserInfo._TotalPlayCnt;

        string temp_sodd = "";
        if (temp_odd == (int)temp_odd)
            temp_sodd = temp_odd.ToString();
        else
            temp_sodd = temp_odd.ToString("N1");

        _Odds.text = string.Format("{0:f2}", temp_sodd);

        
        _Win.text = string.Format("{0}", UserDataManager.instance._UserInfo._WinCnt.ToString());

        //_CancelBtn.SetActive(false);
        //_StartCount.gameObject.SetActive(false);
        _LobbyCamera = GetComponent<LobbyCamera>();

        //  타이틀 번역
        GameDataManager.instance.SetTextLanguage(_Twinningrate, 4);
        GameDataManager.instance.SetTextLanguage(_Twins, 5);

        GameDataManager.instance.SetTextLanguage(_ETwinningrate, 4);
        GameDataManager.instance.SetTextLanguage(_ETwins, 5);
        //GameDataManager.instance.SetTextLanguage(_ETwinningstreak, 6);  //  연승
        //GameDataManager.instance.SetTextLanguage(_ETwinningstreak, 7);  //  연패

        _EStrakTex.spriteName = "icon_lose";
        GameDataManager.instance.SetTextLanguage(_Searchtxt, 8);
    }

    public void MatchMakingInit()   //  서치 버튼 누름!
    {
        //  멀티 서치

        GameInfoManager.instance._MultiMapIndex = -1;
        GameInfoManager.instance._MultiMapIndexMine = -1;

        StartCoroutine("EnemyPlayerInfoRoll");  //  인포 돌리기
        StartCoroutine("OnSoundDrrrr"); //  또르르 사운드

        PhotonProtocol.instance.Connect();        
    }

    //void JoinedRoom()
    //{
    //    Debug.Log("Photon: Loined Room!!!@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
    //}

    public void StopMatching()
    {
        _IsDrrSnd = false;
        GameDataManager.instance.SetTextLanguage(_Searchtxt, 8);



        PhotonProtocol.instance.LeaveRoom();
        //MultiplayerController.instance.LeaveRoom();

        ResetEnemyPlayerInfo();
        //MultiplayerController.instance.StartMatchMaking();
        StopCoroutine("ConfirmToJoinedEnemy"); //  매칭 된거 확인
        StopCoroutine("EnemyPlayerInfoRoll");  //  인포 돌리기
        StopCoroutine("ReadyToStartVS");   //  매칭 후 스타트 준비
    }

    public void JoinToEnemyCar()
    {
        StartCoroutine("EnemyCarAnimation");
    }

    bool _IsCarDone = false;
    bool _IsNameDone = false;
    bool _IsOddsDone = false;
    bool _IsWinsDone = false;
    bool _IsPlaysDone = false;
    bool _IsEnemyInfoSend = false;

    IEnumerator EnemyCarAnimation()
    {
        Vector3 temp_pos = _EnemyCar.localPosition;

        while (true)
        {
            temp_pos.x -= Time.smoothDeltaTime * 10.0f;

            if (temp_pos.x <= 1.8f)
            {
                temp_pos.x = 1.8f;
                _EnemyCar.localPosition = temp_pos;
                _IsCarDone = true;
                break;
            }

            _EnemyCar.localPosition = temp_pos;

            yield return null;
        }
    }

    public void OnSearchCancel()
    {
        _IsDrrSnd = false;
        //  포톤서치중 스탑
        PhotonProtocol.instance.LeaveRoom();
        //MultiplayerController.instance.LeaveGame();
        
        //_SearchBtn.SetActive(true);
        //_LoadingObj.SetActive(false);
        //_CancelBtn.SetActive(false);
        StopMatching();
    }

    IEnumerator ReadyToStartVS()
    {
        bool _IsTemp = false;

        while (true)
        {
            if (_IsTemp)
                break;

            if (_IsEnemyInfoSend)
            {
                _3DBtnObj.GetComponent<BoxCollider>().enabled = false;
                AndroidEscape.instance.CState = CurrentState.NONE;  //  백버튼 막기

                //string _myParticipantId = MultiplayerController.instance.GetMyParticipantId();  //  로컬 플레이어 ID 가져옴
                //List<Participant> allPlayers = MultiplayerController.instance.GetAllPlayers();  //  멀티 플레이어 컨트롤러에서 정렬 된 참가자 목록을 가져와서 반복 할 수 있다.

                JoinToEnemyCar();   //   적차 이동

                while (true)
                {
                    if (_IsCarDone)
                    {
                        yield return new WaitForSeconds(0.5f);  //  이름 셋팅

                        _EID.text = string.Format("{0}", _EnemyID);

                        //for (int i = 0; i < allPlayers.Count; i++)
                        //{
                        //    string nextParticipantId = allPlayers[i].ParticipantId;

                        //    if (nextParticipantId != _myParticipantId)
                        //        _EID.text = allPlayers[i].DisplayName;
                        //}

                        _IsNameDone = true;
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#endif

                        yield return new WaitForSeconds(0.5f);  //  승률 셋팅

                        float temp_odd = 0;
                        if (_Enemywincnt == 0 && _Enemytotal == 0)
                            temp_odd = 0;
                        else
                            temp_odd = (_Enemywincnt * 100.0f) / _Enemytotal;

                        string temp_sodd = "";
                        if (temp_odd == (int)temp_odd)
                            temp_sodd = temp_odd.ToString();
                        else
                            temp_sodd = temp_odd.ToString("N1");

                        _EOdds.text = string.Format("{0:f2}", temp_sodd);
                        _IsOddsDone = true;

#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#endif

                        yield return new WaitForSeconds(0.5f);  //  이긴 횟수 셋팅

                        _EWin.text = string.Format("{0}", _Enemywincnt.ToString());
                        _IsWinsDone = true;

#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#endif

                        yield return new WaitForSeconds(0.5f);  //  연승 & 연패

                        int temp_Cnt = _Enemywinstreak;
                        if (temp_Cnt == 0)
                        {
                            _EStrakTex.spriteName = "icon_lose";
                            _ETotalPlayCnt.text = string.Format("{0}", _Enemylosestreak.ToString());
                        }
                        else
                        {
                            _EStrakTex.spriteName = "icon_win";
                            _ETotalPlayCnt.text = string.Format("{0}", _Enemywinstreak.ToString());
                        }

                        _IsPlaysDone = true;

#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_MULTIFINDDONE);
#endif
                        _IsDrrSnd = false;
                        yield return new WaitForSeconds(0.5f);  //  게임 시작

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_STARTCAR);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_STARTCAR);
#endif
                        OnStartMulti();

                        _IsTemp = true;
                        break;
                    }

                    yield return null;
                }
            }

            yield return null;
        }
    }

    IEnumerator ConfirmToJoinedEnemy()
    {
        //  서치 버튼을 캔슬 버튼으로 바꿔줌
        //_CancelBtn.SetActive(true);

        while (true)
        {
            if (_IsMatchMaking)
            {
                //  캔슬 버튼 알파 변경
                //_CancelBtn.SetActive(false);

                Debug.Log("--------------------------------------------------------------- join --------------------------------------------------------------------");

                _IsMatchMaking = false;

                Debug.Log("MUL INFO : odd - " + UserDataManager.instance._UserInfo._Odds.ToString() + "totalplaycnt - " + UserDataManager.instance._UserInfo._TotalPlayCnt.ToString() + "Wincnt - " + UserDataManager.instance._UserInfo._WinCnt);
                break;
            }

            yield return null;
        }
    }

    public void ResetEnemyPlayerInfo()
    {
        if (!_IsPlaysDone)
            _ETotalPlayCnt.text = string.Format("-");

        if (!_IsWinsDone)
            _EWin.text = string.Format("-");

        if (!_IsOddsDone)
            _EOdds.text = string.Format("-");

        if (!_IsNameDone)
            _EID.text = string.Format("-");
    }

    bool _IsDrrSnd = false;
    IEnumerator OnSoundDrrrr()
    {
        _IsDrrSnd = true;

        while (true)
        {
            if (!_IsDrrSnd)
                break;

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_MULTIDRRR);
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator EnemyPlayerInfoRoll()
    {
        int[] temp_num = new int[5];
        int[] temp_char = new int[26];
        char[] temp_ch = new char[6];

        for (int i = 0; i < 26; i++)
            temp_char[i] = 97 + i;

        while (true)
        {
            if (_IsPlaysDone && _IsWinsDone && _IsOddsDone && _IsNameDone)
            {
                break;
            }
            else
            {
                for (int i = 0; i < 5; i++)
                    temp_num[i] = Random.Range(0, 10);

                for (int i = 0; i < 6; i++)
                    temp_ch[i] = System.Convert.ToChar(temp_char[Random.Range(0, 26)]);
            }

            if (!_IsPlaysDone)
                _ETotalPlayCnt.text = string.Format("{0}{1}{2}", temp_num[0], temp_num[1], temp_num[2]);

            if (!_IsWinsDone)
                _EWin.text = string.Format("{0}{1}{2}", temp_num[4], temp_num[3], temp_num[2]);

            if (!_IsOddsDone)
                _EOdds.text = string.Format("{0}{1}.{2}", temp_num[4], temp_num[2], temp_num[0]);

            if (!_IsNameDone)
                _EID.text = new string(temp_ch);

            yield return new WaitForSeconds(0.05f);
        }
    }

    public void OnStartMulti()
    {        
        UserDataManager.instance._UserInfo._ADsCount++;
        LocalDatabase.instance.SetUserData();

        //  카메라에서 시작해야 함
        _LobbyCamera.VSGameStart();
    }

    public void StartVS()
    {
        //_TitleObj.OffStartingAnimation();
        //_LobbyCamera.StopCoroutine("FadeBackAlphaForVS");
        GameInfoManager.instance._TempMultiUserInfo = new MultiUserInfo();
        GameInfoManager.instance._TempMultiUserInfo._IsSaved = true;
        GameInfoManager.instance._IsMasterDataDownLoad = false; //  방장 맵 다운로드가 완료 되었는가
        GameInfoManager.instance._GameMode = GameMode.MULTIPLAY;
        GameInfoManager.instance._mCurStage = 1;
        StartCoroutine("StartGameVS");
        //SceneManager.LoadSceneAsync("NewInGame");
    }

    public UISprite slider;
    public UILabel _text;
    WaitForSeconds _wait = new WaitForSeconds(1.0f);
    public UILabel _LTip;

    IEnumerator StartGameVS()
    {
        //  로딩팁 수정
        //int temp_num = Random.Range(0, GameDataManager.instance._LoadingTipData.Count);
        //_LTip.text = GameDataManager.instance._LoadingTipData[temp_num]._texteng;

        slider.fillAmount = 0.0f;
        _text.text = string.Format("0%");

        AsyncOperation async = SceneManager.LoadSceneAsync("NewInGame");
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            float temp_progress = async.progress;

            slider.fillAmount = temp_progress;
            int temp_persent = (int)(temp_progress * 100);
            _text.text = string.Format("{0}%", temp_persent.ToString());

            if (temp_progress == 0.9f)
            {
                slider.fillAmount = 1.0f;
                _text.text = "100%";
                yield return _wait;

                async.allowSceneActivation = true;
            }

            yield return true;
        }

        yield return _wait;
    }

    string _EnemyID = "GUEST";
    int _Enemytotal = 0;
    int _Enemywincnt = 0;
    int _Enemywinstreak = 0;
    int _Enemylosestreak = 0;
    //int _Enemyboosterlv = 0;
    //int _Enemyslowlv = 0;
    //int _Enemylucklv = 0;
    //int _Enemymagnetlv = 0;
    //int _Enemybumperlv = 0;
    //int _Enemytimelv = 0;

    //public void EnemyUserDataReceived(string participantid, int total, int wincnt, int winstreak, int losestreak, int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv)
    //{
    //    _Enemytotal = total;
    //    _Enemywincnt = wincnt;
    //    _Enemywinstreak = winstreak;
    //    _Enemylosestreak = losestreak;
    //    _Enemyboosterlv = boosterlv;
    //    _Enemyslowlv = slowlv;
    //    _Enemylucklv = lucklv;
    //    _Enemymagnetlv = magnetlv;
    //    _Enemybumperlv = bumperlv;
    //    _Enemytimelv = timelv;

    //    _IsEnemyInfoSend = true;
    //    //OnStartMulti();

    //    _MLEC.SetCostomParts(boosterlv, slowlv, lucklv, magnetlv, bumperlv, timelv);
    //}

    //void EnemyUserDataReceived()
    //{
    //    Debug.Log("Photon: EnemyUserDataReceived");

    //    //_Enemytotal = rui.totalplaycnt;
    //    //_Enemywincnt = rui.wincnt;
    //    //_Enemywinstreak = rui.winningstreak;
    //    //_Enemylosestreak = rui.losingstreak;
    //    //_Enemyboosterlv = rui.boosterlv;
    //    //_Enemyslowlv = rui.slowlv;
    //    //_Enemylucklv = rui.luckylv;
    //    //_Enemymagnetlv = rui.magnetlv;
    //    //_Enemybumperlv = rui.bumperlv;
    //    //_Enemytimelv = rui.timelv;

    //    _IsEnemyInfoSend = true;
    //    //OnStartMulti();

    //    //_MLEC.SetCostomParts(_Enemyboosterlv, _Enemyslowlv, _Enemylucklv, _Enemymagnetlv, _Enemybumperlv, _Enemytimelv);

    //    //  
    //    StartCoroutine("ReadyToStartVS");   //  매칭 후 스타트 준비
    //}

    //public void EnemyUserDataReceived(string id, int total, int wincnt, int winstreak, int losestreak, int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv)
    //public void EnemyUserDataReceived(string id, int total, int wincnt, int winstreak, int losestreak)
    public void EnemyUserDataReceived(string id, int total, int wincnt, int winstreak, int losestreak, int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv, int Mindex)
    {
        Debug.Log("Photon: EnemyUserDataReceived");

        _EnemyID = id;
        _Enemytotal = total;
        _Enemywincnt = wincnt;
        _Enemywinstreak = winstreak;
        _Enemylosestreak = losestreak;
        //_Enemyboosterlv = boosterlv;
        //_Enemyslowlv = slowlv;
        //_Enemylucklv = lucklv;
        //_Enemymagnetlv = magnetlv;
        //_Enemybumperlv = bumperlv;
        //_Enemytimelv = timelv;

        _IsEnemyInfoSend = true;
        //OnStartMulti();

        GameInfoManager.instance._MultiMapIndex = Mindex;

        //  정해진 파츠를 장착함
        //_MLEC.SetCostomParts(7, 7, 7, 7, 7, 7);
        _MLEC.SetCostomParts(boosterlv, slowlv, lucklv, magnetlv, bumperlv, timelv);
        
        //  
        StartCoroutine("ReadyToStartVS");   //  매칭 후 스타트 준비
    }

    public void SetLoadingTipText()
    {
        int temp_num = Random.Range(660, 679);
        GameDataManager.instance.SetTextLanguage(_LoadingTipTxt, temp_num);

        //  멀티 팁
        GameDataManager.instance.SetTextLanguage(_MultiTipTxt, 725);
    }

    void RefreshPage()
    {
        Debug.Log("PageName = MultiPage");
        Init();
    }

    public void SetMultiInit()
    {
        if (_LobbyCamera != null)
        {
            _LobbyCamera.CancelSeach();
            ResetEnemyPlayerInfo();
        }
    }

    public void OnBackPage()
    {
        if (GameInfoManager.instance._IsOnline)
        {

#if !UNITY_EDITOR && UNITY_ANDROID
                    PhotonProtocol.instance.LeaveRoom();
#elif UNITY_EDITOR

#endif
        }

        GetComponent<LobbyCamera>().CancelSeach();

        MainMenu.instance.ChangeMainTitlePage();
    }
}

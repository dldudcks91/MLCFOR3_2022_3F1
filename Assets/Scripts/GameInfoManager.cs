using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;

public class GameInfoManager : MonoSingleton<GameInfoManager>
{
    //public bool _RemoveADs = false; //  추후 유저 데이터로 넣어야 함

    //public bool _IsCheater = false;
    public bool _IsOnline = true;

    //  게임을 시작할때 설정해줘야 하는 값
    public int _mCurStage = -1;
    //  현재 유저의 메뉴 상태
    public PAGE _CurMenuState = PAGE.P_NONE;
    public bool _IsFirstStart = true;
    public int _NetworkCheckCnt = 0;
    public bool _PauseExitGame = false;

    public int temp_Ranking = -1;

    public bool _IsIPhoneX = false;

    //  광고 카운트
    private int _MaxADsCnt = 4;
    //public int _ADsCount = 0;
    public StageClearedUserInfo _TempUserInfo = new StageClearedUserInfo();
    public MultiUserInfo _TempMultiUserInfo = new MultiUserInfo();
    public SkillUserInfo _TempSkillUserInfo = new SkillUserInfo();
    public UserKeyInfo _TempUserKeyInfo = new UserKeyInfo();
    public UserInfiInfo _TempUserInfiInfo = new UserInfiInfo();

    public GameObject _LoadPopup = null;
    public bool _IsFirstDataLoad = false;
    public bool _IsGoogleDataSave = false;
    public bool _IsAppleDataSave = false;
    public bool _IsGoogleDataLoad = false;
    public bool _IsAppleDataLoad = false;
    public int _AccFeverScore = 0;  //  피버때 점수 누적
    public bool _IsActive = false;  //  UI가 아닌 터치 인식을 막기 위함 ( 스테이지 레이 케스트)
    public bool _IsPause = false;   //  BGM 볼륨을 위함

    public bool _IsAdsSound = false;    //  광고때 사운드

    public bool _IsNoADs = false;

    //  사운드 옵션
    public bool _IsOnBGM = true;
    public bool _IsOnEFM = true;
    public bool _IsPrologue = false;
    public bool _IsShowTutorial = false;

    public bool _IsMaster = false;
    public bool _IsMasterDataDownLoad = false;

    public GameMode _GameMode = GameMode.NONE;
    public LANGUAGE _Language = LANGUAGE.SPA;

    public bool _IsTutorialShow = false;
    public bool _IsBtnClick = false;        //  버튼 중복 방지

    public int _MultiMapIndex = -1;
    public int _MultiMapIndexMine = -1;

    //  메인으로 돌아왔을때 추가되는 열쇠의 갯수
    public int _AccumulateKeys = -1;

    private void Start()
    {
        DontDestroyOnLoad(this);
    }

    public override void Init()
    {
        DontDestroyOnLoad(this);

        LocalDatabase.instance.InitData();
//        _Language = (LANGUAGE)LocalDatabase.instance._IsLanguage;

        TableDataLoder.instance.DataLoadToAll();    //  테이블 데이터 불러오기
        _LoadPopup = GameObject.Find("DataLoding").transform.Find("Loadobj").gameObject;   //  로딩 팝업
    }

    public bool ShowADsCount()
    {
        if (UserDataManager.instance._UserInfo._ADsCount >= _MaxADsCnt)
            return true;
        else
            return false;
        
    }

    //  피버 아이템 리콜
    public List<GameObject> _FeverItemObjs = new List<GameObject>();

    public void ReadyFeverItemRemove(GameObject obj)
    {
        //obj.SetActive(false);
        _FeverItemObjs.Add(obj);
    }

    public void FeverItemRemover()
    {
        StartCoroutine(OnFeverItemRemove());

        //for (int i = 0; i < _FeverItemObjs.Count; i++)
        //    _FeverItemObjs[i].GetComponent<AI_Item>().TakeItem();

        //_FeverItemObjs.Clear();
        //_FeverItemObjs = new List<GameObject>();
    }

    public void FeedBackUI(Vector3 pos, Camera camera)
    {
        if (_GameMode == GameMode.NONE)
        {
            GameObject tilePrefab = Resources.Load("prefabs/Effect/ClickUI") as GameObject;

            Camera temp_camera = GameObject.Find("ClickCamera").gameObject.GetComponent<Camera>();
            if (temp_camera != null)
                pos = temp_camera.ScreenToWorldPoint(pos);

            GameObject obj = Instantiate(tilePrefab, pos, Quaternion.identity) as GameObject;

            //Transform temp_trans = camera.transform.root;
            Transform temp_trans = GameObject.Find("ClickPage").gameObject.transform;
            if (temp_trans != null)
            {
                obj.transform.parent = temp_trans;
                obj.transform.localScale = Vector3.one;
                //obj.GetComponent<UI2DSprite>().depth = 50000;
            }
        }
    }

    public bool _IsNoOilFray = false;
    WaitForSeconds temp_WFS = new WaitForSeconds(0.1f);
    IEnumerator OnFeverItemRemove()
    {
        for (int i = 0; i < _FeverItemObjs.Count; i++)
        {
            _FeverItemObjs[i].GetComponent<AI_Item>().TakeItem();
            yield return temp_WFS;
        }

        //  피버가 끝나서 원래 속도로 돌려줘야 함. (여기서)

        _FeverItemObjs.Clear();
        _FeverItemObjs = new List<GameObject>();

        yield return new WaitForSeconds(0.3f);

        _IsNoOilFray = false;
    }

    //  피버 점수 계산
    public void CalculateFeverScore(Transform Trans)
    {
        GameManager.instance.AddGearHud(Trans, _AccFeverScore.ToString());
        SetUserInfo(UserInfoType.SCORE, _AccFeverScore);
        GameManager.instance.CurGoalScore += _AccFeverScore;
        _AccFeverScore = 0;

        FeverItemRemover();
    }

    public void SetUserInfo(UserInfoType type, int val)
    {
        _TempUserInfo._IsSaved = true;

        switch (type)
        {
            case UserInfoType.NONE: { } break;
            case UserInfoType.STAGE: { _TempUserInfo._Stage = val; } break;     //  인게임 시작할때 v
            case UserInfoType.SCORE: { _TempUserInfo._Score = val; } break;     //  인게임이 끝날때
            case UserInfoType.DESTORY: { _TempUserInfo._DestoryCnt += val; } break;     //  파괴 될때마다 v
            case UserInfoType.GET_ITEMCOUNT: { _TempUserInfo._GetItemCnt += val; } break;       //  아이템을 먹을때 마다 v
            case UserInfoType.GET_OILITEMCOUNT: { _TempUserInfo._GetOilCnt += val; } break;     //  오일 아이템을 먹을때 마다 v
            case UserInfoType.CONSUME_OILCOUNT: { _TempUserInfo._ConsumeOilCnt += val; } break;     //  오일이 줄어들때 마다 v
            case UserInfoType.COMBOCOUNT: { _TempUserInfo._ComboCnt += val; } break;        //  콤보를 할때마다 v
            case UserInfoType.MAXCOMBOCOUNT:
                {
                    if (_TempUserInfo._MaxCombo < val)
                        _TempUserInfo._MaxCombo = val;
                }
                break;      //  콤보가 끊길때 마다

            case UserInfoType.FEVERCOUNT: { _TempUserInfo._FeverCnt += val; } break;    //  피버를 할때마다
            case UserInfoType.CRASHCOUNT: { _TempUserInfo._CrashCnt += val; } break;
        }
    }

    public void SetUserInfo(UserInfoType type, bool val)
    {
        _TempUserInfo._IsSaved = true;

        _TempUserInfo._IsOil = false;
        _TempUserInfo._IsDestroy = false;
        _TempUserInfo._IsTime = false;

        switch (type)
        {
            case UserInfoType.NONE: { } break;
            case UserInfoType.ISTIME: { _TempUserInfo._IsTime = val; } break;
            case UserInfoType.ISOIL: { _TempUserInfo._IsOil = val; } break;
            case UserInfoType.ISDESTROY: { _TempUserInfo._IsDestroy = val; } break;
            case UserInfoType.ISCLEAR: { _TempUserInfo._IsClear = val; } break;
        }
    }

    public void SetUserInfo(UserInfoType type, float val)
    {
        _TempUserInfo._IsSaved = true;

        switch (type)
        {
            case UserInfoType.NONE: { } break;
            case UserInfoType.PLAYTIME: { _TempUserInfo._PlayTime = val; } break;
        }
    }

    public void SetUserInfo_IsClear()
    {
        _TempUserInfo._IsClear = true;
    }

    //public void SendProtocalMSG(string methodString, params object[] parameters)
    //{
    //    HashSet<GameObject> objectsToCall = new HashSet<GameObject>();
    //    Component[] targetComponents = (Component[])GameObject.FindObjectsOfType(typeof(MonoBehaviour));

    //    for (int index = 0; index < targetComponents.Length; index++)
    //    {
    //        objectsToCall.Add(targetComponents[index].gameObject);
    //    }

    //    foreach (GameObject gameObject in objectsToCall)
    //    {
    //        if (parameters != null)
    //        {
    //            if (parameters.Length == 0) gameObject.SendMessage(methodString, SendMessageOptions.DontRequireReceiver);
    //            else if (parameters.Length == 1) gameObject.SendMessage(methodString, parameters[0], SendMessageOptions.DontRequireReceiver);
    //            else gameObject.SendMessage(methodString, parameters, SendMessageOptions.DontRequireReceiver);
    //        }
    //        else
    //            gameObject.SendMessage(methodString, SendMessageOptions.DontRequireReceiver);
    //    }
    //}

    //  게임 저장하기
    public void SaveGame()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        //  유저정보 바이너리 저장하기
        byte[] temp_savedata = BinaryFomaManager.instance.BinarySerialize(UserDataManager.instance._UserInfo);

        //  유저정보 클라우드에 저장하기
        GPGSManager.instance.OnSaveToCloud(temp_savedata);
        //StartCoroutine(LoadGameData());
#elif !UNITY_EDITOR && UNITY_IOS
        
#elif UNITY_EDITOR

#endif
        //AGCManager.instance.GameSaveForIOS();
        //StartCoroutine(SaveGameData());
    }

    //  게임 불러오기
    public byte[] _mLoadedData = null;
    public void LoadGame()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        Debug.Log("!\\\\\\\\\\ 7 \\\\\\\\\\!");
        GPGSManager.instance.OnLoadFromCloud();
        StartCoroutine(LoadGameData());
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif
    }

    public GoogleNetworkState _GNS = GoogleNetworkState.NONE;

    IEnumerator LoadGameData()
    {
        _LoadPopup.SetActive(true);
        Debug.Log("!\\\\\\\\\\ 8 \\\\\\\\\\!");
        while (true)
        {
            yield return null;

            if (_GNS != GoogleNetworkState.NONE)
            {
                switch (_GNS)
                {
                    case GoogleNetworkState.LOAD_INITSUCCESS:
                        {
                            Debug.Log("!\\\\\\\\\\ 9 \\\\\\\\\\!");
                            _LoadPopup.SetActive(false);
                            _IsFirstDataLoad = true;
                            Debug.Log("First Data Load Done...");
                        }
                        break;

                    case GoogleNetworkState.LOAD_SUCCESS:
                        {
                            if (_mLoadedData != null)
                            {
                                Debug.Log("!\\\\\\\\\\ 10 \\\\\\\\\\!");
                                UserDataManager.instance._UserInfo = BinaryFomaManager.instance.Deserialize<UserInfo>(_mLoadedData);
                                _IsFirstDataLoad = true;
                                Debug.Log("Data Load Success - LoadGameData");
                                _LoadPopup.SetActive(false);
                            }
                        }
                        break;
                }

                Debug.Log("!\\\\\\\\\\ 11 \\\\\\\\\\!");
                GameInfoManager.instance._GNS = GoogleNetworkState.NONE;
                break;
            }
        }
    }

    IEnumerator SaveGameData()
    {
        while (true)
        {
            if (_GNS != GoogleNetworkState.NONE)
            {
                switch (_GNS)
                {
                    case GoogleNetworkState.SAVE_SUCCESS:
                        {
                            //  세이브 성공
                            Debug.Log("Save Success");
                        }
                        break;

                    case GoogleNetworkState.SAVE_ERROR_NOFILE:
                        {
                            //  인터넷 확인 해봐야 함.
                            Debug.Log("Save fail - OnSavedGameDataOpenedToSave");
                        }
                        break;

                    case GoogleNetworkState.SAVE_ERROR_SAVEFAIL:
                        {
                            //  세이브 중에 끊김
                            Debug.Log("Save fail - OnConfirmSavedGameWritten");
                        }
                        break;
                }

                GameInfoManager.instance._GNS = GoogleNetworkState.NONE;
                break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    //  저장된 게임 지우기
    public void DeleteSavedGameData()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance.DeleteGameData();
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif

    }


    #region 랭킹데이터 저장

    public Dictionary<string, float> _rankData { get; private set; }
    private const string _rankDataName = "RANK_DATA";

    public Dictionary<string, float> GetRankData()
    {
        if (PlayerPrefs.HasKey(_rankDataName))
            _rankData = (Dictionary<string, float>)ConvertData.LoadData(PlayerPrefs.GetString(_rankDataName));
        else
            _rankData = new Dictionary<string, float>();

        return _rankData;
    }

    public void AllDataReset()
    {
        //Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
        //PlayerPrefs.DeleteKey(_rankDataName);

        _rankData.Clear();
        string data = ConvertData.SaveData(_rankData);
        PlayerPrefs.SetString(_rankDataName, data);

        SetRankData();
    }

    public void SetRankData()
    {
        if (null == _rankData)
            _rankData = new Dictionary<string, float>();

        string data = ConvertData.SaveData(_rankData);
        PlayerPrefs.SetString(_rankDataName, data);
    }

    public bool OverlappingCheck(string name)
    {
        return GetRankData().ContainsKey(name);
    }

    public void DelRankData(string key)
    {
        _rankData.Remove(key);
        string data = ConvertData.SaveData(_rankData);
        PlayerPrefs.SetString(_rankDataName, data);
    }

    /// <summary>
    /// 랭크 점수 저장
    /// </summary>
    /// <param name="name">이름</param>
    /// <param name="score">점수</param>
    /// <returns>저장완료 true,  저장실패  false 반환</returns>
    public bool RecordRank(string name, float score)
    {
        if (_rankData.ContainsKey(name))
        {
            Debug.LogError("Name already exist!! name = " + name);
            return false;
        }

        _rankData.Add(name, score);
        SetRankData();
        Debug.LogError("Rank data save Success!! name = " + name);
        return true;
    }

    public void ResetRankData()
    {
        if (PlayerPrefs.HasKey(_rankDataName))
            PlayerPrefs.DeleteKey(_rankDataName);
    }

    #endregion
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using System.Text;
using System.IO;
using System;

public enum DATALOAD_PROCESS_RESULT
{
    NONE = 0,
    SUCCESS,
    DATANULL,
    FAIL,
}

public enum DATASAVE_PROCESS_RESULT
{
    NONE = 0,
    SUCCESS,
    FAIL,
}

public enum LOGINTYPE
{
    NONE = 0,
    ONLY_LOGIN,
    LOGIN_ACHIEVEMENT,
    LOGIN_LANK,
}

public class MainMenu : MonoSingleton<MainMenu>
{
    public AudioClip _AC_MenuBGM;

    public PAGE _prePage = PAGE.P_NONE;
    public PAGE _curPage = PAGE.P_NONE;
    public List<GameObject> UIPages;
    private UIPanel _uipanel;

    //WaitForSeconds _wait_010 = new WaitForSeconds(0.1f);

    public GameObject _EarthLight;

    //public GameObject _StartBtn;
    public GameObject _TitleLogo;
    public GameObject _EarthObj;
    public UISprite _BackGround;

    //  MainTitleMenu
    public GameObject _MainPropObj;
    public GameObject _CarObj;
    public GameObject _MainMenuCamera;

    //  StageMenu
    public GameObject _StageLight;
    public UISprite _LobbyBg;

    public GameObject _VSLight;
    public GameObject _InfiLight;

    public GameObject _stagePage;

    public OptionPage _OptionPage;

    public GameObject _LogoManagerObj;
    public UITexture _LogoBackGround;
    public UITexture _Logo;

    public GameObject _ShopPopup;
    public InfinitePage _InfinitePageObj;

    public ParticleSystem _DustPS;

    public DATALOAD_PROCESS_RESULT _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
    public DATASAVE_PROCESS_RESULT _D_Save_PR = DATASAVE_PROCESS_RESULT.NONE;

    public GameObject _LoadingObj;

    void Start()
    {
        EncryptedPlayerPrefs.keys = new string[5];
        EncryptedPlayerPrefs.keys[0] = "8hR42Ff9";
        EncryptedPlayerPrefs.keys[1] = "0cVBhr46";
        EncryptedPlayerPrefs.keys[2] = "1QDvb34H";
        EncryptedPlayerPrefs.keys[3] = "4oPtR56c";
        EncryptedPlayerPrefs.keys[4] = "irmF8B31";

        Application.targetFrameRate = 60;

        AdjustResolution();
        Resources.UnloadUnusedAssets();
        SceneManager.LoadScene("Init", LoadSceneMode.Additive);

        //  암호화 패치 (암호화 된 데이터를 사용하지 않으면 내장 DB를 다 날림)
        //ConfirmEncrypted();

        if (GameInfoManager.instance._IsFirstStart)
        {
            //  팝업열고 로그인 데이터 처리
#if !UNITY_EDITOR && UNITY_ANDROID
                            ConfirmAppForNetwork(NetworkManager.instance.CheckNetwork());
#elif !UNITY_EDITOR && UNITY_IOS
                            ConfirmAppForNetwork(NetworkManager.instance.CheckNetwork());
#elif UNITY_EDITOR
            //  로컬 DB에서 유저 데이터 정보를 받아옴
            UserDataManager.instance._UserInfo = LocalDatabase.instance.GetUserData();
            if (UserDataManager.instance._UserInfo == null)
            {
                //  유저데이터가 없으면 초기화 해줌
                UserDataManager.instance.InitUserInfo();
                //  로컬에 저장
                LocalDatabase.instance.SetUserData();
            }
#endif
            //  유저 데이터 정보 서버에 저장
            //ConfirmAppForNetwork(CheckNetwork());
            //  저장이 되면 시작
            _LogoManagerObj.SetActive(true);
            StartCoroutine(PlayLogo());

            GameInfoManager.instance._IsFirstStart = false;

            //  아이폰X 대응
            if (ConfirmIphoneX())
                GameInfoManager.instance._IsIPhoneX = true;
        }
        else
        {
            OnLoginProcessing(LOGINTYPE.ONLY_LOGIN);    //  로그인 시도
            StartGameApp();
        }
    }

    public bool ConfirmIphoneX()
    {
        float temp_val = (float)Screen.width / (float)Screen.height;

        if (temp_val <= 0.47f)
        {
            Debug.Log("truetruetruetruetruetruetruetrue" + temp_val.ToString() + "truetruetruetruetruetruetruetruetrue");
            return true;
        }
        else
        {
            Debug.Log("falsefalsefalsefalsefalsefalsefalse" + temp_val.ToString() + "falsefalsefalsefalsefalsefalsefalse");
            return false;
        }
    }

    //public void Getqldbf()
    //{
    //    int width = Screen.width;
    //    int height = Screen.height;

    //    //GetByul(GetGDC(width, height), height);

    //    Debug.Log("GDC : " + GetByul(GetGreatestCommonDivisor((uint)width, (uint)height), height).ToString());
    //}

    ////  최대 공약수
    //public int GetGDC(int a, int b)
    //{
    //    int i = 0;
    //    int j = 0;
    //    int temp_gdc = 0;   

    //    j = (a < b) ? a : b;    //  둘중 작은수 구함

    //    for (i = 0; i <= j; i++)
    //    {
    //        if (a % i == 0 && b % i == 0)
    //        {
    //            temp_gdc = i;
    //        }
    //    }

    //    return temp_gdc;
    //}

    //public uint GetGreatestCommonDivisor(uint value1, uint value2)
    //{
    //    while (value2 != 0)
    //    {
    //        uint remainder = value1 % value2;
    //        value1 = value2;
    //        value2 = remainder;

    //        UISprite temp_ = new UISprite();
    //    }

    //    return value1;
    //}

    public int GetByul(uint gcd, int val)
    {
        return (int)(val / gcd);
    }

    //  암호화된 내장DB를 사용하지 않으면 삭제
    void ConfirmEncrypted()
    {
        if (EncryptedPlayerPrefs.HasKey("EncryptedBool"))
        {

        }
        else
        {
            //  데이터 다 지우고
            LocalDatabase.instance.DataDeleteAll();
            EncryptedPlayerPrefs.SetInt("EncryptedBool", 1);

            //  다시 저장해야 함
        }
    }

    private void AdjustResolution()
    {
        if (Application.isEditor) return;

        //Screen.dpi

        const float maxHeight = 1920f;
        var height = Screen.height;
        if (height / maxHeight > 1.2f)
        {
            var rate = maxHeight / height;

            var newWidth = Mathf.RoundToInt(Screen.width * rate);
            var newHeight = Mathf.RoundToInt(Screen.height * rate);

            Screen.SetResolution(newWidth, newHeight, true);
        }
    }

    //public UILabel _Time;
    //public void GetTime()
    //{
    //    double temp_t = Network.time;
    //    _Time.text = temp_t.ToString();
    //    Debug.Log("TIME : " + temp_t.ToString());
    //}

    string temp_URL = "https://nv3qn10d81.execute-api.us-east-2.amazonaws.com/MLC/gettime";

    //IEnumerator CurTimeCall()
    //{
    //    WWW www = new WWW(temp_URL);
    //    yield return www;
    //    int temp_i = int.Parse(www.text.Substring(4));
    //    _Time.text = temp_i.ToString();
    //}

    //public void ClickTimeCall()
    //{
    //    StartCoroutine(CurTimeCall());
    //}

    public void ReScene()
    {
        GameInfoManager.instance._IsFirstStart = true;
        SceneManager.LoadScene("Main");
    }

    public void StartApp()
    {
        if (GameInfoManager.instance._IsFirstStart)
        {
            _LogoManagerObj.SetActive(true);
            StartCoroutine(PlayLogo());

#if !UNITY_EDITOR && UNITY_ANDROID

#elif UNITY_EDITOR
            //  내장 디비에 데이터가 있는가?
            //UserDataManager.instance.GetUserData();

            UserDataManager.instance.InitUserInfo();
            GameInfoManager.instance._IsFirstStart = false;
#endif
        }
        else
        {
            CheckUserData();
        }
    }

    //    public void StartApp_Define()
    //    {
    //        if (GameInfoManager.instance._IsFirstStart)
    //        {
    //            _LogoManagerObj.SetActive(true);
    //            StartCoroutine(PlayLogo());

    //#if !UNITY_EDITOR && UNITY_ANDROID

    //#elif UNITY_EDITOR
    //            //  내장 디비에 데이터가 있는가?
    //            //UserDataManager.instance.GetUserData();

    //            UserDataManager.instance.InitUserInfo();
    //            GameInfoManager.instance._IsFirstStart = false;
    //#endif
    //        }
    //        else
    //        {
    //            CheckUserData();
    //        }
    //    }

    public void CheckNetwork_GPGLogin()
    {
        Debug.Log("!\\\\\\\\\\ 2 \\\\\\\\\\!");
        //  로딩 화면 키기
        GameInfoManager.instance._LoadPopup.SetActive(true);

        Debug.Log("!\\\\\\\\\\ 3 \\\\\\\\\\!");
        //  구글 로그인
        StartCoroutine(CheckerGPGSLogin());
    }

    //  네트워크 체크 후 구글 로그인
    IEnumerator CheckerGPGSLogin()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        if (GameInfoManager.instance._IsOnline)
        {
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
            {
                Debug.Log("!\\\\\\\\\\ 4 \\\\\\\\\\!");
                GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
            }
            else
            {
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도
                Debug.Log("!\\\\\\\\\\ 5 \\\\\\\\\\!");

                //  로그인이 되면
                while (true)
                {
                    if (Social.localUser.authenticated)
                    {
                        GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
                        Debug.Log("!\\\\\\\\\\ 6 \\\\\\\\\\!");
                        break;
                    }

                    yield return null;
                }

                //  구글 클라우드 데이터 로드
                while (true)
                {
                    if (GameInfoManager.instance._IsFirstDataLoad)
                    {
                        //  데이터 로드 완료
                        Debug.Log("!\\\\\\\\\\ 7 \\\\\\\\\\!");
                        GameInfoManager.instance._LoadPopup.SetActive(false);

                        //  여기서 상태에 따라 셋팅 해야 함!
                        //  모든 페이지 갱신
                        GameDataManager.SendProtocalMSG("RefreshPage");
                        break;
                    }

                    yield return null;
                }
            }
        }
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif
        yield return null;

        //float temp_time = 0;

        //while(true)
        //{
        //    temp_time += Time.smoothDeltaTime;

        //    if (temp_time > 10.0f)
        //    {
        //        Debug.Log("Time Out");
        //        //Application.Quit();
        //        //_LoadPopup.SetActive(false);
        //        //GameInfoManager.instance._NetworkCheckCnt = 3;  //  앱 종료팝업 띄움
        //        //_WarnnigPopup.SetActive(true);
        //        break;
        //    }

        //    if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
        //    {
        //        GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
        //        GameInfoManager.instance._IsFirstStart = false;
        //        break;
        //    }
        //    else
        //    {
        //        GPGSManager.instance.InitializeGPGS();
        //    }

        //    yield return null;
        //}
    }

    //  구글 로그인
    IEnumerator ConfirmGPGSLogin()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        if (GameInfoManager.instance._IsOnline)
        {
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
            {
                GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
                GameInfoManager.instance._IsFirstStart = false;
            }
            else
            {
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도
            }
        }
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif


        yield return null;

        //float temp_time = 0;

        //while(true)
        //{
        //    temp_time += Time.smoothDeltaTime;

        //    if (temp_time > 10.0f)
        //    {
        //        Debug.Log("Time Out");
        //        //Application.Quit();
        //        //_LoadPopup.SetActive(false);
        //        //GameInfoManager.instance._NetworkCheckCnt = 3;  //  앱 종료팝업 띄움
        //        //_WarnnigPopup.SetActive(true);
        //        break;
        //    }

        //    if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
        //    {
        //        GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
        //        GameInfoManager.instance._IsFirstStart = false;
        //        break;
        //    }
        //    else
        //    {
        //        GPGSManager.instance.InitializeGPGS();
        //    }

        //    yield return null;
        //}
    }

    bool _IsLogining = false;   //  로그인 중인가
    bool _IsChangePage = false; //  페이지 변경이 되었는가

    //  게임 센터 및 플레이 게임 로그인
    public void OnLoginProcessing(LOGINTYPE type)
    {
        Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_4      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
        if (_IsLogining)    //  로그인 중이면 리턴
            return;

#if !UNITY_EDITOR && UNITY_ANDROID
        //  GPGS 로그인 (구글플레이 게임)
        if (!Social.localUser.authenticated) //  구글에 로그인이 되어있는가
            StartCoroutine(OnGPGSLogin(type));
#elif !UNITY_EDITOR && UNITY_IOS
        //Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_5      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
        ////  AGC 로그인 (애플 게임센터)
        //if (!AGCManager.instance._IsLogin)
        //    StartCoroutine(OnAGCLogin(type));
#endif
    }

    IEnumerator OnGPGSLogin(LOGINTYPE type)
    {
#if !UNITY_EDITOR && UNITY_ANDROID

        float temp_time = 0;
        _IsChangePage = false;

        if (NetworkManager.instance.CheckNetwork())
        {
            GameInfoManager.instance._IsOnline = true;
            _IsLogining = true;
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
                _IsLogining = false;    //  로그인 되어 있다면 패스...
            else
            {
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도
                //  로그인이 되면
                while (true)
                {
                    if (Social.localUser.authenticated)
                    {
                        if (!_IsChangePage)
                        {
                            switch (type)
                            {
                                case LOGINTYPE.LOGIN_ACHIEVEMENT: { GPGShowAchivement(); } break;
                                case LOGINTYPE.LOGIN_LANK: { GPGShowLank(); } break;
                            }
                        }

                        _IsLogining = false;
                        break;
                    }
                    //  로그인 대기 시간이 3초가 지나면 시도 종료
                    if (temp_time > 3.0f) { _IsLogining = false; break; }
                    temp_time += Time.deltaTime;
                    yield return null;
                }
            }
        }

#endif
        yield return null;
    }

    //IEnumerator OnAGCLogin(LOGINTYPE type)
    //{
    //    float temp_time = 0;
    //    _IsChangePage = false;
    //    Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_5      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
    //    if (NetworkManager.instance.CheckNetwork())
    //    {
    //        GameInfoManager.instance._IsOnline = true;
    //        _IsLogining = true;
    //        if (AGCManager.instance._IsLogin)    //  게임센터에 로그인이 되어있는가
    //            _IsLogining = false;
    //        else
    //        {
    //            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_6      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
    //            AGCManager.instance.InitializeAGC();  //  로그인 시도

    //            //  로그인이 되면
    //            while (true)
    //            {
    //                if (AGCManager.instance._IsLogin)
    //                {
    //                    Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_7      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
    //                    if (!_IsChangePage)
    //                    {
    //                        switch (type)
    //                        {
    //                            case LOGINTYPE.LOGIN_ACHIEVEMENT: { GPGShowAchivement(); } break;
    //                            case LOGINTYPE.LOGIN_LANK: { GPGShowLank(); } break;
    //                        }
    //                    }
    //                    Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_8      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
    //                    _IsLogining = false;
    //                    break;
    //                }

    //                //  로그인 대기 시간이 3초가 지나면 시도 종료
    //                if (temp_time > 3.0f) { _IsLogining = false; break; }
    //                temp_time += Time.deltaTime;
    //                yield return null;
    //            }
    //        }
    //    }

    //    yield return null;
    //}

    public UserInfo _TempUserInfo = null;
    public UserInfo _TempLocalUserInfo = null;

    void ConfirmAppForNetwork(bool value)
    {
        //  인터넷이 연결이 되어있으면 구글 플레이게임 로그인 및 애플 게임센터 로그인
        if (value)
        {
            //  온라인으로 설정
            GameInfoManager.instance._IsOnline = true;
            GameInfoManager.instance._LoadPopup.SetActive(true);

            Debug.Log("**********************************     1     **************************************");

#if !UNITY_EDITOR && UNITY_ANDROID

            //  GPGS 로그인 및 초기화 (구글플레이 게임)
            GPGSManager.instance.InitializeGPGS();  
            Debug.Log("**********************************     2     **************************************");
            //  구글클라우드에서 데이터 처리 (미리 로드해 놓음)
            LoadUserDataForGoogleCloud();   

#elif !UNITY_EDITOR && UNITY_IOS

            //  AGC 로그인 및 초기화 (애플 게임센터)
            AGCManager.instance.InitializeAGC();    

            //  아이클라우드에서 데이터 처리 (미리 로드해 놓음)
            LoadUserDataForICloud();    

#elif UNITY_EDITOR
            //GameInfoManager.instance._LoadPopup.SetActive(false);

            ////  로컬 DB에서 유저 데이터 정보를 받아옴
            //UserDataManager.instance._UserInfo = LocalDatabase.instance.GetUserData();
            //if (UserDataManager.instance._UserInfo == null)
            //{
            //    //  유저데이터가 없으면 초기화 해줌
            //    UserDataManager.instance.InitUserInfo();
            //    //  로컬에 저장
            //    LocalDatabase.instance.SetUserData();
            //}
#endif
            LoadLocalUserData();    //  로컬의 데이터를 불러옴
            StartCoroutine(ProcessForLoadedData());     //  서버와 로컬의 데이터 로드를 기다리며 처리함
        }
        else
        {
            GameInfoManager.instance._IsOnline = false;

            StartCoroutine(ShowToastNotNetwork());  //  네트워크 미연결 문구

            //  로컬 DB에서 유저 데이터 정보를 받아옴
            UserDataManager.instance._UserInfo = LocalDatabase.instance.GetUserData();
            if (UserDataManager.instance._UserInfo == null)
            {
                //  유저데이터가 없으면 초기화 해줌
                UserDataManager.instance.InitUserInfo();
                //  로컬에 저장
                LocalDatabase.instance.SetUserData();
            }
        }
    }

    IEnumerator ShowToastNotNetwork()
    {
        yield return new WaitForSeconds(5.0f);

        ShowToastPopup();
    }

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void ShowToastPopup()
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 723);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 723);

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

    bool _LocalDataLoaded = false;
    public void LoadLocalUserData()
    {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     A       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");

        _TempLocalUserInfo = LocalDatabase.instance.GetUserData();

        //Debug.Log( "%%%%%%%%%%%%%%%%%%%%%%%%%%%%     " + _TempLocalUserInfo.ToString() + "       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");

        if (_TempLocalUserInfo == null)
        {
            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     E       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
            //  초기화해서
            UserDataManager.instance.InitUserInfo();
            //  임시로 저장해 놓음
            _TempLocalUserInfo = new UserInfo();
            _TempLocalUserInfo = UserDataManager.instance._UserInfo;

            //UserDataManager.instance.InitUserInfo(_TempLocalUserInfo);

            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     F       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        }

        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     G       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        _LocalDataLoaded = true;
    }

    //  데이터를 비교해서 처리함
    IEnumerator ProcessForLoadedData()
    {
        Debug.Log("**********************************     << _TempLocalUserInfo : " + _TempLocalUserInfo._DataVersion.ToString() + ">>     *************************************");
        Debug.Log("**********************************     << _TempUserInfo : " + _TempUserInfo._DataVersion.ToString() + ">>     *************************************");

        float temp_Time = 0;

        while (true)
        {
            temp_Time += Time.deltaTime;

            if (temp_Time > 10.0f)   //  10초동안 데이터를 받지 못하면
            {
                //  팝업이나 뭐를 보여주려면 여기다가~
                Debug.Log("Data Load Fail..... : LocalData Useing!!       >>>>>>>       TimrOut!!!!!");

                //  로컬 데이터로 사용하고 저장은 안 하고 바로 시작
                UserDataManager.instance._UserInfo = _TempLocalUserInfo;

                //  로딩을 끔
                GameInfoManager.instance._LoadPopup.SetActive(false);
                break;
            }

            if (_D_Load_PR != DATALOAD_PROCESS_RESULT.NONE) //  서버에서 데이터를 처리해왔고,
            {
                if (_D_Load_PR == DATALOAD_PROCESS_RESULT.SUCCESS)
                {
                    if (_LocalDataLoaded)   //  로컬에서 데이터를 처리해 왔으면,
                    {
                        if (_TempUserInfo._DataVersion == 0)    //  서버의 데이터 버전이 0이면
                        {
                            if (_TempUserInfo._DataVersion < _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 버전이 서버보다 크면
                            {
                                //  로컬의 데이터를 적용하고
                                UserDataManager.instance._UserInfo = _TempLocalUserInfo;
                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;
                                //  서버에 데이터를 저장 후 로딩을 꺼야함
#if !UNITY_EDITOR && UNITY_ANDROID
                                                            StartCoroutine(SaveGooglePlayGame());
#elif !UNITY_EDITOR && UNITY_IOS
                                                            StartCoroutine(SaveAppleGameCenter());
#elif UNITY_EDITOR
                                //  데이터 로드 완료
                                GameInfoManager.instance._LoadPopup.SetActive(false);
#endif
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                            else if (_TempUserInfo._DataVersion > _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 보다 버전이 낮으면
                            {
                                UserDataManager.instance._UserInfo = _TempUserInfo; // 서버의 버전으로 적용

                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;

                                LocalDatabase.instance.SetUserData();   //  로컬에 데이터를 저장
                                GameInfoManager.instance._LoadPopup.SetActive(false);   //  로딩을 끔
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                            else if (_TempUserInfo._DataVersion == _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 버전과 같으면
                            {
                                UserDataManager.instance._UserInfo = _TempUserInfo; // 서버의 데이터를 적용하고
                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;
                                //LocalDatabase.instance.SetUserData();   //  로컬에 데이터를 저장
                                GameInfoManager.instance._LoadPopup.SetActive(false);   //  로딩을 끔
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                        }
                        else if (_TempUserInfo._DataVersion != 0)   //  서버의 데이터 버전이 0이 아니고,
                        {
                            if (_TempUserInfo._DataVersion > _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 버전 보다 크면
                            {
                                UserDataManager.instance._UserInfo = _TempUserInfo; // 서버의 데이터를 적용하고
                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;
                                //LocalDatabase.instance.SetUserData();   //  로컬에 데이터를 저장
                                GameInfoManager.instance._LoadPopup.SetActive(false);   //  로딩을 끔
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                            else if (_TempUserInfo._DataVersion < _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 보다 버전이 낮으면
                            {
                                //  로컬의 데이터를 적용하고
                                UserDataManager.instance._UserInfo = _TempLocalUserInfo;
                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;
                                //  서버에 데이터를 저장 후 로딩을 꺼야함
#if !UNITY_EDITOR && UNITY_ANDROID
                                StartCoroutine(SaveGooglePlayGame());
#elif !UNITY_EDITOR && UNITY_IOS
                                StartCoroutine(SaveAppleGameCenter());
#elif UNITY_EDITOR
                                //  데이터 로드 완료
                                GameInfoManager.instance._LoadPopup.SetActive(false);
#endif
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                            else if (_TempUserInfo._DataVersion == _TempLocalUserInfo._DataVersion)       //  로컬의 데이터 버전과 같으면
                            {
                                UserDataManager.instance._UserInfo = _TempUserInfo; // 서버의 데이터를 적용하고
                                UserDataManager.instance._UserInfo._IsNoADs = GameInfoManager.instance._IsNoADs;
                                LocalDatabase.instance.SetUserData();   //  로컬에 데이터를 저장
                                GameInfoManager.instance._LoadPopup.SetActive(false);   //  로딩을 끔
                                _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                                break;
                            }
                        }
                    }
                }
                else // 데이터 로드를 실패 했으면,
                {
                    Debug.Log("Data Load Fail..... : LocalData Useing!!");  //  팝업이나 뭐를 보여주려면 여기다가~
                    UserDataManager.instance._UserInfo = _TempLocalUserInfo;    //  로컬 데이터로 사용하고 저장은 안 하고 바로 시작
                    GameInfoManager.instance._LoadPopup.SetActive(false);   //  로딩을 끔
                    _D_Load_PR = DATALOAD_PROCESS_RESULT.NONE;
                    break;
                }
            }

            yield return null;
        }

        yield return null;
    }

    public void LoadUserDataForICloud()
    {
        StartCoroutine(LoginAppleGameCenter());  //  로그인 확인 하고 불러오기
    }

    public void LoadUserDataForGoogleCloud()
    {
        StartCoroutine(LoginGooglePlayGame());  //  로그인 확인 하고 불러오기
    }

    IEnumerator LoginAppleGameCenter()
    {
        if (GameInfoManager.instance._IsOnline)
        {
            AGCManager.instance.GameLoadForIOS();       //  데이터 로드

            //  아이 클라우드 데이터 저장 완료
            while (true)
            {
                if (_D_Load_PR != DATALOAD_PROCESS_RESULT.NONE)
                {
                    switch (_D_Load_PR)
                    {
                        case DATALOAD_PROCESS_RESULT.SUCCESS: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;    //  데이터를 성공적으로 받아옴, 모든 페이지 갱신
                        case DATALOAD_PROCESS_RESULT.FAIL: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;   //  로드 실패, 모든 페이지 갱신
                    }

                    break;
                }

                yield return null;
            }
        }

        //GameInfoManager.instance._LoadPopup.SetActive(false);
    }

    //IEnumerator LoginAppleGameCenter()
    //{
    //    if (GameInfoManager.instance._IsOnline)
    //    {
    //        if (AGCManager.instance._IsLogin)    //  게임센터에 로그인이 되어있는가
    //            AGCManager.instance.GameLoadForIOS();       //  데이터 로드
    //        else
    //        {
    //            AGCManager.instance.InitializeAGC();  //  로그인 시도

    //            //  로그인이 되면
    //            while (true)
    //            {
    //                if (AGCManager.instance._IsLogin)
    //                {
    //                    AGCManager.instance.GameLoadForIOS();       //  데이터 로드
    //                    break;
    //                }

    //                yield return null;
    //            }

    //            //  아이 클라우드 데이터 저장 완료
    //            while (true)
    //            {
    //                if (_D_Load_PR != DATALOAD_PROCESS_RESULT.NONE)
    //                {
    //                    switch (_D_Load_PR)
    //                    {
    //                        case DATALOAD_PROCESS_RESULT.SUCCESS: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;    //  데이터를 성공적으로 받아옴, 모든 페이지 갱신
    //                        case DATALOAD_PROCESS_RESULT.FAIL: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;   //  로드 실패, 모든 페이지 갱신
    //                    }

    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //    }

    //    yield return new WaitForSeconds(2.0f);

    //    //GameInfoManager.instance._LoadPopup.SetActive(false);
    //}

    IEnumerator LoginGooglePlayGame()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        if (GameInfoManager.instance._IsOnline)
        {
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
                GPGSManager.instance.OnLoadFromCloud();     //  데이터 로드
            else
            {
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도

                //  로그인이 되면
                while (true)
                {
                    if (Social.localUser.authenticated)
                    {
                        GPGSManager.instance.OnLoadFromCloud();     //  데이터 로드
                        break;
                    }

                    yield return null;
                }

                //  구글 클라우드 데이터 로드 완료
                while (true)
                {
                    if (_D_Load_PR != DATALOAD_PROCESS_RESULT.NONE)
                    {
                        switch (_D_Load_PR)
                        {
                            case DATALOAD_PROCESS_RESULT.SUCCESS: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;    //  데이터를 성공적으로 받아옴, 모든 페이지 갱신
                            case DATALOAD_PROCESS_RESULT.FAIL: { GameDataManager.SendProtocalMSG("RefreshPage"); } break;   //  로드 실패, 모든 페이지 갱신
                        }

                        break;
                    }

                    yield return null;
                }
            }
        }

#endif
        yield return null;
    }


    IEnumerator SaveAppleGameCenter()
    {
        AGCManager.instance.GameSaveForIOS();    //  데이터 저장

        //  아이 클라우드 데이터 저장 완료
        while (true)
        {
            if (GameInfoManager.instance._IsAppleDataSave)
            {
                GameInfoManager.instance._LoadPopup.SetActive(false);   //  데이터 로드 완료
                                                                        //  여기서 상태에 따라 셋팅 해야 함!
                GameDataManager.SendProtocalMSG("RefreshPage"); //  모든 페이지 갱신
                break;
            }

            yield return null;
        }

        yield return new WaitForSeconds(2.0f);

        //GameInfoManager.instance._LoadPopup.SetActive(false);
    }


    //IEnumerator SaveAppleGameCenter()
    //{
    //    if (GameInfoManager.instance._IsOnline)
    //    {
    //        if (AGCManager.instance._IsLogin)    //  게임센터에 로그인이 되어있는가
    //        {
    //            AGCManager.instance.GameSaveForIOS();    //  데이터 저장

    //            //  아이 클라우드 데이터 저장 완료
    //            while (true)
    //            {
    //                if (GameInfoManager.instance._IsAppleDataSave)
    //                {
    //                    GameInfoManager.instance._LoadPopup.SetActive(false);   //  데이터 로드 완료
    //                    //  여기서 상태에 따라 셋팅 해야 함!
    //                    GameDataManager.SendProtocalMSG("RefreshPage"); //  모든 페이지 갱신
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //        else
    //        {
    //            AGCManager.instance.InitializeAGC();  //  로그인 시도

    //            //  로그인이 되면
    //            while (true)
    //            {
    //                if (AGCManager.instance._IsLogin)
    //                {
    //                    AGCManager.instance.GameSaveForIOS();    //  데이터 저장
    //                    break;
    //                }

    //                yield return null;
    //            }

    //            //  아이 클라우드 데이터 저장 완료
    //            while (true)
    //            {
    //                if (GameInfoManager.instance._IsAppleDataSave)
    //                {
    //                    GameInfoManager.instance._LoadPopup.SetActive(false);   //  데이터 로드 완료
    //                    //  여기서 상태에 따라 셋팅 해야 함!
    //                    GameDataManager.SendProtocalMSG("RefreshPage"); //  모든 페이지 갱신
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //    }
    //    else
    //    {

    //    }

    //    yield return new WaitForSeconds(2.0f);

    //    //GameInfoManager.instance._LoadPopup.SetActive(false);
    //}

    IEnumerator SaveGooglePlayGame()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        if (GameInfoManager.instance._IsOnline)
        {
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
            {
                GameInfoManager.instance.SaveGame();    //  데이터 저장

                //  구글 클라우드 데이터 로드 완료
                while (true)
                {
                    if (GameInfoManager.instance._IsGoogleDataSave)
                    {
                        GameInfoManager.instance._LoadPopup.SetActive(false);   //  데이터 저장 완료
                        //  여기서 상태에 따라 셋팅 해야 함!
                        GameDataManager.SendProtocalMSG("RefreshPage"); //  모든 페이지 갱신
                        break;
                    }

                    yield return null;
                }
            }
            else
            {
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도
                //  로그인이 되면
                while (true)
                {
                    if (Social.localUser.authenticated)
                    {
                        GameInfoManager.instance.SaveGame();    //  데이터 저장
                        break;
                    }

                    yield return null;
                }

                //  구글 클라우드 데이터 로드 완료
                while (true)
                {
                    if (GameInfoManager.instance._IsGoogleDataSave)
                    {
                        GameInfoManager.instance._LoadPopup.SetActive(false);   //  데이터 저장 완료
                        //  여기서 상태에 따라 셋팅 해야 함!
                        GameDataManager.SendProtocalMSG("RefreshPage"); //  모든 페이지 갱신
                        break;
                    }

                    yield return null;
                }
            }
        }

#endif
        yield return null;
    }

    //IEnumerator LoginAppleGameCenter()
    //{
    //    if (GameInfoManager.instance._IsOnline)
    //    {
    //        if (AGCManager.instance._IsLogin)    //  게임센터에 로그인이 되어있는가
    //        {
    //            //AGCManager.instance.GameSaveForIOS();    //  데이터 저장
    //            AGCManager.instance.GameLoadForIOS();       //  데이터 로드
    //        }
    //        else
    //        {
    //            AGCManager.instance.Init();  //  로그인 시도

    //            //  로그인이 되면
    //            while (true)
    //            {
    //                if (AGCManager.instance._IsLogin)
    //                {
    //                    //AGCManager.instance.GameSaveForIOS();    //  데이터 저장
    //                    AGCManager.instance.GameLoadForIOS();       //  데이터 로드
    //                    break;
    //                }

    //                yield return null;
    //            }

    //            //  아이 클라우드 데이터 저장 완료
    //            while (true)
    //            {
    //                switch (_D_Load_PR)
    //                {
    //                    case DATALOAD_PROCESS_RESULT.NONE:
    //                        {
    //                            //  시도 조차 못함
    //                        }
    //                        break;
    //                    case DATALOAD_PROCESS_RESULT.SUCCESS:
    //                        {
    //                            //  데이터를 성공적으로 받아옴
    //                        }
    //                        break;
    //                    case DATALOAD_PROCESS_RESULT.FAIL:
    //                        {
    //                            //  로드 실패
    //                        }
    //                        break;
    //                }

    //                if (GameInfoManager.instance._IsAppleDataLoad)
    //                {
    //                    //  데이터 로드 완료
    //                    //GameInfoManager.instance._LoadPopup.SetActive(false);

    //                    //  여기서 상태에 따라 셋팅 해야 함!
    //                    //  모든 페이지 갱신
    //                    GameDataManager.SendProtocalMSG("RefreshPage");
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //    }

    //    yield return new WaitForSeconds(2.0f);

    //    GameInfoManager.instance._LoadPopup.SetActive(false);
    //}

    //IEnumerator LoginGoogle()
    //{
    //    //#if !UNITY_EDITOR && UNITY_ANDROID
    //    if (GameInfoManager.instance._IsOnline)
    //    {
    //        if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
    //        {
    //            //GameInfoManager.instance.SaveGame();    //  데이터 저장
    //            GPGSManager.instance.OnLoadFromCloud();     //  데이터 로드
    //        }
    //        else
    //        {
    //            GPGSManager.instance.InitializeGPGS();  //  로그인 시도

    //            //  로그인이 되면
    //            while (true)
    //            {
    //                if (Social.localUser.authenticated)
    //                {
    //                    //GameInfoManager.instance.SaveGame();    //  데이터 저장
    //                    GPGSManager.instance.OnLoadFromCloud();     //  데이터 로드
    //                    break;
    //                }

    //                yield return null;
    //            }

    //            //  구글 클라우드 데이터 로드 완료
    //            while (true)
    //            {
    //                if (GameInfoManager.instance._IsGoogleDataLoad)
    //                {
    //                    //  데이터 로드 완료
    //                    //GameInfoManager.instance._LoadPopup.SetActive(false);

    //                    //  여기서 상태에 따라 셋팅 해야 함!
    //                    //  모든 페이지 갱신
    //                    GameDataManager.SendProtocalMSG("RefreshPage");
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //    }

    //    //#endif
    //    yield return null;
    //}

    void CheckUserData()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
                    SoundManager.instance.AndroidSoundInit();
#elif UNITY_EDITOR

#endif
        SoundManager.instance.PlayBGM(BGMCLIP.BGM_MANU);
        CheckUserData_Define();

    }

    public void CheckUserData_Define()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        if (GameInfoManager.instance._IsFirstStart) //  앱 처음 시작
        {
            Debug.Log("First CheckUserData()...");

            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
        {

                Debug.Log("LoginGPGS  unity 1");
                GameInfoManager.instance.LoadGame();    //  구글 클라우드 데이터 로드
                Debug.Log("LoginGPGS  unity 2");

        GameInfoManager.instance._IsFirstStart = false;
                Debug.Log("First CheckUserData()...");
            }
            else
                StartCoroutine(ConfirmGPGSLogin());
        }

        StartGameApp();
#elif UNITY_EDITOR
        GameInfoManager.instance._IsFirstDataLoad = true;
        StartGameApp();
#endif
    }

    public void StartGameApp()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
                    SoundManager.instance.AndroidSoundInit();
#elif UNITY_EDITOR

#endif
        SoundManager.instance.PlayBGM(BGMCLIP.BGM_MANU);
        GameInfoManager.instance._GameMode = GameMode.NONE;
        if (PhotonNetwork.connected == true)
        {
            if (PhotonNetwork.room != null)
                PhotonNetwork.LeaveRoom();

            PhotonNetwork.Disconnect();
        }
        Time.timeScale = 1.0f;
        PAGE temp_State = GameInfoManager.instance._CurMenuState;
        string temp_page = "MainTitle";
        if (temp_State == PAGE.P_LOBBY)
        {
            temp_page = "Lobby";
            _EarthLight.SetActive(false);
        }
        else if (temp_State == PAGE.P_INFINITE)
        {
            temp_page = "Infinite";
            _EarthLight.SetActive(false);
        }
        else if (temp_State == PAGE.P_VS)
        {
            temp_page = "MultiPlay";



            _EarthLight.SetActive(false);
        }
        else
        {
            temp_State = PAGE.P_MAINTITLE;
            AndroidEscape.instance.CState = CurrentState.MAINMENU_PAGE;
            temp_page = "MainTitle";
        }

        switch (temp_State)
        {
            case PAGE.P_LOBBY: { AndroidEscape.instance.CState = CurrentState.STAGE_PAGE; } break;
            case PAGE.P_INFINITE: { AndroidEscape.instance.CState = CurrentState.INFINITY_PAGE; } break;
            case PAGE.P_VS: { AndroidEscape.instance.CState = CurrentState.MULTI_PAGE; } break;
            case PAGE.P_GARAGE: { AndroidEscape.instance.CState = CurrentState.GARAGE; } break;
        }

        foreach (GameObject panel in UIPages)
        {
            if (panel.name == "Lobby")
                _stagePage = panel;

            if (panel.name == temp_page)
            {
                panel.SetActive(true);
                _curPage = temp_State;
                _curObj = panel;
            }
            else
                panel.SetActive(false);
        }

        //  추가로 들어온 키가 있으면 애니메이션으로 보여줌
        OnAnimationAddingKey(temp_State);
    }

    IEnumerator PlayLogo()
    {
        float temp_alpha = 0.0f;
        //yield return new WaitForSeconds(0.5f);

        while (true)
        {
            temp_alpha += Time.smoothDeltaTime * 2.0f;
            _Logo.alpha = temp_alpha;

            if (temp_alpha >= 1.0f)
            {
                _Logo.alpha = 1.0f;
                break;
            }

            yield return null;
        }
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            temp_alpha -= Time.smoothDeltaTime * 2.0f;
            _Logo.alpha = temp_alpha;

            if (temp_alpha <= 0.0f)
                break;

            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        temp_alpha = 1.0f;

        while (true)
        {
            temp_alpha -= Time.smoothDeltaTime * 2.0f;
            _LogoBackGround.alpha = temp_alpha;

            if (temp_alpha <= 0.0f)
                break;

            yield return null;
        }

        StartGameApp();

        yield return new WaitForSeconds(0.5f);
        
        //CheckUserData();
        _LogoManagerObj.SetActive(false);

        //Application.LoadLevel("Main");
    }

    public GameObject _preObj = null;
    public GameObject _curObj = null;

    public void PageSelect(PAGE page)
    {
        _IsChangePage = true;

        _prePage = _curPage;
        _curPage = page;

        _preObj = null;
        _curObj = null;

        switch (_prePage)
        {
            case PAGE.P_MAINTITLE: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "MainTitle": { _preObj = panel; } break; } } } break;
            case PAGE.P_LOBBY: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "Lobby": { _preObj = panel; } break; } } } break;
            case PAGE.P_OPTION: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "Option": { _preObj = panel; } break; } } } break;
            case PAGE.P_CREDIT: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "Credit": { _preObj = panel; } break; } } } break;
            case PAGE.P_INFINITE: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "Infinite": { _preObj = panel; } break; } } } break;
            case PAGE.P_GARAGE: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "Garage": { _preObj = panel; } break; } } } break;
            case PAGE.P_VS: { foreach (GameObject panel in UIPages) { switch (panel.name) { case "MultiPlay": { _preObj = panel; } break; } } } break;
        }

        switch (page)
        {
            case PAGE.P_MAINTITLE: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "MainTitle": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_MAINTITLE; AndroidEscape.instance.CState = CurrentState.MAINMENU_PAGE; SetParticle(0.015f, 2000); } break; } } } break;
            case PAGE.P_LOBBY: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "Lobby": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_LOBBY; AndroidEscape.instance.CState = CurrentState.STAGE_PAGE; SetParticle(0.015f, 2000); } break; } } } break;
            case PAGE.P_OPTION: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "Option": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_OPTION; AndroidEscape.instance.CState = CurrentState.OPTION_PAGE; SetParticle(0.015f, 2000); } break; } } } break;
            case PAGE.P_CREDIT: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "Credit": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_CREDIT; AndroidEscape.instance.CState = CurrentState.NONE; SetParticle(0.015f, 2000); } break; } } } break;
            case PAGE.P_INFINITE: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "Infinite": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_INFINITE; AndroidEscape.instance.CState = CurrentState.INFINITY_PAGE; SetParticle(0.05f, 600); } break; } } } break;
            case PAGE.P_GARAGE: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "Garage": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_GARAGE; AndroidEscape.instance.CState = CurrentState.GARAGE; SetParticle(0.015f, 2000); } break; } } } break;
            case PAGE.P_VS: { foreach (GameObject panel in UIPages)
                    { switch (panel.name) { case "MultiPlay": { _curObj = panel; GameInfoManager.instance._CurMenuState = PAGE.P_VS; AndroidEscape.instance.CState = CurrentState.MULTI_PAGE; SetParticle(0.05f, 600); } break; } } } break;
        }

        //if (_preObj.name == "Lobby" && _curObj.name == "MainTitle")
        //    StartCoroutine(FadeChangePage_new(_preObj, _curObj));
        //else if (_preObj.name == "MainTitle" && _curObj.name == "Lobby")
        //    StartCoroutine(FadeChangePage_new(_preObj, _curObj));
        //else
        //    StartCoroutine(FadeChangePage_new(_preObj, _curObj));

        StartCoroutine(FadeChangePage_new(_preObj, _curObj));
    }

    void SetParticle(float startsize, int maxparticles)
    {
        _DustPS.Stop();

        //ParticleSystem.MainModule  temp_main = _DustPS.main;
        //ParticleSystem.MinMaxCurve minMaxCurve = temp_main.startSize; //Get Size
        //minMaxCurve.constant = startsize; //Modify Size
        //temp_main.startSize = minMaxCurve;

        _DustPS.startSize = startsize;
        _DustPS.maxParticles = maxparticles;
        _DustPS.Play();
    }

    IEnumerator FadeChangePage_new(GameObject pobj, GameObject cobj)
    {
        pobj.GetComponent<CPage>().OnEndPageEvent(cobj);
        yield return null;
        //yield return new WaitForSeconds(0.5f);
        //cobj.SetActive(false);
    }

    IEnumerator FadeChangePage_new2(GameObject pobj, GameObject cobj)
    {
        pobj.GetComponent<CPage>().OnEndPageEvent();
        yield return null;
        cobj.SetActive(true);
    }

    public void EndPage(GameObject obj)
    {
        obj.SetActive(false);
    }

    //IEnumerator _fadeChangePageProc;

    IEnumerator FadeChangePage(UIPanel prepanel, UIPanel curpanel)
    {
        curpanel.gameObject.SetActive(true);
        float temp_val = 0;
        while (true)
        {
            yield return null;

            temp_val = Time.smoothDeltaTime * 5.0f;// * 10.0f;
            prepanel.alpha -= temp_val;
            curpanel.alpha += temp_val;

            if (prepanel.alpha <= 0.0f)
            {
                prepanel.alpha = 0.0f;
                prepanel.gameObject.SetActive(false);
                break;
            }

            if (curpanel.alpha >= 1.0f)
            {
                curpanel.alpha = 1.0f;
                break;
            }
        }

        //_fadeChangePageProc = null;
    }

    public void ChangeMainTitlePage() { PageSelect(PAGE.P_MAINTITLE); }
    public void ChangeLobbyPage() { PageSelect(PAGE.P_LOBBY); }
    public void ChangeOptionPage() { PageSelect(PAGE.P_OPTION); }
    public void ChangeCreditPage() { PageSelect(PAGE.P_CREDIT); }
    public void ChangeInfinitePage() { PageSelect(PAGE.P_INFINITE); }
    public void ChangeGaragePage() { PageSelect(PAGE.P_GARAGE); }
    public void ChangeVSPage() { PageSelect(PAGE.P_VS); }

    public void InappInit()
    {
        InAppPurchaser.instance.OnInit();
    }

    public void OpenShop()
    {
        _ShopPopup.SetActive(true);
    }

    public UIPanel _CreditTex;
    public void ShowCredit()
    {
        _CreditTex.gameObject.SetActive(true);
        StartCoroutine(ShowCreditTex());
    }

    IEnumerator ShowCreditTex()
    {
        while (true)
        {
            _CreditTex.alpha += Time.smoothDeltaTime * 4.0f;

            if (_CreditTex.alpha >= 1.0f)
            {
                _CreditTex.alpha = 1.0f;
                break;
            }

            yield return null;
        }
    }

    public void ShowKryStore()
    {
        //GameObject temp_Shop = Resources.Load("Prefabs/UI/ShopPopup_T") as GameObject;
        //GameObject ClonShop = Instantiate(temp_Shop, new Vector3(0, 10, 0), Quaternion.identity);
        //ClonShop.transform.parent = _curObj.transform;
        //ClonShop.transform.localPosition = Vector3.one;
        //ClonShop.transform.localScale = Vector3.one;

        GameObject temp_Shop = Resources.Load("Prefabs/UI/ShopPopup_T2") as GameObject;
        GameObject ClonShop = Instantiate(temp_Shop, new Vector3(0, 0, 0), Quaternion.identity);
        ClonShop.transform.localPosition = Vector3.zero;
        ClonShop.transform.localScale = Vector3.one;
    }

    public bool _IsOnGarage = false;

    public void OnGaragePage()
    {
        if (_IsOnGarage)
        {
            return;
        }
        else
        {
            _IsOnGarage = true;

            if (_curPage == PAGE.P_VS)
                MultiLobby.instance.SetMultiInit();

            ChangeGaragePage();
        }
    }

    public void ExitCredit()
    {
        AndroidEscape.instance.CState = CurrentState.OPTION_PAGE;
        StartCoroutine(ExitCreditTex());
    }

    IEnumerator ExitCreditTex()
    {
        while (true)
        {
            _CreditTex.alpha -= Time.smoothDeltaTime * 4.0f;

            if (_CreditTex.alpha <= 0.0f)
            {
                _CreditTex.alpha = 0.0f;
                _CreditTex.gameObject.SetActive(false);
                break;
            }

            yield return null;
        }
    }

    protected override void OnDestroy() { base.OnDestroy(); }

    public void SetBgmOption()
    {
        if (LocalDatabase.instance.IsOnBGM == 1)
        {
            LocalDatabase.instance.IsOnBGM = 2;
        }
        else
        {
            LocalDatabase.instance.IsOnBGM = 1;
            SoundManager.instance.PlayBGM(BGMCLIP.BGM_MANU);
        }

        _OptionPage.RefreshOptionPage();

        //if (_OptionPage._IsBGMToggle)
        //    _OptionPage._IsBGMToggle = false;
        //else
        //    _OptionPage._IsBGMToggle = true;
    }

    public void SetEffectOption()
    {
        if (LocalDatabase.instance._IsOnEFM == 1)
        {
            LocalDatabase.instance.IsOnEFM = 2;
        }
        else
        {
            LocalDatabase.instance.IsOnEFM = 1;
        }

        _OptionPage.RefreshOptionPage();

        //if(_OptionPage._IsEffectToggle)
        //    _OptionPage._IsEffectToggle = false;
        //else
        //    _OptionPage._IsEffectToggle = true;
    }

    public void OnDestroyRT()
    {
        StartCoroutine(OnDestroyRT_());
    }

    public IEnumerator OnDestroyRT_()
    {
        yield return new WaitForSeconds(1.0f);
        GameObject temp_GarageRT = GameObject.Find("GarageRTexture(Clone)");
        DestroyImmediate(temp_GarageRT);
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

    public void OpenFaceBookPage()  //  페이스북 페이지
    {
        Application.OpenURL("https://www.facebook.com/Beeside-211901639286715/");
    }

    public void InAppBtn()  //  광고 인앱 결재 버튼
    {
        NoticePopup.instance.InAppPurchase = "Do you really want to buy it?";
    }

    public void GPGShowLank()   //  랭크 보기
    {
        //GPGSManager.instance.ShowSpecificLeaderboard();

#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowLeaderboard();
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.ShowIOSLeaderBoard();
#elif UNITY_EDITOR

#endif

    }

    public void GPGShowAchivement() //  업적 보기
    {
        Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      2      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowAchievement();
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.ShowIOSAchievements();
#elif UNITY_EDITOR

#endif

    }

    //public void SetCheatModeOn()
    //{
    //    GameInfoManager.instance._IsCheater = true;
    //    //UIRanking.instance.AddRanking(1000);
    //}

    public void SavingUserSkillData(SKILLTYPE _SkillType)
    {
        NetworkManager.instance.RenewalUserDataForSkill(_SkillType, false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.PageUp))
        {
            //TestTexture();
            //ConfirmIphoneX();
            //Getqldbf();

            Debug.Log("Setver Time : " + PhotonProtocol.instance.GetServerTime().ToString());
        }
    }

    void TestTexture()
    {
        //Texture[] texts = GameObject.FindObjectsOfTypeIncludingAssets(typeof(Texture)) as Texture[];
        Texture[] texts = Resources.FindObjectsOfTypeAll(typeof(Texture)) as Texture[];
        Debug.Log("---------------------------------------------------------------------------------------------------------------------------------------------");
        string strBig = "(Big)";

        int nCount = 0;
        uint nSumMem = 0;

        //List<>
        Debug.Log("AAAAAAAAAAAAAAAAAA  --  " + texts[0].ToString());
        //for (int i = 0; i < texts.Length; i++)
        //{

        //}

        foreach (Texture text in texts)
        {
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
        Debug.Log("---------------------------------------------------------------------------------------------------------------------------------------------");
        //            yield return new WaitForSeconds(1.0f);
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  추가 키 이펙트

    public Transform _LobbyKeyTrans;
    public Transform _InfinityKeyTrans;
    public Transform _MultiPlayKeyTrans;

    Transform _MainKeyObj;
    StringBuilder sb = new StringBuilder();
    string temp_CName = "";
    bool _IsKeyAnim = false;
    bool _IsAnimSnd = false;
    UILabel _KeyText;

    public void OnAnimationAddingKey(PAGE page)
    {
        if (GameInfoManager.instance._AccumulateKeys <= 0)
            return;

        if (page == PAGE.P_MAINTITLE || page == PAGE.P_CREDIT || page == PAGE.P_GARAGE || page == PAGE.P_OPTION || page == PAGE.P_NONE)
            return;

        //  현재 페이지에 따라 부모 Transform을 정해줌
        switch (page)
        {
            case PAGE.P_LOBBY: { _MainKeyObj = _LobbyKeyTrans; } break;
            case PAGE.P_INFINITE: { _MainKeyObj = _InfinityKeyTrans; } break;
            case PAGE.P_VS: { _MainKeyObj = _MultiPlayKeyTrans; } break;
        }

        //  라벨 정해줌
        //Transform temp_tr = _MainKeyObj.Find("Back").Find("NumTxt");
        //GameObject temp_obj = temp_tr.gameObject;
        //UILabel temp_lb = temp_obj.GetComponent<UILabel>();
        //_KeyText = temp_lb;

        _KeyText = _MainKeyObj.Find("Back").Find("NumTxt").gameObject.GetComponent<UILabel>();
        _MainKeyObj = _MainKeyObj.Find("Back").Find("KeyImg");

        //  데이터 베이스에 저장되어있는 열쇠에서 이전 메뉴에서 추가로 더해진 키의 갯수를 구해서 그만큼 올려줌.
        int temp_AddingKey = UserDataManager.instance._UserInfo._KeyMoney - GameInfoManager.instance._AccumulateKeys;
        _KeyText.text = temp_AddingKey.ToString();
        StartCoroutine(OnKeyCountAnimation(temp_AddingKey, GameInfoManager.instance._AccumulateKeys, UserDataManager.instance._UserInfo._KeyMoney));
    }

    IEnumerator OnKeyAnimSound()
    {
        _IsAnimSnd = true;

        while (true)
        {
            if (!_IsAnimSnd)
            {
                break;
            }

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETKEY);
#elif UNITY_EDITOR || UNITY_IOS
            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETKEY);
#endif
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator OnKeyEffect()
    {
        _IsKeyAnim = true;
        

        while (true)
        {
            if (!_IsKeyAnim)
            {
                _IsAnimSnd = false;
                break;
            }

            GameObject temp_keyEff = MenuPoolManager.instance.Instantiate("MenuKeyEffect");
            temp_keyEff.transform.parent = _MainKeyObj;
            temp_keyEff.transform.localPosition = new Vector3(-204.0f, -50.2f, 0);
            temp_keyEff.transform.localScale = Vector3.one;
            temp_keyEff.SetActive(true);

            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator OnKeyCountAnimation(int prekeycnt, int addkeycnt, int curkeycnt)
    {
        float temp_keycnt = prekeycnt;
        float temp_maxNum = 0;

        //if (addkeycnt <= 5)
        //    temp_maxNum = addkeycnt * 0.8f;
        //else
        //    temp_maxNum = addkeycnt * 0.017f;

        temp_maxNum = addkeycnt * 0.017f;

        StartCoroutine(OnKeyEffect());
        StartCoroutine(OnKeyAnimSound());

        //yield return new WaitForSeconds(0.5f);

        while (true)
        {
            if (temp_keycnt >= curkeycnt)
            {
                _IsKeyAnim = false;
                temp_keycnt = curkeycnt;
                sb.Length = 0;
                temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
                _KeyText.text = temp_CName;
                break;
            }

            temp_keycnt += temp_maxNum;
            sb.Length = 0;
            temp_CName = sb.AppendFormat("{0}", (int)temp_keycnt).ToString();
            _KeyText.text = temp_CName;

            yield return null;
        }
    }
}
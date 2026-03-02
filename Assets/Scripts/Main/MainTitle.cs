using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainTitle : CPage
{
    //public GameObject _IsDeveloper;
    //public GameObject _RankResetBtn;

    public GameObject _MainPropObj;
    public GameObject _CarObj;
    public GameObject _MainLight;
    public GameObject _MainMenuCamera;

    public GameObject _StartBtn;
    public TweenPosition _StartTweenPosition;
    public GameObject _InfinityBtn;
    public TweenPosition _InfinityTweenPosition;
    public GameObject _MultiplayBtn;
    public TweenPosition _MultiplayTweenPosition;

    public GameObject _TitleLogo;
    public TweenPosition _TitleLogoTweenPosition;
    public GameObject _EarthObj;
    public TweenPosition _EarthObjTweenPosition;

    public GameObject _GoogleAchiBtn;
    public GameObject _GoogleLeaderBtn;
    public GameObject _AppleGameCenterBtn;

    public UILabel _StageLabel;
    public UILabel _VSLabel;
    public UILabel _InfinityLabel;

    bool _IsFirstMain = true;
    float temp_h = 22.83877f; //22.83877f 13.4f

    //TweenPosition _TempPosition = null;

    void OnEnable()
    {
        //if (GameInfoManager.instance._IsCheater)
        //{
        //    _IsDeveloper.SetActive(true);
        //    _RankResetBtn.SetActive(true);
        //}
        //else
        //{
        //    _IsDeveloper.SetActive(false);
        //    _RankResetBtn.SetActive(false);
        //}

#if !UNITY_EDITOR && UNITY_ANDROID
        _GoogleAchiBtn.SetActive(true);
        _GoogleLeaderBtn.SetActive(true);
        _AppleGameCenterBtn.SetActive(false);
#elif !UNITY_EDITOR && UNITY_IOS
        _GoogleAchiBtn.SetActive(false);
        _GoogleLeaderBtn.SetActive(false);
        _AppleGameCenterBtn.SetActive(true);
#elif UNITY_EDITOR
        _GoogleAchiBtn.SetActive(true);
        _GoogleLeaderBtn.SetActive(true);
        _AppleGameCenterBtn.SetActive(true);
#endif

        if (_IsFirstMain)
        {
            StartCoroutine(StartPageEvent());
            _IsFirstMain = false;
        }
        else
            StartCoroutine(ReturnPageEvent());

        GameDataManager.instance.SetTextLanguage(_StageLabel, 0);
        GameDataManager.instance.SetTextLanguage(_VSLabel, 1);
        GameDataManager.instance.SetTextLanguage(_InfinityLabel, 2);
    }

    private void OnDisable()
    {
        Debug.Log("^6666666666666666666666666");
    }

    public void PositionFinished()
    {
        _StartBtn.GetComponent<UISprite>().alpha = 1.0f;
    }

    protected override IEnumerator StartPageEvent()
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 680, 0);
        _StartTweenPosition.to = new Vector3(0, 72, 0);
        _StartTweenPosition.delay = 0.5f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.from = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.to = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.5f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.from = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.to = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.5f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 807, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.delay = 0.5f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.5f;
        _EarthObjTweenPosition.ResetToBeginning();

        _StartBtn.gameObject.SetActive(false);
        _InfinityBtn.gameObject.SetActive(false);
        _MultiplayBtn.gameObject.SetActive(false);
        _TitleLogo.gameObject.SetActive(false);
        _EarthObj.gameObject.SetActive(false);

        _BackGround.alpha = 1.0f;

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime;

            if (_BackGround.alpha <= 0.0f)
                break;
            else if (_BackGround.alpha <= 0.7f)
            {
                _MainPropObj.SetActive(true);
                _CarObj.SetActive(true);
                _MainLight.SetActive(true);
                _MainMenuCamera.SetActive(true);

                _StartBtn.gameObject.SetActive(true);
                _InfinityBtn.gameObject.SetActive(true);
                _MultiplayBtn.gameObject.SetActive(true);
                _TitleLogo.gameObject.SetActive(true);
                _EarthObj.gameObject.SetActive(true);

                _StartBtn.GetComponent<TweenAlpha>().PlayForward();
                _StartTweenPosition.PlayForward();
                _InfinityBtn.GetComponent<TweenAlpha>().PlayForward();
                _InfinityTweenPosition.PlayForward();
                _MultiplayBtn.GetComponent<TweenAlpha>().PlayForward();
                _MultiplayTweenPosition.PlayForward();
                _TitleLogo.GetComponent<TweenAlpha>().PlayForward();
                _TitleLogoTweenPosition.PlayForward();
                _EarthObjTweenPosition.PlayForward();
            }

            yield return null;
        }
    }

    protected override IEnumerator ReturnPageEvent()
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 250, 0);
        _StartTweenPosition.to = new Vector3(0, 72, 0);
        _StartTweenPosition.delay = 0.0f;
        _StartTweenPosition.duration = 0.1f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.from = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.to = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.0f;
        _InfinityTweenPosition.duration = 0.1f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.from = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.to = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.0f;
        _MultiplayTweenPosition.duration = 0.1f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 580, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.delay = 0.0f;
        _TitleLogoTweenPosition.duration = 0.1f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        //_EarthObj.GetComponent<TweenPosition>().from = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, -2, 17.06f);
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.0f;
        _EarthObjTweenPosition.duration = 0.1f;
        _EarthObjTweenPosition.ResetToBeginning();

        _MainPropObj.SetActive(true);
        _CarObj.SetActive(true);
        _MainLight.SetActive(true);
        _MainMenuCamera.SetActive(true);

        _StartBtn.gameObject.SetActive(true);
        _InfinityBtn.gameObject.SetActive(true);
        _MultiplayBtn.gameObject.SetActive(true);
        _TitleLogo.gameObject.SetActive(true);
        _EarthObj.gameObject.SetActive(true);

        _StartTweenPosition.PlayForward();
        _InfinityTweenPosition.PlayForward();
        _MultiplayTweenPosition.PlayForward();
        _TitleLogoTweenPosition.PlayForward();
        _EarthObjTweenPosition.PlayForward();

        _BackGround.alpha = 1.0f;

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 15.0f;

            if (_BackGround.alpha <= 0.0f)
                break;
            else if (_BackGround.alpha <= 0.7f)
            {

            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent()
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 72, 0);
        _StartTweenPosition.to = new Vector3(0, 680, 0);
        _StartTweenPosition.delay = 0.0f;
        _StartTweenPosition.duration = 0.4f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.from = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.to = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.0f;
        _InfinityTweenPosition.duration = 0.4f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.from = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.to = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.0f;
        _MultiplayTweenPosition.duration = 0.4f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 807, 0);
        _TitleLogoTweenPosition.delay = 0.0f;
        _TitleLogoTweenPosition.duration = 0.4f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.0f;
        _EarthObjTweenPosition.duration = 0.2f;
        _EarthObjTweenPosition.ResetToBeginning();

        //  스타트 트윈
        _StartTweenPosition.PlayForward();
        _InfinityTweenPosition.PlayForward();
        _MultiplayTweenPosition.PlayForward();
        _TitleLogoTweenPosition.PlayForward();
        _EarthObjTweenPosition.PlayForward();

        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 7.5f;

            if (_BackGround.alpha >= 1.0f)
            {
                _MainPropObj.SetActive(false);
                _CarObj.SetActive(false);
                _MainLight.SetActive(false);
                _MainMenuCamera.SetActive(false);

                MainMenu.instance.ChangeLobbyPage();
                break;
            }

            yield return null;
        }

        MainMenu.instance.EndPage(gameObject);
    }


    protected override IEnumerator EndPageEvent(GameObject obj)
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 72, 0);
        _StartTweenPosition.to = new Vector3(0, 680, 0);
        _StartTweenPosition.delay = 0.0f;
        _StartTweenPosition.duration = 0.4f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.from = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.to = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.0f;
        _InfinityTweenPosition.duration = 0.4f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.from = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.to = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.0f;
        _MultiplayTweenPosition.duration = 0.4f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 807, 0);
        _TitleLogoTweenPosition.delay = 0.0f;
        _TitleLogoTweenPosition.duration = 0.4f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.0f;
        _EarthObjTweenPosition.duration = 0.7f;
        _EarthObjTweenPosition.ResetToBeginning();

        //  스타트 트윈
        _StartTweenPosition.PlayForward();
        _InfinityTweenPosition.PlayForward();
        _MultiplayTweenPosition.PlayForward();
        _TitleLogoTweenPosition.PlayForward();
        _EarthObjTweenPosition.PlayForward();

        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 7.5f;

            //if (_BackGround.alpha >= 0.3f)
            //{ 
            //    obj.SetActive(true);
            //}

            if (_BackGround.alpha >= 1.0f)
            {
                _MainPropObj.SetActive(false);
                _CarObj.SetActive(false);
                _MainLight.SetActive(false);
                _MainMenuCamera.SetActive(false);

                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
                if (!obj.activeSelf)
                {
                    Debug.Log("77777777777777777777777777777777");
                    obj.SetActive(true);
                }
            }

            yield return null;
        }

        MainMenu.instance.EndPage(gameObject);
    }

    public void ChangeStageMenu()
    {
        //if (GameInfoManager.instance._IsFirstDataLoad)
        MainMenu.instance.ChangeLobbyPage();
    }

    IEnumerator ChangeStageAnimation()
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 72, 0);
        _StartTweenPosition.to = new Vector3(0, 680, 0);
        _StartTweenPosition.delay = 0.0f;
        _StartTweenPosition.duration = 0.2f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.to = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.from = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.0f;
        _InfinityTweenPosition.duration = 0.2f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.to = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.from = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.0f;
        _MultiplayTweenPosition.duration = 0.2f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 807, 0);
        _TitleLogoTweenPosition.delay = 0.0f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.0f;
        _EarthObjTweenPosition.ResetToBeginning();

        //  스타트 트윈
        _StartBtn.GetComponent<TweenPosition>().PlayForward();
        _InfinityBtn.GetComponent<TweenPosition>().PlayForward();
        _MultiplayTweenPosition.PlayForward();
        _TitleLogoTweenPosition.PlayForward();
        _EarthObjTweenPosition.PlayForward();

        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 15.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                _MainPropObj.SetActive(false);
                _CarObj.SetActive(false);
                _MainLight.SetActive(false);
                _MainMenuCamera.SetActive(false);

                MainMenu.instance.ChangeLobbyPage();

                break;
            }

            yield return null;
        }
    }

    public void ResetTween()
    {
        //  스타트 버튼
        _StartTweenPosition.from = new Vector3(0, 680, 0);
        _StartTweenPosition.to = new Vector3(0, 72, 0);
        _StartTweenPosition.delay = 0.5f;
        _StartTweenPosition.ResetToBeginning();

        //  무한모드 버튼
        _InfinityTweenPosition.from = new Vector3(-530, -110.5f, 0);
        _InfinityTweenPosition.to = new Vector3(0, -110.5f, 0);
        _InfinityTweenPosition.delay = 0.5f;
        _InfinityTweenPosition.ResetToBeginning();

        //  멀티모드 버튼
        _MultiplayTweenPosition.from = new Vector3(530, -18.91f, 0);
        _MultiplayTweenPosition.to = new Vector3(0, -18.91f, 0);
        _MultiplayTweenPosition.delay = 0.5f;
        _MultiplayTweenPosition.ResetToBeginning();

        //  타이틀 로고
        _TitleLogoTweenPosition.from = new Vector3(8.5f, 807, 0);
        _TitleLogoTweenPosition.to = new Vector3(8.5f, 330, 0);
        _TitleLogoTweenPosition.delay = 0.5f;
        _TitleLogoTweenPosition.ResetToBeginning();

        //  3D 구
        _EarthObjTweenPosition.from = new Vector3(-11.52448f, -8, 17.06f);
        _EarthObjTweenPosition.to = new Vector3(-11.52448f, temp_h, 17.06f);
        _EarthObjTweenPosition.delay = 0.5f;
        _EarthObjTweenPosition.ResetToBeginning();

        //  스타트 트윈
        _StartTweenPosition.PlayForward();
        _InfinityTweenPosition.PlayForward();
        _MultiplayTweenPosition.PlayForward();
        _TitleLogoTweenPosition.PlayForward();
        _EarthObjTweenPosition.PlayForward();

        _BackGround.alpha = 0.0f;
    }

    public void ResetPrologue()
    {
        LocalDatabase.instance.SetPrologue(true);
    }

    public void RankReset()
    {
        GameInfoManager.instance.AllDataReset();
    }

    public void SetRankAdd()
    {
        UIRanking.instance.AddRanking(10);
    }

    public void OnGoogleAchievement()
    {
        Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");

        if (NetworkManager.instance.CheckNetwork())     //  네트워크 연결이 되어 있는가?
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
                MainMenu.instance.GPGShowAchivement();
            else
                MainMenu.instance.OnLoginProcessing(LOGINTYPE.LOGIN_ACHIEVEMENT);
#elif !UNITY_EDITOR && UNITY_IOS
            //Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_1      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  " + AGCManager.instance._IsLogin.ToString());
            //if (AGCManager.instance._IsLogin)  //  AGC 로그인 (애플 게임센터)
            //{
            //Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_2      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  " + AGCManager.instance._IsLogin.ToString());
            //    MainMenu.instance.GPGShowAchivement();
            //}
            //else
            //{
            //Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      1_3      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  ");
            //    MainMenu.instance.OnLoginProcessing(LOGINTYPE.LOGIN_ACHIEVEMENT);
            //}

            MainMenu.instance.GPGShowAchivement();
#endif

        }
        else    //  네트워크 연결이 되어있지 않음
        {
            ShowToastPopup();
        }
    }

    public void OnGoogleRanking()
    {
        if (NetworkManager.instance.CheckNetwork())
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
                MainMenu.instance.GPGShowLank();
            else
                MainMenu.instance.OnLoginProcessing(LOGINTYPE.LOGIN_LANK);
#elif !UNITY_EDITOR && UNITY_IOS
            //if (AGCManager.instance._IsLogin)  //  AGC 로그인 (애플 게임센터)
            //    MainMenu.instance.GPGShowLank();
            //else
            //    MainMenu.instance.OnLoginProcessing(LOGINTYPE.LOGIN_LANK);
            
            MainMenu.instance.GPGShowLank();
#endif

        }
        else
        {
            ShowToastPopup();
        }
    }
    public void OptionPage() { MainMenu.instance.ChangeOptionPage(); }
    public void StageStart()
    {
        ////  프롤로그
        //if (LocalDatabase.instance._IsOnPrologue == 1)
        //    StartCoroutine(StartGame());
        //else
        //{
        //    MainMenu.instance.ChangeLobbyPage();
        //    tweenscale.ResetToBeginning();
        //}

        if (LocalDatabase.instance._IsOnPrologue == 1)
        {
            LocalDatabase.instance.IsOnPrologue = 2;
            SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);
        }

        //SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);
        MainMenu.instance.ChangeLobbyPage();
    }

    public void InfinityStart()
    {
        ////  프롤로그
        //if (LocalDatabase.instance._IsOnPrologue == 1)
        //    StartCoroutine(StartGame());
        //else
        //{
        //    MainMenu.instance.ChangeLobbyPage();
        //    tweenscale.ResetToBeginning();
        //}
        if (LocalDatabase.instance._IsOnPrologue == 1)
        {
            LocalDatabase.instance.IsOnPrologue = 2;
            SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);
        }

        MainMenu.instance.ChangeInfinitePage();
    }

    public void MultiStart()
    {
        if (LocalDatabase.instance._IsOnPrologue == 1)
        {
            LocalDatabase.instance.IsOnPrologue = 2;
            SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);
        }

        MainMenu.instance.ChangeVSPage();

        //if (!GameInfoManager.instance._IsOnline)
        //{
        //    NoticePopup.instance._NetworkType = NoticePopup.NETCHECK_TYPE.MULTIPLAY;
        //    NoticePopup.instance.NetworkChecker = "Please check your network connection.";
        //}
        //else
        //{
        //    if (LocalDatabase.instance._IsOnPrologue == 1)
        //    {
        //        LocalDatabase.instance.IsOnPrologue = 2;
        //        SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);
        //    }

        //    MainMenu.instance.ChangeVSPage();
        //}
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
}

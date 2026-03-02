using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InfinitePage : CPage
{
    //public GameObject _UILoading;
    //public UIPanel _LoadingPanel;

    public UILabel _LTip;

    public GameObject _InfiMapObj;

    public GameObject _PrevBtn;
    public GameObject _OptionBtn;
    public UIPanel _ShopBtn;
    public UIPanel _InfiInfo;

    public bool _IsStartInfinity = false;
    public UILabel _LoadingTipTxt;

    public UILabel _KeyText;

    //  마일
    public UILabel _BestMilesTxt;
    public UILabel _TotalMilesTxt;

    //  마일 표시기
    public Transform _ScoreMileObj;
    public UIPanel temp_panel;

    public GameObject _Camera;

    //  
    public UILabel _BestTitle;
    public UILabel _TotalTitle;
    public UILabel _StartTitle;

    public SplineWalkerForInfi _InfiCar;

    void OnEnable()
    {
        //temp_panel.Refresh();
        //_UIRank.SetActive(true);
        //_UILoading.SetActive(false);
        //_InfiMapObj.SetActive(true);

        _InfiCar.SetCostomParts();

        GameInfoManager.instance._IsPause = false;
        StartCoroutine(StartPageEvent());
        Init();
    }

    void OnDisable()
    {
        if(_InfiMapObj != null)
            _InfiMapObj.SetActive(false);
    }

    void Init()
    {
        //_UIRanking.Open();
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();
        _BestMilesTxt.text = string.Format("{0:n1}", UserDataManager.instance._UserInfo._InfiBestMiles);
        _TotalMilesTxt.text = string.Format("{0:n1}", UserDataManager.instance._UserInfo._InfiTotalMiles);

        //  번역
        GameDataManager.instance.SetTextLanguage(_BestTitle, 9);
        GameDataManager.instance.SetTextLanguage(_TotalTitle, 10);
        GameDataManager.instance.SetTextLanguage(_StartTitle, 11);

        Vector3 temp_pos = _ScoreMileObj.localPosition;

        if (UserDataManager.instance._UserInfo._InfiBestMiles >= 1000)
            temp_pos.x = 115.8f;
        else if (UserDataManager.instance._UserInfo._InfiBestMiles >= 100)
            temp_pos.x = 70.3f;
        else if (UserDataManager.instance._UserInfo._InfiBestMiles >= 10)
            temp_pos.x = 39.2f;
        else
            temp_pos.x = 15.1f;

        _ScoreMileObj.localPosition = temp_pos;
    }

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;

        _InfiMapObj.SetActive(true);
        _Camera.SetActive(false);

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
            {
                break;
            }
            else if (_BackGround.alpha <= 0.95f)
            {
                _Camera.SetActive(true);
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

    public void StartInfinity()
    {
        GameInfoManager.instance._GameMode = GameMode.INFINITY;
        GameInfoManager.instance._mCurStage = 1;
        StartCoroutine("StartGame");
    }

    public UISprite slider;
    public UILabel _text;
    WaitForSeconds _wait = new WaitForSeconds(1.0f);
    public bool _IsTutorialShow = false;
    IEnumerator StartGame()
    {
        //  로딩팁 수정
        //int temp_num = Random.Range(0, GameDataManager.instance._LoadingTipData.Count);
        //_LTip.text = GameDataManager.instance._LoadingTipData[temp_num]._texteng;

        //_LoadingPanel.alpha = 0.0f;
        //_UILoading.SetActive(true);

        slider.fillAmount = 0.0f;
        GameDataManager.instance.SetTextLanguage(_text, 12);

        //yield return _wait;

        //if (!GameInfoManager.instance._IsShowTutorial)
        //{
        //    GameInfoManager.instance._IsShowTutorial = true;

        //    Application.LoadLevelAdditive("Tutorial");

        //    while (true)
        //    {
        //        if (_IsTutorialShow)
        //            break;

        //        yield return null;
        //    }
        //}

        //while (true)
        //{
        //    _LoadingPanel.alpha += Time.smoothDeltaTime * 2.5f;

        //    if (_LoadingPanel.alpha >= 1.0f)
        //    {
        //        _LoadingPanel.alpha = 1.0f;
        //        break;
        //    }

        //    yield return null;
        //}

        AsyncOperation async = SceneManager.LoadSceneAsync("NewInGame");
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            float temp_progress = async.progress;

            slider.fillAmount = temp_progress;
            //int temp_persent = (int)(temp_progress * 100);
            //_text.text = string.Format("{0}%", temp_persent.ToString());

            if (temp_progress == 0.9f)
            {
                slider.fillAmount = 1.0f;
                //_text.text = "100%";
                yield return _wait;

                async.allowSceneActivation = true;
            }

            yield return true;
        }

        yield return _wait;
    }

    public UILabel _test;
    public void Test()
    {
        _test.text = "@@@@@@@@@";
    }

    public void SetLoadingTipText()
    {
        int temp_num = Random.Range(630, 652);
        GameDataManager.instance.SetTextLanguage(_LoadingTipTxt, temp_num);
    }

    void RefreshPage()
    {
        Debug.Log("PageName = InfinityPage");
        Init();
    }

    public void OnBackPage()
    {
        MainMenu.instance.ChangeMainTitlePage();
    }

    void ResetUserkeyInfo()
    {
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();
    }
}

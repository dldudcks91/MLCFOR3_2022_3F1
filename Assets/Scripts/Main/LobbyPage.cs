using UnityEngine;
using System.Collections;

public class LobbyPage : CPage
{
    public GameObject _StageCamera;

    public GameObject _StageRoadObj;
    public GameObject _StagePlayerCarObj;
    public GameObject _StageMapObj;

    public GameObject _PrevBtn;
    public GameObject _OptionBtn;
    public UIPanel _ShopBtn;

    public StageMap _mStageMap;
    //public GameObject _StagePopup;

    public UILabel _LoadingTipTxt;

    public GameObject _Text_s;

    public UILabel _KeyText;
    public UILabel _LoadingTxt;
    public SplineWalker _StageCar;
    void OnEnable()
    {
        GameInfoManager.instance._IsPause = false;

        //  
        _StageCar.SetCostomParts();

        //_StagePopup.SetActive(false);
        ResetBtnAlpha();
        StartCoroutine(StartPageEvent());

        //  업적 정보 갱신 및 초기화
        Init();
    }

    void Init()
    {
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();
        Debug.Log("Lobbypage Init() ... 6");
        _mStageMap.SetStageMap();   //  맵 갱신

        //  번역
        GameDataManager.instance.SetTextLanguage(_LoadingTxt, 12);
        
    }

    void OnDisable()
    {
        if(_StageRoadObj != null)
            _StageRoadObj.SetActive(false);
        if(_StagePlayerCarObj != null)
            _StagePlayerCarObj.SetActive(false);
        if(_StageMapObj != null)
            _StageMapObj.SetActive(false);
    }

    public void ResetBtnAlpha()
    {
        _PrevBtn.GetComponent<UISprite>().alpha = 1.0f;
        _OptionBtn.GetComponent<UISprite>().alpha = 1.0f;
        //_ShopBtn.GetComponent<UISprite>().alpha = 0.7f;
        _ShopBtn.alpha = 1.0f;

        _PrevBtn.GetComponent<BoxCollider>().enabled = true;
        _OptionBtn.GetComponent<BoxCollider>().enabled = true;
        //_ShopBtn.GetComponent<BoxCollider>().enabled = true;
        //_ShopBtn.transform.Find("Button").GetComponent<BoxCollider>().enabled = true;

        _ShopBtn.transform.Find("Back").transform.Find("Button").GetComponent<BoxCollider>().enabled = true;
    }

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;
        _StageCamera.SetActive(false);

        _StageRoadObj.SetActive(true);
        _StagePlayerCarObj.SetActive(true);
        _StageMapObj.SetActive(true);

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
                break;
            else if (_BackGround.alpha <= 0.95f)
                _StageCamera.SetActive(true);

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
                _StageRoadObj.SetActive(false);
                _StagePlayerCarObj.SetActive(false);
                _StageMapObj.SetActive(false);

                MainMenu.instance.EndPage(gameObject);
                break;
            }
            else if (_BackGround.alpha >= 0.7f) { }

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

    public void SetLoadingTipText()
    {
        int temp_num = Random.Range(600, 629);
        GameDataManager.instance.SetTextLanguage(_LoadingTipTxt, temp_num);
    }

    void RefreshPage()
    {
        Debug.Log("PageName = LobbyPage");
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

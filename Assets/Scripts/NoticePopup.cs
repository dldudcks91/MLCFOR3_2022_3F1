using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoticePopup : MonoBehaviour
{
    enum NPOPUP_TYPE
    {
        START_NETWORK,
        BILLING_POPUP,
        ADS_PAUSE,
        APP_EXIT,
        SHOP_NETWORK,
    }

    public enum NETCHECK_TYPE
    {
        NONE,
        STARTAPP,
        SAVEDATA,
        ADS_SKIP,
        ADS_NOSKIP,
        STAGELOBBY,
        GARAGE,
        INFINITY,
        MULTIPLAY,
    }

    public NETCHECK_TYPE _NetworkType = NETCHECK_TYPE.NONE;

    private static NoticePopup m_Instance = null;

    public UILabel _Text;

    public GameObject _NetWork;
    public UILabel _NText;

    public GameObject _ADsPopup;

    public GameObject _BillingPopup;
    public UILabel _BText;

    public GameObject _ExitPopup;

    public GameObject _MOKBtn;
    public GameObject _MCancelBtn;
    public GameObject _MExitBtn;

    public UILabel _OKTxt;
    public UILabel _CancelTxt;
    public UILabel _ExitTxt;

    public UILabel _BillOKTxt;
    public UILabel _BillCanelTxt;

    public UILabel _ExitInfoTxt;
    public UILabel _ExitOKTxt;
    public UILabel _ExitCancelTxt;

    public UILabel _TitleBillingTxt;

    public GameObject _NetworkShop;
    public UILabel _NetworkTxt;

    public static NoticePopup instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = GameObject.FindObjectOfType(typeof(NoticePopup)) as NoticePopup;

                if (m_Instance == null)
                {
                    GameObject notice = Resources.Load("Prefabs/UI/Popup") as GameObject;
                    GameObject noticeClon = Instantiate(notice) as GameObject;
                    noticeClon.transform.position = Vector3.zero;
                    noticeClon.transform.rotation = Quaternion.identity;
                    m_Instance = noticeClon.GetComponent<NoticePopup>();
                }
            }

            return m_Instance;
        }
    }

    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this as NoticePopup;
        }
    }

    void SetPopupType(NPOPUP_TYPE type)
    {
        _BillingPopup.SetActive(false);
        _NetWork.SetActive(false);
        _ADsPopup.SetActive(false);

        _MOKBtn.SetActive(true);
        _MCancelBtn.SetActive(true);
        _MExitBtn.SetActive(false);

        _ExitPopup.SetActive(false);

        switch (type)
        {
            case NPOPUP_TYPE.BILLING_POPUP: { _BillingPopup.SetActive(true); } break;
            case NPOPUP_TYPE.START_NETWORK: { _NetWork.SetActive(true); } break;
            case NPOPUP_TYPE.ADS_PAUSE: { _ADsPopup.SetActive(true); } break;
            case NPOPUP_TYPE.APP_EXIT: { _ExitPopup.SetActive(true); } break;
            case NPOPUP_TYPE.SHOP_NETWORK: { _NetworkShop.SetActive(true); } break;
        }
    }

    void SetBtn(NPOPUP_TYPE type)
    {
        switch (type)
        {
            case NPOPUP_TYPE.BILLING_POPUP:
                {

                }
                break;

            case NPOPUP_TYPE.START_NETWORK:
                {

                }
                break;

            case NPOPUP_TYPE.ADS_PAUSE:
                {

                }
                break;
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  네트워트 팝업
    public string NetworkChecker
    {
        get { return _NText.text; }
        set
        {
            GameInfoManager.instance._NetworkCheckCnt = 0;
            //            _NText.text = value;
            //_NText.text = "오프라인에서는 게임 안됨. 다시 해볼래?";
            GameDataManager.instance.SetTextLanguage(_NText, 701);

            if (_NText.text == "")
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);

            GameInfoManager.instance._IsActive = true;
            ScaleAnimation(_NetWork.transform);
            SetPopupType(NPOPUP_TYPE.START_NETWORK);
        }
    }

    public void CancelBtn()
    {
        GameInfoManager.instance._IsActive = false;
        GameInfoManager.instance._NetworkCheckCnt = 0;
        Destroy(gameObject);
    }

    public void ExitBtn()
    {
        Application.Quit();
    }

    public void CheckNetwork()
    {
        GameDataManager.instance.SetTextLanguage(_OKTxt, 704);
        GameDataManager.instance.SetTextLanguage(_CancelTxt, 705);
        GameDataManager.instance.SetTextLanguage(_ExitTxt, 704);

        if (GameInfoManager.instance._NetworkCheckCnt >= 3)
            Application.Quit();
        else
        {
            Debug.Log("############ 1 ############" + GameInfoManager.instance._NetworkCheckCnt.ToString());
            GameInfoManager.instance._NetworkCheckCnt++;
            Debug.Log("############ 2 ############" + GameInfoManager.instance._NetworkCheckCnt.ToString());
            if (GameInfoManager.instance._NetworkCheckCnt >= 3)
            {
                _MOKBtn.SetActive(false);
                _MExitBtn.SetActive(true);
                //_NText.text = "연결 할 수가 없어. 앱 종료할래?";
                GameDataManager.instance.SetTextLanguage(_NText, 702);
            }
            else
            {
                //_NText.text = "오프라인에서는 게임 안됨. 다시 해볼래?";
                GameDataManager.instance.SetTextLanguage(_NText, 701);
            }
        }

        //  인터넷 연결 확인
        NetworkReachability temp_NR = Application.internetReachability;

        switch (temp_NR)
        {
            case NetworkReachability.NotReachable:
                {
                    StartCoroutine(CheckNetworking());  //  No
                }
                break;

            case NetworkReachability.ReachableViaCarrierDataNetwork:
            case NetworkReachability.ReachableViaLocalAreaNetwork:
                {
                    switch (_NetworkType)
                    {
                        case NETCHECK_TYPE.STARTAPP:
                            {
                                MainMenu.instance.StartApp();
                            }
                            break;

                        case NETCHECK_TYPE.SAVEDATA:
                            {
                                GameManager.instance._IsGamePlaying = true;
                                NetworkManager.instance.EenewalUserData();  //  데이터 갱신
                            }
                            break;

                        case NETCHECK_TYPE.ADS_SKIP:
                            {
                                if (!UserDataManager.instance._UserInfo._IsNoADs)
                                {
                                    //  광고차 광고 시청
                                    //ADsManager.instance.ShowSkipedAds(ADsManager.ADsTYPE.ADSCAR);
                                    //ADsManager.instance.ShowADsCarCrushAds(ADsManager.ADsTYPE.ADSCAR);
                                }

                                GameManager.instance._IsGamePlaying = true;
                                
                            }
                            break;

                        case NETCHECK_TYPE.ADS_NOSKIP:
                            {
                                if (!UserDataManager.instance._UserInfo._IsNoADs)
                                {
                                    if (GameInfoManager.instance.ShowADsCount())
                                    {
                                        GameManager.instance._IsGamePlaying = true;
                                        //  플레이 횟수 광고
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
                                else
                                {
                                    GameManager.instance._IsGamePlaying = true;
                                }
                            }
                            break;

                        case NETCHECK_TYPE.INFINITY:
                        case NETCHECK_TYPE.GARAGE:
                        case NETCHECK_TYPE.MULTIPLAY:
                        case NETCHECK_TYPE.STAGELOBBY:
                            {
                                GameInfoManager.instance._IsOnline = true;
                                Debug.Log("!\\\\\\\\\\ 1 \\\\\\\\\\!");
                                MainMenu.instance.CheckNetwork_GPGLogin();
                            }
                            break;

                            //case NETCHECK_TYPE.STAGELOBBY:
                            //    {
                            //        MainMenu.instance.CheckNetwork_GPGLogin();
                            //    }
                            //    break;

                            //case NETCHECK_TYPE.GARAGE:
                            //    {
                            //    }
                            //    break;

                            //case NETCHECK_TYPE.INFINITY:
                            //    {
                            //    }
                            //    break;

                            //case NETCHECK_TYPE.MULTIPLAY:
                            //    {
                            //    }
                            //    break;
                    }

                    GameInfoManager.instance._NetworkCheckCnt = 0;
                    NoticePopup.instance._NetworkType = NETCHECK_TYPE.NONE;
                    GameInfoManager.instance._IsActive = false;
                    gameObject.SetActive(false);
                }
                break;
        }
    }

    IEnumerator CheckNetworking()
    {
        _NetWork.SetActive(false);
        yield return new WaitForSeconds(0.3f);
        _NetWork.SetActive(true);
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  네트워트 팝업
    public string NetworkCheckerForShop
    {
        get { return _NText.text; }
        set
        {
            GameDataManager.instance.SetTextLanguage(_NetworkTxt, 706);
            GameInfoManager.instance._NetworkCheckCnt = 0;
            //_NText.text = "오프라인에서는 게임 안됨.";
            GameDataManager.instance.SetTextLanguage(_NText, 723);

            if (_NText.text == "")
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);

            GameInfoManager.instance._IsActive = true;
            ScaleAnimation(_NetWork.transform);
            SetPopupType(NPOPUP_TYPE.SHOP_NETWORK);
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  광고 Pause

    public bool _IsADsDone = false;
    public string ADsPause
    {
        get { return _Text.text; }
        set
        {
            if (value == "")
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);

            gameObject.SetActive(true);
            GameInfoManager.instance._IsActive = true;
            ScaleAnimation(_ADsPopup.transform);
            SetPopupType(NPOPUP_TYPE.ADS_PAUSE);
        }
    }

    public void ClosePopupToADs()
    {
        GameInfoManager.instance._IsAdsSound = false;

        GameManager.instance.SetWarnningSND();

        GameInfoManager.instance._IsPause = false;
        GameManager.instance._IsGameStop = false;
        GameManager.instance._IsGamePlaying = true;
        Time.timeScale = 1.0f;
        _NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);
    }

    public void ClosePopupToResult()
    {
        GameInfoManager.instance._IsAdsSound = false;

        Time.timeScale = 1.0f;
        _NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  인앱
    public string InAppPurchase
    {
        get { return _BText.text; }
        set
        {
            //_BText.text = value;
            GameDataManager.instance.SetTextLanguage(_BText, 501);
            GameDataManager.instance.SetTextLanguage(_BillOKTxt, 704);
            GameDataManager.instance.SetTextLanguage(_BillCanelTxt, 705);
            GameDataManager.instance.SetTextLanguage(_TitleBillingTxt, 505);

            if (_BText.text == "")
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);

            GameInfoManager.instance._IsActive = true;
            ScaleAnimation(_BillingPopup.transform);
            SetPopupType(NPOPUP_TYPE.BILLING_POPUP);
        }
    }

    public void Purchase()
    {
        MainMenu.instance._LoadingObj.SetActive(true);

        InAppPurchaser.instance.BuyProductID(InAppPurchaser.NonConsumProductID1);
        //InAppPurchaser.instance.BuyNoADs();
        _BillingPopup.SetActive(false);
        _NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);
    }

    public void PurchaseCancel()
    {
        _BillingPopup.SetActive(false);
        _NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  앱 종료

    public string AppExit
    {
        get { return _BText.text; }
        set
        {
            _BText.text = value;
            _BText.text = "종료 하시겠습니까?";
            GameDataManager.instance.SetTextLanguage(_ExitInfoTxt, 703);
            GameDataManager.instance.SetTextLanguage(_ExitOKTxt, 704);
            GameDataManager.instance.SetTextLanguage(_ExitCancelTxt, 705);

            if (_BText.text == "")
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);

            GameInfoManager.instance._IsActive = true;

            ScaleAnimation(_ExitPopup.transform);
            SetPopupType(NPOPUP_TYPE.APP_EXIT);
        }
    }

    public void OnExit()
    {
        //InAppPurchaser.instance.BuyNoADs();
        _ExitPopup.SetActive(false);
        NoticePopup.instance._NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);

        Application.Quit();
    }

    public void ExitCancel()
    {
        _ExitPopup.SetActive(false);
        NoticePopup.instance._NetworkType = NETCHECK_TYPE.NONE;
        GameInfoManager.instance._IsActive = false;
        gameObject.SetActive(false);
    }


    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    private float _speed = 7f;
    private Vector3 _startScale;
    private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    public Transform _PopupTrans;

    public void ScaleAnimation(Transform trans)
    {
        _PopupTrans = trans;
        StartCoroutine(OnClickedScale());
    }

    IEnumerator OnClickedScale()
    {
        _startScale = _PopupTrans.localScale;
        float fs = 0f;

        while (fs < 1f)
        {
            fs += Time.unscaledDeltaTime * _speed;
            _PopupTrans.localScale = NGUIMath.SpringLerp(_startScale, _smallScale, 2f, fs);

            yield return null;
        }

        fs = 0f;

        while (fs < 1f)
        {
            fs += Time.unscaledDeltaTime * _speed;
            _PopupTrans.localScale = NGUIMath.SpringLerp(_smallScale, _startScale, 2f, fs);

            yield return null;
        }
    }
}

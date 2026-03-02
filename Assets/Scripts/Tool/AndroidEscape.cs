using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum CurrentState
{
    NONE,
    MAINMENU_PAGE,
    STAGE_PAGE,
    MULTI_PAGE,
    INFINITY_PAGE,
    OPTION_PAGE,
    TUTORIAL,
    PROLOGUE,
    OPTION_LANGUAGE,
    OPTION_INFO,
    OPTION_BEESIDE,
    STORE,
    GARAGE,
    INGAME,
    INGAME_POPUP,
    INGAME_RESULT,
    GARAGE_POPUP,
}

public class AndroidEscape : MonoSingleton<AndroidEscape>
{
    bool _IsClick = false;

    private CurrentState _CState = CurrentState.NONE;
    public CurrentState CState
    {
        get
        {
            return _CState;
        }

        set
        {
            _CState = value;
        }
    }

    protected override void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update ()
    {
        //if (Application.platform == RuntimePlatform.Android)
        {
            if (Input.GetKey(KeyCode.Escape))
            {
                if (!_IsClick)
                {
                    _IsClick = true;
                    // 할꺼 하셈
                    // Application.Quit();
                    OnAvtiveAndroidBackButton();
                }
            }
        }
    }

    void OnAvtiveAndroidBackButton()
    {
        Debug.Log("Android Escape Button!!");

        switch (_CState)
        {
            case CurrentState.NONE:
                break;
            case CurrentState.MAINMENU_PAGE:
                {
                    //  종료하시겠습니까?
                    NoticePopup.instance.AppExit = "";
                }
                break;
            case CurrentState.STAGE_PAGE:            
            case CurrentState.INFINITY_PAGE:
            case CurrentState.OPTION_PAGE:
                {
                    MainMenu.instance.ChangeMainTitlePage();    //  메인메뉴로
                }
                break;
            case CurrentState.MULTI_PAGE:
                {
                    MultiLobby.instance.OnBackPage();   //  다 종료 하고
                    MainMenu.instance.ChangeMainTitlePage();    //  메인메뉴로
                }
                break;

            case CurrentState.TUTORIAL:
                {
                    //  스킵
                }
                break;
            case CurrentState.PROLOGUE:
                {
                    //  
                }
                break;
            case CurrentState.OPTION_LANGUAGE:
                {
                    GameObject.Find("LanguagePopup").gameObject.SetActive(false);
                }
                break;
            case CurrentState.OPTION_INFO:
                {
                    GameObject.Find("HowT_ProlPopup").gameObject.GetComponent<HowtoProlPopup>().ExitPopup();
                }
                break;
            case CurrentState.OPTION_BEESIDE:
                {
                    MainMenu.instance.ExitCredit();
                }
                break;
            case CurrentState.STORE:
                {
                    GameObject.Find("ShopPopup_T2(Clone)").gameObject.GetComponent<ShopPopup>().ClosePopup();
                    //GameObject.Find("ShopPopup_T(Clone)").gameObject.GetComponent<ShopPopup>().ClosePopup();
                    
                }
                break;
            case CurrentState.GARAGE:
                {
                    switch (MainMenu.instance._prePage)
                    {
                        case PAGE.P_LOBBY: { MainMenu.instance.ChangeLobbyPage(); } break;
                        case PAGE.P_INFINITE: { MainMenu.instance.ChangeInfinitePage(); } break;
                        case PAGE.P_VS: { MainMenu.instance.ChangeVSPage(); } break;
                    }
                }
                break;
            case CurrentState.INGAME:
                {
                    //  종료하시겠습니까? or 포기하시겠습니까?
                    GameManager.instance.OnPause();
                }
                break;
            case CurrentState.INGAME_POPUP:
                {
                    //  플레이 게임
                    GameInfoManager.instance._IsPause = false;

                    GameManager.instance._PopupObject.GetComponent<PopupUI>().OffPopupAnimation();
                    GameManager.instance.Resume();
                }
                break;

            case CurrentState.INGAME_RESULT:
                {
                    GameManager.instance._ClearEffect.SetActive(false);
                    SceneManager.LoadScene("Main");
                }
                break;

            case CurrentState.GARAGE_POPUP:
                {
                    GameObject.Find("GaragePopup(Clone)").gameObject.GetComponent<GaragePopup>().ExitPopup();
                }
                break;

            default:
                break;
        }

        StartCoroutine(SetContinuousBtn());
    }

    IEnumerator SetContinuousBtn()
    {
        yield return new WaitForSeconds(0.2f);

        _IsClick = false;
    }
}

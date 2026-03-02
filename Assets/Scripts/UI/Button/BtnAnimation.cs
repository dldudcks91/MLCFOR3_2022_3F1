using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class BtnAnimation : MonoBehaviour
{
    private TweenScale tweenscale;
    public ButtonType btnType;
    public PopupUI _parentPopupUI;

    // Use this for initialization
    void Start()
    {
        tweenscale = GetComponent<TweenScale>();
        tweenscale.ResetToBeginning();
    }

    //// Update is called once per frame
    //void Update () {

    //}

    public void OnAnimation()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BUTTON);
#elif UNITY_EDITOR || UNITY_IOS
        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BUTTON);
#endif

        tweenscale.enabled = true;
    }

    public void OnFinish()
    {
        tweenscale.ResetToBeginning();
        tweenscale.enabled = false;

        switch (btnType)
        {
            case ButtonType.NONE: { } break;
            case ButtonType.PAUSE_STAGE:
                {
                    GameInfoManager.instance._IsPause = false;
                    GameInfoManager.instance._TempUserInfo._IsSaved = false;    //  강제 종료시 유저 정보를 저장하지 않는다.
                    GameInfoManager.instance._PauseExitGame = true; //  강제 종료시 유니티 애즈로 정보 전달을 하지 않는다.
                    _parentPopupUI.PopupButton(PopupBtn.STAGE);
                }
                break;

            case ButtonType.CLEAR_STAGE:
            case ButtonType.FAIL_STAGE:
                {
                    GameManager.instance._ClearEffect.SetActive(false);
                    //GameInfoManager.instance._IsPause = false;
                    _parentPopupUI.PopupButton(PopupBtn.STAGE);
                }
                break;

            case ButtonType.PAUSE_REPLAY:
            case ButtonType.FAIL_REPLAY:
                {
                    //GameInfoManager.instance._IsPause = false;
                    _parentPopupUI.PopupButton(PopupBtn.REPLAY);
                }
                break;

            case ButtonType.CLEAR_RANK:
            case ButtonType.FAIL_RANK:
                {
                    GameManager.instance._ClearEffect.SetActive(false);
                    _parentPopupUI.PopupButton(PopupBtn.RANK);
                }
                break;

            case ButtonType.FAIL_CONTINUE:
                {
                    //_parentPopupUI.PopupButton(PopupBtn.CONTINUE);
                }
                break;

            case ButtonType.CLEAR_NEXT:
                {
                    GameManager.instance._ClearEffect.SetActive(false);
                    GameManager.instance._IsGamePlaying = false;
                    GameInfoManager.instance._IsPause = true;
                    _parentPopupUI.PopupButton(PopupBtn.NEXT);
                }
                break;

            case ButtonType.PAUSE_RESUME:
                {
                    GameInfoManager.instance._IsPause = false;
                    _parentPopupUI.PopupButton(PopupBtn.RESUME);
                }
                break;

            case ButtonType.MISSION_START:
                {
                    _parentPopupUI.PopupButton(PopupBtn.START);
                }
                break;

            case ButtonType.MAINTITLE_START:
                {
                    MainMenu.instance.ChangeLobbyPage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MAINTITLE_INFINITY:
                {
                    MainMenu.instance.ChangeInfinitePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MAINTITLE_MULTIPLAY:
                {
                    MainMenu.instance.ChangeVSPage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_BACK:
                {
                    //MainMenu.instance.ChangeLobbyPage();
                    //tweenscale.ResetToBeginning();

                    MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_EFFECT:
                {
                    MainMenu.instance.SetEffectOption();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_BGM:
                {
                    MainMenu.instance.SetBgmOption();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_FACEBOOKPAGE:
                {
                    MainMenu.instance.OpenFaceBookPage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_RANK:
                {
                    MainMenu.instance.GPGShowLank();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_INAPP:
                {
                    MainMenu.instance.InAppBtn();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_ACHIVE:
                {
                    MainMenu.instance.GPGShowAchivement();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.LOBBY_BACK:
                {
                    MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;
            case ButtonType.LOBBY_OPTION:
                {
                    MainMenu.instance.ChangeOptionPage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MENUOPTION_BEESIDE:
                {
                    AndroidEscape.instance.CState = CurrentState.OPTION_BEESIDE;

                    //MainMenu.instance.ChangeCreditPage();
                    MainMenu.instance.ShowCredit();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.CREDIT_BACK:
                {
                    //MainMenu.instance.ChangeOptionPage();
                    MainMenu.instance.ExitCredit();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.INFINITE_BACK:
                {
                    MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.INFINITE_MENU:
                {
                    SceneManager.LoadScene("Main");
                    //MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.INFINITE_RANK:
                {
                    //MainMenu.instance.GPGShowLank();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.INFINITE_REPLAY:
                {
                    _parentPopupUI.PopupButton(PopupBtn.REPLAY);
                    //MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.INFINITE_START:
                {
#if !UNITY_EDITOR && UNITY_ANDROID
                    SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_STARTCAR);
#elif UNITY_EDITOR || UNITY_IOS
                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_STARTCAR);
#endif

                    MainMenu.instance._InfinitePageObj.StartInfinity();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MAINTITLE_OPTION:
                {
                    MainMenu.instance.ChangeOptionPage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.MAINTITLE_HOWTO:
                {
                    //MainMenu.instance.ChangeOptionPage();

                    //Application.LoadLevelAdditive("Prologue");

                    if (!GameInfoManager.instance._IsShowTutorial)
                    {
                        SceneManager.LoadScene("Tutorial", LoadSceneMode.Additive);
                        tweenscale.ResetToBeginning();

                        GameInfoManager.instance._IsShowTutorial = true;
                    }
                }
                break;

            case ButtonType.ANYPAGE_GARAGE:
                {
                    MainMenu.instance.ChangeGaragePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.GARAGE_BACK:
                {
                    MainMenu.instance.OnDestroyRT();

                    switch (MainMenu.instance._prePage)
                    {
                        case PAGE.P_LOBBY: { MainMenu.instance.ChangeLobbyPage(); } break;
                        case PAGE.P_INFINITE: { MainMenu.instance.ChangeInfinitePage(); } break;
                        case PAGE.P_VS: { MainMenu.instance.ChangeVSPage(); } break;
                    }

                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.KEYSTORE:
                {
                    GameObject temp_Shop = Resources.Load("Prefabs/UI/ShopPopup_T2") as GameObject;
                    GameObject ClonShop = Instantiate(temp_Shop, new Vector3(0, 10, 0), Quaternion.identity);
                    ClonShop.transform.parent = MainMenu.instance._curObj.transform;
                    ClonShop.transform.localPosition = Vector3.one;
                    ClonShop.transform.localScale = Vector3.one;

                    //StartCoroutine(DelayTurnOffLight());

                    //MainMenu.instance.OpenShop();
                    tweenscale.ResetToBeginning();

                    //GameObject temp_Shop = Resources.Load("Prefabs/UI/ShopPopup") as GameObject;
                    //GameObject ClonShop = Instantiate(temp_Shop, new Vector3(0, 10, 0), Quaternion.identity);
                    ////MainMenu.instance.OpenShop();
                    //tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.KEYSTORE_EXIT:
                {
                    MainMenu.instance._StageLight.SetActive(true);
                    MainMenu.instance._InfiLight.SetActive(true);
                    MainMenu.instance._VSLight.SetActive(true);
                    GameObject temp_Shop = GameObject.Find("ShopPopup_T2(Clone)");
                    //MainMenu.instance._ShopPopup.SetActive(false);
                    tweenscale.ResetToBeginning();
                    DestroyImmediate(temp_Shop);
                }
                break;

            case ButtonType.VS_SEARCH:
                {
                    //MultiplayerController.instance.StartMatchMaking();
                    MultiLobby.instance.MatchMakingInit();
                }
                break;

            case ButtonType.VS_Back:
                {
                    if (GameInfoManager.instance._IsOnline)
                    {
#if !UNITY_EDITOR && UNITY_ANDROID
                        PhotonProtocol.instance.LeaveRoom();
#elif UNITY_EDITOR

#endif
                    }

                    MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;

            case ButtonType.VS_START:
                {
                    if (!GameInfoManager.instance._IsOnline)
                    {
                        //NoticePopup.instance._NetworkType = NoticePopup.NETCHECK_TYPE.STARTAPP;
                        //NoticePopup.instance.NetworkChecker = "Please check your network connection.";
                    }
                    else
                    {
                        MultiLobby.instance.StartVS();
                        tweenscale.ResetToBeginning();
                    }
                }
                break;

            case ButtonType.VS_PAUSEEXIT:
                {
                    //MultiLobby.instance.StopMatching();
                    Debug.Log("---------------------------------------------- PauseExit!!! ----------------------------------------------");
                    PhotonProtocol.instance.SendGameOverForEach(1);
                    PhotonProtocol.instance.LeaveRoom();

                    SceneManager.LoadScene("Main");
                    //MainMenu.instance.ChangeMainTitlePage();
                    tweenscale.ResetToBeginning();
                }
                break;
        }
    }

    IEnumerator StartGame()
    {
        SceneManager.LoadScene("Prologue", LoadSceneMode.Additive);

        while (true)
        {
            if (GameInfoManager.instance._IsPrologue)
                break;

            yield return null;
        }
    }

    IEnumerator DelayTurnOffLight()
    {
        yield return new WaitForSeconds(0.1f);

        //MainMenu.instance._StageLight.SetActive(false);
        //MainMenu.instance._InfiLight.SetActive(false);
        //MainMenu.instance._VSLight.SetActive(false);
    }



    IEnumerator OnTutorial()
    {
        while (true)
        {

            yield return null;
        }
    }
}

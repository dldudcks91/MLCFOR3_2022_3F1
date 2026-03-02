using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PausePopup : MonoBehaviour
{
    public UILabel _StageNum;
    public GameObject _BackLobby;

    public UILabel _MultiPauseTxt;
    public PopupUI _parentPopupUI;

    public void SetPausePopupInfo(int num, bool isinfinity)
    {
        if (isinfinity)
        {
            _StageNum.text = "INFINITY";
            //_BackLobby.GetComponent<UIButton>().normalSprite = "btn_popup_infi";
            //_BackLobby.GetComponent<UIButton>().hoverSprite = "btn_popup_infi";
            //_BackLobby.GetComponent<UIButton>().pressedSprite = "btn_popup_infi";
            //_BackLobby.GetComponent<UIButton>().disabledSprite = "btn_popup_infi";

            _BackLobby.GetComponent<UISprite>().spriteName = "btn_popup_infi";
        }
        else
        {
            _StageNum.text = string.Format("{0} Miles", num);
            //_BackLobby.GetComponent<UIButton>().normalSprite = "btn_popup_list";
            //_BackLobby.GetComponent<UIButton>().hoverSprite = "btn_popup_list";
            //_BackLobby.GetComponent<UIButton>().pressedSprite = "btn_popup_list";
            //_BackLobby.GetComponent<UIButton>().disabledSprite = "btn_popup_list";

            _BackLobby.GetComponent<UISprite>().spriteName = "btn_popup_list";
        }
    }

    public void OnStageBtn()
    {
        GameInfoManager.instance._IsPause = false;
        GameInfoManager.instance._TempUserInfo._IsSaved = false;    //  강제 종료시 유저 정보를 저장하지 않는다.
        GameInfoManager.instance._PauseExitGame = true; //  강제 종료시 유니티 애즈로 정보 전달을 하지 않는다.
        GameInfoManager.instance._IsNoOilFray = false;  //  강제 종료시 피버 오일 초기화

        SoundManager.instance._EfmStorage.Stop(); //    나오고 있는 이펙트 사운드 종료
        SceneManager.LoadScene("Main");
    }

    public void OnResumeBtn()
    {
        SoundManager.instance.PlayEFM(UEFFCLIP.EFF_MULTIDRRR);

        //SoundManager.instance._EfmStorage.Play();

        GameInfoManager.instance._IsPause = false;
        _parentPopupUI.OffPopupAnimation();
        GameManager.instance.Resume();
    }

    public void OnReplayBtn()
    {
        GameManager.instance.ShowAdsReplayGame();
        gameObject.SetActive(false);
        _parentPopupUI._BackGround.SetActive(false);
    }

    public void OnMultiStopBtn()
    {
        //MultiLobby.instance.StopMatching();
        Debug.Log("---------------------------------------------- PauseExit!!! ----------------------------------------------");
        NetworkManager.instance.RenewalUserDataForMulti(false);
        PhotonProtocol.instance.SendGameOverForEach(1);
        //PhotonProtocol.instance.LeaveRoom();
        SceneManager.LoadScene("Main");
        //MainMenu.instance.ChangeMainTitlePage();
    }
}

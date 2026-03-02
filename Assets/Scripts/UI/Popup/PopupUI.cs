using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PopupUI : MonoBehaviour
{
    //public IngamePopupType _Type = IngamePopupType.NONE;

    public TweenPosition _mTPOn;
    public TweenPosition _mTPOff;

    private Transform _trans;
    public GameObject _BackGround;

    // Use this for initialization
    void Start()
    {
        _trans = GetComponent<Transform>();
        OnPopupAnimation();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.A))
        {
            OnPopupAnimation();
        }

        if (Input.GetKeyUp(KeyCode.B))
        {
            OffPopupAnimation();
        }
    }

    public void OnPopupAnimation()
    {
        if(_mTPOn != null)
            _mTPOn.enabled = true;
    }

    public void OffPopupAnimation()
    {
        _mTPOff.enabled = true;
    }

    public void OnResumeBtn()
    {
        OffPopupAnimation();
    }

    public void OnStageBtn()
    {

    }

    public void OnRankBtn()
    {

    }

    public void OnReplayBtn()
    {

    }

    public void OnNextBtn()
    {

    }

    public void GameStart()
    {
        OffPopupAnimation();
        GameManager.instance.StartStage();
    }

    public void DownFinished()
    {
        //  reposition
        Debug.Log("Reposition Start!!!!!!!");

        _mTPOff.ResetToBeginning();
        if (_mTPOn != null)
        {
            _mTPOn.ResetToBeginning();
            _mTPOn.enabled = true;
        }

        Vector3 temp_pos = new Vector3(0.0f, 1000.0f, 0.0f);
        _trans.localPosition = temp_pos;

        gameObject.SetActive(false);
        _BackGround.SetActive(false);
    }

    public void PopupButton(PopupBtn type)
    {
        switch (type)
        {
            case PopupBtn.STAGE: //  Stage
                {
                    Debug.Log("Stage Btn Click!!!");
                    SceneManager.LoadScene("Main");
                }
                break;

            case PopupBtn.RANK: //  Rank
                {
                    Debug.Log("Rank Btn Click!!!");
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowSpecificLeaderboard();
#elif !UNITY_EDITOR && UNITY_IOS

#elif UNITY_EDITOR

#endif

                }
                break;

            case PopupBtn.NEXT: //  Next
                {
                    //Debug.Log("Next Btn Click!!!");
                    //GameInfoManager.instance._mCurStage++;
                    //Time.timeScale = 1.0f;
                    //Application.LoadLevel("NewInGame");
                    //Time.timeScale = 1.0f;
                    GameManager.instance.StartLoading(GameManager.instance._StageNum, GameManager.instance._StageNum + 1);

                }
                break;
                    
            case PopupBtn.REPLAY: //  Replay
                {
                    Debug.Log("Replay Btn Click!!!");
                    GameManager.instance.ShowAdsReplayGame();
                    //Application.LoadLevel("NewInGame");
                    gameObject.SetActive(false);
                    _BackGround.SetActive(false);
                }
                break;

            case PopupBtn.RESUME: //  Resume
                {
                    Debug.Log("Resume Btn Click!!!");
                    OffPopupAnimation();
                    GameManager.instance.Resume();
                }
                break;

            case PopupBtn.START: //  Resume
                {
                    OffPopupAnimation();
                    GameManager.instance.StartStage();
                }
                break;

            case PopupBtn.CONTINUE:
                {
                    GameManager.instance._IsGamePlaying = true;
                    Time.timeScale = 1.0f;
                    OffPopupAnimation();

                    //UnityADsHelper.instance.ShowRewardedAd();
                    //  플레이 횟수 광고
                    //ADsManager.instance.ShowPlayCountAds(ADsManager.ADsTYPE.PLAYCNT);
                    GameManager.instance.ContinueGame();
                    //  이후 체크

                }
                break;
        }
    }
}

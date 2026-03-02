using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Text;

public class FailPopup : MonoBehaviour
{
    //public UILabel _TotalScore;
    public UILabel _MileText;

    public GameObject _OLine;
    public GameObject _TLine;
    public GameObject _HLine;

    public UILabel _KeyText;
    public UILabel _AdsBtnTxt;

    public PopupUI _parentPopupUI;

    public GameObject _AdditionKeyBtn;
    public UILabel _AddKeyText;
    static Color Sel_Color = new Color(0.13f, 0.15f, 0.18f, 1.0f);

    public UISprite _AdsUI;
    public void SetFailPopupInfo(int num)
    {
        GameDataManager.instance.SetTextLanguage(_AdsBtnTxt, 700);
        
        _KeyText.text = string.Format("+{0}", 0);
        _MileText.text = string.Format("{0}", num);

        _OLine.SetActive(false);
        _TLine.SetActive(false);
        _HLine.SetActive(false);

        if (num >= 100) _HLine.SetActive(true);
        if (num >= 10) _TLine.SetActive(true);
        else _OLine.SetActive(true);
    }

    //public float MinKeyRollTime = 0;  // 숫자 하나가 올라가는 최대 시간
    //public float MinTime = 0.5f;   //  키 애니를 보여주는 최소시간
    //public float MaxTime = 1.5f;  //  키 애니를 보여주는 최대시간
    //public int MinKeyCnt = 0;  //  MaxTime 안에 MinKeyRollTime으로 돌렸을때 올라 갈 수 있는 최소 키 갯수(최대 이 갯수만큼 MinKeyRollTime으로 올라감)

    //public IEnumerator SetDefaultKeyTime(int minKeycnt) //  키 애니를 보여주는 최소시간, 보상으로 줄 수 있는 키 갯수
    //{
    //    MinKeyRollTime = MinTime / minKeycnt;
    //    int temp_MinKey = 0;

    //    float temp_time = 0;
    //    while (true)
    //    {
    //        temp_time += Time.smoothDeltaTime;

    //        if (temp_time >= MaxTime)
    //        {
    //            MinKeyCnt = minKeycnt;
                
    //            break;
    //        }

    //        temp_MinKey++;

    //        yield return new WaitForSeconds(MinKeyRollTime);
    //    }
    //}

    //string temp_txt = "";
    //public void SetClearInfo(int score)
    //{
    //    temp_txt = string.Format("W!{0:n0}", score);
    //    _TotalScore.text = temp_txt;
    //}



    public void OnStageBtn()
    {
        GameManager.instance._ClearEffect.SetActive(false);
        SceneManager.LoadScene("Main");
    }

    public void OnRankBtn()
    {
        if (NetworkManager.instance.CheckNetwork())
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            GPGSManager.instance.ShowLeaderboard();
#elif !UNITY_EDITOR && UNITY_IOS
            AGCManager.instance.ShowIOSLeaderBoard();
#elif UNITY_EDITOR

#endif
        }
        else
        {
            GameManager.instance.ShowToastPopup();
        }
    }

    public void OnReplayBtn()
    {
        GameManager.instance.ShowAdsReplayGame();
        gameObject.SetActive(false);
        //_parentPopupUI.OffPopupAnimation();
        _parentPopupUI._BackGround.SetActive(false);
    }

    public void ShowAdsForKey()
    {
        //ADsManager.instance.ShowAdditionalRewardsADs(ADsManager.ADsTYPE.ADDKEY);
    }

    void SetAdditionKeyBtn(bool isfail)
    {
        if (isfail)
        {
            //  버튼이 비활성화 됨
            _AdditionKeyBtn.GetComponent<UISprite>().spriteName = "btn_popup_goads_unable";
            _AdditionKeyBtn.GetComponent<BoxCollider>().enabled = false;
            _AddKeyText.color = Sel_Color;
        }
        else
        {
            ////  볼 수 있는 광고가 있다면
            //if (VungleHelper.instance.ConfirmVADsReady())
            //{
            //    //  버튼이 활성화 됨
            //    _AdditionKeyBtn.GetComponent<UISprite>().spriteName = "btn_popup_goads";
            //    _AdditionKeyBtn.GetComponent<BoxCollider>().enabled = true;
            //    _AddKeyText.color = Color.white;
            //}
            //else
            //{
            //    //  버튼이 비활성화 됨
            //    _AdditionKeyBtn.GetComponent<UISprite>().spriteName = "btn_popup_goads_unable";
            //    _AdditionKeyBtn.GetComponent<BoxCollider>().enabled = false;
            //    _AddKeyText.color = Sel_Color;
            //}
        }
    }

    void OnEffectAddkey(bool completed)
    {
        //  버튼이 비활성화 됨
        _AdditionKeyBtn.GetComponent<UISprite>().spriteName = "btn_popup_goads_unable";
        _AdditionKeyBtn.GetComponent<BoxCollider>().enabled = false;

        if (completed && _AddKey != -1)
            StartCoroutine(OnAddKeyCountAnimation());
    }

    void OnEffectAddkeyForFalse()
    {
        //  버튼이 비활성화 됨
        _AdditionKeyBtn.GetComponent<UISprite>().spriteName = "btn_popup_goads_unable";
        _AdditionKeyBtn.GetComponent<BoxCollider>().enabled = false;
    }

    IEnumerator OnAddKeyCountAnimation()
    {
        float temp_keycnt = _AddKey;
        float temp_Maxkey = temp_keycnt * 2;
        float temp_maxNum = 0;
        temp_maxNum = _AddKey * 0.017f;
        StartCoroutine(OnKeyEffect());

        while (true)
        {
            if (temp_keycnt >= temp_Maxkey)
            {
                _IsKeyAnim = false;
                temp_keycnt = temp_Maxkey;
                sb.Length = 0;
                temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
                _KeyText.text = temp_CName;

                GameInfoManager.instance._AccumulateKeys += _AddKey;   //  메인메뉴 키 추가
                GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                GameInfoManager.instance._TempUserKeyInfo._KeyMoney = _AddKey * 2;
                NetworkManager.instance.EenewalUserData();  //  데이터 갱신
                _AddKey = -1;

                break;
            }

            temp_keycnt += temp_maxNum;
            sb.Length = 0;
            temp_CName = sb.AppendFormat("{0}", (int)temp_keycnt).ToString();
            _KeyText.text = temp_CName;

            yield return null;
        }

        //  두배 적용
        GameInfoManager.instance._TempMultiUserInfo._KeyMoney *= 2;
    }


    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public Transform _MainKeyObj;
    StringBuilder sb = new StringBuilder();
    string temp_CName = "";
    bool _IsKeyAnim = false;
    bool _IsAnimSnd = false;

    public int _AddKey = -1;

    private void OnEnable()
    {
        AndroidEscape.instance.CState = CurrentState.INGAME_RESULT;

        if (NetworkManager.instance.CheckNetwork())
            _AdsUI.spriteName = "icon_ads";
        else
            _AdsUI.spriteName = "icon_netw";

        SetAdditionKeyBtn(true);
        //ShowAddingKeyReward(0.5f, 4735);
        //StartCoroutine(SetDefaultKeyTime(5, 9999));
    }

    public void ShowAddingKeyReward(float Delay, int keycnt)
    {
        StartCoroutine(DelayForKeyEffect(Delay, keycnt));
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
        StartCoroutine(OnKeyAnimSound());

        while (true)
        {
            if (!_IsKeyAnim)
            {
                _IsAnimSnd = false;
                break;
            }

            GameObject temp_keyEff = MapPoolManager.instance.Instantiate("KeyEffect");
            temp_keyEff.transform.parent = _MainKeyObj;
            temp_keyEff.transform.localPosition = new Vector3(-204.0f, -50.2f, 0);
            temp_keyEff.transform.localScale = Vector3.one;
            temp_keyEff.SetActive(true);

            yield return new WaitForSeconds(0.05f);
        }
    }

    //IEnumerator OnKeyCountAnimation(int keycnt)
    //{
    //    int temp_keycnt = 0;
    //    bool _IsMax = false;
    //    int temp_maxNum = 0;

    //    if (keycnt >= MinKeyCnt)
    //    {
    //        _IsMax = true;
    //        temp_maxNum = (int)(keycnt / 90);
    //    }
    //    else
    //        _IsMax = false;

    //    StartCoroutine(OnKeyEffect());

    //    float temp_t = 0;
    //    while (true)
    //    {
    //        if (temp_keycnt >= keycnt)
    //        {
    //            _IsKeyAnim = false;
    //            temp_keycnt = keycnt;
    //            sb.Length = 0;
    //            temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
    //            _KeyText.text = temp_CName;
    //            break;
    //        }

    //        if (_IsMax)
    //        {
    //            temp_keycnt += temp_maxNum;
    //            sb.Length = 0;
    //            temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
    //            _KeyText.text = temp_CName;
    //            yield return null;
    //        }
    //        else
    //        {
    //            temp_keycnt += 1;
    //            sb.Length = 0;
    //            temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
    //            _KeyText.text = temp_CName;

    //            yield return new WaitForSeconds(MinKeyRollTime);
    //        }
    //    }
    //}

    IEnumerator DelayForKeyEffect(float Delay, int keycnt)
    {
        yield return new WaitForSeconds(Delay);

        StartCoroutine(OnKeyCountAnimation(keycnt))
;    }

    IEnumerator OnKeyCountAnimation(int keycnt)
    {
        float temp_keycnt = 0;
        float temp_maxNum = 0;

        temp_maxNum = keycnt * 0.017f;

        StartCoroutine(OnKeyEffect());

        while (true)
        {
            if (temp_keycnt >= keycnt)
            {
                _IsKeyAnim = false;
                temp_keycnt = keycnt;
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

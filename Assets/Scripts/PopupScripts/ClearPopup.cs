using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Text;

public class ClearPopup : MonoBehaviour
{
    //public UILabel _TotalScore;
    public UILabel _MileText;
    public UILabel _KeyText;
    public UILabel _AdsBtnTxt;

    public GameObject _OLine;
    public GameObject _TLine;
    public GameObject _HLine;

    public PopupUI _parentPopupUI;

    //public UILabel _SKillTitle;
    //public UILabel _SKillUnlock;

    public GameObject _AdditionKeyBtn;
    public UILabel _AddKeyText;
    static Color Sel_Color = new Color(0.13f, 0.15f, 0.18f, 1.0f);
    public UISprite _AdsUI;
    public List<GameObject> _ListSkillLock; //  0 : 부스터,슬로우 1 : 자석 2 : 시간정복자 3 : 행운아 4 : 범퍼

    //// Use this for initialization
    //void Start () {

    //}

    //// Update is called once per frame
    //void Update () {

    //}

    public void SetClearPopupInfo(int num)
    {
        GameDataManager.instance.SetTextLanguage(_AdsBtnTxt, 700);

        _KeyText.text = string.Format("+{0}", GameDataManager.instance._Stagedata[num - 1]._KeyMoney);
        _MileText.text = string.Format("{0}", num);

        _OLine.SetActive(false);
        _TLine.SetActive(false);
        _HLine.SetActive(false);

        if (num >= 100) _HLine.SetActive(true);
        if (num >= 10) _TLine.SetActive(true);
        else _OLine.SetActive(true);
    }

    public void SkillUnLockToStage(int num)
    {
        for (int i = 0; i < _ListSkillLock.Count; i++)
            _ListSkillLock[i].SetActive(false);

        //Debug.Log("SkillUnLock.........@@");

        //  스킬 락이 풀리는 스테이지
        if (num == 4 || num == 10 || num == 15 || num == 20 || num == 25)
        {
            switch (num)
            {
                case 4: { if (UserDataManager.instance._UserInfo._IsBooster) _ListSkillLock[0].SetActive(true); SkillUnLock(SKILLTYPE.BOOSTER_SLOW); } break;
                case 10: { if (UserDataManager.instance._UserInfo._IsMagnet) _ListSkillLock[1].SetActive(true); SkillUnLock(SKILLTYPE.MAGNET); } break;
                case 15: { if (UserDataManager.instance._UserInfo._IsTime) _ListSkillLock[2].SetActive(true); SkillUnLock(SKILLTYPE.TIME); } break;
                case 20: { if (UserDataManager.instance._UserInfo._IsLucky) _ListSkillLock[3].SetActive(true); SkillUnLock(SKILLTYPE.LUCKY); } break;
                case 25: { if (UserDataManager.instance._UserInfo._IsBumper) _ListSkillLock[4].SetActive(true); SkillUnLock(SKILLTYPE.BUMPER); } break;
            }
        }
    }

    public void SkillUnLock(SKILLTYPE type)
    {
        Debug.Log("SkillUnLock...........1");
        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
        NetworkManager.instance.RenewalUserDataForSkill(type, true);
    }

    //string temp_txt = "";
    //public void SetClearInfo(int score)
    //{
    //    temp_txt = string.Format("W!{0:n0}", score);
    //    //_TotalScore.text = temp_txt;
    //}

    //public void ShowRank()
    //{
    //    GPGSManager.instance.ShowSpecificLeaderboard();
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

    public void OnNextStageBtn()
    {
        GameManager.instance._ClearEffect.SetActive(false);
        GameManager.instance._IsGamePlaying = false;
        GameInfoManager.instance._IsPause = true;
        GameManager.instance.StartLoading(GameManager.instance._StageNum, GameManager.instance._StageNum + 1);
    }

    public void ShowAdsForKey()
    {
        //  키보상 광고 시청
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


        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    1       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
        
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
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    1       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
        float temp_keycnt = _AddKey;
        float temp_Maxkey = temp_keycnt * 2;
        float temp_maxNum = 0;
        temp_maxNum = _AddKey * 0.017f;
        StartCoroutine(OnKeyEffect());
        GameInfoManager.instance._AccumulateKeys += _AddKey;   //  메인메뉴 키 추가
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    2       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
        while (true)
        {
            if (temp_keycnt >= temp_Maxkey)
            {
                Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    3       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
                _IsKeyAnim = false;
                temp_keycnt = temp_Maxkey;
                sb.Length = 0;
                temp_CName = sb.AppendFormat("{0}", temp_keycnt).ToString();
                _KeyText.text = temp_CName;

                GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                GameInfoManager.instance._TempUserKeyInfo._KeyMoney = _AddKey;
                NetworkManager.instance.EenewalUserData();  //  데이터 갱신
                _AddKey = -1;
                Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    4       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
                break;
            }

            temp_keycnt += temp_maxNum;
            sb.Length = 0;
            temp_CName = sb.AppendFormat("{0}", (int)temp_keycnt).ToString();
            _KeyText.text = temp_CName;

            yield return null;
        }

        //  두배 적용
        GameInfoManager.instance._TempUserKeyInfo._KeyMoney *= 2;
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
        {
            _AdsUI.spriteName = "icon_ads";
            SetAdditionKeyBtn(false);
        }
        else
        {
            _AdsUI.spriteName = "icon_netw";
            SetAdditionKeyBtn(true);
        }
        
        ShowAddingKeyReward(0.5f, GameManager.instance._KeyMoney);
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
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    5       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
        while (true)
        {
            if (!_IsAnimSnd)
            {
                Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    6       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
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
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    7       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
        _IsKeyAnim = true;
        StartCoroutine(OnKeyAnimSound());

        while (true)
        {
            if (!_IsKeyAnim)
            {
                Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%    8       %%%%%%%%%%%%%%%%%%%%%%%%%%%");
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
;
    }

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

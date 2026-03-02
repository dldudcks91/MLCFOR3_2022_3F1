using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GaragePopup : MonoSingleton<GaragePopup>
{
    //public CUIListView _ProductlistView;

    private List<PRODUCT_INFO> _productInfo = new List<PRODUCT_INFO>();

    public GameObject _Camera;

    public bool _IsActiveGarageInfo = false;

    public UILabel _PriceText;
    public UILabel _TitleText;
    public UILabel _ExplanText;

    public UILabel _FunctionText;
    public UILabel _InfoValueText;

    public UISprite _MainTex;

    //public TweenScale tweenscale;

    public SKILLTYPE _SkillType;

    public UILabel _UpgradeTxt;
    public UISprite _UpgrageTex;

    public UILabel _MaxLevelTxt;
    public GameObject _MaxSpriteObj;
    public GameObject _BntObj;

    private float _speed = 7f;
    private Vector3 _startScale;
    //private static Vector3 _upScale = new Vector3(1f, 1f, 1f);
    //private static Vector3 _downScale = new Vector3(.8f, .8f, 1f);
    //private static Vector3 _bigScale = new Vector3(1.2f, 1.2f, 1.2f);
    private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    public Transform _PopupTrans;
    //private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    //private void Start()
    //{
    //    //tweenscale.enabled = true;
    //    //tweenscale.ResetToBeginning();
    //}

    //private void Awake()
    //{
    //    //_ProductlistView.OnGetItemCount = OnGetActiveItemCount;
    //    //_ProductlistView.OnUpdateItem = OnUpdateActiveItem;
    //    //_ProductlistView.Init();

    //    Init();
    //}

    public int OnGetActiveItemCount()
    {
        return _productInfo.Count;
    }

    public void OnUpdateActiveItem(int index, GameObject item)
    {
        item.GetComponent<ProductItem>().Init(_productInfo[index]);
    }

    void OnEnable()
    {
        AndroidEscape.instance.CState = CurrentState.GARAGE_POPUP;

        //tweenscale.ResetToBeginning();
        //tweenscale.enabled = true;

        //  멀티 취소 해야함
        //GameObject _temp_Garage = GameObject.Find("Garage").gameObject;
        //if (_temp_Garage != null)
        //{
        //    if (_temp_Garage.GetComponent<LobbyCamera>()._IsSearching)
        //        _temp_Garage.GetComponent<LobbyCamera>().CancelSeach();
        //}

        //Init();
        //_Camera.SetActive(true);
        _IsActiveGarageInfo = true;

        StartCoroutine(OnClickedScale());
    }

    public override void OnDisable()
    {
        switch (MainMenu.instance._curPage)
        {
            case PAGE.P_LOBBY: { AndroidEscape.instance.CState = CurrentState.STAGE_PAGE; } break;
            case PAGE.P_INFINITE: { AndroidEscape.instance.CState = CurrentState.INFINITY_PAGE; } break;
            case PAGE.P_VS: { AndroidEscape.instance.CState = CurrentState.MULTI_PAGE; } break;
            case PAGE.P_GARAGE: { AndroidEscape.instance.CState = CurrentState.GARAGE; } break;
        }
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

    //GameObject font = null;

    public void Init(SKILLTYPE type)
    {
        GameDataManager.instance.SetTextLanguage(_UpgradeTxt, 130);

        _SkillType = type;
        //int temp_price = 0;
        bool _IsMax = false;
        //btn_upgrade_able, btn_upgrade_unable


        switch (_SkillType)
        {
            case SKILLTYPE.NONE:
                {
                }
                break;

            case SKILLTYPE.BOOSTER:
                {
                    if (UserDataManager.instance._UserInfo._IsBooster)
                        return;

                    _MainTex.spriteName = "skill_icon_muffler2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 100);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 101);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 102);

                    if (UserDataManager.instance._UserInfo._BoosterLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel]._fvalue);
                    }
                    else
                    {
                        float temp_curValue = GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel]._fvalue;
                        float temp_preValue = GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel + 1]._fvalue;
                        float temp_result = temp_preValue - temp_curValue;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 103, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BoosterLevel]._value.ToString();

                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BoosterLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;

            case SKILLTYPE.BUMPER:
                {
                    if (UserDataManager.instance._UserInfo._IsBumper)
                        return;

                    _MainTex.spriteName = "skill_icon_bumper2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 115);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 116);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 117);

                    if (UserDataManager.instance._UserInfo._BumperLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel]._fvalue);
                    }
                    else
                    {
                        float temp_curValue = GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel]._ivalue;
                        float temp_preValue = GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel + 1]._ivalue;
                        float temp_result = temp_preValue - temp_curValue;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 118, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BumperLevel]._value.ToString();

                        //_TitleText.text = "bumper";
                        //_ExplanText.text = "bumper info";

                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BumperLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;

            case SKILLTYPE.LUCKY:
                {
                    if (UserDataManager.instance._UserInfo._IsLucky)
                        return;

                    _MainTex.spriteName = "skill_icon_antenna2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 110);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 111);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 112);

                    if (UserDataManager.instance._UserInfo._LuckyLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel]._fvalue);
                    }
                    else
                    {
                        float temp_curValue = GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel]._ivalue;
                        float temp_preValue = GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel + 1]._ivalue;
                        float temp_result = temp_preValue - temp_curValue;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 113, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._LuckyLevel]._value.ToString();

                        //_TitleText.text = "lucky";
                        //_ExplanText.text = "lucky info";

                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._LuckyLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;

            case SKILLTYPE.MAGNET:
                {
                    if (UserDataManager.instance._UserInfo._IsMagnet)
                        return;

                    _MainTex.spriteName = "skill_icon_gauge2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 125);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 126);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 127);

                    if (UserDataManager.instance._UserInfo._MagnetLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel]._fvalue);
                    }
                    else
                    {
                        float temp_curValue = GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel]._fvalue;
                        float temp_preValue = GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel + 1]._fvalue;
                        float temp_result = temp_preValue - temp_curValue;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 128, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._MagnetLevel]._value.ToString();

                        //_TitleText.text = "magnet";
                        //_ExplanText.text = "magnet info";
                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._MagnetLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;

            case SKILLTYPE.SLOW:
                {
                    if (UserDataManager.instance._UserInfo._IsSlow)
                        return;

                    _MainTex.spriteName = "skill_icon_wheel2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 105);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 106);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 107);

                    if (UserDataManager.instance._UserInfo._SlowLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel]._fvalue);
                    }
                    else
                    {
                        float temp_curValue = GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel]._fvalue;
                        float temp_preValue = GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel + 1]._fvalue;
                        float temp_result = temp_curValue - temp_preValue;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 108, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._SlowLevel]._value.ToString();

                        //_TitleText.text = "slow";
                        //_ExplanText.text = "slow info";

                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._SlowLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;

            case SKILLTYPE.TIME:
                {
                    if (UserDataManager.instance._UserInfo._IsTime)
                        return;

                    _MainTex.spriteName = "skill_icon_spoiler2";

                    GameDataManager.instance.SetTextLanguage(_TitleText, 120);
                    GameDataManager.instance.SetTextLanguage(_ExplanText, 121);
                    GameDataManager.instance.SetTextLanguage(_FunctionText, 122);

                    if (UserDataManager.instance._UserInfo._TimeLevel == 10)
                    {
                        _IsMax = true;
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 104, GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel]._fvalue);
                    }
                    else
                    {

                        float temp_curValue = GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel]._fvalue;
                        float temp_preValue = GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel + 1]._fvalue;
                        float temp_result = ((temp_curValue * 10) - (temp_preValue * 10)) * 0.1f;
                        temp_result = (float)System.Math.Round((double)temp_result, 2);
                        GameDataManager.instance.SetTextLanguage(_InfoValueText, 123, temp_curValue, temp_result);

                        _PriceText.text = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._TimeLevel]._value.ToString();

                        //_TitleText.text = "time";
                        //_ExplanText.text = "time info";

                        SetUpgradeBtn(GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._TimeLevel]._value, UserDataManager.instance._UserInfo._KeyMoney);
                    }
                }
                break;
        }

        //_ProductlistView.Refresh();

        if (_IsMax)
        {
            //GameDataManager.instance.SetTextLanguage(_MaxLevelTxt, 722);
            _MaxLevelTxt.text = "MAX LEVEL";
            _MaxSpriteObj.SetActive(true);
            _BntObj.SetActive(false);
        }
        else
        {
            _MaxSpriteObj.SetActive(false);
        }
    }

    bool _IsUpgradeble = false;
    void SetUpgradeBtn(int price, int userkeycnt)
    {
        if (price <= userkeycnt)
        {
            _IsUpgradeble = true;

            _PriceText.alpha = 1.0f;
            _UpgradeTxt.alpha = 1.0f;
            //_UpgrageTex.normalSprite = "btn_upgrade_able";
            //_UpgrageTex.hoverSprite = "btn_upgrade_able";
            //_UpgrageTex.pressedSprite = "btn_upgrade_able";
            //_UpgrageTex.disabledSprite = "btn_upgrade_able";

            _UpgrageTex.spriteName = "btn_upgrade_able";
        }
        else
        {
            _IsUpgradeble = false;

            _PriceText.alpha = 0.3f;
            _UpgradeTxt.alpha = 0.3f;
            //_UpgrageTex.normalSprite = "btn_upgrade_unable";
            //_UpgrageTex.hoverSprite = "btn_upgrade_unable";
            //_UpgrageTex.pressedSprite = "btn_upgrade_unable";
            //_UpgrageTex.disabledSprite = "btn_upgrade_unable";

            _UpgrageTex.spriteName = "btn_upgrade_unable";
        }
    }

    public void ClosePopup()
    {
        _Camera.SetActive(false);
        _IsActiveGarageInfo = false;

        DestroyImmediate(gameObject);
        //gameObject.SetActive(false);
    }

    public void SkillUpgrade()
    {
        int temp_price = 0;

        switch (_SkillType)
        {
            case SKILLTYPE.NONE:
                {
                }
                break;

            case SKILLTYPE.BOOSTER:
                {
                    if (UserDataManager.instance._UserInfo._IsBooster)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BoosterLevel]._value;
                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        Debug.Log("SKILL@ UpGrade2 : " + temp_price.ToString());
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;

            case SKILLTYPE.BUMPER:
                {
                    if (UserDataManager.instance._UserInfo._IsBumper)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BumperLevel]._value;

                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;

            case SKILLTYPE.LUCKY:
                {
                    if (UserDataManager.instance._UserInfo._IsLucky)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._LuckyLevel]._value;

                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;

            case SKILLTYPE.MAGNET:
                {
                    if (UserDataManager.instance._UserInfo._IsMagnet)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._MagnetLevel]._value;

                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;

            case SKILLTYPE.SLOW:
                {
                    if (UserDataManager.instance._UserInfo._IsSlow)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._SlowLevel]._value;

                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;

            case SKILLTYPE.TIME:
                {
                    if (UserDataManager.instance._UserInfo._IsTime)
                        return;

                    temp_price = GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._TimeLevel]._value;

                    if (UserDataManager.instance._UserInfo._KeyMoney >= temp_price)
                    {
                        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
                        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_price;
                    }
                    else
                        Debug.Log("No Key");
                }
                break;
        }

        UpGradeSkillSaving();
    }

    public void UpGradeSkillSaving()
    {
        if (!WarnningPopup())
            return;

        MainMenu.instance.SavingUserSkillData(_SkillType);

        //GameInfoManager.instance.SendProtocalMSG("OnPartsUpgradeEffect", _SkillType);

        ExitPopup();
    }

    bool WarnningPopup()
    {
        GameObject temp_Obj = GameObject.Find("Garage").gameObject;
        if (temp_Obj != null)
        {
            if (_IsUpgradeble) return true;
            else
            {
                temp_Obj.GetComponent<GaragePage>().WarnningPopup(false, _SkillType);
                return false;
            }
        }
        else return false;
    }

    void GarageSetInfo()
    {
        Init(_SkillType);
    }

    public void ExitPopup()
    {
        MainMenu.instance._StageLight.SetActive(true);
        MainMenu.instance._InfiLight.SetActive(true);
        MainMenu.instance._VSLight.SetActive(true);
        //GameObject temp_Shop = GameObject.Find("ShopPopup_T(Clone)");
        //MainMenu.instance._ShopPopup.SetActive(false);
        //DestroyImmediate(temp_Shop);

        DestroyImmediate(gameObject);
    }
}


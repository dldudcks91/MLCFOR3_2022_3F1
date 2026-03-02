using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GaragePage : CPage
{
    //public CUIListView _ActivelistView;
    //public CUIListView _PassivelistView;

    //private List<SKILL_INFO> _activeskillInfo = new List<SKILL_INFO>();
    //private List<SKILL_INFO> _passiveskillInfo = new List<SKILL_INFO>();

    public List<SkillItem> _ActiveSkillObj = new List<SkillItem>();
    public List<SkillItem> _PassiceSkillObj = new List<SkillItem>();

    //public GameObject _Camera;
    //public GameObject _CarCamera;
    public UILabel _KeyText;
    public List<BoxCollider> _BtnColliderList;

    public GameObject _GarageObj;
    public Renderer _GarageFrontRenderer;

    public GameObject _GarageCamera;
    //public Testrotation _testRotation;

    private void Awake()
    {
        //LensFlare temp_lens = new LensFlare();
        //temp_lens.brightness
        //_ActivelistView.OnGetItemCount = OnGetActiveItemCount;
        //_ActivelistView.OnUpdateItem = OnUpdateActiveItem;
        //_ActivelistView.Init();

        Init();
    }

    //public int OnGetActiveItemCount()
    //{
    //    return _activeskillInfo.Count;
    //}

    //public int OnGetPassiveItemCount()
    //{
    //    return _passiveskillInfo.Count;
    //}

    //public void OnUpdateActiveItem(int index, GameObject item)
    //{
    //    item.GetComponent<SkillItem>().Init(_activeskillInfo[index]);
    //}

    //public void OnUpdatePassiveItem(int index, GameObject item)
    //{
    //    item.GetComponent<SkillItem>().Init(_passiveskillInfo[index]);
    //}

    public SKILLTYPE _ClickedType = SKILLTYPE.NONE;
    public int _CurLevel = -1;

    void OnEnable()
    {
        AndroidEscape.instance.CState = CurrentState.GARAGE;

        if (GameInfoManager.instance._IsIPhoneX)
        {
            _GarageCamera.transform.localPosition = new Vector3(0, 0.51f, -1.19f);
        }
        else
        {
            _GarageCamera.transform.localPosition = Vector3.zero;
        }

        _GarageCamera.SetActive(true);

        StartCoroutine(StartPageEvent());
        StartCoroutine(GarageSetactive());

        //GameObject temp_GarageRT = Resources.Load("Prefabs/UI/GarageRTexture") as GameObject;
        //GameObject ClonGarageRT = Instantiate(temp_GarageRT);
        //ClonGarageRT.transform.localPosition = new Vector3(300.0f, 0, 0);

        //_CarCamera.SetActive(true);
        //_Camera.SetActive(true);
        //Init();
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();

        GarageSetInfo();
    }

    private void OnDisable()
    {
        _GarageCamera.SetActive(false);
        MainMenu.instance._IsOnGarage = false;
    }

    void Init()
    {
        GarageSetInfo();

        //_rankInfo.Clear();
        //Dictionary<string, int> data = GameInfoManager.instance.GetRankData();

        //IEnumerator it = data.Keys.GetEnumerator();
        //while (it.MoveNext())
        //{
        //    RANK_INFO info = new RANK_INFO();
        //    info._name = (string)it.Current;
        //    info._score = data[info._name];
        //    _rankInfo.Add(info);
        //}

        ////점수 소팅
        //_rankInfo.Sort(new SortRankScore());
        ////랭크 맥임
        //for (int idx = 0; idx < _rankInfo.Count; idx++)
        //{
        //    RANK_INFO info = _rankInfo[idx];
        //    info._rank = idx + 1;
        //    _rankInfo[idx] = info;
        //}

        //_listView.Refresh();

        //_ActivelistView.Refresh();
        //_PassivelistView.Refresh();
    }

    public void SetBtnColliderActive(bool isval)
    {
        for (int i = 0; i < _BtnColliderList.Count; i++)
            _BtnColliderList[i].enabled = isval;
    }

    IEnumerator GarageSetactive()
    {
        _GarageObj.SetActive(true);

        _OriColor = new Color(_GarageFrontRenderer.material.color.r, _GarageFrontRenderer.material.color.g, _GarageFrontRenderer.material.color.b, _GarageFrontRenderer.material.color.a);
        _GarageFrontRenderer.material.color = new Color(_OriColor.r, _OriColor.g, _OriColor.b, 1.0f);
        Vector4 _temp_v4 = new Vector4(_OriColor.r, _OriColor.g, _OriColor.b, 1.0f);

        yield return new WaitForSeconds(0.05f);

        while (true)
        {
            _temp_v4.w -= Time.smoothDeltaTime * 1.7f;

            _GarageFrontRenderer.material.color = _temp_v4;

            if (_temp_v4.w <= 0.0f)
            {
                break;
            }
            else if (_temp_v4.w <= 0.95f)
            {

            }

            yield return null;
        }

    }

    Color _OriColor;

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;


        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
            {
                break;
            }
            else if (_BackGround.alpha <= 0.95f)
            {
                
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
                _GarageObj.SetActive(false);
                MainMenu.instance.EndPage(gameObject);
                //_CarCamera.SetActive(false);
                //_Camera.SetActive(false);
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
                _GarageObj.SetActive(false);
                MainMenu.instance.EndPage(gameObject);
                obj.SetActive(true);
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
            }

            yield return null;
        }
    }

    void GarageSetInfo()
    {
        _ActiveSkillObj[0]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsBooster);
        _ActiveSkillObj[1]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsSlow);
        _PassiceSkillObj[0]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsTime);
        _PassiceSkillObj[1]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsBumper);
        _PassiceSkillObj[2]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsMagnet);
        _PassiceSkillObj[3]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsLucky);

        _ActiveSkillObj[0]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsBooster);
        _ActiveSkillObj[1]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsSlow);
        _PassiceSkillObj[0]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsTime);
        _PassiceSkillObj[1]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsBumper);
        _PassiceSkillObj[2]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsMagnet);
        _PassiceSkillObj[3]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsLucky);

        _ActiveSkillObj[0].SetBtnInfo(UserDataManager.instance._UserInfo._BoosterLevel, GameDataManager.instance.GetTextLanguage(100), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BoosterLevel]._value, "Active_1", GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel]._Ulevel);
        _ActiveSkillObj[1].SetBtnInfo(UserDataManager.instance._UserInfo._SlowLevel, GameDataManager.instance.GetTextLanguage(105), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._SlowLevel]._value, "Active_2", GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel]._Ulevel);
        _PassiceSkillObj[0].SetBtnInfo(UserDataManager.instance._UserInfo._TimeLevel, GameDataManager.instance.GetTextLanguage(120), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._TimeLevel]._value, "Passive_1", GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel]._Ulevel);
        _PassiceSkillObj[1].SetBtnInfo(UserDataManager.instance._UserInfo._BumperLevel, GameDataManager.instance.GetTextLanguage(115), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BumperLevel]._value, "Passive_2", GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel]._Ulevel);
        _PassiceSkillObj[2].SetBtnInfo(UserDataManager.instance._UserInfo._MagnetLevel, GameDataManager.instance.GetTextLanguage(125), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._MagnetLevel]._value, "Passive_3", GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel]._Ulevel);
        _PassiceSkillObj[3].SetBtnInfo(UserDataManager.instance._UserInfo._LuckyLevel, GameDataManager.instance.GetTextLanguage(110), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._LuckyLevel]._value, "Passive_4", GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel]._Ulevel);

        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();

        GameObject temp_Obj = GameObject.Find("GarageMyCar") as GameObject;

        if (temp_Obj != null)
            temp_Obj.GetComponent<Testrotation>().SetCostomParts();

        //  서버 적용
    }

    void ResetUserkeyInfo()
    {
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();
    }

    void GarageSetInfoForUpgrade()
    {
        _ActiveSkillObj[0]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsBooster);
        _ActiveSkillObj[1]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsSlow);
        _PassiceSkillObj[0]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsTime);
        _PassiceSkillObj[1]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsBumper);
        _PassiceSkillObj[2]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsMagnet);
        _PassiceSkillObj[3]._CoverObj.SetActive(UserDataManager.instance._UserInfo._IsLucky);

        _ActiveSkillObj[0]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsBooster);
        _ActiveSkillObj[1]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsSlow);
        _PassiceSkillObj[0]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsTime);
        _PassiceSkillObj[1]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsBumper);
        _PassiceSkillObj[2]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsMagnet);
        _PassiceSkillObj[3]._NoLockObj.SetActive(!UserDataManager.instance._UserInfo._IsLucky);

        _ActiveSkillObj[0].SetBtnInfo(UserDataManager.instance._UserInfo._BoosterLevel, GameDataManager.instance.GetTextLanguage(100), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BoosterLevel]._value, "Active_1", GameDataManager.instance._BoosterSkillData[UserDataManager.instance._UserInfo._BoosterLevel]._Ulevel);
        _ActiveSkillObj[1].SetBtnInfo(UserDataManager.instance._UserInfo._SlowLevel, GameDataManager.instance.GetTextLanguage(105), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._SlowLevel]._value, "Active_2", GameDataManager.instance._SlowSkillData[UserDataManager.instance._UserInfo._SlowLevel]._Ulevel);
        _PassiceSkillObj[0].SetBtnInfo(UserDataManager.instance._UserInfo._TimeLevel, GameDataManager.instance.GetTextLanguage(120), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._TimeLevel]._value, "Passive_1", GameDataManager.instance._TimeSkillData[UserDataManager.instance._UserInfo._TimeLevel]._Ulevel);
        _PassiceSkillObj[1].SetBtnInfo(UserDataManager.instance._UserInfo._BumperLevel, GameDataManager.instance.GetTextLanguage(115), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._BumperLevel]._value, "Passive_2", GameDataManager.instance._BumperSkillData[UserDataManager.instance._UserInfo._BumperLevel]._Ulevel);
        _PassiceSkillObj[2].SetBtnInfo(UserDataManager.instance._UserInfo._MagnetLevel, GameDataManager.instance.GetTextLanguage(125), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._MagnetLevel]._value, "Passive_3", GameDataManager.instance._MagnetSkillData[UserDataManager.instance._UserInfo._MagnetLevel]._Ulevel);
        _PassiceSkillObj[3].SetBtnInfo(UserDataManager.instance._UserInfo._LuckyLevel, GameDataManager.instance.GetTextLanguage(110), GameDataManager.instance._SkillPriceData[UserDataManager.instance._UserInfo._LuckyLevel]._value, "Passive_4", GameDataManager.instance._LuckySkillData[UserDataManager.instance._UserInfo._LuckyLevel]._Ulevel);

        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();

        GameObject temp_Obj = GameObject.Find("GarageMyCar") as GameObject;

        if (temp_Obj != null)
        {
            temp_Obj.GetComponent<Testrotation>().SetCostomParts(_ClickedType, _CurLevel);
            _ClickedType = SKILLTYPE.NONE;
            _CurLevel = -1;
        }

        //  서버 적용
    }

    public void SkillUpgrade(GameObject obj)
    {
        SKILLTYPE type = obj.GetComponent<SkillBtn>()._type;
        //int temp_price = 0;

        switch (type)
        {
            case SKILLTYPE.NONE: { } break;
            case SKILLTYPE.BOOSTER: { if (UserDataManager.instance._UserInfo._IsBooster) { WarnningPopup(true, type); return; } } break;
            case SKILLTYPE.BUMPER: { if (UserDataManager.instance._UserInfo._IsBumper) { WarnningPopup(true, type); return; } } break;
            case SKILLTYPE.LUCKY: { if (UserDataManager.instance._UserInfo._IsLucky) { WarnningPopup(true, type); return; } } break;
            case SKILLTYPE.MAGNET: { if (UserDataManager.instance._UserInfo._IsMagnet) { WarnningPopup(true, type); return; } } break;
            case SKILLTYPE.SLOW: { if (UserDataManager.instance._UserInfo._IsSlow) { WarnningPopup(true, type); return; } } break;
            case SKILLTYPE.TIME: { if (UserDataManager.instance._UserInfo._IsTime) { WarnningPopup(true, type); return; } } break;
        }

        GameObject temp_Popup = Resources.Load("Prefabs/UI/GaragePopup") as GameObject;
        GameObject ClonPopup = Instantiate(temp_Popup);
        ClonPopup.GetComponent<GaragePopup>().Init(obj.GetComponent<SkillBtn>()._type);

        _ClickedType = type;

        switch (type)
        {
            case SKILLTYPE.NONE: { } break;
            case SKILLTYPE.BOOSTER: { _CurLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.BUMPER: { _CurLevel = UserDataManager.instance._UserInfo._BumperLevel; } break;
            case SKILLTYPE.LUCKY: { _CurLevel = UserDataManager.instance._UserInfo._LuckyLevel; } break;
            case SKILLTYPE.MAGNET: { _CurLevel = UserDataManager.instance._UserInfo._MagnetLevel; } break;
            case SKILLTYPE.SLOW: { _CurLevel = UserDataManager.instance._UserInfo._SlowLevel; } break;
            case SKILLTYPE.TIME: { _CurLevel = UserDataManager.instance._UserInfo._TimeLevel; } break;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            GameObject temp_Popup = Resources.Load("Prefabs/UI/GaragePopup") as GameObject;
            GameObject ClonPopup = Instantiate(temp_Popup);
            ClonPopup.GetComponent<GaragePopup>().Init(SKILLTYPE.BOOSTER);
        }
    }

    public void UpGradeSkill(SKILLTYPE type)
    {
        NetworkManager.instance.RenewalUserDataForSkill(type, false);
    }

    void RefreshPage()
    {
        Debug.Log("PageName = GaragePage");
        GarageSetInfo();
    }

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void WarnningPopup(bool IsLock, SKILLTYPE type)
    {
        if (IsLock)
        {
            int temp_stage = 0;
            switch (type)
            {
                case SKILLTYPE.TIME: temp_stage = 15; break;
                case SKILLTYPE.BUMPER: temp_stage = 25; break;
                case SKILLTYPE.LUCKY: temp_stage = 20; break;
                case SKILLTYPE.MAGNET: temp_stage = 10; break;
                case SKILLTYPE.BOOSTER:
                case SKILLTYPE.SLOW:
                case SKILLTYPE.BOOSTER_SLOW: temp_stage = 4; break;
            }
            string temp_Txt = string.Format(GameDataManager.instance.GetTextLanguage(716), temp_stage.ToString());
            GameDataManager.instance.SetTextLanguage(_ToastTxt_1, temp_Txt);
            GameDataManager.instance.SetTextLanguage(_ToastTxt_2, temp_Txt);
        }
        else
        {
            GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 715);
            GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 715);
        }

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

        //  팝업 보여줘야 함
        if (_ToastPopup.activeSelf)
        {
            _ToastPopup.SetActive(false);
            _ToastPopup.SetActive(true);
        }
        else
            _ToastPopup.SetActive(true);
    }

    public void OnBackPage()
    {
        MainMenu.instance.OnDestroyRT();

        switch (MainMenu.instance._prePage)
        {
            case PAGE.P_LOBBY: { MainMenu.instance.ChangeLobbyPage(); } break;
            case PAGE.P_INFINITE: { MainMenu.instance.ChangeInfinitePage(); } break;
            case PAGE.P_VS: { MainMenu.instance.ChangeVSPage(); } break;
        }
    }
}


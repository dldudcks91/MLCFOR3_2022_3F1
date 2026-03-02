using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UILanguageView : MonoSingleton<UILanguageView>
{
    public LANGUAGE _TempLangauge = LANGUAGE.DEFULT;
    bool _IsFirst = true;
    public SpringPanel _Springpanel;

    /// <summary>
    /// 게임 팝업 오브젝트
    /// </summary>
    public GameObject _popup;
    /// <summary>
    /// 재사용스크롤뷰
    /// </summary>
    public CUIListView _listView;

    /// <summary>
    /// 이름 받는곳
    /// </summary>
    public UIInput _name;

    /// <summary>
    /// 랭크 데이터 리스트
    /// </summary>
    private List<ITEM_INFO> _ItemInfo = new List<ITEM_INFO>();

    protected override void Awake()
    {
        base.Awake();
        _listView.OnGetItemCount = OnGetItemCount;
        _listView.OnUpdateItem = OnUpdateItem;
        _listView.Init();

        _IsFirst = true;
        _popup.SetActive(true);
        Init();
    }

    public int OnGetItemCount()
    {
        return _ItemInfo.Count;
    }

    public void OnUpdateItem(int index, GameObject item)
    {
        item.GetComponent<LanguageItem>().Init(_ItemInfo[index], _IsFirst);
    }

    public void Open()
    {
        _IsFirst = true;
        _popup.SetActive(true);
        Init();
    }

    public void OnEnable()
    {
        StartCoroutine(OnClickedScale());

        _IsFirst = true;
        _popup.SetActive(true);
        Init();
    }

    public override void OnDisable()
    {
        _IsFirst = true;
        //_Springpanel.enabled = false;
    }

    /// <summary>
    /// 리스트 초기화
    /// </summary>
    private new void Init()
    {
        _ItemInfo.Clear();
        //Dictionary<string, float> data = GameInfoManager.instance.GetRankData();
        
        Dictionary<string, LANGUAGE> data = new Dictionary<string, LANGUAGE>();

        data.Add("한국어", LANGUAGE.KOR);
        data.Add("English", LANGUAGE.ENG);
        data.Add("中國語(繁體)", LANGUAGE.CHI);
        data.Add("中国语(简体)", LANGUAGE.ZHO);
        data.Add("Italiano", LANGUAGE.ITA);
        data.Add("Español", LANGUAGE.SPA);
        data.Add("Portugues", LANGUAGE.POR);
        data.Add("Русский", LANGUAGE.RUS);
        data.Add("Indonesia", LANGUAGE.IND);
        data.Add("日本語", LANGUAGE.JPN);
        data.Add("Français", LANGUAGE.FRM);
        data.Add("Deutsch", LANGUAGE.GMH);

        IEnumerator it = data.Keys.GetEnumerator();
        while (it.MoveNext())
        {
            ITEM_INFO info = new ITEM_INFO();
            info._name = (string)it.Current;
            info._Lang = data[info._name];
            _ItemInfo.Add(info);
        }

        _listView.SetFocus((int)GameInfoManager.instance._Language - 1);
        _listView.Refresh();
    }

    //public void AddRanking(int num)
    //{
    //    string temp_name = "";
    //    float temp_score = 0.0f;

    //    for (int i = 0; i < num; i++)
    //    {
    //        temp_name = string.Format("Number_{0}_Man", i);
    //        temp_score = Random.Range(100.00f, 1500.00f);
    //        GameInfoManager.instance.RecordRank(temp_name, temp_score);
    //    }
    //}

    public void RefreshInfo()
    {
        _IsFirst = false;

        _ItemInfo.Clear();
        Dictionary<string, LANGUAGE> data = new Dictionary<string, LANGUAGE>();

        data.Add("한국어", LANGUAGE.KOR);
        data.Add("English", LANGUAGE.ENG);
        data.Add("中國語(繁體)", LANGUAGE.CHI);
        data.Add("中国语(简体)", LANGUAGE.ZHO);
        data.Add("Italiano", LANGUAGE.ITA);
        data.Add("Español", LANGUAGE.SPA);
        data.Add("Portugues", LANGUAGE.POR);
        data.Add("Русский", LANGUAGE.RUS);
        data.Add("Indonesia", LANGUAGE.IND);
        data.Add("日本語", LANGUAGE.JPN);
        data.Add("Français", LANGUAGE.FRM);
        data.Add("Deutsch", LANGUAGE.GMH);

        IEnumerator it = data.Keys.GetEnumerator();
        while (it.MoveNext())
        {
            ITEM_INFO info = new ITEM_INFO();
            info._name = (string)it.Current;
            info._Lang = data[info._name];
            _ItemInfo.Add(info);
        }

        _listView.Refresh();
    }

    public void ClickBtn(LANGUAGE temp_lang)
    {
        //if (string.IsNullOrEmpty(_name.value))
        //    return;

        //GameInfoManager.instance.RecordRank(_name.value, Random.Range(10, 100));
        //Init();


    }

    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.A))
    //    {
    //        GameInfoManager.instance.AllDataReset();

    //        //if (!_popup.activeSelf)
    //        //    Open();
    //        //else
    //        //    Close(string.Empty);
    //    }

    //    if (Input.GetKeyDown(KeyCode.B))
    //    {
    //        AddRanking(500);
    //        //GameInfoManager.instance.ResetRankData();
    //        //Init();
    //    }
    //}

    public void RankUIActive()
    {
        if (!_popup.activeSelf)
            Open();
    }

    void Close(string param)
    {
        _popup.SetActive(false);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    private float _speed = 7f;
    private Vector3 _startScale;
    private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    public Transform _PopupTrans;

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
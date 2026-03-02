using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIRanking : MonoSingleton<UIRanking>
{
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
    private List<RANK_INFO> _rankInfo = new List<RANK_INFO>();

    protected override void Awake()
    {
        base.Awake();
        _listView.OnGetItemCount = OnGetItemCount;
        _listView.OnUpdateItem = OnUpdateItem;
        _listView.Init();
    }

    public int OnGetItemCount()
    {
        return _rankInfo.Count;
    }

    public void OnUpdateItem(int index, GameObject item)
    {
        item.GetComponent<RankItem>().Init(_rankInfo[index]);
    }

    public void Open()
    {
        _popup.SetActive(true);
        Init();
    }

    /// <summary>
    /// 리스트 초기화
    /// </summary>
    private new void Init()
    {
        _rankInfo.Clear();
        Dictionary<string, float> data = GameInfoManager.instance.GetRankData();

        IEnumerator it = data.Keys.GetEnumerator();
        while(it.MoveNext())
        {
            RANK_INFO info = new RANK_INFO();
            info._name = (string)it.Current;
            info._score = data[info._name];
            _rankInfo.Add(info);
        }

        //점수 소팅
        _rankInfo.Sort(new SortRankScore());
        //랭크 맥임
        for(int idx = 0; idx < _rankInfo.Count; idx++)
        {
            RANK_INFO info = _rankInfo[idx];
            info._rank = idx + 1;
            _rankInfo[idx] = info;
        }

        if (_rankInfo.Count > 13)
        {
            _listView.Refresh();

            if (GameInfoManager.instance.temp_Ranking != -1)
            {
                _listView.SetFocus(GameInfoManager.instance.temp_Ranking);
                GameInfoManager.instance.temp_Ranking = -1;
            }
            else
            {
                _listView.SetFocus(0);
            }
        }
        else
        {
            _listView.Refresh();
        }
    }

    public void AddRanking(int num)
    {
        string temp_name = "";
        float temp_score = 0.0f;

        for (int i = 0; i < num; i++)
        {
            temp_name = string.Format("Number_{0}_Man", i);
            temp_score = Random.Range(100.00f, 1500.00f);
            GameInfoManager.instance.RecordRank(temp_name, temp_score);
        }
    }

    public void RefreshInfo()
    {
        _rankInfo.Clear();
        Dictionary<string, float> data = GameInfoManager.instance.GetRankData();

        IEnumerator it = data.Keys.GetEnumerator();
        while (it.MoveNext())
        {
            RANK_INFO info = new RANK_INFO();
            info._name = (string)it.Current;
            info._score = data[info._name];
            _rankInfo.Add(info);
        }

        //점수 소팅
        _rankInfo.Sort(new SortRankScore());

        //랭크 맥임
        for (int idx = 0; idx < _rankInfo.Count; idx++)
        {
            RANK_INFO info = _rankInfo[idx];
            info._rank = idx + 1;
            _rankInfo[idx] = info;
        }

        _listView.Refresh();
    }

    public void ClickBtn()
    {
        if (string.IsNullOrEmpty(_name.value))
            return;

        GameInfoManager.instance.RecordRank(_name.value, Random.Range(10, 100));
        Init();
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
}

public class SortRankScore : IComparer<RANK_INFO>
{
    public int Compare(RANK_INFO a, RANK_INFO b)
    {
        if (a._score > b._score)
            return -1;
        if (a._score < b._score)
            return 1;

        return 0;
    }
}
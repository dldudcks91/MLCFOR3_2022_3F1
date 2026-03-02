using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public struct RANK_INFO
{
    public int _rank;
    public string _name;
    public float _score;
}

public class RankItem : MonoBehaviour
{
    public UILabel _rank;
    public UILabel _name;
    public UILabel _score;

    public GameObject _DelBtn;

    public RANK_INFO _rankInfo { get; private set; }

    private StringBuilder _sb = new StringBuilder();

    public void Init(RANK_INFO info)
    {
        //if (GameInfoManager.instance._IsCheater)
        //    _DelBtn.SetActive(true);
        //else
        //    _DelBtn.SetActive(false);

        _rankInfo = info;

        _sb.Length = 0;
        _sb.AppendFormat("{0:#,##0}", _rankInfo._rank);
        _rank.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", _rankInfo._name);
        _name.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0:#,###}", _rankInfo._score.ToString("N2"));
        _score.text = _sb.ToString();
    }

    public void DelRank()
    {
        GameInfoManager.instance.DelRankData(_rankInfo._name);
        UIRanking.instance.RefreshInfo();
    }
}

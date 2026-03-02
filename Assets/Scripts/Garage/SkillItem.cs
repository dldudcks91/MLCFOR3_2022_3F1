using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public enum SkillItemType
{
    NONE = 0,
    ACTIVE,
    PASSIVE,
}

public struct SKILL_INFO
{
    public string texturename;
    public int level;
    public string skilltitle;
    public int price;
}

public class SkillItem : MonoBehaviour
{
    public SkillItemType _ItemType;

    //public UITexture _UITexture;
    public UILabel _level;
    public UILabel _SkillTitle;
    public UILabel _Price;
    public UILabel _LockTxt;

    public SKILL_INFO _SkillInfo { get; private set; }

    private StringBuilder _sb = new StringBuilder();

    public GameObject _CoverObj;
    public GameObject _NoLockObj;

    public UISprite _UpTex;
    public GameObject _MaxTitle;

    public GameObject _MaxLevelObj;
    public UISprite _BackSprite;

    public void SetBtnInfo(int lv, string title, int price, string tname, int ulevel)
    {
        _MaxLevelObj.SetActive(false);

        if (price <= UserDataManager.instance._UserInfo._KeyMoney)
            _UpTex.spriteName = "icon_skillup_able";
        else
            _UpTex.spriteName = "icon_skillup";

        GameDataManager.instance.SetTextLanguage(_LockTxt, 131);
        ////if (lv == 0)
        ////    _CoverObj.SetActive(true);
        ////else
        //    _CoverObj.SetActive(false);

        //_UITexture.mainTexture = Resources.Load("RenderTexture/Garage/" + tname) as RenderTexture;
        _MaxTitle.SetActive(false);
        if (lv == 10)
        {
            _NoLockObj.SetActive(false);
            _MaxTitle.SetActive(true);

            _level.gameObject.SetActive(false);
            _MaxLevelObj.SetActive(true);

            if (_ItemType == SkillItemType.ACTIVE)
                _BackSprite.spriteName = "bg_frame_max_a";
            else if (_ItemType == SkillItemType.PASSIVE)
                _BackSprite.spriteName = "bg_frame_max_p";
        }

        _sb.Length = 0;
        _sb.AppendFormat("Lv {0:#,##0}", ulevel);
        _level.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", title);

        GameDataManager.instance.SetTextLanguage(_SkillTitle, title);
        //_SkillTitle.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0:#,##0}", price);
        _Price.text = _sb.ToString();

        //  랭크 UI
        SetSkillRank(_ItemType, lv);
    }

    public void Init(SKILL_INFO info)
    {
        GameDataManager.instance.SetTextLanguage(_LockTxt, 132);

        _SkillInfo = info;

        //_UITexture.mainTexture = Resources.Load("RenderTexture/Garage/" + _SkillInfo.texturename) as RenderTexture;

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,##0}", _SkillInfo.level);
        //_level.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("Lv {0:#,##0}", _SkillInfo.level);
        _level.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", _SkillInfo.skilltitle);
        _SkillTitle.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0:#,##0}", _SkillInfo.price);
        _Price.text = _sb.ToString();

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,##0}", _SkillInfo._score);
        //_score.text = _sb.ToString();
    }

    public GameObject _RankPhaseThree;
    public List<UISprite> _ListStickThree;
    public GameObject _RankPhaseTwo;
    public List<UISprite> _ListStickTwo;

    public void SetSkillRank(SkillItemType type, int level)
    {
        List<UISprite> temp_ListSprite = null;

        //  랭크 초기화 해준 (베이스, 색)
        if (level <= 3)     //  레벨이 3이하이면 3개짜리
        {
            _RankPhaseThree.SetActive(true);
            _RankPhaseTwo.SetActive(false);
            temp_ListSprite = _ListStickThree;

            //  색 초기화
            for (int i = 0; i < temp_ListSprite.Count; i++)
                temp_ListSprite[i].spriteName = "level_block_3gay";
        }
        else if (level == 10)   //  레벨이 10이면
        {
            _RankPhaseThree.SetActive(false);
            _RankPhaseTwo.SetActive(false);
            temp_ListSprite = null;

            return;
        }
        else    //  나머지는 2개짜리
        {
            _RankPhaseThree.SetActive(false);
            _RankPhaseTwo.SetActive(true);
            temp_ListSprite = _ListStickTwo;

            //  색 초기화
            for (int i = 0; i < temp_ListSprite.Count; i++)
                temp_ListSprite[i].spriteName = "level_block_2gay";
        }

        //  2칸이던 3칸이던 색깔을 정해줌
        string temp_3full = "";
        string temp_2full = "";

        switch (_ItemType)
        {
            case SkillItemType.NONE:
                break;
            case SkillItemType.ACTIVE:
                {
                    temp_3full = "level_block_3red";
                    temp_2full = "level_block_2red";
                }
                break;
            case SkillItemType.PASSIVE:
                {
                    temp_3full = "level_block_3green";
                    temp_2full = "level_block_2green";
                }
                break;
            default:
                break;
        }

        switch (level)
        {
            case 1:
                { temp_ListSprite[0].spriteName = temp_3full; } break;
            case 2:
                { temp_ListSprite[0].spriteName = temp_3full; temp_ListSprite[1].spriteName = temp_3full; } break;
            case 3:
                { temp_ListSprite[0].spriteName = temp_3full; temp_ListSprite[1].spriteName = temp_3full; temp_ListSprite[2].spriteName = temp_3full; } break;
            case 4:
                { temp_ListSprite[0].spriteName = temp_2full; } break;
            case 5:
                { temp_ListSprite[0].spriteName = temp_2full; temp_ListSprite[1].spriteName = temp_2full; } break;
            case 6:
                { temp_ListSprite[0].spriteName = temp_2full; } break;
            case 7:
                { temp_ListSprite[0].spriteName = temp_2full; temp_ListSprite[1].spriteName = temp_2full; } break;
            case 8:
                { temp_ListSprite[0].spriteName = temp_2full; } break;
            case 9:
                { temp_ListSprite[0].spriteName = temp_2full; temp_ListSprite[1].spriteName = temp_2full; } break;
        }
    }
}

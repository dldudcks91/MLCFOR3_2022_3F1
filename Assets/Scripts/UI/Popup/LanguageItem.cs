using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public struct ITEM_INFO
{
    public string _name;
    public LANGUAGE _Lang;
}

public class LanguageItem : MonoBehaviour
{
    public UILabel _name;
    LANGUAGE _Lang;
    public GameObject _Checking;
    public ITEM_INFO _itemInfo { get; private set; }
    private StringBuilder _sb = new StringBuilder();
    public LanguageToggle _LangToggle;
    static Color Sel_Color = new Color(0.0f, 0.45f, 0.874f, 1.0f);
    public UIButtonClick _UIBtnClick;

    public void Init(ITEM_INFO info, bool IsFirst)
    {
        //  언어 정보 가져다가 번역으로 뿌려줌

        //if (GameInfoManager.instance._IsCheater)
        //    _DelBtn.SetActive(true);
        //else
        //    _DelBtn.SetActive(false);

        _itemInfo = info;

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,##0}", _itemInfo._rank);
        //_rank.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", _itemInfo._name);
        _name.text = _sb.ToString();
        _Lang = _itemInfo._Lang;

        //  폰트 설정
        _LangToggle._language = _itemInfo._Lang;

        if (IsFirst)
        {
            if (GameInfoManager.instance._Language == _itemInfo._Lang)
            {
                _name.color = Sel_Color;
                _Checking.SetActive(true);
            }
            else
            {
                _name.color = Color.black;
                _Checking.SetActive(false);
            }
        }
        else
        {
            if (UILanguageView.instance._TempLangauge == _itemInfo._Lang)
            {
                _name.color = Sel_Color;
                _Checking.SetActive(true);
            }
            else
            {
                _name.color = Color.black;
                _Checking.SetActive(false);
            }
        }



        switch (_itemInfo._Lang)
        {
            case LANGUAGE.DEFULT: _name.bitmapFont = GameDataManager.instance.Namsan;  break;
            case LANGUAGE.KOR: _name.bitmapFont = GameDataManager.instance.Namsan; break;
            case LANGUAGE.ENG: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.CHI: _name.bitmapFont = GameDataManager.instance.NotoSansCJKtc; break;
            case LANGUAGE.ZHO: _name.bitmapFont = GameDataManager.instance.NotoSansCJKsc; break;
            case LANGUAGE.ITA: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.SPA: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.POR: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.RUS: _name.bitmapFont = GameDataManager.instance.NotoSansBold; break;
            case LANGUAGE.IND: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.JPN: _name.bitmapFont = GameDataManager.instance.NotoSansCJKjp; break;
            case LANGUAGE.FRM: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            case LANGUAGE.GMH: _name.bitmapFont = GameDataManager.instance.CurseCasual; break;
            default:                 break;
        }

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,###}", _itemInfo._score.ToString("N2"));
        //_score.text = _sb.ToString();
    }

    public void DelRank()
    {
        GameInfoManager.instance.DelRankData(_itemInfo._name);
        UIRanking.instance.RefreshInfo();
    }

    public void ClickBtn()
    {
        UILanguageView.instance._TempLangauge = _Lang;
        UILanguageView.instance.RefreshInfo();
    }
}

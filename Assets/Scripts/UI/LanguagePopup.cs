using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguagePopup : MonoBehaviour
{
    //LANGUAGE _TempLangauge = LANGUAGE.DEFULT;
    public List<GameObject> _CheckList;
    public List<UILabel> _LabelList;
    public List<CheckAnimation> _CheckMark;

    //public UILabel _Korean;
    //public UILabel _English;
    //public UILabel _Chaina;
    //public UILabel _Japan;
    //public UILabel _Germany;
    //public UILabel _Spain;
    //public UILabel _Arabic;

    public UILabel _TitleTxt;
    public UILabel _CancelBtnTxt;
    public UILabel _ChangeBtnTxt;

    public UICenterOnChild _CenterC;
    public UILanguageView _LangUI;
    static Color Sel_Color = new Color(0.0f, 0.45f, 0.874f, 1.0f);

    public SpringPanel temp_Sp;

    void OnEnable()
    {
        //ResetChecking();

        //GameDataManager.instance.SetTextLanguage(_Korean, 400);
        //GameDataManager.instance.SetTextLanguage(_Korean, 401);
        //GameDataManager.instance.SetTextLanguage(_Korean, 402);
        //GameDataManager.instance.SetTextLanguage(_Korean, 403);
        //GameDataManager.instance.SetTextLanguage(_Korean, 404);
        //GameDataManager.instance.SetTextLanguage(_Korean, 405);
        //GameDataManager.instance.SetTextLanguage(_Korean, 406);
        //GameDataManager.instance.SetTextLanguage(_Korean, 407);
        //GameDataManager.instance.SetTextLanguage(_Korean, 407);

        AndroidEscape.instance.CState = CurrentState.OPTION_LANGUAGE;

        GameDataManager.instance.SetTextLanguage(_TitleTxt, 400);
        GameDataManager.instance.SetTextLanguage(_CancelBtnTxt, 707);
        GameDataManager.instance.SetTextLanguage(_ChangeBtnTxt, 708);

        //_LangUI.Open();
    }

    public void ResetChecking()
    {
        for (int i = 0; i < _CheckList.Count; i++)
            _CheckList[i].SetActive(false);

        for (int i = 0; i < _LabelList.Count; i++)
            _LabelList[i].color = Color.black;

        //for (int i = 0; i < _CheckMark.Count; i++)
        //    _CheckMark[i].SetActiveFalse();

        switch (GameInfoManager.instance._Language)
        {
            case LANGUAGE.DEFULT:
                break;
            case LANGUAGE.KOR: { _CheckList[0].SetActive(true); _LabelList[0].color = Sel_Color; _CenterC.CenterOn(_CheckList[0].transform.parent); } break;
            case LANGUAGE.ENG: { _CheckList[1].SetActive(true); _LabelList[1].color = Sel_Color; _CenterC.CenterOn(_CheckList[1].transform.parent); } break;
            case LANGUAGE.CHI: { _CheckList[2].SetActive(true); _LabelList[2].color = Sel_Color; _CenterC.CenterOn(_CheckList[2].transform.parent); } break;
            case LANGUAGE.ZHO: { _CheckList[3].SetActive(true); _LabelList[3].color = Sel_Color; _CenterC.CenterOn(_CheckList[3].transform.parent); } break;
            case LANGUAGE.ITA: { _CheckList[4].SetActive(true); _LabelList[4].color = Sel_Color; _CenterC.CenterOn(_CheckList[4].transform.parent); } break;
            case LANGUAGE.SPA: { _CheckList[5].SetActive(true); _LabelList[5].color = Sel_Color; _CenterC.CenterOn(_CheckList[5].transform.parent); } break;
            case LANGUAGE.POR: { _CheckList[6].SetActive(true); _LabelList[6].color = Sel_Color; _CenterC.CenterOn(_CheckList[6].transform.parent); } break;
            case LANGUAGE.RUS: { _CheckList[7].SetActive(true); _LabelList[7].color = Sel_Color; _CenterC.CenterOn(_CheckList[7].transform.parent); } break;
            case LANGUAGE.IND: { _CheckList[8].SetActive(true); _LabelList[8].color = Sel_Color; _CenterC.CenterOn(_CheckList[8].transform.parent); } break;
            case LANGUAGE.JPN: { _CheckList[9].SetActive(true); _LabelList[9].color = Sel_Color; _CenterC.CenterOn(_CheckList[9].transform.parent); } break;
            case LANGUAGE.FRM: { _CheckList[10].SetActive(true); _LabelList[10].color = Sel_Color; _CenterC.CenterOn(_CheckList[10].transform.parent); } break;
            case LANGUAGE.GMH: { _CheckList[11].SetActive(true); _LabelList[11].color = Sel_Color; _CenterC.CenterOn(_CheckList[11].transform.parent); } break;
        }
    }

    private void OnDisable()
    {
        AndroidEscape.instance.CState = CurrentState.OPTION_PAGE;
        
    }

    public void SelectLanguage(GameObject obj)
    {
        for (int i = 0; i < _CheckList.Count; i++)
            _CheckList[i].SetActive(false);

        //for (int i = 0; i < _CheckMark.Count; i++)
        //    _CheckMark[i].SetActiveFalse();

        for (int i = 0; i < _LabelList.Count; i++)
            _LabelList[i].color = Color.black;

        //_TempLangauge = obj.GetComponent<LanguageToggle>()._language;
        //_TempLangauge = current.gameObject.GetComponent<LanguageToggle>()._language;

        //switch (_TempLangauge)
        //{
        //    case LANGUAGE.DEFULT:
        //        break;
        //    //case LANGUAGE.KOR: { _CheckMark[0].SetActiveTrue(); _CheckList[0].SetActive(true); _LabelList[0].color = Sel_Color; } break;
        //    //case LANGUAGE.ENG: { _CheckMark[1].SetActiveTrue(); _CheckList[1].SetActive(true); _LabelList[1].color = Sel_Color; } break;
        //    //case LANGUAGE.CHI: { _CheckMark[2].SetActiveTrue(); _CheckList[2].SetActive(true); _LabelList[2].color = Sel_Color; } break;
        //    //case LANGUAGE.ZHO: { _CheckMark[3].SetActiveTrue(); _CheckList[3].SetActive(true); _LabelList[3].color = Sel_Color; } break;
        //    //case LANGUAGE.ITA: { _CheckMark[4].SetActiveTrue(); _CheckList[4].SetActive(true); _LabelList[4].color = Sel_Color; } break;
        //    //case LANGUAGE.SPA: { _CheckMark[5].SetActiveTrue(); _CheckList[5].SetActive(true); _LabelList[5].color = Sel_Color; } break;
        //    //case LANGUAGE.POR: { _CheckMark[6].SetActiveTrue(); _CheckList[6].SetActive(true); _LabelList[6].color = Sel_Color; } break;
        //    //case LANGUAGE.RUS: { _CheckMark[7].SetActiveTrue(); _CheckList[7].SetActive(true); _LabelList[7].color = Sel_Color; } break;
        //    //case LANGUAGE.IND: { _CheckMark[8].SetActiveTrue(); _CheckList[8].SetActive(true); _LabelList[8].color = Sel_Color; } break;
        //    //case LANGUAGE.JPN: { _CheckMark[9].SetActiveTrue(); _CheckList[9].SetActive(true); _LabelList[9].color = Sel_Color; } break;
        //    //case LANGUAGE.FRM: { _CheckMark[10].SetActiveTrue(); _CheckList[10].SetActive(true); _LabelList[10].color = Sel_Color; } break;
        //    //case LANGUAGE.GMH: { _CheckMark[11].SetActiveTrue(); _CheckList[11].SetActive(true); _LabelList[11].color = Sel_Color; } break;

        //    case LANGUAGE.KOR: {_CheckList[0].SetActive(true); _LabelList[0].color = Sel_Color; } break;
        //    case LANGUAGE.ENG: {_CheckList[1].SetActive(true); _LabelList[1].color = Sel_Color; } break;
        //    case LANGUAGE.CHI: {_CheckList[2].SetActive(true); _LabelList[2].color = Sel_Color; } break;
        //    case LANGUAGE.ZHO: {_CheckList[3].SetActive(true); _LabelList[3].color = Sel_Color; } break;
        //    case LANGUAGE.ITA: {_CheckList[4].SetActive(true); _LabelList[4].color = Sel_Color; } break;
        //    case LANGUAGE.SPA: {_CheckList[5].SetActive(true); _LabelList[5].color = Sel_Color; } break;
        //    case LANGUAGE.POR: {_CheckList[6].SetActive(true); _LabelList[6].color = Sel_Color; } break;
        //    case LANGUAGE.RUS: {_CheckList[7].SetActive(true); _LabelList[7].color = Sel_Color; } break;
        //    case LANGUAGE.IND: {_CheckList[8].SetActive(true); _LabelList[8].color = Sel_Color; } break;
        //    case LANGUAGE.JPN: {_CheckList[9].SetActive(true); _LabelList[9].color = Sel_Color; } break;
        //    case LANGUAGE.FRM: { _CheckList[10].SetActive(true); _LabelList[10].color = Sel_Color; } break;
        //    case LANGUAGE.GMH: { _CheckList[11].SetActive(true); _LabelList[11].color = Sel_Color; } break;
        //    default:
        //        break;
        //}
    }

    public void CancelBtn()
    {
        //DestroyImmediate(temp_Sp.GetComponent<SpringPanel>());
        temp_Sp._isForce = true;
        switch (UILanguageView.instance._TempLangauge)
        {
            case LANGUAGE.DEFULT: temp_Sp._posX = 0; break;
            case LANGUAGE.KOR: temp_Sp._posX = 1; break;
            case LANGUAGE.ENG: temp_Sp._posX = 15; break;
            case LANGUAGE.CHI: temp_Sp._posX = 15; break;
            case LANGUAGE.ZHO: temp_Sp._posX = 44; break;
            case LANGUAGE.ITA: temp_Sp._posX = 142; break;
            case LANGUAGE.SPA: temp_Sp._posX = 240; break;
            case LANGUAGE.POR: temp_Sp._posX = 338; break;
            case LANGUAGE.RUS: temp_Sp._posX = 436; break;
            case LANGUAGE.IND: temp_Sp._posX = 661; break;
            case LANGUAGE.JPN: temp_Sp._posX = 661; break;
            case LANGUAGE.FRM: temp_Sp._posX = 661; break;
            case LANGUAGE.GMH: temp_Sp._posX = 661; break;
        }

        //  종료
        gameObject.SetActive(false);
    }

    public void ChangeBtn()
    {
        temp_Sp._isForce = true;
        switch (UILanguageView.instance._TempLangauge)
        {
            case LANGUAGE.DEFULT: temp_Sp._posX = 0; break;
            case LANGUAGE.KOR: temp_Sp._posX = 1; break;
            case LANGUAGE.ENG: temp_Sp._posX = 15; break;
            case LANGUAGE.CHI: temp_Sp._posX = 15; break;
            case LANGUAGE.ZHO: temp_Sp._posX = 44; break;
            case LANGUAGE.ITA: temp_Sp._posX = 142; break;
            case LANGUAGE.SPA: temp_Sp._posX = 240; break;
            case LANGUAGE.POR: temp_Sp._posX = 338; break;
            case LANGUAGE.RUS: temp_Sp._posX = 436; break;
            case LANGUAGE.IND: temp_Sp._posX = 661; break;
            case LANGUAGE.JPN: temp_Sp._posX = 661; break;
            case LANGUAGE.FRM: temp_Sp._posX = 661; break;
            case LANGUAGE.GMH: temp_Sp._posX = 661; break;
        }

        //DestroyImmediate(temp_Sp.GetComponent<SpringPanel>());

        //  적용하고
        LocalDatabase.instance.SetIsLanguage((int)UILanguageView.instance._TempLangauge);

        GameInfoManager.instance._Language = UILanguageView.instance._TempLangauge;
        //ResetChecking();

        //  종료
        gameObject.SetActive(false);
    }

    //public void OnChangeToggle()
    //{
    //    UIToggle current = UIToggle.current;

    //    if (current.value == false)
    //        return;

    //    switch (current.name)
    //    {
    //        case "KOR": { _CheckList[0].SetActive(true); } break;
    //        case "ENG": { _CheckList[1].SetActive(true); } break;
    //        case "CHI": { _CheckList[2].SetActive(true); } break;
    //        case "ZHO": { _CheckList[3].SetActive(true); } break;
    //        case "ITA": { _CheckList[4].SetActive(true); } break;
    //        case "SPA": { _CheckList[5].SetActive(true); } break;
    //        case "POR": { _CheckList[6].SetActive(true); } break;
    //        case "RUS": { _CheckList[7].SetActive(true); } break;
    //        case "IND": { _CheckList[8].SetActive(true); } break;
    //        case "JPN": { _CheckList[9].SetActive(true); } break;
    //        case "FRM": { _CheckList[10].SetActive(true); } break;
    //        case "SMH": { _CheckList[11].SetActive(true); } break;
    //    }
    //}
}

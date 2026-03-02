using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public struct BlockData
{
    public int _index { get; set; }
    public List<blockweight> _weightList { get; set; }
}

public struct ObjectCntData
{
    public int _index { get; set; }
    public string _name { get; set; }
    public List<objectweight> _weightList { get; set; }
}

public struct MapData
{
    public int _index { get; set; }
    public string _block { get; set; }
    public string _filename { get; set; }
    public int _map { get; set; }
    public int _carnum { get; set; }
    public int _cartype { get; set; }
    public int _carpos { get; set; }
    public int _level { get; set; }
    public int _levelplus { get; set; }
    public int[] _linkmapnum { get; set; }
}

public struct BlankData
{
    public int _index { get; set; }
    public List<int> _probabilityList { get; set; }
}

public struct CarTypeData
{
    public int _index { get; set; }
    public string _typename { get; set; }
    public List<int> _probabilityList { get; set; }
}

public struct CarPassiveData
{
    public int _index { get; set; }
    public string _name { get; set; }
    public List<int> _probabilityList { get; set; }
}

public struct CarPassiveProbData
{
    public int _index { get; set; }
    public string _name { get; set; }
    public List<int> _probabilityList { get; set; }
}

public struct StageData
{
    public int _index { get; set; }
    public int _stagenum { get; set; }
    public int _mapindex { get; set; }
    public int _objectCntindex { get; set; }    //  추가 하여야 함
    public int _cartypeindex { get; set; }
    public int _carpassive { get; set; }
    public int _itemprob { get; set; }
    public int _oilprob { get; set; }
    public int _obstacleindex { get; set; }

    public int _blanktypeindex { get; set; }    //  삭제
    public int _blankprob { get; set; }     //  삭제

    public int _oilamount { get; set; }
    public int _playtime { get; set; }
    public int _goalscore { get; set; }
    public int _ambulanceprob { get; set; }
    public int _carspeed { get; set; }
    public int _stagetype { get; set; }
    public int _KeyMoney { get; set; }
}

public struct BlockProb
{
    public int _index { get; set; }
    public int _num { get; set; }
    public List<mapweight> _weightList { get; set; }
}

public struct mapweight
{
    public int _mapnum { get; set; }
    public int _weight { get; set; }
}

public struct blockweight
{
    public int _blocknum { get; set; }
    public int _weight { get; set; }
}

public struct objectweight
{
    public int _objectnum { get; set; }
    public int _weight { get; set; }
}

public struct MapINPerClass
{
    public string _name { get; set; }
    public int _mapIndex { get; set; }
}

public struct ObstacleData
{
    public int _index { get; set; }
    public int _num { get; set; }
    public List<int> _weightList { get; set; }
}

public struct ItempropData
{
    public int _index { get; set; }
    public List<int> _weightList { get; set; }
}

public struct OilpropData
{
    public int _index { get; set; }
    public List<int> _weightList { get; set; }
}

public struct StageMapPosData
{
    public int _index { get; set; }
    public float _progressvalue { get; set; }
}

public struct LoadingTipData
{
    public int _index { get; set; }
    public string _texteng { get; set; }
    public string _textkor { get; set; }
}

public struct StartGameTextData
{
    public int _index { get; set; }
    public string _texteng { get; set; }
    public string _textkor { get; set; }
}

public struct GameTextData
{
    public int _index { get; set; }
    public List<string> _LTexts { get; set; }
}

public struct InfiniteModeData
{
    public int _index { get; set; }
    public int _stagenum { get; set; }
}

//public struct MultiModeData
//{
//    public int _index { get; set; }
//    public List<int> _LBlockNums { get; set; }
//}

public struct SkillData
{
    public int _index { get; set; }
    public int _level { get; set; }
    public int _ivalue { get; set; }
    public float _fvalue { get; set; }
    public int _Ulevel { get; set; }
}

public struct SkillPrice
{
    public int _index { get; set; }
    public int _level { get; set; }
    public int _value { get; set; }
}

public class GameDataManager : MonoSingleton<GameDataManager>
{
    public Dictionary<int, MapData> _Mapdata = new Dictionary<int, MapData>();
    public Dictionary<int, BlankData> _Blankdata = new Dictionary<int, BlankData>();
    public Dictionary<int, CarTypeData> _Cartypedata = new Dictionary<int, CarTypeData>();
    public Dictionary<int, StageData> _Stagedata = new Dictionary<int, StageData>();

    public Dictionary<int, List<int>> _MapRankdata = new Dictionary<int, List<int>>();
    public Dictionary<int, List<MapINPerClass>> _MapPerClassdata = new Dictionary<int, List<MapINPerClass>>();

    public Dictionary<int, Dictionary<int, string>> _CarAllocateData = new Dictionary<int, Dictionary<int, string>>();
    public Dictionary<int, BlockProb> _BlockProbData = new Dictionary<int, BlockProb>();

    public Dictionary<int, BlockData> _BlockData = new Dictionary<int, BlockData>();    //  블록 그룹 가중치 데이터
    public Dictionary<int, List<int>> _BlockGroupData = new Dictionary<int, List<int>>(); //  블록 그룹 리스트
    public Dictionary<int, ObjectCntData> _ObjectCntData = new Dictionary<int, ObjectCntData>();    //  블록 오브젝트 수 확률 데이터

    public Dictionary<int, CarPassiveData> _CarPassivedata = new Dictionary<int, CarPassiveData>();
    public Dictionary<int, CarPassiveProbData> _CarPassiveProbdata = new Dictionary<int, CarPassiveProbData>();

    public Dictionary<int, ObstacleData> _ObstacleData = new Dictionary<int, ObstacleData>();
    public Dictionary<int, ItempropData> _ItempropData = new Dictionary<int, ItempropData>();
    public Dictionary<int, OilpropData> _OilpropData = new Dictionary<int, OilpropData>();

    public Dictionary<int, StageMapPosData> _StageMapPosData = new Dictionary<int, StageMapPosData>();
    //public Dictionary<int, LoadingTipData> _LoadingTipData = new Dictionary<int, LoadingTipData>();
    public Dictionary<int, StartGameTextData> _StartGameTextData = new Dictionary<int, StartGameTextData>();

    public Dictionary<int, InfiniteModeData> _InfiniteModeData = new Dictionary<int, InfiniteModeData>();
    public Dictionary<int, List<int>> _MultiModeData = new Dictionary<int, List<int>>();

    public Dictionary<int, SkillData> _BoosterSkillData = new Dictionary<int, SkillData>();
    public Dictionary<int, SkillData> _SlowSkillData = new Dictionary<int, SkillData>();
    public Dictionary<int, SkillData> _TimeSkillData = new Dictionary<int, SkillData>();
    public Dictionary<int, SkillData> _BumperSkillData = new Dictionary<int, SkillData>();
    public Dictionary<int, SkillData> _LuckySkillData = new Dictionary<int, SkillData>();
    public Dictionary<int, SkillData> _MagnetSkillData = new Dictionary<int, SkillData>();

    public Dictionary<int, SkillPrice> _SkillPriceData = new Dictionary<int, SkillPrice>();
    public Dictionary<int, GameTextData> _GameTextData = new Dictionary<int, GameTextData>();

    public Dictionary<int, GameTextData> _StageLoadingTipData = new Dictionary<int, GameTextData>(); //  스테이지 팁
    public Dictionary<int, GameTextData> _InfinityLoadingTipData = new Dictionary<int, GameTextData>(); //  무한 팁
    public Dictionary<int, GameTextData> _VSLoadingTipData = new Dictionary<int, GameTextData>(); //  대전 팁



    //case LANGUAGE.DEFULT: { temp_fontname = "Atlas/Namsan_F"; temp_index = 0; } break;
    //case LANGUAGE.KOR: { temp_fontname = "Atlas/Namsan_F"; temp_index = 1; } break;
    //case LANGUAGE.ENG: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 2; } break;
    //case LANGUAGE.CHI: { temp_fontname = "Atlas/NotoSansCJKtc_F"; temp_index = 3; } break;
    //case LANGUAGE.ZHO: { temp_fontname = "Atlas/NotoSansCJKsc_F"; temp_index = 4; } break;
    //case LANGUAGE.ITA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 5; } break;
    //case LANGUAGE.SPA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 6; } break;
    //case LANGUAGE.POR: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 7; } break;
    //case LANGUAGE.RUS: { temp_fontname = "Atlas/NotoSansBold_F"; temp_index = 8; } break;
    //case LANGUAGE.IND: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 9; } break;
    //case LANGUAGE.JPN: { temp_fontname = "Atlas/NotoSansCJKjp_F"; temp_index = 10; } break;
    //case LANGUAGE.FRM: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 11; } break;
    //case LANGUAGE.GMH: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 12; } break;

    //  Font
    public GameObject NamsanObj = null;
    public GameObject CurseCasualObj = null;
    public GameObject NotoSansCJKtcObj = null;
    public GameObject NotoSansCJKscObj = null;
    public GameObject NotoSansBoldObj = null;
    public GameObject NotoSansCJKjpObj = null;

    public UIFont Namsan = null;
    public UIFont CurseCasual = null;
    public UIFont NotoSansCJKtc = null;
    public UIFont NotoSansCJKsc = null;
    public UIFont NotoSansBold = null;
    public UIFont NotoSansCJKjp = null;

    public System.Random _Random;

    protected override void Awake()
    {
        _Random = new System.Random((int)System.DateTime.Now.Ticks);
        DontDestroyOnLoad(gameObject);
    }

    public int Random(int min, int max)
    {
        _Random = new System.Random((int)System.DateTime.Now.Ticks);
        return _Random.Next(min, max);
    }

    public override void Init()
    {
        //Application.targetFrameRate = 60;

        Namsan = NamsanObj.GetComponent<UIFont>();
        CurseCasual = CurseCasualObj.GetComponent<UIFont>();
        NotoSansCJKtc = NotoSansCJKtcObj.GetComponent<UIFont>();
        NotoSansCJKsc = NotoSansCJKscObj.GetComponent<UIFont>();
        NotoSansBold = NotoSansBoldObj.GetComponent<UIFont>();
        NotoSansCJKjp = NotoSansCJKjpObj.GetComponent<UIFont>();

        //GameObject obj = Resources.Load<GameObject>("Atlas/Namsan_F");
        //NamsanObj = Instantiate(obj);
        //Namsan = NamsanObj.GetComponent<UIFont>();

        //obj = Resources.Load<GameObject>("Atlas/CurseCasual_F");
        //CurseCasualObj = Instantiate(obj);
        //CurseCasual = CurseCasualObj.GetComponent<UIFont>();

        //obj = Resources.Load<GameObject>("Atlas/NotoSansCJKtc_F");
        //NotoSansCJKtcObj = Instantiate(obj);
        //NotoSansCJKtc = NotoSansCJKtcObj.GetComponent<UIFont>();

        //obj = Resources.Load<GameObject>("Atlas/NotoSansCJKsc_F");
        //NotoSansCJKscObj = Instantiate(obj);
        //NotoSansCJKsc = NotoSansCJKscObj.GetComponent<UIFont>();

        //obj = Resources.Load<GameObject>("Atlas/NotoSansBold_F");
        //NotoSansBoldObj = Instantiate(obj);
        //NotoSansBold = NotoSansBoldObj.GetComponent<UIFont>();

        //obj = Resources.Load<GameObject>("Atlas/NotoSansCJKjp_F");
        //NotoSansCJKjpObj = Instantiate(obj);
        //NotoSansCJKjp = NotoSansCJKjpObj.GetComponent<UIFont>();

        //DontDestroyOnLoad(gameObject);
    }

    public static void SendProtocalMSG(string methodString, params object[] parameters)
    {
        HashSet<GameObject> objectsToCall = new HashSet<GameObject>();

        Component[] targetComponents = (Component[])GameObject.FindObjectsOfType(typeof(MonoBehaviour));

        for (int index = 0; index < targetComponents.Length; index++)
        {
            objectsToCall.Add(targetComponents[index].gameObject);
        }

        foreach (GameObject gameObject in objectsToCall)
        {
            if (parameters != null)
            {
                if (parameters.Length == 0)
                    gameObject.SendMessage(methodString, SendMessageOptions.DontRequireReceiver);
                else if (parameters.Length == 1)
                    gameObject.SendMessage(methodString, parameters[0], SendMessageOptions.DontRequireReceiver);
                else
                    gameObject.SendMessage(methodString, parameters, SendMessageOptions.DontRequireReceiver);
            }
            else
            {
                gameObject.SendMessage(methodString, SendMessageOptions.DontRequireReceiver);
            }
            /*
            if (parameters != null && parameters.Length == 1) {
                gameObject.SendMessage (methodString, parameters [0], SendMessageOptions.DontRequireReceiver);
            } else {
                gameObject.SendMessage (methodString, parameters, SendMessageOptions.DontRequireReceiver);
            }
            */
        }
    }

    //KOR,    //  한국어
    //ENG, //  영어
    //CHI, //  중국어 번체
    //ZHO, //  중국어 간체
    //ITA, //  이탈리아어
    //SPA, //  스페인어
    //POR, //  포르투갈어
    //RUS, //  러시아어
    //IND, //  인도네시아어
    //JPN, //  일본어
    //FRM, //  프랑스어
    //GMH, //  독일어

    public string GetTextLanguage(int index)
    {
        string temp_txt = "";

        switch (GameInfoManager.instance._Language)
        {
            case LANGUAGE.DEFULT: { temp_txt = _GameTextData[index]._LTexts[0]; } break;
            case LANGUAGE.KOR: { temp_txt = _GameTextData[index]._LTexts[1]; } break;
            case LANGUAGE.ENG: { temp_txt = _GameTextData[index]._LTexts[2]; } break;
            case LANGUAGE.CHI: { temp_txt = _GameTextData[index]._LTexts[3]; } break;
            case LANGUAGE.ZHO: { temp_txt = _GameTextData[index]._LTexts[4]; } break;
            case LANGUAGE.ITA: { temp_txt = _GameTextData[index]._LTexts[5]; } break;
            case LANGUAGE.SPA: { temp_txt = _GameTextData[index]._LTexts[6]; } break;
            case LANGUAGE.POR: { temp_txt = _GameTextData[index]._LTexts[7]; } break;
            case LANGUAGE.RUS: { temp_txt = _GameTextData[index]._LTexts[8]; } break;
            case LANGUAGE.IND: { temp_txt = _GameTextData[index]._LTexts[9]; } break;
            case LANGUAGE.JPN: { temp_txt = _GameTextData[index]._LTexts[10]; } break;
            case LANGUAGE.FRM: { temp_txt = _GameTextData[index]._LTexts[11]; } break;
            case LANGUAGE.GMH: { temp_txt = _GameTextData[index]._LTexts[12]; } break;
            default: { } break;
        }

        return temp_txt;
    }

    public void SetTextLanguage(UILabel label, int index, float cur)
    {
        int temp_index = 0;

        switch (GameInfoManager.instance._Language)
        {
            case LANGUAGE.DEFULT: { label.bitmapFont = Namsan; temp_index = 0; } break;
            case LANGUAGE.KOR: { label.bitmapFont = Namsan; temp_index = 1; } break;
            case LANGUAGE.ENG: { label.bitmapFont = CurseCasual; temp_index = 2; } break;
            case LANGUAGE.CHI: { label.bitmapFont = NotoSansCJKtc; temp_index = 3; } break;
            case LANGUAGE.ZHO: { label.bitmapFont = NotoSansCJKsc; temp_index = 4; } break;
            case LANGUAGE.ITA: { label.bitmapFont = CurseCasual; temp_index = 5; } break;
            case LANGUAGE.SPA: { label.bitmapFont = CurseCasual; temp_index = 6; } break;
            case LANGUAGE.POR: { label.bitmapFont = CurseCasual; temp_index = 7; } break;
            case LANGUAGE.RUS: { label.bitmapFont = NotoSansBold; temp_index = 8; } break;
            case LANGUAGE.IND: { label.bitmapFont = CurseCasual; temp_index = 9; } break;
            case LANGUAGE.JPN: { label.bitmapFont = NotoSansCJKjp; temp_index = 10; } break;
            case LANGUAGE.FRM: { label.bitmapFont = CurseCasual; temp_index = 11; } break;
            case LANGUAGE.GMH: { label.bitmapFont = CurseCasual; temp_index = 12; } break;
            default: { } break;
        }

        if (!label._IsFirstWrite)
        {
            label._IsFirstWrite = true;
            label._DefaultSize = label.defaultFontSize;
        }

        if (GameInfoManager.instance._Language == LANGUAGE.KOR)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.8f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.CHI || GameInfoManager.instance._Language == LANGUAGE.JPN || GameInfoManager.instance._Language == LANGUAGE.ZHO)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.97f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.RUS)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.9f);
        }
        else
        {
            label.fontSize = label._DefaultSize;
        }

        string temp_s = _GameTextData[index]._LTexts[temp_index];
        string temp_value = string.Format(temp_s, cur);
        label.text = temp_value;
    }

    public void SetTextLanguage(UILabel label, int index, float cur, float up)
    {
        int temp_index = 0;

        switch (GameInfoManager.instance._Language)
        {
            //case LANGUAGE.DEFULT: { temp_fontname = "Atlas/Namsan_F"; temp_index = 0; } break;
            //case LANGUAGE.KOR: { temp_fontname = "Atlas/Namsan_F"; temp_index = 1; } break;
            //case LANGUAGE.ENG: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 2; } break;
            //case LANGUAGE.CHI: { temp_fontname = "Atlas/NotoSansCJKtc_F"; temp_index = 3; } break;
            //case LANGUAGE.ZHO: { temp_fontname = "Atlas/NotoSansCJKsc_F"; temp_index = 4; } break;
            //case LANGUAGE.ITA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 5; } break;
            //case LANGUAGE.SPA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 6; } break;
            //case LANGUAGE.POR: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 7; } break;
            //case LANGUAGE.RUS: { temp_fontname = "Atlas/NotoSansBold_F"; temp_index = 8; } break;
            //case LANGUAGE.IND: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 9; } break;
            //case LANGUAGE.JPN: { temp_fontname = "Atlas/NotoSansCJKjp_F"; temp_index = 10; } break;
            //case LANGUAGE.FRM: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 11; } break;
            //case LANGUAGE.GMH: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 12; } break;
            //default: { } break;

            case LANGUAGE.DEFULT: { label.bitmapFont = Namsan; temp_index = 0; } break;
            case LANGUAGE.KOR: { label.bitmapFont = Namsan; temp_index = 1; } break;
            case LANGUAGE.ENG: { label.bitmapFont = CurseCasual; temp_index = 2; } break;
            case LANGUAGE.CHI: { label.bitmapFont = NotoSansCJKtc; temp_index = 3; } break;
            case LANGUAGE.ZHO: { label.bitmapFont = NotoSansCJKsc; temp_index = 4; } break;
            case LANGUAGE.ITA: { label.bitmapFont = CurseCasual; temp_index = 5; } break;
            case LANGUAGE.SPA: { label.bitmapFont = CurseCasual; temp_index = 6; } break;
            case LANGUAGE.POR: { label.bitmapFont = CurseCasual; temp_index = 7; } break;
            case LANGUAGE.RUS: { label.bitmapFont = NotoSansBold; temp_index = 8; } break;
            case LANGUAGE.IND: { label.bitmapFont = CurseCasual; temp_index = 9; } break;
            case LANGUAGE.JPN: { label.bitmapFont = NotoSansCJKjp; temp_index = 10; } break;
            case LANGUAGE.FRM: { label.bitmapFont = CurseCasual; temp_index = 11; } break;
            case LANGUAGE.GMH: { label.bitmapFont = CurseCasual; temp_index = 12; } break;
            default: { } break;
        }

        if (!label._IsFirstWrite)
        {
            label._IsFirstWrite = true;
            label._DefaultSize = label.defaultFontSize;
        }

        if (GameInfoManager.instance._Language == LANGUAGE.KOR)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.8f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.CHI || GameInfoManager.instance._Language == LANGUAGE.JPN || GameInfoManager.instance._Language == LANGUAGE.ZHO)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.97f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.RUS)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.9f);
        }
        else
        {
            label.fontSize = label._DefaultSize;
        }

        ////if (font == null)
        ////{
        //    GameObject obj = Resources.Load<GameObject>(temp_fontname);
        //    font = Instantiate(obj);
        ////}

        //label.bitmapFont = font.GetComponent<UIFont>();
        string temp_s = _GameTextData[index]._LTexts[temp_index];
        string temp_value = string.Format(temp_s, cur, up);
        label.text = temp_value;
    }

    public void SetTextLanguage(UILabel label, string txt)
    {
        switch (GameInfoManager.instance._Language)
        {
            //case LANGUAGE.DEFULT: { temp_fontname = "Atlas/Namsan_F"; } break;
            //case LANGUAGE.KOR: { temp_fontname = "Atlas/Namsan_F"; } break;
            //case LANGUAGE.ENG: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.CHI: { temp_fontname = "Atlas/NotoSansCJKtc_F"; } break;
            //case LANGUAGE.ZHO: { temp_fontname = "Atlas/NotoSansCJKsc_F"; } break;
            //case LANGUAGE.ITA: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.SPA: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.POR: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.RUS: { temp_fontname = "Atlas/NotoSansBold_F"; } break;
            //case LANGUAGE.IND: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.JPN: { temp_fontname = "Atlas/NotoSansCJKjp_F"; } break;
            //case LANGUAGE.FRM: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //case LANGUAGE.GMH: { temp_fontname = "Atlas/CurseCasual_F"; } break;
            //default: { } break;

            case LANGUAGE.DEFULT: { label.bitmapFont = Namsan; } break;
            case LANGUAGE.KOR: { label.bitmapFont = Namsan; } break;
            case LANGUAGE.ENG: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.CHI: { label.bitmapFont = NotoSansCJKtc; } break;
            case LANGUAGE.ZHO: { label.bitmapFont = NotoSansCJKsc; } break;
            case LANGUAGE.ITA: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.SPA: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.POR: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.RUS: { label.bitmapFont = NotoSansBold; } break;
            case LANGUAGE.IND: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.JPN: { label.bitmapFont = NotoSansCJKjp; } break;
            case LANGUAGE.FRM: { label.bitmapFont = CurseCasual; } break;
            case LANGUAGE.GMH: { label.bitmapFont = CurseCasual; } break;
            default: { } break;
        }

        if (!label._IsFirstWrite)
        {
            label._IsFirstWrite = true;
            label._DefaultSize = label.defaultFontSize;
        }

        if (GameInfoManager.instance._Language == LANGUAGE.KOR)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.8f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.CHI || GameInfoManager.instance._Language == LANGUAGE.JPN || GameInfoManager.instance._Language == LANGUAGE.ZHO)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.97f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.RUS)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.9f);
        }
        else
        {
            label.fontSize = label._DefaultSize;
        }

        ////if (font == null)
        ////{
        //    GameObject obj = Resources.Load<GameObject>(temp_fontname);
        //    font = Instantiate(obj);
        ////}

        //label.bitmapFont = font.GetComponent<UIFont>();
        label.text = txt;
    }


    public void SetTextLanguage(UILabel label, int index)
    {
        int temp_index = 0;

        switch (GameInfoManager.instance._Language)
        {
            //case LANGUAGE.DEFULT: { temp_fontname = "Atlas/Namsan_F"; temp_index = 0; } break;
            //case LANGUAGE.KOR: { temp_fontname = "Atlas/Namsan_F"; temp_index = 1; } break;
            //case LANGUAGE.ENG: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 2; } break;
            //case LANGUAGE.CHI: { temp_fontname = "Atlas/NotoSansCJKtc_F"; temp_index = 3; } break;
            //case LANGUAGE.ZHO: { temp_fontname = "Atlas/NotoSansCJKsc_F"; temp_index = 4; } break;
            //case LANGUAGE.ITA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 5; } break;
            //case LANGUAGE.SPA: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 6; } break;
            //case LANGUAGE.POR: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 7; } break;
            //case LANGUAGE.RUS: { temp_fontname = "Atlas/NotoSansBold_F"; temp_index = 8; } break;
            //case LANGUAGE.IND: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 9; } break;
            //case LANGUAGE.JPN: { temp_fontname = "Atlas/NotoSansCJKjp_F"; temp_index = 10; } break;
            //case LANGUAGE.FRM: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 11; } break;
            //case LANGUAGE.GMH: { temp_fontname = "Atlas/CurseCasual_F"; temp_index = 12; } break;
            //default: { } break;

            case LANGUAGE.DEFULT: { label.bitmapFont = Namsan; temp_index = 0; } break;
            case LANGUAGE.KOR: { label.bitmapFont = Namsan; temp_index = 1; } break;
            case LANGUAGE.ENG: { label.bitmapFont = CurseCasual; temp_index = 2; } break;
            case LANGUAGE.CHI: { label.bitmapFont = NotoSansCJKtc; temp_index = 3; } break;
            case LANGUAGE.ZHO: { label.bitmapFont = NotoSansCJKsc; temp_index = 4; } break;
            case LANGUAGE.ITA: { label.bitmapFont = CurseCasual; temp_index = 5; } break;
            case LANGUAGE.SPA: { label.bitmapFont = CurseCasual; temp_index = 6; } break;
            case LANGUAGE.POR: { label.bitmapFont = CurseCasual; temp_index = 7; } break;
            case LANGUAGE.RUS: { label.bitmapFont = NotoSansBold; temp_index = 8; } break;
            case LANGUAGE.IND: { label.bitmapFont = CurseCasual; temp_index = 9; } break;
            case LANGUAGE.JPN: { label.bitmapFont = NotoSansCJKjp; temp_index = 10; } break;
            case LANGUAGE.FRM: { label.bitmapFont = CurseCasual; temp_index = 11; } break;
            case LANGUAGE.GMH: { label.bitmapFont = CurseCasual; temp_index = 12; } break;
            default: { } break;
        }

        ////if (font == null)
        ////{
        //    GameObject obj = Resources.Load<GameObject>(temp_fontname);
        //    font = Instantiate(obj);
        ////}

        if (!label._IsFirstWrite)
        {
            label._IsFirstWrite = true;
            label._DefaultSize = label.defaultFontSize;
        }

        if (GameInfoManager.instance._Language == LANGUAGE.KOR)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.8f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.CHI || GameInfoManager.instance._Language == LANGUAGE.JPN || GameInfoManager.instance._Language == LANGUAGE.ZHO)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.97f);
            label.spacingY = 6;
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.RUS)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.9f);
        }
        else
        {
            label.fontSize = label._DefaultSize;
        }

        //label.bitmapFont = font.GetComponent<UIFont>();
        label.text = _GameTextData[index]._LTexts[temp_index];

        //switch (GameInfoManager.instance._Language)
        //{
        //    case LANGUAGE.DEFULT:
        //        {
        //            if (font == null)
        //            {
        //                GameObject obj = Resources.Load<GameObject>("Atlas/Namsan_F");
        //                //GameObject obj = Resources.Load<GameObject>("Atlas/Goyang");
        //                font = Instantiate(obj);
        //            }

        //            if (!label._IsFirstWrite)
        //            {
        //                label._IsFirstWrite = true;
        //                label._DefaultSize = label.defaultFontSize;
        //            }

        //            label.fontSize = label._DefaultSize;
        //            label.fontSize = (int)(label.fontSize * 0.8f);
        //            //UIFont font = Instantiate(obj) as UIFont;
        //            label.bitmapFont = font.GetComponent<UIFont>();
        //            //label.trueTypeFont = Resources.GetBuiltinResource(typeof(Font), "Atlas/Goyang") as Font;
        //            //label.trueTypeFont = Resources.GetBuiltinResource(typeof(Font), "Goyang.ttf") as Font;
        //            label.text = _GameTextData[index]._LTexts[0];
        //        }
        //        break;
        //}
    }

    public void SetTextLanguageForPrologue(UILabel label, int index)
    {
        int temp_index = 0;

        switch (GameInfoManager.instance._Language)
        {
            case LANGUAGE.DEFULT: { label.bitmapFont = Namsan; temp_index = 0; } break;
            case LANGUAGE.KOR: { label.bitmapFont = Namsan; temp_index = 1; } break;
            case LANGUAGE.ENG: { label.bitmapFont = CurseCasual; temp_index = 2; } break;
            case LANGUAGE.CHI: { label.bitmapFont = NotoSansCJKtc; temp_index = 3; } break;
            case LANGUAGE.ZHO: { label.bitmapFont = NotoSansCJKsc; temp_index = 4; } break;
            case LANGUAGE.ITA: { label.bitmapFont = CurseCasual; temp_index = 5; } break;
            case LANGUAGE.SPA: { label.bitmapFont = CurseCasual; temp_index = 6; } break;
            case LANGUAGE.POR: { label.bitmapFont = CurseCasual; temp_index = 7; } break;
            case LANGUAGE.RUS: { label.bitmapFont = NotoSansBold; temp_index = 8; } break;
            case LANGUAGE.IND: { label.bitmapFont = CurseCasual; temp_index = 9; } break;
            case LANGUAGE.JPN: { label.bitmapFont = NotoSansCJKjp; temp_index = 10; } break;
            case LANGUAGE.FRM: { label.bitmapFont = CurseCasual; temp_index = 11; } break;
            case LANGUAGE.GMH: { label.bitmapFont = CurseCasual; temp_index = 12; } break;
            default: { } break;
        }

        if (!label._IsFirstWrite)
        {
            label._IsFirstWrite = true;
            label._DefaultSize = label.defaultFontSize;
        }

        if (GameInfoManager.instance._Language == LANGUAGE.KOR)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.8f);
            
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.CHI || GameInfoManager.instance._Language == LANGUAGE.JPN || GameInfoManager.instance._Language == LANGUAGE.ZHO)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.97f);
        }
        else if (GameInfoManager.instance._Language == LANGUAGE.RUS)
        {
            label.fontSize = label._DefaultSize;
            label.fontSize = (int)(label.fontSize * 0.9f);
        }
        else
        {
            label.fontSize = label._DefaultSize;
        }

        //  프롤로그는 무조건 행간이 8이어야 함
        label.spacingY = 8;
        label.text = _GameTextData[index]._LTexts[temp_index];
    }
}

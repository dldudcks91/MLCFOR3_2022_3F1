using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalDatabase : MonoSingleton<LocalDatabase>
{
    public int _IsOnBGM = 1;
    public int IsOnBGM
    {
        get { return _IsOnBGM; }
        set
        {
            _IsOnBGM = value;
            SaveData_TypeInt("IsBGM", _IsOnBGM);
        }
    }

    public int _IsOnEFM = 1;
    public int IsOnEFM
    {
        get { return _IsOnEFM; }
        set
        {
            _IsOnEFM = value;
            SaveData_TypeInt("IsEFM", _IsOnEFM);
        }
    }

    public int _IsControlMode = 1;  // 1 = 버튼, 2 = 조이스틱
    public int IsControlMode
    {
        get { return _IsControlMode; }
        set
        {
            _IsControlMode = value;
            SaveData_TypeInt("IsControlMode", _IsControlMode);
        }
    }

    public int _IsOnPrologue = 1;
    public int IsOnPrologue
    {
        get { return _IsOnPrologue; }
        set
        {
            _IsOnPrologue = value;
            SaveData_TypeInt("IsPrologue", _IsOnPrologue);
        }
    }

    public int _IsOnTutorialBasic = 1;
    public int IsOnTutorialBasic
    {
        get { return _IsOnTutorialBasic; }
        set
        {
            _IsOnTutorialBasic = value;
            SaveData_TypeInt("IsOnTutorialBasic", _IsOnTutorialBasic);
        }
    }

    public int _IsOnTutorialRestore = 1;
    public int IsOnTutorialRestore
    {
        get { return _IsOnTutorialRestore; }
        set
        {
            _IsOnTutorialRestore = value;
            SaveData_TypeInt("IsOnTutorialRestore", _IsOnTutorialRestore);
        }
    }

    public int _IsOnTutorialSkill = 1;
    public int IsOnTutorialSkill
    {
        get { return _IsOnTutorialSkill; }
        set
        {
            _IsOnTutorialSkill = value;
            SaveData_TypeInt("IsOnTutorialSkill", _IsOnTutorialSkill);
        }
    }

    public int _IsLanguage = 1;
    public int IsLanguage
    {
        get { return _IsLanguage; }
        set
        {
            _IsLanguage = value;
            SaveData_TypeInt("IsLanguage", _IsLanguage);
        }
    }

    public int _IsUserDataVersion = 1;
    public int IsUserDataVersion
    {
        get { return _IsUserDataVersion; }

        set
        {
            _IsUserDataVersion = value;
            SaveData_TypeInt("USER_VERSION", _IsUserDataVersion);
        }
    }

    //public enum LANGUAGE
    //{
    //    DEFULT = 0,
    //    KOR,    //  한국어
    //    ENG, //  영어
    //    CHI, //  중국어 번체
    //    ZHO, //  중국어 간체
    //    ITA, //  이탈리아어
    //    SPA, //  스페인어
    //    POR, //  포르투갈어
    //    RUS, //  러시아어
    //    IND, //  인도네시아어
    //    JPN, //  일본어
    //    FRM, //  프랑스어
    //    GMH, //  독일어
    //}

    public UILabel _label;

    [HideInInspector]
    public string LoginCount;
    [HideInInspector]
    public string[] StageClear;

    private bool isFirstLogin;

    protected override void Awake()
    {
        DontDestroyOnLoad(this);
        //InitData();
    }

    public void InitData()
    {
        LoginCount = "LoginCount";

        //  First Login
        if (LoadData_TypeInt(LoginCount) == 0)
        {
            isFirstLogin = true;

            SaveData_TypeInt(LoginCount, 1);

            SaveData_TypeInt("IsBGM", 1);
            SaveData_TypeInt("IsEFM", 1);
            SaveData_TypeInt("IsControlMode", 1);
            SaveData_TypeInt("IsPrologue", 1);
            SaveData_TypeInt("IsOnTutorialBasic", 1);
            SaveData_TypeInt("IsOnTutorialRestore", 1);
            SaveData_TypeInt("IsOnTutorialSkill", 1);

            SystemLanguage sl = Application.systemLanguage;

            _IsLanguage = (int)LANGUAGE.ENG;

            switch (sl)
            {
                case SystemLanguage.Afrikaans:
                case SystemLanguage.Arabic:
                case SystemLanguage.Basque:
                case SystemLanguage.Belarusian:
                case SystemLanguage.Bulgarian:
                case SystemLanguage.Catalan:
                case SystemLanguage.Chinese:
                case SystemLanguage.Czech:
                case SystemLanguage.Danish:
                case SystemLanguage.Estonian:
                case SystemLanguage.Faroese:
                case SystemLanguage.Finnish:
                case SystemLanguage.German:
                case SystemLanguage.Greek:
                case SystemLanguage.Hebrew:
                case SystemLanguage.Icelandic:
                case SystemLanguage.Latvian:
                case SystemLanguage.Lithuanian:
                case SystemLanguage.Norwegian:
                case SystemLanguage.Polish:
                case SystemLanguage.Romanian:
                case SystemLanguage.SerboCroatian:
                case SystemLanguage.Slovak:
                case SystemLanguage.Slovenian:
                case SystemLanguage.Swedish:
                case SystemLanguage.Thai:
                case SystemLanguage.Turkish:
                case SystemLanguage.Ukrainian:
                case SystemLanguage.Vietnamese:
                case SystemLanguage.Unknown:
                case SystemLanguage.Hungarian:
                case SystemLanguage.English: { _IsLanguage = (int)LANGUAGE.ENG; } break;

                case SystemLanguage.Dutch: { _IsLanguage = (int)LANGUAGE.GMH; } break;
                case SystemLanguage.French: { _IsLanguage = (int)LANGUAGE.FRM; } break;
                case SystemLanguage.Indonesian: { _IsLanguage = (int)LANGUAGE.IND; } break;
                case SystemLanguage.Italian: { _IsLanguage = (int)LANGUAGE.ITA; } break;
                case SystemLanguage.Japanese: { _IsLanguage = (int)LANGUAGE.JPN; } break;
                case SystemLanguage.Korean: { _IsLanguage = (int)LANGUAGE.KOR; } break;
                case SystemLanguage.Portuguese: { _IsLanguage = (int)LANGUAGE.POR; } break;
                case SystemLanguage.Russian: { _IsLanguage = (int)LANGUAGE.RUS; } break;
                case SystemLanguage.Spanish: { _IsLanguage = (int)LANGUAGE.SPA; } break;
                case SystemLanguage.ChineseSimplified: { _IsLanguage = (int)LANGUAGE.CHI; } break;
                case SystemLanguage.ChineseTraditional: { _IsLanguage = (int)LANGUAGE.ZHO; } break;
            }

            SaveData_TypeInt("IsLanguage", _IsLanguage);
            SaveData_TypeInt("USER_VERSION", 1);
        }
        else
        {
            isFirstLogin = false;
            SaveData_TypeInt(LoginCount, LoadData_TypeInt(LoginCount) + 1);

            _IsOnBGM = LoadData_TypeInt("IsBGM");
            _IsOnEFM = LoadData_TypeInt("IsEFM");
            _IsControlMode = LoadData_TypeInt("IsControlMode");
            _IsOnPrologue = LoadData_TypeInt("IsPrologue");
            _IsOnTutorialBasic = LoadData_TypeInt("IsOnTutorialBasic");
            _IsOnTutorialRestore = LoadData_TypeInt("IsOnTutorialRestore");
            _IsOnTutorialSkill = LoadData_TypeInt("IsOnTutorialSkill");
            _IsLanguage = LoadData_TypeInt("IsLanguage");
            _IsUserDataVersion = LoadData_TypeInt("USER_VERSION");
        }

         GameInfoManager.instance._Language = (LANGUAGE)_IsLanguage;
    }

    public bool IsFirstLogin()
    {
        return isFirstLogin;
    }

    public void SaveData_TypeInt(string keyString, int intData)
    {
        //PlayerPrefs.SetInt(keyString, intData);
        EncryptedPlayerPrefs.SetInt(keyString, intData);
    }

    public int LoadData_TypeInt(string keyString)
    {
        //return PlayerPrefs.GetInt(keyString);
        return EncryptedPlayerPrefs.GetInt(keyString);
    }

    public void SetBGM()
    {
        if (_IsOnBGM == 1) { SaveData_TypeInt("IsBGM", 2); _IsOnBGM = 2; }
        else { SaveData_TypeInt("IsBGM", 1); _IsOnBGM = 1; }
    }

    public void SetEFM()
    {
        if (_IsOnEFM == 1) { SaveData_TypeInt("IsEFM", 2); _IsOnEFM = 2; }
        else { SaveData_TypeInt("IsEFM", 1); _IsOnEFM = 1; }
    }

    public void SetPrologue(bool val)
    {
        if (val) { SaveData_TypeInt("IsPrologue", 1); IsOnPrologue = 1; }
        else { SaveData_TypeInt("IsPrologue", 2); IsOnPrologue = 2; }
    }

    public int GetBGM() { return LoadData_TypeInt("IsBGM"); }
    public int GetEFM() { return LoadData_TypeInt("IsEFM"); }

    public void SetTutorialBasic(bool val)
    {
        if (val) { SaveData_TypeInt("IsOnTutorialBasic", 1); IsOnTutorialBasic = 1; }
        else { SaveData_TypeInt("IsOnTutorialBasic", 2); IsOnTutorialBasic = 2; }
    }

    public void SetTutorialRestore(bool val)
    {
        if (val) { SaveData_TypeInt("IsOnTutorialRestore", 1); IsOnTutorialRestore = 1; }
        else { SaveData_TypeInt("IsOnTutorialRestore", 2); IsOnTutorialRestore = 2; }
    }

    public void SetTutorialSkill(bool val)
    {
        if (val) { SaveData_TypeInt("IsOnTutorialSkill", 1); IsOnTutorialSkill = 1; }
        else { SaveData_TypeInt("IsOnTutorialSkill", 2); IsOnTutorialSkill = 2; }
    }

    public void SetIsLanguage(int val)
    {
        SaveData_TypeInt("IsLanguage", val); IsLanguage = val;
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  로컬 DB

    #region 유저 데이터 DataBase

    //public Dictionary<string, float> _userData { get; private set; }

    //private const string _userDataName = "USER_DATA";
    private const string _userDataName = "USER_DATA_ENCRYPTED";
    //private const string _userDataVersion = "USER_VERSION";

    public UserInfo userData = null;

    public UserInfo GetUserData()
    {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     B       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        if (EncryptedPlayerPrefs.HasKey(_userDataName))
        {
            string temp_ = EncryptedPlayerPrefs.GetString(_userDataName);
            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%% 1     " + temp_.ToString() + "       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
            userData = (UserInfo)ConvertData.LoadData(temp_);
            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%% 2     " + userData.ToString() + "       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");

            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     C       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        }
        else
        {
            Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%     D       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
            userData = null;
        }

        //if (PlayerPrefs.HasKey(_userDataName))
        //{
        //    string temp_ = PlayerPrefs.GetString(_userDataName);
        //    userData = (UserInfo)ConvertData.LoadData(temp_);
        //}
        //else
        //    userData = null;

        return userData;
    }

    public void SetUserData()
    {
        UserDataManager.instance._UserInfo._DataVersion++;
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 5_3      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  " + UserDataManager.instance._UserInfo._IsNoADs.ToString());
        string data = ConvertData.SaveData(UserDataManager.instance._UserInfo);
        //PlayerPrefs.SetString(_userDataName, data);
        EncryptedPlayerPrefs.SetString(_userDataName, data);

        //  데이터 버전을 올려줌
    }

    public void UserDataReset()
    {
        //PlayerPrefs.DeleteKey(_userDataName);
        EncryptedPlayerPrefs.DeleteKey(_userDataName);
    }

    public void DataDeleteAll()
    {
        PlayerPrefs.DeleteAll();    //  내장 DB 초기화
        //GPGSManager.instance.DeleteGameData();     //  구글 클라우드 초기화
        //AGCManager.instance
    }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.S))
    //    {
    //        UserDataReset();

    //        //SetUserData();
    //    }

    //    if (Input.GetKeyDown(KeyCode.L))
    //    {
    //        GetUserData();
    //    }
    //}

    //public Dictionary<string, float> GetRankData()
    //{
    //    if (PlayerPrefs.HasKey(_userDataName))
    //        _userData = (Dictionary<string, float>)ConvertData.LoadData(PlayerPrefs.GetString(_userDataName));
    //    else
    //        _userData = new Dictionary<string, float>();

    //    return _userData;
    //}

    //public void AllDataReset()
    //{
    //    //Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
    //    //PlayerPrefs.DeleteKey(_rankDataName);

    //    _userData.Clear();
    //    string data = ConvertData.SaveData(_userData);
    //    PlayerPrefs.SetString(_userDataName, data);

    //    SetRankData();
    //}

    //public void SetRankData()
    //{
    //    if (null == _userData)
    //        _userData = new Dictionary<string, float>();

    //    string data = ConvertData.SaveData(_userData);
    //    PlayerPrefs.SetString(_userDataName, data);
    //}

    //public bool OverlappingCheck(string name)
    //{
    //    return _userData.Equals(name);
    //}

    //public bool OverlappingCheck(string name)
    //{
    //    return GetRankData().ContainsKey(name);
    //}

    //public void DelRankData(string key)
    //{
    //    _userData.Remove(key);
    //    string data = ConvertData.SaveData(_userData);
    //    PlayerPrefs.SetString(_userDataName, data);
    //}

    /// <summary>
    /// 랭크 점수 저장
    /// </summary>
    /// <param name="name">이름</param>
    /// <param name="score">점수</param>
    /// <returns>저장완료 true,  저장실패  false 반환</returns>
    //public bool RecordRank(string name, float score)
    //{
    //    if (_userData.ContainsKey(name))
    //    {
    //        Debug.LogError("Name already exist!! name = " + name);
    //        return false;
    //    }

    //    _userData.Add(name, score);
    //    SetRankData();
    //    Debug.LogError("Rank data save Success!! name = " + name);
    //    return true;
    //}

    //public void ResetRankData()
    //{
    //    if (PlayerPrefs.HasKey(_userDataName))
    //        PlayerPrefs.DeleteKey(_userDataName);
    //}

    #endregion

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
}

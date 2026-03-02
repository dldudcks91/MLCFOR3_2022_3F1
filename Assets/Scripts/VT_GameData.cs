using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class VT_GameData : MonoSingleton<VT_GameData>
{
    private Dictionary<string, ENUM_OPERATORS> hashOperators = new Dictionary<string, ENUM_OPERATORS>();
    private Dictionary<string, ENUM_QUERY_KEYWORDS> hashQueryKeywords = new Dictionary<string, ENUM_QUERY_KEYWORDS>();
    public Hashtable hashItemListData { get; private set; }

    public enum ENUM_OPERATORS
    {
        eEqual,
        eNotEqual,
        eLess,
        eGreater,
        eLessThan,
        eGreaterThan
    }

    public enum ENUM_QUERY_KEYWORDS
    {
        eSelect,
        eFrom,
        eWhere,
        eOrderBy,
        eLimit
    }

    protected override void Awake()
    {
        //base.Awake();

        if (hashItemListData == null)
            hashItemListData = new Hashtable();

        hashOperators.Add("=", ENUM_OPERATORS.eEqual);
        hashOperators.Add("!=", ENUM_OPERATORS.eNotEqual);
        hashOperators.Add("<", ENUM_OPERATORS.eLess);
        hashOperators.Add(">", ENUM_OPERATORS.eGreater);
        hashOperators.Add("<=", ENUM_OPERATORS.eLessThan);
        hashOperators.Add(">=", ENUM_OPERATORS.eGreaterThan);

        hashQueryKeywords.Add("select", ENUM_QUERY_KEYWORDS.eSelect);
        hashQueryKeywords.Add("from", ENUM_QUERY_KEYWORDS.eFrom);
        hashQueryKeywords.Add("where", ENUM_QUERY_KEYWORDS.eWhere);
        hashQueryKeywords.Add("orderby", ENUM_QUERY_KEYWORDS.eOrderBy);
        hashQueryKeywords.Add("limit", ENUM_QUERY_KEYWORDS.eLimit);
    }

    public void InitGD()
    {
        Read_GameData("block");
        Read_GameData("blank");
        Read_GameData("cartype");
        Read_GameData("stage");
        Read_GameData("weight");
        Read_GameData("ObjectCnt");
        Read_GameData("carpassive");
        Read_GameData("carpassiveprob");
        Read_GameData("blockgroup");
        Read_GameData("obstacle");
        Read_GameData("itemprop");
        Read_GameData("oilprop");
        Read_GameData("StageMapPos");
        Read_GameData("LoadingTip");
        Read_GameData("StartGameText");
        Read_GameData("InfiniteModeData");
        Read_GameData("MultiModeData");
        Read_GameData("SkillData");
        Read_GameData("GameText");
    }

    public void InitGamedata()
    {
        Read_GameData("character");
        Read_GameData("party");
        Read_GameData("player");
        Read_GameData("npc");
        Read_GameData("people");
        Read_GameData("stage");
        Read_GameData("promise");
        Read_GameData("system");
        Read_GameData("message");
        Read_GameData("tip");
        Read_GameData("enemy");
        Read_GameData("match");
        Read_GameData("event");
        Read_GameData("promiseitem");
        Read_GameData("helper");
        Read_GameData("quest");
        Read_GameData("daily");
        Read_GameData("famous");
        Read_GameData("anchor");
        Read_GameData("hurdle"); 
        Read_GameData("IngameTip");
        Read_GameData("mode");
        Read_GameData("skill");
        Read_GameData("resultreward");
        Read_GameData("leadpopup");
        Read_GameData("stagelevel");
        Read_GameData("stagename");
        Read_GameData("inapppackage");
    }

    void Read_GameData(string strTableName)
    {
        List<List<string>> TextAssetList = Read_TextAsset("GameDataText/" + strTableName) as List<List<string>>;
        if (TextAssetList.Count < 0)
        {
#if !IS_RELEASE
            Debug.LogError("Game Data File Read Error [ FileName :" + strTableName + " ]");
#endif
            return;
        }

        List<string> listKey = TextAssetList[0];
        List<Hashtable> listHash = new List<Hashtable>();

        bool bIndexkey = false;

        int nIndex = 0;
        try
        {
            for (int i = 1; i < TextAssetList.Count; i++)
            {
                Hashtable hsValue = new Hashtable();

                List<string> listValue = TextAssetList[i];

                if (bIndexkey == true)
                {
                    for (int iIndex = 0; iIndex < listKey.Count; iIndex++)
                        hsValue.Add(nIndex++, listValue[iIndex]);
                }
                else
                {
                    for (int iIndex = 0; iIndex < listKey.Count; iIndex++)
                    {
                        nIndex = iIndex;
                        hsValue.Add(listKey[iIndex], listValue[iIndex]);
                    }
                }

                listHash.Add(hsValue);
                listValue.Clear();
            }
        }
        catch
        {
#if !IS_RELEASE
            Debug.LogError("GameData : Argument is out of range. [ FileName :" + strTableName + " ] [ Index :" + nIndex.ToString() + " ]");
#endif
        }

        TextAssetList.Clear();

        //Debug.Log("strTableName IN = " + strTableName + "/" + listHash.Count);
        if (!hashItemListData.ContainsKey(strTableName))
            hashItemListData.Add(strTableName, listHash);
        else
        {
#if !IS_RELEASE
            Debug.LogError("error strTableName IN = " + strTableName + "/" + listHash.Count);
#endif
            hashItemListData[strTableName] = listHash;
        }
    }

    List<List<string>> Read_TextAsset(string strResName)
    {
        TextAsset txtTemp = Resources.Load(strResName, typeof(TextAsset)) as TextAsset;

        if (txtTemp == null)
        {
#if !IS_RELEASE
            Debug.LogError(" Read Text Data Error [" + strResName + "]");
#endif
        }

        string strTemp = txtTemp.ToString();
        List<List<string>> retList = new List<List<string>>();

//#if UNITY_ANDROID
//        string[] arStrIndex = strTemp.Split('\r');
//#elif UNITY_IPHONE || UNITY_IOS
//        string[] arStrIndex = strTemp.Split('\n');
//#endif
        string[] arStrIndex = strTemp.Split('\r');

        for (int i = 0; i < arStrIndex.Length; i++)
        {
            string strLine = arStrIndex[i].Replace("\n", "").Trim();

            if (string.IsNullOrEmpty(strLine))
                continue;

            string[] arStrValue = strLine.Split(',');
            if (arStrValue.Length < 1)
                continue;

            List<string> retValue = new List<string>();
            for (int j = 0; j < arStrValue.Length; j++)
            {
                string strVal = arStrValue[j].Replace("\n", "").Trim();
                strVal = strVal.Replace("@", ",");
                retValue.Add(strVal);
            }

            if (retValue.Count < 1)
                continue;
            retList.Add(retValue);
        }

        return retList;
    }

    public List<Hashtable> GetGameData(string strQury)
    {
        List<Hashtable> listReturnData = new List<Hashtable>();

        if (hashItemListData == null)
            return listReturnData;

        string[] arStrQury = strQury.Split(' ');

        string strTable = string.Empty;
        string strColum = string.Empty;
        string strWhere = string.Empty;
        string strOrder = string.Empty;
        string strLimit = string.Empty;
        bool bSelect = false;
        bool bFrom = false;
        bool bWhere = false;
        bool bOrderby = false;
        bool bLimit = false;
        for (int i = 0; i < arStrQury.Length; i++)
        {
            try
            {
                switch (hashQueryKeywords[arStrQury[i].ToLower()])
                {
                    case ENUM_QUERY_KEYWORDS.eSelect:
                        bSelect = true;
                        continue;

                    case ENUM_QUERY_KEYWORDS.eFrom:
                        bFrom = true;
                        continue;

                    case ENUM_QUERY_KEYWORDS.eWhere:
                        bWhere = true;
                        continue;

                    case ENUM_QUERY_KEYWORDS.eOrderBy:
                        bOrderby = true;
                        continue;

                    case ENUM_QUERY_KEYWORDS.eLimit:
                        bLimit = true;
                        continue;
                }
            }
            catch (Exception e)
            {
                Debug.Log("Error = " + e.Message);
            }

            if (bLimit)
            {
                strLimit = string.Format("{0}{1}", strLimit, arStrQury[i]);
            }
            else if (bOrderby)
            {
                strOrder = string.Format("{0}{1}/", strOrder, arStrQury[i]);
            }
            else if (bWhere)
            {
                strWhere = string.Format("{0}{1}/", strWhere, arStrQury[i]);
            }
            else if (bFrom)
            {
                strTable = arStrQury[i];
            }
            else if (bSelect)
            {
                strColum = string.Format("{0}{1}", strColum, arStrQury[i]);
            }
        }

        List<Hashtable> listData = hashItemListData[strTable] as List<Hashtable>;
        List<Hashtable> listResultData = new List<Hashtable>();


        // 일단 훼어절 파싱.? 
        if (string.IsNullOrEmpty(strWhere))
        {
            listResultData = listData;
        }
        else
        {
            string[] arStrWhere = strWhere.Split('/');
            for (int i = 0; i < arStrWhere.Length; i++)
                arStrWhere[i] = arStrWhere[i].Replace("'", "").Trim();

            for (int i = 1; i < arStrWhere.Length; i += 4)
            {
                if (i - 2 > 0 && arStrWhere[i - 2].Equals("AND"))
                {
                    List<Hashtable> TemplistResultData = new List<Hashtable>();

                    switch (hashOperators[arStrWhere[i]])
                    {
                        case ENUM_OPERATORS.eEqual:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (hsValue[arStrWhere[i - 1]] as string == arStrWhere[i + 1])
                                {
                                    TemplistResultData.Add(hsValue);
                                }
                            }
                            break;

                        case ENUM_OPERATORS.eNotEqual:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (hsValue[arStrWhere[i - 1]] as string != arStrWhere[i + 1])
                                    TemplistResultData.Add(hsValue);
                            }
                            break;

                        case ENUM_OPERATORS.eLess:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (float.Parse(hsValue[arStrWhere[i - 1]] as string) < float.Parse(arStrWhere[i + 1]))
                                    TemplistResultData.Add(hsValue);
                            }
                            break;

                        case ENUM_OPERATORS.eGreater:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (float.Parse(hsValue[arStrWhere[i - 1]] as string) > float.Parse(arStrWhere[i + 1]))
                                    TemplistResultData.Add(hsValue);
                            }
                            break;

                        case ENUM_OPERATORS.eLessThan:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (float.Parse(hsValue[arStrWhere[i - 1]] as string) <= float.Parse(arStrWhere[i + 1]))
                                    TemplistResultData.Add(hsValue);
                            }
                            break;

                        case ENUM_OPERATORS.eGreaterThan:
                            foreach (Hashtable hsValue in listResultData)
                            {
                                if (float.Parse(hsValue[arStrWhere[i - 1]] as string) >= float.Parse(arStrWhere[i + 1]))
                                    TemplistResultData.Add(hsValue);
                            }
                            break;

                    }
                    listResultData = TemplistResultData;
                    continue;
                }

                switch (hashOperators[arStrWhere[i]])
                {
                    case ENUM_OPERATORS.eEqual:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (hsValue[arStrWhere[i - 1]] as string == arStrWhere[i + 1])
                            {
                                listResultData.Add(hsValue);
                            }
                        }
                        break;

                    case ENUM_OPERATORS.eNotEqual:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (hsValue[arStrWhere[i - 1]] as string != arStrWhere[i + 1])
                                listResultData.Add(hsValue);
                        }
                        break;

                    case ENUM_OPERATORS.eLess:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (float.Parse(hsValue[arStrWhere[i - 1]] as string) < float.Parse(arStrWhere[i + 1]))
                                listResultData.Add(hsValue);
                        }
                        break;

                    case ENUM_OPERATORS.eGreater:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (float.Parse(hsValue[arStrWhere[i - 1]] as string) > float.Parse(arStrWhere[i + 1]))
                                listResultData.Add(hsValue);
                        }
                        break;

                    case ENUM_OPERATORS.eLessThan:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (float.Parse(hsValue[arStrWhere[i - 1]] as string) <= float.Parse(arStrWhere[i + 1]))
                                listResultData.Add(hsValue);
                        }
                        break;

                    case ENUM_OPERATORS.eGreaterThan:
                        foreach (Hashtable hsValue in listData)
                        {
                            if (float.Parse(hsValue[arStrWhere[i - 1]] as string) >= float.Parse(arStrWhere[i + 1]))
                                listResultData.Add(hsValue);
                        }
                        break;
                }
            }
        }

        if (listResultData.Count < 1)
            return listReturnData;

        if (!string.IsNullOrEmpty(strLimit))
        {
            List<Hashtable> listLimitData = new List<Hashtable>();

            string[] arStrLimit = strLimit.Split(',');

            int nMaxCount = Math.Min((int.Parse(arStrLimit[0]) + int.Parse(arStrLimit[1])), listResultData.Count);
            for (int nRemove = int.Parse(arStrLimit[0]); nRemove < nMaxCount; nRemove++)
            {
                Hashtable hsData = listResultData[nRemove];
                listLimitData.Add(hsData);
            }

            listResultData = listLimitData;
        }

        string[] arStrColum = strColum.Split(',');
        // * 일경우 처리...  // 일단은 오더 바이 같은 정렬은 패스~~~~
        if (arStrColum[0].Equals("*"))
        {
            return listResultData;
        }
        else
        {
            foreach (Hashtable hsValue in listResultData)
            {
                Hashtable hsReturnData = new Hashtable();
                foreach (string strValue in arStrColum)
                    hsReturnData.Add(strValue, hsValue[strValue] as string);
                listReturnData.Add(hsReturnData);
            }
            return listReturnData;
        }
        // 리스트일경우 처리
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

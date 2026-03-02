using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TableDataLoder : MonoSingleton<TableDataLoder>
{
    protected override void Awake()
    {
        VT_GameData.instance.InitGD();
        Debug.Log("TableDataLoader Awake()");

        //DataLoadToAll();
    }

    public void DataLoadToAll()
    {
        DataLoadToMap();
        DataLoadToBlank();
        DataLoadTocarType();
        DataLoadToStage();
        DataLoadToWight();
        //SetLevelBlock();
        DataLoadToObjectCnt();
        DataLoadToCarPassive();
        DataLoadToCarpassiveprob();
        DataLoadToblockgroup();
        DataLoadToStageMapPos();

        DataLoadToObstacle();
        DataLoadToitemprop();
        DataLoadTooilprop();

        DataLoadToLoadingTip();
        DataLoadToStartGameText();

        DataLoadToInfiniteModeData();
        DataLoadToMultiModeData();

        DataLoadToSkillData();
        DataLoadToGameText();
    }

////////////////////////////////////////////////////////////////////////////////////////////////////
//  블록 데이터 로드

public void DataLoadToMap()
    {
        List<Hashtable> BlockData = VT_GameData.instance.GetGameData(string.Format("select * from block"));
        int temp_count = BlockData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            BlockData tempBlockData = new BlockData();
            int tempindex = System.Convert.ToInt32(BlockData[i]["index"]);

            tempBlockData._index = System.Convert.ToInt32(BlockData[i]["index"]);

            tempBlockData._weightList = new List<blockweight>();
            int temp_cnt = 4;
            for (int j = 0; j < temp_cnt; j++)
            {
                blockweight blockweight = new blockweight();
                string[] stringvalue;
                string temp_name = string.Format("block{0}weight", (j + 1).ToString());
                string tempblockweight = System.Convert.ToString(BlockData[i][temp_name]);
                stringvalue = tempblockweight.Split('|');
                blockweight._blocknum = System.Convert.ToInt32(stringvalue[0]);
                blockweight._weight = System.Convert.ToInt32(stringvalue[1]);
                tempBlockData._weightList.Add(blockweight);
            }

            GameDataManager.instance._BlockData.Add(tempindex, tempBlockData);
        }

        Debug.Log("Block Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  블록 오브젝트 차량수 확률 테이블 데이터

    public void DataLoadToObjectCnt()
    {
        List<Hashtable> ObjectCntData = VT_GameData.instance.GetGameData(string.Format("select * from ObjectCnt"));
        int temp_count = ObjectCntData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            ObjectCntData tempObjectCntData = new ObjectCntData();
            int tempindex = System.Convert.ToInt32(ObjectCntData[i]["index"]);

            tempObjectCntData._index = System.Convert.ToInt32(ObjectCntData[i]["index"]);
            tempObjectCntData._name = System.Convert.ToString(ObjectCntData[i]["name"]);

            tempObjectCntData._weightList = new List<objectweight>();
            int temp_cnt = 20;
            for (int j = 0; j < temp_cnt; j++)
            {
                objectweight objectweight = new objectweight();
                string[] stringvalue;
                string temp_name = string.Format("car{0}", (j + 1).ToString());
                string tempblockweight = System.Convert.ToString(ObjectCntData[i][temp_name]);
                stringvalue = tempblockweight.Split('|');
                objectweight._objectnum = System.Convert.ToInt32(stringvalue[0]);
                objectweight._weight = System.Convert.ToInt32(stringvalue[1]);
                tempObjectCntData._weightList.Add(objectweight);
            }

            GameDataManager.instance._ObjectCntData.Add(tempindex, tempObjectCntData);
        }

        Debug.Log("Object Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Blank Data

    public void DataLoadToBlank()
    {
        List<Hashtable> BlankData = VT_GameData.instance.GetGameData(string.Format("select * from blank"));
        int temp_count = BlankData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            BlankData tempBlankData = new BlankData();
            int tempindex = System.Convert.ToInt32(BlankData[i]["index"]);

            tempBlankData._index = System.Convert.ToInt32(BlankData[i]["index"]);

            tempBlankData._probabilityList = new List<int>();

            tempBlankData._probabilityList.Add(System.Convert.ToInt32(BlankData[i]["b0"]));
            tempBlankData._probabilityList.Add(System.Convert.ToInt32(BlankData[i]["b1"]));
            tempBlankData._probabilityList.Add(System.Convert.ToInt32(BlankData[i]["b2"]));
            tempBlankData._probabilityList.Add(System.Convert.ToInt32(BlankData[i]["b3"]));
            tempBlankData._probabilityList.Add(System.Convert.ToInt32(BlankData[i]["b4"]));

            GameDataManager.instance._Blankdata.Add(tempindex, tempBlankData);
        }

        Debug.Log("Blank Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  CarType Data

    public void DataLoadTocarType()
    {
        List<Hashtable> CartypeData = VT_GameData.instance.GetGameData(string.Format("select * from cartype"));
        int temp_count = CartypeData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            CarTypeData tempcartypeData = new CarTypeData();
            int tempindex = System.Convert.ToInt32(CartypeData[i]["index"]);

            tempcartypeData._index = System.Convert.ToInt32(CartypeData[i]["index"]);
            tempcartypeData._typename = System.Convert.ToString(CartypeData[i]["name"]);

            tempcartypeData._probabilityList = new List<int>();

            tempcartypeData._probabilityList.Add(System.Convert.ToInt32(CartypeData[i]["cara"]));
            tempcartypeData._probabilityList.Add(System.Convert.ToInt32(CartypeData[i]["carb"]));
            tempcartypeData._probabilityList.Add(System.Convert.ToInt32(CartypeData[i]["carc"]));
            tempcartypeData._probabilityList.Add(System.Convert.ToInt32(CartypeData[i]["card"]));

            GameDataManager.instance._Cartypedata.Add(tempindex, tempcartypeData);
        }

        Debug.Log("CarType Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Stage Data

    public void DataLoadToStage()
    {
        List<Hashtable> StageData = VT_GameData.instance.GetGameData(string.Format("select * from stage"));
        int temp_count = StageData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            StageData tempstageData = new StageData();
            int tempindex = System.Convert.ToInt32(StageData[i]["index"]);

            tempstageData._index = System.Convert.ToInt32(StageData[i]["index"]);
            tempstageData._stagenum = System.Convert.ToInt32(StageData[i]["stagenum"]);
            tempstageData._mapindex = System.Convert.ToInt32(StageData[i]["mapindex"]);
            tempstageData._objectCntindex = System.Convert.ToInt32(StageData[i]["objectcntindex"]);
            tempstageData._cartypeindex = System.Convert.ToInt32(StageData[i]["cartypeindex"]);
            tempstageData._carpassive = System.Convert.ToInt32(StageData[i]["carpassive"]);
            tempstageData._itemprob = System.Convert.ToInt32(StageData[i]["itemprob"]);
            tempstageData._obstacleindex = System.Convert.ToInt32(StageData[i]["obstacleindex"]);

            //tempstageData._blanktypeindex = System.Convert.ToInt32(StageData[i]["blanktypeindex"]);
            tempstageData._oilprob = System.Convert.ToInt32(StageData[i]["oilprob"]);
            tempstageData._blankprob = System.Convert.ToInt32(StageData[i]["blankprob"]);

            tempstageData._oilamount = System.Convert.ToInt32(StageData[i]["oilamount"]);
            tempstageData._playtime = System.Convert.ToInt32(StageData[i]["playtime"]);
            tempstageData._goalscore = System.Convert.ToInt32(StageData[i]["goalscore"]);
            tempstageData._ambulanceprob = System.Convert.ToInt32(StageData[i]["ambulance"]);
            tempstageData._carspeed = System.Convert.ToInt32(StageData[i]["carspeed"]);
            tempstageData._stagetype = System.Convert.ToInt32(StageData[i]["stagetype"]);
            tempstageData._KeyMoney = System.Convert.ToInt32(StageData[i]["keymoney"]);

            GameDataManager.instance._Stagedata.Add(tempindex, tempstageData);
        }

        Debug.Log("Stage Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Weight Data

    public void DataLoadToWight()
    {
        List<Hashtable> WightData = VT_GameData.instance.GetGameData(string.Format("select * from weight"));
        int temp_count = WightData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            BlockProb temp_blockProb = new BlockProb();
            int tempindex = System.Convert.ToInt32(WightData[i]["index"]);

            temp_blockProb._index = System.Convert.ToInt32(WightData[i]["index"]);
            temp_blockProb._num = System.Convert.ToInt32(WightData[i]["count"]);

            temp_blockProb._weightList = new List<mapweight>();
            int temp_cnt = temp_blockProb._num;

            for (int j = 0; j < temp_cnt; j++)
            {
                mapweight mapweight = new mapweight();
                string[] stringvalue;
                string temp_name = string.Format("map{0}weight", (j + 1).ToString());
                string tempmapweight = System.Convert.ToString(WightData[i][temp_name]);
                stringvalue = tempmapweight.Split('|');
                mapweight._mapnum = System.Convert.ToInt32(stringvalue[0]);
                mapweight._weight = System.Convert.ToInt32(stringvalue[1]);
                temp_blockProb._weightList.Add(mapweight);
            }

            GameDataManager.instance._BlockProbData.Add(tempindex, temp_blockProb);
        }

        Debug.Log("Wight Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  CarPassive Data

    public void DataLoadToCarPassive()
    {
        List<Hashtable> CarPassiveData = VT_GameData.instance.GetGameData(string.Format("select * from carpassive"));
        int temp_count = CarPassiveData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            CarPassiveData tempcarpassiveData = new CarPassiveData();
            int tempindex = System.Convert.ToInt32(CarPassiveData[i]["index"]);

            tempcarpassiveData._index = System.Convert.ToInt32(CarPassiveData[i]["index"]);
            tempcarpassiveData._name = System.Convert.ToString(CarPassiveData[i]["name"]);

            tempcarpassiveData._probabilityList = new List<int>();

            tempcarpassiveData._probabilityList.Add(System.Convert.ToInt32(CarPassiveData[i]["general"]));
            tempcarpassiveData._probabilityList.Add(System.Convert.ToInt32(CarPassiveData[i]["escape"]));
            tempcarpassiveData._probabilityList.Add(System.Convert.ToInt32(CarPassiveData[i]["follow"]));
            tempcarpassiveData._probabilityList.Add(System.Convert.ToInt32(CarPassiveData[i]["random"]));

            GameDataManager.instance._CarPassivedata.Add(tempindex, tempcarpassiveData);
        }

        Debug.Log("carpassive Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  carpassiveprob Data

    public void DataLoadToCarpassiveprob()
    {
        List<Hashtable> CarpassiveprobData = VT_GameData.instance.GetGameData(string.Format("select * from carpassiveprob"));
        int temp_count = CarpassiveprobData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            CarPassiveProbData tempcarpassiveprobData = new CarPassiveProbData();
            int tempindex = System.Convert.ToInt32(CarpassiveprobData[i]["index"]);

            tempcarpassiveprobData._index = System.Convert.ToInt32(CarpassiveprobData[i]["index"]);
            tempcarpassiveprobData._name = System.Convert.ToString(CarpassiveprobData[i]["name"]);

            tempcarpassiveprobData._probabilityList = new List<int>();

            tempcarpassiveprobData._probabilityList.Add(System.Convert.ToInt32(CarpassiveprobData[i]["slow"]));
            tempcarpassiveprobData._probabilityList.Add(System.Convert.ToInt32(CarpassiveprobData[i]["explosion"]));
            tempcarpassiveprobData._probabilityList.Add(System.Convert.ToInt32(CarpassiveprobData[i]["slip"]));
            tempcarpassiveprobData._probabilityList.Add(System.Convert.ToInt32(CarpassiveprobData[i]["ads"]));

            GameDataManager.instance._CarPassiveProbdata.Add(tempindex, tempcarpassiveprobData);
        }

        Debug.Log("carpassive Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  blockgroup Data

    public void DataLoadToblockgroup()
    {
        //GameDataManager.instance._BlockGroupData
        List<Hashtable> blockgroupData = VT_GameData.instance.GetGameData(string.Format("select * from blockgroup"));
        int temp_count = blockgroupData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            int tempindex = System.Convert.ToInt32(blockgroupData[i]["index"]);
            int temp_cnt = System.Convert.ToInt32(blockgroupData[i]["count"]);

            List<int> temp_nameList = new List<int>();

            for (int j = 0; j < temp_cnt; j++)
            {
                string temp_code = string.Format("mapname{0}", j + 1);
                int temp_mapnum = System.Convert.ToInt32(blockgroupData[i][temp_code]);
                temp_nameList.Add(temp_mapnum);
            }

            GameDataManager.instance._BlockGroupData.Add(tempindex, temp_nameList);
        }

        Debug.Log("blockgroup Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Obstacle Data

    public void DataLoadToObstacle()
    {
        List<Hashtable> ObsstacleData = VT_GameData.instance.GetGameData(string.Format("select * from obstacle"));
        int temp_count = ObsstacleData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            ObstacleData tempobstacleData = new ObstacleData();
            int tempindex = System.Convert.ToInt32(ObsstacleData[i]["index"]);

            tempobstacleData._index = System.Convert.ToInt32(ObsstacleData[i]["index"]);
            tempobstacleData._num = System.Convert.ToInt32(ObsstacleData[i]["num"]);

            tempobstacleData._weightList = new List<int>();

            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["speedbump"]));
            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["oil"]));
            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["barrier"]));
            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["none"]));

            GameDataManager.instance._ObstacleData.Add(tempindex, tempobstacleData);
        }

        Debug.Log("obstacle Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  ambulance Data

    public void DataLoadToAmbulance()
    {
        List<Hashtable> ObsstacleData = VT_GameData.instance.GetGameData(string.Format("select * from obstacle"));
        int temp_count = ObsstacleData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            ObstacleData tempobstacleData = new ObstacleData();
            int tempindex = System.Convert.ToInt32(ObsstacleData[i]["index"]);

            tempobstacleData._index = System.Convert.ToInt32(ObsstacleData[i]["index"]);
            tempobstacleData._num = System.Convert.ToInt32(ObsstacleData[i]["num"]);

            tempobstacleData._weightList = new List<int>();

            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["speedbump"]));
            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["oil"]));
            tempobstacleData._weightList.Add(System.Convert.ToInt32(ObsstacleData[i]["barrier"]));

            GameDataManager.instance._ObstacleData.Add(tempindex, tempobstacleData);
        }

        Debug.Log("obstacle Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  itemprop Data

    public void DataLoadToitemprop()
    {
        List<Hashtable> ItempropData = VT_GameData.instance.GetGameData(string.Format("select * from itemprop"));
        int temp_count = ItempropData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            ItempropData tempitempropData = new ItempropData();
            int tempindex = System.Convert.ToInt32(ItempropData[i]["index"]);

            tempitempropData._index = System.Convert.ToInt32(ItempropData[i]["index"]);

            tempitempropData._weightList = new List<int>();

            tempitempropData._weightList.Add(System.Convert.ToInt32(ItempropData[i]["1item"]));
            tempitempropData._weightList.Add(System.Convert.ToInt32(ItempropData[i]["2item"]));
            tempitempropData._weightList.Add(System.Convert.ToInt32(ItempropData[i]["3item"]));
            tempitempropData._weightList.Add(System.Convert.ToInt32(ItempropData[i]["4item"]));
            tempitempropData._weightList.Add(System.Convert.ToInt32(ItempropData[i]["5item"]));

            GameDataManager.instance._ItempropData.Add(tempindex, tempitempropData);
        }

        Debug.Log("carpassive Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  StageMapPos Data

    public void DataLoadToStageMapPos()
    {
        List<Hashtable> StageMapPosData = VT_GameData.instance.GetGameData(string.Format("select * from StageMapPos"));
        int temp_count = StageMapPosData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            StageMapPosData tempitempropData = new StageMapPosData();
            int tempindex = System.Convert.ToInt32(StageMapPosData[i]["index"]);

            tempitempropData._index = System.Convert.ToInt32(StageMapPosData[i]["index"]);
            tempitempropData._progressvalue = System.Convert.ToSingle(StageMapPosData[i]["progress"]);

            GameDataManager.instance._StageMapPosData.Add(tempindex, tempitempropData);
        }

        Debug.Log("StageMapPos Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  loadingtip Data

    public void DataLoadToLoadingTip()
    {
        //List<Hashtable> LoadingTipData = VT_GameData.instance.GetGameData(string.Format("select * from LoadingTip"));
        //int temp_count = LoadingTipData.Count;

        //for (int i = 0; i < temp_count; i++)
        //{
        //    LoadingTipData tempLoadingTipData = new LoadingTipData();
        //    int tempindex = System.Convert.ToInt32(LoadingTipData[i]["index"]);

        //    tempLoadingTipData._index = System.Convert.ToInt32(LoadingTipData[i]["index"]);
        //    tempLoadingTipData._texteng = System.Convert.ToString(LoadingTipData[i]["texteng"]);
        //    tempLoadingTipData._textkor = System.Convert.ToString(LoadingTipData[i]["textkor"]);

        //    GameDataManager.instance._LoadingTipData.Add(tempindex, tempLoadingTipData);
        //}

        //Debug.Log("loadingtip Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  StartGameText Data

    public void DataLoadToStartGameText()
    {
        List<Hashtable> StartGameTextData = VT_GameData.instance.GetGameData(string.Format("select * from StartGameText"));
        int temp_count = StartGameTextData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            StartGameTextData temp_StartGameTextData = new StartGameTextData();
            int tempindex = System.Convert.ToInt32(StartGameTextData[i]["index"]);

            temp_StartGameTextData._index = System.Convert.ToInt32(StartGameTextData[i]["index"]);
            temp_StartGameTextData._texteng = System.Convert.ToString(StartGameTextData[i]["texteng"]);
            temp_StartGameTextData._textkor = System.Convert.ToString(StartGameTextData[i]["textkor"]);

            GameDataManager.instance._StartGameTextData.Add(tempindex, temp_StartGameTextData);
        }

        Debug.Log("StartGameText Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  oilprop Data

    public void DataLoadTooilprop()
    {
        List<Hashtable> OilpropData = VT_GameData.instance.GetGameData(string.Format("select * from oilprop"));
        int temp_count = OilpropData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            OilpropData tempoilpropData = new OilpropData();
            int tempindex = System.Convert.ToInt32(OilpropData[i]["index"]);

            tempoilpropData._index = System.Convert.ToInt32(OilpropData[i]["index"]);

            tempoilpropData._weightList = new List<int>();

            tempoilpropData._weightList.Add(System.Convert.ToInt32(OilpropData[i]["0item"]));
            tempoilpropData._weightList.Add(System.Convert.ToInt32(OilpropData[i]["1item"]));
            tempoilpropData._weightList.Add(System.Convert.ToInt32(OilpropData[i]["2item"]));
            tempoilpropData._weightList.Add(System.Convert.ToInt32(OilpropData[i]["3item"]));
            tempoilpropData._weightList.Add(System.Convert.ToInt32(OilpropData[i]["4item"]));

            GameDataManager.instance._OilpropData.Add(tempindex, tempoilpropData);
        }

        Debug.Log("carpassive Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  InfiniteMode Data

    public void DataLoadToInfiniteModeData()
    {
        List<Hashtable> InfiniteModeData = VT_GameData.instance.GetGameData(string.Format("select * from InfiniteModeData"));
        int temp_count = InfiniteModeData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            InfiniteModeData tempiniteModeData = new InfiniteModeData();
            int tempindex = System.Convert.ToInt32(InfiniteModeData[i]["index"]);

            tempiniteModeData._index = System.Convert.ToInt32(InfiniteModeData[i]["index"]);
            tempiniteModeData._stagenum = System.Convert.ToInt32(InfiniteModeData[i]["stage"]);

            GameDataManager.instance._InfiniteModeData.Add(tempindex, tempiniteModeData);
        }

        Debug.Log("InfiniteMode Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Skill Data

    public void DataLoadToSkillData()
    {
        List<Hashtable> InfiniteModeData = VT_GameData.instance.GetGameData(string.Format("select * from SkillData"));
        int temp_count = InfiniteModeData.Count;

        int tempindex = 0;
        int temp_Level = 0;
        float temp_Booster = 0.0f;
        float temp_Slow = 0.0f;
        float temp_Time = 0.0f;
        int temp_bumper = 0;
        int temp_lucky = 0;
        float temp_magnet = 0.0f;
        int temp_price = 0;
        int temp_ulevel = 0;

        for (int i = 0; i < temp_count; i++)
        {
            SkillData booster = new SkillData();
            SkillData Slow = new SkillData();
            SkillData Time = new SkillData();
            SkillData Bumper = new SkillData();
            SkillData Lucky = new SkillData();
            SkillData Magnet = new SkillData();
            SkillPrice Price = new SkillPrice();

            tempindex = System.Convert.ToInt32(InfiniteModeData[i]["index"]);
            temp_Level = System.Convert.ToInt32(InfiniteModeData[i]["Level"]);
            temp_Booster = System.Convert.ToSingle(InfiniteModeData[i]["booster"]);
            temp_Slow = System.Convert.ToSingle(InfiniteModeData[i]["slow"]);
            temp_Time = System.Convert.ToSingle(InfiniteModeData[i]["time"]);
            temp_bumper = System.Convert.ToInt32(InfiniteModeData[i]["bumper"]);
            temp_lucky = System.Convert.ToInt32(InfiniteModeData[i]["lucky"]);
            temp_magnet = System.Convert.ToSingle(InfiniteModeData[i]["magnet"]);
            temp_price = System.Convert.ToInt32(InfiniteModeData[i]["price"]);
            temp_ulevel = System.Convert.ToInt32(InfiniteModeData[i]["ulevel"]);

            booster._level = temp_Level;
            booster._fvalue = temp_Booster;
            booster._index = tempindex;
            booster._Ulevel = temp_ulevel;

            Slow._level = temp_Level;
            Slow._fvalue = temp_Slow;
            Slow._index = tempindex;
            Slow._Ulevel = temp_ulevel;

            Time._level = temp_Level;
            Time._fvalue = temp_Time;
            Time._index = tempindex;
            Time._Ulevel = temp_ulevel;

            Bumper._level = temp_Level;
            Bumper._ivalue = temp_bumper;
            Bumper._index = tempindex;
            Bumper._Ulevel = temp_ulevel;

            Lucky._level = temp_Level;
            Lucky._ivalue = temp_lucky;
            Lucky._index = tempindex;
            Lucky._Ulevel = temp_ulevel;

            Magnet._level = temp_Level;
            Magnet._fvalue = temp_magnet;
            Magnet._index = tempindex;
            Magnet._Ulevel = temp_ulevel;

            Price._level = temp_Level;
            Price._index = tempindex;
            Price._value = temp_price;

            GameDataManager.instance._SkillPriceData.Add(temp_Level, Price);

            GameDataManager.instance._BoosterSkillData.Add(temp_Level, booster);
            GameDataManager.instance._SlowSkillData.Add(temp_Level, Slow);
            GameDataManager.instance._TimeSkillData.Add(temp_Level, Time);
            GameDataManager.instance._BumperSkillData.Add(temp_Level, Bumper);
            GameDataManager.instance._LuckySkillData.Add(temp_Level, Lucky);
            GameDataManager.instance._MagnetSkillData.Add(temp_Level, Magnet);
        }

        Debug.Log("Skill Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  GameText Data

    public void DataLoadToGameText()
    {
        List<Hashtable> GameTextData = VT_GameData.instance.GetGameData(string.Format("select * from GameText"));
        int temp_count = GameTextData.Count;

        for (int i = 0; i < temp_count; i++)
        {
            GameTextData temp_GameTextData = new GameTextData();
            int tempindex = System.Convert.ToInt32(GameTextData[i]["index"]);
            List<string> temp_List = new List<string>();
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
            //temp_GameTextData._index = System.Convert.ToInt32(GameTextData[i]["index"]);
            temp_List.Add(System.Convert.ToString(GameTextData[i]["eng"]));     //  디폴트
            temp_List.Add(System.Convert.ToString(GameTextData[i]["kor"]));     //  한글
            temp_List.Add(System.Convert.ToString(GameTextData[i]["eng"]));     //  영어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["chi"]));     //  중국어 번체
            temp_List.Add(System.Convert.ToString(GameTextData[i]["zho"]));     //  중국어 간체
            temp_List.Add(System.Convert.ToString(GameTextData[i]["ita"]));     //  이탈리아어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["spa"]));     //  스페인어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["por"]));     //  포르투갈어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["rus"]));     //  러시아어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["ind"]));     //  인도네시아어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["jpn"]));     //  일본어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["frm"]));     //  프랑스어
            temp_List.Add(System.Convert.ToString(GameTextData[i]["gmh"]));     //  독일어

            //temp_GameTextData._textkor = System.Convert.ToString(GameTextData[i]["textkor"]);
            //temp_GameTextData._texteng = System.Convert.ToString(GameTextData[i]["texteng"]);

            temp_GameTextData._index = tempindex;
            temp_GameTextData._LTexts = temp_List;

            GameDataManager.instance._GameTextData.Add(tempindex, temp_GameTextData);
        }

        //  로딩 팁 따로 저장
        for (int i = 600; i < 630; i++)   //  스테이지 팁
        {
            GameTextData temp_GameTextData = new GameTextData();
            List<string> temp_List = new List<string>();

            int tempindex = GameDataManager.instance._GameTextData[i]._index;

            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[0]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[1]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[2]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[3]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[4]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[5]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[6]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[7]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[8]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[9]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[10]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[11]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[12]);

            temp_GameTextData._index = tempindex;
            temp_GameTextData._LTexts = temp_List;

            GameDataManager.instance._StageLoadingTipData.Add(tempindex, temp_GameTextData);
        }

        for (int i = 630; i < 660; i++)   //  무한 팁
        {
            GameTextData temp_GameTextData = new GameTextData();
            List<string> temp_List = new List<string>();

            int tempindex = GameDataManager.instance._GameTextData[i]._index;

            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[0]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[1]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[2]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[3]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[4]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[5]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[6]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[7]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[8]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[9]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[10]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[11]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[12]);

            temp_GameTextData._index = tempindex;
            temp_GameTextData._LTexts = temp_List;

            GameDataManager.instance._InfinityLoadingTipData.Add(tempindex, temp_GameTextData);
        }

        for (int i = 660; i < 700; i++)   //  대전 팁
        {
            GameTextData temp_GameTextData = new GameTextData();
            List<string> temp_List = new List<string>();

            int tempindex = GameDataManager.instance._GameTextData[i]._index;

            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[0]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[1]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[2]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[3]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[4]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[5]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[6]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[7]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[8]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[9]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[10]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[11]);
            temp_List.Add(GameDataManager.instance._GameTextData[i]._LTexts[12]);

            temp_GameTextData._index = tempindex;
            temp_GameTextData._LTexts = temp_List;

            GameDataManager.instance._VSLoadingTipData.Add(tempindex, temp_GameTextData);
        }

        Debug.Log("GameText Data Load - 100%");
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    //  MultiMode Data

    public void DataLoadToMultiModeData()
    {
        List<Hashtable> multimodedata = VT_GameData.instance.GetGameData(string.Format("select * from MultiModeData"));
        int temp_count = multimodedata.Count;

        List<int> tempmultiModeData1 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData1.Add(System.Convert.ToInt32(multimodedata[i]["block1"]));
        }
        GameDataManager.instance._MultiModeData.Add(1, tempmultiModeData1);

        List<int> tempmultiModeData2 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData2.Add(System.Convert.ToInt32(multimodedata[i]["block2"]));
        }
        GameDataManager.instance._MultiModeData.Add(2, tempmultiModeData2);

        List<int> tempmultiModeData3 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData3.Add(System.Convert.ToInt32(multimodedata[i]["block3"]));
        }
        GameDataManager.instance._MultiModeData.Add(3, tempmultiModeData3);

        List<int> tempmultiModeData4 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData4.Add(System.Convert.ToInt32(multimodedata[i]["block4"]));
        }
        GameDataManager.instance._MultiModeData.Add(4, tempmultiModeData4);

        List<int> tempmultiModeData5 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData5.Add(System.Convert.ToInt32(multimodedata[i]["block5"]));
        }
        GameDataManager.instance._MultiModeData.Add(5, tempmultiModeData5);

        List<int> tempmultiModeData6 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData6.Add(System.Convert.ToInt32(multimodedata[i]["block6"]));
        }
        GameDataManager.instance._MultiModeData.Add(6, tempmultiModeData6);

        List<int> tempmultiModeData7 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData7.Add(System.Convert.ToInt32(multimodedata[i]["block7"]));
        }
        GameDataManager.instance._MultiModeData.Add(7, tempmultiModeData7);

        List<int> tempmultiModeData8 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData8.Add(System.Convert.ToInt32(multimodedata[i]["block8"]));
        }
        GameDataManager.instance._MultiModeData.Add(8, tempmultiModeData8);

        List<int> tempmultiModeData9 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData9.Add(System.Convert.ToInt32(multimodedata[i]["block9"]));
        }
        GameDataManager.instance._MultiModeData.Add(9, tempmultiModeData9);

        List<int> tempmultiModeData10 = new List<int>();
        for (int i = 0; i < temp_count; i++)
        {
            tempmultiModeData10.Add(System.Convert.ToInt32(multimodedata[i]["block10"]));
        }

        GameDataManager.instance._MultiModeData.Add(10, tempmultiModeData10);

        Debug.Log("InfiniteMode Data Load - 100%");
    }
}

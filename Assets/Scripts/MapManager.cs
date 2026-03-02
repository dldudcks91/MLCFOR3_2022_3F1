using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MapManager : MonoSingleton<MapManager>
{
    public GameObject _Goal;        //  맵 종료 오브젝트

    public float _Depth;        //  맵의 사이 거리
    public int _Num;        //  총 맵의 갯수

    int temp_WeightTotal = 0;                   //  확률 가중치의 합
    List<int> temp_num = new List<int>();       //  맵 번호 리스트
    List<int> temp_weight = new List<int>();    //  가중치 리스트

    //  Player
    //public bool IsPlayerNextMapEnterd = true;   //  플레이어가 맵 하나를 지나쳤는가

    //  Test
    protected override void Awake()
    {
        VT_GameData.instance.InitGD();
    }

    // Use this for initialization
    void Start()
    {
        //StartCoroutine(DynamicCreateMap());
        GetMapData();
        //TestMapCreater();

        StartCoroutine(DynamicCreateBlock());
    }

    // Update is called once per frame
    //void Update ()
    //   {

    //}

    public void GetMapData()
    {
        //List<Hashtable> MapData = VT_GameData.instance.GetGameData(string.Format("select * from map"));
        //int tempcount = MapData.Count;

        //for (int i = 0; i < tempcount; i++)
        //{
        //    StageData tempstagedata = new StageData();
        //    int tempindex = System.Convert.ToInt32(MapData[i]["index"]);

        //    tempstagedata._index = System.Convert.ToInt32(MapData[i]["index"]);
        //    tempstagedata._num = System.Convert.ToInt32(MapData[i]["num"]);

        //    tempstagedata._mapweight = new List<mapweight>();
        //    int temp_cnt = tempstagedata._num;

        //    for (int j = 0; j < temp_cnt; j++)
        //    {
        //        mapweight mapweight = new mapweight();
        //        string[] stringvalue;
        //        string temp_name = string.Format("map{0}weight", (j + 1).ToString());
        //        string tempmapweight = System.Convert.ToString(MapData[i][temp_name]);
        //        stringvalue = tempmapweight.Split('|');
        //        mapweight._mapnum = System.Convert.ToInt32(stringvalue[0]);
        //        mapweight._weight = System.Convert.ToInt32(stringvalue[1]);
        //        tempstagedata._mapweight.Add(mapweight);

        //    }

        //    GameDataManager.instance._Stagedata.Add(tempindex, tempstagedata);
        //}






        //  맵 테이블 로그
        //for (int q = 0; q < tempcount; q++)
        //{
        //    Debug.Log(string.Format("index : {0}, num : {1}", GameDataManager.instance._Stagedata[q]._index.ToString(), GameDataManager.instance._Stagedata[q]._num.ToString()));

        //    for (int y = 0; y < GameDataManager.instance._Stagedata[q]._mapweight.Count; y++)
        //    {
        //        Debug.Log(string.Format("map{0}weight : {1}|{2}",
        //            y.ToString(),
        //            GameDataManager.instance._Stagedata[q]._mapweight[y]._mapnum.ToString(),
        //            GameDataManager.instance._Stagedata[q]._mapweight[y]._weight.ToString()
        //            ));
        //    }
        //}
    }

    void SetMapWeight(int[] mw, List<Hashtable> md, int i, int j)
    {
        mw = new int[2];
        string[] stringvalue;
        string temp_name = string.Format("map{0}weight", j.ToString());
        string tempmap1weight = System.Convert.ToString(md[i][temp_name]);
        for (int n = 0; n < 2; n++)
        {
            stringvalue = tempmap1weight.Split('|');
            mw[0] = System.Convert.ToInt32(stringvalue[0]);
            mw[1] = System.Convert.ToInt32(stringvalue[1]);
        }
    }

    public void TestMapCreater()
    {
        int temp_WeightTotal = 0;
        List<int> temp_num = new List<int>();
        List<int> temp_weight = new List<int>();

        //for (int i = 0; i < GameDataManager.instance._Stagedata[0]._num; i++)
        //{
        //    temp_num.Add(GameDataManager.instance._Stagedata[0]._mapweight[i]._mapnum);
        //    temp_weight.Add(GameDataManager.instance._Stagedata[0]._mapweight[i]._weight);
        //    temp_WeightTotal += GameDataManager.instance._Stagedata[0]._mapweight[i]._weight;
        //}

        for (int j = 0; j < 200; j++)
        {
            int nan = Random.Range(0, temp_WeightTotal);

            for (int i = 0; i < temp_weight.Count; i++)
            {
                nan -= temp_weight[i];

                if (nan <= 1)
                {
                    GameObject TMap = null;
                    string temp_name = string.Format("Map_{0}", temp_num[i].ToString());
                    TMap = MapPoolManager.instance.Instantiate(temp_name);
                    Vector3 temp_P = new Vector3(0.0f, 0.0f, 0.0f);
                    temp_P.z = 2400.0f * j;
                    TMap.transform.position = temp_P;
                    break;
                }
            }
        }
    }

    IEnumerator DynamicCreateBlock()
    {
        //for (int i = 0; i < GameDataManager.instance._Stagedata[0]._num; i++)
        //{
        //    temp_num.Add(GameDataManager.instance._Stagedata[0]._mapweight[i]._mapnum);
        //    temp_weight.Add(GameDataManager.instance._Stagedata[0]._mapweight[i]._weight);
        //    temp_WeightTotal += GameDataManager.instance._Stagedata[0]._mapweight[i]._weight;
        //}

        BlockCreate(0);

        for (int i = 1; i < _Num; i++)
        {
            if (i == _Num)
                break;

            BlockCreate(i);

            //while (true)
            //{
            //    yield return new WaitForSeconds(0.1f);
            //    if (!IsPlayerNextMapEnterd)
            //    {
            //        IsPlayerNextMapEnterd = true;
            //        break;
            //    }
            //}
        }

        yield return null;
    }

    void BlockCreate(int i)
    {
        int nan = Random.Range(0, temp_WeightTotal);
        for (int j = 0; j < temp_weight.Count; j++)
        {
            nan -= temp_weight[j];
            if (nan <= 1)
            {
                GameObject TMap = null;
                string temp_name = string.Format("Map_{0}", temp_num[j].ToString());
                TMap = MapPoolManager.instance.Instantiate(temp_name);
                Vector3 temp_P = new Vector3(0.0f, 0.0f, 0.0f);
                temp_P.z = 2400.0f * i;
                TMap.transform.position = temp_P;
                break;
            }
        }
    }
}

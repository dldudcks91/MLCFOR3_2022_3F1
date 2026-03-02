using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MapPoolManager : MonoSingleton<MapPoolManager>
{
    PoolBase<GameObject> _MapPool;

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  New Prefabs 리스트

    //////////////////////////////////////////////////
    //  차 리스트

    //  Ganeral
    public GameObject[] _CarGeneralList;
    public int[] _CarGaneralNum;

    //  Normal
    public GameObject[] _CarNormalList;
    public int[] _CarNormalNum;

    //  Multi
    public GameObject[] _CarMultiList;
    public int[] _CarMultiNum;

    //  Ads
    public GameObject[] _CarAdsList;
    public int[] _CarAdsNum;

    //////////////////////////////////////////////////
    //  아이템 리스트

    //  Item
    public GameObject[] _ItemList;
    public int[] _ItemNum;

    //////////////////////////////////////////////////
    //  장애물 리스트

    //  Oil, Bari
    public GameObject[] _ObstacleList;
    public int[] _ObstacleNum;

    //  Speedbumper
    public GameObject[] _ObstacleSpeedList;
    public int[] _ObstacleSpeedNum;

    //////////////////////////////////////////////////
    //  블럭 리스트

    //  1번그룹
    public GameObject[] _MapList;
    public int[] _MapNum;

    //  2번그룹
    public GameObject[] _Map2List;
    public int[] _Map2Num;

    //  3번 그룹
    public GameObject[] _Map3List;
    public int[] _Map3Num;

    //  4번 그룹
    public GameObject[] _Map4List;
    public int[] _Map4Num;

    //////////////////////////////////////////////////
    //  ObjPos 리스트

    //  ObjPos
    public GameObject[] _ObjPosList;
    public int[] _ObjPosNum;

    //////////////////////////////////////////////////
    //  Hud UI 리스트

    //  StageHud
    public GameObject[] _HudStageList;
    public int[] _HudStageNum;

    //  General
    public GameObject[] _HudGeneralList;
    public int[] _HudGeneralNum;

    //////////////////////////////////////////////////
    //  Effect 리스트

    //  StageEffect
    public GameObject[] _EffectStageList;
    public int[] _EffectStageNum;

    //  GeneralEffect
    public GameObject[] _EffectGeneralList;
    public int[] _EffectGaneralNum;

    //////////////////////////////////////////////////
    //  스페셜 차량 리스트

    //  DangerCar
    public GameObject[] _DangerCarList;
    public int[] _DangerCarNum;

    //////////////////////////////////////////////////
    //  스페셜 프랍 리스트

    //  Sign
    public GameObject[] _ProbList;
    public int[] _ProbNum;

    //  Cloud
    public GameObject[] _CloudList;
    public int[] _CloudNum;

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    ////  맵 리스트
    //public GameObject[] _RegisterMapList;
    //public int[] _RegisterMapListNum;

    ////  차량 리스트
    //public GameObject[] _RegistCarList;
    //public int[] _RegisterCarListNum;

    ////  배치 프리팹 리스트
    //public GameObject[] _RegistPrefabList;
    //public int[] _RegistPrefabListNum;

    ////  아이템 리스트
    //public GameObject[] _RegisterItemList;
    //public int[] _RegisterItemListNum;

    ////  Hud 리스트
    //public GameObject[] _RegisterHudList;
    //public int[] _RegisterHudListNum;

    ////  Effect 리스트
    //public GameObject[] _RegisterEffectList;
    //public int[] _RegisterEffectListNum;

    ////  Cloud 리스트
    //public GameObject[] _RegisterCloudList;
    //public int[] _RegisterCloudListNum;

    ////  Obstacle 리스트
    //public GameObject[] _RegisterObstacleList;
    //public int[] _RegisterObstacleListNum;

    ////  DangerCar 리스트
    //public GameObject[] _RegisterDangerCarList;
    //public int[] _RegisterDangetCarListNum;

    ////  Prob 리스트
    //public GameObject[] _RegisterProbList;
    //public int[] _RegisterProbListNum;

    List<GameObject> _Maps;
    List<GameObject> _MapRmoveList;

    protected override void Awake()
    {
        base.Awake();
        _Maps = new List<GameObject>();
        _MapRmoveList = new List<GameObject>();
        _MapPool = new PoolBase<GameObject>();

        //CreateGeneralCar();
        //CreateNormalCar();
        //CreateMultiCar();
        //CreateAdsCar();
        //CreateItem();
        //CreateObstacleOilBari();
        //CreateObstacleSpeedB();
        //CreateMap();
        //CreateObjPos();
        //CreateStageHud();
        //CreateGeneralHud();
        //CreateStageEffect();
        //CreateGeneralEffect();
        //CreateDangerCar();
        //CreateSign();
        //CreateCloud();

        switch (GameInfoManager.instance._GameMode)
        {
            case GameMode.STAGE:
                {
                    CreateGeneralCar();
                    CreateNormalCar();
                    CreateAdsCar();
                    CreateItem();
                    CreateObstacleOilBari();
                    CreateObstacleSpeedB();

                    if (GameInfoManager.instance._mCurStage > 60)
                    {
                        CreateMap();
                        CreateMap2();
                        CreateMap3();
                        CreateMap4();
                    }
                    else if (GameInfoManager.instance._mCurStage > 45)
                    {
                        CreateMap();
                        CreateMap2();
                        CreateMap3();
                    }
                    else if (GameInfoManager.instance._mCurStage > 5)
                    {
                        CreateMap();
                        CreateMap2();
                    }
                    else
                    {
                        CreateMap();
                    }

                    CreateObjPos();
                    CreateStageHud();
                    CreateGeneralHud();
                    CreateStageEffect();
                    CreateGeneralEffect();
                    CreateDangerCar();
                    CreateSign();
                    CreateCloud();
                }
                break;
            case GameMode.INFINITY:
                {
                    CreateGeneralCar();
                    CreateNormalCar();
                    CreateAdsCar();
                    CreateObstacleOilBari();
                    CreateObstacleSpeedB();
                    CreateMap();
                    CreateMap2();
                    CreateMap3();
                    CreateMap4();
                    CreateObjPos();
                    CreateGeneralHud();
                    CreateGeneralEffect();
                    CreateDangerCar();
                    CreateCloud();
                }
                break;
            case GameMode.MULTIPLAY:
                {
                    CreateGeneralCar();
                    CreateMultiCar();
                    CreateObstacleSpeedB();
                    CreateMap();
                    CreateMap2();
                    CreateMap3();
                    CreateMap4();
                    CreateObjPos();
                    CreateGeneralHud();
                    CreateGeneralEffect();
                    CreateDangerCar();
                    CreateCloud();
                }
                break;
            default:
                break;
        }
    }

    //protected override void Awake()
    //{
    //    base.Awake();
    //    _Maps = new List<GameObject>();
    //    _MapRmoveList = new List<GameObject>();
    //    _MapPool = new PoolBase<GameObject>();

    //    //  Cloud
    //    for (int i = 0; i < _RegisterCloudList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterCloudListNum[i], _RegisterCloudList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterCloudList[i].CompareTag("Cloud"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/Cloud/", _RegisterCloudList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterCloudList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  맵
    //    for (int i = 0; i < _RegisterMapList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterMapListNum[i], _RegisterMapList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterMapList[i].CompareTag("MAP"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Mapresources/Prefabs/map/", _RegisterMapList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterMapList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  차
    //    for (int i = 0; i < _RegistCarList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterCarListNum[i], _RegistCarList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegistCarList[i].CompareTag("Enemy"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/", _RegistCarList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegistCarList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  위험차
    //    for (int i = 0; i < _RegisterDangerCarList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterDangetCarListNum[i], _RegisterDangerCarList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterDangerCarList[i].CompareTag("DangerCar"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/DangerCar/", _RegisterDangerCarList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterDangerCarList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  프리팹
    //    for (int i = 0; i < _RegistPrefabList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegistPrefabListNum[i], _RegistPrefabList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegistPrefabList[i].CompareTag("ObjPrefab"))
    //            {
    //                //temp_add = string.Format("{0}{1}", "Prefabs/EnemyCreater/", _RegistPrefabList[i].name);
    //                temp_add = string.Format("{0}{1}", "Prefabs/ObjectCreater/", _RegistPrefabList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegistPrefabList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  아이템
    //    for (int i = 0; i < _RegisterItemList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterItemListNum[i], _RegisterItemList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterItemList[i].CompareTag("ITEM"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/Item/", _RegisterItemList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterItemList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  HUD
    //    for (int i = 0; i < _RegisterHudList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterHudListNum[i], _RegisterHudList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterHudList[i].CompareTag("Hud"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/UI/", _RegisterHudList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterHudList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  Effect
    //    for (int i = 0; i < _RegisterEffectList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterEffectListNum[i], _RegisterEffectList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterEffectList[i].CompareTag("Effect"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/Effect/", _RegisterEffectList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterEffectList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  Obstacle
    //    for (int i = 0; i < _RegisterObstacleList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterObstacleListNum[i], _RegisterObstacleList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterObstacleList[i].CompareTag("Obstacle"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/Obstacle/", _RegisterObstacleList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterObstacleList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }

    //    //  Prob
    //    for (int i = 0; i < _RegisterProbList.Length; i++)
    //    {
    //        this._MapPool.CreateObjectPool((short)_RegisterProbListNum[i], _RegisterProbList[i].name, () =>
    //        {
    //            string temp_add = "";
    //            if (_RegisterProbList[i].CompareTag("Prob"))
    //            {
    //                temp_add = string.Format("{0}{1}", "Prefabs/Probs/", _RegisterProbList[i].name);
    //            }

    //            GameObject temp_Map = Resources.Load(temp_add) as GameObject;
    //            GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
    //            QuestionClon.name = _RegisterProbList[i].name;
    //            QuestionClon.SetActive(false);

    //            return QuestionClon;
    //        }
    //        );
    //    }
    //}

    public GameObject Instantiate(string questionname)
    {
        GameObject obj = this._MapPool.pop(questionname);
        obj.transform.position = Vector3.zero;
        obj.SetActive(true);

        this._Maps.Add(obj);

        return obj;
    }

    public void Remove(GameObject obj, string name)
    {
        obj.transform.parent = null;
        obj.SetActive(false);
        this._MapRmoveList.Add(obj);

        //  Return to pool
        this._MapPool.push(obj, name);

        ClearRemoveList();
    }

    public void ClearRemoveList()
    {
        if (this._MapRmoveList.Count > 0)
        {
            this._MapRmoveList.ForEach(obj => this._Maps.Remove(obj));
            this._MapRmoveList.Clear();
        }
    }

    public void CreateGeneralCar()
    {
        //  Ganeral Car
        for (int i = 0; i < _CarGeneralList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_CarGaneralNum[i], _CarGeneralList[i].name, () =>
            {
                string temp_add = "";
                if (_CarGeneralList[i].CompareTag("Enemy"))
                    temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/", _CarGeneralList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                //GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), temp_Map.transform.rotation) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _CarGeneralList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateNormalCar()
    {
        //  Normal Car
        for (int i = 0; i < _CarNormalList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_CarNormalNum[i], _CarNormalList[i].name, () =>
            {
                string temp_add = "";
                if (_CarNormalList[i].CompareTag("Enemy"))
                    temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/", _CarNormalList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _CarNormalList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateMultiCar()
    {
        //  Multi Car
        for (int i = 0; i < _CarMultiList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_CarMultiNum[i], _CarMultiList[i].name, () =>
            {
                string temp_add = "";
                if (_CarMultiList[i].CompareTag("Enemy"))
                    temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/", _CarMultiList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _CarMultiList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateAdsCar()
    {
        //  Ads Car
        for (int i = 0; i < _CarAdsList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_CarAdsNum[i], _CarAdsList[i].name, () =>
            {
                string temp_add = "";
                if (_CarAdsList[i].CompareTag("Enemy"))
                    temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/", _CarAdsList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _CarAdsList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateItem()
    {      
        //  아이템
        for (int i = 0; i < _ItemList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_ItemNum[i], _ItemList[i].name, () =>
            {
                string temp_add = "";
                if (_ItemList[i].CompareTag("ITEM"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Item/", _ItemList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _ItemList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateObstacleOilBari()
    {
        //  Obstacle Oil, Bari
        for (int i = 0; i < _ObstacleList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_ObstacleNum[i], _ObstacleList[i].name, () =>
            {
                string temp_add = "";
                if (_ObstacleList[i].CompareTag("Obstacle"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Obstacle/", _ObstacleList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _ObstacleList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateObstacleSpeedB()
    {
        //  Obstacle Speedbumper
        for (int i = 0; i < _ObstacleSpeedList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_ObstacleSpeedNum[i], _ObstacleSpeedList[i].name, () =>
            {
                string temp_add = "";
                if (_ObstacleSpeedList[i].CompareTag("Obstacle"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Obstacle/", _ObstacleSpeedList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _ObstacleSpeedList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateMap()
    {
        //  Map
        for (int i = 0; i < _MapList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_MapNum[i], _MapList[i].name, () =>
            {
                string temp_add = "";
                if (_MapList[i].CompareTag("MAP"))
                    temp_add = string.Format("{0}{1}", "Mapresources/Prefabs/map/", _MapList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _MapList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateMap2()
    {
        //  Map
        for (int i = 0; i < _Map2List.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_Map2Num[i], _Map2List[i].name, () =>
            {
                string temp_add = "";
                if (_Map2List[i].CompareTag("MAP"))
                    temp_add = string.Format("{0}{1}", "Mapresources/Prefabs/map/", _Map2List[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _Map2List[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateMap3()
    {
        //  Map
        for (int i = 0; i < _Map3List.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_Map3Num[i], _Map3List[i].name, () =>
            {
                string temp_add = "";
                if (_Map3List[i].CompareTag("MAP"))
                    temp_add = string.Format("{0}{1}", "Mapresources/Prefabs/map/", _Map3List[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _Map3List[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateMap4()
    {
        //  Map
        for (int i = 0; i < _Map4List.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_Map4Num[i], _Map4List[i].name, () =>
            {
                string temp_add = "";
                if (_Map4List[i].CompareTag("MAP"))
                    temp_add = string.Format("{0}{1}", "Mapresources/Prefabs/map/", _Map4List[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _Map4List[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateObjPos()
    {
        //  프리팹
        for (int i = 0; i < _ObjPosList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_ObjPosNum[i], _ObjPosList[i].name, () =>
            {
                string temp_add = "";
                if (_ObjPosList[i].CompareTag("ObjPrefab"))
                    temp_add = string.Format("{0}{1}", "Prefabs/ObjectCreater/", _ObjPosList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _ObjPosList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateStageHud()
    {
        //  StageHud
        for (int i = 0; i < _HudStageList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_HudStageNum[i], _HudStageList[i].name, () =>
            {
                string temp_add = "";
                if (_HudStageList[i].CompareTag("Hud"))
                    temp_add = string.Format("{0}{1}", "Prefabs/UI/", _HudStageList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _HudStageList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateGeneralHud()
    {
        //  GeneralHud
        for (int i = 0; i < _HudGeneralList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_HudGeneralNum[i], _HudGeneralList[i].name, () =>
            {
                string temp_add = "";
                if (_HudGeneralList[i].CompareTag("Hud"))
                    temp_add = string.Format("{0}{1}", "Prefabs/UI/", _HudGeneralList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _HudGeneralList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateStageEffect()
    {
        //  StageEffect
        for (int i = 0; i < _EffectStageList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_EffectStageNum[i], _EffectStageList[i].name, () =>
            {
                string temp_add = "";
                if (_EffectStageList[i].CompareTag("Effect"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Effect/", _EffectStageList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), temp_Map.transform.rotation) as GameObject;
                QuestionClon.name = _EffectStageList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateGeneralEffect()
    {
        //  GeneralEffect
        for (int i = 0; i < _EffectGeneralList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_EffectGaneralNum[i], _EffectGeneralList[i].name, () =>
            {
                string temp_add = "";
                if (_EffectGeneralList[i].CompareTag("Effect"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Effect/", _EffectGeneralList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _EffectGeneralList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateDangerCar()
    {
        //  DangerCar
        for (int i = 0; i < _DangerCarList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_DangerCarNum[i], _DangerCarList[i].name, () =>
            {
                string temp_add = "";
                if (_DangerCarList[i].CompareTag("DangerCar"))
                    temp_add = string.Format("{0}{1}", "Prefabs/EnemyCharecter/DangerCar/", _DangerCarList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _DangerCarList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateSign()
    {
        //  Prob
        for (int i = 0; i < _ProbList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_ProbNum[i], _ProbList[i].name, () =>
            {
                string temp_add = "";
                if (_ProbList[i].CompareTag("Prob"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Probs/", _ProbList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _ProbList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }

    public void CreateCloud()
    {
        //  Cloud
        for (int i = 0; i < _CloudList.Length; i++)
        {
            this._MapPool.CreateObjectPool((short)_CloudNum[i], _CloudList[i].name, () =>
            {
                string temp_add = "";

                Debug.Log("CloudList count!! : " + _CloudList.Length.ToString());

                if (_CloudList[i].CompareTag("Cloud"))
                    temp_add = string.Format("{0}{1}", "Prefabs/Cloud/", _CloudList[i].name);

                GameObject temp_Map = Resources.Load(temp_add) as GameObject;
                GameObject QuestionClon = Instantiate(temp_Map, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity) as GameObject;
                QuestionClon.name = _CloudList[i].name;
                QuestionClon.SetActive(false);

                return QuestionClon;
            }
            );
        }
    }
}


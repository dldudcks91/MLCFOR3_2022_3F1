using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GBOManager : MonoBehaviour
{
    public List<GameObject> BaseObjList;

    public List<PrefabLineList> lineListMGR;
    public List<GeneralBaseObj> totalList;

    // Use this for initialization
    void Start()
    {
        AllocateObject();
    }

    void AllocateObject()
    {
        for (int i = 0; i < BaseObjList.Count; i++)
        {
            GeneralObj temp_go = BaseObjList[i].GetComponent<GeneralBaseObj>()._objectType;

            switch (temp_go)
            {
                case GeneralObj.NONE:
                    {
                    }
                    break;

                case GeneralObj.ITEM:
                    {
                        Transform temp_trans = BaseObjList[i].transform;
                        Debug.Log(string.Format("Item Find! Transform X : {0}, Y : {1}, Z : {2}", 
                            temp_trans.position.x.ToString(),
                            temp_trans.position.y.ToString(),
                            temp_trans.position.z.ToString()
                            ));
                    }
                    break;

                case GeneralObj.CAR:
                    {
                        Transform temp_trans = BaseObjList[i].transform;
                        Debug.Log(string.Format("Car Find! Transform X : {0}, Y : {1}, Z : {2}",
                            temp_trans.position.x.ToString(),
                            temp_trans.position.y.ToString(),
                            temp_trans.position.z.ToString()
                            ));
                    }
                    break;
            }
        }
    }

    //  일반맵 자동차 테이블에서 가중치 적용하여 차를 뽑음
    CarType SelectGeneralCarType()
    {
        CarType temp_Type = CarType.NONE;
        return temp_Type;
    }
}

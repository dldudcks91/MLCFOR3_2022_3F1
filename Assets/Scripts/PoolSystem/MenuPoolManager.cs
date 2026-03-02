using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuPoolManager : MonoSingleton<MenuPoolManager>
{
    PoolBase<GameObject> _MapPool;

    //  GeneralEffect
    public GameObject[] _EffectGeneralList;
    public int[] _EffectGaneralNum;

    List<GameObject> _Maps;
    List<GameObject> _MapRmoveList;

    protected override void Awake()
    {
        base.Awake();
        _Maps = new List<GameObject>();
        _MapRmoveList = new List<GameObject>();
        _MapPool = new PoolBase<GameObject>();

        CreateGeneralEffect();
    }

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
}


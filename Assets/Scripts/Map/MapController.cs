using UnityEngine;
using System.Collections;

public class MapController : MonoBehaviour
{
    protected Transform Trans;
    //float temp_deltaTime = 0;
    public GameObject _FeverPos;

    public bool _IsFever = false;
    GameManager _instance;
    FeverPos _ferverPos;
    int count;
    const string _mapName = "MAP_DEFULT";
    const string _mapName2 = "MAP_DEFULT_2";
    private bool _isFirst;
    private Vector3 _back = Vector3.back;
    // Use this for initialization
    protected GameManager _gameManagerInstance;

    void Start()
    {
        Trans = transform;
        _instance = GameManager.instance;
        if (null != _FeverPos)
            _ferverPos = _FeverPos.GetComponent<FeverPos>();
        //if(_FeverPos != null)
        //    _FeverPos.SetActive(false);
        _gameManagerInstance = GameManager.instance;
    }

    void LateUpdate()
    {
        if (!_instance._IsGamePlaying)
            return;

        Trans.Translate(_back * _instance.PlayerCurspeed * Time.deltaTime, Space.World);

        //if (Trans.position.z <= -40)
        //{
        //    if (!_isFirst && gameObject.name.ToUpper().Equals(_mapName))
        //    {
        //        _isFirst = true;
        //        Destroy(gameObject);
        //    }
        //    else
        //    {
        //        _instance._ExistentMapCnt--;

        //        //  피버모드 리셋해주고
        //        count = _ferverPos._ItemList.Count;
        //        for (int i = 0; i < count; i++)
        //            _ferverPos._ItemList[i]._IsCreate = false;

        //        MapPoolManager.instance.Remove(gameObject, gameObject.name);    //  맵풀로 돌려보냄
        //    }
        //}

        if (Trans.position.z <= _gameManagerInstance._PlayerTrans.position.z - 40.0f)
        {
            if (gameObject.name.ToUpper().Equals(_mapName2))
            {
                Destroy(gameObject);
            }
            else if (!_isFirst && gameObject.name.ToUpper().Equals(_mapName))
            {
                _isFirst = true;
                Destroy(gameObject);
            }
            else
            {
                _instance._ExistentMapCnt--;

                //  피버모드 리셋해주고
                count = _ferverPos._ItemList.Count;
                for (int i = 0; i < count; i++)
                    _ferverPos._ItemList[i]._IsCreate = false;

                MapPoolManager.instance.Remove(gameObject, gameObject.name);    //  맵풀로 돌려보냄
            }
        }
    }
}


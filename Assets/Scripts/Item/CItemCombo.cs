using UnityEngine;
using System.Collections;

public class CItemCombo : MonoBehaviour
{
    public bool _IsEnabledCombo = true;
    protected GameManager _gameManagerInstance;
    // Use this for initialization
    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    //// Update is called once per frame
    //void Update () {

    //}

    //void OnTriggerEnter(Collider col)
    //{
    //    if (col.gameObject.CompareTag("Player"))
    //    {
    //        //_ECar._IsStalker = true;
    //        _ECar._IsAvoider = true;
    //        Debug.Log(" !!!!!!!!!!!!!!!!!Slow!!!!!!!!!!!!!!!!!!!!!! " + gameObject.name.ToString());
    //    }
    //}

    void OnTriggerExit(Collider col)
    {
        if (!_IsEnabledCombo)
            return;

        if (col.gameObject.CompareTag("Player"))
        {
            //  업적 정보 갱신 (최고 콤보)
            GameInfoManager.instance.SetUserInfo(UserInfoType.MAXCOMBOCOUNT, _gameManagerInstance._ComboCnt);

            if(!_gameManagerInstance._IsFever)
                _gameManagerInstance._ComboCnt = 1;

            _gameManagerInstance.FeverCombo = 0;
            _gameManagerInstance._passitemcnt += 1;
            Debug.Log(" !!!!!!!!!!!!!!!!! Break Combo !!!!!!!!!!!!!!!!!!!!!! " + gameObject.name.ToString());
        }
    }
}

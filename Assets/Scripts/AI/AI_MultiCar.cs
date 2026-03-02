using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_MultiCar : MonoBehaviour
{
    private Vector3 _startPos;
    private Vector3 _destinationPos;
    //private Quaternion _startRot;
    //private Quaternion _destinationRot;
    private float _lastUpdateTime;
    private float _timePerUpdate = 0.33f;

    private Vector3 _lastKnownVel;
    private Transform _Trans;

    public float _LastUpdateTime { get { return _lastUpdateTime; } }
    private int _lastMessageNum;
    protected GameManager _gameManagerInstance;
    //float temp_frac = 0;

    // Use this for initialization
    void Start()
    {
        if (_Trans == null)
            _Trans = transform;

        _gameManagerInstance = GameManager.instance;
    }

    public void Init(Vector3 pos)
    {
        if(_Trans == null)
            _Trans = transform;

        _Trans.localPosition = pos;
        _startPos = pos;
        //_startRot = _Trans.rotation;
        _lastUpdateTime = Time.time;
        _lastMessageNum = 0;

        StartCoroutine(FirstDelay());
    }

    // Update is called once per frame
    void Update()
    {
        if (_gameManagerInstance._IsMultiStart)
        {
            float pctDone = (Time.time - _lastUpdateTime) / _timePerUpdate;
            if (pctDone <= 1.0)
                _Trans.position = Vector3.Lerp(_startPos, _destinationPos, pctDone);
            else
                _Trans.position = _Trans.position + (_lastKnownVel * Time.deltaTime);
        }

        //float pctDone = (Time.time - _lastUpdateTime) / _timePerUpdate;
        //temp_frac = Vector3.Distance(_startPos, _destinationPos) * 2.0f;
        //if (pctDone <= 1.0)
        //    transform.position = Vector3.Lerp(_startPos, _destinationPos, pctDone / temp_frac);
        //else
        //    transform.position = transform.position + (_lastKnownVel * Time.deltaTime);
    }

    public void SetCarInformation(float posX, float posY, float velX, float velY, float rotZ)
    {
        _Trans.position = new Vector3(posX, posY, 0);
        _Trans.rotation = Quaternion.Euler(0, 0, rotZ);
        // We're going to do nothing with velocity.... for now

        _lastKnownVel = new Vector3(velX, velY, 0);

        // 1
        _startPos = _Trans.position;
        //_startRot = _Trans.rotation;
        // 2
        _destinationPos = new Vector3(posX, posY, 0);
        //_destinationRot = Quaternion.Euler(0, 0, rotZ);
        // 3
        _lastUpdateTime = Time.time;
    }

    public void SetCarInformation(int messageNum, float posX, float posZ)
    {
        if (messageNum <= _lastMessageNum)
            return;

        _lastMessageNum = messageNum;

        if (_IsFirstMove)
        {
            //Debug.Log("First Move : " + posX.ToString() + "```````````````````````````");
            _lastKnownVel = new Vector3(posX, 0, 0);
            _startPos = _Trans.position;
            _destinationPos = new Vector3(posX, 0, 0);
            _lastUpdateTime = Time.time;
        }
        else
        {
            //Debug.Log("ssssssssssssssFirst Move : " + posX.ToString() + "```````````````````````````");
            _lastKnownVel = new Vector3(posX, 0, posZ);
            _startPos = _Trans.position;
            _destinationPos = new Vector3(posX, 0, posZ);
            _lastUpdateTime = Time.time;
        }
    }

    bool _IsFirstMove = true;

    public void OnCarDestroy()
    {
        //#if !UNITY_EDITOR && UNITY_ANDROID
        //        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BOMB);
        //#elif UNITY_EDITOR
        //        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BOMB);
        //#endif
        _gameManagerInstance.ShowDestroyPlayerEffect_Multi(_Trans, gameObject);

        gameObject.SetActive(false);
    }

    //public void OnEffectStar()
    //{

    //}

    IEnumerator FirstDelay()
    {
        yield return new WaitForSeconds(10.0f);

        _IsFirstMove = false;
    }

    //    void OnCollisionEnter(Collision col)
    //    {
    //        if (col.gameObject.CompareTag("Player"))
    //        {
    //            if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
    //            {
    //                if (_gameManagerInstance._IsInvincibility)
    //                {
    //                    //gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
    //                }
    //                else
    //                {
    //                    _gameManagerInstance.BtnReset();
    //#if !UNITY_EDITOR && UNITY_ANDROID
    //            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
    //#elif UNITY_EDITOR
    //                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
    //#endif
    //                    // Effect
    //                    _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

    //                    if (_Trans.localPosition.z < col.gameObject.transform.localPosition.z)  //  상대차가 내차 뒤에 있을때
    //                    {
    //                        if (_Trans.localPosition.x > col.gameObject.transform.localPosition.x)
    //                            col.gameObject.GetComponent<AI_Player>().IsRightAvoid = false;
    //                        else
    //                            col.gameObject.GetComponent<AI_Player>().IsRightAvoid = true;
    //                    }

    //                    col.gameObject.GetComponent<AI_Player>().ChangeState(AI_Base.AISTATE.ACCIDENT);
    //                    GameCamera.instance.HitShake();
    //                }
    //            }
    //        }
    //    }
}

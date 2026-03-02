using UnityEngine;
using System.Collections;

public class AI_Enemy : AI_Base
{
    public enum PassiveType
    {
        NONE = 0,
        AVOIDER,
        STALKER,
        PSY,
        TERMINATE,
        AMBULANCE,
    }

    public PassiveType _PType = PassiveType.NONE;

    //public bool _IsStalker = true;
    //public bool _IsAvoider = true;
    //public bool _IsStalkerRan = true;
    int _IsNan = -1;

    protected Transform _PlayerCar;
    public Transform _ObjectTrans;
    protected Renderer[] tempRenderers;

    protected CPassive _passive;
    public bool _IsForeSighting = false;

    WaitForSeconds _wait_005 = new WaitForSeconds(0.05f);
    WaitForSeconds _wait_010 = new WaitForSeconds(0.1f);
    WaitForSeconds _wait_100 = new WaitForSeconds(1.0f);

    Quaternion _oriquater;

    public EnemyStateType _Enemystatetype = EnemyStateType.NONE;
    protected bool _IsWatched = false;  //  광고 포함 모든 차량 엑티브 활동 체크 사항

    public AudioSource _AC;
    public Rigidbody _Rigidbody;

    public bool _IsBigEnemy = false;

    protected AI_Enemy _Ai_Enemy;
    protected AI_Player _Ai_Player;

    void OnEnable()
    {
        //float temp_mspeed = Random.Range(1.5f, 4.0f);

        //currentSpeed = 0.1f; //  초기 속도
        //acceleration = 0.1f;  //  가속도
        //maxspeeed = temp_mspeed;    //  최고 속도
        //friction = 0.3f;   //  감속도

        _IsWatched = false;

        Reset();
        StartCoroutineCustom();

        if(_oriquater != null)
            Trans.rotation = _oriquater;

        if (_AC != null)
        {
            if (LocalDatabase.instance._IsOnEFM == 1) _AC.Play();
            else _AC.Stop();
        }
    }

    protected override void stateGlobal()
    {
        base.stateGlobal();

        //if(_gameManagerInstance._IsFever)
        //{
        //    if(gameObject.name != "DestroyCar_Off5")
        //        ChangeState(AISTATE.DESTORY);
        //}
    }

    public override void Awake()
    {
        base.Awake();

        GameObject temp_obj = GameObject.FindWithTag("Player");

        if (temp_obj != null)
            _PlayerCar = GameObject.FindWithTag("Player").transform;

        tempRenderers = gameObject.GetComponentsInChildren<Renderer>(true);

        _Ai_Enemy = gameObject.GetComponent<AI_Enemy>();
        _Ai_Player = _PlayerCar.root.GetComponent<AI_Player>();

        Transform temp_trans = Trans.Find("Passive");

        if (temp_trans != null)
        {
            _passive = Trans.Find("Passive").gameObject.GetComponent<CPassive>();
            //SetPassive(PassiveType.PSY);
        }

        _oriquater = Trans.rotation;
    }

    protected override void StartState(AISTATE state)
    {
        //if ((state < 0) || ((int)state >= (int)AISTATE.NUM))
        //    return;

        //_isDrive = false;
        //switch (state)
        //{
        //    case AISTATE.READY:
        //        _coroutine = stateReady();
        //        break;
        //    case AISTATE.DRIVING:
        //        _isDrive = true;
        //        break;
        //}

        //if(null != _coroutine)
        //    StartCoroutine(_coroutine);

        if ((state < 0) || ((int)state >= (int)AISTATE.NUM))
            return;

        _isDrive = false;
        switch (state)
        {
            case AISTATE.READY:
                _coroutine = stateReady();
                break;
            case AISTATE.DRIVING:
                _isDrive = true;
                break;
            case AISTATE.SLIP:
                _coroutine = stateSlip();
                break;
            case AISTATE.ACCIDENT:
                _coroutine = stateAccident();
                break;
            case AISTATE.DESTORY:
                _coroutine = stateDestroy();
                break;
            default:
                break;
        }

        if (null != _coroutine)
            StartCoroutine(_coroutine);
    }

    protected float temp_deltaTime = 0;
    public Vector3 temp_direction;
    public float temp_offset = 0.15f;

    public override void LateUpdate()
    {
        base.LateUpdate();
        if (!_gameManagerInstance._IsGamePlaying) return;
        if (!_isDrive) return;

        Trans.rotation = preRotation;

        //if (_gameManagerInstance.IsPlayerDie)
        //{
        //    currentSpeed = 2.0f;
        //    maxspeeed = 8.0f;
        //    //maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;
        //    temp_direction = _VForward;
        //}
        //else
        //{
        //    //currentSpeed = 12.0f;
        //    //currentSpeed = _gameManagerInstance.PlayerCurspeed * 0.8f;
        //    currentSpeed = _gameManagerInstance.PlayerCurspeed - 2;
        //    maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;
        //    temp_direction = _VBack;
        //}

        //  공식
        currentSpeed = (-(_gameManagerInstance.PlayerCurspeed - 2)) + ((_gameManagerInstance._PlayerAI.maxspeeed - _gameManagerInstance.PlayerCurspeed) * 0.6f);

        if (_gameManagerInstance.PlayerCurspeed <= 5.0f)
            temp_direction = _VForward; 
        else
            temp_direction = _VBack;

        temp_deltaTime = Time.deltaTime;

        //if (Trans.position.z <= -10)
        //    MapPoolManager.instance.Remove(gameObject, gameObject.name);

        if (Trans.position.z <= _gameManagerInstance._PlayerTrans.position.z - 5.0f)
            MapPoolManager.instance.Remove(gameObject, gameObject.name);

        Trans.Translate(temp_direction * Mathf.Abs(currentSpeed) * temp_deltaTime, Space.World);

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //  CarState

        switch (_Enemystatetype)
        {
            case EnemyStateType.NONE:
            case EnemyStateType.PASSIVE:
                {
                    switch (_PType)
                    {
                        case PassiveType.NONE:
                            {
                                //  ...
                            }
                            break;

                        case PassiveType.AVOIDER:
                            {
                                if (Trans.position.x > _PlayerCar.position.x)
                                    Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                                else
                                    Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                            }
                            break;

                        case PassiveType.STALKER:
                            {
                                if (Trans.position.x > _PlayerCar.position.x)
                                    Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                                else
                                    Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                            }
                            break;

                        case PassiveType.PSY:
                            {
                                if (_IsNan == 1)
                                    Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                                else if (_IsNan == 2)
                                    Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                            }
                            break;
                    }
                }
                break;

            case EnemyStateType.EMERGENCY_AVOID:
            case EnemyStateType.EMERGENCY_RETURN:
                {
                    if (_ObjectTrans != null)
                    {
                        if (_Enemystatetype == EnemyStateType.EMERGENCY_AVOID)
                        {
                            if (Trans.position.x > _ObjectTrans.position.x)
                                Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                            else
                                Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                        }
                        else if(_Enemystatetype == EnemyStateType.EMERGENCY_RETURN)
                        {
                            if (Trans.position.x > _ObjectTrans.position.x)
                                Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                            else
                                Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                        }
                    }
                }
                break;

            case EnemyStateType.ITEM:
            case EnemyStateType.OBSTACLE:
                {
                    if (Trans.position.x > _ObjectTrans.position.x)
                        Trans.Translate(_VRight * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                    else
                        Trans.Translate(_VLeft * currentSpeed * temp_offset * temp_deltaTime, Space.World);
                }
                break;
        }
    }

    protected override void StartCoroutineCustom()
    {
        if(null != _returnObjProc)
        {
            StopCoroutine(_returnObjProc);
        }

        //_returnObjProc = ReturnObject();
        //StartCoroutine(_returnObjProc);

        //if (null != _checkRenderProc)
        //    StopCoroutine(_checkRenderProc);

        //_checkRenderProc = CheckRender();
        //StartCoroutine(_checkRenderProc);
    }

    IEnumerator stateReady()
    {
        while (true)
        {
            yield return _wait_010;

            if (!_gameManagerInstance._IsGameStop && _gameManagerInstance._IsGamePlaying)
            {
                ChangeState(AISTATE.DRIVING);
                yield break;
            }
        }
    }

    IEnumerator stateDriving()
    {
        while (true)
        {
            temp_deltaTime = Time.deltaTime;
            currentSpeed += acceleration;
            currentSpeed = Mathf.Min(currentSpeed, maxspeeed);
            Trans.Translate(_VForward * currentSpeed * temp_deltaTime, Space.World);

            switch (_PType)
            {
                case PassiveType.NONE: { } break;
                case PassiveType.AVOIDER:
                    {
                        if (Trans.position.x > _PlayerCar.position.x)
                            Trans.Translate(_VRight * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                        else
                            Trans.Translate(_VLeft * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                    }
                    break;

                case PassiveType.STALKER:
                    {
                        if (Trans.position.x > _PlayerCar.position.x)
                            Trans.Translate(_VLeft * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                        else
                            Trans.Translate(_VRight * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                    }
                    break;

                case PassiveType.PSY:
                    {
                        if (_IsNan == 1)
                            Trans.Translate(_VLeft * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                        else if (_IsNan == 2)
                            Trans.Translate(_VRight * currentSpeed * 0.65f * temp_deltaTime, Space.World);
                    }
                    break;
            }

            yield return null;
        }
    }

    protected IEnumerator stateSlip()
    {
        escapeLeft = 0;
        escapeRight = 0;
        ResetClickToRecovery = 0.0f;

        while (true)
        {
            temp_deltaTime = Time.deltaTime;
            currentSpeed = maxspeeed * 0.8f;
            ResetClickToRecovery += temp_deltaTime;

            Trans.Translate(_VForward * currentSpeed * temp_deltaTime, Space.World);

            if (!IsRightSlip)
            {
                _mtr.from = _VZero;
                _mtr.to = new Vector3(0, -40, 0);
                _mtr.enabled = true;

                Trans.Translate(_VLeft * currentSpeed * 0.3f * temp_deltaTime, Space.World);
            }
            else if (IsRightSlip)
            {
                _mtr.from = _VZero;
                _mtr.to = new Vector3(0, 40, 0);
                _mtr.enabled = true;

                Trans.Translate(_VRight * currentSpeed * 0.3f * temp_deltaTime, Space.World);
            }

            if (ResetClickToRecovery >= 1.0f)
            {
                escapeLeft = 0;
                escapeRight = 0;
                ResetClickToRecovery = 0.0f;
            }

            if (escapeLeft >= CntToRecovery && escapeRight >= CntToRecovery)
            {
                escapeLeft = 0;
                escapeRight = 0;

                _mtr.enabled = false;
                _mtr.ResetToBeginning();

                ChangeState(AISTATE.DRIVING);
                break;
            }

            yield return null;
        }

        yield return null;
    }
    //Vector3 temp_direction;
    protected IEnumerator stateAccident()
    {
        ResetAvoidToRecovery = 0.0f;

        while (true)
        {
            temp_deltaTime = Time.deltaTime;
            ResetAvoidToRecovery += temp_deltaTime;

            currentSpeed = _gameManagerInstance.PlayerCurspeed - 2;
            maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;

            if (!IsRightAvoid)
            {
                Trans.rotation = Quaternion.Euler(0, -30, 0);
                Trans.Translate(_VLeft * currentSpeed * 0.35f * temp_deltaTime, Space.World);
            }
            else if (IsRightAvoid)
            {
                Trans.rotation = Quaternion.Euler(0, 30, 0);
                Trans.Translate(_VRight * currentSpeed * 0.35f * temp_deltaTime, Space.World);
            }
            
            if (_gameManagerInstance.IsPlayerDie)
                temp_direction = _VForward;
            else
                temp_direction = _VBack;

            Trans.Translate(temp_direction * currentSpeed * temp_deltaTime, Space.World);

            if (ResetAvoidToRecovery >= 0.2f)
            {
                ResetAvoidToRecovery = 0.0f;

                _mtr.enabled = false;
                _mtr.ResetToBeginning();

                ChangeState(AISTATE.DRIVING);
                break;
            }

            yield return null;
        }

        yield return null;
    }

    protected override IEnumerator stateDestroy()
    {
        if (Trans.position.z < 18.0f)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_ENEMY_EXPLO);
#elif UNITY_EDITOR || UNITY_IOS
            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_ENEMY_EXPLO);
#endif
        }

        if(_IsBigEnemy)
            _gameManagerInstance.ShowDestroyEnemyEffect(Trans, gameObject, 1.5f);
        else
            _gameManagerInstance.ShowDestroyEnemyEffect(Trans, gameObject, 1.0f);

        yield return null;
    }

    public void SetPassiveType(PassiveType type)
    {
        if (type == PassiveType.PSY)
        {
            _IsNan = Random.Range(1, 3);
            _PType = type;
        }
        else
        {
            _IsNan = -1;
            _PType = type;
        }
    }

    //IEnumerator ReturnObject()
    //{
    //    while (true)
    //    {
    //        yield return _wait_100;

    //        Vector3 view = Camera.main.WorldToScreenPoint(Trans.root.position);//월드 좌표를 스크린 좌표로 변형한다.
    //        if (view.y < -3000)
    //            break;
    //    }

    //    ReturnToPool();
    //    _returnObjProc = null;
    //}

    
    protected virtual IEnumerator CheckRender()
    {
        while (true)
        {
            Vector3 viewPos = _gameManagerInstance._MainCamera.WorldToViewportPoint(Trans.position);

            if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
            {
                for (int i = 0; i < tempRenderers.Length; i++)
                {
                    tempRenderers[i].enabled = true;
                }
            }
            else
            {
                for (int i = 0; i < tempRenderers.Length; i++)
                {
                    tempRenderers[i].enabled = false;
                }
            }

            yield return _wait_005;
        }
    }

    public void ReturnToPool()
    {
        if (null != _returnObjProc)
            StopCoroutine(_returnObjProc);
        if (null != _checkRenderProc)
            StopCoroutine(_checkRenderProc);

        if (_mtr != null)
        {
            _mtr.enabled = false;
            _mtr.ResetToBeginning();
        }

        _returnObjProc = null;
        _checkRenderProc = null;

        if(_passive != null)
        {
            _passive.StopCoroutine("ResetPosition");
            _passive.ResetAmbulance();
        }
        
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    public void SetPassive(PassiveType type)
    {
        _passive._passivetype = type;
    }

    //void OnCollisionEnter(Collision col)
    //{
    //    if (col.gameObject.CompareTag("Wall"))
    //    {
    //        Debug.Log("kwang!!!!!!!!");
    //        IsFriction = true;

    //        if (state == AISTATE.SLIP)
    //            ChangeState(AISTATE.DESTORY);
    //    }
    //}

    //void OnCollisionStay(Collision col)
    //{
    //    if (col.gameObject.CompareTag("Wall"))
    //    {
    //        IsFriction = true;

    //        if (state == AISTATE.SLIP)
    //            ChangeState(AISTATE.DESTORY);
    //    }

    //    //if (col.gameObject.CompareTag("EnemyCar"))
    //    //{
    //    //    ChangeState(AISTATE.DESTORY);
    //    //}
    //}

    //void OnCollisionExit(Collision col)
    //{
    //    if (IsFriction)
    //        IsFriction = false;
    //}

    //protected IEnumerator OnFlyingObstacle()
    //{
    //    _isDrive = false;

    //    _Rigidbody.constraints = RigidbodyConstraints.None;

    //    float x = Random.Range(-80, 80);
    //    float y = Random.Range(20, 40);
    //    float z = Random.Range(20, 20);

    //    //float x = Random.Range(-80, 80);
    //    //float y = Random.Range(220, 240);
    //    //float z = Random.Range(0, 1);

    //    float r = Random.Range(30, 60);

    //    _Rigidbody.AddForce(x, y, z, ForceMode.Impulse);

    //    float temp_time = 0.0f;

    //    while (true)
    //    {
    //        temp_time += Time.smoothDeltaTime;
    //        if (temp_time >= 1.5f)
    //            break;

    //        Trans.Rotate(new Vector3(r, r, r) * Time.smoothDeltaTime * 5.0f, Space.Self);

    //        yield return null;
    //    }

    //    _Rigidbody.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
    //    _Rigidbody.constraints = RigidbodyConstraints.FreezeRotation;

    //    MapPoolManager.instance.Remove(gameObject, gameObject.name);
    //}
}

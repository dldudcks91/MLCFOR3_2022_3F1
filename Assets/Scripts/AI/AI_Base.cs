using UnityEngine;
using System.Collections;

public class AI_Base : MonoBehaviour
{
    ////////////////////////////////////////////////////////////////////////////////////////////////////

    public enum AISTATE
    {
        NONE = 0,
        READY = 1,
        DRIVING = 2,
        SLIP = 3,
        ACCIDENT = 4,
        OUTOFSIGHT = 5,
        DESTORY = 6,
        DEAD = 7,
        LEFTMOVE = 8,
        RIGHTMOVE = 9,

        NUM,
    }

    protected readonly string[] nameFunction =
    {
        "",
        "stateReady",
        "stateDriving",
        "stateSlip",
        "stateAccident",
        "stateOutofsight",
        "stateDestroy",
        "stateDead",
        "stateleftmove",
        "staterightmove",
    };

    ////////////////////////////////////////////////////////////////////////////////////////////////////

    protected IEnumerator _coroutine;
    private AISTATE _state;
    public AISTATE state { get { return _state; } }

    private AISTATE _state_next;

    public bool _IsEnemy = false;

    //  Car Option
    public float currentSpeed = 0.0f; //  초기 속도
    public float acceleration = 0.1f;  //  가속도
    //public float MultiAccel = 0.0075f;
    public float MultiAccel = 1.0f;
    public float maxspeeed = 10.0f;    //  최고 속도
    protected float friction = 0.3f;   //  감속도

    public Transform Trans;
    protected Quaternion preRotation = new Quaternion();


    //  슬립 모드
    protected float ResetClickToRecovery = 0.0f;
    public bool IsRightSlip = false;
    public int escapeLeft = 0;
    public int escapeRight = 0;
    protected int CntToRecovery = 2;  //  슬립 탈출 클릭 횟수 좌우 각각

    public TweenRotation _mtr;

    //  Controller
    public bool IsLeft = false;
    public bool preLeft = false;
    public bool IsRight = false;
    public bool preRight = false;
    public bool IsClick = false;

    //  충돌 및 회피 모드
    //public bool IsAvoid = false;
    public bool IsRightAvoid = false;
    protected float ResetAvoidToRecovery = 0.0f;

    //  마찰 모드
    public bool IsFriction = false;

    public bool _isDrive;
    public bool _IsDie = false;

    public BumpType _bumptype = BumpType.NONE;
    public OilType _oiltype = OilType.NONE;
    public BarrierType _barriertype = BarrierType.NONE;

    protected Vector3 _VZero = Vector3.zero;
    protected Vector3 _VForward = Vector3.forward;
    protected Vector3 _VBack = Vector3.back;
    protected Vector3 _VOne = Vector3.one;
    protected Vector3 _VLeft = Vector3.left;
    protected Vector3 _VRight = Vector3.right;
    protected Quaternion _QIdentity = Quaternion.identity;

    protected GameManager _gameManagerInstance;

    public virtual void Awake()
    {
        Reset();
        Trans = GetComponent<Transform>();
        preRotation = Trans.rotation;

        _gameManagerInstance = GameManager.instance;

        if (_IsEnemy)
        {
            currentSpeed = 0.1f; //  초기 속도
            acceleration = 0.1f;  //  가속도
            maxspeeed = 8.0f;    //  최고 속도
            friction = 0.3f;   //  감속도
        }
        else
        {
            currentSpeed = 0.1f; //  초기 속도
            acceleration = 0.1f;  //  가속도
            maxspeeed = 10.0f;    //  최고 속도
            friction = 0.3f;   //  감속도
        }
    }

    public virtual void Start()
    {

    }

    // Update is called once per frame
    public virtual void Update()
    {
        //stateGlobal();

        if ((_state_next != AISTATE.NONE) && (_state != _state_next))
        {
            AISTATE next = _state_next;
            _state_next = AISTATE.NONE;

            _ChangeState(next);
        }
    }

    public virtual void LateUpdate()
    {
        if (!_gameManagerInstance._IsGamePlaying)
            return;
    }

    protected IEnumerator _returnObjProc;
    protected IEnumerator _checkRenderProc;

    protected virtual void StartCoroutineCustom()
    {

    }

    public void Reset()
    {
        _state = AISTATE.NONE;
        _state_next = AISTATE.READY;
    }

    public bool isDead()
    {
        if ((_state == AI_Base.AISTATE.DEAD) || (_state_next == AI_Base.AISTATE.DEAD))
            return true;

        return false;
    }
    
    //  State
    public AISTATE GetCurState()
    {
        return _state;
    }

    public void ChangeState(AISTATE newState)
    {
        //Debug.Log("---------  Change State : " + newState.ToString());
        _state_next = newState;
    }

    public void ChangeStateImmediate(AISTATE newState)
    {
        //Debug.Log("---------  ChangeImmediate State : " + newState.ToString());
        _ChangeState(newState);
    }

    void _ChangeState(AISTATE newState)
    {
        if (null != _coroutine)
            StopCoroutine(_coroutine);

        //StopAllCoroutines();

        // Next State
        _state = newState;
        _state_next = AISTATE.NONE;
        StartState(newState);
    }

    protected virtual void StartState(AISTATE state)
    {
        if (((int)state < 0) || ((int)state >= (int)AISTATE.NUM))
            return;

        if (nameFunction[(int)state].Length > 0)
        {
            StartCoroutine(nameFunction[(int)state]);
        }
    }

    protected virtual void stateGlobal()
    {

    }

    //protected virtual IEnumerator stateDead()
    //{
    //    yield return null;

    //    //_untouchCurTime = 0.0f;

    //    //if (!_controller)
    //    //    yield break;

    //    //yield return StartCoroutine(_controller.Dead()); ;
    //}

    //protected virtual IEnumerator stateReady()
    //{
    //    yield return null;
    //}

    //protected virtual IEnumerator stateDriving()
    //{
    //    yield return null;
    //}

    //protected virtual IEnumerator stateSlip()
    //{
    //    yield return null;
    //}

    //protected virtual IEnumerator stateAccident()
    //{
    //    yield return null;
    //}

    //protected virtual IEnumerator stateOutofsight()
    //{
    //    yield return null;
    //}

    protected virtual IEnumerator stateDestroy()
    {
        if (_IsEnemy)
        {
            _gameManagerInstance.ShowDestroyEnemyEffect(Trans, gameObject, 1.5f);
        }
        else
        {
            _IsDie = true;
            _isDrive = false;
            currentSpeed = 0;
            _gameManagerInstance.ShowDestroyPlayerEffect(Trans, gameObject);
        }

        yield return null;
    }

    //protected virtual IEnumerator statePause()
    //{
    //    //      Debug.Log(gameObject.ToString() + " - Pause "+ _pauseTime.ToString() );

    //    //if (_pauseTime >= 0.0f)
    //    //{

    //    //    if (_controller)
    //    //    {
    //    //        _controller.SetAniFlag(CharController.ANIFLAG.ATTACK, false);
    //    //        _controller.navMesh.enabled = true;
    //    //        _controller.navMesh.Stop();
    //    //    }
    //    //    yield return new WaitForSeconds(_pauseTime);
    //    //}

    //    //ChangeState(AISTATE.READY);

    //    yield return null;
    //}
}

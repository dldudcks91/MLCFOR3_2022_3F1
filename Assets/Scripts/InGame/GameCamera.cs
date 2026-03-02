using UnityEngine;
using System.Collections;

public class GameCamera : MonoSingleton<GameCamera>
{
    private Transform _target = null;
    private Vector3 _targetOri = new Vector3();
    public Transform _transform;
    float _fDist = 15.0f;
    float _feverDist = 12.0f;
    float _CurDist = 15.0f;

    float _ZDist = 4.0f;
    float _FeverZDist = 2.0f;
    float _CurZDist = 4.0f;

    Vector3 _shakePosition;
    Quaternion _shakeRotation;
    public float _shake_decay = 0.002f;
    public float _shake_intansity = 0.0f;
    public float _shake_maxintansity = 0.12f;

    public Camera _mainCamera { get; private set; }
    public Transform _Listener;

    float _SmoothDTime = 0;
    protected GameManager _gameManagerInstance;
    protected override void Awake()
    {
        base.Awake();
        _mainCamera = _transform.GetComponent<Camera>();
        _gameManagerInstance = GameManager.instance;
    }
    // Use this for initialization
    void Start ()
    {
        ResetTarget();

        //  하이라이팅 설정
        //SetPresetSettings(3, 2, 0.54f, 0.81f, 0.437f);
        //SetPresetSettings(1, 2, 1, 0, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (_shake_intansity > 0)
        {
            _shakePosition = Random.insideUnitSphere * _shake_intansity;
            _shakeRotation.x = Random.Range(-_shake_intansity, _shake_intansity) * 0.001f;
            _shakeRotation.y = Random.Range(-_shake_intansity, _shake_intansity) * 0.001f;
            _shakeRotation.z = Random.Range(-_shake_intansity, _shake_intansity) * 0.001f;
            _shakeRotation.w = Random.Range(-_shake_intansity, _shake_intansity) * 0.001f;

            _shake_intansity -= Time.smoothDeltaTime;
        }
        else
        {
            _shakePosition = Vector3.zero;
            _shakeRotation.x = 0.0f;
            _shakeRotation.y = 0.0f;
            _shakeRotation.z = 0.0f;
            _shakeRotation.w = 0.0f;
        }
    }

    void LateUpdate()
    {
        if (_gameManagerInstance._IsClearDirection)
            return;

        if (_gameManagerInstance._IsGameOver)
            return;

        if (_target == null)
        {
            GameObject kPlayer = GameObject.FindGameObjectWithTag("Player");
            if (kPlayer)
            {
                _target = kPlayer.transform;
                _targetOri = _target.position;
            }
        }

        if (_target != null)
        {
            _SmoothDTime = Time.smoothDeltaTime * 4.0f;

            //if (_gameManagerInstance._IsFever)
            if(GameInfoManager.instance._IsNoOilFray)
            {
                if (_CurDist != _feverDist)
                {
                    _CurDist -= _SmoothDTime;

                    if (_CurDist <= _feverDist)
                        _CurDist = _feverDist;
                }

                if (_CurZDist != _FeverZDist)
                {
                    _CurZDist -= _SmoothDTime;

                    if (_CurZDist <= _FeverZDist)
                        _CurZDist = _FeverZDist;
                }
            }
            else
            {
                if (_CurDist != _fDist)
                {
                    _CurDist += _SmoothDTime;

                    if (_CurDist >= _fDist)
                        _CurDist = _fDist;
                }

                if (_CurZDist != _ZDist)
                {
                    _CurZDist += _SmoothDTime;

                    if (_CurZDist >= _ZDist)
                        _CurZDist = _ZDist;
                }
            }

            Vector3 temp_pos = _target.transform.position - _targetOri;
            Vector3 temp_target = _target.position;
            _Listener.position = temp_target;
            temp_target.x = temp_pos.x * 0.5f;
            temp_target.z = temp_pos.z + _CurZDist;

            _transform.position = temp_target - (_transform.forward * _CurDist) + _shakePosition;
            _transform.rotation = new Quaternion(
                _transform.rotation.x + _shakeRotation.x,
                _transform.rotation.y + _shakeRotation.y,
                _transform.rotation.z + _shakeRotation.z,
                _transform.rotation.w + _shakeRotation.w);
        }
    }

    public void ResetTarget()
    {
        GameObject kPlayer = GameObject.FindGameObjectWithTag("Player");
        if (kPlayer)
        {
            _target = kPlayer.transform;
        }
    }

    //void OnBecameVisible()
    //{
    //    int i = 0;
    //}

    //void OnBecameInvisible()
    //{
    //    int i = 0;
    //}

    public void HitShake()
    {
        if (_shake_intansity > _shake_maxintansity)
            return;
        else
            _shake_intansity = _shake_maxintansity;
    }
}

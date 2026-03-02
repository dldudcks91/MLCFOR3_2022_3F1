using UnityEngine;
using System.Collections;

public class HudObject : MonoBehaviour
{
    public TweenAlpha _ta;
    public TweenPosition _tp;
    public TweenScale _ts;

    public Transform _target;
    private Transform _transform;
    private Camera _mainCamera;
    private Camera _uiCamera;

    public UILabel _label;
    public UILabel _slabel;
    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3();

    public GameObject _NonSkill;
    public GameObject _Skill;

    void Awake()
    {
        _transform = transform;
        _mainCamera = GameManager.instance._MainCamera;
        _uiCamera = GameManager.instance._UiCamera;
    }

    void OnEnable()
    {
        //_transform = transform;
        //_mainCamera = GameManager.instance._MainCamera;
        //_uiCamera = GameManager.instance._UiCamera;

        Init();
    }

    //   // Use this for initialization
    //   void Start()
    //   {

    //   }

    //// Update is called once per frame
    //void Update () {

    //}

    //void LateUpdate()
    //{
    //    if (_uiCamera == null)
    //    {
    //        _uiCamera = GameManager.instance._UiCamera;
    //    }

    //    if (_target != null && _uiCamera && _mainCamera)
    //    {
    //        //_NewPos = _mainCamera.WorldToViewportPoint(_target.position);
    //        ////_NewPos.x = _NewPos.x * 360.0f;
    //        ////_NewPos.y = _NewPos.y * 360.0f;
    //        //_NewPos.z = 0.0f;
    //        //_transform.localPosition = _NewPos;


    //        _NewPos = _mainCamera.WorldToViewportPoint(_target.position);

    //        //if (_NewPos.x < -0.1f || _NewPos.x > 1.1f || _NewPos.y < -0.1f || _NewPos.y > 1.1f)
    //        //{
    //        //    if (_panel.enabled)
    //        //        _panel.enabled = false;
    //        //}
    //        //else
    //        //{
    //        //    if (!_panel.enabled)
    //        //        _panel.enabled = true;
    //        //}

    //        _NewPos.z = 0f;
    //        _NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
    //        _transform.position = _NewPos;
    //    }
    //}

    void LateUpdate()
    {
        _transform.Translate(Vector3.up * Time.deltaTime * 0.25f, Space.World);
    }

    public void StaticHudUI()
    {

        if (_uiCamera == null)
        {
            _uiCamera = GameManager.instance._UiCamera;
        }

        if (_target != null && _uiCamera && _mainCamera)
        {
            _NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            _NewPos.z = 0f;
            _NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            _transform.position = _NewPos;
        }
    }

    public void Ddestory()
    {
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    void Init()
    {
        _transform.parent = null;
        _transform.position = Vector3.zero;
        _transform.localPosition = Vector3.zero;
        _transform.localScale = Vector3.one;
        _target = null;

        _ta.ResetToBeginning();
        _tp.ResetToBeginning();
        _ts.ResetToBeginning();

        _ta.enabled = true;
        //_tp.enabled = true;
        _ts.enabled = true;
    }
}

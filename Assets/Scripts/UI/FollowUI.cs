using UnityEngine;
using System.Collections;

public class FollowUI : MonoBehaviour
{
    public Transform _target;   //  백판
    private Transform _transform;
    public Camera _mainCamera;
    public Camera _uiCamera;

    //public UILabel _label;
    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3(0, -439.0685f, 0);
    //private Vector3 _offset = new Vector3();

    void Awake()
    {
        _transform = transform;
        //_mainCamera = GameManager.instance._MainCamera;
        //_uiCamera = GameManager.instance._UiCamera;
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

    void LateUpdate()
    {
        if (_uiCamera == null)
        {
            _uiCamera = GameManager.instance._UiCamera;
        }

        if (_target != null && _uiCamera && _mainCamera)
        {
            //_NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            ////_NewPos.x = _NewPos.x * 360.0f;
            ////_NewPos.y = _NewPos.y * 360.0f;
            ////_NewPos.z = 0.0f;

            //_NewPos.x = _NewPos.x * 360.0f;
            //_NewPos.y = _NewPos.y * 360.0f;
            //_NewPos.z = 0.0f;

            //_NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);

            //_transform.localPosition = _NewPos;

            //_NewPos = _target.position;
            //_NewPos.x = -_NewPos.x * 120.0f;
            //_NewPos.y = -_NewPos.z * 120.0f;
            //_NewPos.z = 0.0f;

            //_transform.localPosition = _NewPos;

            //_NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            //_NewPos.x = _NewPos.x * 360.0f;
            //_NewPos.y = _NewPos.y * 360.0f;
            //_NewPos.z = 0.0f;
            //_transform.localPosition = _NewPos;


            ////_NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            //_NewPos = _mainCamera.WorldToViewportPoint(_target.localPosition);
            ////_NewPos.z = 135.6863f;
            //_NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            //temp_.x = _NewPos.x;
            //temp_.y = _NewPos.z;
            //temp_.z = _NewPos.y;

            //_transform.localPosition = temp_;
        }
    }

    //Vector3 temp_ = new Vector3();
    //void LateUpdate()
    //{
    //    _transform.Translate(Vector3.up * Time.deltaTime * 0.25f, Space.World);
    //}

    public void StaticHudUI()
    {

        if (_uiCamera == null)
        {
            _uiCamera = GameManager.instance._UiCamera;
        }

        if (_target != null && _uiCamera && _mainCamera)
        {
            _NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            _NewPos.z = -90.0f;
            _NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            _transform.position = _NewPos;

            //_NewPos = _mainCamera.WorldToViewportPoint(_target.localPosition);
            //_NewPos.z = -90.0f;
            //_NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            //_transform.localPosition = _NewPos;
        }
    }

    public void Ddestory()
    {
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    void Init()
    {
        //_transform.parent = null;
        _transform.position = Vector3.zero;
        _transform.localPosition = Vector3.zero;
        _transform.localScale = new Vector3(1.05f, 1.15f, 1.05f);
        //_target = null;

        //  
        //GameObject HudObj = MapPoolManager.instance.Instantiate("OilHudUI");
        //Transform temp_Trans = HudObj.transform;
        //HudObject temp_hudobject = HudObj.GetComponent<HudObject>();
        //temp_Trans.parent = _HudPanel.transform;
        //temp_Trans.localScale = Vector3.one;
        //temp_Trans.localRotation = Quaternion.identity;
        //temp_hudobject._label.text = _text;
        //temp_hudobject._target = trans;
        //HudObj.SetActive(true);
        //temp_hudobject.StaticHudUI();
    }
}

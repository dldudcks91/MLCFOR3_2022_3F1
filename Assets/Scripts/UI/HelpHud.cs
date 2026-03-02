using UnityEngine;
using System.Collections;

public class HelpHud : MonoBehaviour
{
    public TweenAlpha _ta;
    public TweenScale _ts;

    public Transform _target;
    private Transform _transform;
    private Camera _mainCamera;
    private Camera _uiCamera;

    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3();

    public GameObject _LeftObj;
    public GameObject _RightObj;

    void Awake()
    {
        _transform = transform;
        _mainCamera = GameManager.instance._MainCamera;
        _uiCamera = GameManager.instance._UiCamera;
    }

    void OnEnable()
    {
        Init();
    }

    Vector3 temp_v = new Vector3();
    public void StaticHudUI()
    {
        if (_uiCamera == null)
            _uiCamera = GameManager.instance._UiCamera;

        if (_target != null && _uiCamera && _mainCamera)
        {
            temp_v = _target.position;
            temp_v.z += 0.5f;
            _NewPos = _mainCamera.WorldToViewportPoint(temp_v);
            _NewPos.z = 0f;
            _NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            _transform.position = _NewPos;
        }
    }

    public void Ddestory()
    {
        _LeftObj.SetActive(true);
        _RightObj.SetActive(true);
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    void Init()
    {
        _transform.parent = null;
        _transform.position = Vector3.zero;
        _transform.localPosition = Vector3.zero;
        _transform.localScale = Vector3.one;
        _target = null;

        //_ta.ResetToBeginning();
        _ts.ResetToBeginning();

        //_ta.enabled = true;
        _ts.enabled = true;
    }
}

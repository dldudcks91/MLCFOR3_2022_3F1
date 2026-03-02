using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OilLackHudObject : MonoBehaviour
{
    public Transform _target;
    private Transform _transform;
    private Camera _mainCamera;
    private Camera _uiCamera;

    public Animator _Animator;

    public UILabel _label;
    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3();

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

    void LateUpdate()
    {
        _label.alpha -= Time.deltaTime * 2.0f;

        if (_label.alpha <= 0.0f)
        {
            _label.alpha = 0.0f;
            Ddestory();
        }

        //_transform.Translate(Vector3.up * Time.deltaTime * 0.25f, Space.World);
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
        _Animator.Rebind();

        _transform.parent = null;
        _transform.position = Vector3.zero;
        _transform.localPosition = Vector3.zero;
        _transform.localScale = Vector3.one;
        _target = null;

        _label.alpha = 1.0f;
    }
}


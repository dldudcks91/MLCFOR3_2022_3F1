using UnityEngine;
using System.Collections;
using System.Text;

public class PlayerSkillUI : MonoBehaviour
{
    public AI_Player _player;
    public Transform _target;

    public UISprite _InvincibilityGaugeUI;
    public UILabel _InvincibilityLabelUI;

    public UISprite _SlowGaugeUI;
    public UILabel _SlowLabelUI;

    ////////////////////////////////////////////////////////////////////////////////////////////////////

    private Transform _transform;
    private Camera _mainCamera;
    private Camera _uiCamera;

    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3(0.12f, 0.5f, 0);

    StringBuilder sb = new StringBuilder();

    public GameObject _OriOil;
    public GameObject _BlkOil;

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

    // Use this for initialization
    void Start()
    {
        GameObject temp_obj = GameObject.Find("PlayerCar");
        if (temp_obj != null)
        {
            _player = temp_obj.GetComponent<AI_Player>();
            _target = temp_obj.transform;
        }
    }

    float _amout;
    public void SetInvincibilityUI(float curInvincibility, float maxInvincibility)
    {
        _amout = curInvincibility / maxInvincibility;
        if (_InvincibilityGaugeUI.fillAmount == _amout)
            return;
        sb.Length = 0;
        _InvincibilityLabelUI.text = sb.AppendFormat("{0}", (int)curInvincibility).ToString();
        _InvincibilityGaugeUI.fillAmount = _amout;

        if (_amout < 0.3f)
            _InvincibilityGaugeUI.alpha = 0.5f;
        else
            _InvincibilityGaugeUI.alpha = 1.0f;
    }

    public void SetSlowUI(float curslow, float maxslow)
    {
        _amout = curslow / maxslow;
        if (_SlowGaugeUI.fillAmount == _amout)
            return;

        sb.Length = 0;
        _SlowLabelUI.text = sb.AppendFormat("{0}", (int)curslow).ToString();
        _SlowGaugeUI.fillAmount = _amout;

        if (_amout < 0.3f)
            _SlowGaugeUI.alpha = 0.5f;
        else
            _SlowGaugeUI.alpha = 1.0f;
    }

    void LateUpdate()
    {
        //_transform.Translate(Vector3.up * Time.deltaTime * 0.25f, Space.World);
        StaticHudUI();
    }

    public void StaticHudUI()
    {
        if (_uiCamera == null)
            _uiCamera = GameManager.instance._UiCamera;

        if (_target != null && _uiCamera && _mainCamera)
        {
            _NewPos = _mainCamera.WorldToViewportPoint(_target.position);
            _NewPos.z = 0f;
            _NewPos = _uiCamera.ViewportToWorldPoint(_NewPos) + (_offset);
            _NewPos.x *= 0.5f;
            _NewPos.y *= 0.5f;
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
    }

    public void SetUI(StageType type)
    {
        switch (type)
        {
            case StageType.NONE: { _OriOil.SetActive(false); _BlkOil.SetActive(false); } break;
            case StageType.S_: { _OriOil.SetActive(false); _BlkOil.SetActive(true); } break;
            case StageType.S_O: { _OriOil.SetActive(true); _BlkOil.SetActive(false); } break;
            case StageType.S_O_T: { _OriOil.SetActive(true); _BlkOil.SetActive(false); } break;
            case StageType.S_T: { _OriOil.SetActive(false); _BlkOil.SetActive(true); } break;
        }
    }
}

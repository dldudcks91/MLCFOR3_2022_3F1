using UnityEngine;
using System.Collections;
using System.Text;

public class PlayerInfoUI : MonoBehaviour
{
    public AI_Player _player;
    public Transform _target;

    public UISprite _FuelGaugeUI;
    public UILabel _FuelLabelUI;
    
    public UISprite _SpeedGaugeUI;
    public UILabel _SpeedLabelUI;

    ////////////////////////////////////////////////////////////////////////////////////////////////////
    
    private Transform _transform;
    private Camera _mainCamera;
    private Camera _uiCamera;

    private Vector3 _NewPos;
    private Vector3 _offset = new Vector3(0.12f, 0.5f, 0);

    StringBuilder sb = new StringBuilder();

    //float temp_playercurspeed = 0.0f;
    //float temp_playermaxspeed = 0.0f;

    //float temp_precspeed = 0.0f;
    //float temp_premspeed = 0.0f;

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
    void Start ()
    {
        GameObject temp_obj = GameObject.Find("PlayerCar");
        if(temp_obj != null)
        {
            _player = temp_obj.GetComponent<AI_Player>();
            _target = temp_obj.transform;
        }
    }

    float _amout;
    public void SetfuelUI(float curfuel, float maxfuel)
    {
        _amout = curfuel / maxfuel;
        if (_FuelGaugeUI.fillAmount == _amout)
            return;
        sb.Length = 0;
        _FuelLabelUI.text = sb.AppendFormat("{0}", curfuel).ToString();
        _FuelGaugeUI.fillAmount = curfuel / maxfuel;


    }

    public void SetSpeedUI(float playercurspeed, float playermaxspeed)
    {
        _amout = playercurspeed / playermaxspeed;
        if (_SpeedGaugeUI.fillAmount == _amout)
            return;

        sb.Length = 0;
        _SpeedLabelUI.text = sb.AppendFormat("{0}", (int)(playercurspeed * 10)).ToString();
        _SpeedGaugeUI.fillAmount = playercurspeed / playermaxspeed;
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

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class UIButtonClick : MonoBehaviour
{
    public bool _isMute = false;
    public bool _isScaleAni = true;
    public bool _isInverter = true;
    public bool _isDelay = false;
    public bool _isUpAndDown = false;
    public bool _ChangeBSTS = false; //  _ChangeBigScaleToSmall
    private bool _isPress = false;
    private bool _IsMyBtnPress = false;
    private bool _isActive = true;

    private Transform _transform;

    private static Vector3 _upScale = new Vector3(1f, 1f, 1f);
    private static Vector3 _downScale = new Vector3(.8f, .8f, 1f);
    private static Vector3 _bigScale = new Vector3(1.2f, 1.2f, 1.2f);
    private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    private float _speed = 7f;

    private Vector3 _originalScale;
    private Vector3 _startScale;

    private IEnumerator _scaleAni;

    public GameObject _UpAndDownObj;

    public enum CLICK_KIND
    {
        CLICK,
        REALSE,
        PRESS,
    }

    //public AUDIOCLIP _clip = AUDIOCLIP.CLICK;

    public GameObject _target;
    public string _functionName;
    public GameObject _GameObjectArg;
    public string _targetName;
    public string _param;

    public UISprite _ButtonTex;
    private int _PreDepth = 0;
    public int _ClickDepth = 0;

    public CLICK_KIND _kind;

    void Awake()
    {
        if (_ButtonTex != null)
        {
            _PreDepth = _ButtonTex.depth;
        }

        gameObject.GetComponent<BoxCollider>().isTrigger = true;
        _transform = transform;
        _originalScale = _transform.localScale;
    }

    void Start()
    {
        if (_target == null)
            _target = GameObject.Find(_targetName);
    }

    void OnEnable()
    {
        _transform.localScale = _originalScale;
    }

    IEnumerator AniDown()
    {
        if (_ButtonTex != null)
            _ButtonTex.depth = _ClickDepth;

        float fs = 0f;
        _startScale = _transform.localScale;
        bool isPress = _isPress;

        if (_isUpAndDown)
            DownAnimation();

        while (fs < 1f || isPress)
        {
            fs += Time.unscaledDeltaTime * _speed;
            if(_ChangeBSTS)
                _transform.localScale = NGUIMath.SpringLerp(_startScale, _isInverter ? _smallScale : _downScale, 8f, fs);
            else
                _transform.localScale = NGUIMath.SpringLerp(_startScale, _isInverter ? _bigScale : _downScale, 8f, fs);

            switch (_kind)
            {
                case CLICK_KIND.PRESS:
                    isPress = false;
                    break;
                case CLICK_KIND.REALSE:
                case CLICK_KIND.CLICK:
                    isPress = _isPress;
                    break;
            }
            yield return null;
        }

        _scaleAni = AniUp();
        StartCoroutine(_scaleAni);
    }

    public void DownAnimation()
    {
        _UpAndDownObj.GetComponent<CheckAnimation>().SetActiveTrue();
    }

    public void Upanimation()
    {
        _UpAndDownObj.GetComponent<CheckAnimation>().SetActiveFalse();
    }

    IEnumerator AniUp()
    {
        if (_ButtonTex != null)
            _ButtonTex.depth = _PreDepth;

        float fs = 0f;
        _startScale = _transform.localScale;

        if (_isUpAndDown)
            Upanimation();

        while (fs < 1f)
        {
            fs += Time.unscaledDeltaTime * _speed;
            _transform.localScale = NGUIMath.SpringLerp(_startScale, _upScale, 8f, fs);
            yield return null;
        }

        _transform.localScale = _upScale;
        _scaleAni = null;

        if (_isDelay)
        {
            switch (_kind)
            {
                case CLICK_KIND.REALSE:
                case CLICK_KIND.PRESS:
                    {
                        if (_target == null)
                            _target = GameObject.Find(_targetName);

                        if (null != _target)
                        {
                            //if (!_isMute)
                            //    SoundManager.Instance.PlayOneShotDefaultSource(AUDIOMIXERGROUP.EFFECT_MASTER, _clip);
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BUTTON);
#elif UNITY_EDITOR || UNITY_IOS
                            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BUTTON);
#endif


                            if (_GameObjectArg)
                                _target.SendMessage(_functionName, _GameObjectArg, SendMessageOptions.DontRequireReceiver);
                            else
                                _target.SendMessage(_functionName, _param, SendMessageOptions.DontRequireReceiver);
                        }
                        else
                        {
#if !IS_RELEASE
                            Debug.LogError("Target Object is null");
#endif
                        }
                    }
                    break;
            }
        }
    }

    void OnApplicationFocus(bool value)
    {
        if (value)
        {
            if (_transform.localScale != _upScale)
                _transform.localScale = _upScale;
        }
    }

    public void SetActive(bool value)
    {
        _isActive = value;
    }

    void OnClick()
    {
        if (!_isActive)
        {
#if !IS_RELEASE
            Debug.LogError("_isActive = " + _isActive);
#endif
            return;
        }

        if (!_IsMyBtnPress)
            return;
        else
        {
            _IsMyBtnPress = false;
            GameInfoManager.instance._IsBtnClick = false;
        }

        switch (_kind)
        {
            case CLICK_KIND.CLICK:
                {
                    Debug.Log("CLICK!!!!");

                    if (_target == null)
                        _target = GameObject.Find(_targetName);

                    if (_target != null)
                    {
                        //if (!_isMute)
                        //    SoundManager.Instance.PlayOneShotDefaultSource(AUDIOMIXERGROUP.EFFECT_MASTER, _clip);

#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BUTTON);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BUTTON);
#endif

                        if (_GameObjectArg)
                            _target.SendMessage(_functionName, _GameObjectArg, SendMessageOptions.DontRequireReceiver);
                        else
                            _target.SendMessage(_functionName, _param, SendMessageOptions.DontRequireReceiver);
                    }
                    else
                    {
#if !IS_RELEASE
                        Debug.LogError("Target Object is null");
#endif
                    }
                }
                break;
        }
    }

    bool _IsDraging = false;

    void OnDrag(Vector2 delta)
    {
        _IsDraging = true;
    }

    void OnPress(bool value)
    {
        _isPress = value;

        //if (VT_GameManager.Instance._isFade)
        //    return;

        //if (!GameManager.Instance.CAN_CLICK)
        //    return;

        if (!_isActive)
        {
#if !IS_RELEASE
            Debug.LogError("_isActive = " + _isActive);
#endif
            return;
        }

        if (_isPress && _isScaleAni)
        {
            if (!GameInfoManager.instance._IsBtnClick)
            {
                if (null != _scaleAni)
                    StopCoroutine(_scaleAni);

                //if (_isUpAndDown)
                //    DownAnimation();
                _scaleAni = AniDown();
                StartCoroutine(_scaleAni);

                GameInfoManager.instance._IsBtnClick = true;
                _IsMyBtnPress = true;
            }
        }
        else
        {
            if (_IsDraging)
            {
                GameInfoManager.instance._IsBtnClick = false;
                _IsMyBtnPress = false;
                _IsDraging = false;
            }
            else
            {
                if (!GameInfoManager.instance._IsBtnClick)
                    GameInfoManager.instance._IsBtnClick = false;
            }



            //if (_isUpAndDown)
            //    Upanimation();
        }

        if (!_isScaleAni || !_isDelay)
        {
            switch (_kind)
            {
                case CLICK_KIND.REALSE:
                    {
                        Debug.Log("REALSE!!!!");

                        if (!_isPress)
                        {
                            if (_target == null)
                                _target = GameObject.Find(_targetName);

                            if (null != _target)
                            {


                                //if (!_isMute)
                                //    SoundManager.Instance.PlayOneShotDefaultSource(AUDIOMIXERGROUP.EFFECT_MASTER, _clip);

#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BUTTON);
#elif UNITY_EDITOR || UNITY_IOS
                                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BUTTON);
#endif

                                if (_GameObjectArg)
                                    _target.SendMessage(_functionName, _GameObjectArg, SendMessageOptions.DontRequireReceiver);
                                else
                                    _target.SendMessage(_functionName, _param, SendMessageOptions.DontRequireReceiver);
                            }
                            else
                            {
#if !IS_RELEASE
                                Debug.LogError("Target Object is null");
#endif
                            }
                        }
                    }
                    break;
                case CLICK_KIND.PRESS:
                    {
                        if (_isPress)
                        {
                            if (_target == null)
                                _target = GameObject.Find(_targetName);

                            if (null != _target)
                            {
                                //if (!_isMute)
                                //    SoundManager.Instance.PlayOneShotDefaultSource(AUDIOMIXERGROUP.EFFECT_MASTER, _clip);

#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BUTTON);
#elif UNITY_EDITOR || UNITY_IOS
                                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BUTTON);
#endif

                                if (_GameObjectArg)
                                    _target.SendMessage(_functionName, _GameObjectArg, SendMessageOptions.DontRequireReceiver);
                                else
                                    _target.SendMessage(_functionName, _param, SendMessageOptions.DontRequireReceiver);
                            }
                            else
                            {
#if !IS_RELEASE
                                Debug.LogError("Target Object is null");
#endif
                            }
                        }
                    }
                    break;
            }
        }
    }

}

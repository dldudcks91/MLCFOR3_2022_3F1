using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Testrotation : MonoBehaviour
{
    Transform _Trans;
    GameObject _MainTex;

    public float temp_offset = 0.5f;
    bool _IsTouch = false;

    public GameObject _LeftHeadLight;
    public GameObject _RightHeadLight;

    Transform _LHLTrans;
    Transform _RHLTrans;

    LensFlare _LHLFlare;
    LensFlare _RHLFlare;

    public List<GameObject> _ListAntenna;
    public List<GameObject> _ListBrake;
    public List<GameObject> _ListBumper;
    public List<GameObject> _ListGauge;
    public List<GameObject> _ListMuffler;
    public List<GameObject> _ListSpoiler;

    public GameObject _EffAntena;
    public GameObject _EffBreakL;
    public GameObject _EffBreakR;
    public GameObject _EffBumper;
    public GameObject _EffGauge;
    public GameObject _EffMuffler;
    public GameObject _EffSpolier;

    public GameObject _GaugeObj;

    private static float _OriginAngle = -145.0f;

    private static float _BoosterAngle = -30.0f;
    private static float _WheelAngle = -90.0f;
    private static float _BumperAngle = -160.0f;
    private static float _AntenaAngle = -120.0f;
    private static float _SpoilerAngle = -100.0f;
    private static float _MagnetAngle = 90.0f;
    List<GameObject> temp_Lists = null;    //  부위별 리스트 가져오기

    public Transform _TwistEff;


    //public bool _IsLightOn = false;
    // Use this for initialization

    private void OnEnable()
    {
        if (_Trans != null)
        {
            Vector3 temp_rotation = new Vector3();
            temp_rotation.y = _OriginAngle;
            _Trans.localEulerAngles = temp_rotation;
        }
    }

    void Start ()
    {
        _Trans = gameObject.transform;

        _MainTex = GameObject.Find("GCarMainTex");
        if (_MainTex != null)
        {
            _MainTex.GetComponent<GCarController>().i = 2;
            _MainTex.GetComponent<GCarController>()._TestRotation = this;
        }

        _LHLTrans = _LeftHeadLight.transform;
        _RHLTrans = _RightHeadLight.transform;
        _LHLFlare = _LeftHeadLight.GetComponent<LensFlare>();
        _RHLFlare = _RightHeadLight.GetComponent<LensFlare>();

        SetCostomParts();
    }

    public void SetCostomParts(SKILLTYPE type, int level)
    {
        MainMenu.instance.UIPages[4].GetComponent<GaragePage>().SetBtnColliderActive(false);

        //float StartY = _Trans.localEulerAngles.y;  //  시작 방향
        float DestY = 0.0f; //  목적 방향

        switch (type)
        {
            case SKILLTYPE.BOOSTER: { temp_Lists = _ListMuffler; DestY = _BoosterAngle;  } break;
            case SKILLTYPE.SLOW: { temp_Lists = _ListBrake; DestY = _WheelAngle;  } break;
            case SKILLTYPE.TIME: { temp_Lists = _ListSpoiler; DestY = _SpoilerAngle;  } break;
            case SKILLTYPE.BUMPER: { temp_Lists = _ListBumper; DestY = _BumperAngle;  } break;
            case SKILLTYPE.LUCKY: { temp_Lists = _ListAntenna; DestY = _AntenaAngle;  } break;
            case SKILLTYPE.MAGNET: { temp_Lists = _ListGauge; DestY = _MagnetAngle; } break;
        }

        if(type == SKILLTYPE.MAGNET)
            StartCoroutine(RotateAngleForMagnet(DestY, level - 1, level, type));
        else
            StartCoroutine(RotateAngle(DestY, level - 1, level, type));
    }

    public void SetCostomParts()
    {
        //  
        for (int i = 0; i < _ListAntenna.Count; i++)
            _ListAntenna[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._LuckyLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._LuckyLevel >= 10) _ListAntenna[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 8) _ListAntenna[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 6) _ListAntenna[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 4) _ListAntenna[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 1) _ListAntenna[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBrake.Count; i++)
            _ListBrake[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._SlowLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._SlowLevel >= 10) _ListBrake[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 8) _ListBrake[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 6) _ListBrake[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 4) _ListBrake[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 1) _ListBrake[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBumper.Count; i++)
            _ListBumper[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._BumperLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._BumperLevel >= 10) _ListBumper[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 8) _ListBumper[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 6) _ListBumper[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 4) _ListBumper[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 1) _ListBumper[0].SetActive(true);
        }

        //  
        if (!UserDataManager.instance._UserInfo._IsMagnet)
        {
            _GaugeObj.SetActive(true);

            for (int i = 0; i < _ListGauge.Count; i++)
                _ListGauge[i].SetActive(false);

            if (UserDataManager.instance._UserInfo._MagnetLevel != 0)
            {
                if (UserDataManager.instance._UserInfo._MagnetLevel >= 10)
                {
                    for (int i = 0; i < _ListGauge.Count; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 8)
                {
                    for (int i = 0; i < _ListGauge.Count - 1; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 6)
                {
                    for (int i = 0; i < _ListGauge.Count - 2; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 4)
                {
                    for (int i = 0; i < _ListGauge.Count - 3; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 1)
                {
                    for (int i = 0; i < _ListGauge.Count - 4; i++)
                        _ListGauge[i].SetActive(true);
                }
            }
        }
        else
            _GaugeObj.SetActive(false);

        //  
        for (int i = 0; i < _ListMuffler.Count; i++)
            _ListMuffler[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._BoosterLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._BoosterLevel >= 10) _ListMuffler[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 8) _ListMuffler[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 6) _ListMuffler[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 4) _ListMuffler[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 1) _ListMuffler[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListSpoiler.Count; i++)
            _ListSpoiler[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._TimeLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._TimeLevel >= 10) _ListSpoiler[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 8) _ListSpoiler[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 6) _ListSpoiler[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 4) _ListSpoiler[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 1) _ListSpoiler[0].SetActive(true);
        }
    }

    float MaxBrightness = 7.861966f;
    //float MinBrightness = 6.138035f;

    float BdifferenceVlaue = 0.35f;
    float ZdifferenceVlaue = 1.723931f;

    // Update is called once per frame
    void Update()
    {
        if (!_IsTouch)
        {
            //_Trans.Rotate(0.0f, Time.smoothDeltaTime * 50.0f, 0.0f);
        }
        else
        {
            if (_LHLTrans.position.z <= 6.138035f)
                _LHLFlare.brightness = 0.05f;

            if (_RHLTrans.position.z <= 6.138035f)
                _RHLFlare.brightness = 0.05f;

            if (_LHLTrans.position.z >= 7.861966f)
                _LHLFlare.brightness = 0.4f;

            if (_RHLTrans.position.z >= 7.861966f)
                _RHLFlare.brightness = 0.4f;

            _LHLFlare.brightness = ((MaxBrightness - _LHLTrans.position.z) * BdifferenceVlaue) / ZdifferenceVlaue;
            _RHLFlare.brightness = ((MaxBrightness - _RHLTrans.position.z) * BdifferenceVlaue) / ZdifferenceVlaue;
        }
    }

    public void RotationCar(Vector2 delta)
    {
        _Trans.Rotate(0, -delta.x * temp_offset, 0);
    }

    public void SetTouch(bool value)
    {
        _IsTouch = value;
        _LeftHeadLight.SetActive(value);
        _RightHeadLight.SetActive(value);
    }

    void OnPartsUpgradeEffect(SKILLTYPE type)
    {
        
        //float StartY = _Trans.localEulerAngles.y;  //  시작 방향
        //float DestY = 0.0f; //  목적 방향
        int SkillLevel = 0;

        switch (type)
        {
            case SKILLTYPE.BOOSTER: { temp_Lists = _ListMuffler; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.SLOW: { temp_Lists = _ListBrake; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.TIME: { temp_Lists = _ListSpoiler; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.BUMPER: { temp_Lists = _ListBumper; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.LUCKY: { temp_Lists = _ListAntenna; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
            case SKILLTYPE.MAGNET: { temp_Lists = _ListGauge; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        }

        //switch (type)
        //{
        //    case SKILLTYPE.BOOSTER: { temp_Lists = _ListMuffler; DestY = _BoosterAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //    case SKILLTYPE.SLOW: { temp_Lists = _ListBrake; DestY = _WheelAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //    case SKILLTYPE.TIME: { temp_Lists = _ListSpoiler; DestY = _SpoilerAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //    case SKILLTYPE.BUMPER: { temp_Lists = _ListBumper; DestY = _BumperAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //    case SKILLTYPE.LUCKY: { temp_Lists = _ListAntenna; DestY = _AntenaAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //    case SKILLTYPE.MAGNET: { temp_Lists = _ListGauge; DestY = _MagnetAngle; SkillLevel = UserDataManager.instance._UserInfo._BoosterLevel; } break;
        //}

        //StartCoroutine(RotateAngle(DestY, SkillLevel));
    }

    IEnumerator RotateAngleForMagnet(float angleY, int preLevel, int curLevel, SKILLTYPE type)
    {
        ////////////////////////////////////////////////////////////////////////////////////////////////////
        //  방향 틀기

        float temp_Time = 0.0f;
        float temp_y = 0.0f;
        Vector3 temp_rotation = new Vector3();
        int index = -1;
        int nextLv = curLevel + 1;

        Vector3 temp_twistpos = _TwistEff.localPosition;

        while (true)
        {
            //if (_Trans.localEulerAngles.y <= angleY + 1.0f)
            //{
            //    if (_Trans.localEulerAngles.y >= angleY - 1.0f)
            //    {
            //        yield return new WaitForSeconds(0.3f);
            //        break;
            //    }
            //}
            //else 
            if (_Trans.localEulerAngles.y == angleY)
            {
                if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
                    yield return new WaitForSeconds(0.2f);
                break;
            }
            else if (-(360 - _Trans.localEulerAngles.y) == angleY)
            {
                if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
                    yield return new WaitForSeconds(0.2f);
                break;
            }
            else
            {
                temp_Time += Time.smoothDeltaTime;
                temp_rotation = _Trans.localEulerAngles;
                temp_y = Mathf.LerpAngle(_Trans.localEulerAngles.y, angleY, 2f * temp_Time);

                temp_rotation.y = temp_y;
                _Trans.localEulerAngles = temp_rotation;

                if (temp_Time >= 0.25f)
                {
                    temp_rotation.y = angleY;
                    _Trans.localEulerAngles = temp_rotation;
                }
            }

            yield return null;
        }

        if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
        {
            if (nextLv != 0)
            {
                if (nextLv >= 10) index = 4;
                else if (nextLv >= 8) index = 3;
                else if (nextLv >= 6) index = 2;
                else if (nextLv >= 4) index = 1;
                else if (nextLv >= 1) index = 0;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////
            //  다음꺼 불켜기
            StartCoroutine(OnTwistEffect());

            yield return new WaitForSeconds(0.3f);

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_UPGRADE);
            GameObject temp_CurObj = temp_Lists[index];
            temp_CurObj.SetActive(true);

            switch (type)
            {
                case SKILLTYPE.BOOSTER: { _EffMuffler.SetActive(true); } break;
                case SKILLTYPE.SLOW: { _EffBreakL.SetActive(true); _EffBreakR.SetActive(true); } break;
                case SKILLTYPE.TIME: { _EffSpolier.SetActive(true); } break;
                case SKILLTYPE.BUMPER: { _EffBumper.SetActive(true); } break;
                case SKILLTYPE.LUCKY: { _EffAntena.SetActive(true); } break;
                case SKILLTYPE.MAGNET: { _EffGauge.SetActive(true); } break;
            }

            

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_TADA);
            yield return new WaitForSeconds(1.0f);

            switch (type)
            {
                case SKILLTYPE.BOOSTER: { _EffMuffler.SetActive(false); } break;
                case SKILLTYPE.SLOW: { _EffBreakL.SetActive(false); _EffBreakR.SetActive(false); } break;
                case SKILLTYPE.TIME: { _EffSpolier.SetActive(false); } break;
                case SKILLTYPE.BUMPER: { _EffBumper.SetActive(false); } break;
                case SKILLTYPE.LUCKY: { _EffAntena.SetActive(false); } break;
                case SKILLTYPE.MAGNET: { _EffGauge.SetActive(false); } break;
            }

            yield return null;
        }
        else
        {
            StartCoroutine(OnTwistEffect());
            yield return null;
        }
    }

    IEnumerator RotateAngle(float angleY, int preLevel, int curLevel, SKILLTYPE type)
    {
        ////////////////////////////////////////////////////////////////////////////////////////////////////
        //  방향 틀기

        float temp_Time = 0.0f;
        float temp_y = 0.0f;
        Vector3 temp_rotation = new Vector3();
        int index = -1;
        int nextLv = curLevel + 1;

        Vector3 temp_twistpos = _TwistEff.localPosition;

        while (true)
        {
            //if (_Trans.localEulerAngles.y <= angleY + 1.0f)
            //{
            //    if (_Trans.localEulerAngles.y >= angleY - 1.0f)
            //    {
            //        yield return new WaitForSeconds(0.3f);
            //        break;
            //    }
            //}
            //else 
            if (_Trans.localEulerAngles.y == angleY)
            {
                if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
                    yield return new WaitForSeconds(0.2f);

                break;
            }
            else if (-(360 - _Trans.localEulerAngles.y) == angleY)
            {
                if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
                    yield return new WaitForSeconds(0.2f);

                break;
            }
            else
            {
                temp_Time += Time.smoothDeltaTime;
                temp_rotation = _Trans.localEulerAngles;
                temp_y = Mathf.LerpAngle(_Trans.localEulerAngles.y, angleY, 2f * temp_Time);

                temp_rotation.y = temp_y;
                _Trans.localEulerAngles = temp_rotation;

                if (temp_Time >= 0.25f)
                {
                    temp_rotation.y = angleY;
                    _Trans.localEulerAngles = temp_rotation;
                }
            }

            yield return null;
        }

        

        if (nextLv == 4 || nextLv == 6 || nextLv == 8 || nextLv == 10)
        {
            if (nextLv != 0)
            {
                if (nextLv >= 10) index = 4;
                else if (nextLv >= 8) index = 3;
                else if (nextLv >= 6) index = 2;
                else if (nextLv >= 4) index = 1;
                else if (nextLv >= 1) index = 0;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////
            //  기존꺼 내리고

            temp_Time = 0.0f;
            GameObject temp_PreObj = temp_Lists[index - 1];
            TweenPosition _Pretweenscale = temp_PreObj.AddComponent<TweenPosition>();
            SetTweenScaleForVanish(_Pretweenscale, temp_PreObj.transform.localPosition);

            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_VANISH);

            while (true)
            {
                temp_Time += Time.smoothDeltaTime;

                if (temp_Time >= 0.5f)
                {
                    temp_PreObj.SetActive(false);
                    //temp_PreObj.transform.localScale = Vector3.one;
                    Destroy(temp_PreObj.GetComponent<TweenPosition>());

                    switch (type)
                    {
                        case SKILLTYPE.BOOSTER: { _EffMuffler.SetActive(true); } break;
                        case SKILLTYPE.SLOW: { _EffBreakL.SetActive(true); _EffBreakR.SetActive(true); } break;
                        case SKILLTYPE.TIME: { _EffSpolier.SetActive(true); } break;
                        case SKILLTYPE.BUMPER: { _EffBumper.SetActive(true); } break;
                        case SKILLTYPE.LUCKY: { _EffAntena.SetActive(true); } break;
                        case SKILLTYPE.MAGNET: { _EffGauge.SetActive(true); } break;
                    }

                    break;
                }

                yield return null;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////
            //  새로운거 내리기
            StartCoroutine(OnTwistEffect());

            yield return new WaitForSeconds(0.2f);
            
            temp_Time = 0.0f;
            GameObject temp_CurObj = temp_Lists[index];
            Transform temp_CurObjTrans = temp_CurObj.transform;
            //TweenPosition _Curtweenscale = temp_CurObj.AddComponent<TweenPosition>();

            Vector3 temp_pos = temp_CurObjTrans.localPosition;
            Vector3 temp_posw = temp_pos;
            temp_posw.y = 3.0f;
            temp_CurObjTrans.localPosition = temp_posw;
            //SetTweenScaleForAppear(_Curtweenscale, temp_PreObj.transform.localPosition, temp_pos);

            //temp_CurObj.transform.localScale = Vector3.zero;
            temp_CurObj.SetActive(true);

            Vector3 temp_qy = temp_posw;

            

            while (true)
            {
                temp_Time += Time.smoothDeltaTime;
                temp_qy.y -= Time.smoothDeltaTime * 40.0f;
                temp_CurObjTrans.localPosition = temp_qy;

                if (temp_CurObjTrans.localPosition.y <= temp_pos.y - 1.0f)
                {
                    SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_TADA);

                    temp_CurObjTrans.localPosition = temp_pos;
                    TweenPosition _Curtweenscale = temp_CurObj.AddComponent<TweenPosition>();
                    //Destroy(temp_CurObj.GetComponent<TweenPosition>());
                    SetTweenForVibe(_Curtweenscale, temp_CurObjTrans.localPosition);

                    yield return new WaitForSeconds(1.0f);

                    switch (type)
                    {
                        case SKILLTYPE.BOOSTER: { _EffMuffler.SetActive(false); } break;
                        case SKILLTYPE.SLOW: { _EffBreakL.SetActive(false); _EffBreakR.SetActive(false); } break;
                        case SKILLTYPE.TIME: { _EffSpolier.SetActive(false); } break;
                        case SKILLTYPE.BUMPER: { _EffBumper.SetActive(false); } break;
                        case SKILLTYPE.LUCKY: { _EffAntena.SetActive(false); } break;
                        case SKILLTYPE.MAGNET: { _EffGauge.SetActive(false); } break;
                    }

                    break;
                }

                yield return null;
            }
        }
        else
        {
            //SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_UPGRADE);
            StartCoroutine(OnTwistEffect());
            yield return null;
        }
    }

    IEnumerator OnTwistEffect()
    {
        float temp_Time = 0.0f;
        //Vector3 temp_twistpos = _TwistEff.localPosition;
        _TwistEff.GetComponent<ParticleSystem>().Simulate(0);
        _TwistEff.gameObject.SetActive(true);
        bool _isOn = false;
        while (true)
        {
            temp_Time += Time.smoothDeltaTime;
            //temp_twistpos.y += Time.smoothDeltaTime * 2.0f;
            //_TwistEff.localPosition = temp_twistpos;

            if (temp_Time >= 0.25f && !_isOn)
            {
                SoundManager.instance.PlayEFM(UEFFCLIP.EFF_PARTS_UPGRADE);
                _isOn = true;
            }

            if (temp_Time >= 2.0f)
            {
                //temp_twistpos.y = -2.0f;
                //_TwistEff.localPosition = temp_twistpos;
                _TwistEff.GetComponent<ParticleSystem>().Stop();
                MainMenu.instance.UIPages[4].GetComponent<GaragePage>().SetBtnColliderActive(true);
                _TwistEff.gameObject.SetActive(false);
                break;
            }

            yield return null;
        }
    }

    void SetTweenForVibe(TweenPosition _tweenposition, Vector3 startpos)
    {
        _tweenposition.from = startpos;
        Vector3 temp_Startpos = startpos;
        _tweenposition.from = temp_Startpos;
        _tweenposition.to = startpos;
        _tweenposition.duration = 2.0f;
        _tweenposition.style = UITweener.Style.Once;

        AnimationCurve animationCurve = new AnimationCurve(
        //new Keyframe(0f, 1f, 1f, 1f),
        //new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
        //new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
        //new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
        //new Keyframe(1f, 1f, 1f, 1f));

        new Keyframe(0f, 1.1f),
        new Keyframe(0.5f, -1.05f),
        new Keyframe(0.75f, 1.25f),
        new Keyframe(0.875f, -1.125f),
        new Keyframe(0.9375f, 1.0625f),
        new Keyframe(0.96785f, -1.03125f),
        new Keyframe(0.983475f, 1.015625f));
        new Keyframe(1f, 1f);

        //new Keyframe(0f, 1f),
        //new Keyframe(0.25f, -1.1f),
        //new Keyframe(0.625f, 1.05f),
        //new Keyframe(0.8125f, -1.025f),
        //new Keyframe(0.8125f, -1.0125f),
        //new Keyframe(0.8425f, 1.00625f));
        //new Keyframe(0.90625f, -1.003125f);
        //new Keyframe(0.96875f, 1.0015625f);
        //new Keyframe(1f, 1f);

        _tweenposition.animationCurve = animationCurve;

        //_tweenscale.eventReceiver = _tweenscale.gameObject;
        //_tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenposition.ResetToBeginning();
        _tweenposition.PlayForward();
    }

    void SetTweenScaleForVanish(TweenPosition _tweenposition, Vector3 startpos)
    {
        _tweenposition.from = startpos;
        Vector3 temp_destpos = startpos;
        temp_destpos.y = -2.0f;
        //_tweenposition.from = Vector3.one;
        _tweenposition.to = temp_destpos;
        _tweenposition.duration = 0.1f;
        _tweenposition.style = UITweener.Style.Once;

        AnimationCurve animationCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(1f, 1f, 1f, 1f)
        );

        //new Keyframe(0f, 1f, 1f, 1f),
        //new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
        //new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
        //new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
        //new Keyframe(1f, 1f, 1f, 1f));

        _tweenposition.animationCurve = animationCurve;

        //_tweenscale.eventReceiver = _tweenscale.gameObject;
        //_tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenposition.ResetToBeginning();
        _tweenposition.PlayForward();
    }

    //void SetTweenScaleForVanish(TweenScale _tweenscale)
    //{
    //    _tweenscale.from = Vector3.one;
    //    _tweenscale.to = new Vector3(1.1f, 1.1f, 1.1f);
    //    _tweenscale.duration = 1.0f;
    //    _tweenscale.style = UITweener.Style.Once;

    //    AnimationCurve animationCurve = new AnimationCurve(
    //    //new Keyframe(0f, 1f, 1f, 1f),
    //    //new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
    //    //new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
    //    //new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
    //    //new Keyframe(1f, 1f, 1f, 1f));
    //            new Keyframe(1f, 1f, 1f, 1f),
    //    new Keyframe(0f, 0f, 0f, 0f));

    //    _tweenscale.animationCurve = animationCurve;

    //    //_tweenscale.eventReceiver = _tweenscale.gameObject;
    //    //_tweenscale.callWhenFinished = "ReAnimationObj";

    //    _tweenscale.ResetToBeginning();
    //    _tweenscale.Play();
    //}

    void SetTweenScaleForAppear(TweenPosition _tweenposition, Vector3 startpos, Vector3 destpos)
    {
        Vector3 temp_From = startpos;
        temp_From.y = 10.0f;
        _tweenposition.from = temp_From;
        _tweenposition.to = destpos;
        _tweenposition.duration = 3.0f;
        _tweenposition.style = UITweener.Style.Once;

        AnimationCurve animationCurve = new AnimationCurve(
        new Keyframe(0f, 1f, 1f, 1f),
        new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
        new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
        new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
        new Keyframe(1f, 1f, 1f, 1f));

        _tweenposition.animationCurve = animationCurve;

        //_tweenscale.eventReceiver = _tweenscale.gameObject;
        //_tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenposition.ResetToBeginning();
        _tweenposition.PlayForward();
    }

    //void SetTweenScaleForAppear(TweenScale _tweenscale)
    //{
    //    _tweenscale.from = Vector3.one;
    //    _tweenscale.to = new Vector3(1.1f, 1.1f, 1.1f);
    //    _tweenscale.duration = 1.0f;
    //    _tweenscale.style = UITweener.Style.Once;

    //    AnimationCurve animationCurve = new AnimationCurve(
    //    new Keyframe(0f, 1f, 1f, 1f),
    //    new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
    //    new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
    //    new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
    //    new Keyframe(1f, 1f, 1f, 1f));

    //    _tweenscale.animationCurve = animationCurve;

    //    //_tweenscale.eventReceiver = _tweenscale.gameObject;
    //    //_tweenscale.callWhenFinished = "ReAnimationObj";

    //    _tweenscale.ResetToBeginning();
    //    _tweenscale.Play();
    //}

    //IEnumerator ShowPartsAddingAnimation(Vector3 startvec, Vector3 destvec)
    //{
    //    float fs = 0f;
    //    while (fs < 1f)
    //    {
    //        fs += Time.unscaledDeltaTime * _speed;
    //        _transform.localScale = NGUIMath.SpringLerp(_startScale, _isInverter ? _bigScale : _downScale, 8f, fs);

    //        Mathf.LerpAngle()

    //        switch (_kind)
    //        {
    //            case CLICK_KIND.PRESS:
    //                isPress = false;
    //                break;
    //            case CLICK_KIND.REALSE:
    //            case CLICK_KIND.CLICK:
    //                isPress = _isPress;
    //                break;
    //        }
    //        yield return null;
    //    }
    //}
}

using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class AI_Player : AI_Base
{
    public GameObject _LeftComboUIPos;
    public GameObject _RightComnboUIPos;

    public FeverCollider _FCollider;

    public PlayerInfoUI _playerinfoUI;
    public PlayerSkillUI _playerskillUI;
    WaitForSeconds _wait_010 = new WaitForSeconds(0.1f);

    public GameObject _HudUIObj;

    //public UnityStandardAssets.ImageEffects.MotionBlur _Blur;
    public ManualTrail _ManualTrail;

    public GameObject _Shield;
    public GameObject _SlowDust;

    public Transform _RTrans;

    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
        _gameManagerInstance.AddPlayerHud(gameObject);
        _FCollider.gameObject.SetActive(false);
    }

    // Use this for initialization
    //protected override void stateGlobal()
    //{
    //    base.stateGlobal();
    //}

    protected IEnumerator stateReady()
    {
        while (true)
        {
            yield return _wait_010;

            if (!_gameManagerInstance._IsGameStop && _gameManagerInstance._IsGamePlaying)
            {
                ChangeState(AISTATE.DRIVING);
                yield break;
            }
        }
    }

    protected override void StartState(AISTATE state)
    {
        if ((state < 0) || ((int)state >= (int)AISTATE.NUM))
            return;

        //Debug.Log("---------  Start State : " + state.ToString());

        _isDrive = false;
        switch (state)
        {
            case AISTATE.READY:
                _coroutine = stateReady();
                break;
            case AISTATE.DRIVING:
                _isDrive = true;
                break;
            case AISTATE.SLIP:
                SetBreak();
                _coroutine = stateSlip();
                break;
            case AISTATE.ACCIDENT:
                SetBreak();
                _coroutine = stateAccident();
                break;
            case AISTATE.DESTORY:
                SetBreak();
                _coroutine = stateDestroy();
                break;
            default:
                break;
        }

        if(null != _coroutine)
            StartCoroutine(_coroutine);
    }

    void SetBreak()
    {
        if (_gameManagerInstance._IsSlowly)
        {
            SetBooster(false, _gameManagerInstance._Carspeed);
            _gameManagerInstance.CurBreakVal = 0.0f;
        }
    }

    public bool _left = false;
    public float Direct = 0.0f;
    public float temp_T = 0.0f;

    protected override IEnumerator stateDestroy()
    {
        currentSpeed = 0;

        //SetBooster(false, _gameManagerInstance._Carspeed);
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_BOMB);
#elif UNITY_EDITOR || UNITY_IOS
        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_BOMB);
#endif

        _IsDie = true;
        _isDrive = false;

        _gameManagerInstance.ShowDestroyPlayerEffect(Trans, gameObject);

        //  업적 정보 갱신 (파괴)
        GameInfoManager.instance.SetUserInfo(UserInfoType.DESTORY, 1);

        _HudUIObj.SetActive(false);

        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            Debug.Log("---------------------------------- Broken!!! -------------------------------------");
            PhotonProtocol.instance.SendGameOverForEach(1);
        }

        yield return null;
    }

    float temp_Sidespd = 5.0f;
    float temp_prespd = 0;
    float temp_postspd = 0;
    //float temp_particlelen = 0.0f;
    //float temp_preMaxspd = 0;

    //bool _IsMultiFirstAccel = false;
    //bool _Istemp = true;

    float temp_spd = 200.0f;
    Vector3 _MaxAngle = new Vector3(0, 15.0f, 0);
    Vector3 _MinAngle = new Vector3(0, 7.5f, 0);
    Vector3 _RotationEuler = new Vector3();

    public bool _IsWall = false;

    public override void LateUpdate()
    {
        base.LateUpdate();

        if (_gameManagerInstance._IsClearDirection)
            return;

        if (!_isDrive)
        {
            if (_gameManagerInstance._IsGamePlaying)    //  슬로우가 연속으로 계속해서 걸리면 멈춤 현상이 일어남
            {
                if (_coroutine != null)
                {
                    //  모바일 PC 다 되는거
                    if (GetCurState() == AISTATE.ACCIDENT)
                    {
                        if (!_IsAccident)
                        {
                            Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!! rerereSA !!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                            StopCoroutine(_coroutine);
                            _coroutine = null;
                            _coroutine = stateAccident();
                            StartCoroutine(_coroutine);
                        }
                    }

                    //  PC에서만 이게 됨
                    //if (_coroutine == stateAccident())
                    //{
                    //    Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!! trtrtr !!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    //    StopCoroutine(_coroutine);
                    //    _coroutine = null;
                    //    _coroutine = stateAccident();
                    //    StartCoroutine(_coroutine);
                    //}
                }
            }

            return;
        }

        if (_HudUIObj == null)
            return;

        //  맵 바깥으로 벗어나면 차량이 터짐
        if (Trans.position.x < -3.0f || Trans.position.x > 3.0f)
            ChangeState(AISTATE.DESTORY);

        //Trans.rotation = preRotation;

        temp_deltaTime = Time.smoothDeltaTime;

        //if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY && !_IsMultiFirstAccel)
        //{
        //    temp_prespd = currentSpeed;

        //    if (temp_prespd > maxspeeed * 0.8f)
        //    {
        //        temp_postspd = currentSpeed - MultiAccel * (temp_deltaTime * 200.0f);
        //        _IsMultiFirstAccel = true;
        //    }
        //    else
        //    {
        //        temp_postspd = currentSpeed + MultiAccel * (temp_deltaTime * 200.0f);
        //        temp_postspd = Mathf.Min(temp_postspd, maxspeeed);
        //    }

        //    if (temp_prespd != temp_postspd)
        //    {
        //        currentSpeed = temp_postspd;
        //    }
        //}
        //else
        {
            temp_prespd = currentSpeed;

            if (temp_prespd > maxspeeed)
            {
                temp_postspd = currentSpeed - acceleration * (temp_deltaTime * 200.0f);
            }
            else
            {
                temp_postspd = currentSpeed + acceleration * (temp_deltaTime * 200.0f);
                temp_postspd = Mathf.Min(temp_postspd, maxspeeed);
            }

            //if(_Blur.enabled)
            //    _Blur.blurAmount = (temp_postspd / maxspeeed) * 0.5f;

            //_ManualTrail.GetComponent<LineRenderer>().startColor = new Color(0xFF, 0x8A, 0x00, 0xFF);
            //_ManualTrail.offset = currentSpeed * -0.01f;

            if (temp_prespd != temp_postspd)
            {
                //if(!_gameManagerInstance._IsFever && !_Blur.enabled)
                currentSpeed = temp_postspd;
                //if (!_gameManagerInstance._IsFever)
                //_ManualTrail.offset = -((temp_postspd / maxspeeed) * 0.1f);
                //SetSpeedUI(currentSpeed, maxspeeed);
            }

            //if(temp_preMaxspd != maxspeeed)
            //    SetSpeedUI(currentSpeed, maxspeeed);
        }

        if (IsClick)
        {
            if (_gameManagerInstance._IsSlowly)
                temp_Sidespd = currentSpeed * 0.75f;
            else
                temp_Sidespd = currentSpeed * 0.5f;

            //if (_IsWallFriction)
            //{
            //    CurFriction += temp_deltaTime;

            //    if (CurFriction >= frictionTime)
            //    {
            //        _IsWallFriction = false;
            //        CurFriction = 0;
            //    }

            //    FrictionValue = 0.05f;
            //}
            //else
            //{
            //    FrictionValue = 1.0f;
            //}



            if (Trans.position.x >= 2.2056f || Trans.position.x <= -2.2055f)
                _IsWall = true;
            else
                _IsWall = false;

            if (IsLeft)
            {
                Trans.Translate(Vector3.left * temp_Sidespd * temp_deltaTime, Space.World);

                if (!_IsWall)
                {
                    Trans.Rotate(0, -temp_spd * temp_deltaTime, 0);
                    if (GetAngle(Trans.eulerAngles.y) <= -_MaxAngle.y)
                        Trans.eulerAngles = -_MaxAngle;
                }
                else
                {
                    Trans.Rotate(0, -temp_spd * temp_deltaTime, 0);
                    if (GetAngle(Trans.eulerAngles.y) <= -_MinAngle.y)
                        Trans.eulerAngles = -_MinAngle;
                }
            }

            if (IsRight)
            {
                Trans.Translate(Vector3.right * temp_Sidespd * temp_deltaTime, Space.World);

                if (!_IsWall)
                {
                    Trans.Rotate(0, temp_spd * temp_deltaTime, 0);
                    if (GetAngle(Trans.eulerAngles.y) >= _MaxAngle.y)
                        Trans.eulerAngles = _MaxAngle;
                }
                else
                {
                    Trans.Rotate(0, temp_spd * temp_deltaTime, 0);
                    if (GetAngle(Trans.eulerAngles.y) >= _MinAngle.y)
                        Trans.eulerAngles = _MinAngle;
                }
            }

            if (Trans.position.x <= -2.2055f)
            {
                temp = Trans.position;
                temp.x = -2.2055f;
                Trans.position = temp;
            }

            if (Trans.position.x >= 2.2056f)
            {
                temp = Trans.position;
                temp.x = 2.2056f;
                Trans.position = temp;
            }
        }
        else
        {
            Trans.rotation = Quaternion.Slerp(Trans.rotation, Quaternion.identity, temp_deltaTime * 20.0f);
        }

        //temp_preMaxspd = maxspeeed;
    }

    public void SetIdentityRotation()
    {
        Trans.rotation = Quaternion.identity;
        _RTrans.rotation = Quaternion.Euler(Vector3.zero);
    }

    Vector3 temp = new Vector3();
    //void SetSpeedUI(float cur, float max)
    //{
    //    _gameManagerInstance._playerinfoUI.SetSpeedUI(cur, max);
    //}

    float GetAngle(float angle)
    {
        if (angle >= 180)
        {
            return angle - 360.0f;
        }
        else
        {
            return angle;
        }
    }

    protected IEnumerator stateDriving()
    {
        Trans.rotation = preRotation;

        while (true)
        {
            temp_deltaTime = Time.smoothDeltaTime;

            currentSpeed += acceleration;
            currentSpeed = Mathf.Min(currentSpeed, maxspeeed);

            Trans.Translate(_VForward * currentSpeed * temp_deltaTime, Space.World);

            if (IsClick)
            {
                if (IsLeft)
                    Trans.Translate(_VLeft * currentSpeed * 0.5f * temp_deltaTime, Space.World);

                if (IsRight)
                    Trans.Translate(_VRight * currentSpeed * 0.5f * temp_deltaTime, Space.World);
            }

            yield return null;
        }
    }

    float temp_deltaTime = 0;
    protected IEnumerator stateSlip()
    {
        SetBooster(false, _gameManagerInstance._Carspeed);
        escapeLeft = 0;
        escapeRight = 0;
        ResetClickToRecovery = 0.0f;

        while (true)
        {
            temp_deltaTime = Time.smoothDeltaTime;

            currentSpeed = maxspeeed * 0.8f;
            ResetClickToRecovery += temp_deltaTime;

            //Trans.Translate(Vector3.forward * currentSpeed * temp_deltaTime, Space.World);

            if (!IsRightSlip)
            {
                _mtr.from = new Vector3(0, 0, 0);
                _mtr.to = new Vector3(0, -40, 0);
                _mtr.enabled = true;

                Trans.Translate(_VLeft * currentSpeed * 0.3f * temp_deltaTime, Space.World);
            }
            else if (IsRightSlip)
            {
                _mtr.from = new Vector3(0, 0, 0);
                _mtr.to = new Vector3(0, 40, 0);
                _mtr.enabled = true;

                Trans.Translate(_VRight * currentSpeed * 0.3f * temp_deltaTime, Space.World);
            }

            if (ResetClickToRecovery >= 1.0f)
            {
                escapeLeft = 0;
                escapeRight = 0;
                ResetClickToRecovery = 0.0f;
            }

            if (escapeLeft >= CntToRecovery && escapeRight >= CntToRecovery)
            {
                escapeLeft = 0;
                escapeRight = 0;

                _mtr.enabled = false;
                _mtr.ResetToBeginning();

                Trans.rotation = preRotation;
                _RTrans.rotation = Quaternion.Euler(Vector3.zero);
                ChangeState(AISTATE.DRIVING);
                break;
            }
            else if (_MultiSlipState)
            {
                _MultiSlipState = false;
                StartCoroutine(MultiCrushState());
                currentSpeed = 2.0f;

                escapeLeft = 0;
                escapeRight = 0;

                _mtr.enabled = false;
                _mtr.ResetToBeginning();
                
                Trans.rotation = preRotation;
                _RTrans.rotation = Quaternion.Euler(Vector3.zero);
                ChangeState(AISTATE.DRIVING);
                break;
            }

            yield return null;
        }

        yield return null;
    }

    bool _IsAccident = false;
    public bool _IsAccState = false;    //  상태중에 버튼을 누르고 있으면 좌로 움직임을 활성화해줌
    protected IEnumerator stateAccident()
    {
        _IsAccident = true;

        SetBooster(false, _gameManagerInstance._Carspeed);
        ResetAvoidToRecovery = 0.0f;

        while (true)
        {
            temp_deltaTime = Time.smoothDeltaTime;

            ResetAvoidToRecovery += temp_deltaTime;

            currentSpeed = maxspeeed * 0.5f;

            if (!IsRightAvoid)
            {
                //Trans.rotation = Quaternion.Euler(0, -15, 0);
                //Trans.Translate(_VLeft * currentSpeed * 0.65f * temp_deltaTime, Space.World);

                _RTrans.rotation = Quaternion.Euler(0, -15, 0);
                Trans.Translate(_VLeft * currentSpeed * 0.65f * temp_deltaTime, Space.World);
            }
            else if (IsRightAvoid)
            {
                //Trans.rotation = Quaternion.Euler(0, 15, 0);
                //Trans.Translate(_VRight * currentSpeed * 0.65f * temp_deltaTime, Space.World);

                _RTrans.rotation = Quaternion.Euler(0, 15, 0);
                Trans.Translate(_VRight * currentSpeed * 0.65f * temp_deltaTime, Space.World);
            }

            if (ResetAvoidToRecovery >= 0.2f)
            {
                ResetAvoidToRecovery = 0.0f;

                _mtr.enabled = false;
                _mtr.ResetToBeginning();

                Trans.rotation = preRotation;
                _RTrans.rotation = Quaternion.Euler(Vector3.zero);
                ChangeState(AISTATE.DRIVING);
                break;
            }

            yield return null;
        }

        yield return null;

        _IsAccident = false;
        _IsAccState = true;
    }

    public void ResetPlayer()
    {
        currentSpeed = 0.1f; //  초기 속도
        acceleration = 0.1f;  //  가속도
        maxspeeed = 10.0f;    //  최고 속도
        friction = 0.3f;   //  감속도

        escapeLeft = 0;
        escapeRight = 0;
        ResetAvoidToRecovery = 0.0f;
        _mtr.enabled = false;
        _mtr.ResetToBeginning();

        IsLeft = false;
        preLeft = false;
        IsRight = false;
        preRight = false;
        IsClick = false;

        _IsDie = false;

        //  Hud UI 리셋
        _HudUIObj.SetActive(true);
        Transform temp_Trans = _HudUIObj.transform;
        temp_Trans.parent = _gameManagerInstance._PlayerHudpos;
        temp_Trans.localScale = _VOne;
        temp_Trans.localRotation = _QIdentity;

        //PlayerInfoUI temp_playerinfoui = _HudUIObj.GetComponent<PlayerInfoUI>();
        //temp_playerinfoui._player = gameObject.GetComponent<AI_Player>();
        //temp_playerinfoui._target = gameObject.transform;
        //_playerinfoUI = temp_playerinfoui;

        PlayerSkillUI temp_playerskillui = _HudUIObj.GetComponent<PlayerSkillUI>();
        temp_playerskillui._player = gameObject.GetComponent<AI_Player>();
        temp_playerskillui._target = gameObject.transform;
        _playerskillUI = temp_playerskillui;

        ChangeState(AISTATE.DRIVING);
    }

    //float FrictionValue = 0.05f;
    //float CurFriction = 0;
    //float frictionTime = 0.15f;
    //bool _IsWallFriction = false;
    public bool _MultiSlipState = false;
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Wall"))
        {
            if (state == AISTATE.SLIP)
            {
                if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
                {
                    //_gameManagerInstance._leftBtn.ResetInfo();
                    //_gameManagerInstance._rightBtn.ResetInfo();
                    _gameManagerInstance.BtnReset();
                    _MultiSlipState = true;
                }
                else
                    ChangeState(AISTATE.DESTORY);
            }
        }
    }

    IEnumerator MultiCrushState()
    {
        acceleration = 0.01f;

        while (true)
        {
            if (acceleration >= 0.1f)
            {
                acceleration = 0.1f;
                break;
            }

            acceleration += Time.smoothDeltaTime * 0.01f;

            yield return null;
        }
        
    }

    //void OnCollisionExit(Collision col)
    //{
    //    if (col.gameObject.CompareTag("Wall"))
    //    {
    //        if (state == AISTATE.SLIP)
    //            ChangeState(AISTATE.DESTORY);
    //    }
    //}

    public void SetFever(bool state)
    {
        if (state)
        {
            if (_gameManagerInstance._IsInvincibility)
            {
                _gameManagerInstance._IsInvincibility = false;
                Direct = 0.0f;
                temp_T = 0.0f;
            }

            if (_gameManagerInstance._IsSlowly)
            {
                _gameManagerInstance._IsSlowly = false;
                StopCoroutine("StartSlow");
            }

            //ResetSkillInfo();

            //_ManualTrail.offset = -0.3f;
            _ManualTrail.lagTime = 0.05f;
            maxspeeed = 20.0f;
            _ManualTrail.offset = maxspeeed * -0.01f;

            acceleration = 0.3f;
            _FCollider.gameObject.SetActive(true);
            _FCollider.StartCoroutine("OnFeverSphere");
        }
        else
        {
            _ManualTrail.lagTime = 0.03f;
            _ManualTrail.offset = maxspeeed * -0.01f;

            if (_FCollider.gameObject.activeSelf)
                _FCollider.StartCoroutine("OffFeverSphere");
        }
    }

    public void SetSlowly(bool state, int maxspd)
    {
        if (state)
        {
            //_ManualTrail.lagTime = 0.04f;

            StartCoroutine("StartSlow");

            currentSpeed = maxspd * 0.6f;
            maxspeeed = maxspd * 0.6f;

            _ManualTrail.offset = maxspeeed * -0.001f;

            acceleration = 0.05f;
            //_Blur.enabled = true;
            SetLineColor(SKILLTYPE.SLOW);
        }
        else
        {
            StopCoroutine("StartSlow");
            //_ManualTrail.offset = -0.1f;
            _ManualTrail.lagTime = 0.03f;

            //currentSpeed = 10.0f;
            maxspeeed = maxspd;
            _ManualTrail.offset = maxspeeed * -0.01f;
            acceleration = 0.1f;
            //_gameManagerInstance._Blur.enabled = false;
            SetLineColor(SKILLTYPE.NONE);

            _SlowDust.SetActive(false);
        }
    }

    IEnumerator StartSlow()
    {
        while (true)
        {
            _ManualTrail.lagTime -= Time.smoothDeltaTime * 0.1f;

            if (_ManualTrail.lagTime <= 0)
            {
                _ManualTrail.lagTime = 0.0f;
            }

            yield return null;
        }
    }

    public void SetBooster(bool state, int maxspd)
    {
        if(state)
        {
            //_ManualTrail.GetComponent<LineRenderer>().SetWidth(0.3f, 0.3f);
            _ManualTrail.GetComponent<LineRenderer>().startWidth = 0.3f;
            _ManualTrail.GetComponent<LineRenderer>().endWidth = 0.3f;
            //_ManualTrail.offset = -0.2f;
            _ManualTrail.lagTime = 0.04f;
            currentSpeed = maxspd + 4.0f;
            maxspeeed = maxspd + 4.0f;
            _ManualTrail.offset = maxspeeed * -0.01f;
            acceleration = 1.0f;
            //_gameManagerInstance._Blur.enabled = true;
            SetLineColor(SKILLTYPE.BOOSTER);
        }
        else
        {
            ResetSkillInfo();

            //_ManualTrail.GetComponent<LineRenderer>().SetWidth(0.15f, 0.15f);
            _ManualTrail.GetComponent<LineRenderer>().startWidth = 0.15f;
            _ManualTrail.GetComponent<LineRenderer>().endWidth = 0.15f;
            //_ManualTrail.offset = -0.1f;
            _ManualTrail.lagTime = 0.03f;
            //currentSpeed = 10.0f;
            maxspeeed = maxspd;
            _ManualTrail.offset = maxspeeed * -0.01f;
            acceleration = 0.1f;
            //_gameManagerInstance._Blur.enabled = false;

            Direct = 0.0f;
            temp_T = 0.0f;

            SetLineColor(SKILLTYPE.NONE);
        }
    }

    public void ResetPlayerSpeed()
    {
        //maxspeeed = 10.0f;
        maxspeeed = _gameManagerInstance._Carspeed;
        _ManualTrail.offset = maxspeeed * -0.01f;
        currentSpeed = 10.0f;
        acceleration = 0.1f;
    }

    public void ResetSkillInfo()
    {
        //_Shield.SetActive(false);

        StartCoroutine(TurnOffBooster());

        _SlowDust.SetActive(false);
    }

    IEnumerator TurnOffBooster()
    {
        var emission = _Shield.GetComponent<ParticleSystem>().emission;
        float temp_val = 6.0f;
        while (true)
        {
            temp_val -= Time.smoothDeltaTime * 10.0f;
            emission.rateOverTime = temp_val;

            if (temp_val <= 0.0f)
            {
                _Shield.SetActive(false);
                break;
            }

            yield return null;
        }
    }

    public void SetLineColor(SKILLTYPE type)
    {
        //_SlowDust.SetActive(false);

        //ResetSkillInfo();

        switch (type)
        {
            case SKILLTYPE.NONE:
                {
                    //_ManualTrail.GetComponent<LineRenderer>().startColor = new Color32(0xFF, 0x00, 0x00, 0xAB);
                    //_ManualTrail.GetComponent<LineRenderer>().endColor = new Color32(0xFF, 0x00, 0x00, 0x00);
                    //_ManualTrail.GetComponent<LineRenderer>().material.mainTexture = _Skill_None;
                }
                break;

            case SKILLTYPE.BOOSTER:
                {
                    //_ManualTrail.GetComponent<LineRenderer>().startColor = new Color32(0xFF, 0x9C, 0x00, 0xAB);
                    //_ManualTrail.GetComponent<LineRenderer>().endColor = new Color32(0xFF, 0x9C, 0x00, 0x00);
                    //_ManualTrail.GetComponent<LineRenderer>().material.mainTexture = _Skill_Booster;
                    var emission = _Shield.GetComponent<ParticleSystem>().emission;
                    emission.rateOverTime = 6.0f;
                    _Shield.SetActive(true);
                }
                break;

            case SKILLTYPE.SLOW:
                {
                    //_ManualTrail.GetComponent<LineRenderer>().startColor = new Color32(0x9F, 0xCB, 0x00, 0xAB);
                    //_ManualTrail.GetComponent<LineRenderer>().endColor = new Color32(0x9F, 0xCB, 0x00, 0x00);
                    //_ManualTrail.GetComponent<LineRenderer>().material.mainTexture = _Skill_Slow;

                    ResetSkillInfo();
                    _SlowDust.SetActive(true);
                }
                break;
        }
    }

    public List<GameObject> _ListAntenna;
    public List<GameObject> _ListBumper;
    public GameObject _GaugeObj;
    public List<GameObject> _ListMuffler;
    public List<GameObject> _ListSpoiler;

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
            _GaugeObj.SetActive(true);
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
}

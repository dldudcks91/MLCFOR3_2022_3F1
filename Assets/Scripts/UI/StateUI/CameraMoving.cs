using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class CameraMoving : MonoBehaviour
{
    public GameObject _camera;
    Transform _cameraTRans;
    public Camera _TouchCamera;
    public Camera _UICamera;
    Transform _TouchCameraTrans;

    LobbyPage _Lobbypage;

    public SplineWalker _StageCarWalker;

    Vector2 _MousePos;  //  마우스 좌표
    Vector2 _PrePos;    //  이전 마우스 좌표
    Vector2 _CurPos;   //  현재 마우스 좌표

    float _Velocity = 0.0f;
    bool _IsUp = false;

    //  맵의 최대최소 X,Y의 값
    float _MaxX = 0.8f;
    float _MinX = -0.8f;

    float _MaxZ = -47.0f;
    float _MinZ = -274.0f;

    float _MaxZ_dis = -42.6f;
    float _MinZ_dis = -277.0f;

    Vector3 _PreMousePos;
    Vector3 _PostMousePos;
    bool _IsDown = false;
    //bool _IsDrag = false;

    public Transform _MileObj;
    Vector3 temp_pos = new Vector3(15.0f, 0, 0);

    bool _IsDrag = false;
    float DragingTime = 0.0f;
    bool IsDrag
    {
        set
        {
            if (value)
            {
                //  드래그 시간 측정
                StartCoroutine(AccumulateTime());
            }
            else
            {
                //  드래그 시간 정지 (알아서 정지됨)
            }

            _IsDrag = value;
        }
    }

    public GameObject _LoadingObj;

    public GameObject _BackRenderer;
    Color _OriColor;

    public GameObject _StageBtn;
    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    //public ShopPopup _ShopPopup;

    bool _IsEnteredMission = false;

    public float flictimeoir = 0.01f;
    public float velocityori = 0.1f;
    public float lerp = 0.05f;
    public float mul = 1.0f;

    private int _layerMask = -1;

    // Use this for initialization
    void Start ()
    {
        _layerMask = (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Cloud"));

        if (_cameraTRans == null)
            _cameraTRans = _camera.transform;

        _TouchCameraTrans = _TouchCamera.transform;

        _LoadingObj.SetActive(false);

        _OriColor = new Color(_BackRenderer.GetComponent<Renderer>().material.color.r, _BackRenderer.GetComponent<Renderer>().material.color.g, _BackRenderer.GetComponent<Renderer>().material.color.b, _BackRenderer.GetComponent<Renderer>().material.color.a);
        _BackRenderer.GetComponent<Renderer>().material.color = new Color(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);
        _BackRenderer.SetActive(false);

        _Lobbypage = gameObject.GetComponent<LobbyPage>();

        //  라스트 스테이지 포지션으로 이동
        SetCameraPos(UserDataManager.instance.GetUserLastStage());
    }

    void OnEnable()
    {
        if (GameInfoManager.instance._IsIPhoneX)
        {
            if (_cameraTRans != null)
            {
                Vector3 temp_pos = _cameraTRans.localPosition;
                temp_pos.y = 3600.0f;
                _cameraTRans.localPosition = temp_pos;
            }
        }
    }

    void Update()
    {

        if (GameInfoManager.instance._IsActive)
            return;

        if (!_IsEnteredMission)
            touchClick();
    }

    IEnumerator AccumulateTime()
    {
        while (true)
        {
            if (!_IsDrag)
            {
                DragingTime = 0.0f;
                break;
            }

            DragingTime += Time.smoothDeltaTime;

            yield return null;
        }
    }

    public void SetInitPosition(GameObject target)
    {
        if(_cameraTRans == null)
            _cameraTRans = _camera.transform;

        Vector3 temp_cameraTrans = _cameraTRans.position;
        Vector3 temp_carTrans = target.transform.position;

        temp_cameraTrans.z = target.transform.position.z;

        _cameraTRans.position = temp_cameraTrans;
    }
	
	// Update is called once per frame
	void LateUpdate ()
    {
        if (GameInfoManager.instance._IsActive)
            return;

        if (_IsEnteredMission)
            return;

        //if (_ShopPopup._IsActiveShop)
        //    return;

        if (Input.touchCount > 0)
        {
            switch (Input.GetTouch(0).phase)
            {
                case TouchPhase.Began:  //  손가락이 터치를 함
                    {
                        _Velocity = 0.0f;
                    }
                    break;

                case TouchPhase.Canceled:   //  손가락 추적 취소....?
                    {

                    }
                    break;

                case TouchPhase.Ended:  //  손가락이 떨어짐
                    {
                        IsDrag = false;

                        if(_Velocity >= 0.0f)
                        {
                            if(_Velocity >= 200.0f)
                                _Velocity = 200.0f;

                            _Velocity *= velocityori;
                        }
                        else
                        {
                            _Velocity = 0.0f;
                        }

                        if (_StageBtn != null)
                        {
                            _StageBtn.GetComponent<StageBtn>().OffTweenScale();
                            _StageBtn = null;
                        }
                    }
                    break;

                case TouchPhase.Moved:  //  손가락이 스크린에서 움직이고 있음
                    {
                        IsDrag = true;
                        Vector3 temp_pos = _cameraTRans.position;
                        Vector2 temp_v2 = Input.GetTouch(0).deltaPosition * 0.05f;

                        Debug.Log("temp_v2.X : " + temp_v2.x.ToString());

                        if (temp_v2.y >= 0) _IsUp = true;
                        else _IsUp = false;

                        float temp_dist = Vector2.SqrMagnitude(temp_v2);
                        _Velocity = temp_dist / Time.smoothDeltaTime;

                        float temp_pos_x = temp_pos.x - temp_v2.x;
                        float temp_pos_z = temp_pos.z - (temp_v2.y * 0.5f);

                        if (temp_pos_x >= _MaxX)
                            temp_pos_x = _MaxX;
                        if (temp_pos_x <= _MinX)
                            temp_pos_x = _MinX;

                        if (temp_pos_z >= _MaxZ_dis)
                            temp_pos_z = _MaxZ_dis;
                        if (temp_pos_z <= _MinZ_dis)
                            temp_pos_z = _MinZ_dis;

                        _cameraTRans.position = new Vector3(temp_pos_x, temp_pos.y, temp_pos_z);
                    }
                    break;

                case TouchPhase.Stationary: //  터치는 하고 있지만 움직이지 않음
                    {

                    }
                    break;
            }
        }
        else
        {
            if (_Velocity > 0)
            {
                if (_Velocity <= 0)
                    _Velocity = 0.0f;
                else
                    _Velocity = Mathf.Lerp(_Velocity, 0.0f, lerp);

                _Velocity *= mul;

                if (_IsUp)
                    _cameraTRans.Translate(0, 0, -_Velocity, Space.World);
                else
                    _cameraTRans.Translate(0, 0, _Velocity, Space.World);

                //  위아래 한계를 정해줌
                Vector3 temp_Trans = _cameraTRans.position;

                if (temp_Trans.z >= _MaxZ_dis)
                    temp_Trans.z = _MaxZ_dis;
                if (temp_Trans.z <= _MinZ_dis)
                    temp_Trans.z = _MinZ_dis;

                if (temp_Trans.z >= _MaxZ)
                    temp_Trans.z = Mathf.Lerp(temp_Trans.z, _MaxZ, 0.5f);

                if (temp_Trans.z <= _MinZ)
                    temp_Trans.z = Mathf.Lerp(temp_Trans.z, _MinZ, 0.5f);

                _cameraTRans.position = temp_Trans;

                //  x축을 잡아줌
                if (_cameraTRans.position.x != 0)
                {
                    Vector3 temp_pos = _cameraTRans.position;
                    temp_pos.x = Mathf.Lerp(temp_pos.x, 0.0f, 0.1f);
                    _cameraTRans.position = temp_pos;
                }
            }
            else
            {
                if (_cameraTRans.position.z >= _MaxZ)
                {
                    Vector3 temp_pos = _cameraTRans.position;
                    temp_pos.z = Mathf.Lerp(_cameraTRans.position.z, _MaxZ, 0.5f);
                    _cameraTRans.position = temp_pos;
                }

                if (_cameraTRans.position.z <= _MinZ)
                {
                    Vector3 temp_pos = _cameraTRans.position;
                    temp_pos.z = Mathf.Lerp(_cameraTRans.position.z, _MinZ, 0.5f);
                    _cameraTRans.position = temp_pos;
                }

                _cameraTRans.position = _cameraTRans.position;

                //  x축을 잡아줌
                if (_cameraTRans.position.x != 0)
                {
                    Vector3 temp_pos = _cameraTRans.position;
                    temp_pos.x = Mathf.Lerp(temp_pos.x, 0.0f, 0.2f);
                    _cameraTRans.position = temp_pos;
                }
            }
        }
    }

    float temp_prex = 0;
    float temp_postx = 0;
    float temp_prey = 0;
    float temp_posty = 0;

    float temp_disx = 0;
    float temp_disy = 0;

    public void SetCameraPos(int stagenum)
    {
        Vector3 temp_pos = Vector3.one;
        //_cameraTRans.position = temp_pos;
    }

    void touchClick()
    {
        if (Input.GetMouseButtonDown(0) && !_IsDown)
        {
            _IsDown = true;

            RaycastHit uihit;
            Ray uiray = _UICamera.ScreenPointToRay(Input.mousePosition);
            bool result = Physics.Raycast(uiray, out uihit, Mathf.Infinity, _layerMask);

            if (result)
                return;

            RaycastHit hit;
            Ray touchray = _TouchCamera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(touchray, out hit);

            if (hit.collider == null)
                return;

            if (hit.collider.gameObject.CompareTag("StageBtn"))
            {
                hit.collider.gameObject.GetComponent<StageBtn>().OnTweenScale();
                _StageBtn = hit.collider.gameObject;
                _PreMousePos = Input.mousePosition;
            }
        }

        if (Input.GetMouseButtonUp(0) && _IsDown)
        {
            _IsDown = false;
            RaycastHit hit;
            Ray touchray = _TouchCamera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(touchray, out hit);

            if (hit.collider == null)
            {
                if (_StageBtn != null)
                {
                    _StageBtn.GetComponent<StageBtn>().OffTweenScale();
                    _StageBtn = null;
                }

                return;
            }

            if (hit.collider.gameObject.CompareTag("StageBtn"))
            {
                if (DragingTime >= 0.5f && _IsDrag)
                    return;

                //if (!GameInfoManager.instance._IsOnline)
                //{
                //    NoticePopup.instance._NetworkType = NoticePopup.NETCHECK_TYPE.STAGELOBBY;
                //    NoticePopup.instance.NetworkChecker = "Please check your network connection.";

                //    if (_StageBtn != null)
                //    {
                //        _StageBtn.GetComponent<StageBtn>().OffTweenScale();
                //        _StageBtn = null;
                //    }

                //    return;
                //}
                //else
                {
                    _PostMousePos = Input.mousePosition;

                    temp_prex = _PreMousePos.x;
                    temp_postx = _PostMousePos.x;
                    temp_prey = _PreMousePos.y;
                    temp_posty = _PostMousePos.y;

                    temp_disx = Mathf.Abs(temp_postx - temp_prex);
                    temp_disy = Mathf.Abs(temp_posty - temp_prey);

                    if (temp_disx <= 5 || temp_disy <= 5)
                    {
#if UNITY_EDITOR
                        bool stageIsLocked = false;
#else
                        bool stageIsLocked = hit.collider.gameObject.GetComponent<StageBtn>()._mStageNum > UserDataManager.instance._UserInfo._LastStage + 1;
#endif
                        if (stageIsLocked)
                        {
                            GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 714);
                            GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 714);

                            _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

                            //  팝업 보여줘야 함
                            if (_ToastPopup.activeSelf)
                            {
                                _ToastPopup.SetActive(false);
                                _ToastPopup.SetActive(true);
                            }
                            else
                                _ToastPopup.SetActive(true);

                            Debug.Log("Not ready!! becauser prestage is not cleared");

                            if (_StageBtn != null)
                            {
                                _StageBtn.GetComponent<StageBtn>().OffTweenScale();
                                _StageBtn = null;
                            }

                            return;
                        }






                        //  위에가 진짜긴 함


                        ////  이거 오브젝트랑 같이 지워야 함

                        ////  이전 스테이지를 깨지 않았다면 플레이가 불가능함
                        //if (hit.collider.gameObject.GetComponent<StageBtn>()._mStageNum > UserDataManager.instance._UserInfo._LastStage + 1)
                        //{
                        //    //  팝업 보여줘야 함
                        //    gameObject.GetComponent<LobbyPage>()._StagePopup.SetActive(true);

                        //    Debug.Log("Not ready!! becauser prestage is not cleared");
                        //    return;
                        //}

                        AndroidEscape.instance.CState = CurrentState.NONE;  //  백버튼 막기

                        if (_StageBtn != null)
                            _StageBtn = null;

                        if (hit.collider.gameObject.GetComponent<StageBtn>()._mStageNum == 1)
                            _MileObj.localPosition = temp_pos;

                        _IsEnteredMission = true;
                        GameInfoManager.instance._IsPause = true;
                        _StageCarWalker.OnStartMovingCar(hit.collider.gameObject.GetComponent<StageBtn>()._mStageNum);  //  차량 연출
                        StartCoroutine(FadeBackAlpha(hit.collider.gameObject.GetComponent<StageBtn>()._mStageNum)); // 배경 페이드 변경
                        StartCoroutine(ComeToCamera_WithNum(hit.collider.gameObject));  //   숫자 오브젝트 연출
                        gameObject.GetComponent<LobbyPage>().SetLoadingTipText();    //  로딩 팁 결정

                        hit.collider.gameObject.GetComponent<StageBtn>().OnStartingAnimation();
                    }
                    else
                    {
                        if (_StageBtn != null)
                        {
                            _StageBtn.GetComponent<StageBtn>().OffTweenScale();
                            _StageBtn = null;
                        }
                    }
                }
            }
        }
    }

    public void StartStage(int _mStageNum)
    {
        GameInfoManager.instance._GameMode = GameMode.STAGE;

        switch (GameInfoManager.instance._GameMode)
        {
            case GameMode.NONE:
                {

                }
                break;

            case GameMode.INFINITY:
                {
                    //  Start Game
                    GameInfoManager.instance._mCurStage = _mStageNum;
                    GameInfoManager.instance._TempUserInfo = new StageClearedUserInfo();
                    GameInfoManager.instance._TempUserInfo._IsSaved = false;
                    //Application.LoadLevelAsync("Loading");
                    StartCoroutine("StartGame");
                }
                break;

            case GameMode.MULTIPLAY:
                {
                    GameInfoManager.instance._TempMultiUserInfo = new MultiUserInfo();
                }
                break;

            case GameMode.STAGE:
                {
                    //  Start Game
                    GameInfoManager.instance._mCurStage = _mStageNum;
                    GameInfoManager.instance._TempUserInfo = new StageClearedUserInfo();
                    GameInfoManager.instance._TempUserInfo._IsSaved = false;
                    //Application.LoadLevelAsync("Loading");
                    StartCoroutine("StartGame");
                }
                break;
        }
    }

    //IEnumerator ComeToCamera(GameObject obj, int _mStageNum)
    //{
    //    Transform temp_objTrans = obj.transform;
    //    Vector3 temp_pos = new Vector3();
    //    Vector3 temp_goal = _TouchCameraTrans.position;
    //    temp_goal.y -= 10.0f;
    //    temp_goal.z += 2.0f;
    //    float temp_Time = 0.0f;

    //    Quaternion temp_quat = Quaternion.Euler(33, 0, 0);
    //    Quaternion temp_objquat = temp_objTrans.rotation;
    //    Quaternion temp_rotation = Quaternion.identity;

    //    float temp_scale = 1.0f;
    //    Vector3 temp_scalev = Vector3.one;

    //    _BackRenderer.SetActive(true);
    //    Vector4 _temp_v4 = new Vector4(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);

    //    _LoadingObj.SetActive(true);

    //    while (true)
    //    {
    //        temp_Time += Time.smoothDeltaTime;

    //        temp_pos.x = Mathf.Lerp(temp_objTrans.position.x, temp_goal.x, 0.05f);
    //        temp_pos.y = Mathf.Lerp(temp_objTrans.position.y, temp_goal.y, 0.05f);
    //        temp_pos.z = Mathf.Lerp(temp_objTrans.position.z, temp_goal.z, 0.05f);

    //        temp_scale = Mathf.Lerp(temp_scale, 2.0f, 0.05f);

    //        temp_objTrans.position = temp_pos;
    //        temp_objTrans.rotation = temp_quat;

    //        temp_scalev.x = temp_scale;
    //        temp_scalev.y = temp_scale;
    //        temp_scalev.z = temp_scale;

    //        temp_objTrans.localScale = temp_scalev;

    //        _temp_v4.w += Time.smoothDeltaTime * 1.5f;
    //        _BackRenderer.GetComponent<Renderer>().material.color = _temp_v4;

    //        _LoadingObj.GetComponent<UIPanel>().alpha += Time.smoothDeltaTime * 1.5f;

    //        if (temp_Time >= 1.0f)
    //        {
    //            //BGMCLIP temp_clip = (BGMCLIP)Random.Range(1, SoundManager.instance._arrAudioClip.Length);
    //            //SoundManager.instance.PlayBGM(temp_clip);

    //            StartStage(_mStageNum);
                
    //            break;
    //        }

    //        yield return null;
    //    }
    //}

    IEnumerator ComeToCamera_WithNum(GameObject obj)
    {
        //  그림자 생성
        for (int i = 0; i < obj.GetComponent<StageBtn>()._mMeshrenderer.Count; i++)
            obj.GetComponent<StageBtn>()._mMeshrenderer[i].gameObject.SetActive(true);

        Transform temp_objTrans = obj.transform;
        Vector3 temp_pos = new Vector3();
        Vector3 temp_goal = _TouchCameraTrans.position;
        temp_goal.y -= 10.0f;
        temp_goal.z += 3.0f;
        float temp_Time = 0.0f;

        Quaternion temp_quat = Quaternion.Euler(33, 0, 0);
        Quaternion temp_rotation = Quaternion.identity;

        float temp_scale = 2.0f;
        Vector3 temp_scalev = Vector3.one;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            temp_pos.x = Mathf.Lerp(temp_objTrans.position.x, temp_goal.x, 0.5f * temp_Time);
            temp_pos.y = Mathf.Lerp(temp_objTrans.position.y, temp_goal.y, 0.5f * temp_Time);
            temp_pos.z = Mathf.Lerp(temp_objTrans.position.z, temp_goal.z, 0.5f * temp_Time);

            temp_scale = Mathf.Lerp(temp_scale, 2.0f, 0.05f * temp_Time);

            temp_objTrans.position = temp_pos;
            temp_objTrans.rotation = temp_quat;

            temp_scalev.x = temp_scale;
            temp_scalev.y = temp_scale;
            temp_scalev.z = temp_scale;

            temp_objTrans.localScale = temp_scalev;

            if (temp_Time >= 1.0f)
                break;

            yield return null;
        }
    }

    IEnumerator FadeBackAlpha(int _mStageNum)
    {
        if (_mStageNum != 1)
            _Lobbypage._Text_s.SetActive(true);
        else
            _Lobbypage._Text_s.SetActive(false);

        float temp_Time = 0.0f;

        _BackRenderer.SetActive(true);
        Vector4 _temp_v4 = new Vector4(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);

        _LoadingObj.SetActive(true);

        _Lobbypage._PrevBtn.GetComponent<BoxCollider>().enabled = false;
        _Lobbypage._OptionBtn.GetComponent<BoxCollider>().enabled = false;

        yield return new WaitForSeconds(0.3f);

        float temp_offset = 2.0f;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            _temp_v4.w += Time.smoothDeltaTime * temp_offset;
            _BackRenderer.GetComponent<Renderer>().material.color = _temp_v4;
            _LoadingObj.GetComponent<UIPanel>().alpha += Time.smoothDeltaTime * temp_offset;

            _Lobbypage._PrevBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            _Lobbypage._OptionBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            //_Lobbypage._ShopBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            _Lobbypage._ShopBtn.alpha -= Time.smoothDeltaTime * temp_offset;

            if (temp_Time >= 0.5f)
            {
                if (!UserDataManager.instance._UserInfo._IsNoADs)   //  광고 제거 구매하지 않음
                {
                    if (NetworkManager.instance.CheckNetwork())
                    {
                        if (GameInfoManager.instance.ShowADsCount())
                        {
                            //  플레이 횟수 광고
                            //UnityADsHelper.instance.ShowSkipedAd(UnityADsHelper.ADsTYPE.PLAYCNT);
                            //ADsManager.instance.ShowPlayCountAds(ADsManager.ADsTYPE.PLAYCNT);
                            UserDataManager.instance._UserInfo._ADsCount = 0;
                            LocalDatabase.instance.SetUserData();
                        }
                        else
                        {
                            UserDataManager.instance._UserInfo._ADsCount++;
                            LocalDatabase.instance.SetUserData();
                        }
                    }
                    else
                    {

                    }
                }
                //  게임 시작!
                StartStage(_mStageNum);

                break;
            }

            yield return null;
        }
    }

    public UISprite slider;
    public UILabel _text;
    WaitForSeconds _wait = new WaitForSeconds(1.0f);

    IEnumerator StartGame()
    {
        slider.fillAmount = 0.0f;
        _text.text = string.Format("0%");

        yield return _wait;

        if (GameInfoManager.instance._mCurStage == 1)
        {
            if (LocalDatabase.instance._IsOnTutorialBasic == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialBasic = 2;
                //Application.LoadLevelAdditive("TutorialBasic");
                SceneManager.LoadScene("TutorialBasic", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else if (GameInfoManager.instance._mCurStage == 5)
        {
            if (LocalDatabase.instance._IsOnTutorialSkill == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialSkill = 2;
                //Application.LoadLevelAdditive("TutorialSkill");
                SceneManager.LoadScene("TutorialSkill", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else if (GameInfoManager.instance._mCurStage == 10)
        {
            if (LocalDatabase.instance._IsOnTutorialRestore == 1)
            {
                GameInfoManager.instance._IsShowTutorial = true;
                LocalDatabase.instance.IsOnTutorialRestore = 2;
                //Application.LoadLevelAdditive("TutorialRestore");
                SceneManager.LoadScene("TutorialRestore", LoadSceneMode.Additive);
            }
            else
                GameInfoManager.instance._IsTutorialShow = true;
        }
        else
            GameInfoManager.instance._IsTutorialShow = true;

        while (true)
        {
            if (GameInfoManager.instance._IsTutorialShow)
            {
                GameInfoManager.instance._IsTutorialShow = false;
                break;
            }

            yield return null;
        }

        //if (!GameInfoManager.instance._IsShowTutorial)
        //{
        //    GameInfoManager.instance._IsShowTutorial = true;

        //    if (GameInfoManager.instance._mCurStage == 1)
        //    {
        //        if (LocalDatabase.instance.IsOnTutorialBasic == 1)
        //        {
        //            LocalDatabase.instance.SetTutorialBasic(false);
        //            Application.LoadLevelAdditive("TutorialBasic");
        //        }
        //    }
        //    else if (GameInfoManager.instance._mCurStage == 5)
        //    {
        //        if (LocalDatabase.instance.IsOnTutorialSkill == 1)
        //        {
        //            LocalDatabase.instance.SetTutorialSkill(false);
        //            Application.LoadLevelAdditive("TutorialSkill");
        //        }
        //    }
        //    else if (GameInfoManager.instance._mCurStage == 11)
        //    {
        //        if (LocalDatabase.instance.IsOnTutorialRestore == 1)
        //        {
        //            LocalDatabase.instance.SetTutorialRestore(false);
        //            Application.LoadLevelAdditive("TutorialRestore");
        //        }
        //    }
        //    else
        //        _IsTutorialShow = true;

        //    while (true)
        //    {
        //        if (_IsTutorialShow)
        //            break;

        //        yield return null;
        //    }
        //}

        //if (GameInfoManager.instance._mCurStage == 1)
        //{
        //    Application.LoadLevelAdditive("Tutorial");

        //    while (true)
        //    {
        //        if (_IsTutorialShow)
        //            break;

        //        yield return null;
        //    }
        //}

        AsyncOperation async = SceneManager.LoadSceneAsync("NewInGame");
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            float temp_progress = async.progress;

            slider.fillAmount = temp_progress;
            int temp_persent = (int)(temp_progress * 100);
            _text.text = string.Format("{0}%", temp_persent.ToString());

            if (temp_progress == 0.9f)
            {
                slider.fillAmount = 1.0f;
                _text.text = "100%";
                async.allowSceneActivation = true;

                yield return new WaitForSeconds(5.0f);
            }

            yield return true;
        }
    }
}

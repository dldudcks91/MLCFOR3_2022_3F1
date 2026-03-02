using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LobbyCamera : MonoBehaviour
{
    public GameObject _camera;
    Transform _cameraTRans;
    public Camera _TouchCamera;
    public Camera _UICamera;
    Transform _TouchCameraTrans;

    InfinitePage _Infipage;
    MultiLobby _MultiLobby;
    public GameObject _LoadingObj;
    public SplineWalker _StageCarWalker;

    float _Velocity = 0.0f;
    bool _IsUp = false;

    //  맵의 최대최소 X,Y의 값

    float _MaxX = 0.8f;
    float _MinX = -0.8f;

    float _MaxZ = -275.0f;
    float _MinZ = -275.0f;

    float _MaxZ_dis = -273.6f;
    float _MinZ_dis = -276.4f;

    Vector3 _PostMousePos;
    bool _IsDown = false;

    //public GameObject _LoadingObj;

    public GameObject _BackRenderer;
    Color _OriColor;

    bool _IsEnteredMission = false;

    public float flictimeoir = 0.01f;
    public float velocityori = 0.1f;
    public float lerp = 0.05f;
    public float mul = 1.0f;

    private int _layerMask = -1;

    public Transform _Temp_UI;

    //  무한모드
    public TweenScale _InfiBtnTweenScale;
    public GameObject _InfiLogoObj;

    //  VS모드
    public TweenScale _VSSearchBtnTweenScale;
    public GameObject _VSLogoObj;
    public Texture _SearchTex;
    public Texture _CancelTex;
    public Renderer _BtnSearchRenderer;
    public UISprite _ButtonSprite;
    public bool _IsSearching = false;
    public UILabel _MulBtnTxt;
    public BoxCollider _MulBtn;

    // Use this for initialization
    void Start()
    {
        _layerMask = (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Cloud"));

        if (_cameraTRans == null)
            _cameraTRans = _camera.transform;

        _TouchCameraTrans = _TouchCamera.transform;

        _LoadingObj.SetActive(false);

        _OriColor = new Color(_BackRenderer.GetComponent<Renderer>().material.color.r, _BackRenderer.GetComponent<Renderer>().material.color.g, _BackRenderer.GetComponent<Renderer>().material.color.b, _BackRenderer.GetComponent<Renderer>().material.color.a);
        _BackRenderer.GetComponent<Renderer>().material.color = new Color(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);
        _BackRenderer.SetActive(false);

        _Infipage = gameObject.GetComponent<InfinitePage>();
        _MultiLobby = gameObject.GetComponent<MultiLobby>();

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

    public void SetInitPosition(GameObject target)
    {
        if (_cameraTRans == null)
            _cameraTRans = _camera.transform;

        Vector3 temp_cameraTrans = _cameraTRans.position;
        Vector3 temp_carTrans = target.transform.position;

        temp_cameraTrans.z = target.transform.position.z;

        _cameraTRans.position = temp_cameraTrans;
    }

    // Update is called once per frame
    void LateUpdate()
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
                        if (_Velocity >= 0.0f)
                        {
                            if (_Velocity >= 200.0f)
                                _Velocity = 200.0f;

                            _Velocity *= velocityori;
                        }
                        else
                        {
                            _Velocity = 0.0f;
                        }
                    }
                    break;

                case TouchPhase.Moved:  //  손가락이 스크린에서 움직이고 있음
                    {
                        Vector3 temp_pos = _cameraTRans.position;
                        Vector2 temp_v2 = Input.GetTouch(0).deltaPosition * 0.05f;

                        if (temp_v2.y >= 0) _IsUp = true;
                        else _IsUp = false;

                        float temp_dist = Vector2.SqrMagnitude(temp_v2);
                        _Velocity = temp_dist / Time.smoothDeltaTime;

                        float temp_pos_x = temp_pos.x - temp_v2.x;
                        float temp_pos_z = temp_pos.z - (temp_v2.y * 1.5f);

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
            }
        }

        if (Input.GetMouseButtonUp(0) && _IsDown)
        {
            _IsDown = false;
            RaycastHit hit;
            Ray touchray = _TouchCamera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(touchray, out hit);

            if (hit.collider == null)
                return;

            if (hit.collider.gameObject.CompareTag("InfiStartBtn"))
            {
#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_STARTCAR);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_STARTCAR);
#endif

                _IsEnteredMission = true;

                AndroidEscape.instance.CState = CurrentState.NONE;  //  백버튼 막기

                //  스타트 버튼 애니메이션
                InfiBtnAnimation();

                //  로딩 
                _Infipage.SetLoadingTipText();    //  로딩 팁 결정

                //  INFI가 올라옴
                StartCoroutine(ComeToCamera_WithNum(_InfiLogoObj));  //   숫자 오브젝트 연출

                //  페이드 아웃
                StartCoroutine(FadeBackAlpha()); // 배경 페이드 변경

                ////   게임 시작
                _InfiLogoObj.GetComponent<TitleObj>().OnStartingAnimation(); //  그림자
            }

            if (hit.collider.gameObject.CompareTag("VSSearchBtn"))
            {
                //  스타트 버튼 애니메이션
                VSSearchBtnAnimation();
                if (!NetworkManager.instance.CheckNetwork())
                    ShowToastPopup();       //  토스트
                else
                {
                    if (_IsSearching)   //  서치 취소
                    {
                        _IsSearching = false;
                        _MulBtnTxt.alpha = 1.0f;
                        //_ButtonSprite.alpha = 1.0f;
                        _BtnSearchRenderer.material.SetTexture("_MainTex", _SearchTex);

                        GameDataManager.instance.SetTextLanguage(_MulBtnTxt, 8);

                        //_ButtonSprite.spriteName = "txt_search";
                        MultiLobby.instance.StopMatching();

                        VSSearchBtnAnimation();
                    }
                    else    //  서치 시작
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
                                //else
                                //    GameInfoManager.instance._ADsCount++;
                            }
                        }

                        _IsSearching = true;
                        //  취소도 구현해야 함

                        //  버튼 효과
                        _BtnSearchRenderer.material.SetTexture("_MainTex", _CancelTex);
                        //_ButtonSprite.spriteName = "txt_start";

                        GameDataManager.instance.SetTextLanguage(_MulBtnTxt, 503);


                        _MultiLobby.MatchMakingInit();

                        //VSGameStart();
                    }
                }
            }
        }
    }

    public void SearchDone()
    {
        _IsEnteredMission = true;
        //_ButtonSprite.alpha = 0.2f;
        _MulBtnTxt.alpha = 0.2f;

        //  버튼 클릭 못하게
        _MulBtn.enabled = false;
        //_ButtonSprite.gameObject.GetComponent<BoxCollider>().enabled = false;
    }

    public void VSGameStart()
    {
        //  로딩 
        _MultiLobby.SetLoadingTipText();    //  로딩 팁 결정
        //  INFI가 올라옴
        StartCoroutine(ComeToCamera_WithNumForVS(_VSLogoObj));  //   숫자 오브젝트 연출
        //  페이드 아웃
        StartCoroutine(FadeBackAlphaForVS()); // 배경 페이드 변경
        //   서치 시작
        _VSLogoObj.GetComponent<TitleObj>().OnStartingAnimation(); //  그림자
    }

    public void InfiBtnAnimation()
    {
        _InfiBtnTweenScale.ResetToBeginning();
        _InfiBtnTweenScale.enabled = true;
    }

    public void VSSearchBtnAnimation()
    {
        _VSSearchBtnTweenScale.ResetToBeginning();
        _VSSearchBtnTweenScale.enabled = true;
    }

    public void InfinityPlayStart()
    {
        _Infipage.StartInfinity();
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

    IEnumerator ComeToCamera_WithNum(GameObject obj)
    {
        //  그림자 생성
        for (int i = 0; i < obj.GetComponent<TitleObj>()._mMeshrenderer.Count; i++)
            obj.GetComponent<TitleObj>()._mMeshrenderer[i].gameObject.SetActive(true);

        Transform temp_objTrans = obj.transform;
        Vector3 temp_pos = new Vector3();
        Vector3 temp_goal = _TouchCameraTrans.position;
        temp_goal.y -= 10.0f;
        temp_goal.z += 5.0f;
        float temp_Time = 0.0f;

        Quaternion temp_quat = Quaternion.Euler(33, 0, 0);
        Quaternion temp_rotation = Quaternion.identity;

        float temp_scale = 1.0f;
        Vector3 temp_scalev = Vector3.one;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            temp_pos.x = Mathf.Lerp(temp_objTrans.position.x, temp_goal.x, 0.4f * temp_Time);
            temp_pos.y = Mathf.Lerp(temp_objTrans.position.y, temp_goal.y, 0.4f * temp_Time);
            temp_pos.z = Mathf.Lerp(temp_objTrans.position.z, temp_goal.z, 0.4f * temp_Time);

            temp_scale = Mathf.Lerp(temp_scale, 0.55f, 0.4f * temp_Time);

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

    IEnumerator ComeToCamera_WithNumForVS(GameObject obj)
    {
        //  그림자 생성
        for (int i = 0; i < obj.GetComponent<TitleObj>()._mMeshrenderer.Count; i++)
            obj.GetComponent<TitleObj>()._mMeshrenderer[i].gameObject.SetActive(true);

        Transform temp_objTrans = obj.transform;
        Vector3 temp_pos = new Vector3();
        Vector3 temp_goal = _TouchCameraTrans.position;
        temp_goal.y -= 10.0f;
        temp_goal.z += 4.0f;
        float temp_Time = 0.0f;

        Quaternion temp_quat = Quaternion.Euler(33, 0, 0);
        Quaternion temp_rotation = Quaternion.identity;

        float temp_scale = 1.0f;
        Vector3 temp_scalev = Vector3.one;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            temp_pos.x = Mathf.Lerp(temp_objTrans.position.x, temp_goal.x, 0.4f * temp_Time);
            temp_pos.y = Mathf.Lerp(temp_objTrans.position.y, temp_goal.y, 0.4f * temp_Time);
            temp_pos.z = Mathf.Lerp(temp_objTrans.position.z, temp_goal.z, 0.4f * temp_Time);

            temp_scale = Mathf.Lerp(temp_scale, 0.9f, 0.4f * temp_Time);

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

    IEnumerator FadeBackAlphaForVS()
    {
        float temp_Time = 0.0f;

        _BackRenderer.SetActive(true);
        Vector4 _temp_v4 = new Vector4(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);

        _LoadingObj.SetActive(true);

        _MultiLobby._PrevBtn.GetComponent<BoxCollider>().enabled = false;
        _MultiLobby._OptionBtn.GetComponent<BoxCollider>().enabled = false;

        yield return new WaitForSeconds(0.3f);

        float temp_offset = 2.0f;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            _temp_v4.w += Time.smoothDeltaTime * temp_offset;
            _BackRenderer.GetComponent<Renderer>().material.color = _temp_v4;
            _LoadingObj.GetComponent<UIPanel>().alpha += Time.smoothDeltaTime * temp_offset;

            _MultiLobby._PrevBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            _MultiLobby._OptionBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            //_Lobbypage._ShopBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;

            _MultiLobby._player1info.alpha -= Time.smoothDeltaTime * temp_offset;
            _MultiLobby._player2info.alpha -= Time.smoothDeltaTime * temp_offset;

            _MultiLobby._ShopBtn.alpha -= Time.smoothDeltaTime * temp_offset;

            if (temp_Time >= 0.5f)
            {
                //  게임 시작!
                _MultiLobby.StartVS();
                break;
            }

            yield return null;
        }
    }

    IEnumerator FadeBackAlpha()
    {
        float temp_Time = 0.0f;

        _BackRenderer.SetActive(true);
        Vector4 _temp_v4 = new Vector4(_OriColor.r, _OriColor.g, _OriColor.b, 0.0f);

        _LoadingObj.SetActive(true);

        _Infipage._PrevBtn.GetComponent<BoxCollider>().enabled = false;
        _Infipage._OptionBtn.GetComponent<BoxCollider>().enabled = false;

        yield return new WaitForSeconds(0.3f);

        float temp_offset = 2.0f;

        while (true)
        {
            temp_Time += Time.smoothDeltaTime;

            _temp_v4.w += Time.smoothDeltaTime * temp_offset;
            _BackRenderer.GetComponent<Renderer>().material.color = _temp_v4;
            _LoadingObj.GetComponent<UIPanel>().alpha += Time.smoothDeltaTime * temp_offset;

            _Infipage._PrevBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            _Infipage._OptionBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            //_Lobbypage._ShopBtn.GetComponent<UISprite>().alpha -= Time.smoothDeltaTime * temp_offset;
            _Infipage._InfiInfo.alpha -= Time.smoothDeltaTime * temp_offset;
            _Infipage._ShopBtn.alpha -= Time.smoothDeltaTime * temp_offset;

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
                //StartStage(_mStageNum);

                _Infipage.StartInfinity();

                break;
            }

            yield return null;
        }
    }

    public UISprite slider;
    public UILabel _text;
    WaitForSeconds _wait = new WaitForSeconds(1.0f);

    public bool _IsTutorialShow = false;
    IEnumerator StartGame()
    {
        slider.fillAmount = 0.0f;
        _text.text = string.Format("0%");

        yield return _wait;

        //  이거 진땡
        //if (!GameInfoManager.instance._IsShowTutorial)
        //{
        //    GameInfoManager.instance._IsShowTutorial = true;

        //    Application.LoadLevelAdditive("Tutorial");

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

    public void CancelSeach()
    {
        _IsSearching = false;
        _MulBtnTxt.alpha = 1.0f;
        //_ButtonSprite.alpha = 1.0f;
        _BtnSearchRenderer.material.SetTexture("_MainTex", _SearchTex);
        _MulBtnTxt.text = "SEARCH";
        //_ButtonSprite.spriteName = "txt_search";
        MultiLobby.instance.StopMatching();
    }

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void ShowToastPopup()
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 723);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 723);

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

        //  팝업 보여줘야 함
        if (_ToastPopup.activeSelf)
        {
            _ToastPopup.SetActive(false);
            _ToastPopup.SetActive(true);
        }
        else
            _ToastPopup.SetActive(true);
    }
}

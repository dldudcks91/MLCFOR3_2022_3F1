using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SplineWalker : MonoBehaviour {

	public BezierSpline spline;
	public float duration;
	public bool lookForward;
	public SplineWalkerMode mode;

	public float progress = 0.0f;
	public bool goingForward = true;
    public bool _IsStop = false;

    public int _CurStageNum = 0;
    public int _GoalStageNum = 0;

    //float _TotalMovingDis = 0.0f;
    float _StopProgress = 0.0f;     //  자동차가 순간이동을 하는 위치값

    public int _CurStage = 1;   //  현재 자동차가 위치한 스테이지의 넘버값
    public int _GoalStage = 0;  //  자동차가 가려고 하는 스테이지의 넘버값

    public float temp_inta = 0;
    float temp_time = 0.0f;

    float _Curdu = 0.0f;
    //float _CurProgress = 0.0f;
    //float _MovingProgress = 0.0f;

    float _NewDu = 0.0f;
    //int cnt = 30;

    public bool _IsMainCar = false;

    public CameraMoving _stagecamera;

    void OnEnable()
    {
        Init();
    }

    void Start()
    {
        Init();
    }

    public void Init()
    {
        if (_IsMainCar)
            progress = 0.6f;
        else
        {
            //  현재 플레이어가 마지막으로 클리어한 스테이지의 위치로 워프
            _CurStage = UserDataManager.instance.GetUserLastStage();
            //_CurStage = 59;
            //_CurStage = 1;

            float temp_goalprogress = GameDataManager.instance._StageMapPosData[_CurStage]._progressvalue;    //  마지막으로 클리어한 스테이지의 위치값
            progress = temp_goalprogress;   //  자동차의 위치를 스무스한 값으로 변경이 시작될 프로그래스 값으로 변경해줌

            //  정지
            _IsStop = true;

            //  자동차 정면 보기
            Vector3 position = spline.GetPoint(progress);
            transform.localPosition = position;
            if (lookForward)
                transform.LookAt(position + spline.GetDirection(progress));

            //  SetCamera
            _stagecamera.SetInitPosition(gameObject);
        }
    }

    public void SetStartCarPos(int stagenum)
    {
        float temp_goalprogress = GameDataManager.instance._StageMapPosData[stagenum]._progressvalue;    //  목적지의 프로그래스 값을 불러옴
        progress = temp_goalprogress;
    }

    public void OnStartMovingCar(int stagenum)
    {
        if (_CurStage == stagenum)
            return;

        if (_CurStage < stagenum)
        {
            //  자동차 이동 스타트
            float temp_intaval = 1.0f / 99.0f;  //  한칸의 프로그래스 값
            int temp_intaStageNum = stagenum - _CurStage; //  현재 스테이지의 위치와 이동할 스테이지 위치의 차이

            if (temp_intaStageNum > 3)    //  이동 하려는 거리가 3칸보다 멀리 있을때
            {
                float temp_goalprogress = GameDataManager.instance._StageMapPosData[stagenum]._progressvalue;    //  목적지의 프로그래스 값을 불러옴
                _StopProgress = temp_goalprogress - temp_intaval * 3.0f;    //  목적지에서 스무스한 값으로 변경이 시작될 프로그래스 값

                progress = _StopProgress;   //  자동차의 위치를 스무스한 값으로 변경이 시작될 프로그래스 값으로 변경해줌

                _Curdu = 0.7f / (temp_intaval * 3 * 2.0f);
                _NewDu = _Curdu;
            }
            else    //  그렇지 않을때
            {
                float temp_goalprogress = GameDataManager.instance._StageMapPosData[stagenum]._progressvalue;    //  목적지의 프로그래스 값을 불러옴
                float temp_curprogress = GameDataManager.instance._StageMapPosData[_CurStage]._progressvalue;   //  현재 프로그래스 값을 불러옴
                _StopProgress = temp_goalprogress - temp_curprogress;

                //_Curdu = 0.7f / (temp_intaval * stagenum * 2.0f);
                _Curdu = 0.7f / (_StopProgress * 2.0f);
                _NewDu = _Curdu;
            }

            //  이동 고!
            _IsStop = true;

            StartCoroutine(CarMove());
        }
        else
        {
            //  자동차 이동 스타트
            float temp_intaval = 1.0f / 99.0f;  //  한칸의 프로그래스 값
            int temp_intaStageNum = _CurStage - stagenum; //  현재 스테이지의 위치와 이동할 스테이지 위치의 차이

            if (temp_intaStageNum > 3)    //  이동 하려는 거리가 3칸보다 멀리 있을때
            {
                float temp_goalprogress = GameDataManager.instance._StageMapPosData[stagenum]._progressvalue;    //  목적지의 프로그래스 값을 불러옴
                _StopProgress = temp_goalprogress + temp_intaval * 3.0f;    //  목적지에서 스무스한 값으로 변경이 시작될 프로그래스 값

                progress = _StopProgress;   //  자동차의 위치를 스무스한 값으로 변경이 시작될 프로그래스 값으로 변경해줌

                _Curdu = 0.7f / (temp_intaval * 3 * 2.0f);
                _NewDu = _Curdu;
            }
            else    //  그렇지 않을때
            {
                float temp_goalprogress = GameDataManager.instance._StageMapPosData[stagenum]._progressvalue;    //  목적지의 프로그래스 값을 불러옴
                float temp_curprogress = GameDataManager.instance._StageMapPosData[_CurStage]._progressvalue;   //  현재 프로그래스 값을 불러옴
                _StopProgress = temp_curprogress - temp_goalprogress;

                //_Curdu = 0.7f / (temp_intaval * stagenum * 2.0f);
                _Curdu = 0.7f / (_StopProgress * 2.0f);
                _NewDu = _Curdu;
            }

            //  이동 고!
            _IsStop = true;
            
            //  뒤로
            goingForward = false;
            StartCoroutine(CarMove());
        }
    }

    IEnumerator CarMove()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_STARTCAR);
#elif UNITY_EDITOR || UNITY_IOS
        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_STARTCAR);
#endif

        while (true)
        {
            if (goingForward)
            {
                temp_time += Time.smoothDeltaTime;

                float temp_dura = 1.0f / ((1.0f / _NewDu) - 1.0f / ((0.7f / Time.smoothDeltaTime) * _Curdu));

                if (temp_dura > 0.0f)
                    duration = temp_dura;

                _NewDu = duration;

                if (temp_time >= 0.7f)
                { 
                    _IsStop = true;
                    break;
                }

                progress += Time.smoothDeltaTime / duration;

                if (progress > 1f)
                {
                    if (mode == SplineWalkerMode.Once)
                        progress = 1f;
                    else if (mode == SplineWalkerMode.Loop)
                        progress -= 1f;
                    else
                    {
                        progress = 2f - progress;
                        goingForward = false;
                    }
                }
            }
            else
            {
                temp_time += Time.smoothDeltaTime;

                float temp_dura = 1.0f / ((1.0f / _NewDu) - 1.0f / ((0.7f / Time.smoothDeltaTime) * _Curdu));

                if (temp_dura > 0.0f)
                    duration = temp_dura;

                _NewDu = duration;

                if (temp_time >= 0.7f)
                {
                    _IsStop = true;
                    break;
                }

                progress -= Time.smoothDeltaTime / duration;

                if (progress > 1f)
                {
                    if (mode == SplineWalkerMode.Once)
                        progress = 1f;
                    else if (mode == SplineWalkerMode.Loop)
                        progress -= 1f;
                    else
                    {
                        progress = 2f - progress;
                        goingForward = true;
                    }
                }

                //progress -= Time.deltaTime / duration;
                //if (progress < 0f)
                //{
                //    progress = -progress;
                //    goingForward = true;
                //}
            }

            Vector3 position = spline.GetPoint(progress);
            transform.localPosition = position;
            if (lookForward)
            {
                if (goingForward)
                    transform.LookAt(position + spline.GetDirection(progress));
                else
                    transform.LookAt(-(spline.GetDirection(progress) - position));
            }

            yield return null;
        }
    }

    private void Update()
    {
        if (!_IsMainCar)
            return;

        if (goingForward)
        {
            progress += Time.smoothDeltaTime / duration;

            if (progress > 1f)
            {
                if (mode == SplineWalkerMode.Once)
                    progress = 1f;
                else if (mode == SplineWalkerMode.Loop)
                    progress -= 1f;
                else
                {
                    progress = 2f - progress;
                    goingForward = false;
                }
            }
        }
        else
        {
            progress -= Time.deltaTime / duration;
            if (progress < 0f)
            {
                progress = -progress;
                goingForward = true;
            }
        }

        Vector3 position = spline.GetPoint(progress);
        transform.localPosition = position;
        if (lookForward)
        {
            if (goingForward)
                transform.LookAt(position + spline.GetDirection(progress));
            else
                transform.LookAt(-(spline.GetDirection(progress) - position));
        }
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("StageBlock"))
        {
            _CurStageNum = col.gameObject.GetComponent<StageCollider>()._StageNum;

            if(_CurStageNum == _GoalStageNum)
                _IsStop = true;
        }
    }

    public List<GameObject> _ListAntenna;
    public List<GameObject> _ListBrake;
    public List<GameObject> _ListBumper;
    public List<GameObject> _ListGauge;
    public List<GameObject> _ListMuffler;
    public List<GameObject> _ListSpoiler;

    public GameObject _GaugeObj;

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
}
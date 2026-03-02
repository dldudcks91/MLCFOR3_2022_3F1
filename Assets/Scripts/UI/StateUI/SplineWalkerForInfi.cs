using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SplineWalkerForInfi : MonoBehaviour
{
    public BezierSpline spline;
    public float duration;
    public bool lookForward;
    public SplineWalkerMode mode;
    public float progress = 0.0f;
    public bool goingForward = true;
    public bool _IsStop = false;
    public int _CurStageNum = 0;
    public int _GoalStageNum = 0;
    public int _CurStage = 1;   //  현재 자동차가 위치한 스테이지의 넘버값
    public int _GoalStage = 0;  //  자동차가 가려고 하는 스테이지의 넘버값
    public float temp_inta = 0;
    public bool _IsMainCar = false;
    public CameraMoving _stagecamera;

    void OnEnable() { Init(); }
    void Start() { Init(); }
    public void Init() { progress = 0.6f; }

    private void Update()
    {
        //if (goingForward)
        //{
        //    progress += Time.smoothDeltaTime / duration;

        //    if (progress > 1f)
        //    {
        //        if (mode == SplineWalkerMode.Once)
        //            progress = 1f;
        //        else if (mode == SplineWalkerMode.Loop)
        //            progress -= 1f;
        //        else
        //        {
        //            progress = 2f - progress;
        //            goingForward = false;
        //        }
        //    }
        //}
        //else
        //{
        //    progress -= Time.deltaTime / duration;
        //    if (progress < 0f)
        //    {
        //        progress = -progress;
        //        goingForward = true;
        //    }
        //}

            progress -= Time.deltaTime / duration;
            if (progress < 0f)
            {
                if (mode == SplineWalkerMode.Once)
                    progress -= 1f;
                else if (mode == SplineWalkerMode.Loop)
                    progress = 1f;
                else
                {
                    progress = 2f - progress;
                }
            }

        Vector3 position = spline.GetPoint(progress);
        transform.localPosition = position;
        if (lookForward)
        {
            transform.LookAt(-(spline.GetDirection(progress) - position));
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
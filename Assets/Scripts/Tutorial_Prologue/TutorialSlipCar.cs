using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSlipCar : MonoBehaviour
{
    public GameObject _LeftComboUIPos;
    public GameObject _RightComnboUIPos;

    //WaitForSeconds _wait_010 = new WaitForSeconds(0.1f);
    //float temp_deltaTime = 0;
    Quaternion preRotation = new Quaternion();
    public TweenRotation _mtr;
    protected Transform Trans;

    void Start()
    {
        Trans = GetComponent<Transform>();
        preRotation = Trans.rotation;

        //StartCoroutine(stateSlip());
    }

    //void Update()
    //{
    //    Trans.rotation = preRotation;
    //    temp_deltaTime = Time.smoothDeltaTime;
    //}
    
    public IEnumerator stateSlip()
    {
        //escapeLeft = 0;
        //escapeRight = 0;
        //ResetClickToRecovery = 0.0f;

        while (true)
        {
            //temp_deltaTime = Time.smoothDeltaTime;

            //currentSpeed = maxspeeed * 0.8f;
            //ResetClickToRecovery += temp_deltaTime;

            _mtr.from = new Vector3(-45, 20, 0);
            _mtr.to = new Vector3(-45, -20, 0);
            _mtr.enabled = true;

            //if (ResetClickToRecovery >= 1.0f)
            //{
            //    escapeLeft = 0;
            //    escapeRight = 0;
            //    ResetClickToRecovery = 0.0f;
            //}

            //if (escapeLeft >= CntToRecovery && escapeRight >= CntToRecovery)
            //{
            //    escapeLeft = 0;
            //    escapeRight = 0;

            //    _mtr.enabled = false;
            //    _mtr.ResetToBeginning();

            //    Trans.rotation = preRotation;
            //    ChangeState(AISTATE.DRIVING);
            //    break;
            //}

            yield return null;
        }
    }

    public void StartAnimation()
    {
        _mtr.from = new Vector3(-40, 30, -20);
        _mtr.to = new Vector3(-20, 60, -40);
        _mtr.enabled = true;
    }

    public void ResetCar()
    {
        _mtr.enabled = false;
        _mtr.ResetToBeginning();
        Trans.rotation = preRotation;
    }

    public void ResetPlayer()
    {
        //currentSpeed = 0.1f; //  초기 속도
        //acceleration = 0.1f;  //  가속도
        //maxspeeed = 10.0f;    //  최고 속도
        //friction = 0.3f;   //  감속도

        //escapeLeft = 0;
        //escapeRight = 0;
        //ResetAvoidToRecovery = 0.0f;
        //_mtr.enabled = false;
        //_mtr.ResetToBeginning();

        //IsLeft = false;
        //preLeft = false;
        //IsRight = false;
        //preRight = false;
        //IsClick = false;

        //_IsDie = false;
    }
}

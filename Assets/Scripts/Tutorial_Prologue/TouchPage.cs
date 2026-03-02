using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchPage : MonoBehaviour
{
    public Transform _LeftHandTrans;
    public Transform _RightHandTrans;

    public GameObject _LeftTouchCircle;
    public GameObject _RightTouchCircle;

    public Transform _PlayerTrans;

    Vector3 PlayerPos = new Vector3(0, 0, 4.6f);
    public bool _IsActive = false;
    // Use this for initialization
    void Start()
    {
        Init();
        StartCoroutine(OnTouchTutorial());
    }

    Vector3 _ScaleValue = new Vector3(0.9f, 0.9f, 0);
    //Vector3 temp_Scale = new Vector3();

    float temp_move = 0.0f;
    Vector3 temp_Ppos = new Vector3();

    public void Init()
    {
        _IsActive = true;

        _LeftTouchCircle.SetActive(false);
        _RightTouchCircle.SetActive(false);

        _LeftHandTrans.localScale = Vector3.one;
        _RightHandTrans.localScale = Vector3.one;

        _PlayerTrans.localPosition = PlayerPos;
    }

    public IEnumerator OnTouchTutorial()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            while (true)
            {
                _LeftHandTrans.localScale = _ScaleValue;
                _LeftTouchCircle.SetActive(true);

                temp_move = Time.smoothDeltaTime * 2.0f;

                temp_Ppos = _PlayerTrans.localPosition;
                temp_Ppos.x -= temp_move;
                _PlayerTrans.localPosition = temp_Ppos;

                if (temp_Ppos.x <= -0.25f)
                {
                    _PlayerTrans.localPosition = temp_Ppos;
                    _LeftHandTrans.localScale = Vector3.one;
                    _LeftTouchCircle.SetActive(false);

                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(0.25f);

            while (true)
            {
                _RightHandTrans.localScale = _ScaleValue;
                _RightTouchCircle.SetActive(true);

                temp_move = Time.smoothDeltaTime * 2.0f;

                temp_Ppos = _PlayerTrans.localPosition;
                temp_Ppos.x += temp_move;
                _PlayerTrans.localPosition = temp_Ppos;

                if (temp_Ppos.x >= 0.5f)
                {
                    _PlayerTrans.localPosition = temp_Ppos;
                    _RightHandTrans.localScale = Vector3.one;
                    _RightTouchCircle.SetActive(false);
                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(0.25f);

            while (true)
            {
                _LeftHandTrans.localScale = _ScaleValue;
                _LeftTouchCircle.SetActive(true);

                temp_move = Time.smoothDeltaTime * 2.0f;

                temp_Ppos = _PlayerTrans.localPosition;
                temp_Ppos.x -= temp_move;
                _PlayerTrans.localPosition = temp_Ppos;

                if (temp_Ppos.x <= -0.25f)
                {
                    _PlayerTrans.localPosition = temp_Ppos;
                    _LeftHandTrans.localScale = Vector3.one;
                    _LeftTouchCircle.SetActive(false);

                    break;
                }

                yield return null;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OilPage : MonoBehaviour
{
    public Transform _LeftHandTrans;
    public Transform _RightHandTrans;

    public GameObject _LeftTouchCircle;
    public GameObject _RightTouchCircle;

    public GameObject _OilObj;
    public GameObject _Effect;

    public UISprite _Gauge;
    public bool _IsActive = false;
    // Use this for initialization
    void Start()
    {
        Init();
        StartCoroutine(OnOilTutorial());
    }

    Vector3 _ScaleValue = new Vector3(0.9f, 0.9f, 0);
    //Vector3 temp_Scale = new Vector3();

    float temp_move = 0.0f;
    Vector3 temp_Ppos = new Vector3();

    public void Init()
    {
        _IsActive = true;
        _Gauge.fillAmount = 0.8f;

        _LeftTouchCircle.SetActive(false);
        _RightTouchCircle.SetActive(false);

        _LeftHandTrans.localScale = Vector3.one;
        _RightHandTrans.localScale = Vector3.one;

        _OilObj.SetActive(true);
        _Effect.SetActive(false);
    }

    public IEnumerator OnOilTutorial()
    {
        yield return new WaitForSeconds(1.0f);

        int ClickCnt = 0;
        while (true)
        {
            while (true)
            {
                while (true)
                {
                    _LeftHandTrans.localScale = _ScaleValue;
                    _LeftTouchCircle.SetActive(true);
                    temp_move = Time.smoothDeltaTime * 2.0f;
                    temp_Ppos.x -= temp_move;

                    if (temp_Ppos.x <= -0.25f)
                    {
                        _LeftHandTrans.localScale = Vector3.one;
                        _LeftTouchCircle.SetActive(false);
                        _Gauge.fillAmount -= 0.1f;
                        ClickCnt++;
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
                    temp_Ppos.x += temp_move;

                    if (temp_Ppos.x >= 0.5f)
                    {
                        _RightHandTrans.localScale = Vector3.one;
                        _RightTouchCircle.SetActive(false);
                        _Gauge.fillAmount -= 0.1f;
                        ClickCnt++;
                        break;
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(0.25f);

                if (ClickCnt >= 6)
                    break;
            }

            yield return new WaitForSeconds(0.5f);

            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETOIL);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETOIL);
#endif
            }

            _OilObj.SetActive(false);
            _Effect.SetActive(true);
            ClickCnt = 0;

            while (true)
            {
                _Gauge.fillAmount += Time.smoothDeltaTime;

                if (_Gauge.fillAmount >= 0.8f)
                {
                    _Gauge.fillAmount = 0.8f;
                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(2.0f);

            _OilObj.SetActive(true);
            _Effect.SetActive(false);

            yield return new WaitForSeconds(0.5f);
        }
    }
}

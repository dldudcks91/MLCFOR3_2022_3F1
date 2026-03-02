using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlipPage : MonoBehaviour
{
    public Transform _LeftHandTrans;
    public Transform _RightHandTrans;

    public GameObject _LeftTouchCircle;
    public GameObject _RightTouchCircle;

    public TutorialSlipCar _SlipCar;
    public GameObject _HeyTexture;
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
        _LeftTouchCircle.SetActive(false);
        _RightTouchCircle.SetActive(false);

        _LeftHandTrans.localScale = Vector3.one;
        _RightHandTrans.localScale = Vector3.one;
    }

    public IEnumerator OnOilTutorial()
    {
        yield return new WaitForSeconds(1.0f);

        int ClickCnt = 0;
        while (true)
        {
            _SlipCar.StartAnimation();
            _HeyTexture.SetActive(true);

            if (_IsActive)
            {
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_LONG);
#if !UNITY_EDITOR && UNITY_ANDROID
                SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_HEY);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_HEY);
#endif
            }

            yield return new WaitForSeconds(1.5f);

            while (true)
            {
                while (true)
                {
                    _LeftHandTrans.localScale = _ScaleValue;
                    _LeftTouchCircle.SetActive(true);
                    temp_move = Time.smoothDeltaTime * 2.0f;
                    temp_Ppos.x -= temp_move;

                    if (temp_Ppos.x <= -0.1f)
                    {
                        _LeftHandTrans.localScale = Vector3.one;
                        _LeftTouchCircle.SetActive(false);
                        ClickCnt++;
                        break;
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(0.1f);

                while (true)
                {
                    _RightHandTrans.localScale = _ScaleValue;
                    _RightTouchCircle.SetActive(true);
                    temp_move = Time.smoothDeltaTime * 2.0f;
                    temp_Ppos.x += temp_move;

                    if (temp_Ppos.x >= 0.1f)
                    {
                        _RightHandTrans.localScale = Vector3.one;
                        _RightTouchCircle.SetActive(false);
                        ClickCnt++;
                        break;
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(0.1f);

                if (ClickCnt >= 6)
                    break;
            }

            _HeyTexture.SetActive(false);
            ClickCnt = 0;
            _SlipCar.ResetCar();

            yield return new WaitForSeconds(2.0f);
        }
    }

    public void ResetSlipPage()
    {
        _HeyTexture.SetActive(false);
        _SlipCar.ResetCar();
    }
}

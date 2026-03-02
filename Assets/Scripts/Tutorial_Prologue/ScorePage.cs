using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScorePage : MonoBehaviour
{
    public UISprite _Gauge;
    public List<GameObject> _LItems;
    public List<GameObject> _Effect;

    public Transform _ClearObjTrans;

    float temp_Scale = 0.0f;
    //Vector3 _ClearScale = new Vector3(0, -145.14f, 0);
    Vector3 _ClearScale = new Vector3();
    public bool _IsActive = false;
    void Start()
    {
        Init();
        StartCoroutine(OnScoreTutorial());
    }

    public void Init()
    {
        _IsActive = true;
        _Gauge.fillAmount = 0.0f;

        for (int i = 0; i < _LItems.Count; i++)
        {
            _LItems[i].SetActive(true);
            _LItems[i].GetComponent<TutorialItem>()._IsSet = false;
        }

        for (int i = 0; i < _Effect.Count; i++)
            _Effect[i].SetActive(false);

        _ClearObjTrans.gameObject.SetActive(false);
        _ClearObjTrans.localScale = Vector3.zero;
        temp_Scale = 0.0f;
    }

    public IEnumerator OnScoreTutorial()
    {
        yield return new WaitForSeconds(1.5f);
        bool _IsSet = false;
        while (true)
        {
            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
            }

            _LItems[0].GetComponent<TutorialItem>()._IsSet = true;
            _LItems[0].SetActive(false);
            _Effect[0].SetActive(true);
            _Gauge.fillAmount += 0.2f;

            yield return new WaitForSeconds(0.4f);

            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
            }
            _LItems[1].GetComponent<TutorialItem>()._IsSet = true;
            _LItems[1].SetActive(false);
            _Effect[1].SetActive(true);
            _Gauge.fillAmount += 0.2f;

            yield return new WaitForSeconds(0.4f);

            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
            }
            _LItems[2].GetComponent<TutorialItem>()._IsSet = true;
            _LItems[2].SetActive(false);
            _Effect[2].SetActive(true);
            _Gauge.fillAmount += 0.2f;

            yield return new WaitForSeconds(0.4f);

            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
            }
            _LItems[3].GetComponent<TutorialItem>()._IsSet = true;
            _LItems[3].SetActive(false);
            _Effect[3].SetActive(true);
            _Gauge.fillAmount += 0.2f;

            yield return new WaitForSeconds(0.4f);

            if (_IsActive)
            {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
            }
            _LItems[4].GetComponent<TutorialItem>()._IsSet = true;
            _LItems[4].SetActive(false);
            _Effect[4].SetActive(true);
            _Gauge.fillAmount += 0.2f;

            yield return new WaitForSeconds(0.4f);

            break;
        }

        while (true)
        {
            _ClearObjTrans.gameObject.SetActive(true);

            temp_Scale += Time.smoothDeltaTime * 2.0f;
            _ClearScale.x = temp_Scale;
            _ClearScale.y = temp_Scale;
            _ClearScale.z = 0.0f;

            if (temp_Scale >= 1.0f)
            {
                _ClearScale.x = 1.0f;
                _ClearScale.y = 1.0f;
                _ClearScale.z = 0.0f;

                _ClearObjTrans.localScale = _ClearScale;

                break;
            }

            _ClearObjTrans.localScale = _ClearScale;

            yield return null;
        }

        while (true)
        {
            _ClearObjTrans.gameObject.SetActive(true);

            if (_IsSet)
            {
                temp_Scale -= Time.smoothDeltaTime * 0.25f;
                _ClearScale.x = temp_Scale;
                _ClearScale.y = temp_Scale;
                _ClearScale.z = 0.0f;

                if (temp_Scale <= 0.9f)
                {
                    _ClearScale.x = 0.9f;
                    _ClearScale.y = 0.9f;
                    _ClearScale.z = 0.0f;

                    _IsSet = false;
                }
            }
            else
            {
                temp_Scale += Time.smoothDeltaTime * 0.25f;
                _ClearScale.x = temp_Scale;
                _ClearScale.y = temp_Scale;
                _ClearScale.z = 0.0f;

                if (temp_Scale >= 1.0f)
                {
                    _ClearScale.x = 1.0f;
                    _ClearScale.y = 1.0f;
                    _ClearScale.z = 0.0f;

                    _IsSet = true;
                }
            }

            _ClearObjTrans.localScale = _ClearScale;

            yield return null;
        }
    }
}

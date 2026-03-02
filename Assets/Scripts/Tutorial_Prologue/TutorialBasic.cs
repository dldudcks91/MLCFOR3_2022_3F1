using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialBasic : TutorialBase
{
    public UILabel _PageOneTxt;
    public UILabel _PageTwoTxt;
    public UILabel _PageThreeTxt;

    public override void Start()
    {
        GameDataManager.instance.SetTextLanguage(_PageOneTxt, 200);
        GameDataManager.instance.SetTextLanguage(_PageTwoTxt, 201);
        GameDataManager.instance.SetTextLanguage(_PageThreeTxt, 202);

        if (!_IsPopup)
            StartCoroutine(OnFade());
        else
        {
            //_TLight.gameObject.SetActive(true);
            _IsReady = true;
            _Scroll.SetActive(true);
            _Upper.SetActive(true);
        }

        GameObject temp_obj = GameObject.Find("Lobby");
        if (temp_obj != null)
            _CMoving = temp_obj.GetComponent<CameraMoving>();

        GameObject temp_light = GameObject.Find("StageLight");
        if (temp_light != null)
            _SLight = temp_light.GetComponent<Light>();

        if (_CMoving != null)
        {
            if (_SLight != null)
            {
                _SLight.gameObject.SetActive(false);
                _TLight.gameObject.SetActive(true);
            }
        }
        else
        {
            if (_SLight != null)
                _SLight.gameObject.SetActive(true);
        }

#if ACHIEVEMENT
        //  업적(이제 게임을 시작하지)

        if (!UserDataManager.instance._UserInfo.achievement_achi_01)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
        GPGSManager.instance.UnlockAchievement(GPGSIds.achievement);        
#elif !UNITY_EDITOR && UNITY_IOS
        AGCManager.instance.SetAchievements("startgame");
#elif UNITY_EDITOR

#endif
        }
#endif
    }

    public override IEnumerator OnFade()
    {
        _TLight.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        while (true)
        {
            _FadePanel.alpha += Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha >= 1.0f)
            {
                //MainMenu.instance._EarthLight.SetActive(false);
                _TLight.gameObject.SetActive(true);
                _FadePanel.alpha = 1.0f;
                break;
            }

            yield return null;
        }

        _IsReady = true;
        _Scroll.SetActive(true);
        _Upper.SetActive(true);

        while (true)
        {
            _FadePanel.alpha -= Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha <= 0.0f)
            {
                _FadePanel.alpha = 0.0f;
                break;
            }

            yield return null;
        }

        //_TLight.gameObject.SetActive(true);

        if (_CMoving != null)
            _TLight.intensity = 1.2f;
        else
            _TLight.intensity = 1.0f;
    }

    // Update is called once per frame
    public override void Update()
    {
        if (!_IsReady)
            return;

        if (_PreIndex == -1)
        {
            SetPageCheck(0);
            _PreIndex = 0;
        }
        else
        {
            if (_UICOC.centeredObject != null)
            {
                _CurIndex = _UICOC.centeredObject.GetComponent<TutorialPage>()._Page;

                if (_PreIndex != _CurIndex)
                {
                    SetPageCheck(_CurIndex);
                    _PreIndex = _CurIndex;
                }
            }
        }
    }

    public override void SetPageCheck(int index)
    {
        for (int i = 0; i < _PageCheck.Count; i++)
        {
            if (i == index)
                _PageCheck[i].spriteName = "img_page_sele";
            else
                _PageCheck[i].spriteName = "img_page_nor";
        }

        switch (index)
        {
            case 0:
                {
                    if (_TouchPage.activeSelf)
                    {
                        _TouchPage.GetComponent<TouchPage>().Init();
                        _TouchPage.GetComponent<TouchPage>().StartCoroutine(_TouchPage.GetComponent<TouchPage>().OnTouchTutorial());
                        _ScorePage.GetComponent<ScorePage>().StopAllCoroutines();
                        _OilPage.GetComponent<OilPage>().StopAllCoroutines();
                    }
                }
                break;

            case 1:
                {
                    if (_ScorePage.activeSelf)
                    {
                        _ScorePage.GetComponent<ScorePage>().Init();
                        _ScorePage.GetComponent<ScorePage>().StartCoroutine(_ScorePage.GetComponent<ScorePage>().OnScoreTutorial());
                        _TouchPage.GetComponent<TouchPage>().StopAllCoroutines();
                        _OilPage.GetComponent<OilPage>().StopAllCoroutines();
                    }
                }
                break;

            case 2:
                {
                    if (_OilPage.activeSelf)
                    {
                        _OilPage.GetComponent<OilPage>().Init();
                        _OilPage.GetComponent<OilPage>().StartCoroutine(_OilPage.GetComponent<OilPage>().OnOilTutorial());
                        _TouchPage.GetComponent<TouchPage>().StopAllCoroutines();
                        _ScorePage.GetComponent<ScorePage>().StopAllCoroutines();
                    }
                }
                break;
        }
    }

    public override void CloseTutorial()
    {
        //if (_CMoving != null)
        //{
        //    _SLight.gameObject.SetActive(true);
        //    _CMoving._IsTutorialShow = true;
        //}

        //DestroyImmediate(_RootObject);

        StartCoroutine(OnExit());
    }

    public override IEnumerator OnExit()
    {
        while (true)
        {
            _FadePanel.alpha += Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha >= 1.0f)
            {
                _FadePanel.alpha = 1.0f;
                break;
            }

            yield return null;
        }

        _Scroll.SetActive(false);
        _Upper.SetActive(false);
        _TLight.intensity = 1.0f;

        while (true)
        {
            _FadePanel.alpha -= Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha <= 0.0f)
            {
                if (_CMoving != null)
                {
                    _SLight.gameObject.SetActive(true);
                }

                //MainMenu.instance._EarthLight.SetActive(true);
                _TLight.gameObject.SetActive(false);
                _FadePanel.alpha = 0.0f;
                break;
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.25f);

        //_TLight.gameObject.SetActive(false);


        if (_CMoving != null)
        {
            _SLight.gameObject.SetActive(true);
            
        }
        GameInfoManager.instance._IsTutorialShow = true;
        GameInfoManager.instance._IsShowTutorial = false;
        DestroyImmediate(_RootObject);
    }
}

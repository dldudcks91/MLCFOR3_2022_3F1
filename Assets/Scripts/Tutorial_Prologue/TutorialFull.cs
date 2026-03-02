using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialFull : TutorialBase
{
    public UILabel _PageBoosterTxt;
    public UILabel _PageSlowTxt;
    public UILabel _PageSlipTxt;
    public UILabel _PageOneTxt;
    public UILabel _PageTwoTxt;
    public UILabel _PageThreeTxt;

    public override void Start()
    {
        SoundManager.instance.StopLoopSound();

        GameDataManager.instance.SetTextLanguage(_PageBoosterTxt, 204);
        GameDataManager.instance.SetTextLanguage(_PageSlowTxt, 205);
        GameDataManager.instance.SetTextLanguage(_PageSlipTxt, 203);
        GameDataManager.instance.SetTextLanguage(_PageOneTxt, 200);
        GameDataManager.instance.SetTextLanguage(_PageTwoTxt, 201);
        GameDataManager.instance.SetTextLanguage(_PageThreeTxt, 202);

        if (!_IsPopup)
            StartCoroutine(OnFade());
        else
        {
            _TLight.gameObject.SetActive(true);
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
                _SLight.gameObject.SetActive(false);
        }
        else
        {
            if (_SLight != null)
                _SLight.gameObject.SetActive(true);
        }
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
        _SlowPage.GetComponent<SlowPage>()._IsActive = false;
        _SlipPage.GetComponent<SlipPage>()._IsActive = false;
        _TouchPage.GetComponent<TouchPage>()._IsActive = false;
        _ScorePage.GetComponent<ScorePage>()._IsActive = false;
        _OilPage.GetComponent<OilPage>()._IsActive = false;
        _BoosterPage.GetComponent<BoosterPage>()._IsActive = false;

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
                        _SlipPage.GetComponent<SlipPage>().StopAllCoroutines();
                        _SlipPage.GetComponent<SlipPage>().ResetSlipPage();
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
                        _SlipPage.GetComponent<SlipPage>().StopAllCoroutines();
                        _SlipPage.GetComponent<SlipPage>().ResetSlipPage();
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
                        _SlipPage.GetComponent<SlipPage>().StopAllCoroutines();
                        _SlipPage.GetComponent<SlipPage>().ResetSlipPage();
                    }
                }
                break;

            case 3:
                {
                    if (_SlipPage.activeSelf)
                    {
                        _SlipPage.GetComponent<SlipPage>().Init();
                        _SlipPage.GetComponent<SlipPage>().StartCoroutine(_SlipPage.GetComponent<SlipPage>().OnOilTutorial());
                        _TouchPage.GetComponent<TouchPage>().StopAllCoroutines();
                        _ScorePage.GetComponent<ScorePage>().StopAllCoroutines();
                        _OilPage.GetComponent<OilPage>().StopAllCoroutines();
                    }
                }
                break;

            case 4:
                {
                    if (_BoosterPage.activeSelf)
                    {
                        _BoosterPage.GetComponent<BoosterPage>().Init();
                        _BoosterPage.GetComponent<BoosterPage>().StartCoroutine(_BoosterPage.GetComponent<BoosterPage>().OnBoosterTutorial());
                        _SlipPage.GetComponent<SlipPage>().StopAllCoroutines();
                        _SlipPage.GetComponent<SlipPage>().ResetSlipPage();
                        _TouchPage.GetComponent<TouchPage>().StopAllCoroutines();
                        _ScorePage.GetComponent<ScorePage>().StopAllCoroutines();
                        _OilPage.GetComponent<OilPage>().StopAllCoroutines();
                        _SlowPage.GetComponent<SlowPage>().StopAllCoroutines();
                    }
                }
                break;

            case 5:
                {
                    if (_SlowPage.activeSelf)
                    {
                        _SlowPage.GetComponent<SlowPage>().Init();
                        _SlowPage.GetComponent<SlowPage>().StartCoroutine(_SlowPage.GetComponent<SlowPage>().OnSlowTutorial());
                        _SlipPage.GetComponent<SlipPage>().StopAllCoroutines();
                        _SlipPage.GetComponent<SlipPage>().ResetSlipPage();
                        _TouchPage.GetComponent<TouchPage>().StopAllCoroutines();
                        _ScorePage.GetComponent<ScorePage>().StopAllCoroutines();
                        _OilPage.GetComponent<OilPage>().StopAllCoroutines();
                        _BoosterPage.GetComponent<BoosterPage>().StopAllCoroutines();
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
        //GameInfoManager.instance._IsShowTutorial = false;
        //DestroyImmediate(_RootObject);
    }
}

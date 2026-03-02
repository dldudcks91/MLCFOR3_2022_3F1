using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrologueManager : MonoSingleton<PrologueManager>
{
    public bool _IsPopup = false;

    public List<Transform> _lPageTrans;
    public List<GameObject> _lPageObj;
    public GameObject _BackGround;
    public UIPanel _FadePanel;
    int _PageCnt = -1;
    public GameObject _RootObject;

    public UILabel _DateTxt;
    public UILabel _PageOneTxt;
    public UILabel _PageTwoTxt;
    public UILabel _PageThreeTxt;

    public GameObject _Btn;

    // Use this for initialization
    void Start () {
        init();

        if (!_IsPopup)
            StartCoroutine(OnFade());
        else
        {
            for (int i = 0; i < _lPageObj.Count; i++)
                _lPageObj[i].SetActive(true);

            StartCoroutine(_lPageObj[0].GetComponent<ProloguePage_1>().OnStartAnimation());
        }
    }
	
	//// Update is called once per frame
	//void Update () {
		
	//}

    IEnumerator OnFade()
    {
        //GameInfoManager.instance._IsPause = true;

        //yield return new WaitForSeconds(0.5f);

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

        for (int i = 0; i < _lPageObj.Count; i++)
            _lPageObj[i].SetActive(true);

        if (!_IsPopup)
        {
            _Btn.SetActive(true);
            _BackGround.SetActive(true);
        }

        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            _FadePanel.alpha -= Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha <= 0.0f)
            {
                _FadePanel.alpha = 0.0f;

                StartCoroutine(_lPageObj[0].GetComponent<ProloguePage_1>().OnStartAnimation());
                break;
            }

            yield return null;
        }
    }

    public void init()
    {
        GameDataManager.instance.SetTextLanguageForPrologue(_DateTxt, 303);
        GameDataManager.instance.SetTextLanguageForPrologue(_PageOneTxt, 300);
        GameDataManager.instance.SetTextLanguageForPrologue(_PageTwoTxt, 301);
        GameDataManager.instance.SetTextLanguageForPrologue(_PageThreeTxt, 302);

        //_lPageTrans[0].localPosition = new Vector3(0, 0, 0);
        //_lPageTrans[1].localPosition = new Vector3(720, 0, 0);
        //_lPageTrans[2].localPosition = new Vector3(1440, 0, 0);
        _lPageTrans[0].localPosition = new Vector3(0, 0, 0);
        _lPageTrans[1].localPosition = new Vector3(780, 0, 0);
        _lPageTrans[2].localPosition = new Vector3(1560, 0, 0);

        for (int i = 0; i < _lPageObj.Count; i++)
            _lPageObj[i].SetActive(false);

        if (!_IsPopup)
            _BackGround.SetActive(false);
    }

    Vector3 temp_pos1 = new Vector3();
    Vector3 temp_pos2 = new Vector3();
    Vector3 temp_pos3 = new Vector3();

    float temp_x = 0.0f;
    float temp_sum = 0.0f;

    public void NextPage()
    {
        StartCoroutine(OnNextPage());
    }

    public IEnumerator OnNextPage()
    {
        _PageCnt += 1;

        if (_PageCnt > 1)
            yield break;

        temp_pos1 = _lPageTrans[0].localPosition;
        temp_pos2 = _lPageTrans[1].localPosition;
        temp_pos3 = _lPageTrans[2].localPosition;

        while (true)
        {
            temp_x = Time.smoothDeltaTime * 500.0f;

            temp_sum += temp_x;

            if (temp_sum >= 780.0f)
            {
                if (_PageCnt == 0)
                {
                    _lPageTrans[0].localPosition = new Vector3(-780.0f, 0, 0);
                    _lPageTrans[1].localPosition = new Vector3(0, 0, 0);
                    _lPageTrans[2].localPosition = new Vector3(780.0f, 0, 0);

                    _lPageObj[1].GetComponent<ProloguePage_2>().StartAnimation();
                }
                else if (_PageCnt == 1)
                {
                    _lPageTrans[0].localPosition = new Vector3(-1560.0f, 0, 0);
                    _lPageTrans[1].localPosition = new Vector3(-780.0f, 0, 0);
                    _lPageTrans[2].localPosition = new Vector3(0, 0, 0);

                    _lPageObj[2].GetComponent<ProloguePage_3>().StartAnimation();
                }

                temp_sum = 0;

                break;
            }

            temp_pos1.x -= temp_x;
            temp_pos2.x -= temp_x;
            temp_pos3.x -= temp_x;

            _lPageTrans[0].localPosition = temp_pos1;
            _lPageTrans[1].localPosition = temp_pos2;
            _lPageTrans[2].localPosition = temp_pos3;

            yield return null;
        }
    }

    public void StartExit()
    {
        if (!_IsPopup)
            StartCoroutine(OnExit());
    }

    public void StartBtnExit()
    {
        SoundManager.instance.StopLoopSound();

        if (!_IsPopup)
            StartCoroutine(OnBtnExit());
    }

    IEnumerator OnBtnExit()
    {
        while (true)
        {
            _FadePanel.alpha += Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha >= 1.0f)
            {
                _FadePanel.alpha = 1.0f;
                _lPageObj[0].SetActive(false);
                _lPageObj[1].SetActive(false);
                _lPageObj[2].SetActive(false);

                if (!_IsPopup)
                    _BackGround.SetActive(false);

                break;
            }

            yield return null;
        }

        while (true)
        {
            _FadePanel.alpha -= Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha <= 0.0f)
            {
                _FadePanel.alpha = 0.0f;

                DestroyImmediate(_RootObject);
                break;
            }

            yield return null;
        }
    }

    IEnumerator OnExit()
    {
        //GameInfoManager.instance._IsPause = false;
        //LocalDatabase.instance.SetPrologue(false);
        //MainMenu.instance.ChangeLobbyPage();

        while (true)
        {
            _FadePanel.alpha += Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha >= 1.0f)
            {
                _FadePanel.alpha = 1.0f;
                _lPageObj[2].SetActive(false);

                if (!_IsPopup)
                    _BackGround.SetActive(false);

                break;
            }

            yield return null;
        }

        while (true)
        {
            _FadePanel.alpha -= Time.smoothDeltaTime * 2.0f;

            if (_FadePanel.alpha <= 0.0f)
            {
                _FadePanel.alpha = 0.0f;
                
                DestroyImmediate(_RootObject);
                break;
            }

            yield return null;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HowtoProlPopup : MonoBehaviour
{
    public GameObject _ProloguePopup;
    public GameObject _TutorialPopup;

    public UIToggle _ProToggle;
    public UIToggle _HowToggle;

    public GameObject _PrologueScreen;

    //// Use this for initialization
    //void Start ()
    //   {

    //   }

    bool _isFirst = true;

    void OnEnable()
    {
        StartCoroutine(OnClickedScale());

        AndroidEscape.instance.CState = CurrentState.OPTION_INFO;

        if (_isFirst)
        {
            _ProToggle.value = true;
            _isFirst = false;
        }
        else
        {
            if (!_ProToggle.value)
                _ProToggle.value = true;
            else
                ChangeToggle(_ProToggle);
        }

        //GameObject ProloguePopup = Instantiate(_ProloguePopup);
        //ProloguePopup.transform.localPosition = new Vector3(0, 0, 0);
    }

    private void OnDisable()
    {
        AndroidEscape.instance.CState = CurrentState.OPTION_PAGE;
        SoundManager.instance.StopLoopSound();
    }

    //   // Update is called once per frame
    //   void Update () {

    //}

    public void ExitPopup()
    {        
        _HowToggle.value = false;
        _ProToggle.value = false;

        if (GameObject.Find("TUtorial_Full(Clone)") != null)
            DestroyImmediate(GameObject.Find("TUtorial_Full(Clone)"));

        if (GameObject.Find("Prologue(Clone)") != null)
            DestroyImmediate(GameObject.Find("Prologue(Clone)"));

        gameObject.SetActive(false);

        //UIToggle current = UIToggle.current;
        //current.name = "PrologueBtn_2";
    }

    public void ChangeToggle(UIToggle current)
    {
        if (current.value == false)
            return;

        switch (current.name)
        {
            case "PrologueBtn_2":
                {
                    _PrologueScreen.SetActive(true);
                    GameObject ProloguePopup = Instantiate(_ProloguePopup);
                    ProloguePopup.transform.localPosition = new Vector3(-31.07f, 0, 0);

                    if (GameObject.Find("TUtorial_Full(Clone)") != null)
                    {
                        GameObject obj = GameObject.Find("TUtorial_Full(Clone)");
                        DestroyImmediate(obj);
                    }
                }
                break;

            case "HowToBtn_2":
                {
                    

                    _PrologueScreen.SetActive(false);
                    GameObject TutorialPopup = Instantiate(_TutorialPopup);
                    TutorialPopup.transform.localPosition = new Vector3(0, 0, 0);

                    if (GameObject.Find("Prologue(Clone)") != null)
                    {
                        GameObject obj = GameObject.Find("Prologue(Clone)");
                        DestroyImmediate(obj);
                    }
                }
                break;
        }
    }

    public void OnChangeToggle()
    {
        UIToggle current = UIToggle.current;

        if (current.value == false)
            return;

        switch (current.name)
        {
            case "PrologueBtn_2":
                {
                    _PrologueScreen.SetActive(true);
                    GameObject ProloguePopup = Instantiate(_ProloguePopup);
                    ProloguePopup.transform.localPosition = new Vector3(-31.07f, 0, 0);

                    if (GameObject.Find("TUtorial_Full(Clone)") != null)
                    {
                        GameObject obj = GameObject.Find("TUtorial_Full(Clone)");
                        DestroyImmediate(obj);
                    }
                }
                break;

            case "HowToBtn_2":
                {
                    _PrologueScreen.SetActive(false);
                    GameObject TutorialPopup = Instantiate(_TutorialPopup);
                    TutorialPopup.transform.localPosition = new Vector3(0, 0, 0);

                    if (GameObject.Find("Prologue(Clone)") != null)
                    {
                        GameObject obj = GameObject.Find("Prologue(Clone)");
                        DestroyImmediate(obj);
                    }
                }
                break;
        }
    }


    private float _speed = 7f;
    private Vector3 _startScale;
    private static Vector3 _smallScale = new Vector3(1.1f, 1.1f, 1.1f);

    public Transform _PopupTrans;

    IEnumerator OnClickedScale()
    {
        _startScale = _PopupTrans.localScale;
        float fs = 0f;

        while (fs < 1f)
        {
            fs += Time.unscaledDeltaTime * _speed;
            _PopupTrans.localScale = NGUIMath.SpringLerp(_startScale, _smallScale, 2f, fs);

            yield return null;
        }

        fs = 0f;

        while (fs < 1f)
        {
            fs += Time.unscaledDeltaTime * _speed;
            _PopupTrans.localScale = NGUIMath.SpringLerp(_smallScale, _startScale, 2f, fs);

            yield return null;
        }
    }
}

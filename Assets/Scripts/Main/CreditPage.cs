using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditPage : CPage
{

    //// Use this for initialization
    //void Start () {

    //}

    //// Update is called once per frame
    //void Update () {

    //}

    void OnEnable()
    {
        StartCoroutine(StartPageEvent());
    }

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
            {
                break;
            }
            else if (_BackGround.alpha <= 0.95f)
            {
            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent()
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 2.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent(GameObject obj)
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 4.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                obj.SetActive(true);
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
            }

            yield return null;
        }
    }
}

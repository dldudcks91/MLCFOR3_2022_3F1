using UnityEngine;
using System.Collections;

public class CPage : MonoBehaviour
{
    public UISprite _BackGround;

    //   // Use this for initialization
    //   void Start () {

    //}

    //// Update is called once per frame
    //void Update () {

    //}

    public void OnStartPageEvent()
    {
        StartCoroutine(StartPageEvent());
    }

    public void OnReturnPageEvent()
    {
        StartCoroutine(ReturnPageEvent());
    }

    public void OnEndPageEvent()
    {
        StartCoroutine(EndPageEvent());
    }

    public void OnEndPageEvent(GameObject obj)
    {
        StartCoroutine(EndPageEvent(obj));
    }

    protected virtual IEnumerator StartPageEvent()
    {
        yield return null;
    }

    protected virtual IEnumerator ReturnPageEvent()
    {
        yield return null;
    }

    protected virtual IEnumerator EndPageEvent()
    {
        yield return null;
    }

    protected virtual IEnumerator EndPageEvent(GameObject obj)
    {
        yield return null;
    }
}

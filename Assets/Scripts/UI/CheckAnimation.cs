using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckAnimation : MonoBehaviour
{
    public TweenAlpha _taToO;
    public TweenAlpha _taToZ;
    public UISprite _us;
    //// Use this for initialization
    //void Start () {

    //}

    //// Update is called once per frame
    //void Update () {

    //}

    //private void OnEnable()
    //{
    //    if(_taToO != null)
    //        _taToO.enabled = true;
    //}

    //private void Start()
    //{
    //    _taToO = GetComponent<TweenAlpha>();
    //    _us = GetComponent<UISprite>();
    //}

    public void SetActiveFalse()
    {
        if (_us != null)
            _us.alpha = 1.0f;

        if (_taToO != null)
        {
            _taToO.enabled = false;
            //_taToO.ResetToBeginning();
        }

        if (_taToZ != null)
        {
            _taToZ.ResetToBeginning();
            _taToZ.enabled = true;
        }
    }

    public void SetActiveTrue()
    {
        //gameObject.SetActive(true);
        if (_us != null)
            _us.alpha = 0.0f;

        if (_taToZ != null)
        {
            _taToZ.enabled = false;
            //_taToZ.ResetToBeginning();
        }

        if (_taToO != null)
        {
            _taToO.ResetToBeginning();
            _taToO.enabled = true;
        }
    }
}

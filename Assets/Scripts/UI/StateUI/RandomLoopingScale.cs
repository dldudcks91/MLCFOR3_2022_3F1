using UnityEngine;
using System.Collections;

public class RandomLoopingScale : MonoBehaviour
{
    TweenScale _tweenscale;

    // Use this for initialization
    void Start()
    {
        _tweenscale = gameObject.AddComponent<TweenScale>();
        SetTweenScale();
    }


    void OnEnable()
    {
        if (_tweenscale != null)
            SetTweenScale();
    }

    //// Update is called once per frame
    //void Update ()
    //   {

    //   }

    void SetTweenScale()
    {
        //_tweenscale.from = Vector3.one;
        //_tweenscale.to = new Vector3(1.1f, 1.1f, 1.1f);
        //_tweenscale.duration = 1.0f;
        //_tweenscale.style = UITweener.Style.Once;

        //AnimationCurve animationCurve = new AnimationCurve(
        //new Keyframe(0f, 1f, 1f, 1f), 
        //new Keyframe(0.35f, 2.0f, 2.0f, 2.0f), 
        //new Keyframe(0.7f, 1.2f, 1.2f, 1.2f), 
        //new Keyframe(0.85f, 1.5f, 1.5f, 1.5f), 
        //new Keyframe(1f, 1f, 1f, 1f)); 

        _tweenscale.from = Vector3.one;
        _tweenscale.to = new Vector3(1.1f, 1.1f, 1.1f);
        _tweenscale.duration = 1.0f;
        _tweenscale.style = UITweener.Style.Once;

        AnimationCurve animationCurve = new AnimationCurve(
        new Keyframe(0f, 1f, 1f, 1f),
        new Keyframe(0.35f, 2.0f, 2.0f, 2.0f),
        new Keyframe(0.7f, 1.2f, 1.2f, 1.2f),
        new Keyframe(0.85f, 1.5f, 1.5f, 1.5f),
        new Keyframe(1f, 1f, 1f, 1f));

        _tweenscale.animationCurve = animationCurve;

        _tweenscale.eventReceiver = _tweenscale.gameObject;
        _tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenscale.ResetToBeginning();
        _tweenscale.PlayForward();
    }

    public void ReAnimationObj()
    {
        StartCoroutine(ResetTweenScale());
    }

    IEnumerator ResetTweenScale()
    {
        float temp_Sec = Random.Range(1.0f, 4.0f);
        yield return new WaitForSeconds(temp_Sec);

        _tweenscale.ResetToBeginning();
        _tweenscale.PlayForward();
    }
}

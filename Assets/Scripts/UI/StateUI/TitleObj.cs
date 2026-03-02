using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class TitleObj : MonoBehaviour
{
    public List<MeshRenderer> _mMeshrenderer;
    public List<Transform> _mObjTrans;

    public Vector2 touchpos;
    TweenScale _tweenscale;

    Color temp_color = new Color(0, 0, 0, 0);
    Vector3 temp_Scale = new Vector3();

    void Start()
    {
        Init();
    }

    public void Init()
    {
        _tweenscale = gameObject.AddComponent<TweenScale>();
        SetTweenScale();

        temp_color.r = 224.0f / 225.0f;
        temp_color.g = 178.0f / 255.0f;
        temp_color.b = 74.0f / 255.0f;
        temp_color.a = 0.0f;

        temp_Scale = new Vector3(140, 140, 140);
    }

    void SetTweenScale()
    {
        _tweenscale.enabled = false;
    }

    public void OnTweenScale()
    {
        _tweenscale.from = Vector3.one;
        _tweenscale.to = new Vector3(2.0f, 2.0f, 2.0f);
        _tweenscale.duration = 0.1f;
        _tweenscale.style = UITweener.Style.Once;

        //AnimationCurve animationCurve = new AnimationCurve(
        //new Keyframe(0f, 1f, 1f, 1f),
        //new Keyframe(1f, 2f, 2f, 2f));

        //_tweenscale.animationCurve = animationCurve;

        //_tweenscale.eventReceiver = _tweenscale.gameObject;
        //_tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenscale.enabled = true;

        _tweenscale.ResetToBeginning();
        _tweenscale.PlayForward();
    }

    public void OffTweenScale()
    {
        _tweenscale.to = Vector3.one;
        _tweenscale.from = new Vector3(2.0f, 2.0f, 2.0f);
        _tweenscale.duration = 0.1f;
        _tweenscale.style = UITweener.Style.Once;

        //AnimationCurve animationCurve = new AnimationCurve(
        //new Keyframe(0f, 1f, 1f, 1f),
        //new Keyframe(1f, 1f, 1f, 1f));

        //_tweenscale.animationCurve = animationCurve;

        //_tweenscale.eventReceiver = _tweenscale.gameObject;
        //_tweenscale.callWhenFinished = "ReAnimationObj";

        _tweenscale.enabled = true;

        _tweenscale.ResetToBeginning();
        _tweenscale.PlayForward();
    }

    public void ResetShadowAlpha()
    {
        temp_color.a = 0.0f;

        for (int i = 0; i < _mMeshrenderer.Count; i++)
            _mMeshrenderer[i].material.color = temp_color;
    }

    public void OnStartingAnimation()
    {
        StartCoroutine("BlendingShadowAlpha");
    }

    public void OffStartingAnimation()
    {
        StartCoroutine("BlendingShadowAlpha");
    }

    IEnumerator BlendingShadowAlpha()
    {
        float temp_a = 135.0f / 255.0f;
        float temp_Time = 0.0f;

        while (true)
        {
            temp_Time = Time.smoothDeltaTime;

            temp_color.a = Mathf.Lerp(temp_color.a, temp_a, 0.5f * temp_Time);

            for (int i = 0; i < _mMeshrenderer.Count; i++)
                _mMeshrenderer[i].material.color = temp_color;

            temp_Scale.z = Mathf.Lerp(temp_Scale.z, 1.0f, 5.5f * temp_Time);

            for (int i = 0; i < _mObjTrans.Count; i++)
                _mObjTrans[i].localScale = temp_Scale;

            yield return null;
        }
    }
}


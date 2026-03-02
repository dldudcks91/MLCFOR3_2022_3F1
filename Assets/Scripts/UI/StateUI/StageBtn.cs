using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class StageBtn : MonoBehaviour
{
    public List<MeshRenderer> _mMeshrenderer;
    public List<Transform> _mObjTrans;

    public int _mStageNum = 0;
    public UILabel _Num;
    public Camera _TouchCamera;

    public Vector2 touchpos;
    string boxContent;

    Vector3 _PreMousePos;
    Vector3 _PostMousePos;

    TweenScale _tweenscale;

    bool _IsDown = false;
    //private int _layerMask = 1 << LayerMask.NameToLayer("WALL");

    Color temp_color = new Color(0, 0, 0, 0);
    Vector3 temp_Scale = new Vector3();

    public void StartStage()
    {
        //  Start Game
        //Debug.Log("Current Stage : " + _mStageNum.ToString());
        GameInfoManager.instance._mCurStage = _mStageNum;
        SceneManager.LoadScene("Loading");
    }

    void Start()
    {
        Init();
    }

    //void Update()
    //{
    //    //touchClick();
    //}

    public void Init()
    {
        _IsDown = false;
        //_TouchCamera = GameObject.Find("StageCamera").GetComponent<Camera>();
        //_layerMask = (1 << LayerMask.NameToLayer("StageBtn"));

        _tweenscale = gameObject.AddComponent<TweenScale>();
        SetTweenScale();

        temp_color.r = 224.0f / 225.0f;
        temp_color.g = 178.0f / 255.0f;
        temp_color.b = 74.0f / 255.0f;
        temp_color.a = 0.0f;

        temp_Scale = new Vector3(200.0f, 200.0f, 200.0f);
    }

    void touchClick()
    {
        if (Input.GetMouseButtonDown(0) && !_IsDown)
        {
            _IsDown = true;
            RaycastHit hit;
            Ray touchray = _TouchCamera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(touchray, out hit);

            if (hit.collider.gameObject.CompareTag("StageBtn"))
            {
                //OnTweenScale();
                //_PreMousePos = Input.mousePosition;
            }

            //if (Physics.Raycast(_TouchCamera.ScreenPointToRay(Input.mousePosition), out hit, 200, _layerMask))
            //{
            //    _PreMousePos = Input.mousePosition;
            //}
        }

        if(Input.GetMouseButtonUp(0) && _IsDown)
        {
            _IsDown = false;
            RaycastHit hit;
            Ray touchray = _TouchCamera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(touchray, out hit);

            //if (Physics.Raycast(_TouchCamera.ScreenPointToRay(Input.mousePosition), out hit, 200, _layerMask))
            if (hit.collider.gameObject.CompareTag("StageBtn"))
            {
                //_PostMousePos = Input.mousePosition;

                //temp_prex = _PreMousePos.x;
                //temp_postx = _PostMousePos.x;
                //temp_prey = _PreMousePos.y;
                //temp_posty = _PostMousePos.y;

                //temp_disx = Mathf.Abs(temp_postx - temp_prex);
                //temp_disy = Mathf.Abs(temp_posty - temp_prey);

                //if (temp_disx <= 5 || temp_disy <= 5)
                //{
                //    StartStage();
                //}
            }
        }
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
        {
            _mMeshrenderer[i].material.color = temp_color;
        }
    }

    Color temp_Ccolor = new Color();
    public void SetClearColorBtn()
    {
        //temp_Ccolor.r = 0.0f;
        //temp_Ccolor.g = 0.0f;
        //temp_Ccolor.b = 1.0f;
        //temp_Ccolor.a = 1.0f;

        temp_Ccolor.r = 10.0f / 255.0f;
        temp_Ccolor.g = 23.0f / 255.0f;
        temp_Ccolor.b = 60.0f / 255.0f;
        temp_Ccolor.a = 1.0f;

        for (int i = 0; i < _mObjTrans.Count; i++)
        {
            //_mObjTrans[i].material.color = temp_Ccolor;
            _mObjTrans[i].gameObject.GetComponent<MeshRenderer>().material.color = temp_Ccolor;
            _mObjTrans[i].gameObject.GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", Color.black);
        }
    }

    public void OnStartingAnimation()
    {
        StartCoroutine(BlendingShadowAlpha());
    }

    IEnumerator BlendingShadowAlpha()
    {
        float temp_a = 135.0f / 255.0f;
        float temp_Time = 0.0f;

        while (true)
        {
            temp_Time = Time.smoothDeltaTime;

            temp_color.a = Mathf.Lerp(temp_color.a, temp_a, 1.5f * temp_Time);

            for (int i = 0; i < _mMeshrenderer.Count; i++)
                _mMeshrenderer[i].material.color = temp_color;

            temp_Scale.z = Mathf.Lerp(temp_Scale.z, 1.0f, 1.5f * temp_Time);

            for (int i = 0; i < _mObjTrans.Count; i++)
                _mObjTrans[i].localScale = temp_Scale;

            yield return null;
        }
    }
}

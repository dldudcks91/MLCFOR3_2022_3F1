using UnityEngine;
using System.Collections;

public class NumericalValue : MonoBehaviour
{
    public UILabel _Label;
    Transform _trans;

    public TweenAlpha _tweenAlpha;
    public TweenPosition _tweenPosition;
    public TweenScale _tweenScale;

	// Use this for initialization
	void Start ()
    {
        _trans = gameObject.transform;
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    public void ShowUI(Vector3 kpos, string text)
    {
        _Label.text = text;
        _trans.transform.localPosition = kpos;
    }

    public void ResetUI()
    {
        _tweenAlpha.ResetToBeginning();
        _tweenPosition.ResetToBeginning();
        _tweenScale.ResetToBeginning();
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }
}

using UnityEngine;
using System.Collections;

public class Test_RenderQ : MonoBehaviour
{
    public Renderer _one;
    public Renderer _Two;

    //Transform _Trans;

	// Use this for initialization
	void Start ()
    {
        //_Trans = transform;
        _one.material.renderQueue = _Two.material.renderQueue + 1; // (2)
    }

    //// Update is called once per frame
    //void Update () {

    //}

    //void LateUpdate()
    //{
    //    float temp_deltaTime = Time.smoothDeltaTime;

    //        _Trans.Rotate(0, 120.0f * temp_deltaTime, 0, Space.Self);
    //}
}

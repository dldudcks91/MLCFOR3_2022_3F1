using UnityEngine;
using System.Collections;

public class MainEarth : MonoBehaviour
{
    Transform _Trans;

	// Use this for initialization
	void Start ()
    {
        _Trans = transform;
	}
	
	// Update is called once per frame
	//void Update () {
	
	//}

    void LateUpdate()
    {
        _Trans.Rotate(Vector3.left, Time.smoothDeltaTime * 10.0f);
    }
}

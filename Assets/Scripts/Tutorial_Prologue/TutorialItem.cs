using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialItem : MonoBehaviour
{
    public Transform _ObjTrans;
    public bool _IsSet = false;
	
    void LateUpdate()
    {
        if(!_IsSet)
            _ObjTrans.Rotate(0, 120.0f * Time.smoothDeltaTime, 0, Space.Self);
    }
}

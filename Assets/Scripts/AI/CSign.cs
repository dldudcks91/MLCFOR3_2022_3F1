using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CSign : MonoBehaviour
{
    private Transform Trans;

    void Awake()
    {
        Trans = gameObject.transform;
    }

    void LateUpdate()
    {
        if (Trans.position.z <=  - 10.0f)
            MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }
}

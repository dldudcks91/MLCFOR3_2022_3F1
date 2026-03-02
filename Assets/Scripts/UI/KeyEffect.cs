using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyEffect : MonoBehaviour
{
    public void OnFinish()
    {
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }
}

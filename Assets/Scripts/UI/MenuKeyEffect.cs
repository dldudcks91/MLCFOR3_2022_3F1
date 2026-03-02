using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuKeyEffect : MonoBehaviour
{ 
    public void OnFinish()
    {
        MenuPoolManager.instance.Remove(gameObject, gameObject.name);
    }
}

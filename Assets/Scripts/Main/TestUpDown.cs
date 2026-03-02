using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestUpDown : MonoBehaviour 
{
    Transform _Trans;
    float temp_time;
    bool _Isup = true;
    bool _Isfirst = true;

    // Use this for initialization
    void Start()
    {
        _Trans = gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        temp_time += Time.smoothDeltaTime;

        if (_Isfirst)
        {
            if (temp_time > 0.4f)
            {
                if (_Isup) _Isup = false;
                else _Isup = true;
                temp_time = 0.0f;

                _Isfirst = false;
            }
        }
        else
        {
            if (temp_time > 0.8f)
            {
                if (_Isup) _Isup = false;
                else _Isup = true;
                temp_time = 0.0f;
            }
        }

        if (!_Isup) _Trans.Translate(Time.smoothDeltaTime * Vector3.down * 0.1f, Space.World);
        else _Trans.Translate(Time.smoothDeltaTime * Vector3.up * 0.1f, Space.World);
    }
}

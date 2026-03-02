using UnityEngine;
using System.Collections;

public class AI_DefualtMove : MonoBehaviour
{
    float temp_deltaTime = 0;
    //float currentSpeed = 0;
    Transform Trans;
    protected GameManager _gameManagerInstance;
    // Use this for initialization
    void Start()
    {
        Trans = transform;
        _gameManagerInstance = GameManager.instance;
    }

    Vector3 _VBack = Vector3.back;

    void LateUpdate()
    {
        if (!_gameManagerInstance._IsGamePlaying)
            return;

        //if (_gameManagerInstance.IsPlayerDie) temp_direction = Vector3.forward;
        //else temp_direction = Vector3.back;

        //temp_deltaTime = Time.deltaTime;

        temp_deltaTime = Time.smoothDeltaTime;
        Trans.Translate(_VBack * _gameManagerInstance.PlayerCurspeed * temp_deltaTime, Space.World);
    }
}

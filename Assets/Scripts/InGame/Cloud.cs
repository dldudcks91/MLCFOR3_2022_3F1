using UnityEngine;
using System.Collections;

public class Cloud : MonoBehaviour
{
    private float _Speed = 1.5f;

    float _BackSpeed = 1.0f;

    private Transform Trans;
    private float temp_DeltaTime = 0;

    //Vector3 _VForward = Vector3.forward;
    Vector3 _VBack = Vector3.back;
    Vector3 _VLeft = Vector3.left;

    protected GameManager _gameManagerInstance;

    public MeshRenderer _Mrenderer;

    // Use this for initialization
    void Awake ()
    {
        Trans = gameObject.transform;
        _gameManagerInstance = GameManager.instance;
    }

    //Vector3 temp_direction;

    // Update is called once per frame
    void LateUpdate ()
    {
        //if (!GameManager.instance._IsGameStart)
        //    return;

        if (!_gameManagerInstance._IsGameStop && _gameManagerInstance._IsGamePlaying)
        {
            if (_gameManagerInstance.IsPlayerDie)
                _BackSpeed = 0.0f;
            else
                _BackSpeed = _gameManagerInstance.PlayerCurspeed;

            temp_DeltaTime = Time.smoothDeltaTime;
            Trans.Translate(_VLeft * _Speed * temp_DeltaTime, Space.World);

            if (Trans.position.x <= -15.0f || Trans.position.z <= -30.0f)
            {
                MapPoolManager.instance.Remove(gameObject, gameObject.name);
                CloudManager.instance._ExistentCloudCnt--;
            }

            //if (_gameManagerInstance.IsPlayerDie) temp_direction = _VForward;
            //else temp_direction = _VBack;

            Trans.Translate(_VBack * _BackSpeed * temp_DeltaTime, Space.World);
        }
    }

    public void Init(float spd, Vector3 pos, Quaternion rot, bool isrotate)
    {
        _Mrenderer.material.renderQueue = 4000;
        _Speed = spd;
        Trans.position = pos;
        Trans.rotation = rot;

        if (isrotate)
            Trans.localRotation = Quaternion.Euler(Random.Range(0, 180), 0, 0);


        if (GameInfoManager.instance._GameMode == GameMode.STAGE)
        {
            if (_gameManagerInstance._StageNum >= 90)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.8627f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance._StageNum >= 60)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.7254f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance._StageNum >= 30)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.5882f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else
            {
                _Mrenderer.material.SetAlpha(150);
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }
        else if (GameInfoManager.instance._GameMode == GameMode.INFINITY)
        {
            if (_gameManagerInstance.infinitytemp >= 2000.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.8627f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance.infinitytemp >= 1500.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.7254f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance.infinitytemp >= 1000.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.5882f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else
            {
                _Mrenderer.material.SetAlpha(150);
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }
        else if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
        {
            if (_gameManagerInstance.infinitytemp >= 900.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.8627f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance.infinitytemp >= 700.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.7254f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else if (_gameManagerInstance.infinitytemp >= 500.0f)
            {
                Color color = _Mrenderer.material.color;
                color.a = 0.5882f;
                _Mrenderer.material.color = color;
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else
            {
                _Mrenderer.material.SetAlpha(150);
                _Mrenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }
    }
}

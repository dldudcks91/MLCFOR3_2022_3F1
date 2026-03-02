using UnityEngine;
using System.Collections;

public class Obstacle : MonoBehaviour
{
    public ObstacleType _Type = ObstacleType.NONE;
    private Transform Trans;
    AI_Enemy temp_aienemy;
    AI_Player temp_aiplayer;
    public Rigidbody _Rigidbody;

    //Transform temp_trans = null;
    Vector3 temp_rotation = new Vector3(0, -90, 0);
    //Quaternion temp_rot = new Quaternion(0, -90, 0, 0);
    protected GameManager _gameManagerInstance;
    void Awake()
    {
        Trans = gameObject.transform;
        _gameManagerInstance = GameManager.instance;

    }

    private void OnEnable()
    {
        StopAllCoroutines();

        switch (_Type)
        {
            case ObstacleType.OBSTACLE:
                {
                    _Rigidbody.velocity = Vector3.zero;
                    _Rigidbody.angularVelocity = Vector3.zero;
                    //_Rigidbody.inertiaTensorRotation = Quaternion.identity;
                    //_Rigidbody.inertiaTensor = Vector3.zero;
                    _Rigidbody.isKinematic = true;
                    _Rigidbody.isKinematic = false;

                    Trans.position = Vector3.zero;
                    Trans.localRotation = Quaternion.Euler(temp_rotation);
                }
                break;

            //case ObstacleType.SPEEDBUMP: { ObstaclePrefab = MapPoolManager.instance.Instantiate("Obst_bump"); } break;
            //case ObstacleType.OIL: { ObstaclePrefab = MapPoolManager.instance.Instantiate("Obst_skull"); } break;
        }
    }

    void LateUpdate()
    {
        if (Trans.position.z <= _gameManagerInstance._PlayerTrans.position.z - 5.0f)
            MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    void OnTriggerEnter(Collider col)
    {
        if (_gameManagerInstance._IsFever)
            return;



        if (col.gameObject.CompareTag("Enemy"))
        {
            //AI_Enemy temp_aienemy = col.gameObject.transform.root.GetComponent<AI_Enemy>();

            //switch (_Type)
            //{
            //    case ObstacleType.NONE: { } break;
            //    case ObstacleType.OIL: { } break;
            //    case ObstacleType.SPEEDBUMP: { } break;
            //    case ObstacleType.OBSTACLE:
            //        {
            //            if(col.gameObject.transform.root.gameObject.name == "DestroyCar_Off5")
            //                _gameManagerInstance.ShowDestroyObstacleEffect(Trans, gameObject);
            //            else
            //                temp_aienemy.ChangeState(AI_Base.AISTATE.DESTORY);
            //        }
            //        break;
            //}

            temp_aienemy = col.gameObject.GetComponent<AI_Enemy>();

            switch (_Type)
            {
                case ObstacleType.NONE: { } break;
                case ObstacleType.OIL: { } break;
                case ObstacleType.SPEEDBUMP: { } break;
                case ObstacleType.OBSTACLE:
                    {
                        if (col.gameObject.name == "DestroyCar_Off5")
                            _gameManagerInstance.ShowDestroyObstacleEffect(Trans, gameObject, 1.5f);
                        else
                            temp_aienemy.ChangeState(AI_Base.AISTATE.DESTORY);
                    }
                    break;
            }
        }

        if (col.gameObject.CompareTag("Player"))
        {
            float temp_prob = Random.Range(0, 100);

            temp_aiplayer = col.gameObject.transform.root.GetComponent<AI_Player>();

            //  유저 데이터 크러시 증가
            GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

            if(temp_aiplayer == null)
                return;

            switch (_Type)
            {
                case ObstacleType.NONE: { } break;
                case ObstacleType.OBSTACLE:
                    {
                        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
                        {
                            if (_gameManagerInstance._IsInvincibility)
                            {
#if !UNITY_EDITOR && UNITY_ANDROID
                            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_BARI);
#elif UNITY_EDITOR || UNITY_IOS
                                //SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_BARI);
#endif
                                //StartCoroutine(OnFlyingObstacle());
                                stateDestroy();
                            }
                            else
                            {
                                if (temp_prob < _gameManagerInstance._AvoidProbability)
                                {
#if !UNITY_EDITOR && UNITY_ANDROID
                                    SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_BARI);
#elif UNITY_EDITOR || UNITY_IOS
                                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_BARI);
#endif
                                    StartCoroutine(OnFlyingObstacle());
                                }
                                else
                                {
                                    //_gameManagerInstance.BtnReset();
                                    _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                                    _gameManagerInstance.OnTimeUIScale();

#if !UNITY_EDITOR && UNITY_ANDROID
                                    SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#elif UNITY_EDITOR || UNITY_IOS
                                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#endif
                                    //  유저 정보 크러시 증가
                                    GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                                    // Effect
                                    _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

                                    if (Trans.position.x > col.gameObject.transform.position.x)
                                        col.gameObject.GetComponent<AI_Player>().IsRightAvoid = false;
                                    else
                                        col.gameObject.GetComponent<AI_Player>().IsRightAvoid = true;

                                    GameCamera.instance.HitShake();
                                }
                            }
                        }
                        else
                        {
                            if (_gameManagerInstance._IsInvincibility)
                            {
#if !UNITY_EDITOR && UNITY_ANDROID
                            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_BARI);
#elif UNITY_EDITOR || UNITY_IOS
                                //SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_BARI);
#endif
                                //StartCoroutine(OnFlyingObstacle());
                                stateDestroy();
                            }
                            else
                            {
                                if (temp_prob < _gameManagerInstance._AvoidProbability)
                                {
#if !UNITY_EDITOR && UNITY_ANDROID
                                SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_BARI);
#elif UNITY_EDITOR || UNITY_IOS
                                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_BARI);
#endif
                                    StartCoroutine(OnFlyingObstacle());
                                }
                                else
                                {
                                    GameCamera.instance.HitShake();
                                    temp_aiplayer.ChangeState(AI_Base.AISTATE.DESTORY);
                                }
                            }
                        }
                    }
                    break;

                case ObstacleType.OIL:
                    {
                        if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
                        {
                            if (!_gameManagerInstance._IsInvincibility)
                            {
                                _gameManagerInstance.BtnReset();

                                _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                                _gameManagerInstance.OnTimeUIScale();

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#elif UNITY_EDITOR || UNITY_IOS
                                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#endif
                                //  유저 정보 크러시 증가
                                GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                                // Effect
                                _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

                                if (Trans.position.x > col.gameObject.transform.position.x)
                                    col.gameObject.GetComponent<AI_Player>().IsRightAvoid = false;
                                else
                                    col.gameObject.GetComponent<AI_Player>().IsRightAvoid = true;

                                //if (_gameManagerInstance._IsFever)
                                //    gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
                                //else
                                //    col.gameObject.GetComponent<AI_Player>().ChangeState(AISTATE.ACCIDENT);

                                GameCamera.instance.HitShake();
                            }
                        }
                        else
                        {
                            if (!_gameManagerInstance._IsInvincibility)
                            {
                                _gameManagerInstance.BtnReset();

                                if (temp_prob < _gameManagerInstance._AvoidProbability)
                                    return;

                                if (Trans.position.x > col.gameObject.transform.position.x)
                                    temp_aiplayer.IsRightSlip = false;
                                else
                                    temp_aiplayer.IsRightSlip = true;

#if !UNITY_EDITOR && UNITY_ANDROID
                            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_ECT);
#elif UNITY_EDITOR || UNITY_IOS
                                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_ECT);
#endif
                                temp_aiplayer.ChangeState(AI_Base.AISTATE.SLIP);
                                GameCamera.instance.HitShake();
                            }
                        }
                    }
                    break;

                case ObstacleType.SPEEDBUMP:
                    {
                        if (!_gameManagerInstance._IsInvincibility)
                        {
                            if (temp_prob < _gameManagerInstance._AvoidProbability)
                                return;

#if !UNITY_EDITOR && UNITY_ANDROID
                            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_OBS_ECT);
#elif UNITY_EDITOR || UNITY_IOS
                            SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_OBS_ECT);
#endif
                            temp_aiplayer.currentSpeed *= 0.2f;
                        }
                    }
                    break;
            }
        }
    }

    IEnumerator OnFlyingObstacle()
    {
        float x = Random.Range(-80, 80);
        float y = Random.Range(20, 40);
        float z = Random.Range(20, 20);

        float r = Random.Range(60, 120);

        _Rigidbody.AddForce(x, y, z, ForceMode.Force);
        float temp_time = 0.0f;

        while (true)
        {
            temp_time += Time.smoothDeltaTime;
            if (temp_time >= 1.5f)
                break;

            Trans.Rotate(new Vector3(r, r, r) * Time.smoothDeltaTime * 5.0f, Space.Self);

            yield return null;
        }

        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    public void stateDestroy()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_ENEMY_EXPLO);
#elif UNITY_EDITOR || UNITY_IOS
        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_ENEMY_EXPLO);
#endif
        _gameManagerInstance.ShowDestroyObstacleEffect(Trans, gameObject, 0.5f);
    }
}

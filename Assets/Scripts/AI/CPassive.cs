using UnityEngine;
using System.Collections;

public class CPassive : MonoBehaviour
{
    public AI_Enemy.PassiveType _passivetype = AI_Enemy.PassiveType.NONE;
    public AI_Enemy _enemycar;

    //Transform _Trans;

    float delaytime = 0.0f;
    //public bool _IsAmbulance = false;
    //bool _Isleft = false;

    //void Start()
    //{
    //    _Trans = transform;
    //}

    void Update()
    {
        if( _enemycar._Enemystatetype == EnemyStateType.EMERGENCY_AVOID)
            delaytime += Time.smoothDeltaTime;
    }

    void OnTriggerEnter(Collider col)
    {
        if (_enemycar._Enemystatetype == EnemyStateType.NONE)
        {
            if (col.gameObject.CompareTag("Player") || col.gameObject.CompareTag("MultiCar"))
                _enemycar.SetPassiveType(_passivetype);
        }

        if (col.gameObject.CompareTag("DangerCar"))
        {
            StopCoroutine("ResetPosition");

            _enemycar._Enemystatetype = EnemyStateType.EMERGENCY_AVOID;
            _enemycar._ObjectTrans = col.gameObject.transform;
            delaytime = 0.0f;
        }
    }

    IEnumerator ResetPosition()
    {
        while (true)
        {
            delaytime -= Time.smoothDeltaTime;

            if (delaytime <= 0)
            {
                _enemycar._Enemystatetype = EnemyStateType.NONE;
                _enemycar._ObjectTrans = null;
                delaytime = 0.0f;
                
                yield break;
            }

            yield return null;
        }
    }

    public void ResetAmbulance()
    {
        _enemycar._Enemystatetype = EnemyStateType.NONE;
        _enemycar._ObjectTrans = null;
        delaytime = 0.0f;
    }

    //void OnTriggerStay(Collider col)
    //{
    //    if (_passivetype == AI_Enemy.PassiveType.AMBULANCE)
    //    {
    //        if (col.gameObject.CompareTag("EnemyCar"))
    //        {
    //            if (col.gameObject.transform.position.z > _Trans.position.z)
    //                _enemycar.SetPassiveType(AI_Enemy.PassiveType.AVOIDER);
    //            else
    //                _enemycar.SetPassiveType(AI_Enemy.PassiveType.STALKER);
    //        }
    //    }
    //}

    void OnTriggerExit(Collider col)
    {
        if (_enemycar._Enemystatetype == EnemyStateType.NONE)
        {
            if (col.gameObject.CompareTag("Player"))
            {
                _enemycar.SetPassiveType(AI_Enemy.PassiveType.NONE);
            }
        }

        if (_enemycar._Enemystatetype == EnemyStateType.EMERGENCY_AVOID)
        {
            if (col.gameObject.CompareTag("DangerCar"))
            {
                StartCoroutine("ResetPosition");
                _enemycar._Enemystatetype = EnemyStateType.EMERGENCY_RETURN;
            }
        }
    }
}

using UnityEngine;
using System.Collections;

public class AI_Foresight : MonoBehaviour
{
    public AI_Enemy _enemycar;
    Transform _Trans;

    // Use this for initialization
    void Start()
    {
        _Trans = transform;
    }

    //// Update is called once per frame
    //void Update () {

    //}

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("ITEM"))
        {
            if (_enemycar._Enemystatetype != EnemyStateType.EMERGENCY_AVOID || _enemycar._Enemystatetype != EnemyStateType.EMERGENCY_RETURN)
            {
                _enemycar._Enemystatetype = EnemyStateType.ITEM;
                _enemycar._ObjectTrans = col.gameObject.transform;
            }
        }

        if (col.gameObject.CompareTag("Obstacle"))
        {
            if (col.gameObject.GetComponent<Obstacle>()._Type != ObstacleType.OBSTACLE)
                return;

            if (_enemycar._Enemystatetype != EnemyStateType.EMERGENCY_AVOID || _enemycar._Enemystatetype != EnemyStateType.EMERGENCY_RETURN)
            {
                _enemycar._Enemystatetype = EnemyStateType.OBSTACLE;
                _enemycar._ObjectTrans = col.gameObject.transform;
            }
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.gameObject.CompareTag("ITEM") || col.gameObject.CompareTag("Obstacle"))
        {
            if (_enemycar._Enemystatetype == EnemyStateType.ITEM || _enemycar._Enemystatetype == EnemyStateType.OBSTACLE)
            {
                _enemycar._Enemystatetype = EnemyStateType.NONE;
                _Trans.root.gameObject.GetComponent<AI_Enemy>()._ObjectTrans = null;
            }
        }
    }
}

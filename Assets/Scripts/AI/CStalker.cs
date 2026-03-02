using UnityEngine;
using System.Collections;

public class CStalker : MonoBehaviour
{
    public AI_Enemy _enemycar;

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            _enemycar.SetPassiveType(AI_Enemy.PassiveType.STALKER);
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            _enemycar.SetPassiveType(AI_Enemy.PassiveType.NONE);
        }
    }
}

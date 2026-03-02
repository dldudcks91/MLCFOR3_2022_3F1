using UnityEngine;
using System.Collections;

public class CAvoider : MonoBehaviour {

    public AI_Enemy _enemycar;

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            _enemycar.SetPassiveType(AI_Enemy.PassiveType.AVOIDER);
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

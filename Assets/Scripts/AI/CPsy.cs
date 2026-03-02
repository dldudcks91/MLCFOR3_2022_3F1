using UnityEngine;
using System.Collections;

public class CPsy : MonoBehaviour {

    public AI_Enemy _enemycar;

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            _enemycar.SetPassiveType(AI_Enemy.PassiveType.PSY);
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

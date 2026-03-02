using UnityEngine;
using System.Collections;

public class ParticleSystemAutoDestroy : MonoBehaviour
{
    public Transform _Trans;
    public ParticleSystem _ps;
    WaitForSeconds _wait_005 = new WaitForSeconds(0.5f);

    void OnEnable()
    {
        StartCoroutine("CheckIfAlive");
    }

    void Start()
    {
        _Trans = transform;
    }

    IEnumerator CheckIfAlive()
    {
        while (true)
        {
            yield return _wait_005;

            //if (_Trans.position.z <= -10)
            //{
            //    _ps.Stop();
            //    _ps.Clear();
            //    _ps.time = 0;
            //    MapPoolManager.instance.Remove(gameObject, gameObject.name);
            //}

            if (_ps != null)
            {
                if (!_ps.IsAlive(true))
                {
                    _ps.Stop();
                    _ps.Clear();
                    _ps.time = 0;
                    MapPoolManager.instance.Remove(this.gameObject, this.gameObject.name);
                    break;
                }
            }
        }
    }
}

using UnityEngine;
using System.Collections;

public class FeverCollider : MonoBehaviour {
    public SphereCollider _boxcoll;
    Transform _Trans;
    // Use this for initialization
    void Start()
    {
        _Trans = transform;
    }

    //// Update is called once per frame
    //void Update ()
    //{
    //    if (GameManager.instance._IsFever)
    //    {
    //        _boxcoll.radius += Time.smoothDeltaTime * 1000.0f;

    //        if (_boxcoll.radius >= 2000.0f)
    //            _boxcoll.radius = 2000.0f;
    //    }
    //}

    public IEnumerator OnFeverSphere()
    {
        while (true)
        {
            //if (!GameManager.instance._IsFever)
            //    break;

            _boxcoll.radius += Time.smoothDeltaTime * 1000.0f;

            if (_boxcoll.radius >= 2000.0f)
            {
                _boxcoll.radius = 2000.0f;
                break;
            }

            yield return null;
        }
    }

    public IEnumerator OffFeverSphere()
    {
        yield return new WaitForSeconds(0.5f);

        _boxcoll.radius = 0.0f;
        gameObject.SetActive(false);

        //for (int i = 0; i < GameManager.instance._FeverObj.Count; i++)
        //{
        //    GameManager.instance._FeverObj[i].SetActive(false);
        //}
    }

    void OnTriggerEnter(Collider col)
    {
        //if (col.gameObject.CompareTag("EnemyCar"))
        //{
        //    col.gameObject.transform.root.gameObject.GetComponent<AI_Enemy>().ChangeState(AI_Base.AISTATE.DESTORY);
        //}

        if(col.gameObject.CompareTag("FeverItem"))
        {
            if (col.gameObject.GetComponent<FeverItem>()._IsCreate)
                return;

            if(_Trans.position.z < col.gameObject.GetComponent<FeverItem>()._Trans.position.z)
            { 
                GameManager.instance.CreateComponentItem(col.gameObject.GetComponent<FeverItem>()._Trans.position, true);
                col.gameObject.GetComponent<FeverItem>()._IsCreate = true;
            }
        }
    }
}

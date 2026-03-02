using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FeverPos : MonoBehaviour
{
    public List<FeverItem> _ItemList;
    protected GameManager _gameManagerInstance;
    // Use this for initialization
    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    //// Update is called once per frame
    //void Update () {

    //}

    IEnumerator CreateFeverItem()
    {
        yield return null;

        while(true)
        {
            if (!_gameManagerInstance._IsFever)
                yield break;

            for(int i = 0; i < _ItemList.Count; i++)
            {
                if (_ItemList[i]._IsCreate)
                    continue;
                else
                {

                }
            }
        }
    }
}

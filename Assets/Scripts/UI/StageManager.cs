using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StageManager : MonoBehaviour
{
    public List<StageBtn> _LBtn;

	// Use this for initialization
	void Start () {
        Init();

    }
	
	//// Update is called once per frame
	//void Update () {
	
	//}

    void Init()
    {
        for(int i = 0; i < _LBtn.Count; i++)
        {
            _LBtn[i]._mStageNum = i;
            _LBtn[i]._Num.text = (i + 1).ToString();
        }
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NextStageLoadMGR : MonoBehaviour
{
    public List<GameObject> _NumbersObj;

	// Use this for initialization
	void Start ()
    {
        ChangeNextStage(34, 35);
    }

    int temp_cur = 0;
    int temp_next = 0;
    //Vector3 temp_left = new Vector3(-5.0f, 0, 0);
    Vector3 temp_zero = new Vector3(0, 0, 0);
    Vector3 temp_right = new Vector3(5.0f, 0, 0);
    float temp_dTime = 0;

    Vector3 temp_curobjpos = new Vector3(0, 0, 0);
    Vector3 temp_nextobjpos = new Vector3(0, 0, 0);

    Transform _curTrans;
    Transform _nextTrans;

    public UIPanel _Coverpanel;

    public void ChangeNextStage(int curstage, int nextstage)
    {
        temp_cur = curstage - 1;
        temp_next = nextstage - 1;

        _curTrans = _NumbersObj[temp_cur].transform;
        _curTrans.localPosition = temp_zero;
        _NumbersObj[temp_cur].SetActive(true);

        _nextTrans = _NumbersObj[temp_next].transform;
        _nextTrans.localPosition = temp_right;
        _NumbersObj[temp_next].SetActive(true);

        StartCoroutine(OnAnimationLoding());
    }

    public void StartLoading(int curstage, int nextstage)
    {
        temp_cur = curstage - 1;
        temp_next = nextstage - 1;

        _curTrans = _NumbersObj[temp_cur].transform;
        _curTrans.localPosition = temp_zero;
        _NumbersObj[temp_cur].SetActive(true);

        _nextTrans = _NumbersObj[temp_next].transform;
        _nextTrans.localPosition = temp_right;
        _NumbersObj[temp_next].SetActive(true);

        StartCoroutine(OnAnimationLoding());
    }

    IEnumerator OnAnimationLoding()
    {
        yield return new WaitForSeconds(2.0f);

        float temp_al = 1.0f;

        while (true)
        {
            temp_al -= Time.smoothDeltaTime;
            _Coverpanel.alpha = temp_al;

            if (temp_al <= 0.0f)
                break;

            yield return null;
        }

        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            temp_dTime = Time.smoothDeltaTime * 2.0f;

            temp_curobjpos = _curTrans.localPosition;
            temp_curobjpos.x -= temp_dTime;

            temp_nextobjpos = _nextTrans.localPosition;
            temp_nextobjpos.x -= temp_dTime;

            if (temp_curobjpos.x <= -5)
                temp_curobjpos.x = -5;

            if (temp_nextobjpos.x <= 0)
                temp_nextobjpos.x = 0;

            if (temp_curobjpos.x == -5 && temp_nextobjpos.x == 0)
            {
                Debug.Log("로딩 시작");
                break;
            }

            _curTrans.localPosition = temp_curobjpos;
            _nextTrans.localPosition = temp_nextobjpos;

            yield return null;
        }
    }
}

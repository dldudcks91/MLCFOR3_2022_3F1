using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowPage : MonoBehaviour
{
    public Transform _HandTrans;
    Vector3 HandPos = new Vector3(0, 250, 0);
    //float temp_move = 0.0f;
    Vector3 temp_Ppos = new Vector3();
    public GameObject _SlowEfrfObj;
    public GameObject _LineObj;
    public bool _IsActive = false;
    // Use this for initialization
    void Start()
    {
        Init();
        StartCoroutine(OnSlowTutorial());
    }

    public void Init()
    {
        _IsActive = true;
        _HandTrans.localPosition = HandPos;
        _SlowEfrfObj.SetActive(false);
        _LineObj.SetActive(true);
    }

    public IEnumerator OnSlowTutorial()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            while (true)
            {
                temp_Ppos = _HandTrans.localPosition;
                temp_Ppos.y -= Time.smoothDeltaTime * 300.0f;
                _HandTrans.localPosition = temp_Ppos;

                if (temp_Ppos.y <= 0.0f)
                {
                    if (_IsActive)
                        SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_SLOW);

                    temp_Ppos.y = 0.0f;
                    _HandTrans.localPosition = temp_Ppos;
                    _SlowEfrfObj.SetActive(true);
                    _LineObj.SetActive(false);
                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(1.0f);

            _HandTrans.localPosition = HandPos;
            _SlowEfrfObj.SetActive(false);
            _LineObj.SetActive(true);

            yield return new WaitForSeconds(1.0f);

            yield return null;
        }
    }
}


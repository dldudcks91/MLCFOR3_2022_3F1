using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoosterPage : MonoBehaviour
{
    public Transform _HandTrans;
    Vector3 HandPos = new Vector3(0, 0, 0);
    //float temp_move = 0.0f;
    Vector3 temp_Ppos = new Vector3();
    public GameObject _BoosterEfrfObj;

    public LineRenderer _Trail;

    public bool _IsActive = false;

    // Use this for initialization
    void Start()
    {
        Init();
        StartCoroutine(OnBoosterTutorial());
    }

    public void Init()
    {
        _IsActive = true;
        _HandTrans.localPosition = HandPos;
        _BoosterEfrfObj.SetActive(false);
    }

    bool _issnd = true;
    public IEnumerator OnBoosterTutorial()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            while (true)
            {
                temp_Ppos = _HandTrans.localPosition;
                temp_Ppos.y += Time.smoothDeltaTime * 300.0f;
                _HandTrans.localPosition = temp_Ppos;

                if (temp_Ppos.y >= 250.0f)
                {
                    if (_IsActive && _issnd)
                    {
                        _issnd = false;
                        SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_BOOSTER);
                    }

                    temp_Ppos.y = 250.0f;
                    _HandTrans.localPosition = temp_Ppos;
                    _BoosterEfrfObj.SetActive(true);

                    _Trail.startWidth = 0.3f;
                    _Trail.endWidth = 0.3f;

                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(1.5f);

            _issnd = true;
            _HandTrans.localPosition = Vector3.zero;
            _BoosterEfrfObj.SetActive(false);
            _Trail.startWidth = 0.15f;
            _Trail.endWidth = 0.15f;

            yield return new WaitForSeconds(1.5f);


            yield return null;
        }
    }
}

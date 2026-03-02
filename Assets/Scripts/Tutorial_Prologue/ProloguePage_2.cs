using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProloguePage_2 : MonoBehaviour
{
    public GameObject _Smog1;
    public GameObject _Smog2;

    public GameObject _AmazObj;

    public GameObject _Body1;
    public GameObject _Body2;
    public GameObject _Body3;

    public GameObject _Text;
    public TypewriterEffect _TextEffect;
    // Use this for initialization
    void Start ()
    {
        init();
    }
	
    public void init()
    {
        _Smog1.SetActive(false);
        _Smog2.SetActive(false);

        _Body1.SetActive(true);
        _Body2.SetActive(false);
        _Body3.SetActive(false);

        _AmazObj.SetActive(false);
    }

    IEnumerator OnPencilWrite()
    {
        while (true)
        {
            if (!_TextEffect.isActive)
            {
                SoundManager.instance.PauseLoopSound();
                break;
            }

            yield return null;
        }
    }

    public void StartAnimation()
    {
        StartCoroutine(OnStartAnimation());
    }

    public IEnumerator OnStartAnimation()
    {
        _Smog1.SetActive(true);
        _Smog2.SetActive(true);

        _Text.SetActive(true);
        //  텍스트
        SoundManager.instance.UnPauseLoopSound();
        StartCoroutine(OnPencilWrite());

        yield return new WaitForSeconds(5.0f);

        _Body1.SetActive(false);
        _Smog1.SetActive(false);
        _Smog2.SetActive(false);

        _Body2.SetActive(true);
        _Body3.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(true);
        _Body3.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(false);
        _Body3.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(false);
        _Body3.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(true);
        _Body3.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(false);
        _Body3.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(true);
        _Body3.SetActive(false);
        yield return new WaitForSeconds(0.5f);

        _Body2.SetActive(false);
        _Body3.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        //  반짝
        SoundManager.instance.PlayEFM(PROLOGUECLIP.FIND_ITEM, 0.5f);

        _AmazObj.SetActive(true);
        yield return new WaitForSeconds(0.7f);
        //  반짝

        SoundManager.instance.PlayEFM(PROLOGUECLIP.FIND_ITEM, 0.5f);

        yield return new WaitForSeconds(0.7f);
        //  반짝

        SoundManager.instance.PlayEFM(PROLOGUECLIP.FIND_ITEM, 0.5f);

        yield return new WaitForSeconds(0.6f);

        PrologueManager.instance.NextPage();

        yield return null;
    }
}

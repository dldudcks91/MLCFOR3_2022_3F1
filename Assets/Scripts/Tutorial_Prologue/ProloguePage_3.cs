using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProloguePage_3 : MonoBehaviour
{
    public GameObject _Text;
    public TypewriterEffect _TextEffect;
    //// Use this for initialization
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public void StartAnimation()
    {
        StartCoroutine(OnStartAnimation());
    }

    IEnumerator OnPencilWrite()
    {
        while (true)
        {
            if (!_TextEffect.isActive)
            {
                SoundManager.instance.StopLoopSound();
                break;
            }

            yield return null;
        }
    }

    public IEnumerator OnStartAnimation()
    {
        _Text.SetActive(true);
        //  텍스트

        SoundManager.instance.UnPauseLoopSound();
        StartCoroutine(OnPencilWrite());


        yield return new WaitForSeconds(1.0f);
        
        //  반짝

        SoundManager.instance.PlayEFM(PROLOGUECLIP.MUBBLE, 0.5f);


        yield return new WaitForSeconds(2.0f);

        PrologueManager.instance.StartExit();
    }
}

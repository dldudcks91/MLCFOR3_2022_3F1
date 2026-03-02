using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarnUI : MonoBehaviour
{
    //public AI_Player _Ai_Player;

    private Material _Material;
    public GameObject _Texture;
    public bool _IsCreate = false;
    bool _IsFadeIn = true;

    void OnEnable()
    {
        if (_Material == null)
        {
            _Material = _Texture.GetComponent<Renderer>().material;
        }

        //if (_Ai_Player == null)
        //{
        //    _Ai_Player = GameManager.instance._Player.GetComponent<AI_Player>();
        //    StartCoroutine("PlayUIAnimation");
        //}
        //else
        //{
        //    StartCoroutine("PlayUIAnimation");
        //}

            StartCoroutine("PlayUIAnimation");

        //if (_IsCreate)
        //    StartCoroutine("PlayUIAnimation");
        //else
        //    _IsCreate = true;
    }

    //void Awake()
    //{

    //}

    //// Use this for initialization
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update () {

    //}

    IEnumerator PlayUIAnimation()
    {
        Color temp_Color = Color.white;
        float temp_a = 0.0f;

        while (true)
        {
            if (_IsFadeIn)
            {
                temp_a += Time.smoothDeltaTime * 3.0f;

                if (temp_a >= 1.0f)
                {
                    temp_a = 1.0f;
                    _IsFadeIn = false;
                }

                temp_Color.a = temp_a;

                _Material.SetColor("_Color", temp_Color);
            }
            else
            {
                //temp_Color.a -= Time.deltaTime * GameManager.instance._Player.GetComponent<AI_Player>().currentSpeed * 0.5f;
                temp_a -= Time.smoothDeltaTime * 3.0f;
                temp_Color.a = temp_a;

                _Material.SetColor("_Color", temp_Color);

                if (temp_a <= 0.0f)
                {
                    _IsFadeIn = true;
                }
            }

            yield return null;
        }

        //RemoveObj();
    }

    void RemoveObj()
    {
        StopCoroutine("PlayUIAnimation");
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MultiPage : CPage
{
    public UILabel _KeyText;

    public GameObject _MapObject;
    public UIPanel temp_panel;
    public GameObject _Camera;
    void OnEnable()
    {
        //temp_panel.Refresh();
        //TestAlpha();
        GameInfoManager.instance._IsPause = false;
        StartCoroutine(StartPageEvent());
        Init();
    }

    // Use this for initialization
    //void Start()
    //{
        
    //}

    void Init()
    {
        _KeyText.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();
    }

    //// Update is called once per frame
    //void Update () {

    //}

    //void TestAlpha()
    //{
    //    Renderer[] AllMaterial = _MapObject.GetComponentsInChildren<Renderer>();

    //    foreach (Renderer renderer in AllMaterial)
    //    {
    //        Material[] temp_material = renderer.materials;

    //        foreach (Material material in temp_material)
    //        {
    //            if (material.color != null)
    //            {
    //                Color temp_color = material.color;
    //                temp_color.a = 0.5f;
    //                material.color = temp_color;
    //            }
    //        }
    //    }

    //    //return null;
    //}

    protected override IEnumerator StartPageEvent()
    {
        _BackGround.alpha = 1.0f;
        _MapObject.SetActive(true);
        _Camera.SetActive(false);

        while (true)
        {
            _BackGround.alpha -= Time.smoothDeltaTime * 1.5f;

            if (_BackGround.alpha <= 0.0f)
            {
                break;
            }
            else if (_BackGround.alpha <= 0.95f)
            {
                _Camera.SetActive(true);
                //_MapObject.SetActive(true);
            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent()
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 2.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {

            }

            yield return null;
        }
    }

    protected override IEnumerator EndPageEvent(GameObject obj)
    {
        _BackGround.alpha = 0.0f;

        while (true)
        {
            _BackGround.alpha += Time.smoothDeltaTime * 4.0f;

            if (_BackGround.alpha >= 1.0f)
            {
                MainMenu.instance.EndPage(gameObject);
                
                break;
            }
            else if (_BackGround.alpha >= 0.7f)
            {
                if(!obj.activeSelf)
                    obj.SetActive(true);
            }

            yield return null;
        }
    }

//    public void OnBackPage()
//    {
//        if (GameInfoManager.instance._IsOnline)
//        {

//#if !UNITY_EDITOR && UNITY_ANDROID
//                    PhotonProtocol.instance.LeaveRoom();
//#elif UNITY_EDITOR

//#endif
//        }

//        GetComponent<LobbyCamera>().CancelSeach();

//        MainMenu.instance.ChangeMainTitlePage();
//    }
}

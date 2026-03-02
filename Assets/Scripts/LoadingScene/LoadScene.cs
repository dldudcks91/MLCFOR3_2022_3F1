using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    public UISprite slider;
    //bool IsDone = false;
    //float fTime = 0f;
    AsyncOperation async_operation;
    public UILabel _text;

    void Start()
    {
        StartCoroutine(StartGame());
    }

    //void Update()
    //{
    //    fTime += Time.deltaTime;
    //    slider.fillAmount = fTime;

    //    if (fTime >= 5)
    //    {
    //        async_operation.allowSceneActivation = true;
    //    }
    //}

    WaitForSeconds _wait = new WaitForSeconds(1.0f);
    //public IEnumerator StartLoad(string strSceneName)
    //{
    //    yield return _wait;

    //    async_operation = Application.LoadLevelAsync(strSceneName);
    //    async_operation.allowSceneActivation = false;

    //    if (IsDone == false)
    //    {
    //        IsDone = true;

    //        while (async_operation.progress < 0.9f)
    //        {
    //            slider.fillAmount = async_operation.progress;
    //            _text.text = async_operation.progress + " %";

    //            yield return true;
    //        }
    //    }
    //}

    IEnumerator StartGame()
    {
        slider.fillAmount = 0.0f;
        _text.text = string.Format("0%");

        yield return _wait;

        AsyncOperation async = SceneManager.LoadSceneAsync("NewInGame");
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            float temp_progress = async.progress;


            slider.fillAmount = temp_progress;
            int temp_persent = (int)(temp_progress * 100);
            _text.text = string.Format("{0}%", temp_persent.ToString());


            if(temp_progress == 0.9f)
            {
                slider.fillAmount = 1.0f;
                _text.text = "100%";

                yield return _wait;

                async.allowSceneActivation = true;
            }

            yield return true;
        }

        yield return _wait;
    }
}

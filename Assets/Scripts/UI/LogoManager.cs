using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LogoManager : MonoBehaviour
{
    public UITexture _LogoBackGround;
    public UITexture _Logo;

	// Use this for initialization
	void Start () {
        StartCoroutine(PlayLogo());
	}
	
	//// Update is called once per frame
	//void Update () {
	
	//}

    IEnumerator PlayLogo()
    {
        float temp_alpha = 0.0f;

        while(true)
        {
            temp_alpha += Time.smoothDeltaTime * 2.0f;
            _Logo.alpha = temp_alpha;

            if (temp_alpha >= 1.0f)
            {
                _Logo.alpha = 1.0f;
                break;
            }

            yield return null;
        }

        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            temp_alpha -= Time.smoothDeltaTime * 2.0f;
            _Logo.alpha = temp_alpha;

            if (temp_alpha <= 0.0f)
                break;

            yield return null;
        }

        SceneManager.LoadScene("Main");
    }
}

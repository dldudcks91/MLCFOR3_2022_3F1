using UnityEngine;
using System.Collections;

public class ToastPopup : MonoBehaviour
{
    public UIPanel _nPanel;
    public float _Delay = 0.85f;

    void OnEnable()
    {
        StartCoroutine(AnimationAlpha());
    }

    IEnumerator AnimationAlpha()
    {
        float temp_alpha = 0.0f;

        while (true)
        {
            temp_alpha += Time.smoothDeltaTime * 16.0f;
            _nPanel.alpha = temp_alpha;

            if (temp_alpha >= 1.0f)
            {
                _nPanel.alpha = 1.0f;
                break;
            }

            yield return null;
        }

        yield return new WaitForSeconds(_Delay);

        while (true)
        {
            temp_alpha -= Time.smoothDeltaTime * 16.0f;
            _nPanel.alpha = temp_alpha;

            if (temp_alpha <= 0.0f)
                break;

            yield return null;
        }

        gameObject.SetActive(false);
    }
}

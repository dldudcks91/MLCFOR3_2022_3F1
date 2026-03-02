using UnityEngine;
using System.Collections;

public class creditsScroller : MonoBehaviour
{
    //UIScrollView scrollView;
    //UIPanel _myPanel;
    //public float textMaxOffset = 3500f;//roughly a 100 line of text
    //public float scrollSpeed = -1f;//negative speed for text scrolling from down to up

    //void Start()
    //{
    //    scrollView = GetComponent<UIScrollView>();
    //    _myPanel = GetComponent<UIPanel>();
    //}

    //void Update()
    //{
    //    scrollView.Scroll(Time.deltaTime * scrollSpeed);
    //    if (_myPanel.clipOffset.y < -(textMaxOffset))
    //    {
    //        scrollView.Scroll(0);
    //        scrollView.ResetPosition();
    //    }
    //}


    public Transform _Label;
    public float textMaxOffset = 3500f;//roughly a 100 line of text
    public float scrollSpeed = -1f;//negative speed for text scrolling from down to up

    void OnEnable()
    {
        temp_Curpos = temp_Initpos;

        StartCoroutine(OnCreditAnimation());
    }

    void OnDisable()
    {
        _Label.localPosition = temp_Initpos;
    }

    float temp_dTime = 0;
    Vector3 temp_Initpos = new Vector3(0, -1021.0f, 0);
    //Vector3 temp_Finalpos = new Vector3(0, 1350.0f, 0);
    Vector3 temp_Curpos = new Vector3(0, 0, 0);

    IEnumerator OnCreditAnimation()
    {
        yield return new WaitForSeconds(2.0f);

        while (true)
        {
            temp_dTime = Time.smoothDeltaTime;
            temp_Curpos.y += temp_dTime * 100.0f;

            _Label.localPosition = temp_Curpos;

            if (temp_Curpos.y >= 1040.0f)
            {
                _Label.localPosition = temp_Initpos;
                temp_Curpos = temp_Initpos;
            }

            yield return null;
        }
    }
}

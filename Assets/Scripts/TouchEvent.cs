using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchEvent : MonoBehaviour
{
    delegate void listener(ArrayList touches);
    event listener touchBegin, touchMove, touchEnd;

	// Use this for initialization
	void Start ()
    {
        touchBegin += (touches) => { Debug.Log("begin"); };
        touchEnd += (touches) => { Debug.Log("End"); };
        touchMove += (touches) => { Debug.Log("Move"); };
    }
	
	// Update is called once per frame
	void Update ()
    {
        int count = Input.touchCount;
        if (count == 0) return;

        //  이벤트를 체크할 플래그
        bool begin, move, end;
        begin = move = end = false;

        //  인자로 보낼 ArryList;
        ArrayList result = new ArrayList();

        for (int i = 0; i < count; i++)
        {
            Touch touch = Input.GetTouch(i);
            result.Add(touch);  //  보낼 인자에 추가
            if (touch.phase == TouchPhase.Began && touchBegin != null)
                begin = true;
            else if (touch.phase == TouchPhase.Moved && touchMove != null)
                move = true;
            else if (touch.phase == TouchPhase.Ended && touchEnd != null)
                end = true;
        }

        //  포인트중 하나라도 상태를 가졌다면..
        if (begin)
            touchBegin(result);
        if (end)
            touchEnd(result);
        if (move)
            touchMove(result);
	}
}

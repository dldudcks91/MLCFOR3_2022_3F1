using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class RightBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public AI_Player _player;
    public bool buttonDown = false;
    protected GameManager _gameManagerInstance;

    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    //public Transform player; // Drag your player here
    private Vector2 fp; // first finger position
    private Vector2 lp; // last finger position

    //void Update()
    //{
    //    foreach (Touch touch in Input.touches)
    //    {
    //        if (touch.phase == TouchPhase.Began)
    //        {
    //            fp = touch.position;
    //            lp = touch.position;
    //        }
    //        if (touch.phase == TouchPhase.Moved)
    //        {
    //            lp = touch.position;
    //        }
    //        if (touch.phase == TouchPhase.Ended)
    //        {
    //            if ((fp.x - lp.x) > 80) // left swipe
    //            {
    //                //player.Rotate(0, -90, 0);
    //            }
    //            else if ((fp.x - lp.x) < -80) // right swipe
    //            {
    //                //player.Rotate(0, 90, 0);
    //            }
    //            else if ((fp.y - lp.y) < -80) // up swipe
    //            {
    //                // add your jumping code here
    //            }
    //        }
    //    }
    //}

    void Update()
    {
        if (buttonDown)
        {
            if (_player.state == AI_Base.AISTATE.SLIP)
            {
                if (_player.escapeRight == _player.escapeLeft || _player.escapeRight == _player.escapeLeft - 1)
                    _player.escapeRight++;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("OnBeginDrag");
        //fp = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("OnDrag");
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //Debug.Log("OnEndDrag");
        //lp = eventData.position;

        //if ((fp.y - lp.y) < -80) // up swipe
        //{
        //    float temp_Angle = GetDirectionAngle(fp, lp);

        //    if (temp_Angle < 60.0f && temp_Angle > -60.0f)
        //    {
        //        _player.Direct = (GetDirectionAngle(fp, lp) * 0.005f);
        //        _player.ChangeState(AI_Base.AISTATE.DASH);
        //    }
        //}
    }

    //static float GetDirectionAngle(float x1, float y1, float x2, float y2)
    static float GetDirectionAngle(Vector2 fp, Vector2 lp)
    {
        lp.x -= fp.x;
        lp.y -= fp.y;

        //float Angle = D3DXToDegree( atan2(y2, x2) );
        float Angle = Mathf.Atan2(lp.y, lp.x) * 57.3f;

        if (0 > Angle)
            Angle += 360;

        if (Angle > 90.0f)
        {
            Angle -= 90.0f;
            Angle = -Angle;
        }

        Debug.Log("Angle : " + Angle.ToString());
        return Angle;
    }

    public void OnPointerDown(PointerEventData ped)
    {
        _gameManagerInstance._touch += 1;

        if (_gameManagerInstance._IsClearDirection)
            return;

        if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
            return;

        buttonDown = true;

        if (_player.IsLeft)
            _player.preLeft = true;

        _player.IsClick = true;
        _player.IsLeft = false;

        _gameManagerInstance._IsMoving = true;

        if (!GameInfoManager.instance._IsNoOilFray && !_player._IsDie)
            _gameManagerInstance.CurFuel -= 1;

        //  업적 정보 갱신
        GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);

        _player.IsRight = true;
        _player.preRight = true;
    }
    public void OnPointerUp(PointerEventData ped)
    {
        if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
            return;

        buttonDown = false;
        _player.preRight = false;

        if (_player.preLeft)
        {
            _player.IsClick = true;
            _player.IsRight = false;

            _gameManagerInstance._IsMoving = true;
            if (!_gameManagerInstance._IsFever && !_player._IsDie)
                _gameManagerInstance.CurFuel -= 1;

            _player.IsLeft = true;
            _player.preLeft = false;
        }
        else
        {
            if (_player.state == AI_Base.AISTATE.SLIP)
            {

            }
            else
            {
                _player.IsClick = false;
                _player.IsRight = false;

                _gameManagerInstance._IsMoving = false;
            }
        }
    }

    public void ResetInfo()
    {
        buttonDown = false;
        _player.preRight = false;
        _player.IsClick = false;
        _player.IsRight = false;
        _player.IsLeft = false;
        _player.preLeft = false;
        _gameManagerInstance._IsMoving = false;
    }
}

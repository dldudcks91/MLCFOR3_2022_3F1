using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeMotions : MonoBehaviour
{
    // const
    public const string RIGHT = "Right";
    public const string DOWN = "Down";
    public const string LEFT = "Left";
    public const string UP = "Up";
    // delegate

    public AI_Player _player;

    // variable
    private Vector2 touchStartPos;
    private bool touchStarted;
    private float minSwipeDistancePixels = 300f;
    private float minSwipeDistancePixelsForBreak = 300f;
    //private float maxSwipeDistancePixels = 1500f;

    bool _IsBoosterOn = false;
    bool _IsSlowOn = false;

    private GameManager _gameManagerInstance;

    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Insert)) { OnBoosterSkill(); ; } //  자석 스킬
        if (Input.GetKeyUp(KeyCode.Home)) { OnSlowSkill(); } //  자석 스킬

        if (!_gameManagerInstance._IsFever)
        {
            if (Input.touchCount > 0)
            {
                var touch = Input.touches[0];

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        touchStarted = true;
                        touchStartPos = touch.position;
                        break;
                    case TouchPhase.Ended:
                        if (touchStarted)
                        {
                            Swipe(touch);
                            touchStarted = false;
                        }
                        break;
                    case TouchPhase.Canceled:
                        touchStarted = false;
                        break;
                    case TouchPhase.Stationary:
                        break;
                    case TouchPhase.Moved:
                        break;
                }
            }
        }
    }

    public void Init()
    {
        if (UserDataManager.instance._UserInfo._BoosterLevel == 0)
            _IsBoosterOn = false;
        else
            _IsBoosterOn = true;

        if (UserDataManager.instance._UserInfo._SlowLevel == 0)
            _IsSlowOn = false;
        else
            _IsSlowOn = true;
    }

    public void OnSlowSkill()
    {
        if (_gameManagerInstance._CurBreakVal >= 3.0f)
        {
            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_SLOW);
            _gameManagerInstance.IsSlowly = true;
        }
    }

    public void OnBoosterSkill()
    {
        if (_gameManagerInstance._CurInvincibility >= 3.0f)
        {
            SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_BOOSTER);
            //  
            SoundManager.instance.PlayEFMForVolme(UEFFCLIP.EFF_SKILL_BOOSTER_2);

            _gameManagerInstance._IsInvincibility = true;
        }
    }

    private void Swipe(Touch touch)
    {
        if (_gameManagerInstance._IsInvincibility || _gameManagerInstance.IsSlowly)
            return;

        if (GameInfoManager.instance._IsPause || _gameManagerInstance._IsFever)
            return;

        if (_gameManagerInstance._IsFeverSkill)
            return;

        if (_gameManagerInstance._PlayerAI.GetCurState() == AI_Base.AISTATE.ACCIDENT)
            return;

        if (_gameManagerInstance._PlayerAI.GetCurState() == AI_Base.AISTATE.SLIP)
            return;

        if (_gameManagerInstance._PlayerAI._IsDie)
            return;

        if (_gameManagerInstance._IsClearDirection)
            return;

        var lastPos = touch.position;
        var temp_ud = lastPos.y - touchStartPos.y; 
         var distance = Vector2.Distance(lastPos, touchStartPos);
        //Debug.Log("distance : " + distance.ToString());
        //Debug.Log("XX find : " + lastPos.x.ToString());

        if (temp_ud < 0)    //  브레이크
        {
            if (!_IsSlowOn)
                return;

            if (distance > minSwipeDistancePixelsForBreak)
                OnSlowSkill();
        }
        else    //  무적
        {
            if (!_IsBoosterOn)
                return;

            if (distance > minSwipeDistancePixels)
                OnBoosterSkill();
        }

        //if (temp_ud < 0)    //  무적
        //{
        //    if (distance > minSwipeDistancePixels)
        //    {
        //        StartCoroutine(OnInvincibilitySkill());
        //    }
        //}
        //else    //  대시
        //{
        //    if (distance > minSwipeDistancePixels)
        //    {
        //        float dy = lastPos.y - touchStartPos.y;
        //        float dx = lastPos.x - touchStartPos.x;

        //        //float angle = Mathf.Rad2Deg * Mathf.Atan2(dx, dy);
        //        //angle = (360 + angle - 45) % 360;

        //        float angle = Mathf.Atan2(dy, dx) * 57.2957795f;
        //        Debug.Log("Angle_o : " + angle.ToString());
        //        if (0 > angle)
        //            angle += 360;
        //        Debug.Log("Angle_360 : " + angle.ToString());
        //        if (angle > 90.0f)
        //        {
        //            angle -= 90.0f;
        //            angle = -angle;
        //        }

        //        Debug.Log("Angle_last : " + angle.ToString());

        //        if (angle < 0)
        //        {
        //            _player._left = true;

        //            if (angle > -45)
        //            {
        //                //_player.Direct = 1 - (angle * 0.005f);
        //                _player.Direct = 0.6f - Mathf.Abs(angle * 0.0075f);
        //                Debug.Log("Diret : " + _player.Direct.ToString());
        //                _player.ChangeState(AI_Base.AISTATE.DASH);
        //            }
        //        }
        //        else
        //        {
        //            _player._left = false;

        //            if (angle > 45)
        //            {
        //                //_player.Direct = 1 - (angle * 0.005f);
        //                _player.Direct = 0.6f - Mathf.Abs(angle * 0.0075f);
        //                Debug.Log("Diret : " + _player.Direct.ToString());
        //                _player.ChangeState(AI_Base.AISTATE.DASH);
        //            }
        //        }
        //    }
        //}
    }
}

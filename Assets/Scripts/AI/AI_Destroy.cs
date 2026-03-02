using UnityEngine;
using System.Collections;

public class AI_Destroy : AI_Enemy
{
    //protected override void stateGlobal()
    //{
    //    base.stateGlobal();
    //}


    void OnCollisionEnter(Collision col)
    {
        GameObject temp_Obj = col.gameObject;

        if (temp_Obj.CompareTag("MultiCar"))
        {
            // Effect
            _gameManagerInstance.ShowCrushEffedct(temp_Obj.transform);
        }

        if (temp_Obj.CompareTag("Player"))
        {
            if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
            {
                if (_gameManagerInstance._IsInvincibility)
                {
                    _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                }
                else
                {
                    _gameManagerInstance.BtnReset();

                    _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                    _gameManagerInstance.OnTimeUIScale();

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#elif UNITY_EDITOR || UNITY_IOS
                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#endif
                    //  유저 정보 크러시 증가
                    GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                    // Effect
                    _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

                    if (Trans.localPosition.x > col.gameObject.transform.localPosition.x)
                        _Ai_Player.IsRightAvoid = false;
                    else
                        _Ai_Player.IsRightAvoid = true;

                    if (_gameManagerInstance._IsFever)
                    {
                        _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                    }
                    else
                    {
                        _Ai_Player.ChangeState(AISTATE.ACCIDENT);
                    }

                    GameCamera.instance.HitShake();
                }
            }
            else
            {
                if (_gameManagerInstance._IsInvincibility)
                {
                    _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                }
                else
                {
                    GameCamera.instance.HitShake();

                    if (_gameManagerInstance._IsFever)
                    {
                        _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                    }
                    else
                    {
                        _Ai_Player.ChangeState(AISTATE.DESTORY);
                    }
                }
            }
        }

        if (temp_Obj.CompareTag("Enemy"))
        {
            temp_Obj.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
        }
    }
}

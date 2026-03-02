using UnityEngine;
using System.Collections;

public class AI_Slip : AI_Enemy
{
    //protected override void stateGlobal()
    //{
    //    base.stateGlobal();
    //}

    void OnCollisionEnter(Collision col)
    {
        if (_IsWatched)
            return;

        GameObject temp_ColObj = col.gameObject;

        if (temp_ColObj.CompareTag("MultiCar"))
        {
            // Effect
            //_gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

            if (Trans.localPosition.x > temp_ColObj.transform.localPosition.x)
                _gameManagerInstance.AddHelpHud(temp_ColObj.transform, false);
            else
                _gameManagerInstance.AddHelpHud(temp_ColObj.transform, true);
        }

        if (temp_ColObj.CompareTag("Player"))
        {
            AI_Player temp_ColComponent = temp_ColObj.GetComponent<AI_Player>();

            if (GameInfoManager.instance._GameMode == GameMode.MULTIPLAY)
            {
                if (_gameManagerInstance._IsInvincibility)
                {
                    _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                }
                else
                {
                    //GameManager.instance.BtnReset();
                    //GameManager.instance.StageTime -= GameManager.instance._ReduceTime;

                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_LONG);
#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_HEY);
#elif UNITY_EDITOR || UNITY_IOS
                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_HEY);
#endif
                    //  유저 정보 크러시 증가
                    GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                    if (Trans.position.x > _PlayerCar.position.x)
                    {
                        Debug.Log(string.Format("PlayerPosX : {0}", _PlayerCar.position.x));
                        Debug.Log(string.Format("EnemyCarPosX : {0}", Trans.position.x));
                        Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!  Left  !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

                        Trans.Translate(-0.1f, 0, 0);
                        temp_ColComponent.IsRightSlip = true;
                        _gameManagerInstance.AddHelpHud(_PlayerCar, true);
                    }
                    else
                    {
                        Debug.Log(string.Format("PlayerPosX : {0}", _PlayerCar.position.x));
                        Debug.Log(string.Format("EnemyCarPosX : {0}", Trans.position.x));
                        Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!  Right  !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

                        Trans.Translate(0.1f, 0, 0);
                        temp_ColComponent.IsRightSlip = false;
                        _gameManagerInstance.AddHelpHud(_PlayerCar, false);
                    }

                    temp_ColComponent.ChangeState(AISTATE.SLIP);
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
                    _gameManagerInstance.BtnReset();

                    _IsWatched = true;

                    _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                    _gameManagerInstance.OnTimeUIScale();

                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_LONG);
#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_HEY);
#elif UNITY_EDITOR || UNITY_IOS
                    SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_HEY);
#endif

                    //  유저 정보 크러시 증가
                    GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                    if (Trans.localPosition.x > _PlayerCar.localPosition.x)
                    {
                        Trans.Translate(-0.1f, 0, 0);

                        //temp_ColComponent.IsRightSlip = true;
                        //_gameManagerInstance.AddHelpHud(_PlayerCar, true);

                        temp_ColComponent.IsRightSlip = false;
                        _gameManagerInstance.AddHelpHud(_PlayerCar, false);
                    }
                    else
                    {
                        Trans.Translate(0.1f, 0, 0);

                        //temp_ColComponent.IsRightSlip = false;
                        //_gameManagerInstance.AddHelpHud(_PlayerCar, false);

                        temp_ColComponent.IsRightSlip = true;
                        _gameManagerInstance.AddHelpHud(_PlayerCar, true);
                    }

                    if (_gameManagerInstance._IsFever)
                        _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                    else
                        temp_ColComponent.ChangeState(AISTATE.SLIP);

                    GameCamera.instance.HitShake();
                }
            }
        }

        //if (col.gameObject.CompareTag("EnemyCar"))
        //{
        //    if (Trans.localPosition.x > col.gameObject.transform.localPosition.x)
        //        col.gameObject.GetComponent<AI_Enemy>().IsRightSlip = false;
        //    else
        //        col.gameObject.GetComponent<AI_Enemy>().IsRightSlip = true;

        //    col.gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.SLIP);
        //}
    }
}

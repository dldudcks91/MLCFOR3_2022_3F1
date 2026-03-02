using UnityEngine;
using System.Collections;

public class AI_Slow : AI_Enemy
{
    //protected override void stateGlobal()
    //{
    //    base.stateGlobal();
    //}

    int temp_CrashCnt = -1;

    void OnCollisionEnter(Collision col)
    {
        GameObject temp_ColObj = col.gameObject;

        if (temp_ColObj.CompareTag("MultiCar"))
        {
            // Effect
            _gameManagerInstance.ShowCrushEffedct(temp_ColObj.transform);
        }

        if (temp_ColObj.CompareTag("Player"))
        {
            if (_Ai_Player._MultiSlipState)
            {
                //_gameManagerInstance._leftBtn.ResetInfo();
                //_gameManagerInstance._rightBtn.ResetInfo();

                _gameManagerInstance.BtnReset();
            }

            if (_gameManagerInstance._IsInvincibility)
            {
                _Ai_Enemy.ChangeState(AISTATE.DESTORY);
            }
            else
            {
                //GameManager.instance.BtnReset();

                _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                _gameManagerInstance.OnTimeUIScale();

#if !UNITY_EDITOR && UNITY_ANDROID
                            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#endif

                //  유저 정보 크러시 증가
                GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);
#if ACHIEVEMENT
                //  업적 (조심해!)
                if (!UserDataManager.instance._UserInfo.achievement_achi_09_6)
                {
                    temp_CrashCnt = UserDataManager.instance._UserInfo._TotalCrashCnt + GameInfoManager.instance._TempUserInfo._CrashCnt;
#if !UNITY_EDITOR && UNITY_ANDROID
                if (!UserDataManager.instance._UserInfo.achievement_achi_09_6 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_6); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__vi); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_5 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_5);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__v_2); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_4 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_4);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__iv_2); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_3 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_3);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__iii_2); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_2 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_2);GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__ii_2); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_1 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__i_2); }
#elif !UNITY_EDITOR && UNITY_IOS
                if (!UserDataManager.instance._UserInfo.achievement_achi_09_6 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_6); AGCManager.instance.SetAchievements("becareful_VI"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_5 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_5); AGCManager.instance.SetAchievements("becareful_V"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_4 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_4); AGCManager.instance.SetAchievements("becareful_IV"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_3 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_3); AGCManager.instance.SetAchievements("becareful_III"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_2 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_2); AGCManager.instance.SetAchievements("becareful_II"); }
                else if (!UserDataManager.instance._UserInfo.achievement_achi_09_1 && temp_CrashCnt >= UserDataManager.instance.achievement_achi_09_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.BECAREFUL_1); AGCManager.instance.SetAchievements("becareful_I"); }
#elif UNITY_EDITOR

#endif
                }
#endif
                // Effect
                _gameManagerInstance.ShowCrushEffedct(_PlayerCar);

                if (Trans.position.x > _PlayerCar.position.x)
                {
                    Debug.Log(string.Format("PlayerPosX : {0}", _PlayerCar.position.x));
                    Debug.Log(string.Format("EnemyCarPosX : {0}", Trans.position.x));
                    Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!  Left  !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

                    Trans.Translate(0.1f, 0, 0);
                    _Ai_Player.IsRightAvoid = false;
                }
                else
                {
                    Debug.Log(string.Format("PlayerPosX : {0}", _PlayerCar.position.x));
                    Debug.Log(string.Format("EnemyCarPosX : {0}", Trans.position.x));
                    Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!  Right  !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

                    Trans.Translate(-0.1f, 0, 0);
                    _Ai_Player.IsRightAvoid = true;
                }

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

        //if (col.gameObject.CompareTag("EnemyCar"))
        //{
        //    if (Trans.localPosition.x > col.gameObject.transform.localPosition.x)
        //        col.gameObject.GetComponent<AI_Enemy>().IsRightAvoid = false;
        //    else
        //        col.gameObject.GetComponent<AI_Enemy>().IsRightAvoid = true;

        //    col.gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.ACCIDENT);
        //}
    }
}

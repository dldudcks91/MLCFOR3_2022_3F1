using UnityEngine;
using System.Collections;

public class AI_Ads : AI_Enemy
{
    //protected override void stateGlobal()
    //{
    //    base.stateGlobal();
    //}

    void OnCollisionEnter(Collision col)
    {
        if (_IsWatched)
            return;

        GameObject temp_Obj = col.gameObject;

        if (temp_Obj.CompareTag("MultiCar"))
        {
            // Effect
            _gameManagerInstance.ShowCrushEffedct(temp_Obj.transform);
        }

        if (temp_Obj.CompareTag("Player"))
        {
            if (_gameManagerInstance._IsInvincibility)
            {
                _Ai_Enemy.ChangeState(AISTATE.DESTORY);
            }
            else
            {
                //_gameManagerInstance.BtnReset();

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_SLIDE_SHORT);
#endif

                _gameManagerInstance.StageTime -= _gameManagerInstance._ReduceTime;
                _gameManagerInstance.OnTimeUIScale();

                //  유저 정보 크러시 증가
                GameInfoManager.instance.SetUserInfo(UserInfoType.CRASHCOUNT, 1);

                // Effect
                _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);

                if (Trans.position.x > col.gameObject.transform.position.x)
                {
                    Trans.Translate(0.1f, 0, 0);
                    _Ai_Player.IsRightAvoid = false;
                }
                else
                {
                    Trans.Translate(-0.1f, 0, 0);
                    _Ai_Player.IsRightAvoid = true;
                }

                if (_gameManagerInstance._IsFever)
                    _Ai_Enemy.ChangeState(AISTATE.DESTORY);
                else
                    _Ai_Player.ChangeState(AISTATE.ACCIDENT);

                GameCamera.instance.HitShake();
                ShowADs();
            }
        }
    }

    void ShowADs()
    {
        // TODO: 광고 SDK 연결 후 아래 주석 해제
        // 현재 광고 미연결 상태 — 충돌 효과(시간 감소, ACCIDENT)만 적용하고 게임 계속 진행
        return;

        if (NetworkManager.instance.CheckNetwork())
        {
            _IsWatched = true;
            _gameManagerInstance._IsGamePlaying = false;
            _gameManagerInstance._IsGameStop = true;

            //SoundManager.instance._bgmStorage1.volume = 0;
            //SoundManager.instance._bgmStorage2.volume = 0;

            //Time.timeScale = 0.0f;
            NoticePopup.instance.ADsPause = "Test";
            _gameManagerInstance.ResetADsPostEvent();

            //  광고차 광고 시청
            //ADsManager.instance.ShowADsCarCrushAds(ADsManager.ADsTYPE.ADSCAR);   //  광고시청
        }
        else
        {
            //  네트워크가 연결이 안 되어 있다면 그냥 패스, 키는 주지 않음
        }

//#if !UNITY_EDITOR && UNITY_ANDROID
//        if (NetworkManager.instance.CheckNetwork())
//        {
//            _IsWatched = true;
//            _gameManagerInstance._IsGamePlaying = false;
//            _gameManagerInstance._IsGameStop = true;
//            //Time.timeScale = 0.0f;
//            NoticePopup.instance.ADsPause = "Test";
//            _gameManagerInstance.ResetADsPostEvent();

//            ADsManager.instance.ShowADsCarCrushAds(ADsManager.ADsTYPE.ADSCAR);   //  광고시청
//        }
//        else
//        {
//            //  네트워크가 연결이 안 되어 있다면 그냥 패스, 키는 주지 않음
//        }
//#elif (UNITY_IOS || UNITY_IPHONE) && !UNITY_EDITOR
//        if (NetworkManager.instance.CheckNetwork())
//        {
//            _IsWatched = true;
//            _gameManagerInstance._IsGamePlaying = false;
//            _gameManagerInstance._IsGameStop = true;
//            //Time.timeScale = 0.0f;
//            NoticePopup.instance.ADsPause = "Test";
//            _gameManagerInstance.ResetADsPostEvent();

//            ADsManager.instance.ShowADsCarCrushAds(ADsManager.ADsTYPE.ADSCAR);   //  광고시청
//        }
//        else
//        {
//            //  네트워크가 연결이 안 되어 있다면 그냥 패스, 키는 주지 않음
//        }
//#elif UNITY_EDITOR
//        Debug.Log("Not ADs...");
//#endif
    }
}

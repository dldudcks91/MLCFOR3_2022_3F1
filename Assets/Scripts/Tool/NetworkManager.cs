using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkManager : MonoSingleton<NetworkManager>
{
    public bool CheckNetwork()
    {
        NetworkReachability temp_NR = Application.internetReachability;

        switch (temp_NR)
        {
            case NetworkReachability.NotReachable: { return false; }
            case NetworkReachability.ReachableViaCarrierDataNetwork:
            case NetworkReachability.ReachableViaLocalAreaNetwork: { return true; }
        }

        return false;
    }

    public void RenewalUserKeyData(bool IsNoADs)
    {
        if (GameInfoManager.instance._TempUserKeyInfo._IsSaved)
        {
            Debug.Log("SkillUnLock...........2");

            UserDataManager.instance.RenewalUserInfoForShop(IsNoADs); //  정보 갱신
        }
    }

    public void EenewalUserData()
    {
        if (GameInfoManager.instance._TempUserInfo._IsSaved)
        {
            if (!GameInfoManager.instance._PauseExitGame)
                AnalyticsManager.instance.SendStageData();  //  유니티 애널리틱스 기록
            else
                GameInfoManager.instance._PauseExitGame = false;
                UserDataManager.instance.RenewalUserInfo(); //  정보 갱신
        }

        //        if (GameInfoManager.instance._TempUserInfo._IsSaved)
        //        {
        //            if (!GameInfoManager.instance._PauseExitGame)
        //                AnalyticsManager.instance.SendStageData();  //  유니티 애널리틱스 기록
        //            else
        //                GameInfoManager.instance._PauseExitGame = false;

        //            UserDataManager.instance.RenewalUserInfo(); //  정보 갱신

        //            GameInfoManager.instance.SaveGame();    //  클라우드 정보 갱신(리더보드, 업적)

        //            //GameInfoManager.instance._TempUserInfo = new StageClearedUserInfo();
        //        }
    }

    public void RenewalUserDataForMulti(bool value)
    {
        if (GameInfoManager.instance._TempMultiUserInfo._IsSaved)
        {
            UserDataManager.instance.RenewalUserInfoForMulti(value); //  정보 갱신
        }
    }

    //    public void RenewalUserDataForMulti(bool value)
    //    {
    //        if (GameInfoManager.instance._TempMultiUserInfo._IsSaved)
    //        {
    //            UserDataManager.instance.RenewalUserInfoForMulti(value); //  정보 갱신

    //            GameInfoManager.instance.SaveGame();    //  클라우드 정보 갱신(리더보드, 업적)

    //            Debug.Log("MUL = Multi User Data Save !!! -------------- 3");
    //        }
    //    }

    //    public void RenewalUserDataForSkill(SKILLTYPE type, bool IsLock)
    //    {
    //        if (GameInfoManager.instance._TempUserKeyInfo._IsSaved)
    //        {
    //            Debug.Log("SkillUnLock...........2");
    //            UserDataManager.instance.RenewalUserInfoForSkill(type, IsLock); //  정보 갱신
    //#if NO_DB

    //#else
    //            GameInfoManager.instance.SaveGame();    //  클라우드 정보 갱신(리더보드, 업적)
    //#endif
    //        }
    //    }

    public void RenewalUserDataForSkill(SKILLTYPE type, bool IsLock)
    {
        if (GameInfoManager.instance._TempUserKeyInfo._IsSaved)
        {
            Debug.Log("SkillUnLock...........2");
            UserDataManager.instance.RenewalUserInfoForSkill(type, IsLock); //  정보 갱신
        }
    }

    //    public void RenewalUserDataForInfinity()
    //    {
    //        if (GameInfoManager.instance._TempUserInfiInfo._IsSaved)
    //        {
    //            UserDataManager.instance.RenewalUserDataForInfinity();
    //            GameInfoManager.instance.SaveGame();    //  클라우드 정보 갱신(리더보드, 업적)
    //        }
    //    }

    public void RenewalUserDataForInfinity()
    {
        if (GameInfoManager.instance._TempUserInfiInfo._IsSaved)
        {
            UserDataManager.instance.RenewalUserDataForInfinity();
        }
    }
}

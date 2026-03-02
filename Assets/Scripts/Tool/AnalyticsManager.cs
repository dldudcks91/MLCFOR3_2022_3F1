using UnityEngine;
using System.Collections;
using UnityEngine.Analytics;
using System.Collections.Generic;

public class AnalyticsManager : MonoSingleton<AnalyticsManager>
{
    float nPlayTime = 0.0f;
    int nConsumeOil = 0;
    int nFeverCnt = 0;
    int nMaxCombo = 0;
    int nAccrueCombo = 0;
    bool nIsClear = false;
    //int nClearCnt = 0;
    //bool nIsFail = false;
    //int nFailCnt = 0;
    bool nBecauseTime = false;
    bool nBecauseOil = false;
    bool nBecauseDestroy = false;

    public void SendStageData()
    {
        string EventName = string.Format("Stage_{0}_Data", GameInfoManager.instance._TempUserInfo._Stage);

        nPlayTime = GameInfoManager.instance._TempUserInfo._PlayTime;
        nConsumeOil = GameInfoManager.instance._TempUserInfo._ConsumeOilCnt;
        nFeverCnt = GameInfoManager.instance._TempUserInfo._FeverCnt;
        nMaxCombo = GameInfoManager.instance._TempUserInfo._MaxCombo;
        nAccrueCombo = GameInfoManager.instance._TempUserInfo._ComboCnt;
        nIsClear = GameInfoManager.instance._TempUserInfo._IsClear;

        //if (nIsClear)
        //{
        //    //nClearCnt = 1;
        //    nFailCnt = 0;
        //    //nIsFail = false;
        //}
        //else
        //{
        //    //nClearCnt = 0;
        //    nFailCnt = 1;
        //    //nIsFail = true;
        //}

        nBecauseTime = GameInfoManager.instance._TempUserInfo._IsTime;
        nBecauseOil = GameInfoManager.instance._TempUserInfo._IsOil;
        nBecauseDestroy = GameInfoManager.instance._TempUserInfo._IsDestroy;

        string temp_str = "클리어";

        if (nBecauseDestroy)
            temp_str = "폭파";

        if (nBecauseOil)
            temp_str = "오일부족";

        if (nBecauseTime)
            temp_str = "시간부족";

        Analytics.CustomEvent(EventName, new Dictionary<string, object>
            {
                {"PlayTime", nPlayTime },
                {"ConsumeOil", nConsumeOil },
                {"FeverCnt", nFeverCnt },
                {"MaxCombo", nMaxCombo },
                {"AccrueCombo", nAccrueCombo },
                {"IsClear", nIsClear },
                {"CauseFail", temp_str },
            });
    }
}

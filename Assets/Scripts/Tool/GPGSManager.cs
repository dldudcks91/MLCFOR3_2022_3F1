// GPGSManager stub - Google Play Games SDK가 제거된 이후 빌드 오류 방지용 더미 클래스
// 실제 Google Play Games 기능은 동작하지 않음
using UnityEngine;

public class GPGSManager : MonoSingleton<GPGSManager>
{
    public SAVE_RESULT _SaveResult = SAVE_RESULT.NONE;

    public void InitializeGPGS() { }

    public void SignOut() { }

    public void UnlockAchievement(string achievementId) { }

    public void PostScoreLeaderboard(long score, string leaderboardId) { }

    public void ShowLeaderboard() { }

    public void ShowSpecificLeaderboard() { }

    public void ShowAchievement() { }

    public void OnSaveToCloud(byte[] data) { }

    public void OnLoadFromCloud() { }

    public void DeleteGameData() { }
}

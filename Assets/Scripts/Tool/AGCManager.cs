using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//  다른 플레이어의 리더보드 점수는 가져오지 않음
//  리더보드의 범위를 가져오지 않음

public class AGCManager : MonoSingleton<AGCManager>
{
    private static bool IsInitialized = false;
    //public bool _IsLogin = false;

    private Dictionary<string, List<GK_SavedGame>> GameSaves = new Dictionary<string, List<GK_SavedGame>>();
    private Dictionary<string, List<GK_SavedGame>> SavesConflicts = new Dictionary<string, List<GK_SavedGame>>();

    private string SavingID = "userdata";

    public void InitializeAGC()
    {
        if (IsInitialized)
            return;

        //  업적 등록. 이 단계를 건너 뛰면 GameCenterManager.achievements 배열에는 진행률이보고 된 업적 만 포함됩니다.
        GameCenterManager.RegisterAchievement("startgame");

        GameCenterManager.RegisterAchievement("drivemaster_I");
        GameCenterManager.RegisterAchievement("drivemaster_II");
        GameCenterManager.RegisterAchievement("drivemaster_III");
        GameCenterManager.RegisterAchievement("drivemaster_IV");
        GameCenterManager.RegisterAchievement("drivemaster_V");

        GameCenterManager.RegisterAchievement("oldfriend_I");
        GameCenterManager.RegisterAchievement("oldfriend_II");
        GameCenterManager.RegisterAchievement("oldfriend_III");
        GameCenterManager.RegisterAchievement("oldfriend_IV");
        GameCenterManager.RegisterAchievement("oldfriend_V");

        GameCenterManager.RegisterAchievement("themore_I");
        GameCenterManager.RegisterAchievement("themore_II");
        GameCenterManager.RegisterAchievement("themore_III");
        GameCenterManager.RegisterAchievement("themore_IV");
        GameCenterManager.RegisterAchievement("themore_V");
        GameCenterManager.RegisterAchievement("themore_VI");

        GameCenterManager.RegisterAchievement("outstandingchaser_I");
        GameCenterManager.RegisterAchievement("outstandingchaser_II");
        GameCenterManager.RegisterAchievement("outstandingchaser_III");
        GameCenterManager.RegisterAchievement("outstandingchaser_IV");
        GameCenterManager.RegisterAchievement("outstandingchaser_V");

        GameCenterManager.RegisterAchievement("runrun_I");
        GameCenterManager.RegisterAchievement("runrun_II");
        GameCenterManager.RegisterAchievement("runrun_III");
        GameCenterManager.RegisterAchievement("runrun_IV");
        GameCenterManager.RegisterAchievement("runrun_V");

        GameCenterManager.RegisterAchievement("combomaster_I");
        GameCenterManager.RegisterAchievement("combomaster_II");
        GameCenterManager.RegisterAchievement("combomaster_III");
        GameCenterManager.RegisterAchievement("combomaster_IV");
        GameCenterManager.RegisterAchievement("combomaster_V");

        GameCenterManager.RegisterAchievement("collector_I");
        GameCenterManager.RegisterAchievement("collector_II");
        GameCenterManager.RegisterAchievement("collector_III");
        GameCenterManager.RegisterAchievement("collector_IV");
        GameCenterManager.RegisterAchievement("collector_V");

        GameCenterManager.RegisterAchievement("becareful_I");
        GameCenterManager.RegisterAchievement("becareful_II");
        GameCenterManager.RegisterAchievement("becareful_III");
        GameCenterManager.RegisterAchievement("becareful_IV");
        GameCenterManager.RegisterAchievement("becareful_V");
        GameCenterManager.RegisterAchievement("becareful_VI");

        GameCenterManager.RegisterAchievement("challenger_I");
        GameCenterManager.RegisterAchievement("challenger_II");
        GameCenterManager.RegisterAchievement("challenger_III");
        GameCenterManager.RegisterAchievement("challenger_IV");
        GameCenterManager.RegisterAchievement("challenger_V");

        GameCenterManager.RegisterAchievement("niceguest");

        GameCenterManager.RegisterAchievement("margin_I");
        GameCenterManager.RegisterAchievement("margin_II");
        GameCenterManager.RegisterAchievement("margin_III");
        GameCenterManager.RegisterAchievement("margin_IV");
        GameCenterManager.RegisterAchievement("margin_V");

        GameCenterManager.RegisterAchievement("gallop_I");
        GameCenterManager.RegisterAchievement("gallop_II");
        GameCenterManager.RegisterAchievement("gallop_III");
        GameCenterManager.RegisterAchievement("gallop_IV");
        GameCenterManager.RegisterAchievement("gallop_V");

        GameCenterManager.OnAuthFinished += OnAuthFinished; //  로그인 후 콜백 함수

        GameCenterManager.OnScoreSubmitted += OnScoreSubmitted; //  리더보드 갱신 콜백 함수
        GameCenterManager.OnLeadrboardInfoLoaded += OnLeadrboardInfoLoaded; //  리더보드 정보 받아오기

        GameCenterManager.OnAchievementsProgress += HandleOnAchievementsProgress;
        GameCenterManager.OnAchievementsReset += HandleOnAchievementsReset;
        GameCenterManager.OnAchievementsLoaded += OnAchievementsLoaded;

        GameCenterManager.Init();
        IsInitialized = true;

        //  플레이어 속성 가져오기
        //GameCenterManager.Player.DisplayName

        //Debug.Log("Player.Id: " + GameCenterManager.Player.Id);
        //Debug.Log("Player.Id: " + GameCenterManager.Player.Alias);
        //Debug.Log("Player.Id: " + GameCenterManager.Player.DisplayName);

        //  로컬 플레이어 인증 확인
        //GameCenterManager.IsPlayerAuthenticated;

        //  미성년자 정보
        //GameCenterManager.IsPlayerUnderage;
    }

    //  게임 삭제
    public void GamedataDelete()
    {
        ISN_GameSaves.Instance.DeleteSavedGame(name);
        //ISN_GameSaves.ActionSaveRemoved += 
    }

    //게임 세이브
    public void GameSaveForIOS()
    {
        Save(SavingID);
    }

    private void Save(string name)
    {
        ISN_Logger.Log("Start to save game!");
        ISN_GameSaves.ActionGameSaved += HandleActionGameSaved;

        string temp_data = ConvertData.SaveData(UserDataManager.instance._UserInfo);
        //byte[] temp_savedata = BinaryFomaManager.instance.BinarySerialize(UserDataManager.instance._UserInfo);
        //byte[] data = System.Text.Encoding.UTF8.GetBytes("Some data");
        byte[] data = System.Text.Encoding.UTF8.GetBytes(temp_data);
        ISN_GameSaves.Instance.SaveGame(data, name);
    }

    public void GameLoadForIOS()
    {
        Fetch();
    }

    //  저장된 게임 가져오기
    void Fetch()
    {
        ISN_GameSaves.ActionSavesFetched += HandleActionSavesFetched;
        ISN_GameSaves.Instance.FetchSavedGames();
    }

    private void Load()
    {
        ISN_Logger.Log("Start to load game!");
        GK_SavedGame save = GetLoadedSave(SavingID);

        if (save == null)
        {
            ISN_Logger.Log("You don't have any saved game!");

            //  초기화해서
            UserDataManager.instance.InitUserInfo();

            //  임시로 저장해 놓음
            MainMenu.instance._TempUserInfo = new UserInfo();
            MainMenu.instance._TempUserInfo = UserDataManager.instance._UserInfo;

            //UserDataManager.instance.InitUserInfo(MainMenu.instance._TempUserInfo);

            MainMenu.instance._D_Load_PR = DATALOAD_PROCESS_RESULT.SUCCESS;

            return;
        }

        save.ActionDataLoaded += HandleActionDataLoaded;
        save.LoadData();
    }

    private GK_SavedGame GetLoadedSave(string saveGameName)
    {
        return GameSaves.ContainsKey(saveGameName) ? GameSaves[saveGameName][0] : null;
    }

    //  리더보드 보여주기
    public void ShowIOSLeaderBoard()
    {
        //  한번에 보여주기
        GameCenterManager.ShowLeaderboards();

        //  특정 리더보드 보여주기
        //GameCenterManager.ShowLeaderboard("temp_id");
    }

    //  리더보드 갱신하기
    public void SetLeaderBoard(long score, string id)
    {
        GameCenterManager.ReportScore(score, id);
    }

    //  리더보드에 저장된 데이터 받아오기 (갱신하기 전에 비교용으로 사용)
    public void GetLeaderBoard(string id)
    {
        GameCenterManager.LoadLeaderboardInfo(id);
    }
    
    public void ShowIOSAchievements()
    {
        Debug.Log("@@@@@@@@@@@@@@@@@@@@@@ !!!!!!!!!!!!!!!      3      !!!!!!!!!!!!!!!! @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        GameCenterManager.ShowAchievements();
    }

    public void SetAchievements(string id)
    {
        GameCenterManager.SubmitAchievement(100.0f, id, true);
    }

    void OnAuthFinished(SA.Common.Models.Result res)
    {
        if (res.IsSucceeded)
        {
            //IOSNativePopUpManager.showMessage("Player Authed ", "ID: " + GameCenterManager.Player.Id + "\n" + "Alias: " + GameCenterManager.Player.Alias);

            //  리더보드 불러오기
            GameCenterManager.LoadLeaderboardInfo("stage");
            GameCenterManager.LoadLeaderboardInfo("versus");
            GameCenterManager.LoadLeaderboardInfo("infinity");
        }
        else
        {
            //IOSNativePopUpManager.showMessage("Game Center ", "Player authentication failed");
        }
    }

    void OnScoreSubmitted(GK_LeaderboardResult result)
    {
        if (result.IsSucceeded)
        {
            //GK_Score score = result.Leaderboard.GetCurrentPlayerScore(GK_TimeSpan.ALL_TIME, GK_CollectionType.GLOBAL);

            result.Leaderboard.GetCurrentPlayerScore(GK_TimeSpan.ALL_TIME, GK_CollectionType.GLOBAL);
            
            //IOSNativePopUpManager.showMessage("Leaderboard " + score.LongScore, "Score: " + score.LongScore + "\n" + "Rank:" + score.Rank);
        }
    }

    private void OnLeadrboardInfoLoaded(GK_LeaderboardResult result)
    {
        GameCenterManager.OnLeadrboardInfoLoaded -= OnLeadrboardInfoLoaded;

        if (result.IsSucceeded)
        {
            GK_Score score = result.Leaderboard.GetCurrentPlayerScore(GK_TimeSpan.ALL_TIME, GK_CollectionType.GLOBAL);
            //IOSNativePopUpManager.showMessage("Leaderboard " + score.LeaderboardId, "Score: " + score.LongScore + "\n" + "Rank:" + score.Rank);

            Debug.Log("double score representation: " + score.DecimalFloat_2);
            Debug.Log("long score representation: " + score.LongScore);
        }
    }

    private void OnAchievementsLoaded(SA.Common.Models.Result result)
    {
        ISN_Logger.Log("OnAchievementsLoaded");
        ISN_Logger.Log(result.IsSucceeded);

        if (result.IsSucceeded)
        {
            ISN_Logger.Log("Achievements were loaded from iOS Game Center");

            foreach (GK_AchievementTemplate tpl in GameCenterManager.Achievements)
            {
                ISN_Logger.Log(tpl.Id + ":  " + tpl.Progress);
            }
        }

    }

    void HandleOnAchievementsReset(SA.Common.Models.Result obj)
    {
        ISN_Logger.Log("All Achievements were reset");
    }


    private void HandleOnAchievementsProgress(GK_AchievementProgressResult result)
    {
        if (result.IsSucceeded)
        {
            GK_AchievementTemplate tpl = result.Achievement;
            ISN_Logger.Log(tpl.Id + ":  " + tpl.Progress.ToString());
        }
    }

    private void HandleActionGameSaved(GK_SaveResult res)
    {
        ISN_GameSaves.ActionGameSaved -= HandleActionGameSaved;

        if (res.IsSucceeded)
        {
            ISN_Logger.Log("Saved game with name " + res.SavedGame.Name);
            ISN_Logger.Log("------------------------------------------");

            GameInfoManager.instance._IsAppleDataSave = true;
        }
        else
        {
            ISN_Logger.Log("Failed: " + res.Error.Message);
        }
    }

    private void HandleActionDataLoaded(GK_SaveDataLoaded res)
    {
        res.SavedGame.ActionDataLoaded -= HandleActionDataLoaded;
        if (res.IsSucceeded)
        {
            ISN_Logger.Log("Data loaded. data Length: " + res.SavedGame.Data.Length);

            ////  서버에서 불러온 데이터 적용
            //string temp_data = System.Text.Encoding.UTF8.GetString(res.SavedGame.Data);
            //UserDataManager.instance._UserInfo = (UserInfo)ConvertData.LoadData(temp_data);
            //ISN_Logger.Log("HandleActionDataLoaded: 데이버 파싱해서 불러들임");

            ////  로컬에 저장
            //LocalDatabase.instance.SetUserData();
            //ISN_Logger.Log("HandleActionDataLoaded: 불러온 데이터를 다시 로컬에 저장");

            ////  로딩 완료
            //GameInfoManager.instance._IsAppleDataLoad = true;
            //ISN_Logger.Log("HandleActionDataLoaded: 로딩 오브젝트 끄기");

            //  일단 임시 저장
            string temp_data = System.Text.Encoding.UTF8.GetString(res.SavedGame.Data);
            MainMenu.instance._TempUserInfo = new UserInfo();
            MainMenu.instance._TempUserInfo = (UserInfo)ConvertData.LoadData(temp_data);
            MainMenu.instance._D_Load_PR = DATALOAD_PROCESS_RESULT.SUCCESS;
            GameInfoManager.instance._IsAppleDataLoad = true;
            //MainMenu.instance._IsDataLoad = true;
            ISN_Logger.Log("HandleActionDataLoaded: 데이터 파싱해서 불러들임");
        }
        else
        {
            ISN_Logger.Log("Failed: " + res.Error.Message);
            MainMenu.instance._D_Load_PR = DATALOAD_PROCESS_RESULT.FAIL;
        }
    }

    //List<GK_SavedGame> temp_savedGames = null;

    void HandleActionSavesFetched(GK_FetchResult res)
    {
        if (res.IsSucceeded)
        {
            Debug.Log(res.SavedGames.Count + " saves loaded");
            foreach (GK_SavedGame game in res.SavedGames)
            {
                ISN_Logger.Log("The name of the save game " + game.Name);
            }
            ISN_Logger.Log("------------------------------------------");

            GameSaves.Clear();
            foreach (GK_SavedGame game in res.SavedGames)
            {

                if (!GameSaves.ContainsKey(game.Name))
                {
                    GameSaves.Add(game.Name, new List<GK_SavedGame>());
                }
                GameSaves[game.Name].Add(game);

            }

            ISN_Logger.Log("Check the saves on duplicates");
            CheckSavesOnDuplicates();

            //  저장된 게임 찾아서 불러오기
            Load();
        }
        else
        {
            Debug.Log("Failed: " + res.Error.Message);
            MainMenu.instance._D_Load_PR = DATALOAD_PROCESS_RESULT.FAIL;
        }
    }

    private void CheckSavesOnDuplicates()
    {
        Dictionary<string, List<GK_SavedGame>> tempSavedDictionary = new Dictionary<string, List<GK_SavedGame>>(GameSaves);

        foreach (KeyValuePair<string, List<GK_SavedGame>> pair in tempSavedDictionary)
        {
            if (pair.Value.Count > 1)
            {
                if (!SavesConflicts.ContainsKey(pair.Key))
                {
                    SavesConflicts.Add(pair.Key, pair.Value);
                }
                GameSaves.Remove(pair.Key);
            }
        }

        ISN_Logger.Log("------------------------------------------");
        ISN_Logger.Log("Duplicates " + SavesConflicts.Count);
        ISN_Logger.Log("Unique saves " + GameSaves.Count);
        ISN_Logger.Log("------------------------------------------");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon;

public struct RoomUserInfo
{
    public int id;
    public float odds;
    public int totalplaycnt;
    public int wincnt;
    public int winningstreak;
    public int losingstreak;
    public int boosterlv;
    public int slowlv;
    public int luckylv;
    public int magnetlv;
    public int bumperlv;
    public int timelv;
}

public class PhotonProtocol : Photon.PunBehaviour
{
    private static PhotonProtocol m_Instance = null;
    public static PhotonProtocol instance
    {
        get
        {

            if (m_Instance == null)
            {
                m_Instance = GameObject.FindObjectOfType(typeof(PhotonProtocol)) as PhotonProtocol;

                // Object not found, we create a temporary one
                if (m_Instance == null)
                {
                    m_Instance = new GameObject("Temp Instance of " + typeof(PhotonProtocol).ToString(), typeof(PhotonProtocol)).GetComponent<PhotonProtocol>();
                }
                m_Instance.Init();
            }
            return m_Instance;
        }
    }

    private Dictionary<int, RoomUserInfo> _RoomUserInfo = new Dictionary<int, RoomUserInfo>();
    public Dictionary<int, RoomUserInfo> RoomUserInfo { get { return _RoomUserInfo; } }



    #region Public Variables

    #endregion

    #region Private Variables

    /// <summary>
    /// This client's version number. Users are separated from each other by gameversion (which allows you to make breaking changes).
    /// </summary>
    string _gameVersion = "1";

    /// <summary>
    /// The PUN loglevel. 
    /// </summary>
    public PhotonLogLevel Loglevel = PhotonLogLevel.Full;

    /// <summary>
    /// The maximum number of players per room. When a room is full, it can't be joined by new players, and so new room will be created.
    /// </summary>   
    [Tooltip("The maximum number of players per room. When a room is full, it can't be joined by new players, and so new room will be created")]
    public byte MaxPlayersPerRoom = 2;

    /// <summary>
    /// Keep track of the current process. Since connection is asynchronous and is based on several callbacks from Photon, 
    /// we need to keep track of this to properly adjust the behavior when we receive call back by Photon.
    /// Typically this is used for the OnConnectedToMaster() callback.
    /// </summary>
    bool isConnecting;
    PhotonView PhotonV;
    #endregion

    #region MonoBehaviour CallBacks

    /// <summary>
    /// MonoBehaviour method called on GameObject by Unity during early initialization phase.
    /// </summary>
    void Awake()
    {
        // #NotImportant
        // Force Full LogLevel
        PhotonNetwork.logLevel = Loglevel;

        // #Critical
        // we don't join the lobby. There is no need to join a lobby to get the list of rooms.
        PhotonNetwork.autoJoinLobby = false;

        // #Critical
        // this makes sure we can use PhotonNetwork.LoadLevel() on the master client and all clients in the same room sync their level automatically
        //PhotonNetwork.automaticallySyncScene = true;
    }

    #region Public Methods

    /// <summary>
    /// Start the connection process. 
    /// - If already connected, we attempt joining a random room
    /// - if not yet connected, Connect this application instance to Photon Cloud Network
    /// </summary>
    /// 포톤에 연결할때 실행
    public void Connect()
    {
        // keep track of the will to join a room, because when we come back from the game we will get a callback that we are connected, so we need to know what to do then
        isConnecting = true;

        // we check if we are connected or not, we join if we are , else we initiate the connection to the server.
        if (PhotonNetwork.connected)
        {
            // #Critical we need at this point to attempt joining a Random Room. If it fails, we'll get notified in OnPhotonRandomJoinFailed() and we'll create one.
            PhotonNetwork.JoinRandomRoom();
        }
        else
        {
            // #Critical, we must first and foremost connect to Photon Online Server.

            PhotonNetwork.ConnectUsingSettings(_gameVersion);
        }
    }

    #endregion

    #region Photon.PunBehaviour CallBacks

    public override void OnConnectedToMaster()
    {
        Debug.Log("DemoAnimator/Launcher: OnConnectedToMaster() was called by PUN");
        // #Critical: The first we try to do is to join a potential existing room. If there is, good, else, we'll be called back with OnPhotonRandomJoinFailed()
        //PhotonNetwork.JoinRandomRoom();

        // we don't want to do anything if we are not attempting to join a room. 
        // this case where isConnecting is false is typically when you lost or quit the game, when this level is loaded, OnConnectedToMaster will be called, in that case
        // we don't want to do anything.
        if (isConnecting)
        {
            // #Critical: The first we try to do is to join a potential existing room. If there is, good, else, we'll be called back with OnPhotonRandomJoinFailed()
            PhotonNetwork.JoinRandomRoom();
        }

    }

    //  포톤 연결을 끊을때 실행
    public override void OnDisconnectedFromPhoton()
    {

        Debug.LogWarning("DemoAnimator/Launcher: OnDisconnectedFromPhoton() was called by PUN");
    }

    public override void OnPhotonRandomJoinFailed(object[] codeAndMsg)
    {
        Debug.Log("DemoAnimator/Launcher:OnPhotonRandomJoinFailed() was called by PUN. No random room available, so we create one.\nCalling: PhotonNetwork.CreateRoom(null, new RoomOptions() {maxPlayers = 4}, null);");

        // #Critical: we failed to join a random room, maybe none exists or they are all full. No worries, we create a new room.
        PhotonNetwork.CreateRoom(null, new RoomOptions() { maxPlayers = MaxPlayersPerRoom }, null);
    }

    //RoomUserInfo temp_RUI = new RoomUserInfo();

    public override void OnJoinedRoom()
    {
        Debug.Log("DemoAnimator/Launcher: OnJoinedRoom() called by PUN. Now this client is in a room.");
        Debug.Log("방에 들어왔음!");

        if (PhotonNetwork.room != null)
        {
            // #Critical: We only load if we are the first player, else we rely on  PhotonNetwork.automaticallySyncScene to sync our instance scene.
            if (PhotonNetwork.otherPlayers.Length > 0)// room.PlayerCount == 2)
            {
                Debug.Log("We load the 'Room for 1' ");

                string temp_ID = "GUEST";
#if !UNITY_EDITOR && UNITY_ANDROID
                        if (Social.localUser.authenticated)
                            temp_ID = string.Format("{0}", Social.localUser.userName);
                        else
                            temp_ID = "GUEST";
#elif !UNITY_EDITOR && UNITY_IOS
                        //if (AGCManager.instance._IsLogin)
                        //    temp_ID.text = GameCenterManager.Player.Alias;
                        //else
                        //    temp_ID.text = "GUEST";

                        temp_ID = "GUEST";

                        if(GameCenterManager.Player != null)
                            temp_ID = GameCenterManager.Player.Alias;
#elif UNITY_EDITOR
                temp_ID = "GUEST";
#endif
                GameInfoManager.instance._MultiMapIndexMine = Random.Range(0, GameDataManager.instance._MultiModeData.Count);

                photonView.RPC("SendEnemyData", PhotonTargets.Others, 
                    temp_ID,        //  유저의 게임센터 및 구글 플레이 게임 아이디
                    UserDataManager.instance._UserInfo._TotalPlayCnt,   //  전체 플레이 수
                    UserDataManager.instance._UserInfo._WinCnt,   //  승리 수
                    UserDataManager.instance._UserInfo._WinningStreak,   //  연승
                    UserDataManager.instance._UserInfo._LosingStreak,  //  연패
                    //UserDataManager.instance._UserInfo._Odds,   //  승률
                    UserDataManager.instance._UserInfo._BoosterLevel,   //  부스터 레벨  
                    UserDataManager.instance._UserInfo._SlowLevel,  //  슬로우 레벨
                    UserDataManager.instance._UserInfo._LuckyLevel, //  럭키 레벨
                    UserDataManager.instance._UserInfo._MagnetLevel,    //  자석 레벨
                    UserDataManager.instance._UserInfo._BumperLevel,    //  범퍼 레벨
                    UserDataManager.instance._UserInfo._TimeLevel,   //  시간 레벨  
                    GameInfoManager.instance._MultiMapIndexMine
                    );
            }
        }
    }

    #endregion

    #region Photon Messages

    /// <summary>
    /// Called when the local player left the room. We need to load the launcher scene.
    /// </summary>
    //public void OnLeftRoom()
    //{
    //    //SceneManager.LoadScene(0);
    //}

    #endregion

    #region Public Methods

    //  방을 나갈때 쓰는 메소드
    public void LeaveRoom()
    {
        if (PhotonNetwork.room != null)
            PhotonNetwork.LeaveRoom();

        if(PhotonNetwork.connected)
            PhotonNetwork.Disconnect();
    }

    //  시간값 가져오기
    public int GetServerTime()
    {
        return PhotonNetwork.ServerTimestamp;
    }

    #endregion

    #region Photon Messages

    public override void OnPhotonPlayerConnected(PhotonPlayer other)
    {
        Debug.Log("OnPhotonPlayerConnected() " + other.NickName); // not seen if you're the player connecting

        if (PhotonNetwork.isMasterClient)
        {
            Debug.Log("OnPhotonPlayerConnected isMasterClient " + PhotonNetwork.isMasterClient); // called before OnPhotonPlayerDisconnected

            string temp_ID = "GUEST";
#if !UNITY_EDITOR && UNITY_ANDROID
            if (Social.localUser.authenticated)
                temp_ID = string.Format("{0}", Social.localUser.userName);
            else
                temp_ID = "GUEST";
#elif !UNITY_EDITOR && UNITY_IOS
        //if (AGCManager.instance._IsLogin)
        //    temp_ID.text = GameCenterManager.Player.Alias;
        //else
        //    temp_ID.text = "GUEST";

        temp_ID = "GUEST";

        if(GameCenterManager.Player != null)
            temp_ID = GameCenterManager.Player.Alias;
#elif UNITY_EDITOR
            temp_ID = "GUEST";
#endif

            GameInfoManager.instance._MultiMapIndexMine = Random.Range(0, GameDataManager.instance._MultiModeData.Count);

            photonView.RPC("SendEnemyData", PhotonTargets.Others,
                temp_ID,        //  유저의 게임센터 및 구글 플레이 게임 아이디
                UserDataManager.instance._UserInfo._TotalPlayCnt,   //  전체 플레이 수
                UserDataManager.instance._UserInfo._WinCnt,   //  승리 수
                UserDataManager.instance._UserInfo._WinningStreak,   //  연승
                UserDataManager.instance._UserInfo._LosingStreak,  //  연패
                                                                   //UserDataManager.instance._UserInfo._Odds,   //  승률
                UserDataManager.instance._UserInfo._BoosterLevel,   //  부스터 레벨  
                UserDataManager.instance._UserInfo._SlowLevel,  //  슬로우 레벨
                UserDataManager.instance._UserInfo._LuckyLevel, //  럭키 레벨
                UserDataManager.instance._UserInfo._MagnetLevel,    //  자석 레벨
                UserDataManager.instance._UserInfo._BumperLevel,    //  범퍼 레벨
                UserDataManager.instance._UserInfo._TimeLevel,   //  시간 레벨  
                GameInfoManager.instance._MultiMapIndexMine
                );

            //LoadArena();
        }
    }

    public override void OnPhotonPlayerDisconnected(PhotonPlayer other)
    {
        //  게임 매니저에 상대방이 나갔다는 부울을 켬
        GameManager.instance._IsOtherPlayerOut = true;
        Debug.Log("########################  Other Player OUt!!!  ###########################");

        Debug.Log("OnPhotonPlayerDisconnected() " + other.NickName); // seen when other disconnects

        if (PhotonNetwork.isMasterClient)
        {
            Debug.Log("OnPhotonPlayerConnected isMasterClient " + PhotonNetwork.isMasterClient); // called before OnPhotonPlayerDisconnected
        }
    }

    #endregion


    private void Init()
    {
        //gameObject.AddComponent<PhotonView>();
        DontDestroyOnLoad(gameObject);
    }

    //// Use this for initialization
    //void Start()
    //{
    //    PhotonNetwork.ConnectUsingSettings("v1.0");
    //    PhotonNetwork.logLevel = PhotonLogLevel.Full;
    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}

    //void OnGUI()
    //{
    //    GUILayout.Label(PhotonNetwork.connectionStateDetailed.ToString());
    //}

    //  플레이어가 로비에 들어갔을때 호출되는 콜백
    public override void OnJoinedLobby()
    {
        Debug.Log("Photon: 23");
        PhotonNetwork.JoinRandomRoom();
    }

    //  에러시 콜백 (룸에 못 들어가면 랜덤으로 방을 생성함)
    void OnPhotonRandomJoinFailed()
    {
        Debug.Log("Photon: Can't join random room!!!!!");
        Debug.Log("Photon: Create random room!!!!!");
        //PhotonNetwork.CreateRoom("MyLittleChaser", new RoomOptions() { MaxPlayers = 2 }, TypedLobby.Default);
        PhotonNetwork.CreateRoom(null);
    }

    //  방에 들어왔을때
    void OnJoinedRoom1()
    {
        //int charID1 = 0;
        //int charID2 = 0;
        //int charID3 = 0;
        //int charID4 = 0;
        //int level = 0;
        //int exp = 0;
        //int totalGame = 0;
        //int winGame = 0;

        //charID1 = UserDataMgr.instance.userGameInfo.GetSlot(0)._charID;
        //charID2 = UserDataMgr.instance.userGameInfo.GetSlot(1)._charID;
        //charID3 = UserDataMgr.instance.userGameInfo.GetSlot(2)._charID;
        //charID4 = UserDataMgr.instance.userGameInfo.GetSlot(3)._charID;
        //level = UserDataMgr.instance.userGameInfo.GetSlot(0)._level;
        //exp = UserDataMgr.instance.userGameInfo.GetSlot(0)._exp;

        //_roomUserInfo.Clear();
        //_multiRoomUserInfo.Clear();

        //_RoomUserInfo.Clear();
        Debug.Log("Photon: 213421342314");
        if (PhotonNetwork.room != null)
        {
            Debug.Log("Photon: room no empty");

            //foreach (PhotonPlayer player in PhotonNetwork.playerList)
            //{
            //    RoomUserInfo temp_RUI = new RoomUserInfo();

            //    temp_RUI.id = player.ID;
            //    temp_RUI.odds = UserDataManager.instance._UserInfo._Odds;
            //    temp_RUI.totalplaycnt = UserDataManager.instance._UserInfo._TotalPlayCnt;
            //    temp_RUI.wincnt = UserDataManager.instance._UserInfo._WinCnt;
            //    temp_RUI.winningstreak = UserDataManager.instance._UserInfo._WinningStreak;
            //    temp_RUI.losingstreak = UserDataManager.instance._UserInfo._LosingStreak;
            //    temp_RUI.boosterlv = UserDataManager.instance._UserInfo._BoosterLevel;
            //    temp_RUI.slowlv = UserDataManager.instance._UserInfo._SlowLevel;
            //    temp_RUI.luckylv = UserDataManager.instance._UserInfo._LuckyLevel;
            //    temp_RUI.magnetlv = UserDataManager.instance._UserInfo._MagnetLevel;
            //    temp_RUI.bumperlv = UserDataManager.instance._UserInfo._BumperLevel;
            //    temp_RUI.timelv = UserDataManager.instance._UserInfo._TimeLevel;

            //    if (player.IsLocal)
            //    {
            //        Debug.Log("Photon: player.IsLocal");
            //        _RoomUserInfo.Add(0, temp_RUI); //  나
            //    }
            //    else
            //    {
            //        Debug.Log("Photon: player. Not Local");
            //        _RoomUserInfo.Add(1, temp_RUI); //  손님
            //        myPhotonView.RPC("SendEnemyData", PhotonTargets.Others);
            //    }
            //}



            //if (_RoomUserInfo.ContainsKey(1))
            //{
            //    //photonView.RPC("SendEnemyData");

            //    photonView.RPC("SendEnemyData", PhotonTargets.Others,
            //         UserDataManager.instance._UserInfo._Odds,   //  승률
            //        UserDataManager.instance._UserInfo._TotalPlayCnt,   //  전체 플레이 수
            //        UserDataManager.instance._UserInfo._WinCnt,   //  승리 수
            //        UserDataManager.instance._UserInfo._WinningStreak,   //  연승
            //        UserDataManager.instance._UserInfo._LosingStreak,  //  연패
            //        UserDataManager.instance._UserInfo._BoosterLevel,   //  부스터 레벨
            //        UserDataManager.instance._UserInfo._SlowLevel,  //  슬로우 레벨
            //        UserDataManager.instance._UserInfo._LuckyLevel, //  럭키 레벨
            //        UserDataManager.instance._UserInfo._MagnetLevel,    //  자석 레벨
            //        UserDataManager.instance._UserInfo._BumperLevel,    //  범퍼 레벨
            //        UserDataManager.instance._UserInfo._TimeLevel   //  시간 레벨                   
            //        );
            //}

            if (PhotonNetwork.otherPlayers.Length > 0)
            {
//                string temp_ID = "GUEST";
//#if !UNITY_EDITOR && UNITY_ANDROID
//        if (Social.localUser.authenticated)
//            temp_ID = string.Format("{0}", Social.localUser.userName);
//        else
//            temp_ID = "GUEST";
//#elif !UNITY_EDITOR && UNITY_IOS
//        if (AGCManager.instance._IsLogin)
//            temp_ID = GameCenterManager.Player.Alias;
//        else
//            temp_ID = "GUEST";
//#elif UNITY_EDITOR
//                temp_ID = "GUEST";
//#endif

                photonView.RPC("SendEnemyData", PhotonTargets.All,
                    //temp_ID,        //  유저의 게임센터 및 구글 플레이 게임 아이디
                    UserDataManager.instance._UserInfo._TotalPlayCnt,   //  전체 플레이 수
                    UserDataManager.instance._UserInfo._WinCnt,   //  승리 수
                    UserDataManager.instance._UserInfo._WinningStreak,   //  연승
                    UserDataManager.instance._UserInfo._LosingStreak  //  연패

                    //UserDataManager.instance._UserInfo._Odds,   //  승률
                    //UserDataManager.instance._UserInfo._BoosterLevel,   //  부스터 레벨  
                    //UserDataManager.instance._UserInfo._SlowLevel,  //  슬로우 레벨
                    //UserDataManager.instance._UserInfo._LuckyLevel, //  럭키 레벨
                    //UserDataManager.instance._UserInfo._MagnetLevel,    //  자석 레벨
                    //UserDataManager.instance._UserInfo._BumperLevel,    //  범퍼 레벨
                    //UserDataManager.instance._UserInfo._TimeLevel   //  시간 레벨                   
                    );
            }
        }

        Debug.Log("Photon: Joined Player!");
    }

    void OnLeftRoom1()
    {
        //_roomUserInfo.Clear();
        //_multiRoomUserInfo.Clear();
    }

    void OnPhotonPlayerConnected1(PhotonPlayer newPlayer)
    {
        Debug.Log("OnPhotonPlayerConnected: " + newPlayer);

        // when new players join, we send "who's it" to let them know
        // only one player will do this: the "master"

        if (PhotonNetwork.isMasterClient)
        {
            //TagPlayer(playerWhoIsIt);
        }

        //int charID1 = 0;
        //int charID2 = 0;
        //int charID3 = 0;
        //int charID4 = 0;
        //charID1 = UserDataMgr.instance.userGameInfo.GetSlot(0)._charID;
        //charID2 = UserDataMgr.instance.userGameInfo.GetSlot(1)._charID;
        //charID3 = UserDataMgr.instance.userGameInfo.GetSlot(2)._charID;
        //charID4 = UserDataMgr.instance.userGameInfo.GetSlot(3)._charID;

        //if (PhotonNetwork.room != null)
        //{
        //    if (_roomUserInfo.ContainsKey(newPlayer.ID) == false)
        //    {
        //        SurvivalPlayerInfo userInfo = ScriptableObject.CreateInstance<SurvivalPlayerInfo>();
        //        userInfo._player = newPlayer;
        //        userInfo._ready = false;
        //        _roomUserInfo.Add(newPlayer.ID, userInfo);

        //        //if(_multiRoomUserInfo.ContainsKey(newPlayer.ID) == false)
        //        //{
        //        //	MultiRoomUserInfo multiuserInfo = ScriptableObject.CreateInstance<MultiRoomUserInfo>();
        //        //	multiuserInfo._player = newPlayer;
        //        //	_multiRoomUserInfo.Add(newPlayer.ID, multiuserInfo);	
        //        //}

        //        photonView.RPC("RecvUserInfo", newPlayer, _roomUserInfo[PhotonNetwork.player.ID]._ready, _roomUserInfo[PhotonNetwork.player.ID]._picture, charID1, charID2, charID3, charID4, _roomUserInfo[PhotonNetwork.player.ID]._exp, _roomUserInfo[PhotonNetwork.player.ID]._totalGame, _roomUserInfo[PhotonNetwork.player.ID]._winGame);

        //        //photonView.RPC("RecvState", newPlayer, _roomUserInfo[PhotonNetwork.player.ID]._ready);

        //        //photonView.RPC("RecvCharInfo", newPlayer, charID1, charID2, charID3, charID4);

        //        //photonView.RPC("RecvPicture", newPlayer, UserDataMgr.instance.userInfo.userPicture);

        //        if (PhotonNetwork.player.isMasterClient == true)
        //        {
        //            photonView.RPC("RecvMission", newPlayer, Zombie.instance.GetMission());
        //        }
        //    }
        //    else
        //    {
        //        _roomUserInfo[newPlayer.ID]._ready = false;
        //        photonView.RPC("RecvUserInfo", newPlayer, _roomUserInfo[PhotonNetwork.player.ID]._ready, _roomUserInfo[PhotonNetwork.player.ID]._picture, charID1, charID2, charID3, charID4, _roomUserInfo[PhotonNetwork.player.ID]._exp, _roomUserInfo[PhotonNetwork.player.ID]._totalGame, _roomUserInfo[PhotonNetwork.player.ID]._winGame);

        //        if (PhotonNetwork.player.isMasterClient == true)
        //        {
        //            photonView.RPC("RecvMission", newPlayer, Zombie.instance.GetMission());
        //        }
        //    }
        //}

        //Zombie.SendProtocalMSG("OnRecvRoomInfo");
    }

    //  다른 플레이어가 나갔을때
    void OnPhotonPlayerDisconnected1(PhotonPlayer otherPlayer)
    {
        //  게임 매니저에


        //if (PhotonNetwork.room != null)
        //{
        //    if (_roomUserInfo.ContainsKey(otherPlayer.ID) == true)
        //    {
        //        _roomUserInfo.Remove(otherPlayer.ID);

        //        if (_multiRoomUserInfo.ContainsKey(otherPlayer.ID) == true)
        //        {
        //            _multiRoomUserInfo[otherPlayer.ID]._IsConnect = false;
        //        }
        //    }
        //}
        //Zombie.SendProtocalMSG("OnRecvMultiRoomInfo", otherPlayer.name);
        //Zombie.SendProtocalMSG("OnRecvRoomInfo");
    }

    public static void TagPlayer(int playerID)
    {
        Debug.Log("TagPlayer: " + playerID);
        //ScenePhotonView.RPC("TaggedPlayer", PhotonTargets.All, playerID);
    }

    [PunRPC]
    void TaggedPlayer(int playerID)
    {
        //playerWhoIsIt = playerID;
        //Debug.log("TaggedPlayer: " + playerID);
    }

    //  상대방 정보 보내기 (승률 float, 토탈플레이 int, 이긴수, 연승, 연패, 부스터레벨, 슬로우레벨, 럭키레벨, 자석레벨, 범퍼레벨, 시간레벨)SendEnemyData
    [PunRPC]
    //void SendEnemyData(string id, int total, int wincnt, int winstreak, int losestreak, PhotonMessageInfo info)
    void SendEnemyData(string id, int total, int wincnt, int winstreak, int losestreak, int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv, int Mindex, PhotonMessageInfo info)
    {
        Debug.Log("Photon: SendEnemyData");
        MultiLobby.instance.EnemyUserDataReceived(id, total, wincnt, winstreak, losestreak, boosterlv, slowlv, lucklv, magnetlv, bumperlv, timelv, Mindex);
        //MultiLobby.instance.EnemyUserDataReceived(id, total, wincnt, winstreak, losestreak);
    }

    //  현재 시간 보내기(시간 int)SendCurTimeData
    public void SendCurTimeDataForEach(double time)
    {
        photonView.RPC("SendCurTimeData", PhotonTargets.Others, time);
    }
    [PunRPC]
    void SendCurTimeData(double time, PhotonMessageInfo info)
    {
        GameManager.instance.UpdataReceivedToStanding(time);
    }

    //  게임 시작 알림 정보 보내기(상태 int)SendStartGameData
    public void SendStartGameDataForEach(int state)
    {
        _myMessageNum = 0;
        photonView.RPC("SendStartGameData", PhotonTargets.Others, state);
    }
    [PunRPC]
    void SendStartGameData(int state, PhotonMessageInfo info)
    {
        GameManager.instance.UpdateRecvToStartGame(state);
    }
    
    //  멀티 블록 정보 보내기(번호들 byte[])SendMapBlockInfo
    public void SendMapBlockInfoForMaster(byte[] num)
    {
        photonView.RPC("SendMapBlockInfo", PhotonTargets.Others, num);
    }

    [PunRPC]
    void SendMapBlockInfo(byte[] num, PhotonMessageInfo info)
    {
        //Debug.Log("SendMapBlockInfo 3 : " + data.Length.ToString());
        GameManager.instance.UpdataReceived(num);
    }

    //  맵 번호 정보 보내기(번호들 int[])SendMapIndex
    [PunRPC]
    void SendMapIndex(int[] num, PhotonMessageInfo info)
    {

    }

    //  게임 오버 정보 보내기(상태 int)SendGameOver
    public void SendGameOverForEach(int state)
    {
        photonView.RPC("SendGameOver", PhotonTargets.Others, state);
    }
    [PunRPC]
    void SendGameOver(int state, PhotonMessageInfo info)
    {
        GameManager.instance.UpdataReceived(state);
    }

    private int _myMessageNum = 0;
    //  상대차 위치 정보 보내기(x위치 float, 거리 float)SendMyUpdate
    public void SendMyUpdateForEach(float posX, float dist)
    {
        //PhotonV.synchronization = ViewSynchronization.Unreliable;
        photonView.RPC("SendMyUpdate", PhotonTargets.Others, posX, dist);
    }
    [PunRPC]
    void SendMyUpdate(float posX, float dist, PhotonMessageInfo info)
    {
        GameManager.instance.UpdataReceived(++_myMessageNum, posX, dist);
    }

    public double startTime = -1;
    public void OnPhotonCustomRoomPropertiesChanged(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    {
        object propsTime;
        if (propertiesThatChanged.TryGetValue("StartTime", out propsTime))
        {
            startTime = (double)propsTime;
        }
    }

    ////  종료 알림
    //public void SendMyUpdateForEach(float posX, float dist)
    //{
    //    photonView.RPC("SendMyUpdate", PhotonTargets.Others, posX, dist);
    //}
    //[PunRPC]
    //void SendMyUpdate(float posX, float dist)
    //{
    //    GameManager.instance.UpdataReceived(++_myMessageNum, posX, dist);
    //}

    #endregion
}

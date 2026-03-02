//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using GooglePlayGames;
//using GooglePlayGames.BasicApi.Multiplayer;

//public class MultiplayerController : MonoSingleton<MultiplayerController>, RealTimeMultiplayerListener
//{
//    private uint minimumOpponents = 1;  //  플레이어와 일치하는 상대 플레이어의 최소 수. (현재는 2명이 즐기는 게임)
//    private uint maximumOpponents = 1;  //  플레이어와 일치하는 상대 플레이어의 최대 수. (현재는 2명이 즐기는 게임)
//    private uint gameVariation = 0; //  게임에서 멀티 플레이어로 재생할 특정 변수 지정. (???모드변경???)

//    public MainMenuScript mainMenuScript;
//    public MPLobbyListener lobbyListener;

//    private byte _protocolVersion = 1;
//    // Byte + Byte + 2 floats for position + 2 floats for velcocity + 1 float for rotZ
//    private int _updateMessageLength = 10;
//    private List<byte> _updateMessage;

//    public MPUpdateListener updateListener;
//    public List<Participant> _participants = new List<Participant>();

//    private byte _EnemyUpdateMessageLength = 14;    //  적의 위치 정보 데이터 길이
//    private byte _MapUpdateMessageLength = 206;  //  맵 정보 데이터 길이
//    private byte _GameOverMessageLength = 6;   //  상대방이 죽었거나 나갔을때 길이
//    private byte _CurTimeMessageLength = 6;       //  시간값 길이
//    private byte _GameStartMessageLength = 6;   //  게임 시작 알림 데이터 길이
//    private byte _EnemyUserDataMessageLength = 46;  //  적 유저정보 데이터 길이

//    public int _MultiMapBlockDataMessageLength = 1166;    //  맵 블록 데이터 길이 (유동적)
//    public int _MultiMapBlockDataMessageLengthDone = 1168;    //  맵 블록 데이터 길이 (유동적)

//    private int _myMessageNum;

//    public void Setting()
//    {
//        _updateMessage = new List<byte>(_updateMessageLength);
//        _myMessageNum = 0;
//    }


//    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//    //  Send Function

//    //  상대방 정보 보내기
//    public void SendEnemyData(float odds, int total, int wincnt, int winstreak, int losestreak, int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'E');
//        _updateMessage.AddRange(System.BitConverter.GetBytes(odds));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)total));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)wincnt));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)winstreak));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)losestreak));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)boosterlv));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)slowlv));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)lucklv));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)magnetlv));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)bumperlv));
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)timelv));
//        byte[] messageToSend = _updateMessage.ToArray();
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //  현재 시간 보내기
//    public void SendCurTimeData(int time)
//    {
//        Debug.Log("Send Current Time Data......................................");
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'T');

//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)time));    //  현재 시간 보내기

//        byte[] messageToSend = _updateMessage.ToArray();
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//        Debug.Log("Send Current Time Data 1......................................");
//    }

//    //  게임 시작 알림 정보 보내기
//    public void SendStartGameData(int state)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'S');

//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)state));    //  죽은 정보 보내기

//        byte[] messageToSend = _updateMessage.ToArray();
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //  멀티 블록 정보 보내기
//    public void SendMapBlockInfo(byte[] num)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'I');
//        Debug.Log("SendMapBlockInfo num count 1 : " + num.Length.ToString());

//        //for (int i = 0; i < num.Length; i++)
//        //{
//        //    _updateMessage.AddRange(System.BitConverter.GetBytes(num[i]));
//        //}

//        _updateMessage.AddRange(num);

//        byte[] messageToSend = _updateMessage.ToArray();
//        Debug.Log("SendMapBlockInfo num count 2 : " + messageToSend.Length.ToString());
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //public void SendMapBlockInfo(int[] num)
//    //{
//    //    _updateMessage.Clear();
//    //    _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//    //    _updateMessage.Add((byte)'I');
//    //    Debug.Log("SendMapBlockInfo num count 1 : " + num.Length.ToString());
//    //    for (int i = 0; i < num.Length; i++)
//    //    {
//    //        _updateMessage.AddRange(System.BitConverter.GetBytes((float)num[i]));
//    //    }

//    //    byte[] messageToSend = _updateMessage.ToArray();
//    //    Debug.Log("SendMapBlockInfo num count 2 : " + messageToSend.Length.ToString());
//    //    PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    //}

//    //  맵 번호 정보 보내기
//    public void SendMapIndex(int[] num)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'M');
//        Debug.Log("SendMapIndex num count : " + num.Length.ToString());
//        for (int i = 0; i < num.Length; i++)
//        {
//            _updateMessage.AddRange(System.BitConverter.GetBytes((float)num[i]));
//        }

//        byte[] messageToSend = _updateMessage.ToArray();
//        Debug.Log("SendMapIndex num count : " + messageToSend.Length.ToString());
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //  게임 오버 정보 보내기
//    public void SendGameOver(int state)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'O');
//        _updateMessage.AddRange(System.BitConverter.GetBytes((float)state));    //  죽은 정보 보내기
//        byte[] messageToSend = _updateMessage.ToArray();
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//        Debug.Log("------------------- Send GameOver!!! ----------------");
//    }

//    //  상대차 위치 정보 보내기
//    public void SendMyUpdate(float posX, float dist)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'B');

//        _updateMessage.AddRange(System.BitConverter.GetBytes(++_myMessageNum));
//        _updateMessage.AddRange(System.BitConverter.GetBytes(posX));    //  위치 보내기
//        _updateMessage.AddRange(System.BitConverter.GetBytes(dist));    //  속도 보내기

//        byte[] messageToSend = _updateMessage.ToArray();
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //  메시지 전송
//    public void SendMyUpdate(float posX, float posY, Vector2 velocity, float rotZ)
//    {
//        _updateMessage.Clear();
//        _updateMessage.Add(_protocolVersion);   //  프로토콜 버전
//        _updateMessage.Add((byte)'U');
//        //  위치 보내기
//        _updateMessage.AddRange(System.BitConverter.GetBytes(posX));
//        _updateMessage.AddRange(System.BitConverter.GetBytes(posY));
//        //  속도 보내기
//        _updateMessage.AddRange(System.BitConverter.GetBytes(velocity.x));
//        _updateMessage.AddRange(System.BitConverter.GetBytes(velocity.y));
//        //  회전 보내기
//        _updateMessage.AddRange(System.BitConverter.GetBytes(rotZ));
//        byte[] messageToSend = _updateMessage.ToArray();
//        //Debug.Log("Sending my update message  " + messageToSend + " to all players in the room");
//        PlayGamesPlatform.Instance.RealTime.SendMessageToAll(false, messageToSend);
//    }

//    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//    public List<Participant> GetAllPlayers()    //  방에 있는 모든 참가자의 목록을 가져옴.
//    {
//        return PlayGamesPlatform.Instance.RealTime.GetConnectedParticipants();
//    }

//    public string GetMyParticipantId()  //  로컬 플레이어 ParticipantId를 가져옴.
//    {
//        return PlayGamesPlatform.Instance.RealTime.GetSelf().ParticipantId;
//    }

//    public string GetMyDisplayName()
//    {
//        return PlayGamesPlatform.Instance.GetUserDisplayName();
//    }

//    public void OnParticipantLeft(Participant participant) { }

//    public void StartMatchMaking()
//    {
//        PlayGamesPlatform.Instance.RealTime.CreateQuickGame(minimumOpponents, maximumOpponents, gameVariation, this);
//    }

//    public void LeaveRoom()
//    {
//        if (PlayGamesPlatform.Instance.RealTime.IsRoomConnected())
//        {
//            Debug.Log("Is Connected. and LeaveRoom...");
//        }
//        else
//        {
//            Debug.Log("Is Not Connected.");
//        }

//        PlayGamesPlatform.Instance.RealTime.LeaveRoom();
//    }

//    public void LeaveGame()
//    {
//        PlayGamesPlatform.Instance.RealTime.LeaveRoom();
//    }

//    private void ShowMPStatus(string message)   //  매칭 중 상태 메시지 호출
//    {
//        //Debug.Log(message);
//        //if (lobbyListener != null)
//        //{
//        //    lobbyListener.SetLobbyStatusMessage(message);
//        //}

//        //Debug.Log(message);
//        //Debug.Log("Multi : " + message);
//        if (mainMenuScript != null)
//        {
//            mainMenuScript.SetLobbyStatusMessage(message);
//        }
//    }

//    public void OnRoomSetupProgress(float percent)  //  방 설정의 진행상태
//    {
//        ShowMPStatus("We are " + percent + "% done with setup");
//    }

//    public void OnRoomConnected(bool success)   //  방에 연결되었을때
//    {
//        if (success)    //  연결 성공
//        {
//            ShowMPStatus("We are connected to the room! I would probably start our game now.");
//            MultiLobby.instance._IsMatchMaking = true;
//            //StopCoroutine("RefreshMatchMaking");

//            _participants.Clear();
//            _participants.Add(PlayGamesPlatform.Instance.RealTime.GetSelf());
//            Debug.Log("RoolmConnected Success!!");
//            List<Participant> participants = PlayGamesPlatform.Instance.RealTime.GetConnectedParticipants();
//            Debug.Log("Participants Count = " + participants.Count);
//            for (int idx = 0; idx < participants.Count; idx++)
//            {
//                Debug.Log("Participants Id = " + participants[idx].ParticipantId);
//                Debug.Log("Participants DisplayName = " + participants[idx].DisplayName);

//                if (!participants[idx].ParticipantId.Equals(_participants[0].ParticipantId))
//                    _participants.Add(participants[idx]);
//            }

//            if (PlayGamesPlatform.Instance.RealTime.GetSelf().Equals(participants[0]))
//            {
//                GameInfoManager.instance._IsMaster = true;
//                Debug.Log("IsHost = true");
//            }
//            else
//            {
//                GameInfoManager.instance._IsMaster = false;
//                Debug.Log("IsHost = false");
//            }

//            //  버튼의 알파 변경 및 서치 완료
//            GameObject.Find("MultiPlay").GetComponent<LobbyCamera>().SearchDone();

//            //SendEnemyData(UserDataManager.instance._UserInfo._Odds, UserDataManager.instance._UserInfo._TotalPlayCnt, UserDataManager.instance._UserInfo._WinCnt);
//            //MultiLobby.instance.OnStartMulti();
//        }
//        else    //  연결 실패
//        {
//            ShowMPStatus("Uh-oh. Encountered some error connecting to the room.");
//            //StartCoroutine("RefreshMatchMaking");
//        }
//    }

//    IEnumerator RefreshMatchMaking()
//    {
//        yield return new WaitForSeconds(1.0f);
//        StartMatchMaking();
//    }

//    public void OnLeftRoom()    //  플레이어가 멀티 플레이 룸을 성공적으로 종료했음을 알려줌
//    {
//        ShowMPStatus("We have left the room. We should probably perform some clean-up tasks.");
//    }

//    public void OnPeersConnected(string[] participantIds)   //  플레이어가 방에 조인할때마다 호출됨. participantIds는 특정 고유 ID
//    {
//        foreach (string participantID in participantIds)
//        {
//            ShowMPStatus("Player " + participantID + " has joined.");
//        }
//    }

//    public void OnPeersDisconnected(string[] participantIds)    //  한명 이상이 방을 나감
//    {
//        foreach (string participantID in participantIds)
//        {
//            ShowMPStatus("Player " + participantID + " has left.");

//            ////  플레이 중이라면
//            //GameManager.instance.UpdataReceived(participantID, true);
//        }
//    }

//    public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data)    //  게임 클라이언트가 실내의 모든 플레이어로부터 게임 플레이 데이터를 수신 할 때마다 호출 함
//    {
//        ShowMPStatus("We have received some gameplay messages from participant ID:" + senderId);

//        byte messageVersion = (byte)data[0];    // We'll be doing more with this later...
//        char messageType = (char)data[1];   // Let's figure out what type of message this is.

//        switch (messageType)
//        {
//            case 'E':
//                {
//                    Debug.Log("-------------------------------------  'E'  ----------------------------------------" + data.Length.ToString());
//                    if (data.Length == _EnemyUserDataMessageLength)
//                    {
//                        float odds = System.BitConverter.ToSingle(data, 2);
//                        int total = (int)System.BitConverter.ToSingle(data, 6);
//                        int wincnt = (int)System.BitConverter.ToSingle(data, 8);
//                        int winstreak = (int)System.BitConverter.ToSingle(data, 10);
//                        int losestreak = (int)System.BitConverter.ToSingle(data, 12);
//                        int boosterlv = (int)System.BitConverter.ToSingle(data, 14);
//                        int slowlv = (int)System.BitConverter.ToSingle(data, 16);
//                        int lucklv = (int)System.BitConverter.ToSingle(data, 18);
//                        int magnetlv = (int)System.BitConverter.ToSingle(data, 20);
//                        int bumperlv = (int)System.BitConverter.ToSingle(data, 22);
//                        int timelv = (int)System.BitConverter.ToSingle(data, 24);

//                        ShowMPStatus("Enemy userdata : " + senderId);
//                        //MultiLobby.instance.EnemyUserDataReceived(senderId, odds, totaplay, win);
//                        //MultiLobby.instance.EnemyUserDataReceived(senderId, total, wincnt, winstreak, losestreak, boosterlv, slowlv, lucklv, magnetlv, bumperlv, timelv);
//                    }
//                }
//                break;

//            case 'B':
//                {
//                    //Debug.Log("-------------------------------------  'B'  ----------------------------------------" + data.Length.ToString());
//                    if (data.Length == _EnemyUpdateMessageLength)
//                    {
//                        int messageNum = System.BitConverter.ToInt32(data, 2);
//                        float posX = System.BitConverter.ToSingle(data, 6);
//                        float dist = System.BitConverter.ToSingle(data, 10);
//                        ShowMPStatus("Position ready pass" + senderId);

//                        //GameManager.instance.UpdataReceived(senderId, messageNum, posX, dist);
//                    }
//                }
//                break;

//            case 'M':
//                {
//                    //Debug.Log("-------------------------------------  'M'  ----------------------------------------" + data.Length.ToString());
//                    if (data.Length == _MapUpdateMessageLength)
//                    {
//                        int[] temp_mapinfo = new int[51];
//                        int temp_byte = 2;
//                        for (int i = 0; i < 51; i++)
//                        {
//                            temp_mapinfo[i] = (int)System.BitConverter.ToSingle(data, temp_byte);
//                            temp_byte += 4;
//                        }

//                        ShowMPStatus("Map data Send Done..." + senderId);
//                        GameManager.instance.UpdataReceived(senderId, temp_mapinfo);
//                    }
//                }
//                break;

//            case 'I':
//                {
//                    //Debug.Log("-------------------------------------  'I'  ----------------------------------------" + data.Length.ToString());

//                    Debug.Log("SendMapBlockInfo 3 : " + data.Length.ToString());
//                    if (data.Length == _MultiMapBlockDataMessageLengthDone)
//                    {
//                        ShowMPStatus("Map data Send Done..." + senderId);

//                        Debug.Log(data.ToString());
//                        //GameManager.instance.UpdataReceived(senderId, data);
//                    }
//                }
//                break;

//            case 'O':
//                {
//                    //Debug.Log("-------------------------------------  'O'  ----------------------------------------" + data.Length.ToString());

//                    if (data.Length == _GameOverMessageLength)
//                    {
//                        Debug.Log("-------------------------------------  RGameOver!!!2  ----------------------------------------");
//                        int state = (int)System.BitConverter.ToSingle(data, 2);
//                        ShowMPStatus("Game Over To " + senderId);
//                        //GameManager.instance.UpdataReceived(senderId, state);
//                    }
//                }
//                break;

//            case 'S':
//                {
//                    //Debug.Log("-------------------------------------  'S'  ----------------------------------------" + data.Length.ToString());
//                    if (data.Length == _GameStartMessageLength)
//                    {
//                        int state = (int)System.BitConverter.ToSingle(data, 2);
//                        ShowMPStatus("Start Game Message - " + senderId);
//                        //GameManager.instance.UpdateRecvToStartGame(senderId, state);
//                    }
//                }
//                break;

//            case 'T':
//                {
//                    //Debug.Log("-------------------------------------  'T'  ----------------------------------------" + data.Length.ToString());
//                    if (data.Length == _CurTimeMessageLength)
//                    {
//                        int time = (int)System.BitConverter.ToSingle(data, 2);
//                        ShowMPStatus("Cur Time Sending ID : " + senderId);
//                        //GameManager.instance.UpdataReceivedToStanding(senderId, time);
//                    }
//                }
//                break;
//        }
//    }

//    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//    private MultiplayerController()
//    {
//        PlayGamesPlatform.DebugLogEnabled = true;
//        PlayGamesPlatform.Activate();
//    }

//    public void SignInAndStartMPGame()
//    {
//        if (!PlayGamesPlatform.Instance.localUser.authenticated)
//        {
//            PlayGamesPlatform.Instance.localUser.Authenticate((bool success) => 
//            {
//                if (success) { Debug.Log("We're signed in! Welcome " + PlayGamesPlatform.Instance.localUser.userName); }
//                else { Debug.Log("Oh... we're not signed in."); }
//            });
//        }
//        else { Debug.Log("You're already signed in."); }
//    }

//    public void SignOut()
//    {
//        PlayGamesPlatform.Instance.SignOut();
//    }

//    public bool IsAuthenticated()
//    {
//        return PlayGamesPlatform.Instance.localUser.authenticated;
//    }

//    public void TrySilentSignIn()
//    {
//        if (!PlayGamesPlatform.Instance.localUser.authenticated)
//        {
//            PlayGamesPlatform.Instance.Authenticate((bool success) => 
//            {
//                if (success) { Debug.Log("Silently signed in! Welcome " + PlayGamesPlatform.Instance.localUser.userName); }
//                else { Debug.Log("Oh... we're not signed in."); }
//            }, true);
//        }
//        else { Debug.Log("We're already signed in"); }
//    }
//}

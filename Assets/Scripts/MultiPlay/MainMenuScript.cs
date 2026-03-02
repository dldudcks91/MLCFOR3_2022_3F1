//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class MainMenuScript : MonoBehaviour, MPLobbyListener
//{
//    private bool _showLobbyDialog;
//    private string _lobbyMessage;

//    public UILabel _Log;

//    // Use this for initialization
//    void Start ()
//    {

//        MultiplayerController.instance.mainMenuScript = this;
//        MultiplayerController.instance.lobbyListener = this;

//    }

//    // Update is called once per frame
//    void Update()
//    {
//        _Log.text = _lobbyMessage;

//    }

//    public void SetLobbyStatusMessage(string message)
//    {
//        _lobbyMessage = message;
//    }

//    public void HideLobby()
//    {
//        _lobbyMessage = "";
//        _showLobbyDialog = false;
//    }

//    public void LogUI()
//    {
//        _lobbyMessage = "멀티 플레이어 게임 시작 ...";
//        _showLobbyDialog = true;
//        MultiplayerController.instance.mainMenuScript = this;
//        MultiplayerController.instance.SignInAndStartMPGame();
//    }

//    public void JoinRoom()
//    {
//        MultiplayerController.instance.StartMatchMaking();
//    }
//}

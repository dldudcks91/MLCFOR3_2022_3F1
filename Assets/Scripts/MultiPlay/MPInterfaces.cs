
public interface MPLobbyListener
{
    void SetLobbyStatusMessage(string message);
    void HideLobby();
}

public interface MPUpdateListener
{
    void UpdateReceived(string participantId, float posX, float posY, float velX, float velY, float rotZ);
    void UpdataReceived(string participantId, float posX, float CurSpeed);
    void UpdateReceived(string participantId, int[] data);
}
using Photon.Pun;
using Photon.Realtime;
using System;
using UnityEngine;

public class PhotonNetworkService : MonoBehaviourPunCallbacks, INetworkService
{
    public bool IsConnected => PhotonNetwork.IsConnected;
    public bool IsInRoom => PhotonNetwork.InRoom;

    public event Action OnConnected;
    public event Action OnRoomJoined;
    public event Action OnRoomLeft;

    public void CreateRoom()
    {
        RoomOptions options = new RoomOptions { MaxPlayers = 4 };
        PhotonNetwork.CreateRoom(null, options);
    }

    public void LeaveRoom()
    {
        if (PhotonNetwork.InRoom)
            PhotonNetwork.LeaveRoom();
        PhotonNetwork.Disconnect();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }
    public void Connect() => PhotonNetwork.ConnectUsingSettings();

    public void JoinRandomRoom() => PhotonNetwork.JoinRandomRoom();

    public void LoadScene(string sceneName) => PhotonNetwork.LoadLevel(sceneName);

    public void SendRPC(Component target, string methodName, RpcTarget targetType, params object[] parameters)
    {
        PhotonView view = target.GetComponent<PhotonView>();
        view.RPC(methodName, targetType, parameters);

    }

    public override void OnConnectedToMaster() => OnConnected?.Invoke();

    public override void OnJoinedRoom() => OnRoomJoined?.Invoke();

    public override void OnLeftRoom() => OnRoomLeft?.Invoke();

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log($"Join random failed: {message}.Create new room");
        CreateRoom();
    }

}
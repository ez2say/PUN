using System;
using UnityEngine;

public interface INetworkService
{
    bool IsConnected { get; }
    bool IsInRoom { get; }
    void Connect();
    void JoinRandomRoom();
    void CreateRoom();
    void LeaveRoom();
    void LoadScene(string sceneName);

    void SendRPC(Component target, string methodName, Photon.Pun.RpcTarget targetType, params object[] parameters);

    event Action OnConnected;
    event Action OnRoomJoined;
    event Action OnRoomLeft;
}
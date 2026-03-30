using UnityEngine;
using Zenject;

public class GameLauncher : MonoBehaviour
{
    [Inject] private INetworkService _networkService;

    private bool _isConnecting = false;

    private void Start()
    {
        _networkService.OnConnected += OnConnected;
        _networkService.OnRoomJoined += OnRoomJoined;
    }

    private void OnDestroy()
    {
        _networkService.OnConnected -= OnConnected;
        _networkService.OnRoomJoined -= OnRoomJoined;
    }

    public void Connect()
    {
        if (_isConnecting) return;
        _isConnecting = true;
        _networkService.Connect();
    }

    private void OnConnected()
    {
        if (!_isConnecting) return;
        _networkService.JoinRandomRoom();
    }

    private void OnRoomJoined()
    {
        if (!_isConnecting) return;
        _networkService.LoadScene("Game");
        _isConnecting = false;
    }
}
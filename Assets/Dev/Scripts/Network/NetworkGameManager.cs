using UnityEngine;
using Zenject;

public class NetworkGameManager : MonoBehaviour
{
    [Inject] private IGameStateManager _gameStateManager;
    [Inject] private INetworkService _networkService;

    private void Start()
    {
        _networkService.OnRoomLeft += OnRoomLeft;
    }


    private void OnRoomLeft() => _networkService.LoadScene("Menu");

    private void OnDestroy()
    {
        _networkService.OnRoomLeft -= OnRoomLeft;
    }
}
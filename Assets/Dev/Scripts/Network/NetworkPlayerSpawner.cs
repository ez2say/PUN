using Photon.Pun;
using UnityEngine;
using Zenject;

public class NetworkPlayerSpawner : MonoBehaviourPun, IPlayerSpawner
{
    [Inject] private GameConfig _config;
    [Inject] private INetworkService _networkService;
    [Inject] private DiContainer _container;

    public void SpawnPlayer()
    {
        Transform spawn = GetRandomSpawnPoint();

        GameObject player = PhotonNetwork.Instantiate(_config.PlayerPrefab.name, spawn.position, spawn.rotation);

        _container.InjectGameObject(player);
    }

    private Transform GetRandomSpawnPoint() => _config.SpawnPoints[Random.Range(0, _config.SpawnPoints.Length)];

    private void Start()
    {
        if (_networkService.IsInRoom)
        {
            SpawnPlayer();
        }
    }
}
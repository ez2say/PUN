using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private GameObject networkServicePrefab;
    [SerializeField] private int totalArtifacts = 5;
    [SerializeField] private GameConfig config;

    public override void InstallBindings()
    {
        Container.BindInstance(config).AsSingle();

        Container.Bind<IInputService>()
            .To<UnityInputService>()
            .AsSingle();

        Container.Bind<IGameStateManager>()
            .To<GameStateManager>()
            .AsSingle()
            .WithArguments(totalArtifacts);

        Container.Bind<IPlayerSpawner>()
            .To<NetworkPlayerSpawner>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<INetworkService>()
            .To<PhotonNetworkService>()
            .FromComponentInNewPrefab(networkServicePrefab)
            .AsSingle()
            .NonLazy();

        Container.Bind<ArtifactSyncManager>().FromComponentInHierarchy().AsSingle();
    }
}
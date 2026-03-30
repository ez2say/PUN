using UnityEngine;
using Zenject;

public class MenuInstaller : MonoInstaller
{
    [SerializeField] private GameObject networkServicePrefab;

    public override void InstallBindings()
    {
        var networkService = Container.InstantiatePrefabForComponent<PhotonNetworkService>(networkServicePrefab);

        Container.Bind<INetworkService>().FromInstance(networkService).AsSingle();
    }
}
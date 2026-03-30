using Photon.Pun;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(PhotonView), typeof(Collider))]
public class Artifact : MonoBehaviourPun, IArtifact
{
    public bool IsPickedUp { get; private set; }
    public int ArtifactId { get; private set; }

    [Inject] private IGameStateManager _gameStateManager;
    [Inject] private INetworkService _networkService;
    [Inject] private ArtifactSyncManager _syncManager;

    private void Start()
    {
        ArtifactId = photonView.ViewID;
        _syncManager.RegisterArtifact(this);
    }
    public void PickUp() => _networkService.SendRPC(this, nameof(RPC_RequestPickUp), RpcTarget.MasterClient);

    public void DestroyArtifact()
    {
        if (IsPickedUp) return;
        IsPickedUp = true;
        Destroy(gameObject);
    }

    [PunRPC]
    private void RPC_RequestPickUp()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (IsPickedUp) return;

        IsPickedUp = true;

        _syncManager.AddDestroyed(ArtifactId);
        _gameStateManager.CollectArtifact();

        int newScore = _gameStateManager.CollectedArtifacts;

        _networkService.SendRPC(this, nameof(RPC_ConfirmPickUp), RpcTarget.All, ArtifactId, newScore);

        Destroy(gameObject);
    }

    [PunRPC]
    private void RPC_ConfirmPickUp(int id, int newScore)
    {
        _gameStateManager.SetCollected(newScore);
        _syncManager.AddDestroyed(id);

        Destroy(gameObject);

        if (newScore >= _gameStateManager.TotalArtifacts)
        {
            _syncManager.EndGame();
        }
    }
}
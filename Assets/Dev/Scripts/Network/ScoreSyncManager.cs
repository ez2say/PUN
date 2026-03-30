using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zenject;

public class ScoreSyncManager : MonoBehaviourPunCallbacks
{
    [Inject] private IGameStateManager _gameStateManager;
    [Inject] private INetworkService _networkService;

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            _networkService.SendRPC(this, nameof(RPC_SyncScore), RpcTarget.All, _gameStateManager.CollectedArtifacts);
        }
    }

    [PunRPC]
    private void RPC_SyncScore(int collectedArtifacts) => _gameStateManager.SetCollected(collectedArtifacts);
}
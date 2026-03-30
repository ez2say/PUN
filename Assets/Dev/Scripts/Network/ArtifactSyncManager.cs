using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ArtifactSyncManager : MonoBehaviourPunCallbacks
{
    [Inject] private INetworkService _networkService;

    private Dictionary<int, Artifact> _artifacts = new Dictionary<int, Artifact>();
    private List<int> _destroyedIds = new List<int>();

    public void RegisterArtifact(Artifact artifact)
    {
        int id = artifact.ArtifactId;
        if (!_artifacts.ContainsKey(id))
            _artifacts.Add(id, artifact);
    }

    public void AddDestroyed(int id)
    {
        if (!_destroyedIds.Contains(id))
            _destroyedIds.Add(id);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            _networkService.SendRPC(this, nameof(RPC_SyncDestroyed), RpcTarget.All, _destroyedIds.ToArray());
        }
    }

    [PunRPC]
    private void RPC_SyncDestroyed(int[] ids)
    {
        foreach (int id in ids)
        {
            if (_artifacts.TryGetValue(id, out Artifact artifact))
                artifact.DestroyArtifact();
        }
    }

    public void EndGame()
    {
        StartCoroutine(LeaveDelayed());
    }

    private IEnumerator LeaveDelayed()
    {
        yield return new WaitForSeconds(0.3f);
        _networkService.LeaveRoom();
    }

}
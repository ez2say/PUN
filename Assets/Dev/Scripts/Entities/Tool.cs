using Photon.Pun;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(PhotonView), typeof(Renderer), typeof(Collider))]
public class Tool : MonoBehaviourPun, ITool
{
    public bool IsActive { get; private set; }

    [SerializeField] private Material activeMaterial;
    [SerializeField] private Material inactiveMaterial;

    [Inject] private IInputService _inputService;
    [Inject] private INetworkService _networkService;

    private Renderer _renderer;
    private PhotonView _photonView;
    private Collider _collider;
    private IPlayer _ownerPlayer;
    private IArtifact _currentArtifact;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _photonView = GetComponent<PhotonView>();
        _collider = GetComponent<Collider>();
        _ownerPlayer = GetComponentInParent<IPlayer>();
    }

    private void Start()
    {
        SetActive(false);

        if (_photonView.IsMine)
        {
            _inputService.OnFire += OnFire;
            _inputService.OnInteract += OnInteract;
        }
    }

    private void OnFire() => SetActive(!IsActive);

    private void OnInteract()
    {
        _currentArtifact.PickUp();
        _currentArtifact = null;
    }

    public void SetActive(bool active)
    {
        if (IsActive == active) return;

        IsActive = active;
        UpdateMaterial();
        _networkService.SendRPC(this, nameof(RPC_SetActive), Photon.Pun.RpcTarget.All, active);
    }

    private void UpdateMaterial()
    {
        _renderer.material = IsActive ? activeMaterial : inactiveMaterial;
    }

    [PunRPC]
    private void RPC_SetActive(bool active)
    {
        IsActive = active;
        UpdateMaterial();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_photonView.IsMine) return;

        var artifact = other.GetComponent<IArtifact>();
        if (artifact != null && !artifact.IsPickedUp)
        {
            Debug.Log("Artifact entered trigger");
            _currentArtifact = artifact;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!_photonView.IsMine) return;

        var artifact = other.GetComponent<IArtifact>();
        if (artifact != null && _currentArtifact == artifact)
        {
            Debug.Log("Artifact exited trigger");
            _currentArtifact = null;
        }
    }

    private void OnDestroy()
    {
        if (_photonView.IsMine && _inputService != null)
        {
            _inputService.OnFire -= OnFire;
            _inputService.OnInteract -= OnInteract;
        }
    }
}
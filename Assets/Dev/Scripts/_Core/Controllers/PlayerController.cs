using Photon.Pun;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(CharacterController), typeof(PhotonView))]
public class PlayerController : MonoBehaviourPun, IPlayer
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float lookSensitivity = 2f;

    [Inject] private IInputService _inputService;

    private CharacterController _characterController;
    private CameraController _cameraController;
    private Camera _camera;
    private AudioListener _audioListener;
    private ITool _tool;

    public PhotonView PhotonView => photonView;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _cameraController = GetComponentInChildren<CameraController>();
        _camera = GetComponentInChildren<Camera>();
        _audioListener = GetComponentInChildren<AudioListener>();
        _tool = GetComponentInChildren<ITool>();

        if (!photonView.IsMine)
        {
            if (_cameraController != null)
                _cameraController.enabled = false;

            if (_camera != null)
                _camera.enabled = false;

            if (_audioListener != null)
                _audioListener.enabled = false;

            enabled = false;
        }
        else
        {
            if (_camera != null)
                _camera.enabled = true;

            if (_audioListener != null)
                _audioListener.enabled = true;
        }

    }

    private void Start()
    {
        if (photonView.IsMine)
        {
            _inputService.Enable();
        }
    }

    private void Update()
    {
        if (!photonView.IsMine) return;

        Vector3 move = transform.right * _inputService.Move.x + transform.forward * _inputService.Move.y;
        _characterController.Move(move * walkSpeed * Time.deltaTime);

        if (_cameraController != null)
            _cameraController.AddLookInput(_inputService.Look * lookSensitivity);
    }

    public void SetCurrentArtifact(IArtifact artifact) { }
    public void ClearCurrentArtifact(IArtifact artifact) { }

    private void OnDestroy()
    {
        if (photonView.IsMine && _inputService != null)
        {
            _inputService.Disable();
        }
    }
}
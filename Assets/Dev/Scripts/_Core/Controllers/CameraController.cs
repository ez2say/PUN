using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private float maxLookAngle = 90f;

    private float _xRotation = 0f;

    private void Start()
    {
        var player = GetComponentInParent<PlayerController>();
        if (player != null && !player.photonView.IsMine)
        {
            enabled = false;
            return;
        }

        if (playerBody == null)
            playerBody = transform.parent;

        Cursor.lockState = CursorLockMode.Locked;
    }

    public void AddLookInput(Vector2 lookDelta)
    {
        _xRotation -= lookDelta.y;
        _xRotation = Mathf.Clamp(_xRotation, -maxLookAngle, maxLookAngle);
        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        if (playerBody != null)
            playerBody.Rotate(Vector3.up * lookDelta.x);
    }
}
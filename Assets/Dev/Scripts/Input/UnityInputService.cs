using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnityInputService : IInputService
{
    private PlayerInputActions _inputActions;

    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }

    public event Action OnFire;
    public event Action OnInteract;

    public UnityInputService()
    {
        _inputActions = new PlayerInputActions();

        _inputActions.Player.Move.performed += ctx => Move = ctx.ReadValue<Vector2>();
        _inputActions.Player.Move.canceled += ctx => Move = Vector2.zero;

        _inputActions.Player.Look.performed += ctx => Look = ctx.ReadValue<Vector2>();
        _inputActions.Player.Look.canceled += ctx => Look = Vector2.zero;

        _inputActions.Player.Fire.performed += ctx => OnFire?.Invoke();
        _inputActions.Player.Interact.performed += ctx => OnInteract?.Invoke();
    }

    public void Enable() => _inputActions.Enable();
    public void Disable() => _inputActions.Disable();
}
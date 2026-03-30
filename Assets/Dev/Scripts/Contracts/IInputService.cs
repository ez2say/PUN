using System;
using UnityEngine;


public interface IInputService
{
    Vector2 Move { get; }
    Vector2 Look { get; }

    event Action OnFire;
    event Action OnInteract;

    void Enable();
    void Disable();
}
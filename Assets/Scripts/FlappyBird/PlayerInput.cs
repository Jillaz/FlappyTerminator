using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private const string Jump = nameof(Jump);
    private const string Fire1 = nameof(Fire1);
    private const string Cancel = nameof(Cancel);

    [SerializeField] private Game _game;

    public event Action JumpPressed;
    public event Action FirePressed;
    public event Action CancelPressed;
    
    private void Update()
    {
        if (_game.IsCanPlay)
        {
            Jumped();
            Fire();
        }

        Canceled();
    }

    private void Jumped()
    {
        if (Input.GetButton(Jump))
        {
            JumpPressed?.Invoke();
        }        
    }

    private void Fire()
    {
        if (Input.GetButton(Fire1))
        {
            FirePressed?.Invoke();
        }
    }

    private void Canceled()
    {
        if (Input.GetButtonDown(Cancel))
        {
            CancelPressed?.Invoke();
        }
    }
}

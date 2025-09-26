using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public bool IsAlive { get; private set; } = true;

    public event Action Defeated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IPlayerDamageSource _))
        {
            Defeat();
        }
    }

    private void Defeat()
    {
        IsAlive = false;
        Defeated?.Invoke();
    }
}

using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public bool IsAlive { get; private set; } = true;

    [SerializeField] private LayerMask _damageSource;

    public event Action Defeated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(((1<<collision.gameObject.layer) & _damageSource) != 0)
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

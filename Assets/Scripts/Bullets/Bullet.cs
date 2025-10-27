using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private LayerMask _damageSource;

    public event Action<Bullet> Released;

    private void Update()
    {
        transform.Translate(Vector3.right * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & _damageSource) != 0)
        {
            Release();
        }
    }

    private void Release()
    {
        Released?.Invoke(this);
    }
}

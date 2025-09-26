using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;

    public event Action<Bullet> Released;

    private void Update()
    {
        transform.Translate(Vector3.right * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out VoidZone voidZone))
        {
            Release();
        }

        CollisionCheck(collision);
    }

    protected void Release()
    {
        Released?.Invoke(this);
    }

    protected virtual void CollisionCheck(Collider2D collision)
    {
    }
}

using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _fireDelay;
    [SerializeField] private Transform _bulletStart;
    [SerializeField] private LayerMask _damageSource;
    private BulletSpawner _spawner;

    public event Action<Enemy> Released;

    public void Init(BulletSpawner spawner)
    {
        StartCoroutine(FireCountdown());
        _spawner = spawner;
    }

    public void Hitted()
    {
        Released?.Invoke(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & _damageSource) != 0)
        {
            Released?.Invoke(this);
        }
    }

    private IEnumerator FireCountdown()
    {
        var delay = new WaitForSeconds(_fireDelay);

        while (enabled)
        {
            yield return delay;
            Fire();
        }
    }

    private void Fire()
    {
        Bullet bullet = _spawner.GetBullet();
        bullet.transform.position = _bulletStart.position;
        bullet.transform.rotation = _bulletStart.rotation;
        bullet.Released += ReleaseBullet;
    }

    private void ReleaseBullet(Bullet bullet)
    {
        _spawner.ReleaseBullet(bullet);
        bullet.Released -= ReleaseBullet;
    }
}

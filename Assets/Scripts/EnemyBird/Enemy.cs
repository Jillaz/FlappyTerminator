using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IPlayerDamageSource
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private float _fireDelay;
    [SerializeField] private Transform _bulletStart;
    private GenericPool<Bullet> _bulletPool;

    public event Action<Enemy> Released;

    public void Init()
    {
        StartCoroutine(FireCountdown());        
    }

    private void Start()
    {
        _bulletPool = new GenericPool<Bullet>(_bullet);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {        
        if(collision.TryGetComponent(out IEnemyDamageSource _))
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
        Bullet bullet = _bulletPool.Get();
        bullet.transform.position = _bulletStart.position;
        bullet.transform.rotation = _bulletStart.rotation;
        bullet.Released += ReleaseBullet;
    }

    private void ReleaseBullet(Bullet bullet)
    {
        _bulletPool.Release(bullet);
        bullet.Released -= ReleaseBullet;
    }
}

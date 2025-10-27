using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private Transform _bulletStart;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private float _defaultFireDelay;
    
    private bool _isCanFire = true;
    private float _fireDelay;

    private void Start()
    {
        _playerInput.FirePressed += Fire;
    }

    private void OnDisable()
    {
        _playerInput.FirePressed -= Fire;
    }

    private void Update()
    {
        FireCooldown();
    }

    private void Fire()
    {
        if (_isCanFire)
        {
            Bullet bullet = _bulletSpawner.GetBullet();
            bullet.transform.position = _bulletStart.position;
            bullet.transform.rotation = _bulletStart.rotation;
            bullet.Released += ReleaseBullet;
            _fireDelay = _defaultFireDelay;
            _isCanFire = false;
        }
    }

    private void ReleaseBullet(Bullet bullet)
    {
        _bulletSpawner.ReleaseBullet(bullet);
        bullet.Released -= ReleaseBullet;
    }

    private void FireCooldown()
    {
        _fireDelay -= Time.deltaTime;

        if (_fireDelay <= 0)
        {
            _isCanFire = true;
        }
    }
}

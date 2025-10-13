using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] private Bullet _playerBullet;
    [SerializeField] private Bullet _enemyBullet;
    private GenericPool<Bullet> _playerPool;
    private GenericPool<Bullet> _enemyPool;

    private void Start()
    {
        _playerPool = new GenericPool<Bullet>(_playerBullet);
        _enemyPool = new GenericPool<Bullet>(_enemyBullet);
    }

    public GenericPool<Bullet> GetPlayerBulletSpawner()
    {
        return _playerPool;
    }

    public GenericPool<Bullet> GetEnemyBulletSpawner()
    {
        return _enemyPool;
    }
}

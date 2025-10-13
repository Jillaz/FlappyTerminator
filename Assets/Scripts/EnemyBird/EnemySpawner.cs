using System;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _prefab;
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private EnemySpawnArea _spawnArea;
    [SerializeField] private GenericPool<Enemy> _pool;
    [SerializeField] private float _spawnDelay;

    public event Action EnemyPassed;

    private void Start()
    {
        _pool = new GenericPool<Enemy>(_prefab);
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        var delay = new WaitForSeconds(_spawnDelay);

        while (enabled)
        {
            yield return delay;
            Spawn();
        }
    }

    private void Spawn()
    {
        Enemy enemy = _pool.Get();
        enemy.SetBulletSpawner(_bulletSpawner);
        enemy.Init();
        enemy.transform.position = _spawnArea.GetSpawnPosition();
        enemy.Released += Release;
    }

    private void Release(Enemy enemy)
    {
        enemy.Released -= Release;
        _pool.Release(enemy);
        EnemyPassed?.Invoke();
    }
}

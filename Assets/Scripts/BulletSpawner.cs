using UnityEngine;

public class BulletSpawner : MonoBehaviour
{    
    [SerializeField] private Bullet _bullet;    
    private GenericPool<Bullet> _pool;

    private void Start()
    {        
        _pool = new GenericPool<Bullet>(_bullet);
    }    

    public Bullet GetBullet()
    {
        return _pool.Get();
    }

    public void ReleaseBullet(Bullet bullet)
    {
        _pool.Release(bullet);
    }
}

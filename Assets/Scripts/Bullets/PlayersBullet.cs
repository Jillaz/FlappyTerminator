using UnityEngine;

public class PlayersBullet : Bullet, IEnemyDamageSource
{
    protected override void CollisionCheck(Collider2D collision)
    {
        if (collision.TryGetComponent(out Enemy enemy))
        {
            Release();
        }
    }
}
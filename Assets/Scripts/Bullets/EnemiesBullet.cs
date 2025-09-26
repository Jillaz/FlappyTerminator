using UnityEngine;

public class EnemiesBullet : Bullet, IPlayerDamageSource
{
    protected override void CollisionCheck(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player flappyBird))
        {
            Release();
        }
    }
}
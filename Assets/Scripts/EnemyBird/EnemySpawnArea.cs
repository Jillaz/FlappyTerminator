using UnityEngine;

public class EnemySpawnArea : MonoBehaviour
{
    public Vector3 GetSpawnPosition()
    {
        float scaleFactorY;
        float minPositionY;
        float maxPositionY;
        float postitionX;
        float postitionY;

        scaleFactorY = transform.localScale.y / 2;

        minPositionY = transform.position.y - scaleFactorY;
        maxPositionY = transform.position.y + scaleFactorY;

        postitionX = transform.position.x;
        postitionY = Random.Range(minPositionY, maxPositionY);

        return new Vector2(postitionX, postitionY);
    }
}

using UnityEngine;

public class EnemySpawnArea : MonoBehaviour
{
    public Vector3 GetSpawnPosition()
    {
        float defaultHeightFromCenter = 1f;
        float scaleFactorY;
        float minPositionY;
        float maxPositionY;
        float postitionX;
        float postitionY;

        scaleFactorY = transform.localScale.y / 2;

        minPositionY = transform.position.y - defaultHeightFromCenter * scaleFactorY;
        maxPositionY = transform.position.y + defaultHeightFromCenter * scaleFactorY;

        postitionX = transform.position.x;
        postitionY = Random.Range(minPositionY, maxPositionY);

        return new Vector2(postitionX, postitionY);
    }
}

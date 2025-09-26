using UnityEngine;

public class FlappyBirdTracker : MonoBehaviour
{
    [SerializeField] private Player _flappyBird;
    [SerializeField] private float _cameraOffset;
    private Vector3 _position;

    private void Start()
    {
        _position = transform.position;        
    }

    private void Update()
    {
        _position.x = _flappyBird.transform.position.x + _cameraOffset;
        transform.position = _position;
    }
}

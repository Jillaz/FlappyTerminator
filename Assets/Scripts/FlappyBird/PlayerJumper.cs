using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class PlayerJumper : MonoBehaviour
{
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _speed;
    [SerializeField] private float _minRotationValue;
    [SerializeField] private float _maxRotationValue;
    [SerializeField] private float _rotationSpeed;
    private Rigidbody2D _rigidBody;
    private Quaternion _minRotation;
    private Quaternion _maxRotation;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _minRotation = Quaternion.Euler(0, 0, _minRotationValue);
        _maxRotation = Quaternion.Euler(0, 0, _maxRotationValue);

        _playerInput.JumpPressed += Jump;
    }

    private void OnDisable()
    {
        _playerInput.JumpPressed -= Jump;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, _minRotation, _rotationSpeed * Time.deltaTime);
    }

    private void Jump()
    {
        _rigidBody.linearVelocity = new Vector2(_speed, _jumpForce);
        transform.rotation = _maxRotation;
    }
}

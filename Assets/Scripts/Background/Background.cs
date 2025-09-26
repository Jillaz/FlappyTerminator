using System;
using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] private Background _replacedBackground;
    [SerializeField] private float _newPositionOffset = 24;

    public event Action VisibleAreaLived;

    private void Start()
    {
        _replacedBackground.VisibleAreaLived += SetNewPosition;
    }

    private void OnDisable()
    {
        _replacedBackground.VisibleAreaLived -= SetNewPosition;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BackgroundScreenBorder _))
        {
            VisibleAreaLived?.Invoke();
        }
    }

    private void SetNewPosition()
    {
        _replacedBackground.transform.position = new Vector2(transform.position.x + _newPositionOffset, 0);
    }
}

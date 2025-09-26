using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] private EnemySpawner _enemySpawner;
    private int _score = 0;

    public event Action<int> ScoreUpdated;

    private void Start()
    {
        _enemySpawner.EnemyPassed += Count;
    }

    private void OnDisable()
    {
        _enemySpawner.EnemyPassed -= Count;        
    }

    private void Count()
    {
        _score++;
        ScoreUpdated?.Invoke(_score);
    }
}
